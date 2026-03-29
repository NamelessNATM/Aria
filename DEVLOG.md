---
### [v0.1.0] — 29 March 2026 — Cursor tooling & project rules setup
**WBS ref:** Phase 0 · Tasks 0.1 & 0.2
**What was built:** Added .cursorrules to project root using BlueBirdBack/godot-cursorrules as a base. Trimmed multiplayer, TileMap, and PackedByteArray sections. Added ARIA Project Rules block with 10 project-specific constraints. Fixed .gd naming convention conflict (PascalCase, not snake_case). Indexed https://docs.godotengine.org/en/stable/ in Cursor Settings → Docs.
**Test result:** .cursorrules file present in project root. ARIA Project Rules section verified in file. Godot docs indexed in Cursor.
**Notes:** DEVLOG.md did not previously exist — this entry creates it. GDD §11 is the source for all ARIA-specific rules added to .cursorrules.
**Next:** Phase 1 · Project bootstrap (Godot project settings, folder structure, autoloads, main scene)
---
