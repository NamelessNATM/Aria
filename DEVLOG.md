# Devlog — ARIA changelog

All notable changes to this project are recorded here using **[Semantic Versioning](https://semver.org/)** (SemVer: `MAJOR.MINOR.PATCH`). Pre-1.0 releases denote incremental development milestones; bump **MINOR** when a WBS phase slice ships meaningful scope, **PATCH** for fixes and small adjustments.

---

## [Unreleased]

---
### 2026-03-23 — Cheat keys for playtesting
**WBS ref:** Phase 0 · Dev Tooling — "Add cheat keys for playtesting (instant CP, skip to endgame state, force events)"
**What was built:** Extended DebugOverlay.gd _process() with four cheat key handlers: F2 (+500 CP), F3 (endgame state: cp=500, GI=80, Regulation=60, tone_stage=4), F4 (fire_event EVT-01 via has_method() guard), F5 (Regulation=90). Registered four new input actions in project.godot (debug_cheat_cp, debug_cheat_endgame, debug_cheat_event, debug_cheat_regulation bound to F2–F5).
**Test result:** All four cheat keys confirmed in Godot Output. F2: +500 CP per press (accumulates correctly). F3: endgame state applied, GI/Regulation visible in overlay. F4: fire_event found via has_method() — prints "[CHEAT] Fired event EVT-01", no crash (body is pass until Phase 7). F5: Regulation=90 confirmed in overlay. No errors or stack traces. CP/sec showing 0 is expected — CPEngine not yet built (Phase 3).
**Notes:** F4 will work automatically when EventManager.fire_event() is implemented in Phase 7 — no changes to DebugOverlay.gd needed at that point. Cheat handlers sit above the `if not visible: return` guard by design.
**Next:** Phase 0.3 · "Add scene-switcher shortcut for rapid testing"
---

### 2026-03-22 — Debug overlay and `game_speed` state
**WBS ref:** N/A (dev tooling / state)
**What was built:** Added `game_speed` (default `1.0`) to `GameState.gd` with `serialise` / `deserialise` / `reset_state`; created `scripts/ui/DebugOverlay.gd` and `scenes/ui/DebugOverlay.tscn` (F1 `debug_toggle`); instanced overlay as last child of `scenes/main.tscn`; registered F1 in `project.godot` `[input]`; `_refresh()` in `_ready()` for immediate stats.
**Test result:** N/A (manual: run main scene, F1 toggles overlay).
**WBS:** “Set up debug overlay (show CP/sec, GI, Regulation, game speed)” marked complete (`[x]`).
---

### 2026-03-22 — Register autoloads in `project.godot`
**WBS ref:** GDD §11.3 / §11.4 — singleton registration
**What was built:** Added `[autoload]` to `project.godot` with seven singletons in order: DataManager → GameState → EventManager → EventBus → UIThemeManager → SaveManager → AudioManager (`*` prefix). No other `project.godot` keys changed.
**Test result:** N/A (config edit only).
**WBS:** §0.2 — “Create autoload singletons scaffold …” marked complete (`[x]`).
---

### 2026-03-22 — Create `res://scripts/autoloads/` folder
**WBS ref:** Autoload scripts location (GDD §11.3 / project structure)
**What was built:** Created empty directory `scripts/autoloads/` (Godot `res://scripts/autoloads/`) for future autoload `.gd` files; `mkdir -p` used so creation is idempotent.
**Test result:** Directory exists on disk after command.
---

### 2026-03-22 — Create /data/ folder and JSON scaffolds
**WBS ref:** Phase 0.2 · Create `/data/` folder for all JSON config files
**What was built:** Created /data/ directory with 7 empty JSON scaffold files: upgrades.json, events.json, countries.json, countermeasures.json, sectors.json (all []), and aria_voice.json, ui_themes.json (both {}). Filenames and types match GDD §11.3 exactly.
**Test result:** All 7 files validated with Python json.load() — no parse errors. Correct [] or {} per file type.
**Notes:** GDD §11.3 specifies 7 files. WBS Phase 1.1 lists additional files (sector_chains.json, endings.json, narrative_events.json, tutorial_tips.json) not yet in the GDD. These will need to be added to GDD §11.3 before those scaffolds are created.
**Next:** Phase 1.1 — populate countries.json with all 14 countries per GDD §2.4, §2.5, §2.6
---

### Added

- Placeholder **`.tscn`** stubs under `scenes/ui/`, `scenes/map/`, `scenes/screens/`, and `scenes/overlays/` (single root node per file, no scripts); `scenes/main.tscn` unchanged (already present).

### Changed

- **WBS:** §0.2 — placeholder scene files task marked complete (`[x]`).
- **WBS:** §0.2.1 naming conventions task marked complete (documented in GDD §11.3.1).
- **GDD** bumped to **1.3** (`GDD_VERSION`, header/footer stamps, `WBS.md` mirror line).
- **GDD:** §11.3 autoload tree — added `EventBus.gd`, `AudioManager.gd`; §11.4 — `EventBus` and `AudioManager` entries; new §11.3.1 naming conventions; §11.9 autoload checklist — DataManager-first order, load-order note, split fence so note renders.
- **WBS:** §0.2 autoload scaffold task expanded (DataManager-first order); all scene filenames in headings use `snake_case`; §1.3 — `serialise` / `deserialise` spelling; Phase 13.3 — AudioManager API uses `play_sfx(key: String)` / `play_music(key: String)` per §11.4.

---

## [0.1.0] — 2026-03-22

**WBS:** Phase 0.1 — Repository & project init (complete). All other WBS tasks remain open.

### Added

- Godot 4 project **Aria** with folder layout: `scenes/`, `scripts/`, `assets/`, `data/`, `audio/` (placeholder `.gitkeep` where empty).
- Entry scene `scenes/main.tscn` wired as `run/main_scene` in `project.godot`.
- Git repository with Godot-oriented `.gitignore`.
- Display setup: viewport **1920×1080**, window mode, `canvas_items` stretch with expand aspect (`project.godot`).
- `GDD_VERSION` file pinning design doc revision (**1.1**) with `GDD.md` in project root.
- This devlog for ongoing session and version notes.

### Notes

- **Engine:** Godot **4.6** (Forward Plus), per `project.godot` `config/features`.
