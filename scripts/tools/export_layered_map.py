#!/usr/bin/env python3
"""
Export an Inkscape-friendly layered SVG from data/country_polygons.json.

Run from repo root: python3 scripts/tools/export_layered_map.py

Stdlib only — no extra dependencies.
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent.parent
INPUT_PATH = ROOT / "data" / "country_polygons.json"
COUNTRIES_PATH = ROOT / "data" / "countries.json"
OUTPUT_PATH = ROOT / "assets" / "map" / "world_map_layers.svg"

# GDD §9.5 — terminal map palette (do not change)
FILL = "#1A2030"
STROKE = "#2A3545"
BG = "#0A0E14"

# GDD §2.5 — connection line styling (exact values)
CONN_STYLE_LAND = 'stroke="#4A5A6E" stroke-width="2"'
CONN_STYLE_SEA = 'stroke="#5A7A9A" stroke-width="1.5" stroke-dasharray="8,6"'
CONN_STYLE_AIR = (
    'stroke="#B8D4F0" stroke-width="1.25" stroke-dasharray="12,4,2,4"'
)
CONN_STYLE_INTERNET = 'stroke="#00AA88" stroke-width="1.25" stroke-dasharray="4,4"'

CONNECTION_TYPE_ORDER: tuple[str, ...] = ("land", "sea", "internet", "air")
CONNECTION_LAYER_IDS: tuple[tuple[str, str], ...] = (
    ("connections_land", "connections_land"),
    ("connections_sea", "connections_sea"),
    ("connections_internet", "connections_internet"),
    ("connections_air", "connections_air"),
)

COUNTRY_ORDER: tuple[str, ...] = (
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


def _fmt_dim(n: float) -> str:
    if abs(n - round(n)) < 1e-9:
        return str(int(round(n)))
    return str(n)


def _fmt_xy(v: float) -> str:
    x = round(float(v), 6)
    if abs(x - round(x)) < 1e-9:
        return str(int(round(x)))
    s = f"{x:.6f}".rstrip("0").rstrip(".")
    return s if s else "0"


def _points_attr(points: list) -> str:
    parts: list[str] = []
    for p in points:
        parts.append(f"{_fmt_xy(p[0])},{_fmt_xy(p[1])}")
    return " ".join(parts)


def _centroids_from_polygons(polygons_data: dict) -> dict[str, tuple[float, float]]:
    """Mean of all [x, y] points per country id."""
    cmap = polygons_data.get("countries")
    if not isinstance(cmap, dict):
        return {}
    out: dict[str, tuple[float, float]] = {}
    for cid, entry in cmap.items():
        pts = entry.get("points")
        if not isinstance(pts, list) or not pts:
            continue
        sx = sy = 0.0
        for p in pts:
            if not isinstance(p, (list, tuple)) or len(p) < 2:
                continue
            sx += float(p[0])
            sy += float(p[1])
        n = len(pts)
        if n:
            out[str(cid)] = (sx / n, sy / n)
    return out


def build_connection_layers(countries_data: dict, polygons_data: dict) -> list[str]:
    """
    Return four <g> layer strings: land, sea, internet, air (bottom → top).
    Deduplicates edges with (frozenset({a, b}), connection_type).
    """
    style_by_type: dict[str, str] = {
        "land": CONN_STYLE_LAND,
        "sea": CONN_STYLE_SEA,
        "air": CONN_STYLE_AIR,
        "internet": CONN_STYLE_INTERNET,
    }

    centroids = _centroids_from_polygons(polygons_data)
    warned_ids: set[str] = set()

    def _warn_missing(cid: str) -> None:
        if cid not in warned_ids:
            print(
                f"warning: connection references country_id {cid!r} "
                f"not found in country_polygons.json — skipping affected lines",
                file=sys.stderr,
            )
            warned_ids.add(cid)

    # Collect deduplicated (pair, type) -> None
    seen: set[tuple[frozenset[str], str]] = set()
    lines_by_type: dict[str, list[str]] = {t: [] for t in CONNECTION_TYPE_ORDER}

    clist = countries_data.get("countries")
    if not isinstance(clist, list):
        return _empty_connection_groups()

    for country in clist:
        if not isinstance(country, dict):
            continue
        src = country.get("id")
        if not isinstance(src, str):
            continue
        conns = country.get("connections")
        if not isinstance(conns, list):
            continue
        for c in conns:
            if not isinstance(c, dict):
                continue
            other = c.get("country_id")
            ctype = c.get("connection_type")
            if not isinstance(other, str) or not isinstance(ctype, str):
                continue
            if ctype not in style_by_type:
                continue
            key = (frozenset({src, other}), ctype)
            if key in seen:
                continue
            seen.add(key)

            if src not in centroids:
                _warn_missing(src)
                continue
            if other not in centroids:
                _warn_missing(other)
                continue

            x1, y1 = centroids[src]
            x2, y2 = centroids[other]
            xa, ya, xb, yb = _fmt_xy(x1), _fmt_xy(y1), _fmt_xy(x2), _fmt_xy(y2)
            line_el = (
                f'<line x1="{xa}" y1="{ya}" x2="{xb}" y2="{yb}" '
                f'fill="none" {style_by_type[ctype]} />'
            )
            lines_by_type[ctype].append(line_el)

    out_groups: list[str] = []
    for layer_idx, ctype in enumerate(CONNECTION_TYPE_ORDER):
        gid, label = CONNECTION_LAYER_IDS[layer_idx]
        inner = "\n".join(lines_by_type[ctype])
        block_lines = [
            f'<g id="{gid}" inkscape:label="{label}" inkscape:groupmode="layer">',
        ]
        if inner:
            block_lines.append(inner)
        block_lines.append("</g>")
        out_groups.append("\n".join(block_lines))

    return out_groups


def _empty_connection_groups() -> list[str]:
    """Four empty <g> layers when countries list is missing."""
    out: list[str] = []
    for layer_idx, _ctype in enumerate(CONNECTION_TYPE_ORDER):
        gid, label = CONNECTION_LAYER_IDS[layer_idx]
        out.append(
            f'<g id="{gid}" inkscape:label="{label}" '
            f'inkscape:groupmode="layer">\n</g>'
        )
    return out


def build_svg(
    vb_w: float,
    vb_h: float,
    countries: dict[str, dict],
    connection_g_layers: list[str] | None = None,
) -> str:
    ws, hs = _fmt_dim(vb_w), _fmt_dim(vb_h)
    lines: list[str] = [
        '<?xml version="1.0" encoding="UTF-8"?>',
        (
            '<svg xmlns="http://www.w3.org/2000/svg" '
            'xmlns:inkscape="http://www.inkscape.org/namespaces/inkscape" '
            f'viewBox="0 0 {ws} {hs}" width="{ws}" height="{hs}">'
        ),
        (
            '<g id="background" inkscape:label="background" '
            'inkscape:groupmode="layer">'
        ),
        (
            f'<rect x="0" y="0" width="{ws}" height="{hs}" '
            f'fill="{BG}"/>'
        ),
        "</g>",
    ]

    if connection_g_layers:
        for block in connection_g_layers:
            lines.extend(block.strip().splitlines())

    for cid in COUNTRY_ORDER:
        entry = countries[cid]
        pts = entry.get("points")
        if not pts:
            raise ValueError(f"country {cid!r} has no points")
        attr = _points_attr(pts)
        lines.append(
            f'<g id="{cid}" inkscape:label="{cid}" inkscape:groupmode="layer">'
        )
        lines.append(
            f'<polygon fill="{FILL}" stroke="{STROKE}" stroke-width="1" '
            f'stroke-linejoin="round" points="{attr}"/>'
        )
        lines.append("</g>")

    lines.append("</svg>")
    return "\n".join(lines) + "\n"


def main() -> int:
    if not INPUT_PATH.is_file():
        print(f"error: missing {INPUT_PATH.relative_to(ROOT)}", file=sys.stderr)
        return 1

    if not COUNTRIES_PATH.is_file():
        print(f"error: missing {COUNTRIES_PATH.relative_to(ROOT)}", file=sys.stderr)
        return 1

    with INPUT_PATH.open("r", encoding="utf-8") as f:
        data = json.load(f)

    with COUNTRIES_PATH.open("r", encoding="utf-8") as f:
        countries_data = json.load(f)

    meta = data.get("_meta")
    if not isinstance(meta, dict):
        print("error: missing _meta object", file=sys.stderr)
        return 1

    vb_w = float(meta.get("viewbox_width", 0))
    vb_h = float(meta.get("viewbox_height", 0))
    if vb_w <= 0 or vb_h <= 0:
        print("error: invalid viewbox in _meta", file=sys.stderr)
        return 1

    cmap = data.get("countries")
    if not isinstance(cmap, dict):
        print("error: missing countries object", file=sys.stderr)
        return 1

    expected = set(COUNTRY_ORDER)
    actual_keys = set(cmap.keys())
    extra = sorted(actual_keys - expected)
    if extra:
        print(
            f"warning: JSON has country id(s) not in export order (skipped): "
            f"{', '.join(extra)}",
            file=sys.stderr,
        )

    for cid in COUNTRY_ORDER:
        if cid not in cmap:
            print(f"error: missing country {cid!r} in JSON", file=sys.stderr)
            return 1

    connection_g_layers = build_connection_layers(countries_data, data)
    svg = build_svg(vb_w, vb_h, cmap, connection_g_layers)

    OUTPUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    with OUTPUT_PATH.open("w", encoding="utf-8") as out:
        out.write(svg)

    for cid in COUNTRY_ORDER:
        n = len(cmap[cid]["points"])
        print(f"✓ {cid} — {n} points")

    # Line counts per connection type (land, sea, internet, air)
    for i, ctype in enumerate(CONNECTION_TYPE_ORDER):
        n_lines = connection_g_layers[i].count("<line")
        print(f"✓ connections_{ctype} — {n_lines} lines")

    print(
        f"Exported 19 layers (1 background + 4 connection + 14 countries) to "
        f"{OUTPUT_PATH.relative_to(ROOT)}"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
