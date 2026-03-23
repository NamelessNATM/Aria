"""
generate_country_masks.py
─────────────────────────
Generates a PNG mask for each of the 14 countries in ARIA.

Each mask is a 2000×857 RGBA image:
  • White-filled polygon  → inside the country boundary
  • Fully transparent     → outside

Canvas size matches the SVG viewBox in world_map_layers.svg (2000×857).
These masks are consumed by the infiltration fill shader and glow effects
(GDD §9.5, WBS §2.3, §15.1).

Output:  assets/map/masks/<country_id>_mask.png  (one per country)
Run from project root:  python scripts/tools/generate_country_masks.py

Dependencies: Pillow  (pip install Pillow)
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

try:
    from PIL import Image, ImageDraw
except ImportError:
    sys.exit(
        "ERROR: Pillow is not installed.\n"
        "Run:  pip install Pillow\n"
        "Then re-run this script."
    )

# ── Paths ─────────────────────────────────────────────────────────────────────

ROOT        = Path(__file__).resolve().parent.parent.parent
INPUT_PATH  = ROOT / "data" / "country_polygons.json"
OUTPUT_DIR  = ROOT / "assets" / "map" / "masks"

# ── Constants ─────────────────────────────────────────────────────────────────

COUNTRY_ORDER: list[str] = [
    "australia", "brazil",  "canada",       "china",
    "france",    "germany", "india",        "japan",
    "russia",    "saudi_arabia", "singapore", "south_africa",
    "uk",        "usa",
]

CANVAS_W = 2000
CANVAS_H = 857

# ── Helpers ───────────────────────────────────────────────────────────────────

def load_polygons(path: Path) -> dict:
    """Load and validate country_polygons.json."""
    if not path.exists():
        sys.exit(f"ERROR: Cannot find {path}\nRun this script from the project root.")

    with path.open(encoding="utf-8") as f:
        data = json.load(f)

    meta = data.get("_meta", {})
    w    = meta.get("viewbox_width",  0)
    h    = meta.get("viewbox_height", 0)

    if w != CANVAS_W or h != CANVAS_H:
        print(
            f"WARNING: JSON viewBox is {w}×{h}, expected {CANVAS_W}×{CANVAS_H}. "
            "Mask canvas will use the expected size; check alignment in Godot.",
            file=sys.stderr,
        )

    return data.get("countries", {})


def points_to_tuples(raw: list[list[float]]) -> list[tuple[float, float]]:
    """Convert [[x, y], ...] → [(x, y), ...] expected by ImageDraw."""
    return [(p[0], p[1]) for p in raw]


def render_mask(polygon: list[tuple[float, float]], country_id: str) -> Image.Image:
    """
    Render one country mask.
    White filled polygon on a fully-transparent RGBA canvas.
    """
    img  = Image.new("RGBA", (CANVAS_W, CANVAS_H), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    draw.polygon(polygon, fill=(255, 255, 255, 255))
    return img


# ── Main ──────────────────────────────────────────────────────────────────────

def main() -> None:
    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

    countries = load_polygons(INPUT_PATH)

    # Validate all 14 IDs are present before writing anything
    missing = [cid for cid in COUNTRY_ORDER if cid not in countries]
    if missing:
        sys.exit(f"ERROR: Missing countries in JSON: {missing}")

    success = 0

    for cid in COUNTRY_ORDER:
        raw_points = countries[cid].get("points", [])

        if len(raw_points) < 3:
            print(
                f"WARNING: {cid} has only {len(raw_points)} point(s) — skipping.",
                file=sys.stderr,
            )
            continue

        polygon    = points_to_tuples(raw_points)
        img        = render_mask(polygon, cid)
        out_path   = OUTPUT_DIR / f"{cid}_mask.png"

        img.save(out_path, "PNG", optimize=False)
        print(f"  ✓ {cid} ({len(raw_points)} pts) → {out_path.relative_to(ROOT)}")
        success += 1

    print(f"\nGenerated {success}/{len(COUNTRY_ORDER)} masks.")

    if success < len(COUNTRY_ORDER):
        sys.exit(1)


if __name__ == "__main__":
    main()