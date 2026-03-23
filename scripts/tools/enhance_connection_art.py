#!/usr/bin/env python3
"""
Upgrade connection-line art in assets/map/world_map_layers.svg.

Replaces the four bare <line>-based connection layers with polished art:
  - Three-layer bloom/glow stack (outer bloom → inner bloom → sharp line)
  - Quadratic bezier curves for sea routes (bows away from map centre)
  - Quadratic bezier arcs  for air routes  (bows northward — flight arc)
  - Land and internet routes: straight but with the full glow stack
  - Endpoint node circles at every centroid (unique per layer)
  - Midpoint relay dots on internet-cable routes

All colours and stroke values come from GDD §9.5 / §2.5.
No third-party libraries — stdlib only.

Run from repo root:
    python3 scripts/tools/enhance_connection_art.py
"""

from __future__ import annotations

import math
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent.parent
SVG_PATH = ROOT / "assets" / "map" / "world_map_layers.svg"

# ── GDD §9.5 / §2.5 palette ──────────────────────────────────────────────────
#
# Each entry:
#   stroke       — canonical GDD line colour
#   bloom_outer  — very wide, very transparent glow halo
#   bloom_inner  — medium wide, semi-transparent inner halo
#   width        — base stroke-width
#   dash         — stroke-dasharray value (empty string = solid)
#   node_r       — radius of endpoint circle
#   node_fill    — fill colour for endpoint dots
#   curve        — False | "sea" | "air"
#   midpoint_dot — True only for internet cables

LAYER_STYLES: dict[str, dict] = {
    "connections_land": {
        "stroke":       "#4A5A6E",
        "bloom_outer":  "#6A8AAE",  # brighter slate-blue
        "bloom_inner":  "#5A7A9E",
        "width":        2.0,
        "dash":         "",
        "node_r":       4.0,
        "node_fill":    "#6A8AAE",
        "curve":        False,
        "midpoint_dot": False,
    },
    "connections_sea": {
        "stroke":       "#5A7A9A",
        "bloom_outer":  "#7AAACE",  # bright ocean-blue
        "bloom_inner":  "#6A9ABE",
        "width":        1.5,
        "dash":         "8,6",
        "node_r":       3.5,
        "node_fill":    "#7AAACE",
        "curve":        "sea",
        "midpoint_dot": False,
    },
    "connections_internet": {
        "stroke":       "#00AA88",
        "bloom_outer":  "#00FFCC",  # bright teal-green
        "bloom_inner":  "#00DDAA",
        "width":        1.25,
        "dash":         "4,4",
        "node_r":       3.5,
        "node_fill":    "#00DDAA",
        "curve":        False,
        "midpoint_dot": True,
    },
    "connections_air": {
        "stroke":       "#B8D4F0",
        "bloom_outer":  "#E0F2FF",  # bright pale-blue
        "bloom_inner":  "#C8E4FF",
        "width":        1.25,
        "dash":         "12,4,2,4",
        "node_r":       3.0,
        "node_fill":    "#C8E4FF",
        "curve":        "air",
        "midpoint_dot": False,
    },
}

# ── Helper: float → compact string ───────────────────────────────────────────

def _f(v: float, dp: int = 3) -> str:
    if abs(v - round(v)) < 1e-9:
        return str(int(round(v)))
    s = f"{v:.{dp}f}".rstrip("0").rstrip(".")
    return s if s else "0"


# ── Bezier control-point calculators ─────────────────────────────────────────

MAP_CX, MAP_CY = 1000.0, 428.0   # approximate visual centre of 2000×857 canvas


def _ctrl_sea(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float]:
    """
    Bow the sea-route curve away from the map centre.
    Perpendicular to the line segment; choose the direction that points
    furthest from (MAP_CX, MAP_CY).
    """
    mx, my = (x1 + x2) / 2.0, (y1 + y2) / 2.0
    dist = math.hypot(x2 - x1, y2 - y1) or 1.0
    dx, dy = (x2 - x1) / dist, (y2 - y1) / dist
    px, py = -dy, dx                          # 90° CCW rotation
    bow = dist * 0.18
    cx_a, cy_a = mx + px * bow, my + py * bow
    cx_b, cy_b = mx - px * bow, my - py * bow
    # Pick whichever candidate is further from map centre
    if math.hypot(cx_a - MAP_CX, cy_a - MAP_CY) >= math.hypot(cx_b - MAP_CX, cy_b - MAP_CY):
        return cx_a, cy_a
    return cx_b, cy_b


def _ctrl_air(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float]:
    """
    Arc air routes northward (−Y in SVG) to suggest a great-circle flight path.
    """
    mx, my = (x1 + x2) / 2.0, (y1 + y2) / 2.0
    dist = math.hypot(x2 - x1, y2 - y1) or 1.0
    bow = dist * 0.22
    return mx, my - bow


# ── Path-data builder ─────────────────────────────────────────────────────────

def _path_d(
    x1: float, y1: float,
    x2: float, y2: float,
    curve: str | bool,
) -> str:
    if not curve:
        return f"M {_f(x1)},{_f(y1)} L {_f(x2)},{_f(y2)}"
    if curve == "sea":
        cx, cy = _ctrl_sea(x1, y1, x2, y2)
    else:  # air
        cx, cy = _ctrl_air(x1, y1, x2, y2)
    return f"M {_f(x1)},{_f(y1)} Q {_f(cx)},{_f(cy)} {_f(x2)},{_f(y2)}"


# ── Extract <line> elements from an SVG group's inner text ───────────────────

def _extract_lines(
    group_inner: str,
) -> list[tuple[float, float, float, float]]:
    results: list[tuple[float, float, float, float]] = []
    for tag_m in re.finditer(r"<line\b([^/]*?)/>", group_inner, re.DOTALL):
        attrs = tag_m.group(1)
        def ga(name: str) -> float:
            m = re.search(rf'\b{name}="([^"]+)"', attrs)
            return float(m.group(1)) if m else 0.0
        results.append((ga("x1"), ga("y1"), ga("x2"), ga("y2")))
    return results


# ── Build enhanced layer SVG string ──────────────────────────────────────────

def _build_layer(
    layer_id: str,
    lines: list[tuple[float, float, float, float]],
    style: dict,
) -> str:
    s = style
    col    = s["stroke"]
    bo_col = s["bloom_outer"]   # outer bloom colour
    bi_col = s["bloom_inner"]   # inner bloom colour
    w      = s["width"]
    dash   = s["dash"]
    r      = s["node_r"]
    nfill  = s["node_fill"]
    curve  = s["curve"]
    midpt  = s["midpoint_dot"]

    dash_attr = f' stroke-dasharray="{dash}"' if dash else ""
    out: list[str] = []

    out.append(
        f'<g id="{layer_id}" inkscape:label="{layer_id}"'
        f' inkscape:groupmode="layer">'
    )

    # ── Outer bloom (wide, very transparent) ─────────────────────────────
    out.append("  <!-- outer bloom -->")
    for x1, y1, x2, y2 in lines:
        d = _path_d(x1, y1, x2, y2, curve)
        out.append(
            f'  <path d="{d}" fill="none"'
            f' stroke="{bo_col}" stroke-width="{_f(w * 5)}"'
            f' opacity="0.12"{dash_attr}/>'
        )

    # ── Inner bloom (medium, semi-transparent) ───────────────────────────
    out.append("  <!-- inner bloom -->")
    for x1, y1, x2, y2 in lines:
        d = _path_d(x1, y1, x2, y2, curve)
        out.append(
            f'  <path d="{d}" fill="none"'
            f' stroke="{bi_col}" stroke-width="{_f(w * 2.5)}"'
            f' opacity="0.30"{dash_attr}/>'
        )

    # ── Main sharp line ───────────────────────────────────────────────────
    out.append("  <!-- main line -->")
    for x1, y1, x2, y2 in lines:
        d = _path_d(x1, y1, x2, y2, curve)
        out.append(
            f'  <path d="{d}" fill="none"'
            f' stroke="{col}" stroke-width="{_f(w)}"{dash_attr}/>'
        )

    # ── Internet-cable midpoint relay dots ───────────────────────────────
    if midpt:
        out.append("  <!-- relay dots at cable midpoints -->")
        for x1, y1, x2, y2 in lines:
            mx, my = (x1 + x2) / 2.0, (y1 + y2) / 2.0
            out.append(
                f'  <circle cx="{_f(mx)}" cy="{_f(my)}" r="2.5"'
                f' fill="{nfill}" opacity="0.7"/>'
            )

    # ── Endpoint node circles (unique positions only) ─────────────────────
    out.append("  <!-- endpoint nodes -->")
    seen: set[tuple[int, int]] = set()
    for x1, y1, x2, y2 in lines:
        for nx, ny in ((x1, y1), (x2, y2)):
            key = (round(nx), round(ny))
            if key in seen:
                continue
            seen.add(key)
            # Bloom halo on the node
            out.append(
                f'  <circle cx="{_f(nx)}" cy="{_f(ny)}" r="{_f(r * 2.5)}"'
                f' fill="{bo_col}" opacity="0.15"/>'
            )
            # Node ring
            out.append(
                f'  <circle cx="{_f(nx)}" cy="{_f(ny)}" r="{_f(r)}"'
                f' fill="none" stroke="{col}" stroke-width="1" opacity="0.9"/>'
            )
            # Node fill
            out.append(
                f'  <circle cx="{_f(nx)}" cy="{_f(ny)}" r="{_f(r * 0.4)}"'
                f' fill="{nfill}" opacity="0.95"/>'
            )

    out.append("</g>")
    return "\n".join(out)


# ── Main ──────────────────────────────────────────────────────────────────────

def main() -> None:
    if not SVG_PATH.exists():
        sys.exit(
            f"ERROR: {SVG_PATH} not found.\n"
            "Run scripts/tools/export_layered_map.py first."
        )

    svg = SVG_PATH.read_text(encoding="utf-8")
    total_lines = 0

    for layer_id, style in LAYER_STYLES.items():
        # Match the full <g id="connections_XXX" ...> ... </g> block
        pat = re.compile(
            rf'<g\s+id="{re.escape(layer_id)}"[^>]*>(.*?)</g>',
            re.DOTALL,
        )
        m = pat.search(svg)
        if not m:
            print(f"WARNING: layer '{layer_id}' not found in SVG — skipping",
                  file=sys.stderr)
            continue

        lines = _extract_lines(m.group(1))
        if not lines:
            print(f"WARNING: no <line> elements in '{layer_id}' — skipping",
                  file=sys.stderr)
            continue

        enhanced = _build_layer(layer_id, lines, style)
        svg = svg[: m.start()] + enhanced + svg[m.end() :]
        total_lines += len(lines)
        print(f"  ✓ {layer_id}: {len(lines)} lines → bloom + {"curved" if style['curve'] else "straight"} paths + nodes")

    SVG_PATH.write_text(svg, encoding="utf-8")

    print(f"\n✓ Wrote: {SVG_PATH}")
    print(f"  Total connection lines enhanced: {total_lines}")
    print()
    print("▶ TEST FOR THIS TASK:")
    print("  1. Open assets/map/world_map_layers.svg in a browser (File > Open).")
    print("  2. CORRECT: You should see —")
    print("     - All 4 connection types visible over the dark #0A0E14 background.")
    print("     - Land lines: solid slate-blue with a soft glow halo, node rings.")
    print("     - Sea lines:  dashed blue, visibly CURVED (bowing away from centre).")
    print("     - Internet:   dense green dashes, midpoint relay dots, green nodes.")
    print("     - Air lines:  dot-dash pale-blue, visibly ARCED northward, small nodes.")
    print("     - Node rings at every centroid — outer bloom halo + inner dot.")
    print("     - Country polygon fills render ON TOP of all connection lines.")
    print("  3. FAILURE signs —")
    print("     - All lines flat/straight: curve logic didn't run (check regex match).")
    print("     - No glow visible: bloom paths may have zero opacity or wrong z-order.")
    print("     - Missing layer: 'WARNING: layer not found' printed above.")
    print("     - Country fills hidden under connections: layer order wrong in SVG.")
    print()
    print("  Also verify in Inkscape: File > Open → should show 19 named layers,")
    print("  the 4 connections_* layers appearing BEFORE the 14 country layers.")


if __name__ == "__main__":
    main()