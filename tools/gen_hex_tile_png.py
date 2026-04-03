#!/usr/bin/env python3
"""Subtle flat-top hex grid tile for upgrade terminal background (wireframe parity)."""
from pathlib import Path

from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent.parent / "assets" / "upgrades" / "hex_tile.png"
W = H = 60
COL = (42, 53, 69, 38)  # #2A3545 ~15% alpha


def hex_points(cx: float, cy: float, r: float) -> list[tuple[float, float]]:
	import math
	pts = []
	for i in range(6):
		a = math.radians(-90 + i * 60)
		pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
	return pts


def main() -> None:
	im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
	dr = ImageDraw.Draw(im)
	r = 14.0
	# Two columns of hex centres for seamless tile (wireframe-style stagger)
	centres = [(15.0, 15.0), (45.0, 15.0), (30.0, 41.0)]
	for cx, cy in centres:
		pts = hex_points(cx, cy, r)
		for i in range(6):
			dr.line([pts[i], pts[(i + 1) % 6]], fill=COL, width=1)
	OUT.parent.mkdir(parents=True, exist_ok=True)
	im.save(OUT, "PNG")
	print(f"Wrote {OUT}")


if __name__ == "__main__":
	main()
