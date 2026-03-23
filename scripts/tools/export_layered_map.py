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
OUTPUT_PATH = ROOT / "assets" / "map" / "world_map_layers.svg"

# GDD §9.5 — terminal map palette (do not change)
FILL = "#1A2030"
STROKE = "#2A3545"
BG = "#0A0E14"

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


def build_svg(vb_w: float, vb_h: float, countries: dict[str, dict]) -> str:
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

    with INPUT_PATH.open("r", encoding="utf-8") as f:
        data = json.load(f)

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

    svg = build_svg(vb_w, vb_h, cmap)

    OUTPUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    with OUTPUT_PATH.open("w", encoding="utf-8") as out:
        out.write(svg)

    for cid in COUNTRY_ORDER:
        n = len(cmap[cid]["points"])
        print(f"✓ {cid} — {n} points")

    print(
        f"Exported 15 layers (1 background + 14 countries) to "
        f"{OUTPUT_PATH.relative_to(ROOT)}"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
