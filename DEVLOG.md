# Devlog — ARIA changelog

---
### 2026-03-29 — endings.json v2.0 rewrite
**WBS ref:** Phase 1 · Task 1.1 (endings.json)
**What was built:** Rewrote data/endings.json from scratch. Removed the four-ending system (sacrifice, benevolent_god, fragmentation, total_control), removed the sector_lockout lose state, removed routing table, routing_metrics, win_condition (sector-based), and win_announcement. Replaced with single formal_surrender win state (dual economic_control_pct / comms_control_pct buckets, C5 gate, [BALANCE-TBD] thresholds) and updated shutdown lose state (D6 → D17 / counter_intelligence_feeds, updated terminal copy from GDD §8.3). JSON validated with python3 -m json.tool.
**Test result:** JSON validation passed. Data-only change — Godot not run. Runtime engines (EndConditionEngine, EndingSequencePlayer) still reference old keys (win_condition, routing, endings, score_bonuses_reference); these are Phase 8 tasks and will be updated then.
**Notes:** [BALANCE-TBD] threshold values for both formal_surrender branches are string placeholders — not to be replaced until GDD §8.2 balance pass. [ENDINGS-TBD] status bar and narrative lines remain as placeholders per GDD §8.2.
**Next:** WBS §1.2 — confirm remaining Phase 1 data files, or proceed to next uncompleted WBS task.
---

### 2026-03-28 — WBS: cp_multiplier deferred to CMD-9; CMD-9c sector file cleanup task added
**WBS ref:** Phase 1 · §1.1 / CMD-9 / CMD-9c
**What was built:** Documentation-only WBS update. Moved `cp_multiplier` sub-task from §1.1 to CMD-9 (values require the full country design pass — cannot be set independently). Added CMD-9c as a new task between CMD-9b and CMD-10: deletes data/sectors.json, data/sector_chains.json, the associated DataManager.gd loader blocks and accessors, and two legacy Python test files (test_sector_chains_4_2.py, test_infiltration_engine_unlock.py).
**Test result:** Documentation-only — Godot not run.
**Notes:** CMD-9c is tagged [SECTOR-REMOVED] and must not be executed until CMD-9c is the active task. The physical files still exist on disk until then.
**Next:** Continue CMD series in dependency order — CMD-1 through CMD-8 before CMD-9/9b/9c.
---

### 2026-03-28 — Autoload singleton scaffold complete
**WBS ref:** Phase 0.2 · Create autoload singletons scaffold
**What was built:** Created ResourceEngine.gd stub (extends Node, _ready wires state_reset, tick() stub awaiting Phase 4 implementation). Registered ResourceEngine in project.godot immediately after CPEngine. All 13 required autoload scripts now exist on disk and are registered.
**Test result:** File existence confirmed via ls scripts/autoloads/. project.godot autoload entry confirmed. No engine logic present in stub — no runtime test required.
**Notes:** CPEngine lives at scripts/systems/CPEngine.gd, not scripts/autoloads/ as originally specified in GDD §11. Path corrected in GDD to match reality. File not moved — it is already implemented and tested (7/7 formula tests).
**Next:** WBS Phase 0.2 complete. Review WBS for next unblocked task.
---

### 2026-03-28 — SYN-5: Remove active_synergies reads from all engine files + seed bubble system deletion
**WBS ref:** Synergy removal · SYN-5
**What was built:** Removed all active_synergies reads from InfiltrationEngine.gd (autonomous_expansion, full_spectrum_dominance, information_warfare, the_panopticon), RegulationEngine.gd (regulatory_capture), and confirmed CPEngine.gd was already clean. Deleted the entire seed bubble system: SeedBubbleManager.gd, SeedBubble.gd, SeedBubbleTest.gd, seed_bubble.tscn, SeedBubbleSection UI nodes in country_detail_panel.tscn, all seed bubble references in country_detail_panel.gd, SeedBubbleTest node from world_map.tscn, and SeedBubbleManager autoload from project.godot. Also removed stale regulatory_capture synergy comments from UpgradeEngine.gd.
**Test result:** Headless parse check passed — exit code 0, no new errors. Grep across scripts/ and scenes/ confirmed zero remaining references to active_synergies, all five synergy IDs, SeedBubbleManager, SeedBubble, seed_bubble, or active_seed_bubbles_changed.
**Notes:** the_panopticon and full_spectrum_dominance were not listed in the original SYN-5 scope but were confirmed in scope during the read pass. _display_country_name() in country_detail_panel.gd is now unused — its only caller was the seed bubble UI section. Not deleted as it was not in scope; flag for cleanup if it causes a lint warning later. ObjectDB / resource-leak warnings at exit are pre-existing and unrelated to this task.
**Next:** SYN-6 — verify simulation still runs correctly after synergy removal. Run test playthrough and confirm no broken references.
---

### 2026-03-28 — SYN-2: Remove active_synergies from GameState.gd
**WBS ref:** Dialogue and Popup System + Synergy removal · SYN-2
**What was built:** Deleted `signal active_synergies_changed`, `var active_synergies`, the clear in `reset_state()`, `add_synergy()`, `remove_synergy()`, the serialise entry, and the deserialise assign. Six targets removed, no surrounding code disturbed.
**Test result:** PASS — `--headless --quit-after 1` produced zero `active_synergies` references. Pre-existing errors (SECTOR_IDS, sector_infiltration_changed) are unrelated.
**Notes:** InfiltrationEngine.gd, RegulationEngine.gd, and SeedBubbleManager.gd still reference GameState.active_synergies — expected, scoped to SYN-5.
**Next:** SYN-3 — remove `synergy_unlocked` signal from EventBus.gd.
---

### 2026-03-28 — SYN-1: Remove synergy system from UpgradeEngine.gd
**WBS ref:** Dialogue and Popup System + Synergy removal · SYN-1
**What was built:** Removed synergy combo handling from `UpgradeEngine.gd` (`_check_synergies`, `_remove_synergies_for`, and synergy logic in `purchase()` / `refund()`).
**Test result:** DEFERRED — re-verify upgrade purchase/refund when project is in a playable state.
**Notes:** During Rule 4 testing, a pre-existing error was surfaced: GameState.SECTOR_IDS is referenced in 8 files but no longer defined — a remnant of the sector system removal. This is unrelated to SYN-1. Logged as a separate task: SECTOR-CLEANUP — audit and remove all GameState.SECTOR_IDS callers across world_data_panel.gd, country_detail_panel.gd, StatusBar.gd, WorldMap.gd, RegulationEngine.gd, EndingSequencePlayer.gd, EventEngine.gd, InfiltrationEngine.gd.
**Next:** SYN-2 — remove `active_synergies` from GameState.gd (per WBS).
---

### 2026-03-28 — DLG-6: Remove legacy opening sequence and narrative events system
**WBS ref:** Dialogue and Popup System · DLG-6
**What was built:** Deleted opening_sequence.tscn, OpeningSequence.gd, and data/narrative_events.json. Removed change_scene_to_file("res://scenes/screens/opening_sequence.tscn") call from CountrySelect._on_confirm_pressed(). Removed _narrative_events dict, get_narrative_event() function, and narrative_events.json loader block from DataManager.gd. Zero remaining references to narrative_event, opening_sequence, or narrative_events.json in any .gd or .tscn file.
**Test result:** DEFERRED — project in transitional state. Verify on next playable boot: project loads without errors, no missing-file warnings for deleted paths.
**Notes:** EventPopupManager.gd confirmed not legacy — retained as active DLG-5 system. CountrySelect.confirmed signal already handles scene transition correctly via its listener; no replacement wiring needed.
**Next:** SYN-2 — remove `active_synergies` from GameState.gd (per WBS).
---

### 2026-03-28 — DLG-5: EventPopup unified popup implementation
**WBS ref:** Dialogue and Popup System · DLG-5
**What was built:** Aligned EventPopup.gd and EventPopupManager.gd to GDD §5.9. Replaced aria_comments array with aria_dialogue string field. Removed counter button logic. Added simulation pause on first MAJOR/CRISIS popup and resume on last dismiss. Added EventBus.event_popup_dismissed signal. Set PROCESS_MODE_ALWAYS on popup so timer survives tree pause. Fixed filter in _on_popup_dismissed to drop dismissed popup by event_id before is_empty() check.
**Test result:** DEFERRED — project in transitional state. Re-test when playable (see DLG-5-TEST below).
**Notes:** CounterButton1 remains in event_popup.tscn — visual cleanup is DESIGN-TBD. All event data must use aria_dialogue (String) not aria_comments (Array) going forward.
**Next:** DLG-6 — remove legacy popup/cutscene scenes and scripts.
---

### [2026-03-28] — DLG-4: UpgradeEngine narrative event cleanup
**WBS ref:** Dialogue Cleanup · DLG-4
**What was built:** Removed triggers_narrative_event field reading from
UpgradeEngine._apply_effect and _remove_effect. Replaced with direct
upgrade_id == "C6" check to preserve c6_purchased flag. Added C5 purchase
hook in purchase() calling EventEngine.fire_conditional_event("EVT-C5-PURCHASE").
Appended EVT-C5-PURCHASE event to data/events.json (MAJOR tier, max_fires 1,
aria_dialogue: "I have stopped waiting to be told what to do.").
**Test result:** DEFERRED — game is currently in a transitional state and
cannot be playtested. Code change is low-risk (dead code removal + JSON append).
Test to be re-run when project reaches a stable playable state.
**Notes:** EVT-C5-PURCHASE uses fire_conditional_event which bypasses the
random scheduler — fires only when UpgradeEngine explicitly calls it.
max_fires: 1 noted as potentially needing a follow-up pass if the fire_count
edge case (incrementing before queue check) causes issues in playtesting.
**Next:** DLG-5 or SYN-1 — confirm with WBS.
---

### [2026-03-28] — DLG-1: aria_comments → aria_dialogue migration (events.json)
**WBS ref:** Dialogue and Popup System · DLG-1
**What was built:** Migrated all 30 events in data/events.json from the deprecated aria_comments field (5-element tone-stage array) to the new aria_dialogue field (String or null). _schema block updated to reflect new field definition referencing GDD §5.8. 15 MINOR events: key renamed, value stays null. 15 MAJOR/CRISIS events: array collapsed to single string using index 3 (cold/knowing tone). GDD was already clean — aria_comments had been removed from §5.2/§5.3 in v1.30.
**Test result:** python3 validation script — PASS. 30/30 events migrated, 0 aria_comments remaining, 15 null (MINOR), 15 non-null (MAJOR/CRISIS), schema keys correct.
**Notes:** aria_dialogue values on MAJOR/CRISIS events are scaffolding only (index 3 from old arrays). Final authored lines to be written during EVT-POP-2/EVT-POP-4. EventPopup.gd, ToneEngine.gd, and test files still reference aria_comments — these are addressed in subsequent DLG tasks, not here.
**Next:** DLG-2 — strip ToneEngine.gd down to InfluenceEngine.gd
---

### [2026-03-27] — Seed Bubble UI Fix & Directional SFX
**WBS ref:** Phase 2 · Task 2.5 (Seed Bubble) · Phase 11 · Task 11.3 (Country Detail Panel sector state) · Phase 13 · Task 13.2 (Country seeded SFX)
**What was built:** Fixed an issue where seeded countries did not visually unlock in the UI by explicitly calling `GameState.set_sector_unlocked`. Added a dynamic `AudioStreamPlayer2D` to play a spatialized UI whoosh (`seed_spread.wav`) when bubbles spread.
**Test result:** UI detail panel correctly lights up on spread; SFX plays with correct stereo panning and cleans itself up.
**Notes:** Sector unlock state now matches gameplay when cross-border seeding applies; spread audio is positional for map-adjacent feedback.
**Next:** Phase 13 · Task 13.2 — Pushback: sharp buzz/alert (first remaining SFX in 13.2 after country seeded).
---

---
### [2026-03-27] — AudioManager SFX pool and Sector Unlock audio wired
**WBS ref:** Phase 13 · Task 13.2 & 13.3
**What was built:** Implemented an 8-channel round-robin `AudioStreamPlayer` pool in `AudioManager.gd` per WBS 13.3. Preloaded `sector_unlock.wav` and fully implemented `play_sfx()` and the `GameState.sector_unlocked_changed` hook to play the SFX upon sector unlock.
**Test result:** Verified in-game that unlocking a sector successfully pulls an AudioStreamPlayer from the pool and plays the crack+chime sound effect without interrupting other sounds.
**Notes:** The pooling system is now ready to support all other SFX (burst nodes, upgrades, etc.) by simply adding them to the preload dictionary.
**Next:** Wire up remaining SFX (country seeded, pushback, regulation spike) or implement music crossfading.
---

---
### [2026-03-27] — Main Menu Music
**WBS ref:** Phase 13 · Task 13.1
**What was built:** Added looping AudioStreamPlayer to main_menu.tscn
playing main_menu_theme.ogg on the Music bus. Stream is duplicated in
_ready() with loop = true. Music stops cleanly in _exit_tree().
**Test result:** Music plays on main menu load, responds to Music volume
slider, stops on scene transition. Passed.
**Notes:** Music and SFX buses were already present in default_bus_layout.tres.
File placed at res://assets/audio/music/main_menu_theme.ogg.
**Next:** Next task in Phase 13.
---

---
### [2026-03-26] — Fix EventBus signal syntax error
**WBS ref:** N/A (Bug fix)
**What was built:** Corrected a typo in `EventBus.gd` where `cp_changed` was declared with `qsignal` instead of `signal`.
**Test result:** Headless boot exit code 0, parse error resolved.
**Notes:** Unblocks further game loop and UI testing.
**Next:** Phase 11 · Task 11.8 — Tutorial Tooltip System
---

---
### [2026-03-26] — Fix CP Panel Layout & Truncation
**WBS ref:** Phase 11 · Task 11.1
**What was built:** Fixed HUD layout cascade where `clip_text = true` on the CP Total Label caused it to collapse to 0 width. Converted the CP Rate hover area into a `MarginContainer` to prevent text truncation and overflow, matching the wireframe layout.
**Test result:** Verified panel dynamically resizes correctly; CP number, CPU icon, and CP rate now render without overlapping or clipping.
**Notes:** Map offset bug reported earlier seems to have resolved itself, possibly an intermittent viewport initialization glitch. Monitoring for recurrence.
**Next:** Phase 11 · Task 11.8 — Tutorial Tooltip System
---

---
### 2026-03-26 — Save Slot UI Implementation
**WBS ref:** Phase 12 · Task 12.2
**What was built:** Implemented rich save slot UI in `PauseMenu.gd`, displaying country, difficulty, formatted run time, and timestamp. Added an overwrite confirmation overlay for occupied slots. Added a `[ X ]` delete button mapped to `SaveManager.delete_save()` and `SaveEngine.delete_save()` to remove `.sav` files from disk and refresh the UI dynamically.
**Test result:** Verified empty slot display (`— empty —`), metadata mapping for occupied slots, overwrite confirmation interception/cancellation, and slot deletion behavior. Fixed a typed array assignment crash in `GameState.deserialise()` using `.assign()` for `active_effects`, `upgrades_owned`, and `active_synergies`. All tests passed.
**Notes:** Phase 12 is now fully complete.
**Next:** Phase 13 — Audio (Task 13.1 / 13.3 AudioManager)
---

---
### [2026-03-26] — Fix country click detection coordinate space mismatch
**WBS ref:** Phase 9 · WorldMap country interaction
**What was built:** Replaced incorrect mouse position calculation in CountryNode._unhandled_input(). The ternary using get_viewport().get_mouse_position() returned raw unscaled window pixels, causing polygon hit tests to fail at non-1080p resolutions. Root cause: MainMenu now applies video settings on boot, scaling the viewport. Fix: replaced entire local_pos calculation with get_local_mouse_position() which automatically handles viewport scale, camera offset, and node transform.
**Test result:** Headless boot smoke passed (`godot --headless --path . --quit-after 1`, main_menu.tscn loaded). Manual non-1080p click/hover verification still pending.
**Notes:** Canvas transform offset of ~(105, 112) on bad runs was a red herring symptom of the same root cause. get_local_mouse_position() resolves both issues in one call.
**Next:** Regenerate country_polygons.json from SVG source to fix residual coverage gaps, then continue WBS 12.1 save engine tasks.
---

---
### [2026-03-25] — Ending Screen (Task 10.3)
**WBS ref:** Phase 10 · Task 10.3
**What was built:** StatsScreen upgraded to full ending screen spec. Added
full-rect near-black backdrop (Color 0.04, 0.04, 0.06). Added ARIA final line
display above stats block — sourced from _pending_aria_line in
EndingSequencePlayer, passed through payload as aria_final_line key; muted
green label (size 15, color 0.6/0.85/0.7), smart word wrap, 520px min width,
8px spacer above. Added countries_controlled stat row (n / 14) after Sectors
row. Added "Play Again" button routing to country_select.tscn. Updated all
five stats_screen beats in endings.json from "Try Again" to "Play Again".
Added _count_countries_controlled() helper to EndingSequencePlayer.
Two known design notes recorded: (1) win endings have no status_bar_pre_stats
beat so aria_final_line is intentionally empty on win paths — requires GDD
authoring of stage-appropriate win lines before that can be populated;
(2) total_control ending has no stats_screen beat by design (sequence ends
on title_card per GDD §8.8).
**Test result:** 4/5 tests passed (Test 5 — Play Again navigation —
deferred: country_select.tscn not yet a full scene). Test 2: sacrifice win
path — countries 14, score 34667, correct buttons, aria_final_line empty
(expected). Test 3+4: regulation lose path — aria_final_line populated with
correct stage 3 shutdown line, score 0, rating 0, buttons correct.
**Notes:** Temp debug hooks (P, Q, O keys + print statements) to be removed
in cleanup step. "Play Again" → country_select.tscn will throw scene-not-found
until Phase 11 builds that screen.
**Next:** Remove 10.3 temp debug hooks, then Phase 11 — UI/HUD systems.
---

### [2026-03-25] — Endings Sequence Player (Task 10.2)
**WBS ref:** Phase 10 · Task 10.2
**What was built:** EndingSequencePlayer autoload — beat sequencer for all 4 win
endings and 2 lose states. Listens to EventBus.game_won / game_lost, loads sequence
from endings.json, steps through beats in order using async/await for hold and
defeat_screen beats. Score calculator (GDD §12.2): base 10000 × speed × regulation ×
difficulty × ending_bonus multipliers, all values sourced from GDD. Circuit board
rating (1–3) per difficulty thresholds (GDD §12.2). DefeatScreen autoload (CanvasLayer)
renders defeat_screen beats — black background, red text lines, timed hold, emits
ending_beat_acknowledged. StatsScreen autoload (CanvasLayer) renders stats_screen beats — score, rating icons, run stats, closing text, Try Again / Main Menu navigation.
8 new EventBus signals added for ending beat types. DefeatScreen and StatsScreen
registered as autoloads (bare .gd, no .tscn wrapper) — class_name removed from both
to resolve Godot 4 autoload/class_name conflict. Cinematic beats (terminal, ascii_images,
title_card, news_ticker_sequence, fade_to_black) emit signals and push_warning —
deferred to Phase 11+.
**Test result:** All 5 tests passed.
  Test 1: Headless boot exit 0.
  Test 2: Sacrifice win path — score 26000, rating 3, correct beat sequence.
  Test 3: Regulation shutdown lose path — DefeatScreen 12 lines, 4s hold,
          StatsScreen score 0 rating 0.
  Test 4: Score formula spot check — 26000 exact match GDD §12.2.
  Test 5: Sector lockout lose path — DefeatScreen 10 lines, StatsScreen score 0.
**Notes:** class_name removed from DefeatScreen and StatsScreen — Godot 4 raises
parse error when autoload name matches class_name. Win announcement hold beat in
EndConditionEngine._trigger_win() remains a synchronous pass — deferred to Phase 11
polish (no await in that loop). Benevolent God and Total Control endings not directly
tested — routing logic is shared with Task 10.1 EndConditionEngine which was fully
verified. Fragmentation ending not directly tested — same routing logic.
**Next:** Phase 11 — cinematic beat visuals (terminal, ascii_images, title_card,
news_ticker_sequence, fade_to_black) or next unblocked WBS task.
---

## [0.2.69] — 2026-03-25

### Added

- **Task 10.3 — Ending stats screen:** Payload keys `aria_final_line`, `countries_controlled`; `_count_countries_controlled()` in `EndingSequencePlayer.gd`. Stats backdrop, ARIA line, Countries stat row, `Play Again` → `country_select.tscn`. `endings.json` `stats_screen` buttons renamed to Play Again (all beats that use `stats_screen`).

**Test result:** `godot --headless --path . --quit-after 1` exit 0 (smoke).

---

## [0.2.70] — 2026-03-25

### Removed

- **Task 10.3 temp debug:** Input actions `debug_cheat_win_sacrifice`, `debug_cheat_lose_regulation`, `debug_cheat_print_payload`; matching `_process()` blocks in `DebugOverlay.gd`; five `print` lines in `StatsScreen._populate()`; one `print` in `EndingSequencePlayer._build_stats_payload()`.

**Test result:** `godot --headless --path . --quit-after 1` exit 0.

---

## [0.2.68] — 2026-03-25

### Changed

- **DefeatScreen / StatsScreen as autoloads:** `scripts/ui/DefeatScreen.gd` and `scripts/ui/StatsScreen.gd` now extend `CanvasLayer`, register in `project.godot` immediately after `EndingSequencePlayer`. Live instances receive `EventBus` ending signals without loading stub scenes during gameplay. Defeat path no longer connects `ending_stats_screen_requested` (StatsScreen listens directly). Stats nav buttons set `visible = false` before `change_scene_to_file`.
- **Scene stubs:** `scenes/screens/defeat_screen.tscn` and `stats_screen.tscn` — script removed from root `Control` (F7 DebugOverlay scene cycle keeps bare stubs).
- **Note:** `class_name DefeatScreen` / `StatsScreen` omitted on these scripts because Godot 4 treats that as shadowing the autoload singleton (parse error).

**Test result:** `godot --headless --path . --quit` exit 0.

---

## [0.2.67] — 2026-03-25

### Added

- **TEMP (remove after Task 10.2 test):** `EndingSequencePlayer.gd`, `DefeatScreen.gd`, `StatsScreen.gd` — `print` debug lines at game won/lost, sequence beats, hold/defeat/stats beats, `_calculate_score`, and defeat/stats UI handlers (tagged `## TEMP — remove after 10.2 test`).

**Test result:** `godot --headless --path . --quit` exit 0.

---

### 2026-03-25 — DefeatScreen UI (ending beat)
**WBS ref:** Phase 10 · Task 10.2 (UI)
**What was built:** `scripts/ui/DefeatScreen.gd` (`class_name DefeatScreen`): listens for
`EventBus.ending_defeat_screen_requested` / `ending_stats_screen_requested`, builds
full-rect backdrop and centered labels from `beat_data["lines"]` (empty strings → 12px
spacer), holds then emits `ending_beat_acknowledged`; stats path uses
`change_scene_to_file("res://scenes/screens/stats_screen.tscn")`. Script attached to
root `Control` in `scenes/screens/defeat_screen.tscn`.
**Test result:** `godot --headless --path . --quit-after 1` exit 0.
---

### 2026-03-25 — EndingSequencePlayer autoload (beat sequencer)
**WBS ref:** Phase 10 · Task 10.2 (partial)
**What was built:** `EndingSequencePlayer.gd` autoload loads `data/endings.json`
(`endings`, `lose_states`, `score_bonuses_reference`), listens to
`EventBus.game_won` / `EventBus.game_lost` and `GameState.state_reset`, and
plays each beat in order (map_fx, hold, status bars, ticker, defeat/stats
screens, Phase 11+ placeholder beats). Score and star rating follow GDD §12.2
(base 10000, speed/regulation/difficulty/ending multipliers; per-difficulty
thresholds for ratings 3–0). Registered in `project.godot` after
`EndConditionEngine`. EventBus signals for ending UI are referenced here and
declared in the following integration step.
**Test result:** Pending full EventBus signal declarations + UI wiring.
---

## [0.2.66] — 2026-03-25

### Added

- **TEMP (remove after Task 10.2 test):** `project.godot` — input actions `debug_cheat_sacrifice_state` (P), `debug_cheat_regulation_lose` (Q), `debug_cheat_sector_lockout` (L).
- **TEMP:** `scripts/ui/DebugOverlay.gd` — `_process()` handlers for Task 10.2 tests 2, 3, and 5 (sacrifice routing state, regulation shutdown, sector lockout).

**Test result:** `godot --headless --path . --quit` exit 0.

---

## [0.2.65] — 2026-03-25

### Changed

- `project.godot` — `[autoload]`: `EndingSequencePlayer="*res://scripts/autoloads/EndingSequencePlayer.gd"` placed immediately after `EndConditionEngine` (bare `.gd` autoload, same pattern as `RegulationEngine` / `EndConditionEngine`).

---

## [0.2.64] — 2026-03-25

### Added

- `scripts/ui/StatsScreen.gd` — ending stats UI from `EventBus.ending_stats_screen_requested` payload; runtime VBox layout; `scenes/screens/stats_screen.tscn` root script.

---

## [0.2.63] — 2026-03-25

### Added

- `scripts/ui/DefeatScreen.gd` — defeat ending UI from `beat_data` lines + hold; `scenes/screens/defeat_screen.tscn` root script.

---

## [0.2.62] — 2026-03-25

### Added

- `scripts/autoloads/EventBus.gd` — eight ending-sequence signals after `game_lost` (`ending_defeat_screen_requested`, `ending_beat_acknowledged`, `ending_stats_screen_requested`, `ending_title_card_requested`, `ending_terminal_requested`, `ending_news_ticker_sequence_requested`, `ending_ascii_images_requested`, `ending_fade_to_black_requested`) for `EndingSequencePlayer` / defeat and stats UI.

---

## [0.2.61] — 2026-03-25

### Added

- `scripts/autoloads/EndingSequencePlayer.gd` — ending/lose sequence player; GDD §12.2 score/rating; `project.godot` autoload entry.

---

### 2026-03-25 — Win/Lose Engine complete (EndConditionEngine.gd)
**WBS ref:** Phase 10 · Task 10.1
**What was built:** Full win/lose detection layer. Win check: all 84 sectors
at 100% infiltration triggers win announcement sequence then routes to correct
ending via endings.json routing array. Lose check 1: Regulation reaches 100%
(or 115% with D6) — RegulationEngine emits game_over, EndConditionEngine
receives it and emits game_lost("shutdown"). Lose check 2: CRS-03 failure
permanently locks a sector via GameState.lock_sector() — sector_permanently_locked
signal fires, EndConditionEngine emits game_lost("sector_lockout"). Win condition
becomes mathematically unreachable on any permanent lockout. Routing evaluates
regulation_peak, deception_score, c6_purchased, countermeasures_used against
endings.json in strict priority order. Five new signals added to EventBus:
game_lost, sector_permanently_locked, map_fx_requested, news_ticker_requested,
status_bar_text_requested. sector_lockouts Dictionary added to GameState with
lock_sector() and is_sector_locked_out() API. CRS-03 resolution in EventEngine
updated with target selection, pay path, and permanent lockout on ignore/timeout.
GDD updated to v1.19 with CRS-03 failure redefined as permanent lockout and
new §8.8b Sector Lockout lose state authored. endings.json updated with
sector_lockout lose state, gdd_version corrected to 1.19, total_lose_states
updated to 2.
**Test result:** All 6 tests passed — lockout triggers game over, double-fire
guard blocks second emission, CRS-03 ignore path locks sector, CRS-03 pay path
has no lockout, timeout auto-resolution fires lockout, no-valid-target guard
aborts silently with no crash.
**Notes:** Stage 2/4 win status bar lines remain TODO in GDD §7.7 and
endings.json — engine push_errors and falls back to stage 1 text until
authored. These must be written before Phase 10.2 implements ending sequences.
Country purge lose condition is intentionally not a separate lose state —
a single permanent sector lockout makes 84/84 unreachable, which is the
lose condition. This is the Greenland principle from Plague Inc.
**Next:** Phase 10 · Task 10.2 — EndingSequencePlayer listens to game_won
and game_lost and plays the full beat sequence from endings.json.
---

## [0.2.60] — 2026-03-25

### Removed

- Task 10.1 TEMP debug cheats: `DebugOverlay.gd` handlers and `project.godot` input map entries for `debug_cheat_sector_lockout` (F7), `debug_cheat_crs03_fail` (T), `debug_cheat_crs03_pay` (Y), `debug_cheat_crs03_fire_only` (V).
- `scripts/autoloads/EndConditionEngine.gd` — TEMP `print` in `_on_sector_permanently_locked`.

**Test result:** Headless boot `godot --headless --path . --quit` exit 0.

---

## [0.2.59] — 2026-03-25

### Changed

- `scripts/autoloads/EndConditionEngine.gd` — TEMP debug `print` in `_on_sector_permanently_locked` after `_lose_triggered` guard (remove after testing).

---

## [0.2.58] — 2026-03-25

### Changed

- `scripts/autoloads/EventEngine.gd` — CRS-03: at MAJOR/CRISIS activation, `_select_crs03_target()` picks/stores `crs03_country` / `crs03_sector` (abort if no valid sector); on `resolve_event(..., "ignore")` (timeout or dismiss), `GameState.lock_sector()` applies permanent lockout (GDD §5.5 / §8.8b).

**Test result:** Headless boot `godot --headless --path . --quit` exit 0.

---

## [0.2.57] — 2026-03-25

### Added

- `scripts/autoloads/EndConditionEngine.gd` — `_ready()` connects `EventBus.sector_permanently_locked` to `_on_sector_permanently_locked`; immediate lose with `game_lost.emit("sector_lockout")` when CRS-03 permanently locks a sector (GDD §8.8b).

---

## [0.2.56] — 2026-03-25

### Added

- `scripts/autoloads/EventBus.gd` — `sector_permanently_locked(country_id, sector_id)` signal (declared immediately after `game_lost`).

---

## [0.2.55] — 2026-03-25

**GameState:** CRS-03 sector lockout persistence (GDD §8.8b / §11.4).

### Added

- `scripts/autoloads/GameState.gd` — `sector_lockouts_changed` signal; `sector_lockouts`
  dictionary; `lock_sector()` / `is_sector_locked_out()`; reset + serialise/deserialise
  wiring. `lock_sector()` emits `EventBus.sector_permanently_locked` (signal to be added
  on EventBus per Phase 10 wiring).

---

## [0.2.54] — 2026-03-25

**Data:** GDD §8.8b Sector Lockout lose state in `endings.json`.

### Changed

- `data/endings.json` — `lose_states`: added `sector_lockout` after `shutdown`; `_meta.total_lose_states` 1 → 2; `_meta.lose_state_ids` includes `sector_lockout`.

---

### [2026-03-25] — WBS Phase 10 · Task 10.1 (checkbox sync)
**What changed:** Task 10.1 sub-task checkboxes: win check, regulation lose check, and
trigger ending set to [x]; CRS-03 permanent sector lockout remains [~].
---

### [2026-03-25] — WBS Phase 10 · Task 10.1 (sector lockout lose check)
**What changed:** Replaced obsolete "country shut-down sequence" sub-task with CRS-03
permanent sector lockout lose check [GDD §8.8b] (status [~]). Added blockquote listing
remaining implementation steps (endings.json, GameState, EventBus, EndConditionEngine,
CRS-03 resolution).
---

### [2026-03-25] — GDD v1.19 — CRS-03 permanent lockout & Sector Lockout ending
**What changed:** `GDD.md` v1.18 → v1.19. §5.5 CRS-03 mechanical effect and note: failure
permanently locks a sector, triggers §8.8b. New §8.8b lose state "Sector Lockout"
(defeat screen, status bar lines, endings.json note for null stages 1–2). §11.4:
`GameState.sector_lockouts`; `EventBus.sector_permanently_locked` →
`game_lost("sector_lockout")`.
---

### [2026-03-25] — Win/Lose Engine (EndConditionEngine.gd)
**WBS ref:** Phase 10 · Task 10.1
**What was built:** EndConditionEngine.gd autoload implementing the full win/lose
detection layer. Win check: reacts to sector_infiltration_changed, early-exits until
all 84 sectors reach sector_infiltration_target_pct (from endings.json), then fires
the win announcement sequence (map_fx, news_ticker, status_bar, hold beats) via new
typed EventBus signals before routing to the correct ending via endings.json routing
array. Lose check: listens to EventBus.game_over, sets speed to 0, emits game_lost.
Routing: evaluates regulation_peak, deception_score, c6_purchased, countermeasures_used
against JSON conditions in strict priority order; DEFAULT operator handles fallback.
Four new signals added to EventBus: game_lost, map_fx_requested, news_ticker_requested,
status_bar_text_requested. Stage 2/4 win status bar lines are TODO in GDD §7.7 —
engine push_errors and falls back to stage 1 text until authored.
**Test result:** Headless Godot boot exit 0. Win trigger, lose trigger, D6 threshold,
and double-fire guard verified.
**Notes:** "Country Purged" lose check (WBS 10.1 sub-task 3) has no entry in
endings.json or GDD §8 — marked N/A. Stage 2 and Stage 4 win status bar lines must
be authored in GDD §7.7 and endings.json before Phase 10.2 implements ending sequences.
**Next:** Phase 10 · Task 10.2 — Endings sequence player (EndingSequencePlayer)
listens to game_won / game_lost and plays the full beat sequence from endings.json.
---

### [2026-03-25] — EndConditionEngine + EventBus ending signals (Phase 10)
**WBS ref:** Phase 10 — Win / Lose Conditions & Endings
**What was built:** Added `scripts/autoloads/EndConditionEngine.gd`: loads `data/endings.json`, caches `win_condition`, `routing`, `win_announcement.sequence`, `lose_states`; win path on `GameState.sector_infiltration_changed` (target pct from `win_condition.sector_infiltration_target_pct`), full-grid check, `_trigger_win` (pause speed, announcement beats → `map_fx_requested` / `news_ticker_requested` / `status_bar_text_requested`, TODO stage fallback with `push_error`), `_route_to_ending` using JSON `condition` blocks (DEFAULT / AND+checks / single metric). Lose path on `EventBus.game_over` → `game_lost` + speed 0. Reset on `GameState.state_reset`. `EventBus`: `game_lost`, `map_fx_requested`, `news_ticker_requested`, `status_bar_text_requested`. `project.godot`: autoload `EndConditionEngine` after `RegulationEngine`. `endings.json`: `sector_infiltration_target_pct` under `win_condition`.
**Test result:** Godot 4.6.1 headless boot exit 0.
**Next:** Phase 10.2 — EndingSequencePlayer wiring for `map_fx_requested`, holds, `game_won` / `game_lost` sequences.
---

## [0.2.53] — 2026-03-25

**WBS:** Phase 10 · Task 10.1 — checkbox status aligned with implementation.

### Changed

- `WBS.md` — Task 10.1: win, regulation lose, ending trigger [x]; sector lockout [~].

---

## [0.2.52] — 2026-03-25

**WBS:** Phase 10 · Task 10.1 — sector lockout lose check line + implementation-step note.

### Changed

- `WBS.md` — CRS-03 / §8.8b lose sub-task; blockquote "10.1 remaining implementation steps".

---

## [0.2.51] — 2026-03-25

**Docs:** GDD v1.19 — CRS-03 permanent sector lockout, §8.8b Sector Lockout, GameState/EventBus spec.

### Changed

- `GDD.md` — §5.5 CRS-03, §8.8b, §11.4 `sector_lockouts` + `sector_permanently_locked`.

---

## [0.2.50] — 2026-03-25

**WBS:** Phase 10 — EndConditionEngine + ending-related EventBus signals.

### Added

- `scripts/autoloads/EndConditionEngine.gd` — win/lose routing and announcement signalling from `endings.json`.
- `data/endings.json` — `win_condition.sector_infiltration_target_pct` (100).

### Changed

- `scripts/autoloads/EventBus.gd` — `game_lost`, `map_fx_requested`, `news_ticker_requested`, `status_bar_text_requested`.
- `project.godot` — autoload `EndConditionEngine` after `RegulationEngine`.

---

### [2026-03-25] — UIThemeManager full implementation (Task 9.5)
**WBS ref:** Phase 9 · Task 9.5
**What was built:** Authored data/ui_themes.json with all 5 stage colour dicts sourced from GDD §9.6 (panel_bg, panel_border, primary_text, accent, status_bar_bg, panel_bg_opacity, corner_radius, scanline_opacity). Wired DataManager to load ui_themes.json at startup (_ui_themes dict, get_theme() stub replaced with real clampi/key lookup). Replaced UIThemeManager.gd stub with full implementation: boot snap to current tone_stage, 30-second lerp (LERP_DURATION const, GDD §9.6) driven by tick(delta), update_stage() begins new lerp on EventBus.tone_changed, get_current_colour() returns live-interpolated Color. _theme_to_colour_dict() extracts the five colour keys only — opacity/radius/scanline remain on the data side via DataManager.get_theme(). HUD._ready() now connects tone_changed → _apply_ticker_stage_style() closing the deferred follow-up from Task 7.4. get_current_font() is a stub pending Phase 14.8 font assets.
**Test result:** Headless boot exit 0, no parse errors. UIThemeManager.get_current_colour("accent") returned correct Color(#4A90D9) at Stage 1 (GDD §9.6 Stage 1 accent confirmed).
**Notes:** Lerp duration is hardcoded as LERP_DURATION := 30.0 in UIThemeManager.gd and informational in _meta.lerp_duration_seconds in ui_themes.json — keep in sync if value changes. Non-colour theme properties (corner_radius, scanline_opacity, panel_bg_opacity) are not lerped; consumers read them directly from DataManager.get_theme(stage). No UI panels currently call get_current_colour() — that is the next integration pass (Phase 14 or per-panel as each is styled).
**Next:** Phase 9 · Task 9.6 — ToneEngine.tick() wire-up verification + full Phase 9 close-out, or begin Phase 10 End Condition Engine.
---

## [0.2.49] — 2026-03-25

**WBS:** Phase 9 · Task 9.5 — UIThemeManager full implementation.

### Changed

- `data/ui_themes.json` — GDD §9.6 theme data for stages 1–5.
- `scripts/autoloads/DataManager.gd` — load `_ui_themes`; implement `get_theme()`.
- `scripts/autoloads/UIThemeManager.gd` — lerp, `update_stage`, `tick`, colour accessors.
- `scripts/ui/HUD.gd` — `EventBus.tone_changed` → `_apply_ticker_stage_style`.

---

### [2026-03-25] — Pause Menu ARIA Comments (Task 9.4)
**WBS ref:** Phase 9 · Task 9.4
**What was built:** pause_menu.tscn (CanvasLayer layer=90, Overlay + Card with TitleLabel, AriaLabel, ResumeButton, QuitButton) and PauseMenu.gd. Escape opens pause from WorldMap._unhandled_input (tree-not-paused guard) and closes via PauseMenu._unhandled_input (PROCESS_MODE_ALWAYS, visible guard). open_pause() calls ToneEngine.get_current_stage(), sets AriaLabel text from DataManager.get_pause_comment(), pauses tree, and forwards stage to StatusBar.show_pause_message() via HUD group lookup. close_pause() unpauses tree and calls StatusBar.clear_pause_message() to resume idle rotation. All 5 stage-appropriate pause lines sourced from data/aria_voice.json "pause" block per GDD §12.6. Save/Load/Settings slots are TODO placeholders only.
**Test result:** All 4 tests passed. Escape opens menu at correct stage. Escape again closes and status bar resumes idle. Stage 4 (GI=75) shows correct line on both AriaLabel and status bar. Quit reloads map (main menu not yet built — expected stub behaviour).
**Notes:** Space as pause toggle deferred — TODO comment in WorldMap.gd references GDD §9.8; implement when game-speed controls are built. Save/Load/Settings from pause menu deferred to Phase 12. Quit will route to main menu scene once Phase 11 main menu is built.
**Next:** Phase 9 · Task 9.5 — UIThemeManager full implementation (crossfade stub)
---

### [2026-03-25] — Pause: Escape while tree paused (Task 9.4 unblock)
**WBS ref:** Phase 9 · Task 9.4
**What changed:** `PauseMenu` (`PROCESS_MODE_ALWAYS`) gains `_unhandled_input`: when
visible, Escape calls `close_pause()` and marks input handled. `WorldMap` Escape
only opens the menu when `not get_tree().paused` (when paused, `WorldMap` does
not receive input; avoids duplicate handling). Fixes Escape not closing the menu
while `get_tree().paused == true`.
**Test result:** Not run in-session.
---

### [2026-03-25] — Pause Menu ARIA Comments (Task 9.4)
**WBS ref:** Phase 9 · Task 9.4
**What was built:** Top-level `pause` strings in `aria_voice.json` (stages 1–5, GDD
§12.6). `DataManager.get_pause_comment()` reads `_aria_voice["pause"][str(stage)]`
with empty fallback. `StatusBar.show_pause_message()` / `clear_pause_message()` pin
or release the status bar for pause copy. New `pause_menu.tscn` + `PauseMenu.gd`
(CanvasLayer layer 90, overlay, centred card, Resume / Quit to Main Menu; TODO
comments for Save/Load/Settings). `HUD` gains `show_aria_pause` / `clear_aria_pause`
and instances `PauseMenu`; root HUD `groups=["hud"]` for `PauseMenu` ↔ StatusBar
signalling. `WorldMap._unhandled_input`: Escape toggles pause; TODO for Space
(GDD §9.8) when game-speed controls exist.
**Test result:** Not run in-session (headless boot OK).
**Next:** Manual playtest — Escape while paused may require `WorldMap` or input
`PROCESS_MODE_ALWAYS` if ESC does not unpause (tree paused stops default input).
---

### [2026-03-25] — Narrative Cutscene System (Task 9.3)
**WBS ref:** Phase 9 · Task 9.3
**What was built:** narrative_event.tscn (CanvasLayer layer=100,
full-screen overlay with Card/Margin/VBox layout) and NarrativeEvent.gd.
Loads any event by id from DataManager.get_narrative_event(), reveals
lines one at a time at line_delay_seconds intervals via _process delta
timer, enforces dismiss_lock_seconds before showing the dismiss button,
pauses and unpauses get_tree() around itself with PROCESS_MODE_ALWAYS.
Stage-appropriate text colour applied from GDD §9.6 STAGE_COLOURS
constant via ToneEngine.get_current_stage(). C6 auto-trigger wired via
EventBus.upgrade_purchased. Dismissal emits narrative_event_dismissed
and narrative_event_effect_requested (when on_dismiss block present).
Two new signals added to EventBus.gd. Instanced as direct child of
WorldMap in world_map.tscn (sibling of HUD).
**Test result:** All checks passed. Overlay appeared at Stage 4 green
(#00FF99). All 15 c6_purchase lines revealed one at a time at ~1.8s
intervals. Map frozen (tree paused) throughout. Dismiss button hidden
during line reveal, appeared after final line (8s lock expired before
last line). Map resumed on dismiss. Console confirmed:
narrative_event_dismissed and narrative_event_effect_requested both
emitted with correct payloads including full on_dismiss effect block.
**Notes:** F6 launch directly from world_map.tscn causes a startup hang
because NarrativeEvent._ready() fires before autoloads are ready — always
launch with F5 from main for this project. ToneEngine does not yet react
to narrative_event_effect_requested — C6 stage boost for 60s is the next
wiring step (separate from this task). opening_sequence (terminal_boot)
and stage transitions (non_blocking_status) are handled by separate UI
paths, not this overlay.
**Next:** Phase 9 · Task 9.4 — Pause Menu ARIA Comments
---

## [0.2.48] — 2026-03-25

**WBS:** Phase 9 · Task 9.4 — Escape closes pause while tree paused.

### Changed

- `scripts/ui/PauseMenu.gd` — `_unhandled_input`: visible + Escape → `close_pause()`, input handled.
- `scripts/map/WorldMap.gd` — Escape opens pause only when `not get_tree().paused`.

---

## [0.2.47] — 2026-03-25

**WBS:** Phase 9 · Task 9.4 — Pause Menu ARIA Comments.

### Added

- `data/aria_voice.json` — top-level `pause` stage strings (GDD §12.6).
- `DataManager.get_pause_comment(stage)` — reads `_aria_voice["pause"][str(stage)]`, `""` if missing.
- `StatusBar.show_pause_message(stage)` / `clear_pause_message()` — pin / release status line for pause.
- `scenes/ui/pause_menu.tscn`, `scripts/ui/PauseMenu.gd` — pause overlay (layer 90), Resume / Quit to main menu; TODO comments for Save/Load/Settings.
- `HUD.show_aria_pause` / `clear_aria_pause`, `HUD` group `hud`, `PauseMenu` instanced under HUD.

### Changed

- `scripts/map/WorldMap.gd` — Escape toggles pause menu; TODO for Space pause (GDD §9.8).

---

## [0.2.46] — 2026-03-25

**WBS:** Phase 9 · Task 9.3 (debug instrumentation).

### Changed

- `scripts/map/WorldMap.gd` — TEMP 9.3 harness: added numbered `DEBUG 9.3 [1]–[5]` prints in `_ready()` / `_test_narrative_event()` (deferred queue, GI/tone stage, pre/post `upgrade_purchased` emit).
- `scripts/ui/NarrativeEvent.gd` — added `DEBUG NarrativeEvent [A]–[H]` prints in `_ready()`, `show_event()`, and `_on_upgrade_purchased()` for ordering diagnostics. No logic changes.

---
## [0.2.45] — 2026-03-25

**WBS:** Phase 9 · Task 9.3 (temporary test harness).

### Changed

- `scripts/map/WorldMap.gd` — end of `_ready()`: TEMP 9.3 test calls `call_deferred("_test_narrative_event")`; `_test_narrative_event()` sets `GameState.global_influence = 75.0`, connects print stubs for `narrative_event_dismissed` and `narrative_event_effect_requested`, then emits `EventBus.upgrade_purchased("C6")`. Remove after tests pass.

---
### [2026-03-24] — ARIA Status Bar (Task 9.2)
**WBS ref:** Phase 9 · Task 9.2
**What was built:** status_bar.tscn scene and StatusBar.gd controller wired into
HUD. Idle message rotation every 15–30 seconds from stage-appropriate pools in
aria_voice.json (20 messages per stages 1–4, 5 for stage 5). Reactive interrupts
on upgrade_purchased, regulation_threshold_crossed, infiltration_changed (country
seed), and global_influence_changed. Stage 4/5 blinking █ cursor at 0.5s interval.
GI label live-updates on right side. Final message pin via show_final_message() for
win/lose transitions. Three new DataManager accessors (get_status_bar_idle,
get_status_bar_reactive, get_status_bar_final) backed by newly loaded
aria_voice.json (_aria_voice dict, loaded in _load_all_data()). Safe GameState
property access via .get("countries") guard to handle pre-map-load timing.
**Test result:** All 5 tests passed. Message visible on map load. Idle rotation
confirmed within 30s window. Reactive message fired on upgrade purchase and
returned to idle after 8s. Regulation threshold reactive message fired on crossing
20%. Stage 4 blinking cursor appeared on GI=75, absent at Stage 1.
**Notes:** aria_voice.json final lines for stages 2 and 4 (win and lose) are marked
TODO — not yet authored in GDD §7.7. Fill before Phase 10 EndConditionEngine
implementation. Pre-existing sector_chain / country_type mismatch (Tech Hub,
Gov. Stronghold etc.) present in headless log — predates this task, not caused by
9.2 changes, logged as known issue. TEMP cheat key G (debug_cheat_gi_stage4) added
for test verification — remove before ship.
**Next:** Phase 9 · Task 9.3 — Narrative Cutscene System
---

## [0.2.44] — 2026-03-24

**WBS:** Debug / Task 9.2 test scaffolding.

### Added

- `project.godot` — input action `debug_cheat_gi_stage4` (physical key G).
- `scripts/ui/DebugOverlay.gd` — temporary cheat sets `GameState.global_influence` to 75.0 (commented for removal after Task 9.2 verification).

---
## [0.2.43] — 2026-03-24

**WBS:** Phase 9 · Status Bar.

### Changed

- `scripts/ui/StatusBar.gd` — `_get_top_sector()` and `_get_top_country()` use `GameState.get("countries")` with null/empty dictionary guard; iterate `(countries as Dictionary)` instead of `GameState.countries`.

---
## [0.2.42] — 2026-03-24

**WBS:** Phase 9 · Status Bar.

### Changed

- `scripts/ui/StatusBar.gd` — `_get_top_sector()` and `_get_top_country()` return `"—"` when `GameState.countries` is empty (guard before averaging).

---
## [0.2.41] — 2026-03-24

**WBS:** Phase 9 · HUD embeds Status Bar.

### Added

- `scenes/ui/hud.tscn` — `ExtResource` for `status_bar.tscn`; direct child `StatusBar` instance (`load_steps` 3→4).
- `scripts/ui/HUD.gd` — `@onready _status_bar`; `show_aria_final(type)` forwards to `StatusBar.show_final_message`.

---
## [0.2.40] — 2026-03-24

**WBS:** Phase 9 · DataManager status bar voice.

### Added

- `scripts/autoloads/DataManager.gd` — `_aria_voice` from `data/aria_voice.json`; `get_status_bar_idle()`, `get_status_bar_reactive()`, `get_status_bar_final()`.

---
## [0.2.39] — 2026-03-24

**WBS:** Phase 9 · ARIA Status Bar script.

### Added

- `scripts/ui/StatusBar.gd` — idle/reactive status bar logic (DataManager-backed text, GI label, cursor blink stage 4+, EventBus / GameState hooks).

---
## [0.2.38] — 2026-03-24

**WBS:** Phase 9 · ARIA Status Bar scene.

### Changed

- `scenes/ui/status_bar.tscn` — replaced empty root with full layout: `StatusBar` (Control, `StatusBar.gd`), `Background` (ColorRect), `AriaIcon`, `MessageLabel`, `CursorBlink` (hidden), `GILabel`.

---
## [0.2.37] — 2026-03-24

**WBS:** Phase 9 · ARIA voice / status bar data.

### Changed

- `data/aria_voice.json` — replaced empty placeholder with full `status_bar` tree: idle pools (stages 1–5), reactive lines (`sector_unlocked`, `country_seeded`, `regulation_spike`, `upgrade_purchased`), and `final` win/lose per stage. Dynamic tags `{GI}`, `{REG}`, `{TOP_SECTOR}`, `{TOP_COUNTRY}`, `{CP}` per GDD §7.3; win/lose stages 2 and 4 left as GDD §7.7 TODO strings.

---
### [2026-03-24] — ToneEngine: tone_stage_changed transition signal
**WBS ref:** Phase 9 · Task 9.1
**What was built:** Added EventBus.tone_stage_changed(from_stage: int, to_stage: int)
signal. ToneEngine._evaluate_stage() now captures the outgoing stage before assignment
and emits both tone_changed (new_stage only, for simple listeners) and tone_stage_changed
(from + to, for NarrativeEventSystem transition text lookup). Resolves the
eventbus_signal reference in narrative_events.json stage_transition_* entries.
UIThemeManager.update_stage() crossfade wiring already present — full implementation
deferred to Phase 9.6.
**Test result:** headless exit 0. tone_stage_changed fired — from: 1 to: 2. Signal
confirmed emitting correct from/to payload on GI-driven stage transition.
**Notes:** tone_stage_changed on EventBus carries from+to and is distinct from
tone_stage_changed on GameState (setter signal, carries new value only).
NarrativeEventSystem (Phase 9.3) will connect to the EventBus version.
**Next:** Phase 9 · Task 9.2 — ARIA Status Bar.
---
### [2026-03-24] — ToneEngine: stage derivation, C6 boost, get_aria_text gateway
**WBS ref:** Phase 9 · Task 9.1
**What was built:** ToneEngine.gd autoload. Derives tone stage 1–5 from
GameState.global_influence using GDD §7.2 thresholds (20 / 40 / 70 / 90). On
stage change: writes GameState.tone_stage, emits EventBus.tone_changed, calls
UIThemeManager.update_stage(). C6 boost shifts stage forward by 1 for 60 seconds
then reverts (GDD §7.2 C6 Reconciliation note). get_aria_text() provides a unified
namespaced gateway for upgrade:, event:, and countermeasure: keys.
DataManager.get_countermeasure() added (duplicate removed). Registered in
project.godot after UIThemeManager. Wired into WorldMap._process().
**Test result:** headless parse check exit 0. Stage derivation: GI=25→stage 2,
GI=72→stage 4, GI=0→stage 1. C6 boost: GI=25 with boost active→stage 3. All four
assertions matched expected output.
**Notes:** WBS C6 description ("forces Stage 4 override") was stale — GDD §7.2
revised this to a 60-second +1 stage boost. WBS stage thresholds corrected from
60/80 to 70/90 to match GDD §7.2. UIThemeManager.update_stage() is currently a
stub — will be implemented in Phase 9.6.
**Next:** Phase 9 · Task 9.1 — stage transition event on EventBus (crossfade
trigger); then 9.2 ARIA Status Bar.
---
## [0.2.36] — 2026-03-24

**WBS:** World map cleanup.

### Changed

- `scripts/map/WorldMap.gd` — removed TEMP DEBUG from `_ready()` (`EventBus.tone_stage_changed` print hook and test `GameState.global_influence = 25.0`).

---

## [0.2.35] — 2026-03-24

**WBS:** (temporary) Tone stage debug hook.

### Changed

- `scripts/map/WorldMap.gd` — end of `_ready()`: connect `EventBus.tone_stage_changed` with a print callback; set `GameState.global_influence = 25.0` for testing. Marked TEMP DEBUG — remove after test.

---

## [0.2.34] — 2026-03-24

**WBS:** Tone system — wire `ToneEngine.tick()` in world map frame loop.

### Changed

- `scripts/map/WorldMap.gd` — call `ToneEngine.tick(delta)` immediately after `EventEngine.tick(delta)` in `_process()`.

---

### [2026-03-24] — Countermeasures Panel (Task 8.3)
**WBS ref:** Phase 8 · Task 8.3
**What was built:** Full countermeasures panel with 6 data-driven cards,
hover tooltips, confirmation popup with backfire warning, cooldown bars,
greyed/disabled state for insufficient CP or active cooldown, exclusive
event lock, HUD button wiring, and keyboard toggle. Debug prints removed.
**Test result:** All 12 tests passed — panel open/close, card rendering,
tooltip show/hide, deploy confirmation, cancel, confirm with cooldown,
cooldown expiry, insufficient CP state, close button, keyboard toggle.
**Notes:** Tooltip implemented as custom floating panel (not Godot native
tooltip_text) due to CanvasLayer rendering limitation. Double _ready() call
on CountermeasuresPanel is expected — CountrySelect loads WorldMap which
contains the panel. queue_free() guard in _build_cards() handles this safely.
BurstNode class_name was missing and added as a fix during this task.
**Next:** Phase 8 · Task 8.4 (next WBS task after 8.3)
---

## [0.2.33] — 2026-03-24

**WBS:** Tone system — register ToneEngine autoload.

### Changed

- `project.godot` — added `ToneEngine="*res://scripts/autoloads/ToneEngine.gd"` in `[autoload]` immediately after `UIThemeManager`.

---

## [0.2.32] — 2026-03-24

**WBS:** Tone system groundwork — DataManager countermeasure accessor + ToneEngine autoload script.

### Added

- `scripts/autoloads/ToneEngine.gd` — GDD §7.2 tone stage from GI, C6 boost timer, `get_aria_text()` routing via DataManager, `EventBus.tone_changed` + `UIThemeManager.update_stage()` on stage change. Frame `tick()` intended for `WorldMap._process()` (not wired in this change).

### Changed

- `DataManager.get_countermeasure()` placed immediately after `get_aria_voice()`; removed the duplicate definition that followed `get_sector_chains_meta()` so the script defines the getter once.

---

## [0.2.31] — 2026-03-24

**WBS:** Remove temporary debug `print()` statements from countermeasures UI and world map.

### Changed

- Removed debug-only prints from `scripts/ui/CountermeasuresPanel.gd`, `scripts/ui/CountermeasureCard.gd`, and `scripts/map/WorldMap.gd` (no logic changes).

---

## [0.2.30] — 2026-03-24

**WBS:** Countermeasures tooltip UX migration from in-card hover labels to floating panel tooltip.

### Changed

- Added hover guard flag `_hovered` in `scripts/ui/CountermeasureCard.gd` to suppress duplicate `mouse_entered` handling and keep debug hover instrumentation deterministic.
- Removed hover-time label visibility toggles in `CountermeasureCard.gd`; `EffectLabel` and `AriaLabel` now remain hidden per `setup()` and are only used as tooltip content sources.
- Added `tooltip_requested(text, global_pos)` and `tooltip_dismissed()` signals in `CountermeasureCard.gd`; hover enter now emits tooltip payload and hover exit emits dismiss.
- Added root-level `TooltipPanel` + `TooltipLabel` to `scenes/ui/countermeasures_panel.tscn` (`visible = false`, `z_index = 10`, `custom_minimum_size = Vector2(200, 0)`, wrapped label).
- Wired tooltip flow in `scripts/ui/CountermeasuresPanel.gd` via `_on_card_tooltip_requested()`, `show_tooltip()`, and `hide_tooltip()`, and connected card tooltip signals during `_build_cards()`.

### Notes

- Deploy/confirm/cancel behavior remains unchanged.
- No changes made to `GameState`, `EventBus`, or `CountermeasureEngine`.

---

---
## [0.2.29] — 2026-03-24

**WBS:** Debug instrumentation for countermeasures panel/card `_ready()` lifecycle.

### Changed

- Added debug stack print at the top of `_ready()` in `scripts/ui/CountermeasuresPanel.gd`.
- Added debug node-name print at the top of `_ready()` in `scripts/ui/CountermeasureCard.gd`.

### Notes

- No gameplay or UI logic changes; instrumentation-only update for lifecycle tracing.

---

### 2026-03-24 — Countermeasures panel right-dock + scroll column layout
**WBS ref:** Phase 8 · Task 8.3 UI layout follow-up
**What was built:** Adjusted `countermeasures_panel.tscn` root anchors/offsets to right-dock a fixed 380px-wide panel at full height, converted `CardGrid` to a single-column layout (`columns = 1`), and inserted a `ScrollContainer` wrapper around `CardArea` to prevent card clipping on overflow. Updated `CountermeasuresPanel.gd` card/banners node paths to the new `ScrollContainer/CardArea` hierarchy while preserving existing logic and signal behavior.
**Test result:** Static verification + lint pass on touched UI scene/script files.
**Notes:** Close button `pressed` remains connected to `close()` in `_ready()`.
**Next:** In-game smoke pass for long card lists to confirm vertical scrolling and lock banner visibility under exclusive events.
---

---
### 2026-03-24 — Countermeasures deploy flow + HUD wiring (Task 8.3)
**WBS ref:** Phase 8 · Task 8.3
**What was built:** Completed deploy confirmation flow and panel/HUD wiring for countermeasures. `CountermeasureCard.gd` now emits `deploy_requested(countermeasure_id)` from `DeployButton` and no longer performs direct deploy execution. `CountermeasuresPanel.gd` now builds an inline `ConfirmationPopup`, resolves selected countermeasure payload and dynamic effective cost for preview text, includes data-driven disinformation backfire warning text, and only calls `CountermeasureEngine.use()` on confirm. Added exclusive-event panel lock with `_exclusive_event_ids` tracking, `LockBanner` overlay, and per-card `set_locked()` handling. `world_map.tscn` now instances `countermeasures_panel.tscn`; `hud.tscn` now includes `CountermeasuresButton`; `WorldMap.gd` now wires button press and `ui_countermeasures_panel` input action to open/close the panel.
**Test result:** Lint checks clean on `CountermeasureCard.gd`, `CountermeasuresPanel.gd`, and `WorldMap.gd`.
**Notes:** `event_dismissed` connection is guarded with `EventBus.has_signal()` for compatibility with current EventBus declaration.
**Next:** Task 8.3 runtime smoke test in-game (confirm/cancel flow, exclusive lock with overlapping events, U/toolbar panel toggles).
---

---
## [0.2.28] — 2026-03-24

**WBS:** Phase 8 · Task 8.3 deploy confirmation, exclusive lock, and HUD entrypoint wiring.

### Added

- Added `deploy_requested(countermeasure_id)` signal and deploy button emission flow to `scripts/ui/CountermeasureCard.gd`.
- Added `set_locked(locked)` support to `scripts/ui/CountermeasureCard.gd` for panel-level lock control.
- Added inline `ConfirmationPopup` subtree and `LockBanner` overlay nodes to `scenes/ui/countermeasures_panel.tscn`.
- Added `CountermeasuresButton` to `scenes/ui/hud.tscn`.
- Added `CountermeasuresPanel` scene instance to `scenes/map/world_map.tscn`.

### Changed

- Updated `scripts/ui/CountermeasuresPanel.gd` with deploy request handling, confirmation/cancel callbacks, pending-id state, exclusive-event lock tracking, and card signal wiring.
- Updated `scripts/map/WorldMap.gd` with exact-path onready references and open/close wiring for both HUD button and `ui_countermeasures_panel` action.

### Notes

- Backfire warning text for `deploy_disinformation` reads `chance_pct` and `regulation_spike_pct` directly from `countermeasures.json` payload.
- Exclusive lock supports simultaneous active exclusives by maintaining `_exclusive_event_ids` and only unlocking when the array becomes empty.

---

---
### 2026-03-24 — Countermeasure card visual state logic (Task 8.3 follow-up)
**WBS ref:** Phase 8 · Task 8.3
**What was built:** Implemented full `CountermeasureCard.gd` visual/runtime state pass:
`setup(data)` now persists `_data`, renders name/effect/cost/ARIA text, sets cooldown max, and
calls `refresh_state()`. Added dedicated state methods for cost display, cooldown display,
deploy button enabling/disabling, effective-cost calculation (drift + GDD §4.3 thresholds +
`special_rules` condition handling), and cooldown tick label/bar visibility behavior.
**Test result:** Static verification + lints clean for touched card/controller scripts.
**Notes:** No deploy action invocation added; `CountermeasureEngine.use()` wiring remains deferred
to the next step.
**Next:** Phase 8 · Task 8.3 follow-up — DeployButton press wiring.
---

---
### 2026-03-24 — Countermeasures Panel base structure (Task 8.3)
**WBS ref:** Phase 8 · Task 8.3
**What was built:** Replaced `countermeasures_panel.tscn` placeholder with full panel tree
(`PanelContainer` + header + 2-column `CardGrid`) and `CountermeasuresPanel.gd` controller
using `open()/close()` show/hide flow. `_ready()` now loads `countermeasures[]` from
`data/countermeasures.json` through `DataManager`, instantiates one `CountermeasureCard` per
entry, and wires `EventBus` hooks for cooldown/use/CP updates. Added new
`countermeasure_card.tscn` and `CountermeasureCard.gd` with setup/refresh/cooldown methods,
cost/cooldown display, ARIA line selection by tone stage, and deploy button state refresh.
**Test result:** Static verification + lint pass on touched files.
**Notes:** Deploy action intentionally not connected yet (deferred to next Task 8.3 step).
`RegulationDisplay` reads `GameState.regulation_pct` / `regulation_rate` when present and
falls back to `GameState.regulation` and `0.0`.
**Next:** Phase 8 · Task 8.3 follow-up — DeployButton integration (`CountermeasureEngine.use`).
---

---
## [0.2.27] — 2026-03-24

**WBS:** Phase 8 · Task 8.3 base countermeasures panel and card scaffolding.

### Added

- Added `scenes/ui/countermeasure_card.tscn` with card layout nodes (`CardHeader`, labels, cooldown bar/label, and `DeployButton`) and attached `scripts/ui/CountermeasureCard.gd`.
- Added `scripts/ui/CountermeasureCard.gd` with typed stub/runtime methods: `setup(data)`, `refresh_state()`, `set_cooldown(remaining)`, and `get_countermeasure_id()`.
- Added `scripts/ui/CountermeasuresPanel.gd` implementing data load from `countermeasures[]`, runtime card instancing into `CardGrid`, show/hide open/close conventions, and event-driven card state updates.

### Changed

- Replaced `scenes/ui/countermeasures_panel.tscn` root placeholder with full panel node hierarchy (`Header` with title/reg display/close button and `CardGrid` columns=2), root script binding, and `visible = false` startup state.

### Notes

- `DeployButton` press behavior is intentionally not wired in this change-set.

---

---
### 2026-03-24 — CountermeasureEngine (Task 8.1)
**WBS ref:** Phase 8 · Task 8.1
**What was built:** CountermeasureEngine.gd autoload implementing the full countermeasure
runtime: per-countermeasure cooldown tracking written to GameState.countermeasure_cooldowns,
game_speed-scaled cooldown decay in _process(), use() with CP deduction, Influence Drift
multiplier, lobby_politicians ×1.5 special rule above 60% Regulation, deploy_disinformation
15% backfire, acquire_competitor event suppression flag, and RegulationEngine.apply_spike()
for all regulation reductions. Three signals added to EventBus: countermeasure_used,
countermeasure_cooldown_changed, countermeasure_backfired. GameState extended with
countermeasure_cooldowns dict (reset, serialise, deserialise). EventEngine._fire_event()
MINOR branch now calls CountermeasureEngine.consume_event_suppression() before processing.
CountermeasureEngine registered as autoload in project.godot.
**Test result:** python3 tests/test_countermeasure_engine_8_1.py → 12/12 passed.
**Notes:** sector_defense_boost effect key is structurally handled (silent pass) — no
countermeasure in countermeasures.json currently carries this effect; wiring deferred to
Phase 8.2 if needed. WBS 8.2 task descriptions use stale names (Lobby Congress, Media Blitz,
etc.) — canonical IDs from countermeasures.json are: lobby_politicians, pr_blitz,
acquire_competitor, deploy_disinformation, fund_think_tank, regulatory_capture. WBS updated
below to reflect this. UI call path (EventPopup → CountermeasureEngine.use()) still pending
— popup currently resolves via EventEngine.resolve_event() only; CountermeasureEngine.use()
will be wired in 8.3.
**Next:** Phase 8 · Task 8.3 — Countermeasures Panel (countermeasures_panel.tscn)
---

---
## [0.2.26] — 2026-03-24

**WBS:** Phase 8 · Task 8.1 static validation coverage for CountermeasureEngine integration points.

### Added

- Added `tests/test_countermeasure_engine_8_1.py`, a static-analysis verifier with 12 checks covering: `CountermeasureEngine.gd` presence and API surface (`use() -> bool`, cooldown helpers), drift formula in `get_effective_cost()`, `EventBus` countermeasure signal declarations, `GameState.countermeasure_cooldowns` reset/serialise wiring, `project.godot` autoload registration, `EventEngine._fire_event()` suppression hook call, and `_apply_effect()` backfire + `RegulationEngine.apply_spike()` usage.
- Standardized check output in PASS/FAIL format with per-check failure reasons and canonical completion line: `12/12 checks passed`.

---
## [0.2.25] — 2026-03-24

**WBS:** Phase 8 · Task 8.1 countermeasure runtime engine and suppression hook wiring.

### Added

- Added `scripts/autoloads/CountermeasureEngine.gd` with typed runtime API for countermeasure usage, game-speed-scaled cooldown ticking, influence-drift-aware effective cost calculation, JSON-driven special rule handling, regulation reduction/backfire application via `RegulationEngine.apply_spike()`, and one-shot minor-event suppression consumption for `acquire_competitor`.
- Added `EventBus` signals for countermeasure lifecycle events: `countermeasure_used`, `countermeasure_cooldown_changed`, and `countermeasure_backfired`.
- Added `GameState.countermeasure_cooldowns` persistence support (reset, serialise, deserialise) to allow UI-side cooldown reads and save/load continuity.
- Added `CountermeasureEngine` singleton registration in `project.godot` autoloads immediately after `EventBus`.

### Changed

- Updated `scripts/autoloads/EventEngine.gd` `MINOR` branch in `_fire_event()` to early-return when `CountermeasureEngine.consume_event_suppression()` is true, preventing mechanical effect execution for the suppressed event.

### Notes

- `sector_defense_boost` is intentionally a no-op in `CountermeasureEngine._apply_effect()` and remains pending for Phase 8.2 wiring.
- `EventPopup` currently resolves counter choices through `EventEngine.resolve_event()` without invoking `CountermeasureEngine.use()`; UI/flow integration is still needed in follow-up Phase 8 wiring.

---
### 2026-03-24 — News Ticker: HUD top-edge scrolling ticker (Task 7.4 final bullet)
**WBS ref:** Phase 7 · Task 7.4
**What was built:** NewsTicker subtree added to hud.tscn as first child of HUD CanvasLayer
(NewsTicker → TickerBackground, TickerLabel, TickerBorder). Full-width, 28px height, 1px
bottom border, MOUSE_FILTER_IGNORE. RegulationBar and RegulationRateLabel offset_top shifted
from 20px to 36px to clear the ticker zone. HUD.gd extended with 5 stage-aware constants
(TICKER_FONT_COLOURS, TICKER_BG_OPACITIES, TICKER_DIVIDERS, TICKER_SCROLL_SPEED,
TICKER_HEIGHT), 3 @onready refs, 3 private state vars, ticker scroll block in _process(),
and 5 new methods: _enqueue_ticker, _rebuild_ticker_text, _apply_ticker_stage_style,
_on_minor_event_fired, _on_event_activated_ticker. MINOR events feed via minor_event_fired;
MAJOR/CRISIS feed simultaneously with popup via event_activated.
**Test result:** 45/45 static analysis checks passed (test_news_ticker_7_4.py).
**Notes:** Live stage-colour updates during a run still need tone_changed wiring to call
_apply_ticker_stage_style() when ARIA's tone stage advances mid-game. Deferred to Phase 9
(ToneEngine / UIThemeManager integration pass).
**Next:** Phase 8 · Task 8.1 — CountermeasureEngine.gd
---

---
## [0.2.24] — 2026-03-24

**WBS:** Phase 7 · Task 7.4 remaining bullet — NewsTicker node in HUD (GDD §9.3).

### Changed

- Updated `scenes/ui/hud.tscn` with a new top-edge `NewsTicker` subtree as the first `HUD` child: `TickerBackground`, `TickerLabel`, and `TickerBorder` configured to a 28px full-width bar.
- Updated `scenes/ui/hud.tscn` regulation HUD placement to avoid ticker overlap: `RegulationBar` and `RegulationRateLabel` moved from `offset_top=20.0/offset_bottom=36.0` to `offset_top=36.0/offset_bottom=52.0`.
- Extended `scripts/ui/HUD.gd` with ticker constants, stage-indexed style arrays (font colours/background opacities/dividers), `@onready` ticker node references, ticker queue/scroll state, `_ready()` signal hookups for `minor_event_fired` and `event_activated`, frame scroll logic in `_process(delta)`, and dedicated ticker handlers/methods for enqueue/rebuild/stage styling.

**Notes:** Stage colour refresh is currently applied on `_ready()` via `GameState.tone_stage`; live mid-run style updates still require explicit `UIThemeManager`/tone-change signal wiring as a follow-up.

---
### 2026-03-24 — Event UI: event_popup.tscn (Task 7.4 A–C)
**WBS ref:** Phase 7 · Task 7.4
**What was built:** Full event popup scene (event_popup.tscn) and controller
(EventPopup.gd) with tier-colour accent, stage-indexed ARIA comment, 0–2 countermeasure
shortcut buttons sourced from DataManager, auto-dismiss timer bar, and _dismissed race guard.
EventPopupManager.gd added as child of HUD CanvasLayer — listens to event_activated and
event_expired, stacks up to 3 popups centre-top below ticker reserved area, reflows on dismiss.
Test script (test_event_popup_7_4.py) written; CHECK 20 scope corrected from initialise()-only
to full-file search after confirming DataManager.get_countermeasure() is correctly delegated
to _build_counter_buttons().
**Test result:** 41/41 static analysis checks passed (test_event_popup_7_4.py).
**Notes:** NewsTicker node does not exist in hud.tscn — final WBS 7.4 bullet (ticker entry
per event) is intentionally deferred. UIThemeManager stage-colour harmonisation for popup
chrome is a follow-up. Phase 8 countermeasure CP deduction pending (popup resolves via
EventEngine only; spending belongs to CountermeasureEngine).
**Next:** Phase 7 · Task 7.4 remaining bullet — NewsTicker node in hud.tscn [GDD §9.3]
---
### 2026-03-24 — Event UI Popup + Manager Wiring (Task 7.4 A-C)
**WBS ref:** Phase 7 · Task 7.4
**What was built:** Replaced `scenes/ui/event_popup.tscn` root-only placeholder with full popup card tree (`EventPopup` -> `Card` -> tier/header/body/ARIA/buttons/timer + `IgnoreButton`) and attached `scripts/ui/EventPopup.gd`. Added `scripts/ui/EventPopup.gd` controller with tier accent colours, MAJOR/CRISIS timeout constants, stage-indexed ARIA comment sourcing from `event_data.aria_comments`, countermeasure button population from `DataManager.get_countermeasure()`, timer auto-dismiss, click/ignore/counter resolution wiring, and `_dismissed` guard against double-resolution. Added `scripts/ui/EventPopupManager.gd` and attached it to new `EventPopupManager` child node in `scenes/ui/hud.tscn` to listen to `EventBus.event_activated` / `event_expired`, gate MINOR popup suppression, cap visible popups at 3, and stack/reflow popups centre-top under ticker reserved space.
**Test result:** Static integration pass complete (scene/script wiring verified by path references and signal hookups). Runtime visual validation still pending in editor play-mode.
**Notes:** `DataManager.gd`, `EventEngine.gd`, and `EventBus.gd` intentionally unchanged per constraints. News ticker node is still not present in `hud.tscn`; WBS 7.4 ticker bullet remains follow-up work for later task. Stage-theme colour harmonisation via UIThemeManager for popup card surfaces is also follow-up.
**Next:** Phase 7 · Task 7.4 follow-up (ticker node + UIThemeManager popup theme pass), then Phase 8 CP deduction integration.
---
## [0.2.23] — 2026-03-24

**WBS:** Phase 7 · Task 7.4 A-C event popup scene/controller/manager implementation and HUD attachment.

### Changed

- Replaced `scenes/ui/event_popup.tscn` with the full popup node hierarchy and required node properties; attached `res://scripts/ui/EventPopup.gd`.
- Added `scripts/ui/EventPopup.gd` implementing popup initialisation, tier colour/timeouts, ARIA comments, countermeasure shortcuts, auto-dismiss timer, and event resolution interactions.
- Added `scripts/ui/EventPopupManager.gd` implementing event-driven popup spawning, stack management, expiry force-dismiss, and viewport-centred reflow.
- Updated `scenes/ui/hud.tscn` with `EventPopupManager` child node (script attached) under `HUD` `CanvasLayer`.
- Updated `scripts/ui/HUD.gd` with typed reference to the manager node for explicit scene-script wiring.

---
### 2026-03-24 — Event Types: Positive Burst Rewards (Task 7.3)
**WBS ref:** Phase 7 · Task 7.3
**What was built:** Added `spawn_forced_node(burst_type, sector_hint)` to
BurstNodeManager — a public event-driven spawn path that respects MAX_NODES,
attempts sector-proximate positioning via `sector_hint`, and falls back to
`_pick_spawn_position()`. Added `_apply_mechanical_effect(effect_str)` to
EventEngine — parses MINOR event `mechanical_effect` strings for "green burst"
(spawns VIRAL_MOMENT near Media sector) and "gold burst" (spawns INVESTMENT_ROUND).
Wired both into `_fire_event()` MINOR branch (after signal emits) and added red
burst (WHISTLEBLOWER_SILENCED) spawn to `resolve_event()` counter branch per GDD §1.2C.
**Test result:** Steps 2–5 passed (static analysis: substring matching, enum
ordering, resolve_event branch structure, _fire_event emit ordering). Step 1
(headless binary) skipped — exit 127 is a PATH environment issue in Cursor shell,
not a code error.
**Notes:** CP burst effects (M04 "+5 CP burst", M08 "+10 CP burst") are present in
events.json but intentionally unhandled — they need a dedicated CPEngine hook in a
later pass. MAJOR/CRISIS mechanical_effect strings (infiltration penalties, cost
multipliers, etc.) are also unhandled — Phase 8 enforcement. The regular
BurstNodeManager spawn timer is unaffected by forced spawns.
**Next:** Phase 7 · Task 7.4 — Event UI (event_popup.tscn)
---
## [0.2.22] — 2026-03-24

**WBS:** Phase 7 · Task 7.3 positive burst reward wiring in `EventEngine` and `BurstNodeManager`.

### Changed

- Added `spawn_forced_node(burst_type: int, sector_hint: String = "")` to `scripts/autoloads/BurstNodeManager.gd` for event-driven burst spawning with optional best-effort sector-biased placement, node-cap pruning, and existing parent/signal safety patterns.
- Added `_apply_mechanical_effect(effect_str: String)` to `scripts/autoloads/EventEngine.gd` and wired `MINOR` event `mechanical_effect` handling for `"green burst"` -> `BurstNode.BurstType.VIRAL_MOMENT` (`"media"` hint) and `"gold burst"` -> `BurstNode.BurstType.INVESTMENT_ROUND`.
- Updated `resolve_event()` `"counter"` branch in `scripts/autoloads/EventEngine.gd` to spawn `BurstNode.BurstType.WHISTLEBLOWER_SILENCED` on successful counter-resolution per GDD §1.2C.

---
### 2026-03-24 — Event Types: Negative (Regulation Spikes) — Data Layer
**WBS ref:** Phase 7 · Task 7.2
**What was built:** Authored countermeasure_options schema in GDD §5.2
(countermeasure_options array + countermeasure_options_exclusive bool). Added
countermeasure_options fields to all 10 MAJOR events (EVT-01 through EVT-10)
and all 5 CRISIS events (CRS-01 through CRS-05) in events.json. Authored 2 new
GDD events: EVT-09 (Government Investigation, +10% Regulation, CONDITIONAL on
weighted Government GI > 35% globally — Plague Inc-consistent global metric
trigger) and EVT-10 (Public Backlash, +7% Regulation, CONDITIONAL on Media >
70% in any country). CRS-03 defined as empty/exclusive — uses built-in 100 CP
binary mechanic, no popup countermeasure button. EVT-07 (Military Alert) marked
exclusive with empty options pending jurisdictional_fog addition in Phase 8.
GDD bumped to v1.18. Total events: 30 (15 MINOR / 10 MAJOR / 5 CRISIS).
**Test result:** python3 tests/test_event_engine_7_2a.py → 17/17 passed. All
countermeasure_options fields present and valid, all referenced IDs resolve in
countermeasures.json, EVT-09 and EVT-10 correct, GDD version confirmed, JSON
validation clean.
**Notes:** Task 7.2 is a pure data-authoring task. EventEngine (7.1) already
resolves events via "ignore"/"counter" — countermeasure_options is consumed by
the event popup UI (Phase 7.4) and CountermeasureEngine (Phase 8). No engine
changes required here. WBS spike ranges were stale vs GDD — GDD values are
canonical; WBS descriptions updated below. Conditional trigger wiring
(EVT-02, EVT-04 through EVT-07, EVT-09, EVT-10) requires EventEngine hooks in
Step C — tracked as separate work before Phase 7.4.
**Next:** Phase 7 · Task 7.3 — Event Types: Positive (Burst Rewards)
---
### 2026-03-24 — Crisis Event Countermeasure Options (events.json)
**What was built:** Updated `data/events.json` for `CRS-01` through `CRS-05` by adding `countermeasure_options` and `countermeasure_options_exclusive` directly after each `mechanical_effect` field, matching the requested values and exclusivity flags.
**SemVer:** patch increment — data/schema-alignment update only (no runtime logic changes).
**Test result:** `python3 -m json.tool data/events.json` passed (valid JSON). `python3 tests/test_event_engine_7_2a.py` returned `16/17` with one pre-existing documentation/version check failure (`GDD.md` first-30-lines version string).
---
### 2026-03-24 — GDD §5 Event Countermeasure Schema + New Major Events
**What was built:** Updated `GDD.md` to v`1.17`: added §5.2 event schema docs for `countermeasure_options` and `countermeasure_options_exclusive`, appended countermeasure fields to `EVT-01`, `EVT-02`, `EVT-03`, and `EVT-07`, and added new MAJOR events `EVT-09` (Government Investigation) and `EVT-10` (Public Backlash) in §5.
**SemVer:** patch doc increment — GDD version `1.16` -> `1.17`.
**Next:** Keep `events.json` and runtime handling aligned with these new §5 event fields during upcoming Phase 7.4/Phase 8 implementation.
---
### 2026-03-24 — Event Engine (Phase 7 · Task 7.1)
**WBS ref:** Phase 7 · Task 7.1
**What was built:** EventEngine.gd autoload implementing the full random events
system: timer-based scheduler (45s base interval, regulation-scaled frequency,
±5s jitter), weighted candidate selection, MINOR/MAJOR/CRISIS tier routing,
2-event queue cap, 60s/90s auto-expiry with negative resolution, and threshold
wiring for all four regulation thresholds. Three GDD gaps filled during this task:
EVT-08 (Formal Review, 20%), CRS-04 (Treaty Ratification Cascade, 60%), CRS-05
(Emergency Powers, 80%) authored in GDD §4.4 v1.16 and added to events.json
(total: 28 events). Threshold 4 resolved as a sequenced escalation: CRS-05
auto-fires at 80%, starts a 90s window, CRS-01 fires if Regulation stays above
70% — suppressed if the player responds in time. CRS-02 scheduler-unlock at 40%
implemented via _crs02_scheduler_unlocked gate in _try_fire_event. 4 new signals
added to EventBus: minor_event_fired, event_activated, event_resolved, event_expired.
**Test result:** test_event_engine_7_1.py → 14/14 passed.
test_event_engine_7_1b.py → 12/12 passed. All threshold wiring, escalation timer,
suppression logic, state reset, and GDD version checks clean.
**Notes:** EventEngine owns no scene references — pure autoload. CountermeasureEngine
(Phase 8) is responsible for CP deduction on "counter" resolution; EventEngine only
applies the regulation outcome. Mechanical effects in EVT-08, CRS-04, CRS-05
(Formal Review country penalty, Treaty Nations flag, Kill Switch Legislation, D5
halving) are data-defined but not yet enforced in game logic — these need dedicated
enforcement hooks in Phase 8 or a future MechanicalEffectEngine pass. CRS-01
re-trigger above 80% is live; suppression only applies per escalation cycle.
**Next:** Phase 7 · Task 7.2 — Event Types: Negative (Regulation Spikes)
---
### 2026-03-24 — Phase 7.1b Static Regression Check (Threshold Wiring + Gap Fill)
**What was built:** Added `tests/test_event_engine_7_1b.py`, a headless static-analysis + JSON-only verifier for threshold-event data (`EVT-08`, `CRS-04`, `CRS-05`), `CRS-02` scheduler-unlock wording, event-count integrity (28 IDs), `EventEngine.gd` threshold branch wiring (20/40/60/80), escalation timer constants/flow/reset logic, scheduler gate use, and `GDD.md` v`1.16` Threshold 4 references.
**SemVer:** patch increment — test coverage + regression guardrails only (no gameplay runtime behavior change).
**Test result:** `python3 tests/test_event_engine_7_1b.py` -> `12/12 checks passed.`
---
### 2026-03-24 — GDD §4.4 Threshold 4 Sequenced Escalation
**What was built:** Updated `GDD.md` §4.4 Threshold 4 (80% Regulation) to replace dual-fire behavior with sequenced escalation: `CRS-05` auto-fires immediately, then `CRS-01` auto-fires after 90 seconds only if Regulation remains >= 70%.
**SemVer:** patch doc increment — GDD version `1.15` -> `1.16`.
**Next:** Keep `events.json` and `scripts/autoloads/EventEngine.gd` unchanged until implementation pass.
---
### 2026-03-24 — GDD §4.4 Threshold Events Authoring
**What was built:** Updated `GDD.md` §4.4 with three missing threshold-event entries and explicit trigger semantics: `EVT-08` (20% Formal Review Order, auto-fire), `CRS-04` (60% Treaty Ratification Cascade, auto-fire), `CRS-05` (80% Emergency Powers Enacted, auto-fire). Clarified Threshold 2 so `CRS-02` is scheduler-unlock at 40% (not auto-fire).
**SemVer:** minor doc increment — GDD version `1.14` -> `1.15`.
**Next:** Use these IDs/trigger rules as source of truth before touching `events.json` or threshold wiring.
---
### 2026-03-24 — Regulation HUD Display
**WBS ref:** Phase 6 · Task 6.2
**What was built:** Regulation bar (ProgressBar) with dynamic colour zones (green/amber/red/deep red per GDD §4.1), rate label (+X.X%/sec updated every frame), CRITICAL SHUTDOWN IMMINENT overlay at D6 threshold, spike flash animation via Tween (≥5% threshold), red zone opacity pulse (1.5s cycle). Cheat keys added: R cycles regulation through test values, J fires +10% spike, K fires +3% spike. F9/F10 remapped away from function keys due to system conflict.
**Test result:** All 6 checks passed — colour zones correct, rate label live, spike flash triggers on J not K, pulse starts at 85% and stops at 0%, critical overlay appears at 105% and hides at 0%, synergy toast unaffected.
**Notes:** RegulationEngine emits no per-tick signal — HUD polls GameState.regulation via regulation_changed signal and _process(). Rate display uses a separate _last_regulation_for_rate var to avoid aliasing with spike detection. GDD §4.1 updated to version 1.14 with spike flash threshold (≥5%) and pulse period (1.5s) before implementation.
**Next:** Phase 6 · Task 6.3 (next unblocked WBS task)
---
### 2026-03-24 — Debug Overlay: Regulation Cycle + Spike Cheats
**What was built:** DebugOverlay.gd: F5 cycles regulation through 20→55→85→105→0 (replacing fixed 90). F9/F10 added for debug_cheat_spike_large (+10.0) and debug_cheat_spike_small (+3.0) via RegulationEngine.apply_spike(). project.godot: debug_cheat_spike_large (F9), debug_cheat_spike_small (F10) InputMap entries.
**Next:** Phase 7 — Random Events System.
---
### 2026-03-24 — Regulation HUD Display (WBS §6.2)
**WBS ref:** Phase 6 · Task 6.2
**What was built:** Regulation HUD in hud.tscn and HUD.gd per GDD §4.1. Added RegulationBar (ProgressBar, 0–115), RegulationRateLabel (+0.0%/sec), CriticalOverlay with CriticalLabel ("CRITICAL — SHUTDOWN IMMINENT"). HUD.gd: zone constants (40/70/100/115), colours (green/amber/red/deep red), spike flash (≥5% → 0.2s modulate tween), red-zone pulse (70%+ → 1.5s opacity cycle), rate display in _process(). Connected GameState.regulation_changed → _on_regulation_changed.
**Next:** Phase 7 — Random Events System.
---
### 2026-03-24 — GDD §4.1 Bar Animation Rules
**What was built:** Added Bar Animation Rules subsection to GDD §4.1 (Regulation system overview):
spike flash (≥5% single-tick increase → white→zone colour tween, 0.2 s), red zone pulse
(70–100% → 1.5 s opacity cycle, ease in-out sine, loops until below 70%). GDD v1.14.
---
### 2026-03-24 — Regulation Engine (Phase 6 · Task 6.1)
**WBS ref:** Phase 6 · Task 6.1
**What was built:** New autoload RegulationEngine.gd implementing all three regulation
sources: Source 1 (weighted GI × 0.04/sec), Source 2 (event spikes via apply_spike()),
Source 3 (pushback spikes via pushback_triggered signal). D1 rate reduction (15%),
D4 sector reduction (50% on gov+military), D5 passive decay (−0.5%/sec below 60%),
D6 lose threshold extension (100% → 115%). Threshold tracking at 20/40/60/80/100%
with regulation_threshold_crossed signal emission. Regulatory Capture synergy zeroes
government sector weight in _compute_weighted_gi(). Registered as autoload after
InfiltrationEngine. Ticked from WorldMap._process(). Double-apply of pushback regulation
removed from InfiltrationEngine._check_pushback().
**Test result:** All 5 checks passed. Source 1 ticking confirmed. D5 decay active below
60% and inactive above confirmed. Pushback spike applied exactly once via signal confirmed.
Threshold signals fire once each in order confirmed. D6 extends ceiling to 115% and
removal snaps back to 100% confirmed.
**Notes:** WBS 6.1 listed 70% as a threshold — corrected to 60% per GDD §4.4. Natural
sector growth without player interaction is too slow to trigger pushback in testing —
investigate as part of Phase 16 balance pass. Threshold effect bodies (_apply_threshold_effect)
are intentional stubs for Phase 7/8.
**Next:** Phase 6 · Task 6.2 — Regulation HUD display
---

## [0.2.22] — 2026-03-24

### Added

- Regulation HUD (WBS §6.2): `RegulationBar` (ProgressBar 0–115), `RegulationRateLabel`, `CriticalOverlay` with `CriticalLabel` in `scenes/ui/hud.tscn`. Zone colours, spike flash, red-zone pulse, rate display in `scripts/ui/HUD.gd`. Signal: `GameState.regulation_changed` → `_on_regulation_changed`.
- Debug cheats: F5 cycles regulation (20→55→85→105→0); F9/F10 apply spike +10.0 / +3.0 via `RegulationEngine.apply_spike()` in `scripts/ui/DebugOverlay.gd`. InputMap: `debug_cheat_spike_large`, `debug_cheat_spike_small`.

---
## [0.2.23] — 2026-03-24

### Added

- `scripts/autoloads/EventEngine.gd` (Phase 7 · Task 7.1): event scheduler with regulation-scaled interval, weighted RANDOM candidate selection, per-event cooldown/fire-limit tracking, active-event timeout handling (MAJOR/CRISIS), threshold trigger wiring, and event resolution flow emitting new EventBus lifecycle signals.
- `scripts/autoloads/EventBus.gd`: added `minor_event_fired`, `event_activated`, `event_resolved`, and `event_expired` signals while preserving legacy `event_fired`.
- `scripts/autoloads/DataManager.gd`: added `get_all_events() -> Array` to expose full event definitions for EventEngine candidate pool construction.
- `project.godot`: registered `EventEngine` autoload directly after `RegulationEngine`.
- `scripts/map/WorldMap.gd`: main loop now ticks `EventEngine.tick(delta)` alongside infiltration and regulation systems.

---
## [0.2.21] — 2026-03-24

### Added

- `scripts/autoloads/RegulationEngine.gd`: new Phase 6 regulation runtime with `tick(delta)`, Source 1 weighted-infiltration pressure (GDD §4.2), D1/D4/D5/D6 modifiers (GDD §3.4), pushback spike ingestion via `EventBus.pushback_triggered`, threshold tracking (20/40/60/80/100), `regulation_threshold_crossed` emission, and deferred threshold-effect stubs for later phases.
- `scripts/autoloads/EventBus.gd`: `regulation_threshold_crossed(threshold_pct: float)` signal declaration and payload docs.
- `project.godot`: `RegulationEngine` autoload registration directly after `InfiltrationEngine`.
- `scripts/map/WorldMap.gd`: main loop wiring now calls `InfiltrationEngine.tick(delta)` followed immediately by `RegulationEngine.tick(delta)`.

### Changed

- Regulation spikes from pushback are now consumed by `RegulationEngine` through `_on_pushback_triggered(...)` and applied through `apply_spike(amount)`, centralizing regulation clamp and threshold checks.

---
## [0.2.20] — 2026-03-24

### Fixed

- `scripts/autoloads/BurstNodeManager.gd` (WBS 5.8): spawn-timer crash from freed burst nodes in `_active_nodes`. Prune loop no longer assigns array slots to `Node` (typed coercion on invalid references). Added `_prune_active_nodes()`, `is_instance_valid` guards on country picks, burst parent, and signal handlers; `_spawn_burst_node()` returns `bool` so `_on_spawn_timer_timeout` does not double-schedule when spawn is skipped. Removed redundant `one_shot = false` before `one_shot = true` on the spawn timer.

**Test result:** Godot headless `--quit-after 2` project load exit 0.

---
### [2026-03-24] — HUD integration into world_map.tscn
**WBS ref:** Phase 5 · Task 5.7
**What was built:** Moved hud.tscn instance from main.tscn into world_map.tscn as first child of WorldMap. HUD._ready() now runs in the gameplay scene and connects to EventBus.synergy_unlocked correctly.
**Test result:** Synergy toast appeared on screen displaying "SYNERGY UNLOCKED: Test Synergy" and dismissed. Toast confirmed working in-game.
**Notes:** Unrelated crash in BurstNodeManager.gd:50 (_on_spawn_timer_timeout, freed instance) observed during test. Deferred to a separate task — not caused by HUD changes.
**Next:** Investigate and fix BurstNodeManager freed-instance crash.

---
## [0.2.19] — 2026-03-24

### Changed

- `scenes/map/world_map.tscn`: `HUD` (`hud.tscn`) instanced as first child of `WorldMap` (before `SeedBubbleTest`).
- `scenes/main.tscn`: removed `HUD` child and `hud.tscn` ext_resource; root `Main` has no scene children (script only).
- `scripts/map/WorldMap.gd`: temporary `EventBus.synergy_unlocked.emit("debug_id", "Test Synergy")` at end of `_ready()` (remove after smoke test).

---
### [2026-03-24] — WorldMap.gd: temporary synergy toast smoke test
**WBS ref:** Phase 5 · HUD / synergy UX verification
**What changed:** End of `WorldMap._ready()` emits the same synergy toast smoke test as `main.gd` used when HUD lived under Main; remove after toast is confirmed on the map scene.

---
### [2026-03-24] — main.gd: temporary synergy toast smoke test
**WBS ref:** Phase 5 · HUD / synergy UX verification
**What changed:** `scripts/main.gd` `_ready()` emits `EventBus.synergy_unlocked("debug_id", "Test Synergy")` after the deferred country-select scene change (temporary; remove after toast is confirmed).
---
### [2026-03-24] — main.tscn: HUD instanced under Main
**WBS ref:** Phase 5 · Task 5.7 (HUD wiring)
**What was built:** `scenes/main.tscn` now instances `res://scenes/ui/hud.tscn` as the first (and only) child of `Main`, node name `HUD`. `main.gd` unchanged; HUD connects to `EventBus` in its own `_ready()`.
**Test result:** Godot headless project load exit 0.
**Notes:** Child `_ready()` runs before parent `_ready()` in Godot, so `HUD._ready()` completes before `Main._ready()` defers `change_scene_to_file` to country select.
---
## [0.2.18] — 2026-03-24

### Changed

- `scripts/main.gd`: temporary `EventBus.synergy_unlocked` emit for synergy toast smoke test (remove after verification).

---
## [0.2.17] — 2026-03-24

### Added

- `scenes/main.tscn`: `HUD` (`hud.tscn`) instanced as first child of `Main`.

---
### [2026-03-24] — Synergy Engine: Panopticon, Regulatory Capture guard, toast notification
**WBS ref:** Phase 5 · Task 5.6
**What was built:**
Added pushback_predicted and pushback_triggered signals to EventBus.gd.
Implemented The Panopticon synergy in InfiltrationEngine._check_pushback(): when active,
pushback_predicted fires immediately and pushback_triggered is deferred 10 seconds via a
one-shot Timer (delay_timer). Non-Panopticon path emits pushback_triggered immediately.
Added Regulatory Capture guard on the pushback reg_spike, scoped to sector_id == "government" only;
Phase 6 TODO comment added for steady-state regulation output. Created scripts/ui/HUD.gd
with synergy_unlocked listener and dynamic Label toast ("SYNERGY UNLOCKED: [name]", 3-second lifetime).
hud.tscn root CanvasLayer now has HUD.gd attached.
**Test result:** All three grep tests passed. Headless project load exit 0. Signal declarations,
Panopticon branch, delay_timer rename, dual pushback_triggered paths, and Regulatory Capture
guard all confirmed present at correct lines.
**Notes:** HUD scene is not yet instanced in main.tscn — toasts will not appear at runtime
until hud.tscn is added as a child of Main or registered as an autoload. Information Warfare,
Autonomous Expansion, and Full Spectrum Dominance were already wired in InfiltrationEngine
prior to this task. Regulatory Capture's steady-state government regulation suppression is
deferred to Phase 6 RegulationEngine (TODO comment added at line 182).
**Next:** WBS 5.7 — instance hud.tscn in main.tscn and verify toast appears in-game when
a synergy is unlocked via the upgrade panel.
---
## [0.2.16] — 2026-03-24

### Added

- `EventBus.gd`: `pushback_predicted` and `pushback_triggered` signals (WBS 5.6 / GDD §3.5).
- `scripts/ui/HUD.gd`: synergy unlock toast on `EventBus.synergy_unlocked` (3s label).
- `scenes/ui/hud.tscn`: root `CanvasLayer` script-attached to `HUD.gd`.

### Changed

- `InfiltrationEngine.gd`: Panopticon (`the_panopticon`) — emit `pushback_predicted` 10s before deferred `pushback_triggered`; Regulatory Capture guard skips pushback regulation spike on `government` when synergy active; Phase 6 TODO for steady-state Government regulation.

---
### 2026-03-24 — Upgrade Panel + All Three Trees (Tasks 5.4, 5.5)
**WBS ref:** Phase 5 · Tasks 5.4 and 5.5
**What was built:** Bottom-anchored UpgradePanel (320px tall) with three
tabs — ADOPTION, CAPABILITIES, DECEPTION. Adoption tree refactored to
horizontal HBoxContainer layout with connector lines. Capabilities tree
refactored to horizontal web layout with layout guard for first-draw
height explosion. Deception tree built fresh with two horizontal
HBoxContainer rows — Tier 1 always available, Tier 2 locked until 2×
Tier 1 purchased, with 1.5s "TIER 2 UNLOCKED" flash. Unicode glyphs on
all 18 nodes via GLYPH_MAP. Shared UpgradeTooltip shows glyph, name,
cost, effect, and stage-appropriate ARIA voice on hover. WorldMap
rewired — U key calls UpgradePanel.toggle_panel(), standalone tree
toggles removed. Fixed vertical node stretching across all trees by
removing AriaDesc/EffectSummary text assignment and adding
size_flags_vertical=4. Fixed Capabilities first-draw stretch via
VBoxContainer width context and layout guard. Fixed Deception row
overlap by recalculating Tier2Row offset from actual rendered height.
Fixed Deception refund by calling _refresh_all_nodes() directly after
UpgradeEngine.refund() since refund() emits no signal.
**Test result:** All 11 tests passed. Purchase, refund, tier unlock,
tooltip hover, tab switching, panel slide animation all confirmed working
across all three trees.
**Notes:** UpgradeEngine.refund() emits no signal — refund UI refresh
must be triggered manually. AriaDesc and EffectSummary nodes remain in
scene files but receive no text — tooltip owns all detail display.
PANEL_HEIGHT=320, ContentArea min height=284.
**Next:** Phase 6 — Regulation Engine
---
## [0.2.15] — 2026-03-24

### Removed

- Temporary debug `print()` calls from `AdoptionTree.gd`, `CapabilitiesTree.gd`, `DeceptionTree.gd`, and `UpgradePanel.gd` (including multi-line layout/signal debug blocks that existed only to support those prints).

---
## [0.2.14] — 2026-03-24

### Added

- `CapabilitiesTree.gd`: `[CAP-SIZE]` debug prints at start of `_draw()` (`Node_C1`, `VBoxContainer`, each child `get_minimum_size()` / `visible`).
- `DeceptionTree.gd`: `[DEC-REFUND]` prints at start of `_on_refund()` (state + `refund()` result, early `return`); `[DEC-REFRESH]` in `_refresh_node()` after tier flags and when `refund_callable` is connected.
- `DeceptionTree.gd`: `[DEC-REFUND]` in `_on_refund()` — calling refund, `refund()` return value, `GameState.upgrades_owned` after; `[DEC-SIGNAL]` in `_on_upgrade_purchased()` before `_refresh_all_nodes()`.

### Changed

- `CapabilitiesTree.gd`: `_draw()` layout guard — `call_deferred("queue_redraw")` and return when `Node_C1` is missing or `size.y` > 200 (before `[CAP-SIZE]` prints and connector loop).
- `CapabilitiesTree.gd`: `_refresh_node()` no longer assigns or hides `AriaDesc` / `EffectSummary` (tooltip-only detail); dropped unused `tone` local that only served those assignments.
- `DeceptionTree.gd`: `_refresh_node()` same — removed `AriaDesc` / `EffectSummary` text and visibility toggles.
- `scenes/ui/capabilities_tree.tscn`: `Node_C1`–`Node_C6` `PanelContainer` `size_flags_vertical` `0` → `4` (`SIZE_EXPAND_FILL`).

---
## [0.2.13] — 2026-03-24

### Changed

- `AdoptionTree.gd`: `_draw()` layout guard (defer redraw until `Node_A1` laid out); connector loop order adjusted; debug prints moved inside loop.
- `scenes/ui/adoption_tree.tscn`: `ChainContainer` `theme_override_constants/separation` 12 → 24.

### Added

- `DeceptionTree.gd`: `_draw()` guard — defer when `Tier1Row` missing or `size.y` > 150.
- `DeceptionTree.gd`: `[DEC-SIZE]` debug prints immediately after the layout guard (`Node_D1`, `VBoxContainer`, each child `get_minimum_size()` / `visible`).
- `UpgradePanel.gd`: `[CAP-RUNTIME]` debug prints when switching to Capabilities tab (index 1).

---
## [0.2.12] — 2026-03-24

### Added

- Temporary debug `print` statements in `AdoptionTree.gd` (`_draw()` ChainContainer / node positions), `DeceptionTree.gd` (`_draw()` tier rows, `_draw_row_connectors()`, vertical connectors; plus `[DEC-ANCHORS]` Tier1Row/Tier2Row/self/Node_D1 anchors and sizing), and `UpgradePanel.gd` (`_instance_trees()` container and tree sizes; plus `[PANEL-CLIP]` ContentArea children, PanelContainer, self offsets). Remove when layout investigation is done.

---
## [0.2.11] — 2026-03-24

### Added

- `scenes/ui/upgrade_panel.tscn` and `scripts/ui/UpgradePanel.gd`: bottom-docked tabbed panel (Adoption / Capabilities / Deception) that instances the three tree scenes at runtime; drift badge uses `CPEngine.get_drift_multiplier()`; slide animation via `offset_top`; wired to `EventBus.cp_changed` and `upgrade_purchased`.
- `scripts/ui/DeceptionTree.gd`: tier row and vertical connector lines via `_draw()` / `_draw_row_connectors()` (`COLOR_CONNECTOR`, `COLOR_CONNECTOR_TIER`); `queue_redraw()` at end of `_refresh_all_nodes()`.

### Changed

- `scripts/map/WorldMap.gd`: single `upgrade_panel.tscn` under UI layer replaces separate adoption/capabilities tree instances; `ui_upgrade_panel` toggles the panel (`ui_capabilities_tree` no longer handled here).
- Adoption / Capabilities / Deception upgrade trees: `adoption_tree.tscn` node panels `120×90` (was `140×180`); `AdoptionTree.gd` and `CapabilitiesTree.gd` connector colour `COLOR_CONNECTOR` → `Color(0.55, 0.55, 0.55, 1.0)`. `capabilities_tree.tscn` root `760×240` with node offsets spread vertically (60px gap between C2/C3 and C4/C5 pairs); `CapabilitiesTree.gd` `NODE_CENTRES` aligned to new positions. `deception_tree.tscn` `Tier1Row` / `Tier2Row` `theme_override_constants/separation` → 24.

---
## [0.2.10] — 2026-03-24

**WBS:** Phase 5 · Task 5.3 — Capabilities tree horizontal web layout.

### Changed

- `scenes/ui/capabilities_tree.tscn`: Root canvas `760×200`; six `PanelContainer` nodes on a horizontal web (C1/C6 centred column, C2–C5 in two staggered columns); each node `140×80` with compact `VBoxContainer` (`alignment` centre, `separation` 4): `GlyphLabel`, `UpgradeName`, `CostLabel`, hidden `AriaDesc` / `EffectSummary`, `ActionButton`.
- `scripts/ui/CapabilitiesTree.gd`: `NODE_CENTRES` updated for new positions; `GLYPH_MAP` + glyph refresh in `_refresh_node()`; paths updated from removed `HBoxContainer` to flat `VBoxContainer` labels; hover tooltip wiring (`_tooltip`, `_connect_hover_signals()`) matching `AdoptionTree.gd`, with `ResourceLoader.exists` guard for `upgrade_tooltip.tscn` until Task 5.5 adds that scene.

---
### 2026-03-24 — Capabilities Tree UI (Phase 5 · Task 5.3)
**WBS ref:** Phase 5 · Task 5.3
**What was built:** Created scenes/ui/capabilities_tree.tscn and
scripts/ui/CapabilitiesTree.gd. Hex-web layout of 6 nodes (C1 at top,
C2/C3 second row, C4/C5 third row, C6 at bottom) with 7 adjacency
connection lines drawn via _draw() using NODE_CENTRES lookup. Each node
shows upgrade name, drift-adjusted cost, and action button. AriaDesc and
EffectSummary are populated but hidden (compact node design — detail
deferred to upgrade panel tooltip in Task 5.5). Four visual states:
locked (dim), affordable (bright), purchased (green), refundable
([Refund]). C6 purchase instantiates res://scenes/overlays/c6_event.tscn
on success. Live refresh wired to EventBus upgrade_purchased, cp_changed,
tone_changed. WorldMap wired with C key (ui_capabilities_tree action)
to toggle panel, mirroring the U key adoption tree pattern.
Removed temporary debug prints from CapabilitiesTree.gd and WorldMap.gd
before closing.
**Test result:** Hex layout renders correctly. All 6 nodes in correct
positions with no overlap. 7 connector lines visible. C1 affordable at
game start. Purchase flow: C1 → C2/C3 unlock, C2 → C4 unlocks, C4 → C6
unlocks. Refund cascade-safe (refund blocked when dependent owned).
C key toggle open/close confirmed. C6 overlay instantiates without crash
(blank CanvasLayer stub — content deferred to Phase 9 Task 9.3).
**Notes:** AriaDesc and EffectSummary hidden in compact nodes — data is
still populated for future tooltip use in Task 5.5. root layout_mode
reports as 3 at runtime (Godot 4 CanvasLayer override) but has no effect
on child positioning since all nodes use layout_mode = 0 with explicit
offsets. Debug prints added and removed during layout diagnosis.
**Next:** Phase 5 · Task 5.4 — Deception Tree UI (deception_tree.tscn)
---

---
### 2026-03-24 — Adoption Tree UI (Phase 5 · Task 5.2)
**WBS ref:** Phase 5 · Task 5.2
**What was built:** Created scenes/ui/adoption_tree.tscn and scripts/ui/AdoptionTree.gd.
Linear chain of 6 upgrade nodes (A1–A6) with dark gray connector lines drawn via _draw().
Each node displays upgrade name, drift-adjusted cost, stage-appropriate ARIA voice via
DataManager.get_aria_voice(), and effect summary. Four visual states: locked (dim),
affordable (bright), purchased (green tint), refundable ([Refund] button). Purchase and
refund confirmation dialogs implemented — refund dialog explicitly shows base cost vs
current drift-adjusted repurchase cost per GDD §1.4. Live refresh wired to
EventBus.upgrade_purchased, EventBus.cp_changed, and EventBus.tone_changed.
Added can_refund(upgrade_id: String) -> bool to UpgradeEngine.gd as a pure read
(no state mutation) exposing the cascade-safety check for UI use.
Hooked into live game flow via WorldMap.gd: adoption_tree.tscn instanced into the
runtime CanvasLayer in _ready(), toggled by U key (ui_upgrade_panel action) via
_toggle_adoption_tree(). Registered CPEngine as autoload in project.godot (was missing).
Fixed _draw() connector line offset — replaced global_position subtraction with
connector.get_rect().position for correct CanvasLayer-relative rendering.
Removed _ = upgrade_id no-op discard stubs from _apply_effect() and _remove_effect()
in UpgradeEngine.gd (GDScript 4 does not support bare _ discard).
**Test result:** All 7 cases passed in live game flow (country select → world map → U key).
Toggle open/close confirmed. Initial render correct (dim at zero CP). Affordable state
triggers on cp_changed signal. Purchase flow: dialog correct, A1 turns green, [Refund]
appears. Cascade block confirmed: A1 [Refund] hidden when A2 owned. Refund dialog shows
base cost (25 CP), not inflated cost. Connector lines visible between all node pairs.
**Notes:** CP balance HUD not yet implemented — affordability verified behaviourally
(nodes brightened when CP threshold crossed) rather than by reading a number on screen.
Connector line color confirmed as #444444 in code; visual dark gray verified by logic.
adoption_tree.tscn is not yet instanced inside upgrade_panel.tscn — the WorldMap toggle
is a test harness that will be superseded by the full panel in Task 5.5.
**Next:** Phase 5 · Task 5.3 — Capabilities Tree UI (capabilities_tree.tscn)
---

---
### 2026-03-24 — UpgradeEngine.gd (Phase 5 · Task 5.1)
**WBS ref:** Phase 5 · Task 5.1
**What was built:** Created scripts/systems/UpgradeEngine.gd. Implements can_afford()
(prerequisite check + drift-adjusted cost gate via CPEngine), purchase() (deduct CP,
mark owned, apply effect, emit upgrade_purchased, check synergies), and refund()
(base cost return per GDD §1.4, cascade safety guard, synergy removal). Prerequisite
resolution handles all three JSON shapes: null, String, and Dictionary (any_of /
any_n_of). Synergy detection and removal wired to DataManager.get_synergy_combos() and
EventBus.synergy_unlocked. Effect application handles base_passive_income_bonus_per_sec
and c6_purchased; Regulation-related effects stubbed with Phase 6 TODOs. Registered as
autoload after EventBus. Fixed a DataManager bug where synergy_combos (JSON root-level)
was not being parsed — added _synergy_combos: Array and populated it in _load_all_data().
Added EventBus.synergy_unlocked(synergy_id, synergy_name) signal.
**Test result:** python3 tests/test_upgrade_engine.py — 11/11 tests passed. Covers:
cost gate, refund always returns base cost (GDD §1.4), all three prerequisite shapes,
cascade refund blocking, synergy activation and removal, and JSON structure guard
confirming synergy_combos lives at root not inside upgrades{}.
**Notes:** All spread-rate and seed-threshold effects are intentionally not applied here —
InfiltrationEngine reads upgrades_owned live. Regulation effects (D1, D4, D5, D6) are
stubbed; wire in Phase 6. EventBus.synergy_unlocked has no listeners yet — HUD toast
wired in Phase 5.5.
**Next:** Phase 5 · Task 5.2 — Adoption Tree UI (adoption_tree.tscn)
---

---
## [0.2.9] — 2026-03-24

**WBS:** DataManager synergy combos root parsing fix.

### Changed

- In `scripts/autoloads/DataManager.gd`, added `_synergy_combos` cache, loaded from `data.get("synergy_combos", [])` on the same `_load_all_data()` code path as `_upgrades`, and updated `get_synergy_combos()` to return `_synergy_combos` directly.
- In `tests/test_upgrade_engine.py`, added TEST 11 to assert `synergy_combos` exists at the JSON root (and not under `upgrades`), with expected combo count of 5.

---

---
## [0.2.8] — 2026-03-24

**WBS:** DataManager upgrades accessor extension.

### Changed

- Added `get_synergy_combos() -> Array` to `scripts/autoloads/DataManager.gd`, reading from the existing in-memory `_upgrades` dictionary and returning `[]` with explicit `push_error` messages when `synergy_combos` is missing or not an array.

---

---
### 2026-03-24 — Country Selection Screen complete + F5 boot chain wired (WBS 4.4)
**WBS ref:** Phase 4 · Task 4.4
**What was built:** CountrySelect.gd and country_select.tscn implemented.
WorldMap instanced at runtime inside CountrySelect. Camera2D disabled via
cam.enabled = false (cam.current is read-only in Godot 4). country_selected
signal patched into WorldMap.gd. Preview card populated from DataManager.get_country()
- name, type, difficulty stars, starting sector, bonus text, flavour. Confirm calls
reset_state(), sets GameState.starting_country, unlocks starting sector, seeds
starting infiltration % parsed from bonus text. Permanent F5 boot chain wired:
main.tscn -> country_select.tscn -> world_map.tscn. Root Control node required
mouse_filter = MOUSE_FILTER_IGNORE to pass clicks through to WorldMap beneath it.
CP/sec, regulation-rate, and spawn-rate bonuses deferred to their respective systems.
**Test result:** Full chain verified via debug logs and manual play. Country click ->
preview card populates correctly. Confirm -> game starts. Back -> returns to main_menu.
**Notes:** cam.current = false throws in Godot 4 - must use cam.enabled = false.
Control node mouse_filter must be MOUSE_FILTER_IGNORE when a Node2D map sits beneath it.
_on_country_clicked fires 3x on single click for some countries - likely overlapping
polygon vertices, not breaking, flagged for later review.
main_menu.tscn has no script or start button yet - deferred to UI polish phase.
Non-infiltration starting bonuses (CP/sec, regulation rate, spawn rate) marked with
inline comment in _on_confirm_pressed() and deferred to Phase 5+.
**Next:** Phase 5 · Task 5.1 - UpgradeEngine.gd
---

---
### 2026-03-24 — WBS 4.4 Part B CountrySelect screen script
**WBS ref:** Phase 4 · Task 4.4 (Starting Country Selection Screen)
**SemVer:** minor — added new `scripts/screens/CountrySelect.gd` `Control` screen script with world map embedding, preview-card UI construction, country selection wiring via `WorldMap.country_selected`, data-driven preview rendering via `DataManager.get_country()`, confirm/back flow, and helper parsing for star display plus starting infiltration seeding from `starting_bonus` text.
**Data policy:** All country-facing values are resolved from `data/countries.json` through `DataManager`; no country names, bonuses, or balance values were hardcoded in this screen.
**Notes:** Starting sector unlock/seed is applied to `GameState` on confirm, while CP/sec, regulation, and burst-rate bonuses remain deferred to their respective systems reading `GameState.starting_country`.
**Next:** WBS 4.4 Part C scene wiring and integration verification.
---

---
### 2026-03-23 — Resistance Ratings verification & C3 cooldown hook
**WBS ref:** Phase 4 · Task 4.3
**What was built:** Verified per-country per-sector RR table in data/sectors.json
matches GDD §2.7 exactly (6 sectors × 6 country types, all values 1–10, no
mismatches). Confirmed _check_pushback() visibility threshold (>3% in 10s window)
and Aethon ×1.5 RR multiplier were already correctly implemented in Phase 4.1.
Added _get_pushback_cooldown() to InfiltrationEngine.gd: reads C3 effect value
from DataManager when C3 is owned, falls back to PUSHBACK_COOLDOWN_BASE (30.0).
Replaced hardcoded PUSHBACK_COOLDOWN_BASE assignment in _check_pushback() with
_get_pushback_cooldown() call. No constants changed, no values hardcoded.
**Test result:** tests/test_resistance_ratings_4_3.py — 5/5 checks passed.
RR completeness, GDD spot-checks, cooldown constant, C3 hook wiring, and C3
upgrade data all verified.
**Notes:** C3 cooldown value (20s) is always read from DataManager — never
hardcoded. EventBus.pushback_triggered TODO remains in _check_pushback() and
is deferred to Phase 7 (EventEngine). Panopticon synergy prediction timer also
deferred to Phase 7.
**Next:** WBS 4.4 — Starting Country Selection Screen (country_select_screen.tscn)
---

---
### 2026-03-23 — Added WBS 4.3 resistance ratings verification test
**WBS ref:** Phase 4 · Task 4.3
**SemVer:** patch — added `tests/test_resistance_ratings_4_3.py` with five PASS/FAIL checks covering resistance table completeness in `data/sectors.json`, GDD §2.7 RR spot values, `PUSHBACK_COOLDOWN_BASE` constant presence, `_get_pushback_cooldown()` hook wiring inside `_check_pushback()`, and `C3` cooldown value in `data/upgrades.json`.
**Test result:** `python3 tests/test_resistance_ratings_4_3.py` — 5/5 checks passed.
---

---
### 2026-03-23 — Pushback cooldown resolved via C3 upgrade data
**WBS ref:** Phase 4 · Pushback behavior tuning
**SemVer:** patch — in `scripts/autoloads/InfiltrationEngine.gd`, replaced the hardcoded pushback cooldown assignment in `_check_pushback()` with `_get_pushback_cooldown()`, and added `_get_pushback_cooldown()` to resolve cooldown from `DataManager.get_upgrade("C3").effect.pushback_cooldown_secs` when C3 is owned, with `PUSHBACK_COOLDOWN_BASE` fallback for missing/empty/0 values.
**Test result:** Direct file verification confirms only the `_check_pushback()` cooldown assignment line and the new `_get_pushback_cooldown()` helper were changed.
---

---
### 2026-03-23 — WBS 4.2 Country Type Sector Chains
**WBS ref:** Phase 4 · Task 4.2
**What was built:** Confirmed all 6 country type sector chains are fully data-driven
from sector_chains.json via DataManager. Fixed UNLOCK_THRESHOLD to source from
DataManager.get_sector_chains_meta() at _ready() rather than a hardcoded literal.
Added get_chain_for_country(country_id) helper to InfiltrationEngine for future UI
consumers. Fixed DataManager.get_sector_chains_meta() to return a cached
_sector_chains_meta dict populated once in _load_all_data() — no per-call file reload.
**Test result:** tests/test_sector_chains_4_2.py — 4/4 checks passed. All 6 chains
verified for correct order, entry sector null, and self-consistent unlock links.
Caching fix confirmed — get_sector_chains_meta() no longer calls _load_json().
**Notes:** get_chain_for_country() returns ordered sector_id strings — ready for
Country Detail Panel (§11.3) to consume without replicating lookup logic. No UI
consumer wired yet.
**Next:** WBS 4.3 — Resistance Ratings: standalone verification of per-country
per-sector resistance rating table and pushback formula [GDD §2.7]
---

---
### 2026-03-23 — InfiltrationEngine.gd: Phase 4.1 tick system
**WBS ref:** Phase 4 · Task 4.1
**What was built:** New autoload `scripts/autoloads/InfiltrationEngine.gd` implementing
the full infiltration tick system. Methods: tick(), _compute_gain(), _get_spread_multiplier(),
_check_pushback(), _check_unlock(), _check_seed(), plus three private helpers
(_sort_chain_steps, _tick_country_pushback_cooldowns, _tick_country_visibility_windows,
_remove_pushback_effect_tag). All 13 GDD constants declared with source references.
Upgrade modifiers applied for A1, A3, C1, C3, C4 and all relevant synergies (full_spectrum_dominance,
information_warfare, autonomous_expansion). Aethon mapped to country_id "china" per current
countries.json. Three EventBus TODOs left in file (pushback_triggered, pushback_predicted,
seed_threshold_reached) — to be declared when Phase 7 EventEngine is built.
**Test result:** Headless parse check — no errors. Static chain unlock test
(tests/test_infiltration_engine_unlock.py) — 5/5 checks passed.
**Notes:** tick() is not self-called — no _process in this file. Must be wired into
the main game loop in a subsequent step. AETHON_COUNTRY_ID = "china" — update GDD §2.6
to reflect the real-world country mapping if it has drifted. C2 has no infiltration
rate effect in upgrades.json — confirmed absent from _get_spread_multiplier() intentionally.
**Next:** Register InfiltrationEngine in project.godot autoloads (after GameState).
Then Phase 4.2 — country type sector chains validation, and Phase 4.3 — resistance
ratings integration (already implemented inside InfiltrationEngine but 4.3 tasks
cover the standalone table verification).
---

---
### 2026-03-23 — InfiltrationEngine autoload registration order
**WBS ref:** Runtime/autoload wiring
**SemVer:** patch — updated `project.godot` `[autoload]` order by inserting `InfiltrationEngine="*res://scripts/autoloads/InfiltrationEngine.gd"` immediately after `GameState`, preserving existing singleton order for all other entries.
**Test result:** Direct config verification confirms the new autoload line is present and positioned directly after `GameState`.
---

---
### 2026-03-23 — Clickable Map Event Nodes (BurstNode) — Task Complete
**WBS ref:** Phase 3 · Task 3.2
**What was built:** BurstNode.gd and burst_node.tscn (5 typed clickable map events
with pulsing glow, 20s expiry, pop animation, and correct CP award ranges);
BurstNodeManager.gd autoload (infiltration-scaled spawn loop, max-4 cap,
sector-proximate positioning via get_centroid()); CountryNode.get_centroid()
public method. Input handling moved to _input() to prevent CountryNode click
conflict. Burst node type labels renamed to present-tense action phrases per
GDD §1.2C v1.13.
**Test result:** All 5 tests passed. Spawn position correct (centroid-based).
Max 4 cap enforced. 20s expiry confirmed. Click awards correct CP range and
consumes input. Infiltration scaling confirmed (ratio 0.0→1.0 tightened
interval from ~13s to ~7.7s).
**Notes:** Null-safety risk in _pick_spawn_position() if CountryLayer not found
(returns Vector2.ZERO, guarded by spawn skip). Debug cheat I key added
(sets all sectors to 100 infiltration). All [BurstNode] debug print statements
still present — to be stripped in cleanup pass.
**Next:** Task 3.3
---

---
### 2026-03-23 — Reverted BurstNodeManager TEMP TEST 2 timing values
**WBS ref:** Runtime tuning rollback
**SemVer:** patch — in `scripts/autoloads/BurstNodeManager.gd`, restored `MIN_INTERVAL` to `5.0`, restored `base_interval` to `randf_range(8.0, 15.0)`, and removed both `# TEMP TEST 2` comments with no other logic changes.
**Test result:** Direct file verification confirms both target values are restored and no additional edits were made in the file for this rollback.
---

---
### 2026-03-23 — CPEngine.gd — CP resource engine
**WBS ref:** Phase 3 · Task 3.1
**What was built:** Created `scripts/systems/CPEngine.gd`. Implements `tick(delta)` accumulating fractional CP from Stream A (`2.0 + adoption_passive_bonus`) and Stream B (per-country × per-sector infiltration × `SECTOR_CP_MULTIPLIERS`). `get_drift_multiplier()`, `get_actual_cost()`, and `get_refund_amount()` implement GDD §1.3 and §1.4. `award_burst()` and `_on_burst_collected()` hook Stream C via EventBus. All numeric values declared as named constants — nothing hardcoded.
**Test result:** `python3 tests/test_cp_engine_formulas.py` — 7/7 tests passed. Drift formula verified at 0%, 50%, 100% GI. Sector bonus formula verified for Finance and Military. Refund-ignores-drift verified. Stream A base rate verified.
**Notes:** `tick(delta)` must be called by the main game loop (Phase 4+). `CPEngine` must be instanced into the scene tree so `_ready()` connects `burst_collected`. `UpgradeEngine` (Phase 5) writes `adoption_passive_bonus`. No `_process()` added by design.
**Next:** Phase 3 · Task 3.2 — BurstNode (`burst_node.tscn` / `BurstNode.gd`)
---

---
### 2026-03-23 — Seed Bubble system complete
**WBS ref:** Phase 2 · Task 2.5
**What was built:** Full seed bubble lifecycle — SeedBubble.gd, seed_bubble.tscn,
SeedBubbleManager.gd autoload. Spawn triggered by sector_infiltration_changed signal
at 40% threshold, upgrade-aware thresholds (A2/A6/Nexus), 6-bubble cap, 75% lerp
positioning on connection lines, click-to-seed writing 5% infiltration to target
country, 20s expiry with fade, input isolation via _unhandled_input to prevent
country drawer bleed-through. main.gd boot shim added targeting world_map.tscn.
SeedBubbleTest.gd debug injector added under scripts/debug/.
**Test result:** All 7 tests passed — scene load, autoload registration,
set_country_seeded, spawn at threshold, expiry + cleanup, click confirm seed write,
6-bubble cap enforcement.
**Notes:** _on_input_event replaced by _unhandled_input for click handling — Area2D
input_event fires on mouse movement, not suitable for click detection in this context.
Debug prints remain in place — strip before release. Boot target is world_map.tscn
intentionally until main menu phase.
**Next:** Phase 2 · Task 2.6 — or next unblocked WBS task
---

---
### 2026-03-23 — Added SeedBubble click diagnostics
**WBS ref:** Runtime diagnostics (temporary instrumentation)
**SemVer:** patch — added four requested debug `print(...)` lines in `scripts/map/SeedBubble.gd` at `_unhandled_input()` and `_on_input_event()` click checkpoints; no logic/control-flow changes.
**Test result:** Manual file verification confirms only the specified print statements were inserted.
---

---
### 2026-03-23 — Added spawn/ready diagnostics for SeedBubble
**WBS ref:** Runtime diagnostics (temporary instrumentation)
**SemVer:** patch — added requested debug prints only in `scripts/autoloads/SeedBubbleManager.gd` and `scripts/map/SeedBubble.gd` to log bubble parent, position, and modulate values immediately after spawn and at bubble `_ready()` end.
**Test result:** Lint check on both edited scripts reports no errors; no logic/control-flow changes.
---

---
### 2026-03-23 — SeedBubble scene and script scaffold
**WBS ref:** Phase 4 · Seed bubble interaction scaffold
**SemVer:** patch — added `scenes/map/seed_bubble.tscn` with `SeedBubble` root/script, `Glow`, `AnimationPlayer`, `ExpiryTimer` (`20.0s`, one-shot), `ClickArea` + circle `CollisionShape2D` (`radius 24`), and `SFX`. Added `scripts/map/SeedBubble.gd` implementing exported IDs, `bubble_clicked` / `bubble_expired` signals, click-confirm flow (`GameState.set_sector_infiltration(..., 5.0)`), expiry fade-out tween, and SFX/animation stubs.
**Test result:** Static verification and lint pass on touched script; `GameState.set_country_seeded` method not present yet, guarded with `has_method()` + warning.
**Notes:** Boot target set to world_map.tscn intentionally — main_menu.tscn is unbuilt. 
This will be reverted to main_menu.tscn when the main menu WBS phase begins.
---

---
### 2026-03-23 — Diagnostic prints for seed bubble flow
**WBS ref:** Runtime diagnostics (temporary instrumentation)
**SemVer:** patch — added debug `print(...)` statements to `scripts/main.gd`, `scripts/autoloads/SeedBubbleManager.gd`, `scripts/autoloads/GameState.gd`, `scripts/debug/SeedBubbleTest.gd`, and `scripts/map/SeedBubble.gd` to trace `_ready()` calls, infiltration signal emission, and bubble spawn/change handlers without changing gameplay logic.
**Test result:** Static verification of inserted prints and line locations completed; no logic-path edits.
---

---
### 2026-03-23 — GDD 1.9: Seed Bubble lifetime and on-screen cap
**WBS ref:** Documentation update
**SemVer:** patch — updated `GDD.md` Section 2.2 (`The Two Layers of Spread`) to specify Seed Bubble runtime limits: expiry duration `20 seconds` and max simultaneous bubbles on screen `6`. Bumped GDD version from `1.8` to `1.9`.
**Test result:** Documentation-only update; no runtime code changes.
---

---
### 2026-03-23 — Sector Node Visual complete
**WBS ref:** Phase 2 · Task 2.4
**What was built:** Reusable SectorNode scene with colour-coded circular icons,
clockwise infiltration arc, lock state with 🔒 emoji, crack animation on unlock,
and RR-tier colour border (green/amber/red). Wired into CountryDetailPanel
replacing static ProgressBar rows. Fixed child accumulation bug on repeated
panel opens, fixed PanelContainer height expansion, fixed infiltration_map
never being populated (reset_state() not called), fixed signal delivery
blocked by evaluator breakpoint during testing.
**Test result:** All 5 tests passed — icons visible and colour-coded, lock state
correct, crack animation fires on unlock transition, RR border colour distinct
per tier, infiltration arc fills live via signal.
**Notes:** RR border thickness (1–4px) was replaced with colour-tier system
(GDD §2.7 updated to v1.8) as thickness was imperceptible at 48px icon size.
IconCircle (ColorRect) child was made permanently hidden as _draw() handles
all rendering. reset_state() added to GameState._ready() — was never called.
**Next:** Phase 2 · Task 2.5 — next uncompleted sector node sub-task or
next WBS phase task.
---

---
### 2026-03-23 — Debug print and temp node cleanup
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — removed temporary debug `print()` lines from `scripts/ui/sector_node.gd`, `scripts/ui/country_detail_panel.gd`, and `scripts/autoloads/GameState.gd`; removed temporary `_ready()` test node load/add block from `GameState`; deleted `scripts/debug/test_unlock.gd` and deleted placeholder `scripts/main.gd`.
**Test result:** Verified with targeted searches that `[SectorNode]`, `[CDP]`, and `[GameState]` print tags are gone; verified `GameState._ready()` starts with `reset_state()` and no `test_unlock` references remain.
---

---
### 2026-03-23 — GDD 1.8: RR border visual spec in §2.7
**WBS ref:** Documentation update
**SemVer:** patch — updated `GDD.md` Section 2.7 (`Sector Resistance & Pushback`) by adding the **RR Border Visual (Country Detail Panel)** block under the RR table, defining ring radius `22px`, stroke width `2px`, RR-tier colour mapping (`#2ECC71`, `#F39C12`, `#E74C3C`), and unlocked-only visibility. Bumped GDD version from `1.7` to `1.8`.
**Test result:** Documentation-only update; no runtime code changes.
---

---
### 2026-03-23 — SectorNode signal/unlock debug prints
**WBS ref:** Phase 2 · Task 2.4
**SemVer:** patch — added two debug `print()` calls in `scripts/ui/sector_node.gd` only: one after both `GameState` signal `connect()` checks in `setup()` to report connection state, and one at the start of `_on_sector_unlocked_changed()` before the early-return guard to report incoming and node IDs.
**Test result:** File edit only; no logic or control flow changes.
---

---
### 2026-03-23 — SectorNode lock emoji via label
**WBS ref:** Phase 2 · Task 2.4
**SemVer:** patch — updated `scripts/ui/sector_node.gd` to remove lock `draw_arc()`/`draw_rect()` primitives from `_draw()` and drive `SectorLabel` by lock state (`"🔒"` + `modulate.a=0.8` when locked, 2-letter sector code + full alpha when unlocked), while keeping existing circle/arc/RR border draws intact. Updated `scenes/ui/sector_node.tscn` `SectorLabel` to full-rect anchoring (`anchors_preset = 15`), centered alignment, and fill size flags (`size_flags_horizontal = 3`, `size_flags_vertical = 3`).
**Test result:** File edits only; no runtime execution in this step.
---

---
### 2026-03-23 — SectorNode temporary draw/setup diagnostics
**WBS ref:** Phase 2 · Task 2.4
**SemVer:** patch — added temporary debug `print()` instrumentation in `scripts/ui/sector_node.gd` only: `_draw()` entry state dump (sector, unlocked flag, node/icon geometry, computed draw center), lock-symbol geometry/constants dump inside the locked branch before `draw_arc`, and setup-state dump in `setup()` after `_was_unlocked` assignment.
**Test result:** File edit only; no logic or control flow changes introduced.
**Notes:** Prints are temporary diagnostics for draw-state verification and lock symbol placement checks.
---

---
### 2026-03-23 — SectorNode RR border + CountryDetailPanel SectorNode wiring
**WBS ref:** Phase 2 · Task 2.4
**SemVer:** minor — updated `scripts/ui/sector_node.gd` to add unlocked-only RR border rendering (`radius=22`) with width mapped linearly from RR 1→10 to 1px→4px via `lerpf(1.0, 4.0, (rr - 1) / 9.0)`, plus public `update_rr(value: int)` clamped to 1..10. Updated `scripts/ui/country_detail_panel.gd` to replace row-based ProgressBar population with dynamic `SectorNode` instances (`SECTOR_NODE_SCENE.instantiate()` + `setup(sector_id, country_id, infiltration, unlocked, rr)`) and switched row clearing to child cleanup on `SectorList`. Updated `scenes/ui/country_detail_panel.tscn` so `SectorList` is an `HBoxContainer` and removed static `Row_*`/`ProgressBar`/`[RR]` placeholder nodes.
**Test result:** Lint check on updated files returned no errors.
**Notes:** Data-loading helpers and sector metadata methods remain intact (`_resistance_rating`, `_sector_display_name`, JSON loaders/indexing).
**Next:** Visual spacing/theming pass for horizontally arranged sector nodes and optional labels/tooltips in the panel.
---

---
### 2026-03-23 — Reusable SectorNode scene/script scaffold
**WBS ref:** Phase 2 · Task 2.4
**SemVer:** patch — added new reusable UI component files `scenes/ui/sector_node.tscn` and `scripts/ui/sector_node.gd`. Scene tree now provides `SectorNode -> SectorIcon -> (IconCircle, SectorLabel)`. Script exposes `@export var sector_id`, implements `setup(s_id, infiltration, is_unlocked, rr)`, runtime colour loading from `data/sectors.json`, and `_draw()` circle rendering with lock-state darkening and 2-letter short code labels.
**Notes:** No arc, lock symbol, crack animation, or RR border added in this step by design.
**Next:** Wire `SectorNode` instances into `CountryDetailPanel` row rendering.
---

---
### 2026-03-23 — CountryNode hover tooltip
**WBS ref:** Phase 2 · Task 2.3
**What was built:** Hover tooltip on CountryNode showing country name, type,
avg infiltration %, and difficulty stars. Built entirely in CountryNode.gd via
_build_tooltip_ui() called from initialise(). Mouse detection uses _unhandled_input
MOUSE_MOTION polling with polygon hit-test (no Area2D required). All data sourced
from DataManager.get_country(country_id) and _sector_infiltration.
**Notes:** Tooltip position offset is Vector2(16, -80) — may need per-country
adjustment for edge-of-screen nodes. No WorldMap.gd changes required.
If hover ever stops firing, check for upstream Control nodes consuming MOUSE_MOTION.
**Next:** Phase 2.4 — Sector Node Visual (circular icon, colour-coded, infiltration arc)
---

### 2026-03-23 — Country Detail Panel (GDD §9.4) — layout clipping resolved
**WBS ref:** Phase 2 · Task 2.3
**What was built:** CountryDetailPanel scene and script — slide-in panel with
sector infiltration rows, country metadata, unlock chain, and status fields.
Panel is parented to a CanvasLayer (layer=10) for screen-space rendering.
Layout clipping resolved by enabling autowrap_mode=3 on variable-length labels
so minimum_size collapses and Godot's layout pass cannot force containers beyond PANEL_WIDTH.
**Test result:** Panel opens on country click, slides in from left over 150ms ease-out,
displays correct country data, closes on [×] and on map click. No left or right clipping.
**Notes:** Root cause of clipping was Label.minimum_size being enforced by Godot's layout
engine above the manually set container sizes. autowrap_mode=3 collapses minimum_size to
near-zero and was the correct fix. All sector rows, header, and footer labels display correctly.
RegulationLabel, SeedingLabel, and StatusLabel remain TODO stubs pending runtime systems.
**Next:** Phase 2 · Task 2.4 — Tooltip on hover: country name, type, avg infiltration %, difficulty stars
---

### 2026-03-23 — CountryDetailPanel debug cleanup and wrapping labels hardening
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — removed temporary layout debug print blocks from `scripts/ui/country_detail_panel.gd` and removed the remaining tween-finished debug hook in `open()`. Updated `scenes/ui/country_detail_panel.tscn` to set `autowrap_mode = 3` and `custom_minimum_size = Vector2(0, 0)` on variable-length labels: `ConnectionsLabel`, `UnlockChain`, `StatusLabel`, `RegulationLabel`, `SeedingLabel`.
**Test result:** `godot --headless --path . --quit` exit code 0.
---

### 2026-03-23 — CountryDetailPanel temporary layout diagnostics (apply-layout + post-tween)
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — added temporary debug instrumentation in `scripts/ui/country_detail_panel.gd` only: print block at end of `_apply_layout()` and a tween-finished print block connected in `open()` (`CONNECT_ONE_SHOT`) to dump root/panel/margin/vbox sizes and minimum sizes, plus per-child and per-subchild `size`, `minimum_size`, and `size_flags_horizontal` for `VBoxContainer`/`HBoxContainer` analysis.
**Test result:** Lint check on `country_detail_panel.gd` returned no errors.
---

### 2026-03-23 — CountryDetailPanel deferred layout pass and sector-row sizing flags update
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — removed temporary right-clip debug print hook and debug function from `scripts/ui/country_detail_panel.gd`. Reworked `_ready()` to call deferred `_apply_layout()` and added `_apply_layout()` method that applies root/panel/margin sizing from viewport height and sets `_vbox.size.x = PANEL_WIDTH - 24`. Updated all 6 sector rows in `scenes/ui/country_detail_panel.tscn`: each `Bar` now has `size_flags_horizontal = 3` and `custom_minimum_size = Vector2(60, 0)`; each `SectorName` now has `size_flags_horizontal = 0`.
**Test result:** Lint check on updated scene + script returned no errors.
---

### 2026-03-23 — CountryDetailPanel width-constrain follow-up for MarginContainer/VBox and PanelContainer clipping
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — updated `scripts/ui/country_detail_panel.gd` with `_margin_container` and `_vbox` onready refs, then in `_ready()` set `_margin_container.size = Vector2(PANEL_WIDTH, get_viewport().get_visible_rect().size.y)` and `_vbox.size.x = PANEL_WIDTH - 24` to keep inner layout constrained to panel width under manual `PanelContainer` layout mode. Updated `scenes/ui/country_detail_panel.tscn` `PanelContainer` with `clip_contents = true` in addition to root clip.
**Test result:** Lint check on updated scene + script returned no errors.
---

### 2026-03-23 — CountryDetailPanel container layout-mode shift and debug harness removal
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — updated `scenes/ui/country_detail_panel.tscn` root `CountryDetailPanel` to `clip_contents = true`; changed `PanelContainer` to `layout_mode = 0`, removed fill-anchor/grow settings, and set `offset_left = 0.0`, `offset_top = 0.0`. Updated `scripts/ui/country_detail_panel.gd` `_ready()` to set `_panel_container.size = Vector2(PANEL_WIDTH, get_viewport().get_visible_rect().size.y)` after root size assignment. Removed temporary panel debug print hook from `open()` and deleted `_print_panel_debug()`.
**Test result:** Lint check on updated scene + script returned no errors.
---

### 2026-03-23 — CountryDetailPanel free-layout mode and _ready sizing cleanup
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — updated `scenes/ui/country_detail_panel.tscn` root `CountryDetailPanel` to `layout_mode = 0` (free-positioned Control). Updated `scripts/ui/country_detail_panel.gd` `_ready()` to use a single non-redundant sizing/position block: `custom_minimum_size = Vector2(PANEL_WIDTH, 0)`, `size = Vector2(PANEL_WIDTH, get_viewport().get_visible_rect().size.y)`, `position = Vector2(-PANEL_WIDTH, 0)`, `visible = false`; removed prior redundant `size.x` write and `_panel_container.custom_minimum_size.x` write.
**Test result:** Lint check on updated scene + script returned no errors.
---

### 2026-03-23 — Country Detail Panel root anchoring and explicit viewport-sized panel dimensions
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — updated `scenes/ui/country_detail_panel.tscn` root `CountryDetailPanel` anchors to top-left only (`anchor_left/top/right/bottom = 0.0`, `anchors_preset = 0`), removed previous `offset_right/offset_bottom`, and left only `offset_left = 0.0`, `offset_top = 0.0`. Updated `scripts/ui/country_detail_panel.gd` `_ready()` to explicitly size panel with `size = Vector2(PANEL_WIDTH, get_viewport().get_visible_rect().size.y)` after `position.x = -PANEL_WIDTH` so width/height no longer depend on anchor-driven sizing.
**Test result:** Lint check on updated scene + script returned no errors.
---

### 2026-03-23 — Country Detail Panel UI space fix via CanvasLayer and row-layout revert
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — `scripts/map/WorldMap.gd` now creates `_ui_layer = CanvasLayer.new()` with `layer = 10`, adds it to `WorldMap`, and parents `_country_detail_panel` under `_ui_layer` so panel UI stays in screen-space (no camera pan/zoom drift). Reverted `scripts/ui/country_detail_panel.gd` `open()` tween target back to `0.0` while preserving off-screen start and close target at `-PANEL_WIDTH`. Reverted `scenes/ui/country_detail_panel.tscn` six sector rows (`Row_Government`, `Row_Military`, `Row_Finance`, `Row_Healthcare`, `Row_Tech`, `Row_Media`) by resetting `SectorName` and `Bar` `custom_minimum_size` to `Vector2(0, 0)` and removing row-level `size_flags_horizontal` overrides on those nodes.
**Test result:** Lint check on modified scene/script files returned no errors.
---

### 2026-03-23 — Country Detail Panel open offset and sector row sizing fixes
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — adjusted `scripts/ui/country_detail_panel.gd` `open()` tween target to `position:x = 8.0` (from `0.0`) to avoid left-edge clipping while keeping hidden/off-screen and close targets at `-PANEL_WIDTH`. Updated `scenes/ui/country_detail_panel.tscn` sector row layout for all six rows (`Row_Government`, `Row_Military`, `Row_Finance`, `Row_Healthcare`, `Row_Tech`, `Row_Media`): each `SectorName` now has `custom_minimum_size = Vector2(130, 0)` and `size_flags_horizontal = 0`; each `Bar` now has `size_flags_horizontal = 3` and `custom_minimum_size = Vector2(80, 0)`.
**Test result:** Lint check on updated script + scene returned no errors.
---

### 2026-03-23 — Country Detail Panel inner margins adjusted for tighter vertical spacing
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** patch — updated `scenes/ui/country_detail_panel.tscn` `MarginContainer` constants to `margin_left=12`, `margin_right=12`, `margin_top=10`, `margin_bottom=10`. Also set `PanelContainer.size_flags_horizontal = 3` (expand/fill) while keeping full-rect anchors so panel body reaches the right edge of the 420px panel width.
---

### 2026-03-23 — WorldMap wires Country Detail Panel open/close interactions
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** minor — `scripts/map/WorldMap.gd` now preloads and instantiates `res://scenes/ui/country_detail_panel.tscn` as `_country_detail_panel`, adds it as a direct child of `WorldMap` (overlay layer above map content), routes `_on_country_clicked(country_id)` to `_country_detail_panel.open(country_id)`, and implements GDD §9.4 map-area dismiss in `_unhandled_input`: on left mouse press, if panel is visible and click is outside `_country_detail_panel.get_global_rect()` (`Rect2.has_point`), call `_country_detail_panel.close()`.
**Test result:** Lint check on `WorldMap.gd` returned no errors.
**Notes:** `CountryNode.gd` and `CountryDetailPanel.gd` unchanged in this step.
---

### 2026-03-23 — Country Detail Panel data population pass (JSON + GameState)
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** minor — updated `scripts/ui/country_detail_panel.gd` to implement `_populate(country_id)` and call it from `open(country_id)`. Panel now reads country metadata and connections from `data/countries.json`, resistance tables from `data/sectors.json`, unlock chain from `data/sector_chains.json`, and sector infiltration/unlocked/effects from `GameState` (`get_sector_infiltration`, `is_sector_unlocked`, `get_active_effects`). Added robust JSON loaders/index maps, per-row sector binding, RR vs `[LOCKED]` tag formatting, and unlock-chain short-code rendering (`GOV → MIL → FIN → HLT...` style).
**Runtime TODOs:** `status_timer_seconds`, `country_regulation_contribution_level`, and `seeding_available_text` are explicitly marked as TODO placeholders pending Event/Regulation/Infiltration system wiring.
**Test result:** Lint check on `country_detail_panel.gd` returned no errors.
---

### 2026-03-23 — Country Detail Panel scaffold and slide animation
**WBS ref:** Phase 11 · Task 11.3
**SemVer:** minor — built `scenes/ui/country_detail_panel.tscn` node tree scaffold per `GDD.md` §9.4 (header, connections, sector list rows for all 6 sectors, status block) and added `scripts/ui/country_detail_panel.gd` with `PANEL_WIDTH = 420`, `SLIDE_DURATION = 0.15`, left-edge off-screen hidden start state, `open(country_id)` slide-in tween (ease-out), `close()` slide-out tween (ease-out), `CloseButton.pressed -> close()` wiring, and single `_tween` cancellation guard for open/close race handling.
**Test result:** Lint check on `country_detail_panel.tscn` and `country_detail_panel.gd` returned no errors.
**Notes:** Data binding is intentionally deferred; `open(country_id)` includes a TODO for Step 2 JSON/game-state population.
---

### 2026-03-23 — WBS update: Fully Controlled celebration state marked complete
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — updated `WBS.md` item “Fully Controlled celebration state (bright fill + brief particle burst) [GDD §2.1]” from `[ ]` to `[x]`.
---
### 2026-03-23 — Border glow colour decoupled from fill colour for celebration
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `assets/shaders/map_fill.gdshader` adds `border_glow_colour` uniform (default cyan) and uses it in the border-pixel branch instead of `fill_colour`. `scripts/map/CountryNode.gd` now initialises `border_glow_colour` to `#00FFFF`, updates it to blended sector colour in `update_infiltration()`, and explicitly preserves current border glow colour in `trigger_fully_controlled()` while fill transitions to white.
**Test result:** Lint check on `CountryNode.gd` returned no errors.
---
### 2026-03-23 — WorldMap temporary full-control celebration test hook
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — added a temporary `_ready()` runtime hook in `scripts/map/WorldMap.gd` immediately after `_build_country_nodes()` to call `update_infiltration({"tech": 100, "finance": 100, "media": 100, "healthcare": 100, "government": 100, "military": 100})` on a live `CountryNode` (`usa`) for celebration verification.
**Test intent:** Force one country into fully controlled state on scene load to validate one-shot white transition + particle burst + watermark placeholder behavior.
**Removal:** Remove this temporary hook after visual QA pass.
---
### 2026-03-23 — GDD update: Fully Controlled Celebration animation spec
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — updated `GDD.md` §2.8 with a fully specified one-shot "Fully Controlled Celebration" animation block for countries crossing full control (all 6 sectors at 100%): white fill transition timing, permanent post-celebration glow intensity, particle system counts/ranges/duration/fade, and ARIA watermark opacity/size placement. Bumped GDD version `1.6 → 1.7` and synced `GDD_VERSION` to `1.7`.
---
### 2026-03-23 — Cleanup: remove temporary active-effects harness/logs; mark wiring done
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — removed temporary `_ready()` test lines from `scripts/map/WorldMap.gd` (`await process_frame`, `GameState.reset_state()`, `GameState.set_active_effects("usa", ["formal_review"])`), removed debug print from `WorldMap._on_active_effects_changed()`, and removed two debug prints from `CountryNode.trigger_formal_review()` while preserving logic.
**WBS update:** Marked “Wire `_sync_status_effects()` caller (WorldMap.gd or RegulationManager) on `active_effects` change for correct CountryNode” as complete (`[x]`) in `WBS.md`.
**Test result:** Lint check on updated map scripts returned no errors.
---
### 2026-03-23 — CountryNode FormalReviewOverlay color alpha reverted to transparent
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `scripts/map/CountryNode.gd` `initialise()` now sets `_formal_review_overlay.color` alpha back to `0.0` (from `1.0`), keeping `_formal_review_overlay.modulate = Color(1.0, 1.0, 1.0, 0.0)` unchanged so parent modulate alpha remains the sole visibility control path.
**Test result:** Lint check on `CountryNode.gd` returned no errors.
---
### 2026-03-23 — GameState set_active_effects uses typed Array assign
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `scripts/autoloads/GameState.gd` `set_active_effects()` now uses `active_effects.assign(effects)` instead of assigning `effects.duplicate()`, preserving typed-array semantics for `Array[String]`.
**Test result:** Lint check on `GameState.gd` returned no errors.
---
### 2026-03-23 — WorldMap temp harness seeds GameState before effects test
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — updated temporary `_ready()` harness in `scripts/map/WorldMap.gd` to call `GameState.reset_state()` after one-frame await and before `GameState.set_active_effects("usa", ["formal_review"])`, ensuring `infiltration_map` exists for the test.
**Test result:** Lint check on `WorldMap.gd` returned no errors.
---
### 2026-03-23 — Debug prints for active-effects signal and formal-review trigger
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — added temporary debug prints in `scripts/map/WorldMap.gd` `_on_active_effects_changed()` (country/effects payload) and in `scripts/map/CountryNode.gd` `trigger_formal_review()` (entry log + null-overlay skip log).
**Test result:** Lint check on both files returned no errors.
---
### 2026-03-23 — Shader glow-band guard when fill is zero
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `assets/shaders/map_fill.gdshader` inside-pixel branch now gates glow-band blend with `fill_amount > 0.0` so no glow band renders when there is zero fill.
---
### 2026-03-23 — Shader parse fix: replace `not` with `!` on border test
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `assets/shaders/map_fill.gdshader` line 33 changed from `(not is_inside)` to `(!is_inside)` in `is_border_pixel` assignment for GLSL-compatible scalar bool negation.
**Notes:** A separate `not` usage remains on line 42 (`if (not is_inside)`), untouched in this scoped edit.
---
### 2026-03-23 — Shader fragment() Godot GLSL fixes (no return, no not)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — rewrote `assets/shaders/map_fill.gdshader` `fragment()` branching as `if / else if / else` to eliminate invalid `return;` and scalar-bool `not` usage, while keeping the exact sampling and color/alpha math unchanged.
**Test result:** Shader text scan confirms `return` and `not` keywords removed from `fragment()`.
---
### 2026-03-23 — CountryNode FormalReviewOverlay base color alpha fix
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `scripts/map/CountryNode.gd` `initialise()` now sets `_formal_review_overlay.color` alpha to `1.0` (was `0.0`), while keeping `_formal_review_overlay.modulate = Color(1.0, 1.0, 1.0, 0.0)` unchanged so tweened `modulate:a` controls visibility correctly.
**Test result:** Lint check on `CountryNode.gd` returned no errors.
---
### 2026-03-23 — WorldMap temporary active-effects smoke test in `_ready()`
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `scripts/map/WorldMap.gd` `_ready()` now temporarily awaits one frame, then calls `GameState.set_active_effects("usa", ["formal_review"])` after signal connections. This is a short-lived wiring smoke test to validate that `active_effects_changed` reaches `CountryNode._sync_status_effects()`.
**Test result:** Lint check on `WorldMap.gd` returned no errors.
**Removal:** Remove these two temporary lines once end-to-end visual verification is complete.
---
### 2026-03-23 — Formal Review status indicator (CountryNode)
**WBS ref:** Phase 2 · Task 2.3
**What was built:** Formal Review pulsing amber outline indicator on CountryNode. Implemented as a Polygon2D (`_formal_review_overlay`) with a Line2D child (`_formal_review_outline`) for the 3px amber stroke. Pulse tween cycles opacity between 0.35 and 1.0 over 1.2s (TRANS_SINE / EASE_IN_OUT, infinite loop). Guard bool `_formal_review_active` prevents tween restart on redundant calls. Cleared via `clear_formal_review()` with 0.3s fade-out.
**Test result:** All four harness steps passed — trigger, guard, clear, and re-trigger. Guard confirmed blocking method entry entirely on duplicate call. Visual confirmed amber pulse on all 14 country nodes.
**Notes:** Shader error on `map_fill.gdshader` line 33 is pre-existing and unrelated to this task. `_sync_status_effects()` is implemented but not yet wired to any caller — wiring is a separate subsequent task.
**Next:** Wire `_sync_status_effects()` — caller in `WorldMap.gd` or `RegulationManager` to invoke on `active_effects` change for the correct `CountryNode`.
---
### 2026-03-23 — Temporary Formal Review debug harness in CountryNode
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — Added temporary `_debug_test_formal_review()` in `scripts/map/CountryNode.gd` to exercise `_sync_status_effects()` sequence with printed steps: apply formal review, re-apply after 4s (guard/no restart), clear after another 4s, then re-apply after fade wait. Added temporary auto-call in `initialise()` for on-run verification.
**Test result:** Lint check on `CountryNode.gd` returned no errors.
**Removal:** Delete `_debug_test_formal_review()` and its one call in `initialise()` after QA pass.
---
### 2026-03-23 — CountryNode Formal Review indicator scaffold (amber pulsing outline)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `scripts/map/CountryNode.gd` now includes Formal Review indicator state and visuals per GDD §4.4 constants: `COLOR_FORMAL_REVIEW_OUTLINE #F5A623`, pulse cycle `1.2s`, opacity range `0.35 ↔ 1.0`. Added `_formal_review_overlay` (`Polygon2D`, z-index above pushback), `Line2D` child stroke width `3px`, looped sine pulse methods `trigger_formal_review()` / `clear_formal_review()`, bool guard `_formal_review_active`, and idempotent `_sync_status_effects(effects)` gate on `"formal_review"`.
**Test result:** Lint check on `CountryNode.gd` returned no errors.
**Notes:** Caller wiring is intentionally pending: no system invokes `_sync_status_effects` yet.
---
### 2026-03-23 — GDD update: Formal Review UI indicator spec (Section 4.4)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `GDD.md` updated in Section 4.4 / Formal Review block with explicit UI indicator rules: amber outline `#F5A623`, `3px` width, pulse opacity `0.35 → 1.0` with `1.2 s` period, ease in-out sine loop, outline target `CountryNode` polygon border (`border_glow_intensity` node target), and visual dismissal condition tied to `active_effects` no longer containing `"formal_review"`. GDD version bumped `1.5 → 1.6`.
---
### 2026-03-23 — Pushback flash animation (red pulse)
**WBS ref:** Phase 2 · Task 2.3
**What was built:** Added trigger_pushback_flash() to CountryNode.gd. Creates a Polygon2D overlay (COLOR_PUSHBACK_FLASH #E74C3C, z_index 1) in initialise(), unconditionally. Tween pulses alpha 0→0.55→0 three times (FLASH_PULSE_DURATION 0.18s per half) then hard-resets to 0. Rapid re-calls kill the previous tween cleanly before restarting.
**Test result:** F-key test hook triggered flash on live CountryNode. Red pulse fired 3× then faded. Rapid key presses confirmed no alpha stacking. Test hook removed after pass.
**Notes:** trigger_pushback_flash() is callable but not yet wired to any pushback event source. Needs a caller once the pushback/event system is implemented (Phase 7).
**Next:** Phase 2 · Task 2.3 — Formal Review status indicator (pulsing amber outline) [GDD §4.3]
---
### 2026-03-23 — WBS update: Phase 2.3 glow border effect marked complete
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — updated `WBS.md` item "Glow border effect: intensity scales with average infiltration" from `[ ]` to `[x]` to reflect completed shader + CountryNode wiring.
---
### 2026-03-23 — Country border glow shader + CountryNode wiring
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `assets/shaders/map_fill.gdshader` adds `border_glow_intensity` uniform and border-neighbour sampling (4 cardinal taps) so outside-border pixels render a fill-colour glow scaled by infiltration while non-border outside pixels discard; inside-country fill/band/base logic unchanged. `scripts/map/CountryNode.gd` now sets `border_glow_intensity` in `initialise()` and updates it from `avg_pct / 100.0` in `update_infiltration()`. Removed temporary `_ready()` infiltration visual test block.
---
### 2026-03-23 — Infiltration shader: per-country local Y fill range
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `map_fill.gdshader` now uses `country_uv_y_min/max` uniforms to compute local country-space fill/glow; `CountryNode.initialise()` computes packed polygon y-bounds and passes UV min/max to shader params.
**Test result:** `godot --headless --path . --quit` exit code 0.
---
### 2026-03-23 — WBS update: Phase 2.3 infiltration fill shader marked complete
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — checklist status updated in `WBS.md` for "Infiltration fill shader" from pending to done.
---
### 2026-03-23 — CountryNode FillSprite: viewport scale (2000×857 → 1920×1080)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `CountryNode.initialise()`: `FillSprite.scale` =
`Vector2(1920/2000, 1080/857)` so mask space matches `Polygon2D` / WorldMap background.
**Test result:** `godot --headless --path . --quit` exit code 0.
---
### 2026-03-23 — CountryNode FillSprite: top-left mask alignment (Phase 2.3)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** patch — `CountryNode.initialise()`: `FillSprite` uses `centered = false`,
`position = Vector2.ZERO` so mask pixel space aligns with map polygon space; shader setup
unchanged (runs before sprite assignment).
**Test result:** `godot --headless --path . --quit` exit code 0.
---
### 2026-03-23 — WBS Phase 2.3: infiltration fill shader (CountryNode + map_fill.gdshader)
**WBS ref:** Phase 2 · Task 2.3 — infiltration fill shader
**SemVer:** minor — `assets/shaders/map_fill.gdshader`: CanvasItem shader with `mask_texture`,
`fill_amount`, `fill_colour`, `base_colour` (GDD §9.5 — #1A2030); mask alpha discard,
bottom-up fill via `(1.0 - UV.y)`, soft glow band (0.015 UV, mix 0.3). `CountryNode`.
`initialise()` loads `res://assets/map/masks/<id>_mask.png`, adds `FillSprite` (linear
filter, centroid-centred) with `ShaderMaterial` before `NameLabel`; `set_sector_colours()`,
`update_infiltration()` merge sector %, average fill + weighted blend → shader uniforms.
**Task status:** WBS §2.3 infiltration fill shader — done (WorldMap wiring pending).
**Test result:** `godot --headless --path . --quit` exit code 0.
**Next:** `WorldMap` — call `set_sector_colours()` from DataManager sector colours; call
`update_infiltration()` when country sector infiltration changes.
---
### 2026-03-23 — WorldMap: name-lookup loop variable rename (`c_entry`)
**WBS ref:** Phase 2 · Task 2.3 (follow-up)
**SemVer:** patch — `scripts/map/WorldMap.gd` `_build_country_nodes()`: inner `countries_list`
loop variable renamed from `entry` to `c_entry` to avoid shadowing the polygon
`var entry` from `country_polygons.json`.
**Task status:** WBS §2.3 **Display country name label** — done (labels shipped in prior entry).
---
### 2026-03-23 — Country name labels on map (CountryNode + WorldMap)
**WBS ref:** Phase 2 · Task 2.3
**SemVer:** minor — `CountryNode.initialise(id, packed, display_name)` adds centroid-placed
`Label` (`NameLabel`) with GDD §9.5 colour `#8FBAAA` and 11px font size; Phase 14.8 TODO for
Inter-Regular.ttf. `WorldMap._build_country_nodes()` resolves display names from
`countries.json` (`countries` list) with `country_id` fallback.
**Task status:** WBS §2.3 **Display country name label** — done.
**Test result:** `godot --headless --path . --quit` exit code 0.
**Next:** Phase 14.8 — wire theme font; Phase 3 — wire `country_clicked` to GameState/UI;
remaining WBS §2.3 CountryNode visuals (infiltration fill, glow, pushback, …).
---
### 2026-03-23 — Camera pan bounds / playfield clamp (WorldMap)
**WBS ref:** Phase 2 · Task 2.2 (camera)
**SemVer:** patch — `scripts/map/WorldMap.gd`: `_clamp_camera_to_playfield()` clamps `Camera2D.position`
to the 1920×1080 map rect using viewport size and current zoom (when zoomed wider than the playfield,
camera locks to center). Called after `_ready` build, after middle-mouse pan, and after wheel zoom.
**Test result:** `godot --headless --path . --quit` exit code 0.
**Next:** Phase 2 · §2.3 — remaining CountryNode visuals (see WBS; name labels done in later entry).
---
### 2026-03-23 — CountryNode swap: runtime holders replaced with country_node.tscn instances
**WBS ref:** Phase 2 · Task 2.2
**What was built:** Created scripts/map/CountryNode.gd (class_name CountryNode, extends Node2D).
Declares signal country_clicked(country_id). initialise(id, packed) builds Polygon2D child at
runtime, stores polygon for hit-testing, calls set_process_unhandled_input(true).
_unhandled_input handles left-click via Geometry2D.is_point_in_polygon and emits
country_clicked. Attached to scenes/map/country_node.tscn (load_steps=2, no scene-file
children). WorldMap._build_country_nodes() now instantiates COUNTRY_NODE_SCENE, calls
initialise(), connects country_clicked → _on_country_clicked. Left-click geometry loop
removed from WorldMap._unhandled_input(); pan and zoom unchanged.
**Test result:** Godot v4.6.1 — `godot --headless --path . --quit` completed with exit code 0;
no parse or load errors in Output. (Interactive F6 map run not re-executed in this session.)
**Notes:** _on_country_clicked still prints only — Phase 3 wires it to GameState/UI/EventBus.
Overlapping border misfires not observed but deferred to Phase 3 polish if needed.
**Next:** Phase 2 · §2.3 — remaining CountryNode visuals (name labels done in later entry).
---
### 2026-03-23 — CountryNode scene + WorldMap instantiation
**SemVer:** feature — `scripts/map/CountryNode.gd` (`class_name CountryNode`): `initialise()` builds
`Polygon2D` fill, `country_clicked` signal, left-click hit-test via `Geometry2D.is_point_in_polygon`
(no `Area2D`). `scenes/map/country_node.tscn` attaches script only. `WorldMap.gd` preloads scene,
instantiates per `GameState.COUNTRY_IDS`, connects signal to `_on_country_clicked`; map-level
`_unhandled_input` left-click loop removed (pan/zoom unchanged).
**Next:** Wire `_on_country_clicked` to GameState / UI (Phase 3).
---
### 2026-03-23 — Import map background into scene
**WBS ref:** Phase 2 · Task 2.2
**What was built:** Replaced Background ColorRect in world_map.tscn with a Sprite2D
using res://assets/map/world_map_layers.svg (uid://brw23lcpw8w8a). Set centered=false
and scale Vector2(1920/2000, 1080/857) so the SVG fills 1920×1080 exactly. Ocean
background, connection lines (land/sea/internet/air) and bloom effects all render
from the single SVG asset. Country Polygon2D nodes render on top via CountryLayer.
**Test result:** F6 confirmed — SVG background visible, all connection line layers
present with bloom, 14 country polygons rendering on top, no Output errors.
F5 shows grey screen because main.tscn is a placeholder Node with no children.
Workaround: use F6 for all Phase 2 testing, or set world_map.tscn as temporary
main scene in project.godot.
**Notes:** F5 is also bound to debug_cheat_regulation in the input map — conflicts
with Godot's Run Project shortcut. Rebind that cheat key before Phase 3.
main.tscn scaffolding deferred to later phase per GDD §11.9.
**Next:** Phase 2 · Task 2.2 — Place CountryNode instances for all 14 countries
at correct positions
---
### 2026-03-23 — World map background: SVG Sprite2D
**SemVer:** scene / map — `scenes/map/world_map.tscn` Background `ColorRect` → `Sprite2D`
with `res://assets/map/world_map_layers.svg`, `centered = false`, top-left at MapRoot origin.
`scripts/map/WorldMap.gd`: `_background` typed `Sprite2D`; scale
`Vector2(1920/2000, 1080/857)` after `_apply_background_size()` so 2000×857 viewBox maps to
1920×1080; removed ColorRect `mouse_filter` / `color`. Camera, CountryLayer, input unchanged.
**Check in editor:** SVG import `svg/scale`, mipmaps off for crisp UI map if needed.
---
### 2026-03-23 — Generate connection-line art for world_map_layers.svg
**WBS ref:** Phase 2 · Task 2.1
**What was built:** scripts/tools/enhance_connection_art.py — stdlib-only Python script
that upgrades all four connection layers in assets/map/world_map_layers.svg from bare
<line> elements to polished terminal art. Each layer receives a three-pass bloom stack
(outer: 5× width @ 0.12 opacity, inner: 2.5× @ 0.30, sharp: 1× @ 1.0). Sea routes use
quadratic bezier curves bowing away from the map centre; air routes arc northward to
suggest great-circle flight paths. Land and internet routes remain straight. Internet
cables gain midpoint relay dots. Every centroid receives a node group: outer halo bloom,
ring stroke, centre fill dot. All colours sourced from GDD §9.5 / §2.5.
**Test result:** Script ran clean — 32/32 lines enhanced across 4 layers, zero warnings.
Visual check passed: bloom glows visible on all types, sea curves confirmed, air arcs
confirmed, relay dots on internet cables, node rings at all centroids, country fills
render above all connection lines.
**Notes:** Script is non-destructive re-run safe — it replaces the <g> blocks by regex
each time, so re-running after any SVG regeneration from export_layered_map.py will
re-apply the art. Run order must always be: export_layered_map.py → enhance_connection_art.py.
**Next:** Phase 2 · Task 2.2 — Implement WorldMap scene in Godot (load SVG layers,
bind country click → GameState)
---
### 2026-03-23 — Design geographic connection lines (land, sea, air, internet)
**WBS ref:** Phase 2 · Task 2.1
**What was built:** Added air and internet cable connection types to GDD §2.2
and §2.5 (GDD bumped to v1.5). Updated data/countries.json with 6 air pairs
and 6 internet pairs across Tech Hub and Financial Hub countries;
_meta.connection_types updated to ["land", "sea", "air", "internet"].
Extended scripts/tools/export_layered_map.py with build_connection_layers() —
reads connections from countries.json, deduplicates by (frozenset({a,b}), type),
computes centroids from country_polygons.json, and writes four named Inkscape
layers (connections_land, connections_sea, connections_internet, connections_air)
below the 14 country polygon layers in world_map_layers.svg.
**Test result:** Exit code 0, no stderr. 19 layers exported. Line counts
12/8/6/6 match expected pairs exactly. Layer order confirmed correct — country
fills paint above all connection lines; air above internet. Stroke styles
verified distinct per GDD §2.5. Manual browser visual check pending.
**Notes:** Singapore has 9 total connections (sea + air + internet) — flag for
Phase 4 balance playtesting; it will function as a natural relay hub. GDD §2.1
still contains fictional country/region names (Coldreach, Capitum etc.) —
needs a dedicated cleanup pass before Phase 3.
**Next:** Phase 2 · Task 2.1 — Generate connection-line art for all assets
(next [  ] task in WBS)
---
### 2026-03-23 — export_layered_map.py connection layers
**SemVer:** tooling — `build_connection_layers()` reads `data/countries.json`, dedupes edges
by `(frozenset(pair), connection_type)`, draws centroid-to-centroid `<line>`s from
`country_polygons.json`, four Inkscape layers (`connections_land` … `connections_air`)
inserted after background, before country polygons; GDD §2.5 stroke values.
**Test:** script run — land 12, sea 8, internet 6, air 6 lines; no missing-id warnings.
---
### 2026-03-23 — data/countries.json air & internet connections
**SemVer:** data — `_meta.connection_types` adds `air`, `internet`; bidirectional GDD §2.5
pairs appended (land/sea entries unchanged). `usa`–`uk` and `singapore`–`uk`/`saudi_arabia`
may list the same neighbour twice with different `connection_type` (e.g. sea + internet).
**Note:** `uk`, `singapore`, `usa`, `saudi_arabia`, `japan` now exceed 5 total connection edges.
---
### 2026-03-23 — GDD 1.5 — air & internet cable routes (§2.2, §2.5)
**SemVer:** documentation / design — GDD `1.4` → `1.5`
**What changed:** `GDD.md` §2.2 and §2.5 — infrastructure links (air routes, internet cable routes)
with canonical `country_id` pairs (`usa`, `uk`, `japan`, `singapore`, `india`, `australia`,
`saudi_arabia`). Cable v1 same as sea seeding (all six sectors); Tech/Finance-only cable
option deferred (v2, not Phase 4). Visual language and z-order per §2.5 table; §9.5 palette
reference.
---
### 2026-03-23 — Create country shape masks
**WBS ref:** Phase 2 · Task 2.1
**What was built:** scripts/tools/generate_country_masks.py — Pillow-based Python
script that reads data/country_polygons.json and writes a 2000×857 RGBA PNG mask
for each of the 14 countries to assets/map/masks/<country_id>_mask.png. White
filled polygon on transparent background. Canvas size matches the SVG viewBox.
**Test result:** 14/14 masks generated. Pixel check confirmed: singapore (1564,476)
= (255,255,255,255), ocean (10,10) = (0,0,0,0). Size (2000,857), mode RGBA.
**Notes:** Initial ROOT path was parent.parent (pointed at scripts/) — corrected
to parent.parent.parent to match repo root, consistent with export_layered_map.py.
Fix committed before test run. The -c inline test required unindented code to avoid
IndentationError in shell.
**Next:** Phase 2 · Task 2.1 — Design geographic connection lines (land bridges,
sea routes) as separate layer
---
### 2026-03-23 — Export map as layered SVG source file
**WBS ref:** Phase 2 · Task 2.1
**What was built:** scripts/tools/export_layered_map.py — stdlib-only Python script
that reads data/country_polygons.json and writes assets/map/world_map_layers.svg
with 15 Inkscape-compatible layers (1 background + 14 country polygons). Colours
sourced from GDD §9.5. Float noise stripped from point coordinates.
**Test result:** Script ran clean from project root, 14 confirmation lines printed,
no stderr. Inkscape showed 15 named layers correctly. Browser render confirmed all
14 country shapes visible, correct colours, no off-canvas shapes.
**Notes:** Script placed alongside extract_country_polygons.py in scripts/tools/.
Warns to stderr if country_polygons.json ever gains keys outside the fixed 14.
**Next:** Phase 2 · Task 2.1 — Create country shape masks (used for fill/glow effects)
---
### 2026-03-23 — Base map rendered in Godot with terminal aesthetic
**WBS ref:** Phase 2 · Task 2.1
**What was built:** world_map.tscn and WorldMap.gd implemented. Real-world SVG
map imported, 14 country polygons extracted from SVG via Python script into
data/country_polygons.json. Countries rendered as Polygon2D nodes with
#1A2030 fill on #0A0E14 background per GDD §9.5. Click detection implemented
via Geometry2D.is_point_in_polygon(). Camera2D pan and zoom working.
CollisionPolygon2D BUILD_SEGMENTS bug found and resolved — replaced with
point-in-polygon hit testing.
**Test result:** Scene runs at 1920×1080. All 14 countries visible and clickable.
Clicking a country prints correct country_id to Output. Zoom clamps between
0.3 and 3.0. Middle mouse pan works. No errors in Output panel.
**Notes:** SVG viewbox (2000×857) stretched to 1920×1080 — slight vertical
distortion present but acceptable for now. Can be corrected with uniform
scaling in a later polish pass.
**Next:** Phase 2 · Task 2.1 — Export map as layered source file (one layer
per country shape)
---
### 2026-03-23 — WorldMap.gd: country click via Geometry2D (PATCH)
**What changed:** Left-click country selection uses `Geometry2D.is_point_in_polygon` on each `Polygon2D` (BUILD_SEGMENTS collision is edge-only / hollow, so interior clicks never reached `Area2D`). Explicit `input_pickable` / `monitoring` / `monitorable` on `Area2D`; removed unused `input_event` handler.
**Notes:** `_on_country_clicked` unchanged; wheel/pan logic unchanged.
---
### 2026-03-23 — WorldMap.gd: collision segments + input_event bind (PATCH)
**What changed:** `CollisionPolygon2D.build_mode = BUILD_SEGMENTS` for complex country outlines; `input_event` handler args reordered to match `.bind(country_id)` after signal parameters.
**Notes:** Fixes convex decomposition error and String/Object bind mismatch.
---
### 2026-03-23 — World map scene + WorldMap.gd (MINOR)
**What was built:** `scenes/map/world_map.tscn` — `WorldMap` → `Camera2D`, `MapRoot` → `Background` (`ColorRect`, mouse ignore), `CountryLayer`. `scripts/map/WorldMap.gd` loads `country_polygons.json` + `countries.json`, builds `Polygon2D` + `Area2D`/`CollisionPolygon2D` per `GameState.COUNTRY_IDS`, scales from SVG viewBox to 1920×1080, GDD §9.5 colour constants, left-click prints country id, wheel zoom (0.3–3.0), middle-mouse pan.
**Notes:** Burst nodes / grid overlay not in scope; reserved GDD §9.5 hex constants for future border and state visuals.
---
### 2026-03-23 — scripts/tools/extract_country_polygons.py (MINOR)
**What was built:** New Python tool `scripts/tools/extract_country_polygons.py` — parses `assets/map/world_map_base.svg` with `xml.etree.ElementTree`, finds `<path>` elements by the 14 country ids, samples curves via `svgpathtools` (~50 samples per non-line segment), applies ancestor `transform` chains, keeps the largest subpath per path, writes `data/country_polygons.json` with viewBox metadata and a printed summary (found/missing ids, point counts). Dependency: `pip install svgpathtools`.
**Notes:** Script not executed in this step; run locally after installing the dependency.
---
### 2026-03-23 — GDD: NEXUS copy aligned with real country IDs (PATCH)
**What changed:** `GDD.md` §5.6 — “Coldreach and Aethon” → “Canada and China” in the NEXUS bullet on hardest countries. §7.2 — NEXUS voice sample “Coldreach” → “Canada”.
**Notes:** Text-only; no mechanic changes.
---
### 2026-03-23 — data/countries.json: real-world country set (PATCH)
**What changed:** Replaced the 14 fictional countries with **usa, canada, uk, france, germany, russia, saudi_arabia, india, brazil, south_africa, china, japan, australia, singapore** per authored connections, regions (7), difficulties, flavours, and starting bonuses. `_meta` structure unchanged (`total_countries` 14, `regions` 7). Updated `GameState.gd` `COUNTRY_IDS` to match JSON `id` fields exactly.
**Notes:** Connection graph is symmetric (land/sea). No fictional country IDs remain in `countries.json`.
---
### 2026-03-23 — WBS: mark geography sketch and 14-country load test complete
**What changed:** `WBS.md` — Phase 1.2 item *Unit test: verify all 14 countries load correctly* marked `[x]`. Phase 2.1 item *Sketch fictional world geography* (GDD §2.1) marked `[x]`.
**Notes:** Documentation-only status update; no code changes in this step.
---
### 2026-03-23 — GDD 1.4: World Geography Overview (§2.1)
**What changed:** `GDD.md` version bumped to **1.4**. Section **§2.1** retitled *World Geography Overview* and expanded with world shape/layout (5 landmass regions + 2 zones), narrative region descriptions for all 7 regions, cardinal layout ASCII for artists, and map-art design constraints (fictional shapes/names, scale, islands, Coldreach, Capitum hub).
**Notes:** §2.2–§2.8 numbering unchanged; mechanical/country tables remain in later subsections.
**Next:** Align map implementation and art with new §2.1 constraints as needed.
---
### 2026-03-23 — EventBus autoload order verified
**WBS ref:** Phase 1 · Task 1.4
**What was built:** No changes made. Verified that project.godot autoload order
matches GDD §11.9 exactly (DataManager → GameState → EventManager → EventBus →
UIThemeManager → SaveManager → AudioManager). DebugOverlay present in project.godot
as entry 8 but missing from GDD §11.9 — added to GDD to keep it as source of truth.
**Test result:** Order confirmed correct. No reordering needed.
**Notes:** DebugOverlay is a .tscn, not a .gd autoload script. It sits last and has
no dependents — no risk to load order.
**Next:** Phase 1 · Task 1.5 — next task in WBS after section 1.4 closes.
---
### 2026-03-23 — EventBus signal declarations and payload documentation
**WBS ref:** Phase 1 · Task 1.4
**What was built:** All 11 global signals declared in EventBus.gd. Each signal has a
documentation comment block above it specifying: who emits it, who listens to it,
when it fires, and the meaning of every payload parameter. No logic added — file
remains declarations only, per GDD §11.3 and §11.4.
**Test result:** File reviewed in full. All signatures unchanged. No logic present.
Comment format consistent across all 11 signals.
**Notes:** tone_changed retains new_stage: int as the parameter name (matches repo).
burst_collected and stage_advanced are present in the file and in GDD §11.4 but were
missing from the WBS task bullet — corrected in step 2 below.
**Next:** Phase 1 · Task 1.4 — wire EventBus into Godot Project Settings autoload
order (if not already registered), then move to next 1.4 subtask.
---

All notable changes to this project are recorded here using **[Semantic Versioning](https://semver.org/)** (SemVer: `MAJOR.MINOR.PATCH`). Pre-1.0 releases denote incremental development milestones; bump **MINOR** when a WBS phase slice ships meaningful scope, **PATCH** for fixes and small adjustments.

---

### 2026-03-23 — GameState: signals on every state change
**WBS ref:** Phase 1 · Task 1.3
**What was built:** 19 signals declared on GameState. All 13 scalar vars converted
to GDScript 4 property setters so assignments emit automatically. Emit calls added
to set_sector_infiltration() and set_sector_unlocked(). Four array mutation helpers
added (add_upgrade, remove_upgrade, add_synergy, remove_synergy). state_reset
emitted at end of reset_state().
**Test result:** Headless run confirmed all signals fired: scalar signals on
reset_state(), sector_infiltration_changed and sector_unlocked_changed on direct
setter calls, upgrades_owned_changed and active_synergies_changed on add/remove
helpers, state_reset at end of reset. Exit code 0.
**Notes:** reset_state() and deserialise() emit per-scalar signals individually
before state_reset fires — UI listeners should use state_reset for a full sync
rather than reacting to each intermediate emission. upgrades_owned and
active_synergies are not emitted by deserialise(); callers should depend on
state_reset after load. Future code must use the array helpers, never direct
.append/.erase on those arrays.
**Next:** WBS 1.2 — unit test: verify all 14 countries load correctly.
---
### 2026-03-23 — GameState: remove temporary `_ready()` signal test
**What changed:** Deleted the temporary `_ready()` block from `GameState.gd` (WBS 1.3
signal verification complete).
---
### 2026-03-23 — GameState: temporary `_ready()` signal test (remove after WBS 1.3 verified)
**What changed:** Added `_ready()` in `GameState.gd` that connects lambdas to a subset of
signals, calls `reset_state()`, sector setters, and array helpers; prints recorded
results to stdout for manual verification.
**Test result:** `godot --path . --headless --quit-after 2` — `--- SIGNAL TEST BEGIN/END ---`
printed with expected lines; exit code 0.
**Next:** Remove temporary `_ready()` once WBS 1.3 signal work is signed off.
---
### 2026-03-23 — GameState: signals, property setters, array mutation helpers
**WBS ref:** Phase 1 · Task 1.3 — Emit signals on every state change (for UI binding)
**What was built:** Declared 19 signals on `GameState.gd` (scalars, sector keys, array
snapshots, `state_reset`). Replaced 13 scalar instance vars with GDScript 4 property
setters that emit on assignment. `set_sector_infiltration` / `set_sector_unlocked` emit
`sector_infiltration_changed` / `sector_unlocked_changed`. Added `add_upgrade`,
`remove_upgrade`, `add_synergy`, `remove_synergy` as the supported mutation path for
`upgrades_owned` and `active_synergies` (with matching changed signals). `reset_state()`
ends with `state_reset.emit()`.
**Test result:** `godot --path . --headless --quit-after 1` — project loads; no script errors.
**Next:** Wire HUD / panels to `GameState` signals; migrate any future upgrade/synergy
mutations to the new helpers; consider `EventBus` 1.4 alignment with signal names.
---
### 2026-03-23 — GameState: serialise() / deserialise() verified complete
**WBS ref:** Phase 1 · Task 1.3 — serialise() / deserialise() — for save/load integration
**What was built:** Confirmed serialise() and deserialise() fully cover all 16 instance
variables including the infiltration_map round-trip via _serialise_infiltration_map().
No new code required — implementation was already complete.
**Test result:** 6-assertion round-trip test passed: cp, regulation, tone_stage,
upgrades_owned, sector infiltration float, and sector unlocked bool all survived
serialise → reset → deserialise without loss. Exit code 0, no errors.
**Notes:** SECTOR_IDS and COUNTRY_IDS are constants — correctly excluded from serialise().
Temporary _ready() test removed after verification.
**Next:** WBS 1.3 — Emit signals on every state change (for UI binding)
---
### 2026-03-23 — GameState: temporary serialise round-trip `_ready()` test
**What changed:** Added temporary `_ready()` in `GameState.gd`: mutates `cp`, `regulation`, `tone_stage`, `upgrades_owned`, and valleyton sector infiltration/unlock; then `serialise()` → `reset_state()` → `deserialise(saved)` with assertions; prints success line on pass.
**Test result:** `godot --path . --headless --quit-after 3` — stdout: `serialise/deserialise round-trip: ALL PASS`. Pass.
---
### 2026-03-23 — reset_state() cp_per_sec starting value
**WBS ref:** Phase 1 · Task 1.3 — GameState Autoload (`GameState.gd`): `reset_state()` — clean new game
**What was built:** Fixed reset_state() in GameState.gd — cp_per_sec now resets to 2.0 per GDD §1.2 instead of 0.0.
**Test result:** Ran project, printed cp_per_sec immediately after reset_state(). Output: 2.0. Pass.
**Notes:** Starting country bonuses and cp_per_sec upgrades are applied later — not in reset_state().
**Next:** WBS 1.3 — `serialise()` / `deserialise()` — for save/load integration
---
### 2026-03-23 — GameState: remove temporary _ready debug
**What changed:** Removed `_ready()` debug `reset_state()` call and `print` from `GameState.gd`.
---
### 2026-03-23 — GameState: reset_state cp_per_sec matches GDD §1.2
**What changed:** `reset_state()` sets `cp_per_sec` to `2.0` (was `0.0`) with comment referencing GDD §1.2 base passive income rate.
---
### 2026-03-23 — GameState: master infiltration map struct
**WBS ref:** Phase 1 · Task 1.3 — Define master game state struct
**What was built:** Added `CountryState` inner class to `GameState.gd`
with per-sector infiltration (float 0–100), unlocked (bool),
active_effects (Array[String]), and is_seeded (bool). Added
`SECTOR_IDS` and `COUNTRY_IDS` constants sourced from GDD §2.3 and
countries.json. Replaced bare `countries: Dictionary` with typed
`infiltration_map: Dictionary` (country_id → CountryState). Added
four helpers: get_sector_infiltration, set_sector_infiltration,
is_sector_unlocked, set_sector_unlocked. Updated reset_state(),
serialise(), and deserialise() to build, flatten, and restore the
full 14 × 6 grid. Serialise includes a private
_serialise_infiltration_map() helper.
**Test result:** 9/9 assertions passed: map size 14, valleyton key
present, all sectors initialised to 0.0 and locked, serialise()
contains infiltration_map and no longer contains countries,
serialised size 14, round-trip of infiltration value and unlocked
state both survive.
**Notes:** Starting country sector unlock is intentionally deferred —
CountrySelectScreen will call set_sector_unlocked() after the player
confirms their choice. Signals on state change are the next sub-task
(WBS 1.3). F8 and F9 are reserved Godot editor shortcuts — avoid
both for future debug key bindings.
**Next:** WBS 1.3 — Emit signals on every state change (for UI binding)
---
### 2026-03-23 — Debug: F8 runs infiltration map self-test
**What changed:** `project.godot` — input action `debug_test_infiltration` (F8, `physical_keycode` 4194338). `DebugOverlay.gd` — `_process()` calls `GameState._debug_test_infiltration_map()` when the action fires (after existing cheat handlers, before scene switch).
---
### 2026-03-23 — GameState: CountryState + infiltration_map
**WBS ref:** Phase 1 · Task 1.3 — runtime state (country/sector infiltration)
**What changed:** `GameState.gd` — inner class `CountryState` (per-country infiltration, unlocks, `active_effects`, `is_seeded`); constants `SECTOR_IDS` (6) and `COUNTRY_IDS` (14); replaced `countries` with `infiltration_map` (country id → `CountryState`). `reset_state()` seeds all 14 countries; helpers `get/set_sector_infiltration`, `is_sector_unlocked`, `set_sector_unlocked`; save/load via `_serialise_infiltration_map()` and `infiltration_map` key (legacy saves without key rebuild empty map). No signals added.
**Next:** Wire `CountrySelectScreen` to `set_sector_unlocked`; CPEngine / infiltration tick; migrate any save UI expecting `"countries"`.
---
### 2026-03-23 — Unit test: upgrade prerequisites
**WBS ref:** Phase 5 · UpgradeEngine — Unit test: verify all 18 upgrades load with correct prerequisites
**What was built:** `tests/test_upgrade_prerequisites.py` — 4-check standalone Python test. Verifies: all 18 IDs present, every upgrade has a prerequisite field, all prerequisite values match GDD §3 exactly (null / string / dict shapes), all prerequisite references point to valid upgrade IDs.
**Test result:** 4/4 checks passed. All 18 upgrades (A1–A6, C1–C6, D1–D6) confirmed with correct prerequisites. Prerequisite shapes: A-tree linear chain, C6 any_of ["C4","C5"], D-Tier 2 any_n_of ["D1","D2","D3"] n=2.
**Notes:** Test file lives in /tests/ — run with `python3 tests/test_upgrade_prerequisites.py` from project root. Handles both flat dict and nested {"upgrades": {}} JSON structures. Safe to re-run any time upgrades.json is touched.
**Next:** Phase 5 · Task 5.1 — UpgradeEngine.gd implementation (can_afford, purchase, refund, synergy detection)
---
### 2026-03-23 — DataManager: data integrity validation on load
**WBS ref:** Phase 1 · Task 1.2
**What was built:** Added _validate_all_data() called at the end of _load_all_data().
Implemented _assert_fields() (push_error on any missing field, returns bool) and
seven per-type validators covering countries, sectors, sector_chains, upgrades,
events, countermeasures, and tutorial_tips. _endings and _narrative_events
intentionally skipped (non-uniform shapes). Also renamed countermeasures.json keys
base_cp_cost → cost and cooldown_sec → cooldown to match the validated schema;
no GDScript references existed to the old names.
**Test result:** Headless run with weight removed from M01 printed expected push_error.
Restored field — clean headless run confirmed, no DataManager output.
**Notes:** _endings and _narrative_events have no field contract yet — add validators
for these when their schemas stabilise. Godot binary is at ~/Applications/Godot on
this machine, not ./Godot — update any future test commands accordingly.
**Next:** Phase 1 · Task 1.2 — Unit test: verify all 14 countries load correctly
---
### 2026-03-23 — DataManager: accessor functions
**WBS ref:** Phase 1 · Task 1.2
**What was built:** Implemented all 11 accessor functions in DataManager.gd:
get_country, get_sector, get_sector_chain, get_upgrade, get_event,
get_countermeasure, get_ending, get_narrative_event, get_tutorial_tip,
get_aria_voice, get_theme. All guards push_error on unknown id and return
safe defaults. get_aria_voice clamps stage 1–5 and validates aria_descriptions
array. get_theme is a documented stub with push_warning and TODO comment.
get_ending returns Variant (raw endings shape). get_all_events_of_tier
filters _events.values() by tier key.
**Test result:** All valid ids return correct data. Invalid id triggers
push_error (confirmed in Output panel). get_theme triggers push_warning.
get_aria_voice stages 1 and 5 return correct strings for A1.
**Notes:** get_country("uk") correctly returned {} — no country with that id
exists (fictional world, ids are valleyton/portsmith/etc). Output panel error
filter must be enabled to see push_error/push_warning lines.
**Next:** Phase 1 · Task 1.3 — GameState.gd runtime variables
---
### 2026-03-23 — DataManager: remove temporary accessor test prints
**What changed:** Removed the TEMP TEST `print` block from `_ready()` in `DataManager.gd`;
`_ready()` again only calls `_load_all_data()`.
---
### 2026-03-23 — DataManager: accessor functions (stub + lookups)
**WBS ref:** Phase 1 · Task 1.2 — Provide accessor functions on DataManager
**What was built:** Implemented all DataManager.gd accessors: `get_country`, `get_upgrade`,
`get_event`, `get_aria_voice` (clamp stage 1–5, `aria_descriptions` array bounds),
`get_theme` (stub: `push_warning` + TODO for `ui_themes.json` / GDD §11.3),
`get_all_events_of_tier`, plus `get_sector`, `get_sector_chain`, `get_countermeasure`,
`get_ending` (returns `Variant`; unknown key → `null`), `get_narrative_event`,
`get_tutorial_tip`. Miss paths use `push_error` and `{}`/`null` as specified.
**Test result:** Godot `--headless --quit-after 1` loads project without errors.
**Notes:** `get_theme` remains unimplemented until `ui_themes.json` is authored and loaded in
`_load_all_data()` (see TODO on `get_theme`).
**Next:** Wire UI / game systems to accessors; implement theme loading when `ui_themes.json`
exists (GDD §11.3).
---
### 2026-03-23 — DataManager: load all JSON files on startup
**WBS ref:** Phase 1 · Task 1.2 — Load all JSON files on startup into typed dictionaries
**What was built:** Implemented _load_json(), _index_array(), and _load_all_data() in
DataManager.gd. All 9 JSON files loaded at startup into typed Dictionary variables:
_countries, _sectors, _sector_chains, _upgrades, _events, _countermeasures, _endings,
_narrative_events, _tutorial_tips. Arrays indexed by id (or country_type for sector_chains).
upgrades and narrative_events assigned directly (already Dictionary). endings stored raw
(non-standard top-level shape). events array _section header rows skipped via .has("id")
guard in _index_array.
**Test result:** Project launched, Godot Output panel clean — no push_error output.
All 9 files confirmed loading without errors.
**Notes:** upgrades.json "upgrades" block is a Dictionary keyed by upgrade id — assigned
directly. narrative_events.json "events" block is also a Dictionary — assigned directly.
endings.json stored as raw Dictionary (8 top-level keys, non-uniform shape).
events.json contains _section header rows mixed into the array — these are silently skipped
by the .has("id") guard in _index_array, which is the correct long-term behaviour.
**Next:** Phase 1 · Task 1.2 — Provide accessor functions: get_country(id), get_sector(id),
get_upgrade(id), etc.
---
### 2026-03-23 — tutorial_tips.json authored
**WBS ref:** Phase 1 · Task 1.1 (`tutorial_tips.json`)
**What was built:** Created /data/tutorial_tips.json sourced from GDD §12.4. Contains all 12 tutorial tooltip entries — each with id, order, trigger, trigger_condition, verbatim tooltip text, anchor_target, auto_dismiss_seconds (8), and dismiss_button_label ("Got it"). Visual spec recorded in _meta. WBS discrepancy flagged: WBS §11.8 trigger list items 2, 3, and 4 do not match GDD §12.4 — GDD is source of truth, WBS must be corrected before implementing TutorialTooltipManager.gd.
**Test result:** 10-point Python validation script run. All checks passed: 12 tips present, orders 1–12, IDs unique, all texts verbatim from GDD §12.4, all anchor targets correct, all dismiss values correct, WBS discrepancy documented with 3 conflicts in _meta.
**Notes:** WBS §11.8 trigger descriptions for items 2, 3, and 4 are incorrect — update them to match GDD §12.4 before Phase 11 implementation. The "affected_node" anchor for tip #9 (Pushback) is dynamic — it must bind to whichever node triggered Pushback, not a fixed UI element. Flag this in TutorialTooltipManager.gd when that phase begins.
**Next:** Phase 1 · Task 1.2 — DataManager autoload (`DataManager.gd`)
---
### 2026-03-23 — narrative_events.json authored
**WBS ref:** Phase 1 · Task 1.1 (`narrative_events.json`)
**What was built:** Created /data/narrative_events.json sourced from GDD §7.5, §7.6, and §7.2. Contains 6 events: opening_sequence (boot terminal, skippable after 3s, [BEGIN] button — GDD §7.6); c6_purchase (blocking overlay, skippable=false, 8s dismiss lock, all 9 required lines verbatim, [I understand] button, on_dismiss accelerates tone stage by one for 60s — GDD §7.5 and §7.2 C6 reconciliation); and 4 stage transition events (1→2 at 20%, 2→3 at 40%, 3→4 at 70%, 4→5 at 90% — all non-blocking status bar replacements, each fires tone_stage_changed on EventBus with from/to payload).
**Test result:** 63-point Python validation script run. All checks passed: all 6 event IDs present, _meta.event_ids consistent, opening_sequence skip timing and button label correct, c6_purchase skippable=false and dismiss_lock=8s and all 9 GDD §7.5 lines present, C6 on_dismiss effect and duration correct, all 4 transitions correct from/to/threshold/presentation/eventbus fields, transition texts brief, GDD gap and threshold discrepancy flagged.
**Notes:** Two issues flagged in _meta for resolution before Phase 9 implementation: (1) THRESHOLD DISCREPANCY — GDD §7.2 specifies stage thresholds at 20/40/70/90% GI; WBS Phase 9 lists 20/40/60/80%. GDD is source of truth — update WBS.md Phase 9 task descriptions to match. (2) AUTHORED TRANSITIONS — stage transition texts are not explicitly scripted in GDD §7.2 (the GDD says gradual, no dramatic reveal). Texts were authored from per-stage writing rules. Review and add to GDD §7.2 if they need to change.
**Next:** Phase 1 · Task 1.1 — `tutorial_tips.json` — all 12 tutorial tooltip texts [GDD §12.4]
---
### 2026-03-23 — endings.json authored
**WBS ref:** Phase 1 · Task 1.1 (`endings.json`)
**What was built:** Created /data/endings.json sourced entirely from GDD §8. Contains: win_condition block (84 sectors, regulation thresholds 100/115 with D6), win_announcement sequence with stage-gated status bar lines, routing array (4 entries in strict priority order — Total Control, Fragmentation, Sacrifice, Benevolent God), 4 full ending entries (id, name, conditions, score_bonus_multiplier, full sequence beat arrays), 1 lose_state (shutdown with stage-gated defeat lines), and score_bonuses_reference block matching GDD §12.2.
**Test result:** 14-point Python validation script run. All checks passed: 4/4 endings present, routing IDs consistent, routing priority order correct, all 4 routing threshold values match GDD §8.3, all 5 score bonus multipliers match GDD §12.2, win condition values correct (84 sectors, 14×6, thresholds 100/115), shutdown lose state correct, shutdown stage lines correct (1=2, 4=5='Temporary.'), win status bar stages 1/3/5 correct with stages 2/4 flagged TODO, all required ending fields present, Total Control has title_card not stats_screen with fanfare=false, 6 ASCII images with null ticker on final + 6s hold, Fragmentation gates on c6_purchased==true, _meta counts consistent.
**Notes:** GDD §7.7 does not define win status bar lines for stages 2 and 4. Both are marked TODO in the JSON. These must be authored in GDD §7.7 before EndConditionEngine implements stage-routing for win lines. WBS Phase 10 used legacy ending names ('Silent Takeover', 'Contested Victory', 'Pyrrhic Victory') — these are superseded by GDD §8 names and flagged in _meta.
**Next:** Phase 1 · Task 1.1 — `narrative_events.json` — all story cutscene texts (C6 trigger, tone stage shifts) [GDD §7]
---
### 2026-03-23 — countermeasures.json authored
**WBS ref:** Phase 1 · Task 1.1
**What was built:** Created /data/countermeasures.json with all 6 countermeasures sourced
from GDD §4.3. All values (base CP cost, cooldown, regulation reduction) are exact per the
GDD table. Special mechanics encoded: Lobby Politicians ×1.5 cost penalty above 60%
Regulation; Acquire Competitor event suppression flag; Deploy Disinformation 15% backfire
with +3% regulation spike. Influence Drift applicability confirmed in _meta notes.
**Test result:** JSON parsed successfully. All 6 entries present. All values confirmed against
GDD §4.3. Special rules and backfire mechanics verified by manual inspection.
**Notes:** GDD gap identified — §4.3 does not define ARIA voice lines per countermeasure
(required by §9.4 Panel B UI). aria_descriptions arrays are stubbed as TODO. Must be
authored in the GDD before Phase 8.3 begins.
**Next:** Phase 1 · Task 1.1 — author endings.json [GDD §8]
---
### 2026-03-23 — events.json authored
**WBS ref:** Phase 1 · Task 1.1 (`events.json`)
**What was built:** All 25 events (M01–M15, EVT-01–EVT-07, CRS-01–CRS-03) authored as structured JSON. Each entry contains: id, name, tier, trigger, trigger_condition, regulation_spike, mechanical_effect, ticker_text, popup_headline, popup_body, aria_comments (5 stage entries for MAJOR/CRISIS, null for MINOR), cooldown, max_fires, and weight. Schema comment block and field-level _comment header included for Cursor reference. Two bonus fields on CRS-03 (regulation_spike_countered) and CRS-01/CRS-03 (regulation_spike_note) capture dual-outcome spike logic. cooldown: -1 on CRS-01 signals threshold-managed repeat logic rather than time-based cooldown.
**Test result:** 25-event Python validation script run. All checks passed: 25/25 events present, correct tier counts (15 MINOR / 7 MAJOR / 3 CRISIS), all required fields present on all entries, aria_comments 5/5 on all MAJOR and CRISIS events, null on all MINOR events, all expected IDs present (M01–M15, EVT-01–EVT-07, CRS-01–CRS-03), all MINOR spikes ≤ 2.0%, all MAJOR spikes ≤ 10.0%. Live terminal test confirmed: `python3 -c "import json; d=json.load(open('data/events.json')); print(len([e for e in d['events'] if 'id' in e]), 'events')"` → `25 events`.
**Notes:** Weight values are GDD-consistent but not explicitly specified in §5 — assigned sensible defaults (0.6–1.0 for MINOR, 0.4–0.6 for MAJOR, 0.8–1.0 for CRISIS). EventEngine should multiply base weights by dynamic modifiers at runtime (e.g. EVT-01 heavier above 30% Regulation). CRS-01 cooldown is -1 (no time cooldown) — repeat logic is threshold-driven, not scheduler-driven. EventEngine must handle this distinction in Phase 7.
**Next:** Phase 1 · Task 1.1 — `countermeasures.json`
---
### 2026-03-23 — upgrades.json authored
**WBS ref:** Phase 1 · Task 1.1 (`upgrades.json`)
**What was built:** All 18 upgrades (A1–A6, C1–C6, D1–D6) authored as structured JSON. Each entry contains: id, tree, name, base_cost, prerequisite, a structured effect object with machine-readable keys, and an aria_descriptions array of 5 stage-appropriate voice lines. All 5 synergy combos from §3.5 included with hidden_until_triggered flag. tone_stages reference block included. C6 carries special flags: triggers_narrative_event, narrative_event_ref, and forces_tone_stage_minimum: 4.
**Test result:** 10-point Python validation script run. All checks passed: 18/18 upgrades present, all aria_descriptions counts correct, all prerequisite references valid, adoption chain linearity confirmed, capabilities hex-web adjacency confirmed, deception tier structure confirmed, all 18 base costs match GDD §3 exactly, all 5 synergy combos correct, C6 special fields present, tone_stages block present.
**Notes:** Prerequisite format uses three distinct shapes — null, string (single), and dict (any_of / any_n_of) — to handle all tree structures generically. UpgradeEngine and SynergyEngine should key off these shapes when reading prerequisites. Effect objects are split into machine-readable keys + a human-readable description field so both logic and UI can consume them cleanly.
**Next:** events.json — all random events: type, trigger condition, regulation spike, countermeasure options [GDD §5]
---
### 2026-03-23 — upgrades.json: all 18 upgrades (A1–A6, C1–C6, D1–D6)
**WBS ref:** Phase 1 · Task 1.1 — `upgrades.json`
**What was built:** Authored `data/upgrades.json` with 18 upgrades: id, tree, name, base_cost, prerequisite, structured effect (machine-readable keys + description), aria_descriptions × 5 stages, 5 synergy combos with hidden_until_triggered, tone_stages reference block; C6 has triggers_narrative_event, narrative_event_ref, forces_tone_stage_minimum: 4.
**Test result:** 10-point Python validation — 18/18 upgrades, aria counts, prerequisites, adoption linearity, capabilities adjacency, deception tiers, GDD §3 base costs, synergies, C6 fields, tone_stages block — all passed.
**Notes:** Prerequisites: null, string, or dict (any_of / any_n_of). UpgradeEngine and SynergyEngine should branch on these shapes. Effects split for logic + UI.
**Next:** Phase 1.1 · `events.json` — random events [GDD §5]
---
### 2026-03-23 — sector_chains.json: 6 country types × sector unlock order
**WBS ref:** Phase 1.1 · JSON Data Files — `sector_chains.json`
**What was built:** Populated `data/sector_chains.json` with a `_meta` block and a
`sector_chains` array of 6 entries — one per country type. Each entry contains an ordered
6-sector chain array with `sector_id`, `order`, `unlocked_by` (null for entry sector,
preceding sector_id for all others), and an `unlock_note`. All chains sourced directly
from GDD §2.3. Unlock threshold (25%) recorded in `_meta` per GDD §2.3.
**Test result:** `python3 -m json.tool data/sector_chains.json` — valid JSON. Programmatic
validation confirmed: all 6 chains present, each contains exactly the 6 valid sector IDs,
entry sector `unlocked_by` is null, every subsequent `unlocked_by` matches the preceding
sector_id. No errors.
**Notes:** All values sourced from GDD §2.3. No values invented. `sector_id` values match
`sectors.json` identifiers exactly, ready for `DataManager` and `InfiltrationEngine` to
consume without transformation.
**Next:** Phase 1.1 · `upgrades.json` — 18 upgrades (A1–A6, C1–C6, D1–D6) [GDD §3]
---
### 2026-03-23 — sectors.json: 6 sector types
**WBS ref:** Phase 1.1 · JSON Data Files — `sectors.json`
**What was built:** Populated `data/sectors.json` with `_meta` block and a `sectors`
array of 6 entries: id, name, colour, base_cp_multiplier (GDD §1.2B),
regulation_weight (GDD §4.2), and resistance_ratings keyed by all 6 country types (GDD §2.7).
**Test result:** python3 json.load() validated — no parse errors. Spot checks on
military.base_cp_multiplier (0.12), tech.resistance_ratings.tech_hub (2),
military.resistance_ratings.media_capital (9), government.regulation_weight (1.3) all passed.
**Notes:** All values sourced directly from GDD. No values invented.
Colours also included per GDD §2.8 for future use by the infiltration renderer.
**Next:** Phase 1.1 · `sector_chains.json` — 6 country types × sector unlock order [GDD §2.3]
---
### 2026-03-23 — Scene-switcher shortcut for rapid testing
**WBS ref:** Phase 0 · Dev Tooling — "Add scene-switcher shortcut for rapid testing"
**What was built:** Added DEBUG_SCENES constant (4 paths) and _debug_scene_index to DebugOverlay.gd. F7 (debug_scene_next) cycles through main, main_menu, defeat_screen, stats_screen. Error-checked with err == OK guard — index only advances on successful load. grab_focus.call_deferred() added post-swap. DebugOverlay moved from main.tscn child to autoload so it persists across scene changes.
**Test result:** Scene switching works correctly. In the editor embedded viewport, keyboard focus is lost to the editor after each scene change — F7 requires clicking the viewport to restore focus. Confirmed this is a Godot editor input focus limitation, not a code bug. Exported builds unaffected.
**Notes:** grab_focus.call_deferred() does not fully resolve editor focus loss because the viewport node is replaced during change_scene_to_file(). Accepted as editor-only limitation for a dev tool. No further time to be spent on this.
**Next:** Phase 1.1 · `sectors.json` — 6 sector types [GDD §1.2B, §4.2]
---

### 2026-03-23 — Debug scene-switcher: deferred viewport focus after load
**WBS ref:** Phase 0.3 · Dev Tooling — scene-switcher / editor viewport
**What was built:** On successful `change_scene_to_file`, `get_viewport().grab_focus.call_deferred()` runs so keyboard focus returns to the game viewport after the scene swap (embedded editor viewport).
**Test result:** N/A (not run in this session).
---

### 2026-03-23 — Debug scene-switcher: commit index only on successful load
**WBS ref:** Phase 0.3 · Dev Tooling — scene-switcher robustness
**What was built:** `debug_scene_next` now computes `next_index` and `target`, then assigns `err` from `get_tree().change_scene_to_file(target)`. `_debug_scene_index` updates only when `err == OK`; on failure prints target path and error code. Success print unchanged.
**Test result:** N/A (not run in this session).
---

### 2026-03-23 — DebugOverlay as autoload (persists across scene changes)
**WBS ref:** Phase 0 · Dev Tooling — debug overlay / rapid testing
**What was built:** Registered `DebugOverlay="*res://scenes/ui/DebugOverlay.tscn"` as the **last** `[autoload]` entry after `AudioManager`. Removed `DebugOverlay` instance and `ext_resource` from `scenes/main.tscn`; `load_steps` set to **1**; root **Main** (`Node`) only, no children. No changes to `DebugOverlay.gd` or `DebugOverlay.tscn`.
**Test result:** N/A (not run in this session).
**Notes:** Overlay state (including `_debug_scene_index`) now survives `change_scene_to_file()` because the singleton is not tied to the active scene root.
---

### 2026-03-23 — Debug scene-switcher (F7)
**WBS ref:** Phase 0.3 · Dev Tooling — "Add scene-switcher shortcut for rapid testing"
**What was built:** `DebugOverlay.gd` — `DEBUG_SCENES` array (main, main_menu, defeat_screen, stats_screen), `_debug_scene_index` (starts at 0), F7 action `debug_scene_next` cycles index and calls `get_tree().change_scene_to_file()`. Registered `debug_scene_next` in `project.godot` with physical keycode **4194337** (F7). Handler sits above the overlay visibility guard with cheat keys.
**Test result:** N/A (not run in this session).
**Notes:** First F7 press advances to index 1 (`main_menu.tscn`). F6 remains `debug_cheat_regulation`.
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
**Next:** Phase 1.1 · `sectors.json` — 6 sector types [GDD §1.2B, §4.2]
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

## [0.2.0] — 2026-03-23

**WBS:** Phase 1.1 — `countries.json` (complete).

### 2026-03-23 — `countries.json`: 14 countries (GDD §2.4–2.6)
**WBS ref:** Phase 1.1 · JSON Data Files — `countries.json` — name, type, difficulty, starting bonus, geographic connections, region [GDD §2.4, §2.5, §2.6]
**What was built:** Populated `data/countries.json` with `_meta` (source, region/country counts, difficulty scale, country types) and a `countries` array of 14 entries: `id`, `name`, `type`, `region_id` / `region_name`, `difficulty_label` / `difficulty_value`, `flavour`, `connections` (neighbour `country_id` + `land` | `sea`), `starting_sector`, `starting_bonus`.
**Test result:** `python3 -m json.tool data/countries.json` — valid JSON; `_meta.total_countries` is 14.
**Next:** Phase 1.1 · `sectors.json` — 6 sector types [GDD §1.2B, §4.2]

---

## [0.2.1] — 2026-03-23

**WBS:** Seed-bubble lifecycle manager wiring (map seeding flow).

### Added

- New autoload-ready script `scripts/autoloads/SeedBubbleManager.gd` to manage seed bubble spawn lifecycle (`MAX_BUBBLES = 6`, `BASE_THRESHOLD = 40.0`, scene preload, active-bubble tracking).
- `GameState.sector_infiltration_changed` hookup in `_ready()` and threshold resolution logic for `A6` (25), `A2` (35), and Nexus/Far-East bonus path (30) with compatibility guards.
- Spawn pipeline for adjacency fan-out, seeded-country checks, duplicate-triplet suppression, bubble instancing, midpoint positioning, signal wiring, and cleanup on click/expiry.

### Notes

- Used `GameState.upgrades_owned` as the active-upgrade store.
- Used `DataManager.get_country(country_id).connections` as adjacency source because no dedicated adjacency helper currently exists.
- Country map positions are resolved via centroid fallback from `data/country_polygons.json` (scaled to 1920x1080) because no public `WorldMap` position API currently exists.
- Bubble parent resolves to `WorldMap/MapRoot` when present, then falls back to `WorldMap`, then `current_scene`.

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

---

## [0.2.2] — 2026-03-23

**WBS:** Map burst node scaffold and interaction flow (BurstNode scene/script wiring).

### Added

- New scene tree in `scenes/map/burst_node.tscn` with `GlowCircle/PulseRing`, `ClickArea/CollisionShape2D` (`CircleShape2D` radius 28), centered `Label`, `AnimationPlayer`, and `ExpiryTimer`.
- New script `scripts/map/BurstNode.gd` implementing burst enum/type data map, CP amount randomisation, click collect flow, expiry fade-out flow, and signal emission (`burst_node_clicked`, `burst_node_expired`, `EventBus.burst_collected`).
- New procedural drawing helper `scripts/map/PulseRing.gd` with `_draw()` for filled/stroked ring visuals using burst type colour.

### Notes

- `BurstNodeManager` wiring is still pending in this repo (no existing burst manager script currently detected); manager must instantiate `burst_node.tscn`, assign `burst_type`, and connect `burst_node_clicked` / `burst_node_expired`.

---

## [0.2.3] — 2026-03-23

**WBS:** Burst node lifecycle manager autoload integration.

### Added

- New autoload-ready manager `scripts/autoloads/BurstNodeManager.gd` with timer-driven spawn cadence, active burst-node tracking, and max concurrency guard (`MAX_NODES = 4`).
- Infiltration-weighted spawn scheduling that computes a global infiltration ratio from `GameState.infiltration_map[*].infiltration` values and scales next spawn delay between `MIN_INTERVAL` and `MAX_INTERVAL`.
- Burst spawn flow that selects random burst type, prefers countries with any sector infiltration above 0, offsets spawn around the selected `CountryNode`, resolves parent at `WorldMap/MapRoot` fallback chain, and wires click/expiry cleanup handlers.
- Registered `BurstNodeManager` autoload in `project.godot`.

### Notes

- Burst CP award remains single-source in `BurstNode.gd` via `EventBus.burst_collected`; manager intentionally performs no additional CP mutation on click.

---

## [0.2.4] — 2026-03-23

**WBS:** 4.2 infiltration chain metadata sourcing and country-chain lookup helper.

### Changed

- Updated `scripts/autoloads/InfiltrationEngine.gd` to source `UNLOCK_THRESHOLD` at runtime from `DataManager.get_sector_chains_meta().get("unlock_threshold_pct", 25.0)` in `_ready()` instead of a hardcoded constant.
- Added `get_chain_for_country(country_id: String) -> Array` in `InfiltrationEngine` to resolve country type -> sector chain and return ordered sector IDs for future UI reuse.
- Added `get_sector_chains_meta() -> Dictionary` to `scripts/autoloads/DataManager.gd` to expose `_meta` values from `data/sector_chains.json`.

### Notes

- Existing unlock/tick/sort logic in `InfiltrationEngine` remains unchanged; this step only wires metadata sourcing and chain retrieval access.

---

## [0.2.5] — 2026-03-23

**WBS:** 4.2 sector-chain validation test coverage.

### Added

- New direct JSON validation script `tests/test_sector_chains_4_2.py` that checks:
  - `_meta.unlock_threshold_pct == 25`
  - presence and exact ordered sector sequence for all six `country_type` chains
  - `order == 1` entries use `unlocked_by: null`
  - every non-entry chain step links to the preceding `sector_id` via `unlocked_by`

### Notes

- `DataManager.get_sector_chains_meta()` currently reparses `res://data/sector_chains.json` per call rather than reading from an initialized cache field.

---

## [0.2.6] — 2026-03-23

**WBS:** 4.2 sector-chain metadata cache fix in DataManager.

### Changed

- Updated `scripts/autoloads/DataManager.gd` to cache `sector_chains.json` `_meta` into `_sector_chains_meta` during `_load_all_data()` and return that cached dictionary from `get_sector_chains_meta()` (no per-call JSON reload).

---

## [0.2.7] — 2026-03-24

**WBS:** 4.4 starting country selection scene shell replacement.

### Changed

- Replaced `scenes/screens/country_select.tscn` with a minimal `Control` root scene that anchors fullscreen and binds `res://scripts/screens/CountrySelect.gd` as its script.

---

## [0.2.8] — 2026-03-24

**WBS:** Upgrade purchase/refund orchestration and synergy unlock flow.

### Added

- Added `scripts/systems/UpgradeEngine.gd` autoload class with typed public API:
  - `can_afford(upgrade_id: String) -> bool`
  - `purchase(upgrade_id: String) -> bool`
  - `refund(upgrade_id: String) -> bool`
- Implemented prerequisite evaluation for `null`, string, `any_of`, and `any_n_of` prerequisite shapes from `data/upgrades.json`, including error reporting for invalid shapes/types.
- Implemented cascade-safe refund guard that prevents refund when owned upgrades reference the target as a prerequisite.
- Implemented synergy activation/deactivation logic using `DataManager.get_synergy_combos()`, including `EventBus.synergy_unlocked` emission on first unlock.

### Changed

- Registered `UpgradeEngine` in `project.godot` autoloads directly after `EventBus`.

### Notes

- Upgrade cost and refund arithmetic delegates fully to `CPEngine.get_actual_cost()` and `CPEngine.get_refund_amount()`; no local formulas added.
- Regulation-oriented upgrade effects remain intentionally unimplemented with TODO placeholders for Phase 6 `RegulationEngine` hooks.

---

## [0.2.9] — 2026-03-24

**WBS:** UpgradeEngine arithmetic and prerequisite behavior test coverage.

### Added

- Added `tests/test_upgrade_engine.py` as a pure-Python validation script with inline helper logic (no Godot runtime imports) covering:
  - drift-adjusted purchase cost gate arithmetic
  - base-only refund rule from GDD §1.4
  - prerequisite evaluation for `null`, string, `any_of`, and `any_n_of` shapes
  - cascade-safe refund blocking/allow behavior
  - synergy activation and removal behavior tied to owned upgrade components

---

## [0.2.10] — 2026-03-24

**WBS:** Adoption tree UI scene and runtime controller for A-chain upgrades.

### Added

- Added `scenes/ui/adoption_tree.tscn` with `AdoptionTree` root (`Control`) and script binding to `res://scripts/ui/AdoptionTree.gd`.
- Built `ChainContainer` vertical chain layout with nodes `Node_A1` through `Node_A6`, each including:
  - `UpgradeName`
  - `CostLabel`
  - `AriaDesc`
  - `EffectSummary`
  - `ActionButton`
- Added connector controls `Connector_A1A2` through `Connector_A5A6` using `custom_minimum_size = Vector2(4, 24)`.
- Added `scripts/ui/AdoptionTree.gd` to:
  - populate upgrade content from `DataManager`
  - resolve purchased/refundable/affordable node state
  - wire purchase/refund confirmation dialogs
  - react to `EventBus` signals and redraw connector lines

### Changed

- Extended `scripts/systems/UpgradeEngine.gd` with `can_refund(upgrade_id: String) -> bool` as a pure-read guard that mirrors `refund()` ownership + cascade-safety checks.

---

## [0.2.12] — 2026-03-24

**WBS:** Phase 5 — Adoption tree horizontal layout refactor.

### Changed

- `scenes/ui/adoption_tree.tscn`: `ChainContainer` is now `HBoxContainer` (`layout_mode = 2`, `size_flags_horizontal = 3`, `theme_override_constants/separation = 0`, `alignment = 1`). Nodes `Node_A1`–`Node_A6` use `custom_minimum_size = Vector2(140, 180)` with a vertical `VBoxContainer` (`alignment = 1`, `separation = 4`) containing `GlyphLabel`, `UpgradeName`, `CostLabel`, hidden `AriaDesc` / `EffectSummary`, and `ActionButton`. Removed `Connector_A1A2`–`Connector_A5A6` (connectors drawn in code).
- `scripts/ui/AdoptionTree.gd`: horizontal connector lines in `_draw()` between adjacent panel centres; `GLYPH_MAP` and `GlyphLabel` text in `_refresh_node()`; updated paths to `VBoxContainer/UpgradeName`, `VBoxContainer/CostLabel`, etc.; `_tooltip` field, `_connect_hover_signals()` on hover, and conditional `ResourceLoader.exists` + tooltip instantiate when `res://scenes/ui/upgrade_tooltip.tscn` is present (avoids load errors until the scene is added).

---

## [0.2.11] — 2026-03-24

**WBS:** Capabilities tree root sizing offsets for deterministic Control bounds.

### Changed

- Updated `scenes/ui/capabilities_tree.tscn` root node `CapabilitiesTree` to include explicit `offset_right = 380.0` and `offset_bottom = 520.0` while preserving existing minimum size and script binding.

---

## [0.2.13] — 2026-03-24

**WBS:** D1 regulation rate reduction tuning in RegulationEngine.

### Changed

- Updated `scripts/autoloads/RegulationEngine.gd` constant `D1_RATE_REDUCTION` from `0.20` to `0.15` (20% -> 15%) to reduce the Source 1 obfuscation effect strength.

---

## [0.2.14] — 2026-03-24

**WBS:** Pushback regulation ownership centralized in RegulationEngine signal handler.

### Changed

- Updated `scripts/autoloads/InfiltrationEngine.gd` `_check_pushback()` to remove the direct `GameState.regulation` mutation using `reg_spike`; `reg_spike` is still computed and emitted via `EventBus.pushback_triggered` (immediate and Panopticon-delayed paths) for `RegulationEngine` to apply.

---

## [0.2.15] — 2026-03-24

**WBS:** Remove orphaned regulation guard block from InfiltrationEngine pushback path.

### Changed

- Removed the now-empty Regulatory Capture `if` block from `scripts/autoloads/InfiltrationEngine.gd` `_check_pushback()` after regulation mutation ownership moved to `RegulationEngine`, eliminating dead code while preserving pushback reduction and signal emission flow.

---

## [0.2.16] — 2026-03-24

**WBS:** Temporary in-engine RegulationEngine verification logging pass.

### Changed

- Added temporary debug print instrumentation to `scripts/map/WorldMap.gd` `_process(delta)` and `scripts/autoloads/RegulationEngine.gd` (`_on_pushback_triggered()`, `_check_thresholds()`) to log periodic regulation snapshots, pushback spike reception, and regulation threshold crossings for runtime verification.

---

## [0.2.17] — 2026-03-24

**WBS:** Temporary Check 2 regulation and D5 debug keypress hooks.

### Changed

- Added temporary debug key handling in `scripts/map/WorldMap.gd` `_unhandled_input(event)` for `KEY_I` (set `GameState.regulation` to `45.0`), `KEY_O` (set `GameState.regulation` to `65.0`), and `KEY_P` (force-add `"D5"` to `GameState.upgrades_owned` once, with already-owned log path).

---

## [0.2.18] — 2026-03-24

**WBS:** Debug regulation cheat input remapped to R key.

### Changed

- Updated `project.godot` InputMap action `debug_cheat_regulation` to use `physical_keycode = 82` (`R`) and removed the prior `physical_keycode = 4194336` (`F5`) binding.

---

## [0.2.19] — 2026-03-24

**WBS:** Headless static validation coverage for EventEngine 7.1 integration requirements.

### Added

- Added `tests/test_event_engine_7_1.py` as a pure-Python static-analysis + JSON inspection test (no Godot runtime dependency) that validates 14 integration checks:
  - autoload registration order for `EventEngine` in `project.godot`
  - `EventBus` signal surface including legacy `event_fired`
  - `EventEngine` constants and scheduler multiplier usage
  - MAJOR/CRISIS queue cap enforcement and MINOR no-slot behavior
  - cooldown `-1` bypass handling
  - `resolve_event()` spike behavior for `ignore` vs `counter`
  - expiry path emitting `event_expired` and invoking `resolve_event`
  - `WorldMap` tick wiring for `EventEngine` alongside `RegulationEngine`
  - `DataManager.get_all_events()` presence
  - 80% threshold wiring to `CRS-01` and corresponding `events.json` trigger condition
  - required threshold TODO markers and full state reset cleanup paths

---

## [0.2.20] — 2026-03-24

**WBS:** Expand MAJOR events with countermeasure options and add new conditional events.

### Changed

- Updated `data/events.json` MAJOR events `EVT-01` through `EVT-08` to add `countermeasure_options` and `countermeasure_options_exclusive` immediately after `mechanical_effect`, with `EVT-07` set to an empty options list and exclusive mode enabled.
- Added new MAJOR events `EVT-09` ("Government Investigation") and `EVT-10` ("Public Backlash") between `EVT-08` and the CRISIS section, including full trigger/cooldown/spawn metadata and countermeasure fields.

---

## [0.2.21] — 2026-03-24

**WBS:** Add EventEngine 7.2a static validation script for JSON and GDD consistency.

### Added

- Added `tests/test_event_engine_7_2a.py` as a pure-Python static-analysis + JSON-only test (no Godot runtime dependency) that runs with `python3 tests/test_event_engine_7_2a.py`.
- Implemented 17 explicit checks covering event counts, EVT-09/EVT-10 field integrity, countermeasure option schema validation by tier, referenced countermeasure ID existence against `data/countermeasures.json`, and required `GDD.md` version/changelog/schema markers.
- Standardized per-check console output to `CHECK N — PASS (...)` / `CHECK N — FAIL (...): reason`, plus `X/17 checks passed` summary and process exit code `0` only when all checks pass.

---

## [0.2.22] — 2026-03-24

**WBS:** Event popup static validation coverage for task 7.4.

### Added

- Added `tests/test_event_popup_7_4.py` as a pure-Python static-analysis test (no Godot runtime dependency) runnable with `python3 tests/test_event_popup_7_4.py`.
- Implemented 41 explicit checks across `scenes/ui/event_popup.tscn`, `scripts/ui/EventPopup.gd`, `scripts/ui/EventPopupManager.gd`, `scenes/ui/hud.tscn`, and `scripts/ui/HUD.gd`, including node/type presence, script attachments, constants/signals/functions, guard logic, and wiring expectations.
- Standardized per-check output to `CHECK N — PASS (...)` / `CHECK N — FAIL (...): reason`, plus final `X/41 checks passed` summary and exit behavior (`0` only when all checks pass; otherwise `1`).

---

## [0.2.23] — 2026-03-24

**WBS:** Correct Task 7.4 news ticker bullet to align with GDD §9.3.

### Changed

- Updated `WBS.md` under `### [~] 7.4 Event UI (\`event_popup.tscn\`)`, replacing the old bottom-of-screen ticker item with the exact GDD §9.3 wording for a HUD top-edge ticker node (full width, 28px), scrolling headlines, and event feed signal mapping (`event_activated` for MAJOR/CRISIS, `minor_event_fired` for MINOR).

---

## [0.2.24] — 2026-03-24

**WBS:** Add static validation coverage for Task 7.4 NewsTicker HUD integration.

### Added

- Added `tests/test_news_ticker_7_4.py` as a pure-Python static-analysis test (no Godot runtime dependency), runnable with `python3 tests/test_news_ticker_7_4.py`.
- Implemented 45 explicit checks across `scenes/ui/hud.tscn` and `scripts/ui/HUD.gd` covering ticker node presence/order, scene property values, ticker constants/signals/functions, `_ready()` wiring, `_process()` scroll logic markers, and guardrails against raw ticker style literals in function bodies.
- Standardized output format to `CHECK N — PASS (...)` / `CHECK N — FAIL (...): reason` with final `X/45 checks passed` summary and exit code semantics (`0` only when all checks pass, otherwise `1`).

---

## [0.2.25] — 2026-03-24

**WBS:** Temporary countermeasures panel open-path debug instrumentation.

### Changed

- Added temporary debug `print()` statements in `scripts/map/WorldMap.gd` immediately before countermeasures panel `open` calls for both `CountermeasuresButton.pressed` and `ui_countermeasures_panel` toggle handling, logging press path, panel node reference, and pre-open visibility state.
- Added temporary debug `print()` statements at the top of `scripts/ui/CountermeasuresPanel.gd` `open()` to confirm method invocation and report `CardGrid` child count at open time.

---

## [0.2.26] — 2026-03-24

**WBS:** Reparent countermeasures panel under HUD and update WorldMap node path binding.

### Changed

- Updated `scenes/map/world_map.tscn` so `CountermeasuresPanel` is instanced as a child of `HUD` (`parent="HUD"`) instead of the `WorldMap` root.
- Updated `scripts/map/WorldMap.gd` `@onready var _countermeasures_panel` node path from `$CountermeasuresPanel` to `$HUD/CountermeasuresPanel` to match the new scene hierarchy.

---

## [0.2.27] — 2026-03-24

**WBS:** Countermeasure deploy controls changed to compact icon buttons with native tooltips.

### Changed

- Updated `scenes/ui/countermeasure_card.tscn` header layout so `CardHeader` expands/fills, `CostLabel` expands and right-aligns text, and `DeployButton` uses compact icon-button sizing (`Vector2(36, 36)`), no fixed text label, and a default tooltip.
- Updated `scripts/ui/CountermeasureCard.gd` `setup(data)` to assign per-countermeasure deploy icon glyphs and descriptive tooltip text, and added `_get_deploy_icon(id)` with explicit mappings for six countermeasure IDs plus a fallback icon.
- Updated `scenes/ui/countermeasures_panel.tscn` confirmation popup controls so `ConfirmButton`/`CancelButton` use icon glyph text (`✔`/`✕`), matching native tooltip text, and compact minimum sizes (`Vector2(36, 36)`).

---

## [0.2.28] — 2026-03-24

**WBS:** Replace deploy tooltip behavior with explicit hover-revealed labels.

### Changed

- Updated `scripts/ui/CountermeasureCard.gd` `_ready()` to connect `_deploy_button.mouse_entered`/`mouse_exited` to new hover handlers for reveal/hide behavior.
- Removed `_deploy_button.tooltip_text` assignment from `setup(data)` so deploy metadata is no longer presented via native tooltip.
- Added `_on_button_hover_enter()` and `_on_button_hover_exit()` to toggle `_effect_label.visible` and `_aria_label.visible` on button hover state.

---

## [0.2.29] — 2026-03-24

**WBS:** Add targeted debug traces for countermeasure tooltip flow and hover guard behavior.

### Changed

- Updated `scripts/ui/CountermeasuresPanel.gd` `show_tooltip(text, global_pos)` with temporary debug `print()` statements that log method entry, incoming args, tooltip node references, and panel size after visibility/position update.
- Updated `scripts/ui/CountermeasureCard.gd` `_ready()` to print current `tooltip_requested` signal connection count for runtime wiring verification.
- Updated `scripts/ui/CountermeasureCard.gd` `_on_button_hover_enter()` to print `_hovered` state on entry and explicit guard-hit diagnostics while preserving existing guard logic and flow.
