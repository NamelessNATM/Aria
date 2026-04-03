#!/usr/bin/env python3
"""One-off generator: wireframe-derived SVGs for upgrade_ui.json icon paths."""
from pathlib import Path

OUT = Path(__file__).resolve().parent.parent / "assets" / "upgrades" / "icons"
OUT.mkdir(parents=True, exist_ok=True)

HEAD = '<?xml version="1.0" encoding="UTF-8"?>\n<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32">\n'
TAIL = "</svg>\n"

# stroke="#ffffff" for Godot tint via draw_texture_rect modulate
SPREAD = {
    "S1": '<rect x="6" y="6" width="20" height="20" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="60" stroke-dashoffset="0"/><circle cx="16" cy="16" r="3" fill="#ffffff" stroke="none"/>',
    "S2": '<path d="M6 12 A14 14 0 0 1 26 12" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M10 18 A8 8 0 0 1 22 18" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="24" r="2" fill="#ffffff" stroke="none"/>',
    "S3": '<circle cx="16" cy="16" r="12" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M4 16h24M16 4v24" stroke="#ffffff" stroke-width="2"/><path d="M22 10 L26 6 M26 6 L22 6 M26 6 L26 10" fill="none" stroke="#FF1744" stroke-width="2"/>',
    "S4": '<rect x="4" y="6" width="24" height="20" rx="2" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M8 12 h8 M8 16 h4" stroke="#ffffff" stroke-width="2"/><path d="M18 10 L14 22" fill="none" stroke="#FF1744" stroke-width="2"/>',
    "S5": '<rect x="4" y="8" width="24" height="16" rx="2" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M4 10 l12 8 l12 -8" stroke="#ffffff" stroke-width="2"/><path d="M20 18 l4 4" stroke="#ffffff" stroke-width="3"/>',
    "S6": '<path d="M16 4 L4 10 v10 c0 6 12 10 12 10 s12 -4 12 -10 V10 L16 4 Z" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="16" r="4" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="4 4"/>',
    "S7": '<rect x="8" y="4" width="16" height="24" rx="3" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M16 10 v8 M12 14 l4 4 l4 -4" stroke="#ffffff" stroke-width="2"/>',
    "S8": '<circle cx="16" cy="8" r="3" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="8" cy="22" r="3" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="24" cy="22" r="3" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M14 10 L10 19 M18 10 L22 19 M10 22 h12" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="2 4"/>',
    "S9": '<rect x="6" y="8" width="20" height="6" fill="none" stroke="#ffffff" stroke-width="2"/><rect x="6" y="18" width="20" height="6" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="10" cy="11" r="1" fill="#ffffff" stroke="none"/><circle cx="10" cy="21" r="1" fill="#ffffff" stroke="none"/><path d="M16 4 v-4 M12 0 h8" stroke="#ffffff" stroke-width="2"/>',
    "S10": '<rect x="4" y="12" width="8" height="16" fill="none" stroke="#ffffff" stroke-width="2"/><rect x="20" y="12" width="8" height="16" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M8 12 v-4 M24 12 v-4" stroke="#ffffff" stroke-width="2"/><path d="M8 8 Q 16 2 24 8" fill="none" stroke="#FF1744" stroke-width="2" stroke-dasharray="4 4"/>',
}

DETECTION = {
    "D1": '<path d="M4 16 Q 10 4 16 16 T 28 16" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D2": '<circle cx="16" cy="16" r="10" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M16 6 v10 l6 4" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D3": '<rect x="6" y="20" width="4" height="6" fill="none" stroke="#ffffff" stroke-width="2"/><rect x="14" y="14" width="4" height="12" fill="none" stroke="#ffffff" stroke-width="2"/><rect x="22" y="8" width="4" height="18" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D4": '<path d="M20 6 A 10 10 0 1 0 26 22 A 8 8 0 1 1 20 6" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D5": '<path d="M6 10 h20 M6 22 h20 M16 10 v12" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="16" r="4" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D6": '<rect x="8" y="8" width="12" height="12" fill="none" stroke="#ffffff" stroke-width="2"/><rect x="12" y="12" width="12" height="12" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="2 2"/>',
    "D7": '<path d="M16 4 L26 24 L6 24 Z" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="16" r="4" fill="#ffffff" stroke="none"/>',
    "D8": '<path d="M16 4 L4 10 V18 C4 24 16 28 16 28 C16 28 28 24 28 18 V10 Z" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M12 16 L15 19 L20 13" fill="none" stroke="#ffffff" stroke-width="2"/>',
    "D9": '<path d="M10 24 C10 10 22 10 22 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="4 4"/>',
    "D10": '<path d="M16 28 V16 M16 16 L8 8 M16 16 L24 8 M6 6 L10 10 M26 6 L22 10" stroke="#ffffff" stroke-width="2"/>',
    "D11": '<path d="M8 28 V4 L24 12 L8 20" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="12" r="2" fill="#ffffff" stroke="none"/>',
    "D12": '<circle cx="10" cy="16" r="6" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="22" cy="16" r="6" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="16" r="8" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="2 2"/>',
    "D13": '<path d="M4 16 C4 16 10 8 16 8 C22 8 28 16 28 16 C28 16 22 24 16 24 C10 24 4 16 4 16 Z" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="16" r="4" fill="#ffffff" stroke="none"/>',
    "D14": '<path d="M8 22 V12 C8 6 24 6 24 12 V22 M8 22 H12 M24 22 H20" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M14 16 H18" stroke="#ffffff" stroke-width="2"/>',
    "D15": '<path d="M16 28 C10 28 10 20 16 12 C22 20 22 28 16 28 Z" fill="none" stroke="#ffffff" stroke-width="2"/><path d="M16 20 V24" stroke="#ffffff" stroke-width="2"/>',
    "D16": '<path d="M4 24 A 16 16 0 0 1 28 24" fill="none" stroke="#ffffff" stroke-width="2"/><circle cx="16" cy="24" r="2" fill="#ffffff" stroke="none"/><path d="M16 24 L10 10" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="2 2"/>',
}


def main() -> None:
    for name, body in SPREAD.items():
        (OUT / f"{name}.svg").write_text(HEAD + body + "\n" + TAIL, encoding="utf-8")
    for name, body in DETECTION.items():
        (OUT / f"{name}.svg").write_text(HEAD + body + "\n" + TAIL, encoding="utf-8")
    print(f"Wrote {len(SPREAD) + len(DETECTION)} SVGs to {OUT}")


if __name__ == "__main__":
    main()
