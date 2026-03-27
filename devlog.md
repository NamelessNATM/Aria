# devlog.md

All notable changes to this project are documented in this file.

This project follows Semantic Versioning.

---
### Friday Mar 27, 2026 — Opening sequence debug instrumentation cleanup
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/screens/OpeningSequence.gd` — removed temporary debug-mode NDJSON instrumentation (`_debug_log`, debug constants, and agent log regions) after user-confirmed fix; retained runtime-safe theme overrides via `add_theme_constant_override`, `add_theme_color_override`, and `add_theme_font_size_override`.
**Test result:** GDScript lint clean for `OpeningSequence.gd`.

### Friday Mar 27, 2026 — Opening sequence wireframe visual parity pass
**Version bump:** patch (0.x.x+1)
**What was changed:** `scenes/screens/opening_sequence.tscn` — rebuilt layout to match the JSX terminal wireframe: full-screen dark atmosphere overlays, centered terminal shell, cyan header bar (`BOOT_SEQ // KERNEL ACCESS`) with status dots, framed body panel, boot line viewport, and footer with `[ PRESS ANY KEY TO SKIP ]` plus emphasized proceed button. `scripts/screens/OpeningSequence.gd` — rewired node paths for the new scene tree, upgraded line rendering from plain labels to per-line terminal rows (`>` prompt + styled text), added color heuristics for warning/success/directive/ARIA-like lines, and implemented input skip behavior (key/mouse after skip window) that instantly reveals remaining lines then surfaces the dismiss button.
**Test result:** Cursor lints clean for `opening_sequence.tscn` and `OpeningSequence.gd`; runtime visual parity check pending in Godot editor.

### Friday Mar 27, 2026 — Add Opening Sequence scene scaffold
**Version bump:** patch (0.x.x+1)
**What was changed:** `scenes/screens/opening_sequence.tscn` — created a new Godot 4 scene with root `Control` (`OpeningSequence`) full-rect anchors, script `res://scripts/screens/OpeningSequence.gd`, centered `BootRoot` -> `MainVBox` -> `LinesContainer` + hidden `DismissButton`, and root timers `LineTimer` / `SkipTimer` with `one_shot = true`.
**Test result:** Static scene text validation complete; runtime load test pending in Godot editor.

### Friday Mar 27, 2026 — Debug console `GI <number>` command wiring
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/DebugOverlay.gd` — updated `gi` console command handling to require a numeric argument (`is_valid_float()`), clamp value to `0..100`, and set `GameState.global_influence` directly so `GI 20` reliably applies 20% influence.
**Test result:** Static validation only; runtime console check pending (`GI 20`, `GI abc`, `GI 120`).

### Friday Mar 27, 2026 — Event popup urgent stings for major/crisis tiers (GDD §13.2)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/AudioManager.gd` — added SFX preloads for `event_major.wav` (`event_major`) and `event_crisis.wav` (`event_crisis`) in `_ready()` `_sfx_streams`. `scripts/ui/EventPopupManager.gd` — in `_on_event_activated`, after MINOR early-return, added tier-gated calls to `AudioManager.play_sfx("event_crisis")` for `CRISIS` and `AudioManager.play_sfx("event_major")` for `MAJOR`.
**Test result:** Lint check pending for touched scripts.

### Friday Mar 27, 2026 — Event popup spawn position tuning + debug instrumentation cleanup
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/EventPopupManager.gd` — kept the validated spawn-order fix (reflow before `initialise`) and tuned `STACK_MARGIN_TOP` to `88` so popup cards spawn lower and fully visible. `scripts/ui/EventPopupManager.gd` and `scripts/ui/EventPopup.gd` — removed temporary debug-mode instrumentation (`_debug_log`, debug constants, and agent log blocks) after user-confirmed fix.
**Test result:** User verified popup position issue is fixed in runtime.

### Friday Mar 27, 2026 — WBS: mark regulation spike alarm stab complete
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — in `13.2 Sound Effects`, marked `Regulation spike: alarm stab` as done.
**Test result:** N/A (planning/checklist update only).

### Friday Mar 27, 2026 — Regulation spike SFX (GDD §4.1, AudioManager + RegulationEngine)
**Version bump:** patch (0.x.x+1)
**What was changed:** `AudioManager.gd` — preloaded `regulation_spike.wav` as SFX key `regulation_spike`. `RegulationEngine.gd` — `apply_spike()` calls `AudioManager.play_sfx("regulation_spike")` when `amount >= 5.0` (GDD §4.1 visual spike threshold), immediately before `_recalculate_global_regulation()`.
**Test result:** GDScript lint clean for edited files.

### Friday Mar 27, 2026 — Seed Bubble UI fix & directional spread SFX (WBS 2.5 / 11.3 / 13.2)
**Version bump:** patch (0.x.x+1)
**What was changed:** `SeedBubble.gd` — `GameState.set_sector_unlocked` before planting infiltration so Country Detail Panel shows unlocked sectors; spatial `seed_spread.wav` on spread via ephemeral `AudioStreamPlayer2D`. `WBS.md` — marked **Country seeded: directional whoosh** complete; **Pushback: sharp buzz/alert** as next focus `[~]`. `DEVLOG.md` — narrative devlog entry added.
**Test result:** Detail panel unlock state matches seed; stereo pan OK; player nodes clean up after `finished`.

### Friday Mar 27, 2026 — SeedBubble: spatial 2D SFX (`seed_spread.wav`)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/SeedBubble.gd` — removed `@onready` `AudioStreamPlayer` `$SFX`; `_play_sfx_stub()` replaced with `_play_sfx()` that loads `res://assets/audio/sfx/seed_spread.wav`, spawns `AudioStreamPlayer2D` at the bubble’s `global_position`, parents it to `get_tree().current_scene`, plays, and `queue_free` on `finished` so playback survives bubble free. `scenes/map/seed_bubble.tscn` — removed unused `SFX` node.
**Test result:** GDScript lint clean for `SeedBubble.gd`.

### Friday Mar 27, 2026 — SeedBubble: unlock target sector before infiltration on confirm
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/SeedBubble.gd` — `_confirm_seed()` calls `GameState.set_sector_unlocked(target_country_id, source_sector_id, true)` immediately before `set_sector_infiltration` so UI listeners see the sector as unlocked; removed temporary Step 5 debug prints.
**Test result:** GDScript lint clean for `SeedBubble.gd`.

### Friday Mar 27, 2026 — DebugOverlay: tilde console + `infil` command
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/DebugOverlay.gd` — hidden bottom-left `LineEdit` toggled with `` ` `` (`KEY_QUOTELEFT`) via `_unhandled_input`; `text_submitted` → `_on_command_submitted` with `infil <country_id> <sector_id> <value>` calling `GameState.set_sector_infiltration`.
**Test result:** GDScript lint clean for `DebugOverlay.gd`.

### Friday Mar 27, 2026 — SeedBubble: cyan share icon, shader tint, unhandled click + expiry fade
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/SeedBubble.gd` fully replaced — cyan `share-2.svg` with inline canvas_item shader (RGB tint, alpha from texture × modulate), hidden legacy glow, pulse tween on icon, 20s expiry, `_unhandled_input` + `make_input_local` 24px hit radius, `GameState.set_sector_infiltration` / optional `set_country_seeded`, burst-style appear animation and expiry fade + SFX stub.
**Test result:** GDScript lint clean for `SeedBubble.gd`.

### Friday Mar 27, 2026 — AudioManager SFX pool and sector unlock audio
**Version bump:** patch (0.x.x+1)
**What was changed:** `AudioManager.gd` — 8-channel round-robin `AudioStreamPlayer` pool; preloaded `sector_unlock.wav`; `play_sfx()` and `GameState.sector_unlocked_changed` hook for sector-unlock SFX. `WBS.md` — marked sector unlock SFX (13.2), SFX pool and `play_sfx` API (13.3) complete.
**Test result:** In-game sector unlock plays crack+chime via pool without cutting other sounds.

### Friday Mar 27, 2026 — WBS: mark upgrade refunded SFX task complete
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — in `13.2 Sound Effects`, marked `Upgrade refunded: muted reversed chime` as done.
**Test result:** N/A (planning/checklist update only).

### Friday Mar 27, 2026 — WBS: mark upgrade purchased SFX task complete
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — in `13.2 Sound Effects`, marked `Upgrade purchased: satisfying chime (stage-appropriate)` as done.
**Test result:** N/A (planning/checklist update only).

### Friday Mar 27, 2026 — WBS: mark burst node SFX tasks complete
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — in `13.2 Sound Effects`, marked the three CP burst node SFX checklist items as done (`appear`, `click`, `expire`).
**Test result:** N/A (planning/checklist update only).

### Friday Mar 27, 2026 — BurstNode: shader-tinted burst icons (black SVG + alpha tween)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/BurstNode.gd` — burst type icons no longer use `Sprite2D.modulate` for tint; an inline `canvas_item` fragment shader sets RGB from `icon_color` (type colour), keeps texture alpha, and multiplies by `COLOR.a` so existing `modulate:a` pulse tweens still work on black SVG assets.
**Test result:** GDScript lint clean for `BurstNode.gd`.

### Friday Mar 27, 2026 — BurstNode: icon-only pulse tween + camera-safe click hit test
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/BurstNode.gd` now stores a class-level `_icon_sprite`, hides the legacy pulse ring visual in `_ready()`, and animates the burst icon directly in `_start_pulse_tween()` (scale/alpha loop) when an icon is available. Input handling was moved from `_input(event)` to `_unhandled_input(event)` and now uses `make_input_local(mouse_event)` so click-radius checks remain accurate under camera zoom/pan.
**Test result:** GDScript lint clean for `BurstNode.gd`.

### Friday Mar 27, 2026 — BurstNode: appear SFX pitch map + type icon overlay
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/BurstNode.gd` `_ready()` now loads a burst-type icon texture (`database`, `trending-up`, `key`, `mic-off`, `dollar-sign`) and adds a tinted `Sprite2D` under `GlowCircle` using the existing type colour; after `_start_pulse_tween()` it now spawns an `AudioStreamPlayer`, safely loads `res://assets/audio/sfx/burst_appear.wav`, and plays it with burst-type-specific `pitch_scale`. Added private helpers `_get_appear_pitch()` and `_get_icon_path()` with values/paths matching GDD §9.5.1.
**Test result:** GDScript lint clean for `BurstNode.gd`.

### Friday Mar 27, 2026 — GDD: §9.5.1 burst node visual and audio spec
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — appended **§9.5.1 — Burst node type visual and audio spec** immediately after **§9.5 Map Visual Specifications** (clickable burst nodes): per-type Lucide icons, colours from §1.2, pitch_scale and CP ranges, ring/icon rendering rules, and `burst_appear.wav` appear-sound rules.
**Test result:** N/A (documentation only).

### Friday Mar 27, 2026 — Add four stroke icons under assets/icons
**Version bump:** patch (0.x.x+1)
**What was changed:** Added `assets/icons/trending-up.svg`, `assets/icons/key.svg`, `assets/icons/mic-off.svg`, and `assets/icons/dollar-sign.svg` (24×24, `currentColor` stroke). `database.svg` unchanged.
**Test result:** N/A (asset files only).

### Friday Mar 27, 2026 — Main menu: background music (Music bus, scene-local)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scenes/screens/main_menu.tscn` — added `MainMenuMusic` (`AudioStreamPlayer`) as a direct child of the root with `stream` `res://assets/audio/music/main_menu_theme.ogg`, `autoplay` off, bus `Music`. `scripts/screens/MainMenu.gd` — `@onready` for `$MainMenuMusic`; at end of `_ready()` duplicate OGG stream with `loop = true` (import has `loop=false`) then `play()`; `_exit_tree()` calls `stop()` so music ends when leaving the menu. Existing master/music sliders and `UserSettings.apply_audio()` unchanged.
**Test result:** Godot 4.6 headless boot OK (`--quit-after 2`); GDScript lint clean for `MainMenu.gd`.

### Friday Mar 27, 2026 — BurstNode: remove `_input()` debug prints
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/BurstNode.gd` — removed the three diagnostic `print()` calls from `_input()` (top of handler, after `_expired` check, after distance calculation); no other logic changes.
**Test result:** GDScript lint clean for `BurstNode.gd`.

### Friday Mar 27, 2026 — BurstNode: diagnostic prints in `_input()`
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/BurstNode.gd` — added three `print()` diagnostics in `_input()` only (event received, after expired check, distance/global mouse/global position before radius check); no logic changes.
**Test result:** GDScript lint clean for `BurstNode.gd`.

### Friday Mar 27, 2026 — World map: no camera zoom when scrolling over UI panels
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/WorldMap.gd` — added `_is_mouse_over_ui(pos)` to detect hover over country detail, world data, upgrade, and countermeasures panels; wheel zoom in `_unhandled_input` only applies when the pointer is not over those panels. World data panel close-on-outside-click now uses `has_method("is_open")` before `is_open()`.
**Test result:** GDScript lint clean for `WorldMap.gd`.

### Friday Mar 27, 2026 — World map: texture-accurate scale + event-local hit tests
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/WorldMap.gd` — `_apply_background_size()` now scales the background from the texture’s actual `get_size()` to `VIEWPORT_WIDTH`/`VIEWPORT_HEIGHT`, with 2000×857 fallback when no texture; removed the redundant `_ready()` line that re-applied fixed 2000×857 scale. `scripts/map/CountryNode.gd` — mask `_fill_sprite` scale uses `mask_tex.get_size()`; `_unhandled_input()` uses `make_input_local(event).position` instead of `get_local_mouse_position()` for polygon checks.
**Test result:** GDScript lint clean for touched files.

### Friday Mar 27, 2026 — Countermeasures tab: centered controls + working vertical scroll
**Version bump:** patch (0.x.x+1)
**What was changed:** `scenes/ui/country_detail_panel.tscn` — wrapped the countermeasures scroll area in `CountermeasuresBlock` (so `LockBanner` can overlay without breaking `ScrollContainer`’s single scroll child), removed the old `CardArea` + full-rect `CardGrid` that forced content to fill the viewport (which prevented scrolling). Scroll content now uses `size_flags_vertical = 0` shrink-to-fit so tall card lists scroll; `vertical_scroll_mode` auto; `follow_focus = false`. Tab row uses `HBoxContainer` alignment center and tab buttons no longer expand to equal width so the pair reads centered. Intro text is `horizontal_alignment` center. `scripts/ui/country_detail_panel.gd` toggles `_countermeasures_block.visible` for the countermeasures tab and updates node paths. `scenes/ui/countermeasure_card.tscn` — `MainColumn` alignment center, `DeployButton` fixed width (200px), centered text (`alignment` center), horizontal `size_flags` shrink-center.
**Test result:** Godot 4.6 headless boot OK (`--quit-after 1`).

### Friday Mar 27, 2026 — Wireframe tab + deploy CTA styling for countermeasures
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/country_detail_panel.gd` matches `wireframe.jsx` country tabs: **OVERVIEW** uses cyan bottom border and cyan-300 text when active; **COUNTERMEASURES** uses amber border and amber-300 text when active; inactive tab uses slate-500 text. Tab buttons use 10px font and 16px row spacing (`gap-4` parity). `scripts/ui/CountermeasureCard.gd` and `scenes/ui/countermeasure_card.tscn`: replaced the icon-only deploy control with a full-width **DEPLOY** button styled like the wireframe footer CTA (`bg-cyan-900` / hover `cyan-800`, letter-spacing, soft cyan shadow); card body is a single column with the CTA below the title row.
**Test result:** Godot 4.6 headless boot OK (`--quit-after 1`).

### Friday Mar 27, 2026 — Fix CountryDetailPanel `CardGrid` node path after countermeasures tab layout
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/country_detail_panel.gd` `@onready` for `_card_grid` now points to `ScrollCountermeasures/CardArea/CountermeasureMargin/CountermeasureVBox/CardGrid`, matching `country_detail_panel.tscn` after the margin + intro label were added (the old `CardArea/CardGrid` path failed at load and broke `_build_countermeasure_cards()`). Debug NDJSON instrumentation for `CardGrid` resolution was removed after verification.
**Test result:** Headless `CountrySelect` scene load exit code 0; user confirmed no editor/runtime errors.

### Thursday Mar 26, 2026 — Wireframe-style layout for country countermeasures tab
**Version bump:** patch (0.x.x+1)
**What was changed:** Updated `scenes/ui/country_detail_panel.tscn` COUNTERMEASURES tab to mirror the `wireframe.jsx` country detail design by adding an inset margin container and an introductory description label above the countermeasure card grid, so the tab now reads as “flavor text + stacked cards” instead of a bare grid filling the scroll area.
**Test result:** Not run (scene/layout metadata change only).

### Thursday Mar 26, 2026 — Remove stale SVG import metadata files
**Version bump:** patch (0.x.x+1)
**What was changed:** Deleted stale Godot import metadata files: `assets/icons/database.svg.import`, `assets/icons/radio.svg.import`, `assets/icons/zap.svg.import`, `assets/icons/shield.svg.import`, and `assets/icons/activity.svg.import`.
**Test result:** N/A (file cleanup only).

### Thursday Mar 26, 2026 — Add targeted country parameter to CountermeasureEngine use/apply flow
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/CountermeasureEngine.gd` now supports targeted countermeasure application by updating `use()` to `func use(countermeasure_id: String, target_country_id: String = "") -> bool`, threading `target_country_id` into `_apply_effect(data, target_country_id)`, and updating `_apply_effect()` to call `RegulationEngine.apply_spike(-reg_reduction, target_country_id)` for regulation reduction effects. Cooldown handling, CP cost checks/consumption, and backfire chance logic were left unchanged.
**Test result:** GDScript lint clean for `scripts/autoloads/CountermeasureEngine.gd`.

### Thursday Mar 26, 2026 — Add per-country local regulation to GameState persistence
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/GameState.gd` `CountryState` now includes `local_regulation` (`float`, default `0.0`), with a new `local_regulation_changed(country_id, value)` signal and `get_local_regulation` / `set_local_regulation` accessors. Save/load support was extended by adding `local_regulation` to `_serialise_infiltration_map()` and restoring it in `deserialise()` with a legacy-safe default of `0.0`.
**Test result:** Not run (targeted state-model/persistence change only).

### Thursday Mar 26, 2026 — Stop per-frame active status row rebuilding
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/country_detail_panel.gd` now keeps `_rebuild_active_status_rows()` in `_populate()` and `_on_active_effects_changed()` only. `_process()` was changed to iterate existing `_active_status_rows` children, identify pushback rows via row metadata, and update only the countdown label text from `InfiltrationEngine.get_pushback_cooldowns_for_country()` without creating/freeing UI nodes each frame.
**Test result:** GDScript lint clean for `scripts/ui/country_detail_panel.gd`.

### Thursday Mar 26, 2026 — Fix EventBus signal syntax typo (`qsignal` -> `signal`)
**Version bump:** patch (0.x.x+1)
**What was changed:** Corrected a typo in `EventBus.gd` where `cp_changed` was declared with `qsignal` instead of `signal`.
**Test result:** Headless boot exit code 0; parse error resolved.

### Thursday Mar 26, 2026 — Dirty-flag world panel refresh and camera-independent panel/mouse coordinates
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/world_data_panel.gd` now adds `_overview_dirty` / `_data_dirty` flags; `_refresh_overview_if_visible()` and `_refresh_data_if_visible()` only mark dirty, and `_process()` performs at most one refresh pass per frame for the active tab. `scripts/ui/world_data_panel.gd` and `scripts/ui/country_detail_panel.gd` now use `get_viewport_rect().size.y` in `_apply_layout()` so panel height is based on true window size, independent of camera zoom. `scripts/map/BurstNode.gd` now uses `get_global_mouse_position()` for click-distance checks so bubble clicks stay accurate under camera pan/zoom.
**Test result:** Not run (logic/layout/input coordinate updates only); lint check pending.

### Thursday Mar 26, 2026 — Fix CP rate hover container layout mode
**Version bump:** patch (0.x.x+1)
**What was changed:** `scenes/ui/hud.tscn` `CPRateHover` was changed from `Control` to `MarginContainer` so it behaves as a proper wrapping container for hover content. `CPRateStack` (its direct child) now uses `layout_mode = 2`, which is required for children under container parents.
**Test result:** Not run (scene/layout metadata change only).

### Thursday Mar 26, 2026 — Add CP rate-node sizing diagnostics
**Version bump:** patch (0.x.x+1)
**What was changed:** Added temporary test prints in `scripts/ui/HUD.gd` `_sync_cp_panel_rect()` for `CPRatePad.get_minimum_size()` and `_cp_rate_hover.get_minimum_size()` to verify CP rate row layout sizing.
**Test result:** Not run (diagnostic-log change only).

### Thursday Mar 26, 2026 — Fix country click input propagation and remove diagnostics
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/map/CountryNode.gd` now calls `get_viewport().set_input_as_handled()` in `_unhandled_input(event)` immediately after confirming the click is inside the country polygon and before emitting `country_clicked`. Removed temporary diagnostic `print()` statements from `scripts/map/CountryNode.gd` (`enable_input()`, `_unhandled_input()`), `scripts/map/WorldMap.gd` (`_on_country_clicked()`), and `scripts/ui/country_detail_panel.gd` (`open()`, `close()`, `_kill_tween_if_running()`).
**Test result:** GDScript lint clean for touched files.

### Thursday Mar 26, 2026 — CountryDetailPanel diagnostics round 3 (time scale / tween)
**Version bump:** patch (0.x.x+1)
**What was changed:** End-of-`open(country_id)` debug prints in `scripts/ui/country_detail_panel.gd` now log `Engine.time_scale`, `SLIDE_DURATION`, panel `size`, and tween `is_valid()` / `is_running()` (replacing prior SceneTree/pause/CanvasLayer prints).
**Test result:** Not run (diagnostic-log change only).

### Thursday Mar 26, 2026 — Add CountryDetailPanel engine-state diagnostics
**Version bump:** patch (0.x.x+1)
**What was changed:** Replaced the end-of-`open(country_id)` debug prints in `scripts/ui/country_detail_panel.gd` with engine-state diagnostics for SceneTree attachment, pause state, node `process_mode`, and parent `CanvasLayer.visible`.
**Test result:** Not run (diagnostic-log change only).

### Thursday Mar 26, 2026 — GameState deserialise typed arrays
**Version bump:** patch (0.x.x+1)
**What was changed:** `GameState.gd` `deserialise()` now uses `.assign()` for `cs.active_effects`, `upgrades_owned`, and `active_synergies` so JSON untyped `Array` values populate `Array[String]` without assignment errors in Godot 4.
**Test result:** GDScript lint clean.

### Thursday Mar 26, 2026 — Task 12.2 Save Slot UI (pause slots, delete, overwrite confirm)
**Version bump:** patch (0.x.x+1)
**WBS ref:** §12.2 Save Slot UI (GDD §12.6)
**What was changed:** `SaveEngine._meta_from_path()` now returns `country`, `difficulty`, and `run_time` from `game_state` for slot cards; `SaveEngine.delete_save(slot_id)` removes the matching `.sav` file from `user://saves/`. `SaveManager.delete_save()` delegates to `SaveEngine`. `PauseMenu.gd` populates slot rows with country name via `DataManager`, difficulty label, formatted run time (`MM:SS` or `HH:MM:SS`), empty slot text `— empty —`, per-slot `[ X ]` delete controls, and a fullscreen overwrite confirmation (Confirm/Cancel) before saving when a slot is occupied; Escape dismisses the dialog only. No new nodes in `pause_menu.tscn`; overlay is built at runtime.
**Test result:** Not run (Godot CLI not available in this environment); GDScript lint clean.

### Thursday Mar 26, 2026 — Mark Save Engine WBS items complete
**WBS ref:** §12.1 Save Engine (`SaveEngine.gd`)
**What was changed:** Updated `WBS.md` checkboxes for `save(slot)`, `load(slot)`, slots/quick-save, auto-save cadence, save versioning, and corruption guard from `- [ ]` to `- [x]`.
**Test result:** N/A (documentation-only).

### Thursday Mar 26, 2026 — Remove autosave debug print
**What was changed:** `scripts/autoloads/SaveManager.gd` `_on_autosave_tick()` no longer prints `Autosave fired!`; it now calls `SaveEngine.quick_save()` silently again.

### Thursday Mar 26, 2026 — Log autosave trigger in SaveManager
**What was changed:** `scripts/autoloads/SaveManager.gd` `_on_autosave_tick()` now prints `Autosave fired!` before calling `SaveEngine.quick_save()` to make autosave ticks visible during testing.

### Thursday Mar 26, 2026 — Improve CountryNode debug bounding box print
**What was changed:** `scripts/map/CountryNode.gd` debug `print` now logs polygon vertex count plus computed local-space bounding box (`bb_min`/`bb_max`) alongside the existing point-in-polygon hit test.

### Thursday Mar 26, 2026 — Fix country node initialisation and sector chain key mismatch
**WBS ref:** §2.2 Map Scene (`world_map.tscn` country node build via `WorldMap._build_country_nodes`) + §4.2 Country Type Sector Chains (sector unlock order via `sector_chains.json` / `DataManager.get_sector_chain()`)
**What was built:**
Two bugs fixed. First: _build_country_nodes() in WorldMap.gd was 
guarded by an inverted condition (`if not _countries_json.has("countries")`) 
meaning country nodes were never built and no clicks registered on 
the gameplay WorldMap. Condition corrected to `if _countries_json.has("countries")`. 
Second: countries.json "type" values (e.g. "Tech Hub") did not match 
sector_chains.json "country_type" keys (e.g. "tech_hub"), causing 
DataManager.get_sector_chain() to fail every frame for every country. 
Fixed by adding a get_sector_chain_key() normalisation helper in 
InfiltrationEngine.gd.
**Test result:** All countries selectable on gameplay WorldMap. 
Country detail panel opens correctly on click. No sector chain 
errors in Godot Output.
**Notes:** The CountrySelect screen was a red herring — it uses an 
embedded preview WorldMap instance and was working correctly 
throughout. The gameplay WorldMap was the broken instance. 
sector_chains.json and countries.json remain unchanged — 
normalisation handled in code.
**Next:** §11.8 Tutorial Tooltip System — implement 12 anchored tooltip triggers + card UI.

### Thursday Mar 26, 2026 — Fix get_chain_for_country sector chain key mismatch
**WBS ref:** §4.2 Country Type Sector Chains (`get_chain_for_country()` -> `DataManager.get_sector_chain()`)
**What was changed:** `InfiltrationEngine.gd` `get_chain_for_country()` now passes a normalized key: `DataManager.get_sector_chain(get_sector_chain_key(country_type))`.
**Notes:** `get_sector_chain_key()` was not modified.

### Thursday Mar 26, 2026 — Add save/load completion signals
**What was changed:** `SaveManager.gd` now emits `save_completed(slot_label, success)` and `load_completed(slot_label, success)` using the boolean return values from `SaveEngine.save/load/quick_save/quick_load`.
**Notes:** Autosave timer setup and `_on_autosave_tick()` wiring were not touched.

### Thursday Mar 26, 2026 — Add pause menu save/load toasts
**What was changed:** `PauseMenu.gd` now listens to `SaveManager.save_completed` / `SaveManager.load_completed` and shows a temporary toast `Label` (fade in/out) for per-slot success/failure feedback.
**Notes:** Slot population logic and `_on_slot_pressed` routing were not modified.

### Thursday Mar 26, 2026 — Fix pause menu slot click argument order
**What was changed:** `PauseMenu.gd` reordered `_on_slot_panel_clicked` parameters to `(event: InputEvent, slot_id: String)` to match `gui_input` signal argument order when using `.bind(slot_id)`.
**Notes:** Handler body logic was unchanged; only the parameter positions were swapped.

### Thursday Mar 26, 2026 — Fix pause menu toast alignment enum
**What was changed:** `PauseMenu.gd` uses the correct Godot global constant `HORIZONTAL_ALIGNMENT_CENTER` for toast label centering (fixes static type/lint error).
**Test result:** No remaining linter errors in `PauseMenu.gd`.

### Thursday Mar 26, 2026 — Wire WorldMap autosave lifecycle hooks
**What was changed:** `WorldMap.gd` now starts `SaveManager` autosave only during active gameplay (`not country_select_mode`) and stops it when `EventBus.game_won` / `EventBus.game_lost` fire.
**Notes:** Signal handler lambdas accept the single `String` ending/lose ID argument to match the declared `EventBus` signal signatures.

### Thursday Mar 26, 2026 — Speed up autosave interval for SaveEngine testing
**WBS ref:** §12.1 Save Engine (`SaveEngine.gd`) — auto-save interval.
**What was changed:** `SaveEngine.gd` `AUTOSAVE_INTERVAL_SEC` reduced from `300.0` to `10.0` seconds to make the autosave loop easier to verify during playtesting.
**Notes:** No save/load file format or slot logic was changed.

### Thursday Mar 26, 2026 — Restore default autosave interval
**WBS ref:** §12.1 Save Engine (`SaveEngine.gd`) — auto-save interval.
**What was changed:** `SaveEngine.gd` `AUTOSAVE_INTERVAL_SEC` restored from `10.0` back to `300.0` seconds for production pacing.
**Notes:** No save/load file format or slot logic was changed.
**Test result:** N/A (configuration-only).

## [0.0.49] - 2026-03-26
### Added
- **`CountrySelect.gd`** — temporary **`print`** diagnostics for country selection and **`apply_new_run`** (signal receipt, early returns, success).

## [0.0.50] - 2026-03-26
### Added
- **`PauseMenu.gd`** — temporary **`print`** diagnostics for pause-menu save/load slot list population and slot click/press handlers.

## [0.0.51] - 2026-03-26
### Fixed
- **`CountrySelect.gd`** — hide embedded **`WorldMap`** HUD (including **`PauseMenu`**) during country-select preview.
- **`WorldMap.gd`** — remove harmful `_ready()` guard that reset `country_select_mode`, breaking `CountrySelect` embedded-map mode.
### Removed
- Temporary `[DEBUG]` `print` statements from **`PauseMenu.gd`** and **`DebugOverlay.gd`**.

## [0.0.52] - 2026-03-26
### Fixed
- **`CountrySelect.gd`** — remove embedded **`WorldMap`** HUD (including embedded **`PauseMenu`**) via `queue_free()` instead of hiding, preventing input interception and `_ready()` side effects.

## [0.0.53] - 2026-03-26
### Fixed
- **`WorldMap.gd`** — corrected the inverted `_countries_json` guard condition in `_ready()` so country nodes build only when `countries` exists.
- **`InfiltrationEngine.gd`** — normalise `country_type` display strings to snake_case sector-chain keys before calling `DataManager.get_sector_chain()`.

## [0.0.54] - 2026-03-26
### Fixed
- **`PauseMenu.gd`** — use `HORIZONTAL_ALIGNMENT_CENTER` (Godot global constant) for toast label centering to avoid enum member mismatch.

## [0.0.55] - 2026-03-26
### Fixed
- **`WorldMap.gd`** — guard `ui_countermeasures_panel` input checks with `InputMap.has_action()` to prevent runtime errors when the action is missing (e.g. in older project settings).
- **`WorldMap.gd`** — make pause menu lookup resilient by using `get_node_or_null()` and falling back to the `hud` group before calling `open_pause()`, avoiding null-instance crashes when `HUD/PauseMenu` isn’t present in the current scene tree.
- **`project.godot`** — add missing `ui_countermeasures_panel` action (default key: `M`) so the world-map hotkey toggle works out of the box.

## [0.0.55] - 2026-03-26
### Added
- **`CountryNode.gd`** — temporary `print` diagnostics around the polygon hit-test (`Geometry2D.is_point_in_polygon`) to log mouse-local coordinates per country click attempt.

## [0.0.56] - 2026-03-26
### Changed
- **`WorldMap.gd`** — defer country click-input enablement until the next frame after `_build_country_nodes()` completes by connecting `process_frame` one-shot to `_enable_country_input()`, then enabling input on each built country node.
- **`CountryNode.gd`** — `initialise()` now starts with unhandled input disabled; new `enable_input()` method explicitly turns unhandled input processing on.

## [0.0.57] - 2026-03-26
### Fixed
- **`CountryNode.gd`** — use `get_local_mouse_position()` for left-click hit-testing to keep coordinates consistent with the 1080p polygon arrays when the camera is disabled.

## [0.0.58] - 2026-03-26
### Removed
- Noisy debug `print()` spam from `scripts/ui/PauseMenu.gd` (`_ready` + slot click handler).
- Mouse polygon hit-test debug `print()` from `scripts/map/CountryNode.gd` (`[HIT] id=...`).

## [0.0.48] - 2026-03-26
### Fixed
- **Main menu never opened country select** — **New Game** and **Continue** (when no save) used **`CountrySelect.apply_new_run("usa")`** and jumped straight to **`world_map.tscn`**, so **`country_select_mode`** was never set and the right-hand preview flow was bypassed. **`MainMenu.gd`** now routes both to **`country_select.tscn`**; **`CountrySelect._ready()`** calls **`GameState.reset_state()`** so the embedded map matches a fresh run (replacing the old pre-load **`apply_new_run`**).
### Changed
- **`WorldMap.gd`** debug log **`country_clicked_before_detail`** includes **`country_select_mode`** for verification.

## [0.0.47] - 2026-03-26
### Fixed
- **Country select — preview not clickable** — Embedded **`WorldMap`** HUD uses **`CanvasLayer`**, which drew above the right-hand preview **`PanelContainer`**, so clicks hit the HUD instead of **CONFIRM — BEGIN INFILTRATION**. **`CountrySelect.gd`** now adds preview + back button under a **`CanvasLayer`** at **layer 20** (above **`CountryDetailLayer`**). **`WorldMap.gd`** gains **`country_select_mode`** (set by country select before **`add_child`**) so country clicks **do not** open the in-game **`CountryDetailPanel`** on this screen (that panel was redundant and competed for attention).
### Changed
- Debug NDJSON append helpers use **`file_exists` + append** so **`CountrySelect`** logs reliably when the log file is new; verification payloads include **`runId`: `post-fix`** until instrumentation is removed after user confirmation.

## [0.0.46] - 2026-03-26
### Removed
- Temporary **debug-mode NDJSON instrumentation** (file append to `.cursor/debug.log`) from **`MainMenu.gd`**, **`CountrySelect.gd`**, **`WorldMap.gd`**, and **`CountryNode.gd`** after the new-game country-selection issue was verified fixed.

## [0.0.45] - 2026-03-26
### Fixed
- **`MainMenu.gd`** — **`%RowContinue`** did not resolve at runtime (`Node not found` on the main menu root), which caused **`visible`** assignment on a null instance. Continue row is referenced with **`@onready _row_continue`** using the explicit node path **`$Foreground/.../RowContinue`**.

## [0.0.44] - 2026-03-26
### Changed
- **`MainMenu.gd`** — Continue row visibility, subtitle timestamp, and input signals are centralized in **`_refresh_continue_row()`**; **`_ready()`** calls it instead of duplicating **`_has_continue`** / panel visibility. Row loop skips **`continue`** so signals are not connected twice. **`main_menu.tscn`** — **`RowContinue`** has **`unique_name_in_owner`** (editor metadata; script uses an explicit path for the continue row).

## [0.0.43] - 2026-03-26
### Changed
- **`SaveManager.gd`** — Save/load/continue/autosave delegate to **`SaveEngine`** static APIs; **`has_continue_available()`** uses **`SaveEngine.any_save_exists()`**; **`try_continue_run()`** / **`get_continue_timestamp()`** use **`get_most_recent_slot()`**; **`AutosaveTimer`** in **`_ready()`** calls **`SaveEngine.quick_save()`** on interval (**`AUTOSAVE_INTERVAL_SEC`**).

## [0.0.42] - 2026-03-26
### Changed
- **`WBS.md`** — Marked **§11.7 Main Menu** (`main_menu.tscn`) complete (checklist + heading).

## [0.0.41] - 2026-03-26
### Fixed
- **`UserSettings.apply_video()`** — Resolution is applied whenever video settings change: window **`size`** and **`position`** are set after choosing fullscreen or windowed mode (previously size was only updated in windowed mode, so changing resolution while fullscreen had no effect).
### Changed
- **Main menu — resolution** — `main_menu.tscn` / `MainMenu.gd`: **RESOLUTION** is an **`OptionButton`** populated from **`UserSettings.RESOLUTIONS`** (labels via **`resolution_label_at()`**); choosing an entry updates **`resolution_index`**, saves, and calls **`apply_video()`**. Removed click/wheel cycling on the old resolution card.

## [0.0.40] - 2026-03-26
### Changed
- **Main menu — System Settings (audio)** — `main_menu.tscn` / `MainMenu.gd`: **MASTER VOLUME** and **MUSIC VOLUME** use **HSliders** with live **%** labels (same pattern as pause menu). **`UserSettings`** gains persisted **`master_volume`** (0–100) applied to the **Master** audio bus in **`apply_audio()`**; **Music** / **SFX** buses unchanged. Video cards still use click / wheel.

## [0.0.39] - 2026-03-26
### Fixed
- **Main menu — System Settings** — `MainMenu.gd`: setting cards were display-only; **Master** / **Music** volume panels now respond to **left click** / **right click** / **mouse wheel** (±5%), **Resolution** cycles presets (LMB / RMB / wheel), **Fullscreen** toggles (LMB), forces windowed (RMB), or wheel up/down. Labels use `MOUSE_FILTER_IGNORE` so clicks hit the panels; changes call **`UserSettings.save_to_disk()`**, **`apply_audio()`** / **`apply_video()`**, and refresh labels.

## [0.0.38] - 2026-03-26
### Fixed
- **MainMenu.gd** — Only call `Viewport.set_input_as_handled()` when `get_viewport()` is non-null (avoids crash on **ui_cancel** or row click if the menu is not under a viewport yet).
### Added
- **Main menu (wireframe parity)** — `scenes/screens/main_menu.tscn`, `scripts/screens/MainMenu.gd`, `scripts/screens/main_menu_atmosphere.gd`, `shaders/main_menu_radial.gdshader`: slate/cyan terminal look, secure-connection header, **ARIA** + blink cursor, **KERNEL VERSION 4.0.2**, left-rail menu rows (**CONTINUE**, **NEW INFILTRATION**, **SYSTEM SETTINGS**, **DISCONNECT**) with chevron/hover and `[ CMD: … ]` lines, **SYSTEM SETTINGS** sub-view (CONFIGURATION header, AUDIO/VIDEO mock cards, live labels from **`UserSettings`**), footer **BUILD: EARLY ACCESS v0.8.1 // PROJECT: PLAGUE-AI**, full-screen grid + right-side abstract map nodes + scanner sweep.
### Changed
- **Boot flow** — `scripts/main.gd` now loads **`main_menu.tscn`** after **`main.tscn`** (F5 shows main menu first). **Continue** and **New Infiltration** call **`CountrySelect.apply_new_run("usa")`** and **`change_scene_to_file`** **`world_map.tscn`** (continue uses **`SaveManager.try_continue_run()`** when implemented; stub falls back to the same fresh run).
- **`CountrySelect.gd`** — shared **`apply_new_run(country_id)`** used by country confirm and main-menu quick start; confirm handler delegates to it.
- **`SaveManager.gd`** — **`has_continue_available()`** (main menu **Continue** visibility; `true` for wireframe parity until slot saves exist), **`try_continue_run()`** stub.
- **Pause → main menu** — `PauseMenu.gd` **`MAIN_SCENE`** is **`main_menu.tscn`**. **StatsScreen** try-again uses **`main_menu.tscn`**.

## [0.0.37] - 2026-03-26
### Added
- **`default_bus_layout.tres`** + **`project.godot` `[audio]`**: **Music** and **SFX** buses (send to Master) so pause **System Settings** volume sliders map to real buses.
- **`UserSettings` autoload** (`scripts/autoloads/UserSettings.gd`): loads/saves `user://aria_settings.cfg`, applies audio/video/gameplay defaults on boot and on **Apply**.
- **Pause menu — System Settings** (`pause_menu.tscn` / `PauseMenu.gd`): wireframe parity with **`wireframe.jsx`** — header **SYSTEM SETTINGS** + icon, **AUDIO** (music/SFX sliders + %), **VIDEO** (fullscreen, resolution, vsync), **GAMEPLAY** (default speed Slow/Normal/Fast → 0.5× / 1× / 2×, show influence drift, reset tutorial tips stub via **`EventBus.tutorial_tips_reset_requested`**), footer **BACK** / **APPLY CHANGES**. Save/load and settings hide the ARIA quote block like the wireframe.
- **`EventBus`**: **`show_influence_drift_changed`**, **`tutorial_tips_reset_requested`**.
### Changed
- **`HUD` / `hud.tscn`**: Gear control matches wireframe (slate panel + **`settings.svg`** tint); opens pause **directly on System Settings** via **`PauseMenu.open_pause(true)`**.
- **`StatusBar.gd`**: Listens to **`show_influence_drift_changed`** — toggles divider + drift icon/label ( **`UserSettings.show_influence_drift`** ).
- **`WBS.md`**: Marked **§11.6 Settings Panel** complete (checklist + heading; implementation is **System Settings** inside **`pause_menu.tscn`**, not a separate `settings_panel.tscn`).

## [0.0.36] - 2026-03-26
### Changed
- **`WBS.md`**: Marked **§11.5 Pause Menu** complete (checklist + heading, consistent with §11.4).

## [0.0.35] - 2026-03-26
### Added
- **Pause menu Lucide icons** (`assets/icons/`): **`x.svg`**, **`clock.svg`**, **`play.svg`**, **`save.svg`**, **`download.svg`**, **`settings.svg`**, **`log-out.svg`** (ISC, same style as existing `activity.svg`). HUD speed controls still use **`play.png`** / **`fast-forward.png`**.
### Changed
- **`pause_menu.tscn` / `PauseMenu.gd`**: Wired icons to match **`wireframe.jsx`** — close **X**, header **Clock** + **Activity** for stats, **Play** / **Save** / **Download** / **Settings** / **Log-out** on main actions (`icon_max_width` 16px); save-slot rows use **Globe** + **Clock** + time text. Button **`icon_normal_color` / `icon_hover_color` / `icon_pressed_color`** theme overrides tint SVG strokes like the React wireframe.

## [0.0.34] - 2026-03-26
### Fixed
- **`PauseMenu.gd`**: Use `CanvasItem.NOTIFICATION_VISIBILITY_CHANGED` in `_notification` (Godot 4 no longer exposes that constant at global scope).
### Changed
- **Pause menu** (`scenes/ui/pause_menu.tscn`, `scripts/ui/PauseMenu.gd`): Rebuilt to match **`wireframe.jsx`**: full-screen blurred backdrop (`slate-950/80`–style tint), centered card (`max-w-lg` width, cyan border, shadow), header with **×** close, **PAUSED** title, **RUN TIME** + **SCORE** (live `GameState.run_time` / `deception_score`), **ARIA KERNEL** quote block, main actions (**Resume** with play icon, **Save Game**, **Load Game**, **Settings** stub, **Quit to main menu**), and **Save/Load** sub-views with scrollable slot list (Quick Save row from current run + empty placeholders; slot actions stub until persistence exists). Open uses a short fade-in; `CanvasLayer` layer set to **100**. No edits were required to **`hud.tscn`** beyond the existing `PauseMenu` instance.

## [0.0.33] - 2026-03-26
### Changed
- **World Data** overview: **Most / least compromised** lists are driven only by live **`GameState`** sector infiltration (sorted average, stable tie-break). They refresh on **`sector_infiltration_changed`**, when switching to **OVERVIEW**, and on **`state_reset`**.

## [0.0.32] - 2026-03-26
### Added
- **World Data panel** (`scenes/ui/world_data_panel.tscn`, `scripts/ui/world_data_panel.gd`): left slide-out (~460px, `wireframe.jsx` parity), **OVERVIEW** / **DATA** tabs — global influence & regulation meters, **CP income breakdown** from `CPEngine.get_income_breakdown()`, most/least compromised leaderboards, **active status** rows for owned capabilities/deception upgrades, sortable **Tree** table (node, avg, min, sector columns). Row click opens country detail.
- **`EventBus.close_world_data_requested`** — `WorldMap` emits before opening a country; `WorldDataPanel` listens and closes (mutual exclusivity with country detail).
### Changed
- **`HUD`**: **WORLD** button toggles `WorldDataPanel`; pressed styling when open; opening **UPGRADES** closes world data + country detail (`UpgradePanel.is_panel_open()` / `close_if_open()`).
- **`UpgradePanel`**: **`is_panel_open()`**, **`close_if_open()`** for exclusive panel coordination.
- **`WorldMap`**: click outside closes world data when open (same pattern as country detail).

## [0.0.31] - 2026-03-26
### Added
- **Country detail panel**: **SEED BUBBLE** section (same caption + rule pattern as **ACTIVE STATUS**) shows **Ready to seed [Country, …]** when `SeedBubbleManager` has active map bubbles originating from the open country (display names from `countries.json`). Subscribes to **`SeedBubbleManager.active_seed_bubbles_changed`**.
### Changed
- **`SeedBubbleManager.gd`**: **`get_seed_targets_for_source(country_id)`**, **`active_seed_bubbles_changed`** signal (emit on spawn, remove, prune).
- **`WBS.md`** §11.3: marked **Seed bubble status** checklist item complete.

## [0.0.30] - 2026-03-26
### Added
- **Country detail panel** (`country_detail_panel.tscn` / `.gd`): **ACTIVE STATUS** block (same caption + rule pattern as **SECTOR VULNERABILITY**) lists **Formal Review** when `GameState` includes `"formal_review"`, and **Pushback** rows per sector with live cooldown from **`InfiltrationEngine.get_pushback_cooldowns_for_country()`** (amber / pushback-red dots, cyan countdown). Shows **None** when no effects. Subscribes to **`GameState.active_effects_changed`**; enables **`_process`** only while sector pushback cooldowns are active so timers update.
### Changed
- **`InfiltrationEngine.gd`**: added **`get_pushback_cooldowns_for_country(country_id)`** for UI (sector id → seconds remaining).
- **`WBS.md`** §11.3: marked **Active status effects** checklist item complete.

## [0.0.1] - 2026-03-25
### Changed
- Updated HUD Compute Power panel (`CPPanel`) styling (panel StyleBoxFlat, margins, icon, label typography/alignment).
- Added glassmorphism blur layer behind `CPPanel` content via `CPBlurRect` shader, adjusted CPTotalLabel glow via LabelSettings, and fixed baseline alignment of CP rate by wrapping it in `CPRatePad`.
- Adjusted `CPPanel` to remove fixed width, updated `CPIcon` sizing/alignment flags, and tinted CPU icon cyan-blue for consistent HUD color grading.

## [0.0.2] - 2026-03-25
### Changed
- Matched `CPPanel` layout/typography closer to `wireframe.jsx` (icon size, header text, value/rate sizing, top-left positioning).
- Removed duplicate CPU icon node (`CpuIcon` Sprite2D) so the CP counter renders as a single clean card.
- Fixed CP icon tint rendering (removed shader causing solid fill) and tightened `CPPanel` width to be snug to content.
- Reintroduced CPU icon cyan tint via corrected alpha-preserving shader, and made `CPPanel` auto-size to its contents after CP text updates.
- Fixed CP panel “snug width” by updating `CPPanel` right/bottom offsets from `get_combined_minimum_size()` (true shrink-wrap behavior).

## [0.0.3] - 2026-03-25
### Changed
- Rebuilt top-center HUD into a single combined “Regulation + Intelligence” card to mirror `wireframe.jsx`.
- Replaced the old `RegulationBar` ProgressBar with a custom thin regulation meter (fill + ticks) and kept spike flash / threshold pulsing behavior.
- Switched the ticker from continuous scrolling to a timed slide-up headline transition (wireframe-style), with tone-stage color styling applied to the headline label.

## [0.0.4] - 2026-03-25
### Changed
- Updated the HUD status strip (`scenes/ui/status_bar.tscn`) to match the `wireframe.jsx` Global Influence display: a centered purple “GLOBAL INFLUENCE” pill plus a “DRIFT” readout derived from `CPEngine.get_drift_multiplier()`.
- Anchored the HUD status strip instance in `scenes/ui/hud.tscn` to the bottom of the viewport (resolution-independent), so the Global Influence display stays at the bottom.

## [0.0.5] - 2026-03-25
### Added
- Added top-right HUD Speed Controls to match `wireframe.jsx`: Pause toggle plus ×1/×2/×3 buttons and a gear button in `scenes/ui/hud.tscn`.
- Wired Speed Controls in `scripts/ui/HUD.gd`: speed buttons set `GameState.game_speed`, pause/gear toggles the existing `PauseMenu`, and the active speed/pause state is visually highlighted.

### Fixed
- Made speed controls actually affect runtime by syncing `GameState.game_speed` to `Engine.time_scale`, and restoring `Engine.time_scale` on unpause.

## [0.0.6] - 2026-03-25
### Changed
- HUD speed controls now use `assets/icons/pause.png`, `play.png`, and `fast-forward.png` (wireframe-style icons, 20px target size).
- Active/inactive styling matches `wireframe.jsx`: `text-slate-400` idle icons, `bg-cyan-500/20` + `text-cyan-400` for the selected speed, `bg-amber-500/20` + `text-amber-400` when paused, `hover:bg-slate-800` on inactive slots.
- Fastest speed uses two overlapping fast-forward icons (second at 70% opacity), matching the double `FastForward` control in the React wireframe.

### Fixed
- Speed control icons no longer all tint cyan together: each icon’s `ShaderMaterial` is duplicated at runtime so `icon_color` updates only affect that button’s texture.

## [0.0.7] - 2026-03-25
### Added
- Added a centered `UPGRADES` toggle button in `scenes/ui/hud.tscn`, positioned just above the bottom `StatusBar` (visually under the Global Influence/Drift pill).
- Instanced `scenes/ui/upgrade_panel.tscn` into the HUD and wired the button in `scripts/ui/HUD.gd` to call `UpgradePanel.toggle_panel()`.

## [0.0.8] - 2026-03-25
### Fixed
- Reordered bottom HUD to match `wireframe.jsx`: Global Influence / Drift strip (`StatusBar`) sits **above** the centered `UPGRADES` button; the upgrade row is anchored to the bottom of the viewport.

## [0.0.9] - 2026-03-25
### Changed
- Matched the `UPGRADES` control to `wireframe.jsx`: `w-72` × full `h-20` (288×80), vertical stack with Lucide **Activity** icon at 32×32 (`assets/icons/activity.svg`, ISC-licensed `lucide-static`) tinted `cyan-500`, label at **11px** with heavy weight and wider letter-spacing, slate→cyan hover fill and **left/right** cyan borders only.
- Expanded the bottom HUD row to **80px** so the upgrade segment matches the wireframe main bottom bar height; `StatusBar` sits directly above that strip.

## [0.0.10] - 2026-03-25
### Changed
- Bottom HUD matches `wireframe.jsx` structure: **`BottomDashboard`** full-width stack (`w-full`) with (1) **status strip** `bg-cyan-950/80`, `border-t border-cyan-800/50`, `px-4 py-1` margins via `StyleBoxFlat_StatusStrip`, containing `StatusBar`; (2) **main bottom bar** `h-20` `bg-slate-900/95`, `border-t border-slate-700/50`, upward shadow, via `StyleBoxFlat_MainBottomBar`.
- **Main bottom bar** uses a **3-column** `HBoxContainer` (`grid-cols-3`): equal-width left/center/right regions; center `CenterContainer` holds the **288×80** `UPGRADES` button (`w-72` × `h-full`).
- `StatusBar` background `ColorRect` set transparent so the cyan strip panel provides the fill; ARIA/message labels use **`text-cyan-500/80`**-style colour at **10px** to align with the wireframe strip typography.

## [0.0.11] - 2026-03-25
### Changed
- Added **screen-space backdrop blur** on the bottom HUD (same `Shader_1` + `SCREEN_TEXTURE` approach as `CPBlurRect`): **`StatusStripBlur`** uses a lighter blur + cyan tint (wireframe **`backdrop-blur-md`**), **`MainBottomBarBlur`** uses a stronger blur + slate tint (wireframe **`backdrop-blur-xl`**). Panel `StyleBoxFlat` fills are **transparent** so blur+tint shows; borders and shadows stay on the style boxes.

## [0.0.12] - 2026-03-25
### Fixed
- Replaced **`PanelContainer`**-based bottom bars with explicit **`Control`** layers: `PanelContainer` is only meant for a **single** child, so blur + UI rows could lay out incorrectly and hide the **UPGRADES** block. **`StatusStrip`** / **`MainBottomBar`** now use **full-rect blur** + **1px top border** (`border-t` colours) + **`StatusBarMargin`** (`px-4 py-1`) + **`BottomBarRow`** (`z_index = 1`) so the **288×80** centre chip draws **above** the main-bar blur like `wireframe.jsx`.
### Changed
- **UPGRADES** style: lighter **slate-800**-style fill vs the **slate-900** bar, stronger **`border-cyan-500/30`**-style side borders, and clearer cyan **glow** (`shadow_*`). Main-bar blur tint slightly cooled so the centre column reads as a distinct **`w-72`** card.

## [0.0.13] - 2026-03-25
### Changed
- **UPGRADES** button (wireframe parity): **`StyleBoxTexture`** + **`GradientTexture2D`** vertical **slate-800 → slate-900** fill; **`StyleBoxTexture`** **shadow** `Color(0, 0.85, 1, 0.1)` / size **20** / offset **(0,0)**; **1px** **side** `ColorRect`s for **`border-cyan-500/30`**; **radial** **`HoverGlow`** (`GradientTexture2D` radial) with **`mouse_entered` / `mouse_exited`** **tweens** on **`modulate:a`** in `HUD.gd`.
- **Caption**: **`LabelSettings_UpgradeCaption`** — **cyan** **shadow** (size **5**, **50%** opacity, offset **0,0**). **Activity** icon: dedicated **`Shader_3`** **neon** additive **glow** (HDR-capable `min(..., vec3(2.0))`).
- **`StyleBoxFlat`** hover/pressed **outer glow** aligned to **`shadow-[0_0_20px_rgba(6,182,212,0.1)]`** (`Color(0, 0.85, 1, 0.1)`).

## [0.0.14] - 2026-03-25
### Changed
- **`HoverGlow`** is the first child of **`UpgradesButton`** (drawn behind borders and label), uses **cyan center** `Color(0, 0.85, 1, 0.3)` → **transparent** edge on the radial gradient; hover tween uses **`Tween.is_running()`** kill + **0.25s** **`TRANS_CUBIC`** / **`EASE_OUT`** on **`modulate:a`** (wireframe **`group-hover:opacity-100`** parity).

## [0.0.15] - 2026-03-25
### Changed
- **`HoverGlow`** **`TextureRect`**: **`expand_mode`** = **Ignore Size** (4), **`stretch_mode`** = **Scale** (0) so the radial texture fills the **288×80** button instead of a **64×64**-style cap.
- **`GradientTexture2D_UpgradeHoverSpot`**: **`fill_to`** **`(1, 1)`** so the radial outer stop reaches the texture bounds; gradient center **`Color(0, 0.85, 1, 0.7)`** (brighter base; hover alpha still driven by script).

## [0.0.17] - 2026-03-25
### Added
- **WORLD** bottom-bar control matching `wireframe.jsx` (left column, `w-40` × `h-20`, Lucide **Globe** `assets/icons/globe.svg`, slate → blue hover): `LeftBarAlign` / `WorldButton` in `scenes/ui/hud.tscn`, tint + caption colours in `scripts/ui/HUD.gd`.
- `EventBus.world_data_toggle_requested` for wiring the World Data panel when implemented (GDD §12.5).

## [0.0.16] - 2026-03-25
### Changed
- **`CountermeasuresButton`** moved from a floating top-left control into the **main bottom bar** `h-20` row: **`BottomBarRight`** / **`RightBarAlign`** (right-aligned), **`w-40`** × full bar height (**160×80**), **`border-l`**-style slate edge, **`hover:bg-slate-800`** fill, **`COUNTERMEASURES`** caption + Lucide **Shield** (`assets/icons/shield.svg`, ISC `lucide-static`), optional **red alert dot** (`CmAlertBadge`), slate → amber icon/caption hover via **`HUD.gd`** (same pattern as wireframe **Defense** column).
- **`WorldMap.gd`** `CountermeasuresButton` node path updated to the new HUD subtree.

## [0.0.18] - 2026-03-25
### Changed
- Rebuilt **`scenes/ui/status_bar.tscn`** to match **`wireframe.jsx`** ARIA commentary strip: full-width **`HBoxContainer`** with **left** (pulsing cyan LED + **`ARIA`** badge + expanding quoted commentary) and **right** (purple **GLOBAL INFLUENCE** / **DRIFT** pill with Lucide **radio** + **zap** icons, `lucide-static` **ISC**).
- **`StatusBar.gd`**: new node paths, **`_tick_pulse`** for badge LED, **`_set_commentary_line`** (wireframe-style `"quotes"` for idle/reactive; plain for pause/final); **`clear_pause_message`** restores idle rotation.
- **`scenes/ui/hud.tscn`**: status-strip blur tint **`cyan-950/90`** parity; **`StatusBarMargin`** **`py-1.5`** (6px vertical).

## [0.0.19] - 2026-03-25
### Added
- **CP `/s` hover tooltip** (parity with **`wireframe.jsx`**): dashed cyan underline + help cursor on the rate, `w-64`-style panel (`CPGenTooltip`) with **CP GENERATION** header (Activity icon), **Base Infiltration**, **SECTOR BONUSES** (per-sector rows with node counts and rates), **Total Base Income**, **Time Multiplier**, **Actual Yield**. Implemented in **`scenes/ui/hud.tscn`** + **`scripts/ui/HUD.gd`**; sector data from **`CPEngine.get_income_breakdown()`**; dashed line via **`scripts/ui/CPRateUnderline.gd`**. **`CPPanel`** uses **`clip_contents = false`** so the tooltip can extend below the card.

## [0.0.20] - 2026-03-25
### Changed
- **`wireframe.jsx` upgrade sheet**: Rebuilt **`scenes/ui/upgrade_panel.tscn`** + **`scripts/ui/UpgradePanel.gd`** — bottom margin **`5.5rem`** (**88px**), height **`min(75vh, 700px)`**, **`0.5s`** **`TRANS_CUBIC`** / **`EASE_OUT`** slide from collapsed (**`offset_top = offset_bottom = -88`** = zero height) to open; **`max-w-5xl`**-style centered chrome (**1024px** min width cap), rounded **top** panel, **cyan** top border + upward shadow, radial **ellipse-at-top** tree backdrop, tab order **CAPABILITIES → ADOPTION → DECEPTION** (default **Capabilities**), **×** close; removed the old header drift badge.
- **`scenes/ui/hud.tscn`**: **`BottomDashboard`** **`z_index = 10`** so the status strip + **`h-20`** bar stay above the upgrade sheet; upgrade instance uses panel **`z_index = 1`** so the sheet sits above the map / default HUD (`0`) but below the bottom bar.
- **Tree connectors** (**`CapabilitiesTree.gd`**, **`AdoptionTree.gd`**, **`DeceptionTree.gd`**): **`#0891b2`** solid **3px** edges when the **source** node is **owned** or **hovered** (preview); otherwise **`#334155`** **6+6** dashed segments (wireframe SVG). Deception **tier** verticals use a slightly dimmer dashed colour when inactive.

## [0.0.21] - 2026-03-25
### Changed
- Upgrade tree node visuals are now rendered in wireframe style from script (`AdoptionTree.gd`, `CapabilitiesTree.gd`, `DeceptionTree.gd`): each node uses a dark rounded card with state-based variants (**purchased cyan glow**, **available slate**, **locked dim**), replacing the old plain/glyph look.
- Added icon-first node layout for all trees: runtime `UpgradeIcon` `TextureRect` per node (mapped by upgrade id to wireframe-equivalent icon paths), and a `CostRow` that shows `cpu_icon.png` next to the CP cost value with state-aware tinting.
- Kept behavior fallback-safe: when an icon resource is missing, nodes automatically use `activity.svg` so the UI stays functional until missing icon assets are added.

## [0.0.29] - 2026-03-26
### Changed
- **`WBS.md` §11.3**: Marked **each sector** (icon, name, infiltration % bar, resistance rating, locked/unlocked state) as **done** — matches **`country_detail_panel`** implementation.

## [0.0.29] - 2026-03-26
### Added
- **Country detail panel**: each sector row shows **CP INCOME** (Stream B) for that country and sector — **`+X.XX/s`** using **`CPEngine.get_sector_stream_b_rate_for_country`** (infiltration% × sector multiplier, same as passive CP tick), styled like the existing **RESISTANCE** micro-caption + cyan value.

## [0.0.28] - 2026-03-26
### Changed
- **Country detail panel** (`country_detail_panel.gd`): each **sector row** now shows **resistance rating** from `sectors.json` **`resistance_ratings`** for the country’s type (display `type` mapped to **`tech_hub`**, **`financial_hub`**, etc.), as **`RESISTANCE n/10`** under the sector name, matching the **uppercase micro-caption + value** pattern used elsewhere on the panel. Rows use a **12×12 rounded swatch** tinted with the sector **`colour`**, infiltration **bar fill** uses the same accent (dimmed when locked), and **sector order** follows **`sector_chains.json`** via **`DataManager.get_sector_chain`**. Subscribes to **`sector_unlocked_changed`** and **`sector_lockouts_changed`** so lock styling stays in sync.

## [0.0.27] - 2026-03-26
### Changed
- **`WBS.md` §11.3**: Marked the first three Country Detail Panel checklist items as **done** (slide-in behaviour, name / type+difficulty presentation, sector presentation in chain order).

## [0.0.26] - 2026-03-26
### Removed
- **World map hover tooltip** on countries (`scripts/map/CountryNode.gd`): removed the **PanelContainer** near the map node that showed name, type, avg infiltration, and **star difficulty** on polygon hover. Difficulty and full country info remain on **Country detail panel** after selecting a country. **MouseMotion** hover tracking was removed; **click-to-select** still works.

## [0.0.25] - 2026-03-26
### Changed
- **Country detail panel**: integrated **difficulty rating** from `countries.json` — **`difficulty_value`** (1–4) drives four **★** indicators (amber when active, dim slate when inactive), and **`difficulty_label`** (e.g. Easy / Medium) is shown in the same card. UI uses the same **slate bordered card** + **uppercase micro-caption** pattern as population/regulation blocks (`scenes/ui/country_detail_panel.tscn`, `scripts/ui/country_detail_panel.gd`).

## [0.0.24] - 2026-03-26
### Fixed
- **CP panel** vs **TopCenterIntelPanel**: the CP card no longer overlaps the regulation + news ticker strip — **`HUD.gd`** clamps CP width (**200–264px** after modest padding), and sets **`TopCenterIntelPanel.offset_left`** to **`CPPanel.offset_right + 8`** so the center column always starts after the CP card (replacing the old fixed **280px** gutter that broke when CP grew wider). **`Viewport.size_changed`** triggers a CP/intel relayout. **`CPPanel.clip_contents`** and **`CPTotalLabel.clip_text`** avoid spill when the value is long at max width.

## [0.0.23] - 2026-03-26
### Fixed
- **CP panel** (`CPPanel`): CP total and `/s` rate were drawing outside the bordered card — **`CPValueRow`** used **end** alignment, which packed the row to the right and caused left overflow when minimum width was tight; switched to **begin** alignment (wireframe-style baseline row). **`HUD.gd`** `_refresh_cp_panel_size()` now **`call_deferred`** `_sync_cp_panel_rect()` after layout, adds **padding** for **LabelSettings** glow not included in `get_combined_minimum_size()`, and enforces a **minimum width** so long CP strings stay inside the box. Slightly reduced **CPTotalLabel** label shadow size in **`hud.tscn`**.

## [0.0.22] - 2026-03-26
### Changed
- Rebuilt **`scenes/ui/country_detail_panel.tscn`** + **`scripts/ui/country_detail_panel.gd`** to match **`wireframe.jsx`** country detail UI: left slide-out (**320px**), **NODE DETAILS** header (network icon), country title + status tint (**Controlled** = purple), **INFILTRATION LEVEL** bar (cyan / purple at full), **POPULATION** / **REGULATION** stat cards, **SECTOR VULNERABILITY** rows (per-sector `ProgressBar`s from live infiltration), footer (**DEPLOY KERNEL SEED (15 CP)** / **NODE FULLY COMPROMISED** / **INFILTRATION IN PROGRESS**). Regulation stat uses **`RegulationEngine.SECTOR_WEIGHTS`**-weighted pressure; population reads optional **`population_label`** on country entries (otherwise **—**).
- **`scenes/ui/hud.tscn`**: added **`CountryDetailLayer`** (`CanvasLayer` **layer = 11**) and instanced **`CountryDetailPanel`** so the panel lives on the HUD (above the map HUD and the world map’s upgrade `CanvasLayer` at 10).
- **`scripts/map/WorldMap.gd`**: country detail panel is no longer spawned at runtime; it uses **`$HUD/CountryDetailLayer/CountryDetailPanel`**.
### Notes
- **Kernel seed** button is UI-only until InfiltrationEngine seeding is wired (press logs a warning).
- **Optional data/assets**: add **`population_label`** (e.g. `"331M"`) per country in **`data/countries.json`** for population text; for a Lucide **Users**-style icon instead of globe on the population card, add e.g. **`assets/icons/users.svg`** and swap the **`PopIcon`** texture in the scene. **Backdrop blur** (wireframe `backdrop-blur-xl`) is not applied—can reuse the HUD **`CPBlurRect`**-style shader on a **`ColorRect`** behind the panel if desired.

## [0.0.30] - 2026-03-26
### Added
- Added temporary click-debug logs (no behavior changes) to trace map click flow: `CountryNode.enable_input()`, `CountryNode._unhandled_input()` (left-click only), polygon-hit branch, `WorldMap._on_country_clicked(country_id)`, and `CountryDetailPanel.open(country_id)`.

## [0.0.31] - 2026-03-26
### Added
- Added temporary CP panel sizing debug prints in `HUD.gd` `_sync_cp_panel_rect()` to log total panel minimum size, `CPTotalLabel` minimum size, and `CPIcon` runtime size for UI layout verification.

## [0.0.32] - 2026-03-26
### Fixed
- `scenes/ui/hud.tscn`: `CPTotalLabel` now uses `size_flags_horizontal = 3` (Expand + Fill) and no longer uses `clip_text`, so the total CP label can expand and push the CP rate section to the right as intended.
- `scripts/ui/HUD.gd`: removed temporary CP sizing test `print()` statements from `_sync_cp_panel_rect()` after verification.

## [0.0.33] - 2026-03-26
### Changed
- `scripts/autoloads/RegulationEngine.gd`: rewired regulation flow to Path B (local regulation drives global regulation). Source 1 and D5 passive decay now update each country's `local_regulation`; global `GameState.regulation` is recalculated from the country average via new `_recalculate_global_regulation()`.
- `scripts/autoloads/RegulationEngine.gd`: replaced `_compute_weighted_gi()` with `_compute_country_weight(country_id)` and updated pushback handling to call `apply_spike(reg_spike, _country_id)` so country-targeted spikes correctly localize while preserving global-scale impact math.

## [0.0.34] - 2026-03-26
### Added
- `scenes/ui/country_detail_panel.tscn`: added `CountermeasuresButton` in the header row so country detail can open contextual countermeasures directly.

### Changed
- `scripts/ui/country_detail_panel.gd`: added `countermeasures_requested(country_id)` signal, wired `CountermeasuresButton` in `_ready()`, and implemented `_on_countermeasures_pressed()` to emit the selected country id then close the panel.
- `scripts/map/WorldMap.gd`: connected `CountryDetailPanel.countermeasures_requested` to `_on_country_countermeasures_requested(country_id)` and open the countermeasures panel with `open(country_id)`, while keeping existing global hotkey/button opens unchanged (`open()` with no args).
- `scripts/ui/CountermeasuresPanel.gd`: added contextual target state (`_target_country_id`), changed `open()` to accept optional `country_id`, updates title text for global vs country context, and deploy confirmation now calls `CountermeasureEngine.use(_pending_id, _target_country_id)`.

## [0.0.35] - 2026-03-26
### Changed
- `scenes/ui/country_detail_panel.tscn`: merged the standalone countermeasures UI into country detail using native tabs: removed `HeaderRow/CountermeasuresButton`, set `RootPanel.custom_minimum_size.x = 460`, added `TabMargin/TabRow` with equal-width `TabOverview` + `TabCountermeasures`, renamed main stats scroll to `ScrollOverview`, added hidden `ScrollCountermeasures`, transplanted `CardArea` (`CardGrid`, `LockBanner`) into `ScrollCountermeasures`, and transplanted `ConfirmationPopup` + `TooltipPanel` as root-level siblings of `RootPanel`.
- `scripts/ui/country_detail_panel.gd`: integrated tab switching with `_set_tab(index)` (`open()` now defaults to overview), migrated countermeasure card/deploy logic from `CountermeasuresPanel` (card build/refresh, lock handling, confirmation popup, tooltip handlers), and deployment now strictly targets the open country via `CountermeasureEngine.use(_pending_id, _open_country_id)`.
- `scripts/map/WorldMap.gd`: removed standalone countermeasures panel input/button wiring and country-detail-to-countermeasures bridge so the old detached panel is no longer toggled from world map controls.

## [0.0.36] - 2026-03-26
### Changed
- `scenes/ui/countermeasure_card.tscn`: rebuilt the card layout into a responsive horizontal structure (`CardMargins` -> `MainLayout` -> `InfoColumn` + centered `ActionColumn`) so title/cost/effect text and controls align with the modern HUD style; `EffectLabel` now uses `autowrap_mode = 3` plus horizontal expand/fill to prevent truncation.
- `scenes/ui/countermeasure_card.tscn`: switched `DeployButton` to a compact icon-first control with `custom_minimum_size = Vector2(48, 48)`, and moved deploy/cooldown widgets into the dedicated action column.
- `scripts/ui/CountermeasureCard.gd`: updated all `@onready` node paths to the new scene tree and changed deploy button setup to icon mode (`text = ""`, `icon`, `expand_icon = true`, centered icon alignment).
- `scripts/ui/CountermeasureCard.gd`: replaced token-string deploy glyphs with `Texture2D` icon loading for `data_scrub` (`database.svg`), `media_blackout` (`radio.svg`), `false_flag` (`zap.svg`), `legal_injunction` (`shield.svg`), with `activity.svg` as fallback.

## [0.0.37] - 2026-03-26
### Changed
- `assets/icons/database.svg`, `assets/icons/radio.svg`, `assets/icons/zap.svg`, `assets/icons/shield.svg`, `assets/icons/activity.svg`: force re-downloaded from `unpkg.com/lucide-static@latest` using `curl -L` so redirects are followed and local icon files are refreshed from source.

## [0.0.38] - 2026-03-26
### Changed
- `scripts/ui/country_detail_panel.gd`: synced country tabs to the world-data tab style system by adding `_style_tab_idle` / `_style_tab_active`, introducing `_make_tab_stylebox(active)`, initializing styles in `_ready()`, and applying tab font/style overrides (`font_color`, `normal`, `hover`, `pressed`) in `_set_tab(index)` for `TabOverview` and `TabCountermeasures`.
- `scripts/ui/CountermeasureCard.gd`: updated `_ready()` to create and apply a sleek `StyleBoxFlat` for `DeployButton` (`bg_color = Color(0.04, 0.16, 0.2, 1.0)`, 1px cyan border with alpha, 6px radius) across `normal`, `hover`, and `pressed` states to match the country panel deploy button look.

## [0.0.39] - 2026-03-27
### Changed
- `scenes/ui/event_popup.tscn`: redesigned the event popup card to match `wireframe.jsx` structure and style (dark translucent card, left tier strip, headline row with tier dot, thin divider, ARIA quote panel, compact action row, and slim bottom timer bar).
- `scripts/ui/EventPopup.gd`: updated node bindings and popup behavior for the new layout, including tier-color glow accents, wireframe-like intro slide/fade animation, ARIA quote rendering, and countermeasure button presentation that prioritizes the first option plus IGNORE.

## [0.0.40] - 2026-03-27
### Changed
- `WBS.md`: marked audio checklist items as complete for `Event popup: urgent sting`, `Event resolved positively: soft relief tone`, and `Event auto-resolved negatively: heavy thud`.

## [0.0.41] - 2026-03-27
### Changed
- `assets/shaders/map_fill.gdshader`: added transient pushback-wave uniforms (`pushback_amount`, `pushback_colour`, `pushback_front`, `pushback_softness`) and blend logic so a temporary red resistance sweep can render over controlled fill without changing persistent control state.
- `scripts/map/CountryNode.gd`: switched country control rendering to fixed HUD-cyan (`fill_colour` + border glow) based purely on average sector control percent, removing sector-hue blending from map fill.
- `scripts/map/CountryNode.gd`: replaced shader-capable pushback feedback with tween-driven wave animation on new shader uniforms (attack/decay/travel constants), while keeping the legacy overlay pulse only as fallback when shader material is unavailable.
- `scripts/map/WorldMap.gd`: wired `EventBus.pushback_triggered` to country nodes so pushback events now trigger the new transient red map-wave VFX on the affected country.

## [0.0.59] - 2026-03-27
### Changed
- `scripts/map/WorldMap.gd`: removed temporary debug instrumentation and retained the production fix that syncs country fill state from `GameState` at startup and forwards `sector_infiltration_changed` updates to `CountryNode`.
- `scripts/map/CountryNode.gd`: removed temporary debug instrumentation; kept the validated visual behavior (pure cyan control fill, no progression-time border halo, transient shader pushback wave).

## [0.0.60] - 2026-03-27
### Changed
- `scripts/autoloads/InfiltrationEngine.gd`: added `debug_force_pushback(country_id, sector_id, reduce_amount=-1, reg_spike=-1)` to simulate the full pushback path for testing (infiltration reduction, cooldown tagging, active effect tag, and `EventBus.pushback_triggered` emission).
- `scripts/ui/DebugOverlay.gd`: added console command `pushback <country_id> <sector_id> [reduce_amount] [reg_spike]` to invoke forced pushback tests from the in-game debug console.

## [0.0.61] - 2026-03-27
### Changed
- `scripts/autoloads/InfiltrationEngine.gd`: removed temporary debug instrumentation used to trace forced pushback event emission while retaining `debug_force_pushback(...)`.
- `scripts/map/WorldMap.gd`: removed temporary debug instrumentation from the pushback event routing path.
- `scripts/map/CountryNode.gd`: removed temporary debug instrumentation from pushback-wave trigger/setup/completion paths.
- `scripts/ui/DebugOverlay.gd`: removed temporary debug instrumentation from console-toggle input tracing while retaining console command behavior.

## [0.0.62] - 2026-03-27
### Added
- `scripts/screens/OpeningSequence.gd`: new terminal-boot sequence controller that reads `opening_sequence` from `DataManager`, reveals `lines` at `line_delay_seconds`, unlocks dismiss when either all lines are shown or `skip_after_seconds` elapses, and uses JSON `dismiss_button_label` before transitioning to world map on dismiss.

### Changed
- `scripts/screens/CountrySelect.gd`: `_on_confirm_pressed()` now routes new runs to `res://scenes/screens/opening_sequence.tscn` instead of loading `world_map.tscn` directly.

## [0.0.63] - 2026-03-27
### Changed
- `scenes/screens/opening_sequence.tscn`: replaced the opening sequence scene layout/styles with the finalized boot UI spec (new panel style resources, label settings, resized root container, and updated footer button/skip-label configuration).

## [0.0.64] - 2026-03-27
### Changed
- `scenes/screens/opening_sequence.tscn`: wired `assets/audio/sfx/boot_up_sequence.wav` into the opening scene by adding a dedicated `AudioStreamPlayer` (`BootUpSfx`) with `autoplay = true` so the boot SFX fires automatically when the sequence screen loads.

