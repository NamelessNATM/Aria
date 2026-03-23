#!/usr/bin/env python3
"""
Extract country outline polylines from assets/map/world_map_base.svg.

Requires: pip install svgpathtools

Run from repo root (or anywhere): python scripts/tools/extract_country_polygons.py
"""

from __future__ import annotations

import json
import math
import re
import xml.etree.ElementTree as ET
from pathlib import Path as FilePath

from svgpathtools import Path, parse_path
from svgpathtools.path import Line

# --- Repo paths -----------------------------------------------------------------

ROOT = FilePath(__file__).resolve().parent.parent.parent
SVG_PATH = ROOT / "assets" / "map" / "world_map_base.svg"
OUTPUT_PATH = ROOT / "data" / "country_polygons.json"

COUNTRY_IDS: tuple[str, ...] = (
    "usa",
    "canada",
    "uk",
    "france",
    "germany",
    "russia",
    "saudi_arabia",
    "india",
    "brazil",
    "south_africa",
    "china",
    "japan",
    "australia",
    "singapore",
)

SAMPLES_PER_CURVE_SEGMENT = 50
JOIN_EPS = 1e-5

# --- SVG helpers ----------------------------------------------------------------


def local_tag(tag: str) -> str:
    if "}" in tag:
        return tag.split("}", 1)[1]
    return tag


def build_parent_map(root: ET.Element) -> dict[ET.Element, ET.Element | None]:
    parent: dict[ET.Element, ET.Element | None] = {root: None}
    for p in root.iter():
        for child in list(p):
            parent[child] = p
    return parent


def parse_viewbox(svg_el: ET.Element) -> tuple[float, float]:
    vb = svg_el.get("viewBox") or svg_el.get("viewbox")
    if not vb:
        raise ValueError("SVG root has no viewBox/viewbox attribute")
    parts = vb.replace(",", " ").split()
    if len(parts) != 4:
        raise ValueError(f"Unexpected viewBox format: {vb!r}")
    _minx, _miny, w, h = (float(x) for x in parts)
    return w, h


FLOAT_RE = re.compile(r"[-+]?(?:\d*\.\d+|\d+)(?:[eE][-+]?\d+)?")


def _parse_numbers(s: str) -> list[float]:
    return [float(m.group(0)) for m in FLOAT_RE.finditer(s)]


def _identity() -> list[list[float]]:
    return [
        [1.0, 0.0, 0.0],
        [0.0, 1.0, 0.0],
        [0.0, 0.0, 1.0],
    ]


def _matmul(a: list[list[float]], b: list[list[float]]) -> list[list[float]]:
    return [
        [
            a[i][0] * b[0][j] + a[i][1] * b[1][j] + a[i][2] * b[2][j]
            for j in range(3)
        ]
        for i in range(3)
    ]


def _rotate_matrix(deg: float, cx: float = 0.0, cy: float = 0.0) -> list[list[float]]:
    r = math.radians(deg)
    c, s = math.cos(r), math.sin(r)
    # T(cx,cy) * R * T(-cx,-cy)
    return _matmul(
        _matmul(
            [[1.0, 0.0, cx], [0.0, 1.0, cy], [0.0, 0.0, 1.0]],
            [[c, -s, 0.0], [s, c, 0.0], [0.0, 0.0, 1.0]],
        ),
        [[1.0, 0.0, -cx], [0.0, 1.0, -cy], [0.0, 0.0, 1.0]],
    )


def _skew_x(deg: float) -> list[list[float]]:
    t = math.tan(math.radians(deg))
    return [[1.0, t, 0.0], [0.0, 1.0, 0.0], [0.0, 0.0, 1.0]]


def _skew_y(deg: float) -> list[list[float]]:
    t = math.tan(math.radians(deg))
    return [[1.0, 0.0, 0.0], [t, 1.0, 0.0], [0.0, 0.0, 1.0]]


def _parse_single_transform(name: str, args: str) -> list[list[float]]:
    nums = _parse_numbers(args)
    if name == "matrix" and len(nums) == 6:
        a, b, c, d, e, f = nums
        return [[a, c, e], [b, d, f], [0.0, 0.0, 1.0]]
    if name == "translate":
        tx = nums[0] if nums else 0.0
        ty = nums[1] if len(nums) >= 2 else 0.0
        return [[1.0, 0.0, tx], [0.0, 1.0, ty], [0.0, 0.0, 1.0]]
    if name == "scale":
        sx = nums[0] if nums else 1.0
        sy = nums[1] if len(nums) >= 2 else sx
        return [[sx, 0.0, 0.0], [0.0, sy, 0.0], [0.0, 0.0, 1.0]]
    if name == "rotate":
        if len(nums) == 3:
            return _rotate_matrix(nums[0], nums[1], nums[2])
        if len(nums) == 1:
            return _rotate_matrix(nums[0], 0.0, 0.0)
        raise ValueError(f"rotate with unexpected args: {args!r}")
    if name == "skewx":
        return _skew_x(nums[0])
    if name == "skewy":
        return _skew_y(nums[0])
    raise ValueError(f"Unsupported transform: {name}({args})")


def parse_transform_attribute(s: str | None) -> list[list[float]]:
    """Combine transform list left-to-right (SVG 1.1 order)."""
    if not s or not s.strip():
        return _identity()
    parts = re.findall(r"([a-zA-Z]+)\s*\(([^)]*)\)", s.strip())
    m = _identity()
    for name, args in parts:
        t = _parse_single_transform(name.lower(), args)
        m = _matmul(t, m)
    return m


def cumulative_transform_to_root(
    elem: ET.Element, parent_map: dict[ET.Element, ET.Element | None]
) -> list[list[float]]:
    """Product of transforms from root SVG down to elem (each element's transform first)."""
    chain: list[ET.Element] = []
    cur: ET.Element | None = elem
    while cur is not None:
        chain.append(cur)
        cur = parent_map.get(cur)
    chain.reverse()
    m = _identity()
    for e in chain:
        t_attr = e.get("transform")
        if t_attr:
            m = _matmul(parse_transform_attribute(t_attr), m)
    return m


def apply_matrix(m: list[list[float]], x: float, y: float) -> tuple[float, float]:
    nx = m[0][0] * x + m[0][1] * y + m[0][2]
    ny = m[1][0] * x + m[1][1] * y + m[1][2]
    return nx, ny


# --- Path geometry --------------------------------------------------------------


def _segments_disconnect(prev_end: complex, seg_start: complex) -> bool:
    return abs(prev_end - seg_start) > JOIN_EPS


def split_subpaths(path: Path) -> list[Path]:
    """Split into continuous subpaths (new subpath when a segment does not start at previous end)."""
    segs = list(path)
    if not segs:
        return []
    out: list[Path] = []
    current: list = []
    for seg in segs:
        if not current:
            current.append(seg)
            continue
        if _segments_disconnect(current[-1].end, seg.start):
            out.append(Path(*current))
            current = [seg]
        else:
            current.append(seg)
    if current:
        out.append(Path(*current))
    return out if out else [path]


def segment_sample_count(seg) -> int:
    if isinstance(seg, Line):
        return 2
    return SAMPLES_PER_CURVE_SEGMENT


def sample_subpath_to_points(path: Path) -> list[list[float]]:
    pts: list[list[float]] = []
    segs = list(path)
    for si, seg in enumerate(segs):
        n = segment_sample_count(seg)
        for j in range(n):
            if si > 0 and j == 0:
                continue
            t = j / (n - 1) if n > 1 else 0.0
            z = seg.point(t)
            pts.append([float(z.real), float(z.imag)])
    return pts


def path_d_to_largest_subpath_points(d: str, matrix: list[list[float]]) -> list[list[float]]:
    path = parse_path(d)
    subs = split_subpaths(path)
    best: list[list[float]] = []
    best_count = -1
    for sp in subs:
        raw = sample_subpath_to_points(sp)
        transformed = [list(apply_matrix(matrix, px, py)) for px, py in raw]
        if len(transformed) > best_count:
            best_count = len(transformed)
            best = transformed
    return best


# --- Main -----------------------------------------------------------------------


def main() -> None:
    tree = ET.parse(SVG_PATH)
    root = tree.getroot()
    if local_tag(root.tag) != "svg":
        raise RuntimeError("Expected root <svg>")

    vb_w, vb_h = parse_viewbox(root)
    parent_map = build_parent_map(root)
    id_set = set(COUNTRY_IDS)
    found: dict[str, ET.Element] = {}

    for el in root.iter():
        if local_tag(el.tag) != "path":
            continue
        pid = el.get("id")
        if pid in id_set:
            found[pid] = el

    countries: dict[str, dict] = {}
    for cid in COUNTRY_IDS:
        if cid not in found:
            continue
        el = found[cid]
        d = el.get("d")
        if not d:
            raise ValueError(f"path id={cid!r} has no d attribute")
        m = cumulative_transform_to_root(el, parent_map)
        pts = path_d_to_largest_subpath_points(d, m)
        countries[cid] = {
            "id": cid,
            "point_count": len(pts),
            "points": pts,
        }

    meta = {
        "source_svg": "assets/map/world_map_base.svg",
        "viewbox_width": vb_w,
        "viewbox_height": vb_h,
        "total_countries": 14,
        "notes": "Points are in SVG coordinate space. Scale to Godot viewport in WorldMap.gd",
    }
    payload = {"_meta": meta, "countries": countries}

    OUTPUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    with OUTPUT_PATH.open("w", encoding="utf-8") as f:
        json.dump(payload, f, indent=2, ensure_ascii=False)
        f.write("\n")

    # --- Summary ----------------------------------------------------------------
    found_ids = [cid for cid in COUNTRY_IDS if cid in countries]
    missing = [cid for cid in COUNTRY_IDS if cid not in countries]

    print(f"Wrote: {OUTPUT_PATH.relative_to(ROOT)}")
    print(f"Found ({len(found_ids)}/14): {', '.join(found_ids)}")
    if missing:
        print(f"Missing ({len(missing)}): {', '.join(missing)}")
    else:
        print("Missing: none")
    print("Point counts:")
    for cid in COUNTRY_IDS:
        if cid in countries:
            print(f"  {cid}: {countries[cid]['point_count']}")
        else:
            print(f"  {cid}: (not found)")


if __name__ == "__main__":
    main()
