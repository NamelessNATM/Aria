# devlog.md

All notable changes to this project are documented in this file.

This project follows Semantic Versioning.

---
### Sunday Mar 29, 2026 — endings.json v2.0 rewrite
**Version bump:** patch (0.x.x+1)
**WBS ref:** Phase 1 · Task 1.1 (endings.json)
**What was built:** Rewrote data/endings.json from scratch. Removed the four-ending system (sacrifice, benevolent_god, fragmentation, total_control), removed the sector_lockout lose state, removed routing table, routing_metrics, win_condition (sector-based), and win_announcement. Replaced with single formal_surrender win state (dual economic_control_pct / comms_control_pct buckets, C5 gate, [BALANCE-TBD] thresholds) and updated shutdown lose state (D6 → D17 / counter_intelligence_feeds, updated terminal copy from GDD §8.3). JSON validated with python3 -m json.tool.
**Test result:** JSON validation passed. Data-only change — Godot not run. Runtime engines (EndConditionEngine, EndingSequencePlayer) still reference old keys (win_condition, routing, endings, score_bonuses_reference); these are Phase 8 tasks and will be updated then.
**Notes:** [BALANCE-TBD] threshold values for both formal_surrender branches are string placeholders — not to be replaced until GDD §8.2 balance pass. [ENDINGS-TBD] status bar and narrative lines remain as placeholders per GDD §8.2.
**Next:** WBS §1.2 — confirm remaining Phase 1 data files, or proceed to next uncompleted WBS task.

### Saturday Mar 28, 2026 — data/upgrades.json: legacy cleared; WBS line updated
**Version bump:** patch (0.x.x+1)
**WBS ref:** `upgrades.json` task line
**What was changed:** `data/upgrades.json` — removed `tone_stages` and all upgrade entries; `upgrades` is `{}`; `_meta.total_upgrades` set to 0; `_meta.notes` replaced with a single entry awaiting ST-1, DT-1, CT-1. `WBS.md` — task line rewritten to describe cleared legacy and readiness for ST-1 / DT-1 / CT-1.
**Test result:** `python3 -m json.tool data/upgrades.json`.
**Next:** Populate via ST-1, DT-1, CT-1 as planned.

### Saturday Mar 28, 2026 — WBS: cp_multiplier deferred to CMD-9; CMD-9c sector file cleanup task added
**Version bump:** patch (0.x.x+1)
**WBS ref:** Phase 1 · §1.1 / CMD-9 / CMD-9c
**What was changed:** `WBS.md` — documentation only. Moved `cp_multiplier` sub-task from §1.1 to CMD-9. Added CMD-9c between CMD-9b and CMD-10 ([SECTOR-REMOVED]): planned removal of sector JSON files, DataManager loaders/accessors, and two legacy Python tests; files remain on disk until CMD-9c is active.
**Test result:** N/A (documentation only).
**Next:** CMD series in dependency order — CMD-1 through CMD-8 before CMD-9/9b/9c.

### Saturday Mar 28, 2026 — WBS: CMD-1 note (GDD §2.4 follow-up)
**Version bump:** patch (0.x.x+1)
**WBS ref:** CMD-1 `data/countries.json`
**What was changed:** `WBS.md` — appended **Follow-up pass** note on CMD-1 that difficulty values, difficulty labels, and region names/IDs were corrected to match GDD §2.4. Checkbox unchanged.
**Test result:** N/A (documentation only).
**Next:** As needed.

### Saturday Mar 28, 2026 — data/countries.json: difficulty and region taxonomy refresh
**Version bump:** patch (0.x.x+1)
**WBS ref:** (data)
**What was changed:** `data/countries.json` — updated `difficulty_label` / `difficulty_value` for usa, canada, france, germany, saudi_arabia, brazil, south_africa, singapore; set `region_id` / `region_name` for all 14 countries to the new regional scheme (North America through Southeast Asia); `_meta.regions` 7 → 10. No other fields modified.
**Test result:** `python3 -m json.tool data/countries.json`.
**Next:** As needed if game code assumes old region ids or region count.

### Saturday Mar 28, 2026 — Autoload singleton scaffold complete (WBS Phase 0.2)
**Version bump:** patch (0.x.x+1)
**WBS ref:** Phase 0.2 · Create autoload singletons scaffold
**What was changed:** WBS task marked complete. GDD §11 autoload tree: CPEngine path corrected to `res://scripts/systems/CPEngine.gd`. DEVLOG entry added for scaffold milestone (ResourceEngine stub, all 13 autoloads present and registered).
**Test result:** As per DEVLOG — file/autoload checks only for stub.
**Next:** Review WBS for next unblocked task.

### Saturday Mar 28, 2026 — ResourceEngine autoload stub (GDD §11 PHASE 4 scaffold)
**Version bump:** patch (0.x.x+1)
**WBS ref:** GDD §11 PHASE 4
**What was changed:** Added `scripts/autoloads/ResourceEngine.gd` — scaffold only: `extends Node`, constants placeholder TODO, `_ready()` connects `GameState.state_reset` → `_on_state_reset`, stub `tick(delta)` with `scaled_delta` and Phase 4 TODO, empty `_on_state_reset`. `project.godot` — autoload `ResourceEngine` immediately after `CPEngine`.
**Test result:** Not run (stub only).
**Next:** Implement Phase 4 per GDD §11.

### Saturday Mar 28, 2026 — Remove seed bubble system (GDD §11.3 / §2.5 [REMOVED])
**Version bump:** patch (0.x.x+1)
**WBS ref:** GDD seed bubble removal
**What was changed:** Deleted `scripts/autoloads/SeedBubbleManager.gd`, `scripts/map/SeedBubble.gd`, `scripts/debug/SeedBubbleTest.gd`, `scenes/map/seed_bubble.tscn`. `project.godot` — removed `SeedBubbleManager` autoload. `scenes/map/world_map.tscn` — removed `SeedBubbleTest` node and script ext_resource; `load_steps` 6→5. `scripts/ui/country_detail_panel.gd` / `scenes/ui/country_detail_panel.tscn` — removed seed-bubble UI section, signal hookup, and related helpers per scope. `InfiltrationEngine.gd` — removed TODO comment line referencing SeedBubbleManager. `UpgradeEngine.gd` — removed two TODO comment lines mentioning regulatory_capture synergy (D4).
**Test result:** `grep -rn "SeedBubbleManager\|SeedBubble\|seed_bubble\|active_seed_bubbles_changed\|active_synergies\|regulatory_capture synergy" scripts/ scenes/` — no matches. Historical mentions remain in `devlog.md`, `DEVLOG.md`, `WBS.md`, `GDD.md`.
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — InfiltrationEngine / RegulationEngine: remove remaining synergy reads (SYN-5)
**Version bump:** patch (0.x.x+1)
**WBS ref:** SYN-5
**What was changed:** `scripts/autoloads/InfiltrationEngine.gd` — removed `autonomous_expansion` gain doubling in `_compute_gain()`, `full_spectrum_dominance` / `information_warfare` / `active_synergies` from `_get_spread_multiplier()`, `the_panopticon` delayed pushback (immediate `pushback_triggered` only), and the obsolete `regulatory_capture` TODO in `_check_pushback()`. `scripts/autoloads/RegulationEngine.gd` — removed `regulatory_capture` government weight zeroing in `_compute_country_weight()` and dropped stale doc lines on `_on_pushback_triggered` that referred to that guard.
**Test result:** Not run (logic deletion only); linter clean on touched `.gd` files.
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — remove `tests/test_upgrade_engine.py`
**Version bump:** patch (0.x.x+1)
**WBS ref:** (housekeeping)
**What was changed:** Deleted `tests/test_upgrade_engine.py` entirely.
**Test result:** `ls tests/` confirms file absent; `grep -r "test_upgrade_engine" . --include="*.py" --include="*.gd" --include="*.md"` — matches only in `devlog.md` and `DEVLOG.md` (historical changelog text); no `.py` or `.gd` references.
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — data/upgrades.json: remove `synergy_combos` (SYN-4)
**Version bump:** patch (0.x.x+1)
**WBS ref:** SYN-4
**What was changed:** `data/upgrades.json` — removed top-level `synergy_combos` array (5 entries). `_meta` had no synergy-combo fields or notes; nothing to remove there. Added trailing newline at EOF.
**Test result:** `python3 -m json.tool data/upgrades.json`.
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — EventBus / HUD: remove synergy_unlocked (SYN-3)
**Version bump:** patch (0.x.x+1)
**WBS ref:** SYN-3
**What was changed:** `scripts/autoloads/EventBus.gd` — removed `synergy_unlocked` signal and its doc comment block. `scripts/ui/HUD.gd` — removed `_ready()` connect, `_on_synergy_unlocked`, and `_show_synergy_toast`.
**Test result:** Not run (deletion only).
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — GameState: remove synergy system (SYN-2)
**Version bump:** patch (0.x.x+1)
**WBS ref:** SYN-2
**What was changed:** `scripts/autoloads/GameState.gd` — removed `active_synergies_changed` signal, `active_synergies` var, `active_synergies = []` in `reset_state()`, `add_synergy()` / `remove_synergy()`, and `active_synergies` serialisation / deserialisation entries only.
**Test result:** Not run (deletion only).
**Next:** SYN-5 — remove remaining `GameState.active_synergies` reads in engine scripts.

### Saturday Mar 28, 2026 — WorldDataPanel: remove `_ready()` agent debug log region
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/world_data_panel.gd` — deleted `#region agent log` through `#endregion` in `_ready()` (GameState API probe / NDJSON append to `.cursor/debug.log`). First statement in `_ready()` is now `custom_minimum_size`.
**Test result:** Not run (deletion only).
**Next:** As needed.

### Saturday Mar 28, 2026 — GameState: remove `_ready()` agent debug log region
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/GameState.gd` — deleted `#region agent log` block in `_ready()` (NDJSON append to `.cursor/debug.log`). `_ready()` now only calls `reset_state()`.
**Test result:** Not run (deletion only).
**Next:** As needed.

### Saturday Mar 28, 2026 — SYN-1: Remove synergy hooks from UpgradeEngine
**Version bump:** patch (0.x.x+1)
**WBS ref:** SYN-1
**What was changed:** `scripts/systems/UpgradeEngine.gd` — removed `_check_synergies()` call from `purchase()`, `_remove_synergies_for()` call from `refund()`, and deleted `_check_synergies()` / `_remove_synergies_for()` implementations. `_apply_effect` / `_remove_effect` and TODO comments unchanged.
**Test result:** Not run (deletion only).
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — DLG-6: Remove legacy opening sequence and narrative events system
**Version bump:** patch (0.x.x+1)
**WBS ref:** Dialogue and Popup System · DLG-6
**What was built:** Deleted `opening_sequence.tscn`, `OpeningSequence.gd`, and `data/narrative_events.json`. Removed `change_scene_to_file` to opening sequence from `CountrySelect._on_confirm_pressed()`. Removed `_narrative_events`, `get_narrative_event()`, and `narrative_events.json` loader from `DataManager.gd`. No remaining references in `.gd` / `.tscn` to narrative_event, opening_sequence, or narrative_events.json.
**Test result:** DEFERRED — transitional state; verify next playable boot for load errors / missing-file warnings.
**Notes:** EventPopupManager.gd retained (DLG-5). CountrySelect `confirmed` signal handles transition; no replacement wiring.
**Next:** SYN-1 — remove synergy system from UpgradeEngine.gd.

### Saturday Mar 28, 2026 — DLG-5: EventPopup / EventPopupManager align GDD §5.9
**Version bump:** patch (0.x.x+1)
**WBS ref:** Dialogue Cleanup · DLG-5
**What was built:** `EventBus.gd` — `event_popup_dismissed(event_id)`. `EventPopup.gd` — `PROCESS_MODE_ALWAYS` in `initialise()`, `aria_dialogue` string (replacing stage-indexed `aria_comments`), removed counter button wiring and `_build_counter_buttons` / `_on_counter_pressed`, ignore button label `DISMISS` + `SIZE_EXPAND_FILL`, emit `EventBus.event_popup_dismissed` from `_dismiss()`. `EventPopupManager.gd` — `_paused_by_popup`; pause tree on first MAJOR/CRISIS popup; resume when `_active_popups` empty after dismiss filter (see follow-up: `queue_free` timing vs `is_instance_valid`).
**Test result:** Not run (script-only).
**Notes:** `event_popup.tscn` CounterButton1 unchanged (DESIGN-TBD visual cleanup).
**Next:** As needed per WBS.

### Saturday Mar 28, 2026 — DLG-4: UpgradeEngine narrative event cleanup (EVT-C5-PURCHASE)
**Version bump:** patch (0.x.x+1)
**WBS ref:** Dialogue Cleanup · DLG-4
**What was built:** Removed `triggers_narrative_event` handling from `UpgradeEngine._apply_effect` / `_remove_effect`; `c6_purchased` via `upgrade_id == "C6"`. C5 purchase calls `EventEngine.fire_conditional_event("EVT-C5-PURCHASE")`. Added `EVT-C5-PURCHASE` to `data/events.json` (MAJOR, max_fires 1, aria_dialogue as in WBS/DEVLOG).
**Test result:** DEFERRED — transitional project state; re-test when playable (see WBS DLG-4-TEST).
**Notes:** Conditional fire bypasses random scheduler; possible follow-up on `max_fires` / fire_count ordering.
**Next:** DLG-5 or SYN-1 — confirm with WBS.

### Saturday Mar 28, 2026 — GameState.get_tone_stage() + stale tone/GI callers (AdoptionTree crash)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/GameState.gd` — added `get_tone_stage()` (GI thresholds per `data/upgrades.json` _meta) and `debug_set_global_influence_uniform()` for debug cheats. Replaced removed `GameState.tone_stage` reads with `get_tone_stage()` in AdoptionTree, CapabilitiesTree, UpgradeTooltip, HUD, EventPopup, EndConditionEngine, EndingSequencePlayer. Replaced removed `GameState.global_influence` with `get_global_influence()` in RegulationEngine, CountermeasureEngine, CountermeasureCard; DebugOverlay `gi` / endgame / F3 / GI-stage cheat use `debug_set_global_influence_uniform()`. Follow-up: removed temporary NDJSON instrumentation from `AdoptionTree._refresh_all_nodes` after user verification.
**Test result:** `godot --headless --path . res://scenes/screens/country_select.tscn --quit-after 1` — no `tone_stage` error; log lines showed `"gi":0.0,"tone_stage":1` before probe removal; user confirmed fix.
**Next:** Migrate remaining `SECTOR_IDS` / `sector_infiltration_changed` callers separately.

### Saturday Mar 28, 2026 — country_detail_panel: explicit `bool` for sector lock vars
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/country_detail_panel.gd` — `_make_sector_row`: `unlocked` and `locked_out` use `var x: bool = GameState....` instead of `:=` so GDScript can type-check when autoload return types are not inferred.
**Test result:** Parser/analyzer: resolves “Cannot infer the type of unlocked”.
**Next:** As needed.

### Saturday Mar 28, 2026 — EndConditionEngine / SeedBubbleManager: `controlled_pct_changed` (removed `sector_infiltration_changed`)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/EndConditionEngine.gd` — connect `GameState.controlled_pct_changed` instead of removed `sector_infiltration_changed`; win check iterates `COUNTRY_IDS` + `get_controlled_pct` only (no `SECTOR_IDS`). `scripts/autoloads/SeedBubbleManager.gd` — same signal swap; `_on_controlled_pct_changed` uses empty `source_sector_id` for bubble identity.
**Test result:** `godot --headless --path . --quit-after 2` — no `sector_infiltration_changed` errors; user-confirmed fix. Debug NDJSON probe removed from `EndConditionEngine._ready`.
**Next:** Migrate remaining UI (`WorldMap`, `world_data_panel`, `country_detail_panel`, `sector_node`, etc.) off `sector_infiltration_changed` if those scenes are still loaded.

### Saturday Mar 28, 2026 — Debug console `cp add <amount>`
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/DebugOverlay.gd` — `cp` command accepts `cp add <number>` (e.g. `CP add 500`); validates amount with `is_valid_float()`. Shorthand `cp <amount>` unchanged.
**Test result:** `godot --headless --path . --quit` exit 0.
**Next:** As needed.

### Saturday Mar 28, 2026 — DLG-4: UpgradeEngine C6 narrative flag by upgrade_id
**Version bump:** patch (0.x.x+1)
**WBS ref:** DLG-4
**What was changed:** `scripts/systems/UpgradeEngine.gd` — `_apply_effect()` / `_remove_effect()`: set `GameState.c6_purchased` when `upgrade_id == "C6"` instead of checking `effect.has("triggers_narrative_event")`.
**Test result:** Not run (logic swap only).
**Next:** Next DLG task per WBS.

### Saturday Mar 28, 2026 — DLG-3: Remove NarrativeEvent system
**Version bump:** patch (0.x.x+1)
**WBS ref:** DLG-3
**What was built:** Deleted `NarrativeEvent.gd` and `narrative_event.tscn`. Removed the NarrativeEvent node instance and its ext_resource from `world_map.tscn` (load_steps 7 → 6). Removed `narrative_event_dismissed` and `narrative_event_effect_requested` signals and all doc comments from `EventBus.gd`. Cleaned up one orphaned continuation line in the `tone_stage_changed` doc block.
**Test result:** Headless boot clean — no NarrativeEvent errors. Pre-existing `sector_infiltration_changed` errors unchanged (logged separately).
**Notes:** WorldMap.gd had no connections to the narrative signals — no changes required there. No autoload entry existed for NarrativeEvent.
**Next:** Next DLG task per WBS.

### Saturday Mar 28, 2026 — DLG-2: ToneEngine deleted, global_influence demoted to computed property
**Version bump:** patch (0.x.x+1)
**WBS ref:** Dialogue and Popup System · DLG-2
**What was built:** ToneEngine.gd deleted from filesystem and project autoloads. Phase 7 removed from WorldMap._process tick order. global_influence removed as a stored field and signal from GameState; replaced with get_global_influence() computed property (average controlled_pct across seeded countries). tone_stage stored var and setter removed from GameState. serialise() and deserialise() updated to remove global_influence and tone_stage keys. Follow-up cleanup pass fixed stale references in StatusBar.gd, PauseMenu.gd, UIThemeManager.gd, world_data_panel.gd, and DebugOverlay.gd.
**Test result:** godot --headless --quit-after 3 — no ToneEngine, global_influence, or tone_stage errors. Two pre-existing sector_infiltration_changed errors on EndConditionEngine and SeedBubbleManager remain (pre-existing, out of scope).
**Notes:** ToneEngine.get_current_stage() calls in StatusBar and PauseMenu replaced with hardcoded stage 1 pending full dialogue system implementation in DLG-5. UIThemeManager now boots at stage 1 with no tone_changed listener — static theme only until §9.6 design pass.
**Next:** DLG-3 — delete NarrativeEvent.gd and c6_event.tscn, remove narrative_event signals from EventBus.

### Saturday Mar 28, 2026 — DebugOverlay GI display (`get_global_influence`)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/DebugOverlay.gd` — debug label GI line uses `GameState.get_global_influence()` instead of removed `GameState.global_influence`.
**Test result:** Not run (one-line change).

### Saturday Mar 28, 2026 — DLG-2 (ToneEngine removal, computed GI)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/GameState.gd` — removed stored `global_influence`, `global_influence_changed`, and `tone_stage` (and their `reset_state` / save keys); added `get_global_influence()` per WBS (mean `controlled_pct` over seeded countries) and `get_country_seeded()` so the specified filter compiles. `scripts/map/WorldMap.gd` — removed `ToneEngine.tick(delta)` from `_process`. `project.godot` — removed ToneEngine autoload. Deleted `scripts/autoloads/ToneEngine.gd`.
**Test result:** Godot 4.6.1 headless boot — project loads; expected script errors remain in other files still referencing removed `GameState.global_influence` / `tone_stage` / `ToneEngine` (follow-up).
**Notes:** Follow-up needed on callers listed in DLG-2 report (StatusBar, world_data_panel, DebugOverlay, RegulationEngine, etc.).

### Saturday Mar 28, 2026 — GDD §11.4–11.5 + WBS DLG-2 / TICK-2 / TICK-4 / Phase 0 (global influence)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§11.4** GameState: `global_influence` documented as removed as stored field; use `get_global_influence()` on demand, no signal. **§11.5** Phase 7 replaced with [REMOVED] (no ToneEngine/InfluenceEngine); GLOBAL_INFLUENCE block rewritten for on-demand `GameState.get_global_influence()`; RegulationEngine early-exit gate sentence removed with that block. `WBS.md` — **DLG-2** rewritten as full ToneEngine deletion + `get_global_influence()` on GameState (supersedes TICK-2); **TICK-2** resolution note appended; **TICK-4** Phase 7 line → `[REMOVED — no engine]`; **Phase 0.2** autoload scaffold list: removed `InfluenceEngine` / ToneEngine.
**Test result:** Documentation-only; Godot not run.
**Notes:** GDD still contains other `global_influence` / ToneEngine mentions (e.g. §3.4 C5 stub, §11.5 BUG-3, changelog) outside this edit scope.

### Saturday Mar 28, 2026 — DLG-1 `data/events.json` (`aria_dialogue`)
**Version bump:** patch (0.x.x+1)
**What was changed:** `data/events.json` — **DLG-1:** Migrated all 30 events from deprecated `aria_comments` (5-element tone-stage array) to `aria_dialogue` (String or null). `_schema` updated for the new field (GDD §5.8). 15 MINOR: key renamed, value null. 15 MAJOR/CRISIS: array collapsed to one string (index 3, cold/knowing). GDD already had `aria_comments` removed from §5.2/§5.3 (v1.30). `WBS.md` — DLG-1 marked complete.
**Test result:** python3 validation script — PASS (30/30 migrated, 0 `aria_comments` remaining, 15 null / 15 non-null, schema keys correct).
**Notes:** `aria_dialogue` on MAJOR/CRISIS is scaffolding only; final copy in EVT-POP-2/EVT-POP-4. EventPopup.gd, ToneEngine.gd, tests still reference `aria_comments` — later DLG tasks.
**Next:** DLG-2 — strip ToneEngine.gd down to InfluenceEngine.gd.

### Saturday Mar 28, 2026 — WBS Phase 15 Steam release prep (PROMPT 9)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **§15.3** replaced **Release Prep** with **Steam Release Preparation** (Steamworks setup, store assets, Steam Cloud, 34 achievements / GodotSteam wiring, build pipeline / SteamCMD, playtest, release checklist, post-release 48h). **§15.1** QA Checklist: added `README.md` local-dev note, Steam store assets pointer to §15.3, GDD stamp pointer to §15.3 release checklist; removed duplicate release-only bullets from old §15.3 (itch.io, etc.).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS art, audio, balance & W-NEW-1 (PROMPT 8)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **12.1** internet-only connection line art + AMBIENT/SEEDING PULSE spec; **W-NEW-1** WorldMap animated connection lines; **12.4** burst node visuals collapsed to CONTROL/SPREAD/THREAT + expiry fades; **13.1** infiltration shader single ARIA colour / opacity buckets; **13.6** speed multiplier VERIFY note vs GDD §11.5; **11.1** regulation-zone music themes + `regulation_threshold_crossed` crossfade; **11.2** sector unlock SFX removed, route-timer seeding SFX added (sector unlock `[x]` removed); **11.3** AudioManager crossfade wording → regulation thresholds; **14.2** regulation formula balance levers (SOURCE_RATE, IC_DECAY_RATE, awareness_multiplier).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS event system & UI task fixes (PROMPT 7)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **EVT-3** removed `active_synergy` from global condition fields. **EVT-6** removed `narrative_trigger` effect type and `trigger_unity_response` handler. **EVT-9** rewrote `sector_permanently_locked` (remove entirely; no `country_locked` v1) and `infiltration_changed` (map to `controlled_pct_changed` vs orphan). **ADV-9** rewired `adversary_country_collapsed` to EventPopup (**DLG-5**), WorldMap grey-out (**ADV-10**), ticker (**TICK-E**). **§9.3** Country Detail Panel rewritten for two-bucket (no sector bars). **§9.4** World Data: CP breakdown + Data tab reopened per-country axes. **§9.5** pause ARIA comment [DESIGN-TBD]. **§9.8** tutorial triggers/copy (3/6/9/12). **§10.1** save/load non-persisted fields verification task.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS upgrade tree & engine task rewrites (PROMPT 6)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — Removed `[ADVERSARY-DESIGN-PENDING — GDD §4.3; after ADV-3.]` from **DT-19**, **DT-20**, **CT-7**, **CB-14**, **BCS-5**; added **Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.** **ST-5** rewritten for spread_rate_ceiling / `_get_ceiling_multiplier` (SRC-4) vs ST-7 final_gain. **DT-3**, **DT-7**, **DT-8** rewritten for Source 1 per-country model + REG-1 Step D / route_timer_fired (D6). **§5.7 HUD integration** fully rewritten (hud instance, CT-11 counters/bars, BNM-7, ticker, detection pressure badge, deps); section reopened from `[x]` to `[ ]`. **FS-2** HAL Formal Surrender sequence + narrative TBD note. **TICK-4** Phase 7: `tone_engine` → `influence_engine` + DLG-2 rename note.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS infrastructure & data task content (PROMPT 5)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **CMD-5** rewritten (per-country Source 1 formula, `ds_effective`, awareness/panic/mod, remove sector loop; BUG-5 / GDD §11.5; IC read lag note). **CMD-6** adversary pending flag → GDD §4.3 IC spec reference. **§2.1** REDESIGN-PENDING note (real 14 countries, Phase 12 art). **§2.3** infiltration shader (single ARIA colour / controlled_pct opacity bands); Formal Review cross-ref **§4.5**; shader + Formal Review bullets reopened. **BNM-8** → SUPERSEDED by **CMD-8**. **§4.1** resistance divisor → **RESISTANCE-DESIGN-PENDING** note. **§4.2** `ROUTE_FREQUENCY` → `connection_frequency` + **DataManager.get_connection_frequency** + CMD-9b placeholder. **§3.1** GDD §1.2 CP milestone note (sector breaching removed; +10 CP seeding **IS-NEW**). **§4.3** starting modifiers → DS/IQ/IC + **CMD-9** placeholder. **§14.4** balance copy (China/Singapore vs Canada/Brazil; connection graph dead-ends). **§5.5** Upgrade Panel reopened — tabs **SPREAD | DETECTION | CAPABILITY**, Detection Pressure Multiplier badge, **52** upgrades listed. **CT-4** `democratic_control_pct` → **POST-V1**. **CB-12** INJECT → democratic_control_pct effect **REMOVED** note.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS Phase 8 win/lose & endings rewrite (PROMPT 4)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` **§8.1** (`EndConditionEngine`) — replaced win/lose subtasks with Formal Surrender (C5-gated dual thresholds, E8/CB8, CT-10/BCS-8), Regulation Shutdown (100/115 + D17, REG-5, EndConditionEngine-only `game_over`), explicit removal of sector win check and CRS-03 sector lockout **[REMOVED]**. **§8.2** — four legacy endings marked `[ ] [REMOVED]`; added HAL Formal Surrender sequence, Regulation Shutdown lose flow, score formula (base × speed × regulation × difficulty; win ×1.0 / lose ×0.0). **§8.3** — ending screen tasks rewritten (delete four `.tscn`, `ending_formal_surrender.tscn`, stats without sector-controlled stat, ARIA message, buttons, defeat wiring note). Prior done checkmarks on these bullets reset to `[ ]` for tracking.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS phase renumbering (PROMPT 3)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — removed stub **Phase 8 — Countermeasures** and **Phase 9 — Narrative Arc & ARIA Tone System**; renumbered former Phases **10–17** to **8–15** (headings, subsection numbers **8.1–15.3**, TOC, footer **15 phases**). Cross-refs: `endings.json` **Phase 10** → **Phase 8**; tick-pipeline **Phase 8** wording disambiguated to **WorldMap tick Phase 8** (BNM-5, TICK-3/4/5, ADV-9, TICK-A/B/F). Subsection headers touched in Phases **8–11** reset from `[x]`/`[~]` to `[ ]` per edit.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS checkmark & status fixes (PROMPT 2)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **§1.1** `endings.json` reopened + REDESIGNED note (HAL + Regulation Shutdown / Phase 10); `tutorial_tips.json` NOTE (tooltips 3/6/9/12, §11.8 / W67). **CPA-1–CPA-6** SUPERSEDED tags (CMD/SRC/REG pointers). **§1.4** `tone_changed` / `stage_advanced` → **[SIGNAL-REMOVED]** lines + active signal list trimmed; **§1.4** header reopened. **§4.3** Resistance Ratings reopened + REMOVED note. **§5.2** Spread Tree UI header REMOVED note (ST-15). **§5.3** old Capability UI bullets → `[ ] [REMOVED]`. **§5.4** / **§5.6** headers + sub-bullets reopened + REMOVED notes (DT-24, SYN-1–6). **§6.1** NEEDS REWRITE note + all subtasks + parent reopened (old GI×0.04 / REG-1–5). **§6.2** CRITICAL overlay copy D6 → D17 (100–115%, D17 owned); overlay bullet reopened.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — WBS terminology & QA alignment (PROMPT 1)
**Version bump:** patch (0.x.x+1)
**What was changed:** `WBS.md` — **Influence Drift** → **detection pressure cost multiplier** / **Detection Pressure Multiplier** where specified; **Adoption tree** → **Spread tree** in active tasks; **DLG-2**/**DLG-4**/**SYN-5** copy; **§0.2** autoload scaffold list + reopened; **§1.2** upgrade count **52** + reopened; **§5.2** Spread Tree UI header reopened; **§5.1**/**§5.5**/**§11.1**/**§11.6** reopened on edited bullets; **§16.1–§16.3** balance copy; **§17.1** QA checklist (win/lose/endings/upgrades).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §12 gap-fill fixes (PROMPT 9)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` **§12.1** — difficulty tiers **Casual / Normal / Hard** (aligned with **§5.3b**); table column **Adversary Action Frequency**; detection-sensitivity copy; **Hard**-only modifiers (detection pressure cost `global_regulation`, threshold **80%**); HUD badges + content gating + NEXUS tie line. **§12.2** — single-ending **ending bonus** + NOTE; score range examples by regulation peak; difficulty multiplier + circuit board thresholds + country-select example use Casual/Normal/Hard. **§12.3** — Category A ending achievements replaced; Category C **Pure Spread / Pure Detection / Pure Capability** + tree IDs; Category B/E difficulty strings; Category F (**C5** I Understand, Acquired **[REMOVED]**, Senate/Whistles **[EVENTS-PENDING]**). **§12.4** — tooltips 3, 6, 9, 12 (two-bucket / adversary / IC). **§12.5** — Overview CP breakdown per country; Data tab country-axis table + **[COUNTRY-DESIGN-PENDING]** DS/IQ.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §8 endings replacement (PROMPT 8)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` **§8** — removed legacy **§8.2–§8.9** (sector-based win trigger, ending routing table, four scripted endings, sector lockout lose, summary table). New **§8.2 Formal Surrender — The HAL Ending** (dual-bucket win trigger, C5 gate, E8/CB8 instant 100%, concept, ENDINGS-TBD beats, win screen sequence). New **§8.3 Lose States** (Regulation Shutdown with D17/115 ceiling, terminal copy, Strategic Dead End **[POST-V1]**). **§8.1** overview opening replaced with single win/lose cross-refs to **§8.2** / **§8.3**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §11 technical section fixes (PROMPT 7)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` **§11.3** — `sectors.json` **[REMOVED]**; `/scenes/screens/` four legacy endings → `ending_formal_surrender.tscn` **[ENDINGS-TBD]**; **InfiltrationSystem.gd** / **NexusSystem.gd** / **CountryStatusStrip.gd** copy updates. **§11.4** — `deception_score` **[REMOVED]** note; `detection_tree_cp` trimmed; `difficulty` 0=Casual/Normal/Hard + **§5.3b** note; **`sector_permanently_locked`** **[SIGNAL-REMOVED]**. **§11.5** — removed `tone_changed` from immediate-signal list; Phase 6 **EventEngine** writes only internal event state (no `lock_sector`). **§11.10** — autoload list: **RegulationEngine**, **InfiltrationEngine**, **AdversaryEngine**, **CPEngine**, **ResourceEngine**, **BurstNodeManager** inserted after **EventBus**; renumbered **UIThemeManager**–**DebugOverlay**; dependency note added.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §9 UI section fixes (PROMPT 6)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` **§9** — **§9.3** bottom-centre replaced with **Country Status Strip** (top 5 by `controlled_pct`, §12.5 pointer). **§9.4 Panel C** wireframe + copy: two-bucket **Controlled%**, DS/IQ/IC/NC, local regulation, IC current, connections (freq + seeding), status (adversary count, IC collapse, self-isolated, active effects); no sector bars / unlock chains / RR. **§9.5** country node state table: `controlled_pct` thresholds + ARIA single-colour note; **NEXUS** row removed; **Self-isolated** row added. **§9.5.1** burst table → **CONTROL / SPREAD / THREAT** only; icon/sound rules trimmed to three types. **§9.8** `Tab` → Cycle Country Status Strip focus.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.36 §4.2 Source 1/3 + §4.5 threshold copy (PROMPT 5)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.36**; **§4.2** **Source 1** — full replacement with **§11.5** summary formula (**DS_effective**, **awareness_multiplier = 1.0 + upgrades×0.02**, **panic_multiplier**, **SOURCE_RATE** [BALANCE-TBD], D1/D5, no GI gate, no sector weighting / Control Silence). **Source 3** — **Adversary Action Spikes and Event Spikes** (IC-scaled **spike_effective**, THREAT −50%, direct event spikes [BALANCE-TBD], **event_frequency_multiplier**; [REMOVED] pushback **resistance_rating**). **§4.5** — Threshold 1 Formal Review + **AdversaryEngine** evaluation frequency; Threshold 2 **Controlled%** freeze + route timer seeding suspended; Threshold 3 treaty **DS_effective ×1.5**; Threshold 4 **D4** passive decay halved (CRS-05 wording).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD section structure & cross-reference fixes (§6 narrative, §1.5–§1.6, §5.3, §5.6)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **NARRATIVE ARC & ARIA TONE** renumbered from **§7** to **§6** (heading + *Section 6 complete*); all **§7** narrative cross-refs updated to **§6** (changelog v1.30, win-flow status bar, **§9.3** HUD strip, **§8.8b** ARIA status bar); TOC anchor `#6-narrative-arc--aria-tone`. **§1.5** CP tooltip bullet (two-bucket / per-country only). **§1.6** benchmark note replaced ( **[BALANCE-TBD]** ). **§5.3** effect object pointer corrected (no erroneous **§5.2** effect-system section). **§5.6** **NOTE FOR POPULATION PHASE** for §4.5 threshold event IDs (EVT-08, CRS-01/02/04/05) and EVT-POP-3/4.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.35 §2 real-world regions, country table, connections, §2.6, §12.2
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.35**; **§2.1** region descriptions replaced with **GEOGRAPHIC REGIONS** (14 countries, art reference, DS/IQ **[COUNTRY-DESIGN-PENDING]**). **§2.4** replaced regional tables with one **ID / Country / Region / Difficulty** table + provisional difficulty note. **§2.5** replaced connection list and removed ASCII topology, internet cable duplicate list, and optional air-route styling note; full canonical adjacency list + provisional topology note. **§2.6** starting-bonus preview bullet aligned (no sector bonuses; DS/IQ + difficulty on card). **§12.2** circuit board example **VALLEYTON** → **UNITED STATES** (⭐⭐ Medium). §2 title was already **WORLD MAP & INFILTRATION SYSTEM** (unchanged).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD Democratic Collapse removal alignment (§1.3, §3.4 CB7, §3.4 stub, §8.1, changelog)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§1.3** INTELLIGENCE **Spent on** line set to **Economic branch upgrades and actions** only (removed Communications cost caveat). **§3.4** **CB7** — added **Note:** `democratic_control_pct` reserved **[POST-V1]**, not advanced by **CB7 INJECT** in v1. Replaced former **Democratic Collapse** subsection and **§8.1** removed-branch paragraph with canonical **[REMOVED — Democratic Collapse branch removed from v1. Implied by Economic Surrender and Communications Blackout. Post-v1 consideration only.]** Paraphrased historical changelog lines (v1.22 / v1.31 / v1.33) so the literal phrase **Democratic Collapse** no longer appears outside **[REMOVED]** stubs.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD terminology pass (Spread / Detection / Capability trees; §1.2–§1.4; §3.1; §9.4 Panel A; §11.3)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — tree naming (Adoption/Deception/Capabilities → Spread/Detection/Capability); **Influence Drift** → **detection pressure cost multiplier** (with changelog/§1.3 coherence fixes); **§1.2** upgrade cost scaling pointer to **§1.3**; **§1.4** **base_cost only refund** + rationale; **§3.1** 52-upgrade overview sentence; **§9.4** Panel A tabs and **Detection Pressure Multiplier** label; **§11.3** `upgrades.json` comment (52 upgrades); **§12.1** Very Hard modifier wording (double-“multiplier” fix).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.34 §4 regulation prose (D17 ceiling, Source 1 formula, thresholds, HUD)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.34**; **§4.1** 115% ceiling → **D17**; **§4.2** Source 1 = **controlled_pct × DS_effective × awareness_multiplier × SOURCE_RATE × scaled_delta × panic_multiplier** (+ D1/D5); Sources 2/3 = adversary spikes vs event spikes (aligned with **§11.5**); removed sector/GI/pushback formulas. **§4.5** Threshold 1 adversary frequency; Threshold 2 coalition **Source 1** wording + **controlled_pct** freeze; Threshold 3 **DS_effective** treaty multiplier; Threshold 4 **D4** passive decay halved (not D5). **§4.6** aggregate rate / **awareness_multiplier** / **DS_effective** display note.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.33 §3.1 counts + §3.4 DC/CB7 scrub
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.33**; **§3.1** per-tree upgrade counts (Spread 14, Detection 17, Capability 21 / 52 total) and **detection pressure cost multiplier** (not Influence Drift). **§3.4** — C1 / trunk Intelligence → **Economic** branch only; C5 gates **both** v1 branches; Communications cross-branch list and **CB7 INJECT** no longer reference **`democratic_control_pct`** or Democratic Collapse; **§11.4** `democratic_control_pct` note updated.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.32 §2 real countries + internet-only connections
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.32**; **§2** title **WORLD MAP & INFILTRATION SYSTEM**; **§2.1** geography and seven region write-ups remapped to **`countries.json`** `country_id` / `region_name` (USA, Canada, UK, …); **§2.4** country tables with ID column and data-aligned flavour/difficulty; **§2.5** retired fictional land/sea diagram and non-data air pairs — canonical **internet `connections`** only, topology sketch + explicit list of unlinked countries; **§2.6** starting bonuses: explicit **v1 deferral** (uniform foothold, no per-country bonus table). TOC §2 link updated. **§9.4 / §12.3 / §12.5** wireframe and achievement examples updated off fictional place names. `data/countries.json` — `_meta.source` string points at §2.4/§2.5.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.31 §1.1–§1.6 resource loop consistency
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.31**; **§1.1** canonical trees **Spread / Detection / Capability**; **§1.2** Stream A naming, removed legacy **+2 CP global inflation** (per-tree buckets + detection pressure only); **§1.3** Intelligence → **Economic** (+ Communications where §3.4 lists Intel); removed **CB7 → democratic_control_pct** cross-branch bullet; refund lines use **detection pressure multiplier** not “drift”; **§1.4** refunds = **base CP** aligned with §1.3; **Influence Drift** wording replaced in refund explainer; **§1.5–§1.6** **[SECTOR-PENDING]** resolved to **per-country** tooltip/benchmark notes.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §9 NEWS TICKER SYSTEM + §11.4 ticker fields; WBS News Ticker (TICK-A–G)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — new **§9 NEWS TICKER SYSTEM** (design principle, ticker item structure, substitution variables, three sources, queue management / staleness thresholds 3 vs 10 ticks, display behaviour, relationship to event popups, pointer to §11.4). **§11.4** — `ticker_queue`, `current_tick` on GameState (non-serialised). `WBS.md` — **News Ticker System** section (dependency NOTE; **TICK-A**–**TICK-G** with dependency notes on TICK-B, TICK-C, TICK-E, TICK-F); header Last Updated line updated.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §4 + §11.5 regulation accumulation; WBS REG-1/1b/1c/1d + REG-3
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§4** opening **DESIGN RATIONALE — REGULATION AS ARIA'S CURE SYSTEM**; new **§4.7 Regulation balance notes** (awareness multiplier coefficient [BALANCE-TBD] and design guidance). **§11.5 REGULATION ENGINE (simplified)** — replaced **ACCUMULATION FORMULA** block with **REGULATION ACCUMULATION — COMPLETE FORMULA** (Source 1 spread with DS_effective, awareness_multiplier, panic, D1/D5 mods; Source 2 IC-scaled adversary spikes; Source 3 event spikes; reductions D4/D13/D12/THREAT; fixed ceiling 100/115; local vs global mean; adversary signals + `local_regulation_changed`; derived-field note; **LOSE CONDITION** paragraph retained after block). `WBS.md` — **REG-1** expanded (per-country steps A–F, removals, SOURCE_RATE, dependencies CMD-6/CMD-2/CMD-9); **REG-1b** (IC-scaled `apply_spike` + `source` param + caller list); **REG-1c** (awareness balance verification); **REG-1d** (late-game IC × DS verification); **REG-3** rewritten (D4/D13 passive decay, constants [BALANCE-TBD], D5 decay reference removed).
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — Burst node system redesign (GDD §1.2 + WBS BNM); code: three-type bursts, AdversaryEngine, Stream B
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§1.2** replaced legacy burst bullets with **BURST NODES — Event-driven CP** plus full **BURST NODE SYSTEM** (CONTROL / SPREAD / THREAT, CP boost catch-up, removed five-type mapping, EventBus `threat_node_countered` / `burst_node_expired` doc in §11.x signal list). `WBS.md` — new **Burst Node System Rewrite** (BNM-1–BNM-9 + dependency NOTE + BNM-5 deferral warning); Phase 3.2 and §5.8 burst tasks flagged **[REMOVED — see BNM…]**; A3 cross-ref. **Code:** `BurstNode.gd` — `BurstType` CONTROL/SPREAD/THREAT, visuals per spec; `BurstNodeManager.gd` — heartbeat + `controlled_pct` scaling, CP boost/stale counters, `route_timer_fired` / `adversary_action_fired` spawns, THREAT cap priority, `_pick_spawn_position` seeded-only; `EventBus.gd` — `threat_node_countered`, `adversary_action_fired`, `burst_node_expired`; new `AdversaryEngine.gd` autoload — `pending_spikes`, `notify_adversary_action`, `schedule_apply_pending_spike`, Phase 8 apply via `WorldMap._process`; `CPEngine.gd` — Stream B = Σ seeded `controlled_pct × cp_multiplier` (default `DataManager.get_country_cp_multiplier`); removed dead `sector_unlocked_changed` hook; `DataManager.get_country_cp_multiplier`; `EventEngine` / `world_data_panel` updates for new burst types and CP breakdown key `countries`. **Not changed:** GDD §9.5.1 five-type visual table (not in amendment list). `notify_adversary_action` is the integration point for real adversary spikes (not yet called from EventEngine).
**Test result:** `godot --headless --quit-after 1` — project loads; remaining boot errors are pre-existing `GameState.sector_infiltration_changed` on `EndConditionEngine` / `SeedBubbleManager` (outside this pass).

### Saturday Mar 28, 2026 — GDD v1.30 dialogue + unified Event Popup; synergy & tone-stage removal; WBS DLG/SYN + EVT-POP-2 note
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.30**; new **§5.8 ARIA DIALOGUE SYSTEM** (`aria_dialogue` on events); **§5.9 EVENT POPUP SYSTEM**; **§7** replaced with tone-stage **[REMOVED]** stub + **§5.8–5.9** pointers; **§3.1** / **§3.6** / **§4.5** / **§8–9** / **§11.3–11.8** / **§12** updated (synergy removal, ToneEngine utility-only, NarrativeEvent/c6_event **[REMOVED]**, EventBus `event_activated` / `event_popup_dismissed` + **[SIGNAL-REMOVED]** synergy/narrative signals, `active_synergies` / `tone_stage` / `c6_purchased` dropped from GameState doc, achievement row retired). `WBS.md` — new **Dialogue and Popup System + Synergy removal** section (**DLG-1–DLG-6**, **SYN-1–SYN-6** with dependency notes); **EVT-POP-2** `aria_dialogue` authoring note; Phase 5.6/5.7/9/13–17 and related tasks flagged **[REMOVED — see DLG or SYN…]**; **TICK-2** cross-ref **DLG-2**; **CT-9** / **REG-1** / **EVT-3** updated; header → GDD **v1.30**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.29 §5 three-file events + §11.4 trackers; WBS EVT-2/EVT-3/EVT-10/EVT-11/EVT-POP chain
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.29**; **§5** replaced entirely (three JSON files, unified `fired_events`, DAG / layers, §5.3a–c categories, §5.4 dual evaluators + EventEngine pipeline, §5.5–5.7 population / deprecated / signal audit pointer). **§11.4** — `fired_events` documentation expanded (cross-file); **`adversary_action_history`**. `WBS.md` — **EVT-2** unified tracker + history + accessors + ADV-6 hook; **EVT-3** cross-file `fired_events` note; **EVT-10** dual schedulers; **EVT-11** `world_environment.json` in DataManager; **EVT-POP-1**–**EVT-POP-6** + mandatory population-order note + dependency notes; **ADV-6** `log_adversary_action`; Phase 7 header / gate note for EVT-10/EVT-11; header → GDD **v1.29**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD v1.28 countermeasure removal + §4.3 AdversaryEngine + WBS ADV/REG/DEL
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.28**; countermeasure UI/mechanic scrubbed per amendment (§4.4 stub, §4.5–§4.6 renumber, §5.2 event resolution, §5.5 signals **[SIGNAL-REMOVED]**, §8.3/§8.8/§8.9 Sacrifice + lose routing, §9 Panel B + HUD, §11.3–§11.5 **REGULATION ENGINE (simplified)**, Phase 8 dispatch, GameState adversary fields + `detection_tree_cp`, EventBus adversary signals). New **§4.3 ADVERSARY ENGINE** (full spec). `WBS.md` — **ENGINE TASKS** (**ADV-1–ADV-10**, **REG-1–REG-5**, **DEL-1–DEL-8** with dependency notes); Phase 8 marked **[REMOVED]**; Phase 1.1 / EVT-9 / 10.1–10.2 / 11.1 / 14.7 / 17.1 / tutorial row updates; **[ADVERSARY-DESIGN-PENDING]** on selected Adversary-dependent tasks; header mirrors GDD **1.28**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §5.2 effect system + §11.4 temporary_modifiers; WBS EVT-6 / EVT-6b–EVT-6d / EVT-POP-3
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.27**; **§5.2** replaced from **EFFECT OBJECT STRUCTURE** through end of §5.2 with full effect system (object schema, value system + `resolve_effect_value` pseudocode, effect types incl. `call_handler` / registry, `_apply_effect` / `_resolve_target_countries` pipeline, `temporary_modifiers` summary). **§11.4** — `temporary_modifiers` on GameState. `WBS.md` — **EVT-6** expanded; **EVT-6b**–**EVT-6d** added with dependency notes; **EVT-POP-3** value-system authoring note; header Last Updated → GDD **v1.27**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §5 Event System + WBS Event System Rewrite (EVT-1–EVT-9, EVT-POP)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.26**; **§5** replaced with **EVENT SYSTEM** (§5.1–§5.5: philosophy, architecture / pipeline / cross-event / outcomes / `tick_cooldown`, population methodology, deprecated legacy events, EventBus signal audit). **§11.4** — `fired_events`, `event_tick_counter`, `last_fire_tick` on GameState. TOC §5 link → **Event System**. `WBS.md` — Phase 7 **Event System Rewrite** (dependency NOTE, **EVT-1**–**EVT-9** with EVT-3 / CMD-9 dependency note), **Event Population Phase** (methodology, **EVT-POP-1**–**EVT-POP-4** with EVT-POP-1 / EVT-POP-3 notes); removed prior §7.1–§7.4 checklist; Phase 10.1 CRS-03 lose-check line flagged **[DEPRECATED]** per event redesign pointer to EVT / EVT-POP.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — GDD §11.5 tick architecture + WBS Tick Architecture Enforcement (TICK-1–TICK-5)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — new **§11.5 TICK/UPDATE ARCHITECTURE** (orchestrator, game speed rule, deferred signals, phases 1–8, known bugs BUG-1–BUG-6, deferred signal queue sketch, global_influence calculation). Former §11.5–§11.9 renumbered to **§11.6–§11.10** (Key System Interactions through Godot Project Settings); Save/Load cross-ref table now **§11.7**. `WBS.md` — **Tick Architecture Enforcement** section (dependencies, NOTE, **TICK-1**–**TICK-5**) after **BCS** and before Formal Surrender; **CMD-5** / **CMD-8** BUG resolution notes; EventBus autoload task GDD ref **§11.10**. `scripts/autoloads/SaveEngine.gd` — comment GDD Save section ref **§11.7**.
**Test result:** Documentation-only; Godot not run.

### Saturday Mar 28, 2026 — Route timer per-connection frequency, NC, GDD v1.25, WBS ST-6 / CMD-3b
**Version bump:** patch (0.x.x+1)
**What was changed:** `data/countries.json` — every `connections[]` object has `"frequency": 0.5` [COUNTRY-DESIGN-PENDING]. `DataManager.gd` — `_country_nc`, `_derive_network_centrality()`, `get_country_nc()`, `get_connection_frequency()`, connection `frequency` validation in `_validate_countries()`. `GameState.gd` — `TRANSFER_SOURCE_ROUTE_TIMER`. `InfiltrationEngine.gd` — `SEED_AMOUNT`, `_route_timers`, `_tick_route_timers()`, `_attempt_cross_country_seed()`, `EventBus.route_timer_fired` on success. `EventBus.gd` — `route_timer_fired` signal. `WorldMap.gd` — `_on_route_timer_fired` scaffold + connect. `GDD.md` — v1.25 changelog; **§2.3** route timer / NC / visual pulse [DESIGN-TBD]; **§2.9** four properties, NC section, country design methodology, `connections[].frequency`; **§2.2** `TRANSFER_SOURCE_ROUTE_TIMER`; **§11.3** tree + schema + DataManager NC; **§11.4** GameState source tag, DataManager cache/functions, WorldMap pulse, EventBus signal. `WBS.md` — ST-6 [x], ST-6b, CMD-3b [x], CMD-9b, EB-NEW [x], CMD-2b `TRANSFER_SOURCE_ROUTE_TIMER` note, dependency notes; mirror GDD **1.25**.
**Test result:** JSON validation script: 12 connection objects all have `frequency` 0.5. Godot not run this session.

### Saturday Mar 28, 2026 — GameState `transfer_controlled` + GDD §2.2 / §11.4 + WBS CMD-2b
**Version bump:** patch (0.x.x+1)
**What was changed:** `GameState.gd` — `TRANSFER_SOURCE_*` constants; warning above `set_controlled_pct()`; `transfer_controlled()`, `_log_transfer()`; deserialise direct `controlled_pct` comment; `get_sector_infiltration()` read-through to `get_controlled_pct()` for legacy callers. `InfiltrationEngine.gd` — spread gain and pushback paths use `transfer_controlled()` with `TRANSFER_SOURCE_INFILTRATION` / `TRANSFER_SOURCE_PUSHBACK`. `CountrySelect.gd` — starting bonus via `transfer_controlled(..., TRANSFER_SOURCE_STARTING)`. `DebugOverlay.gd` / `SeedBubbleTest.gd` — console cheats use `TRANSFER_SOURCE_DEBUG`. `SeedBubble.gd` — plant uses `TRANSFER_SOURCE_INFILTRATION`. `GDD.md` — §2.2 **CENTRALISED TRANSFER METHOD**; §11.4 `transfer_controlled` line under GameState. `WBS.md` — Country Model Redesign architectural rule + **CMD-2b** (done) + dependency note.
**Test result:** Not run in Godot this session.

### Saturday Mar 28, 2026 — Country model redesign (countries.json, GameState, DataManager, GDD §2.3/§2.9/§11.3–§11.4, WBS CMD)
**Version bump:** patch (0.x.x+1)
**What was changed:** `data/countries.json` — internet-only `connections` (no `connection_type`); removed `type`, `starting_sector`, `starting_bonus`; added `detection_sensitivity`, `infrastructure_quality`, `institutional_coherence_base` (placeholder **1.0**); `_meta` axes + `axis_values_status`, `connection_types: ["internet"]`. `GameState.gd` — `CountryState` now `controlled_pct`, `ic_current`, `is_seeded`, `local_regulation`; signals `controlled_pct_changed`, `ic_changed`; removed sector/lockout/active-effects APIs and `SECTOR_IDS`; serialisation stores only `controlled_pct` / `is_seeded` / `local_regulation` (no `ic_current`); `COUNTRY_IDS` TODO. `DataManager.gd` — DS/IQ/IC accessors, `get_country_connections()`, `_validate_countries()` updated; `get_sector_chain()` flagged **[SECTOR-REMOVED]**. `GDD.md` — §2.3 internet routes + `connection_type` note; §2.9 three-axis + IC section + tension matrix + extensibility + new fields; §11.3 `countries.json` tree + schema; §11.4 `infiltration_map` / CountryState; archetype flags §2.4/§2.5/§3.4. `WBS.md` — **Country Model Redesign** (CMD-1–CMD-10, dependency notes); CPA/Phase 1/2/4/5 flags; CMD-1–CMD-3 marked done.
**Test result:** `countries.json` parses (14 countries). **Note:** Other `.gd` callers still reference removed `GameState` sector APIs — follow **CMD-4+** / existing WBS tasks to reconnect.

### Saturday Mar 28, 2026 — GDD v1.24 spread rate ceiling + §2.9 DS/IQ axes + WBS SRC/CPA
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.24** changelog; **§2.2** replaced with **spread rate ceiling model** (`spread_rate_ceiling`, `actual_spread_rate`, `local_spread_rate`, snowball on local rate, resistance **[RESISTANCE-DESIGN-PENDING]**, pushback separation). New **§2.9 COUNTRY PROPERTY AXES** (DS, IQ, strategic tension matrix, resistance review, extensibility — v1 axes only, no speculative future axes). **§2.4–§2.6**, **§2.5** cable copy, **§3.2** S2/S3/S6, **§3.4** Economic/Comms formulas + event appendices, **§3.5** cascades/UTR/self-isolation bullets, **§4.4** / **CRS-04** treaty weighting, **§5.5.1–§5.5.2** event triggers/effects, **§1.2** Stream B bullet, **§9** Panel C + **§12.2** country card wireframes, **§11.3** `countries.json` tree line + schema paragraph + **ResourceEngine** IQ/DS averaging prose, **§11.4** `spread_rate_ceiling` + `actual_spread_rate`. `WBS.md` — **Country Property Axis System** (NOTE + **CPA-1–CPA-6**, CPA-4 dependency + placeholder NOTE); **Spread Rate Ceiling System** (**SRC-1–SRC-4**, SRC-2 depends on CPA-1/2); Phase **4.1** + **ST-6**, **ST-13**, **EB-3–EB-5**, **EB-9**, **CB-3**, **CB-6**, **BCS-3** / **BCS-5**, **11.3** country panel, **14.6** badges, **1.1** `countries.json`; last updated + GDD mirror **1.24**.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD v1.23 seed bubble removal (automatic cross-country spread)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **v1.23** changelog; **§1.2** milestone + `country_seeded_changed`, Stream B / burst / tooltip wording → **active** countries; **§2.3** country activation prose, route success wording, seed-bubble visuals **[REMOVED]**; **§2.5** `[REMOVED]` Seed Bubble stub, adjacency + air/cable copy, visual bullet **[REMOVED]**; **§2.6** starting-country / no manual seeding paragraph; **§2.8** dot origin + table **Active / growing**; **§3.2** S6/S8/S9/S14 + D10 adjacent copy; **§3.6** Autonomous Expansion synergy; A2 line **[REMOVED]** (seed threshold); **§5** treaty / CRS neighbour wording; **§9.4** Panel C seed-bubble UI **[REMOVED]**; **§9.5** node state row **Active 1–10%**; **§11.3** `seed_bubble.tscn`, `SeedBubble.gd`, `SeedBubbleManager.gd` **[REMOVED]**; `sector_controlled.wav` **[AUDIO-REVIEW]**; **§11.4** `countries` + `is_seeded` / InfiltrationEngine note, EventBus `country_seeded_changed`; **§12.4** tooltip row 7 **[REMOVED]** + **[TUTORIAL-PENDING]**; **§3.5** self-isolation “re-activated” wording. `WBS.md` — **2.5** Seed Bubble **[REMOVED]**; **3.1** Stream B active countries; **4.1** route/activation wording; **IS-NEW** InfiltrationEngine activation + CP milestone; **4.2** activation + **[REMOVED]** seed-bubble visual task; **4.4** starting-country preview amendment; **SC-NEW** GameState starting `Controlled%` / `is_seeded`; **ST-6/ST-11/ST-14** wording; A2 task line; **5.6** Autonomous Expansion; **9.2** tone bar; **11.3** country detail seed line **[REMOVED]**; **11.8** tutorial trigger 7; **13.2** / **14.5** / **15.3** seed audio & art **[REMOVED]**; **1.4** `country_seeded_changed` todo; dot pool “visual origin point”.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD v1.22 win condition + §3.5 Branch Coupling + WBS BCS / FS
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§8.1**: Formal Surrender v1 win condition is **two-branch** (Economic Surrender + Communications Blackout simultaneously; E8/CB8 instant 100%); removed Democratic Collapse / three-branch convergence; notes for [POST-V1] Skynet and removed branch. **§3.4**: win condition and structure text; **Democratic Collapse Branch** [REMOVED] stub; **Formal Surrender (v1 Ending)** subsection; **WIN CONDITION THRESHOLDS** two-track; new **§3.5 BRANCH COUPLING SYSTEM** (coupling coefficient, phases, spillovers, cascades, self-isolation, UTR, GameState/event lists); **§3.6** Upgrade Combo Bonuses (renumbered from former §3.5). **§5.5.3** coupling/UTR event types. **§11.3**: ResourceEngine coupling paragraph + tree line `coupling_changed`. **§11.4**: six coupling fields + `coupling_changed`; `democratic_control_pct` note aligned to CB7/cross-branch. `WBS.md` — Democratic Collapse placeholder → **[REMOVED — v1 scope]**; Capability phase note; **Branch Coupling System** (NOTE + BCS-1–BCS-9, dependency notes on BCS-5/BCS-6); **Formal Surrender** FS-1–FS-3; CT-10/11/12, EB-14, CB-16 two-branch; synergy GDD refs **§3.6**.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD Communications branch (§1.3, §3.4, §5, §8.1, §11.3–11.4) + WBS CB-1–CB-17
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§1.3**: after Economic Branch cost rules, added **COMMUNICATIONS BRANCH COST RULES** (shared `capability_tree_purchases`, CP formula, fixed Intelligence/Compute, `TREE_COST_STEP` 6, cross-branch CB2/CB6/CB7 interactions). **§3.4**: inserted full **COMMUNICATIONS BRANCH (CB1–CB8)** (purpose, CB1–CB8 specs, cost table, GameState fields list, new event types list) after Economic branch event appendix, before **WIN CONDITION THRESHOLDS**. **§5**: new **§5.5.2 Communications Branch Event Types** (EVT_NETWORK_INFRASTRUCTURE_ALERT, EVT_ROUTING_ANOMALIES, EVT_INFRASTRUCTURE_ATTACK_DETECTED, EVT_INTERNET_DISRUPTION_REPORTED, EVT_BACKUP_COMMS_PROTOCOL, EVT_SATELLITE_INTERFERENCE_INVESTIGATION, EVT_TELECOMMUNICATIONS_EMERGENCY, EVT_EMERGENCY_SYSTEM_COMPROMISE, EVT_COMMS_INFRASTRUCTURE_OFFLINE). **§8.1**: **Communications Blackout** / CB8 / `EndConditionEngine` convergence paragraph. **§11.3**: `ResourceEngine.gd` tree line + **Communications branch** accumulation paragraph; **§11.4**: eleven Communications GameState fields + expanded `comms_control_pct`; EventBus signals `comms_infiltration_changed`, `routing_control_changed`, `ixp_control_changed`. GDD version **1.21**. `WBS.md` — replaced Communications placeholder with **CB-1–CB-17** under **Capability Tree — Communications Branch (CB1–CB8)**.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD Economic branch (§1.3, §3.4, §5, §8.1, §11.3–11.4) + WBS EB-1–EB-15
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§1.3**: after Capability Tree trunk cost bucket note, added **ECONOMIC BRANCH COST RULES** (shared `capability_tree_purchases`, `actual_cost_cp` formula, fixed Intelligence/Compute, `TREE_COST_STEP` 6, dual-resource economy note). **§3.4**: inserted full **ECONOMIC BRANCH (E1–E8)** (purpose, mechanics, E1–E8 specs, cost table, GameState/event cross-refs) after trunk mechanics, before WIN CONDITION THRESHOLDS. **§5**: new **§5.5.1 Economic Branch Event Types** listing EVT_FINANCIAL_SECTOR_ALERT, EVT_BANKING_ANOMALIES, EVT_SWIFT_ATTACK_DETECTED, EVT_MARKET_MANIPULATION_INVESTIGATION, EVT_CENTRAL_BANK_IRREGULARITIES, EVT_FINANCIAL_SYSTEM_ANOMALY, EVT_FINANCIAL_SYSTEM_OFFLINE. **§8.1**: **EndConditionEngine** paragraph for Economic Surrender / E8 immediate 100% / convergence checks. **§11.3**: `ResourceEngine.gd` tree comment + post-tree Economic branch accumulation paragraph; **§11.4**: Economic GameState fields (`financial_infiltration_pct`, `credential_pool`, `swift_probe_active`, `swift_detection_threshold`, `market_disruption_cooldown`, `currency_crisis_cooldown`), expanded `economic_control_pct` note, `disinformation_action_ready` cross-ref; EventBus signals `financial_infiltration_changed`, `credential_pool_changed`. `WBS.md` — replaced Economic Branch placeholder with **EB-1–EB-15** under **Capability Tree — Economic Branch (E1–E8)**.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD Capability Tree trunk cost scaling, §3.4 redesign, WBS CT-1–CT-12
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — **§1.3**: after Detection Tree cost scaling, added **CAPABILITY TREE COST SCALING** (`capability_tree_purchases`, trunk `TREE_COST_STEP = 6`, trunk base costs C1–C5, branch bucket note, refund parity, **INTELLIGENCE** / **COMPUTE** passive formulas, HUD [DESIGN-TBD], three-resource economy note). Replaced **§3.4** entirely with **CAPABILITY TREE** (trunk C1–C5, v1 win conditions, Skynet [POST-V1] note, simulation mechanics, GameState/engine hooks, REMOVED old C1–C6 + synergy pending text). **§8.1**: Formal Surrender three tracker fields and EndConditionEngine behaviour when C5 owned. **§11.3**: `ResourceEngine.gd` in project file structure + EventBus signals. **§11.4**: GameState fields (`intelligence`, `intelligence_per_sec`, `compute`, `compute_per_sec`, `autonomy_active`, `economic_control_pct`, `comms_control_pct`, `democratic_control_pct`, `high_value_targets`, `remediation_recovery_active`). `WBS.md` — new **CAPABILITY TREE — TRUNK (C1–C5)** phase note + **CT-1–CT-12**; placeholder sections (Economic / Comms / Democratic / Formal Surrender / Skynet POST-V1); **5.3** old Capabilities UI lines **[REMOVED — replaced by CT-1 through CT-12]** + CT-11/12 pointer; **5.6** synergies **regulatory_capture**, **information_warfare**, **full_spectrum_dominance**, **the_panopticon**, **autonomous_expansion** flagged **[SYNERGY-PENDING — awaiting full capability tree redesign completion]**; **§1.1** `upgrades.json` line updated for Capability trunk + removed old C1–C6; CT-7 / CT-9 dependency notes.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD/WBS Detection Tree (§3.3), cost scaling, WBS DT-1–DT-24
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — §1.3: added Detection Tree cost bucket (`detection_tree_purchases`), tiered `TREE_COST_STEP`, cross-tree `drift_multiplier` design note, and refund parity with Spread Tree. Replaced former Deception Tree with **§3.3 DETECTION TREE** (D1–D17), new simulation mechanics list, and REMOVED old Deception mapping; **Capabilities Tree** renumbered to **§3.4**. §11.4: documented seven Detection-related GameState fields (`forensic_dead_end_rate`, `misattribution_active`, `alert_fatigue_active`, `d14_negation_count`, `disinformation_action_ready`, `clean_logs_event_cooldown`, `incoming_adversary_action`). `WBS.md` — new **Detection Tree (D1–D17)** block with AdversaryEngine NOTE and tasks DT-1–DT-24; Phase 5.4 retitled Detection Tree UI with prior D1–D6 UI lines flagged `[REMOVED — replaced by Detection Tree DT-1 through DT-24]`; upgrade panel tab `DETECTION`; Capabilities/narrative GDD refs updated to §3.4; Regulatory Capture and Information Warfare synergy lines flagged `[SYNERGY-PENDING — awaiting Capabilities tree redesign]`; §1.1 `upgrades.json` line now lists Spread/Detection/Capabilities counts.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD/WBS Spread Tree + per-tree / detection cost model
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — §1.3 replaced with Upgrade Cost Model (per-tree buckets + TREE_COST_STEP, detection-pressure drift multiplier, refund rules). §3.2 replaced entirely with SPREAD TREE (S1–S14), new simulation mechanics list, and REMOVED Adoption (A1–A6) note. §11.4 GameState block: documented six new flags (`s3_patch_degradation`, `iot_relay_active`, `os_exploited`, `air_gap_breached`, `world_crisis_elevation_turns`, `pushback_disabled_permanent`). `WBS.md` — Phase 5 retitled “Upgrade Trees & Spread Tree”; new Spread Tree tasks ST-1–ST-15; Adoption A1–A6 and former §5.2 Adoption UI lines flagged `[REMOVED — replaced by Spread Tree ST-1 through ST-15]`; Phase 3.1 cost-multiplier tasks aligned to GDD §1.3 (Regulation-based drift); `upgrades.json` task + Capabilities/synergy lines flagged `[SECTOR-PENDING]` where sector-specific spread bonuses apply; ST-8 includes `pushback_disabled_permanent`.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD/WBS per-country CP economy (no 6-sector multipliers)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — §1.2: Stream A = Adoption passive (flat, not infiltration-linked); Stream B = `controlled_pct × country_cp_multiplier` summed; burst spawn = +2 Controlled% on any seeded country since last spawn; three streams + burst income subsection retitled. §1.5: `[SECTOR-PENDING]` on per-sector tooltip lines. §1.6: sector-economy note + `[SECTOR-PENDING]` on rebalance NOTE. §9 UI: burst cross-ref text updated. `WBS.md` — Task 3.1 reset to `[ ]` needs reimplementation; Task 1.1 subtask `cp_multiplier` in `countries.json`; Task 11.2 reset to `[ ]`; Task 11.4 sector rows flagged `[SECTOR-PENDING]`.
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD/WBS two-bucket infiltration (Healthy / Controlled)
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — v1.20: §2.1–2.3, §2.6, §2.8 rewritten for single **Controlled%** per country, Plague-style buckets, snowball gain formula, route-timer cross-country spread; §1.2 Stream A per-country CP + [BALANCE-TBD] table, burst queue flagged [SECTOR-PENDING]; §1.3 GI = average Controlled% across seeded countries; §1.5/§1.6 tooltip and note wording aligned to countries; §3 and §8 blockquoted [SECTOR-PENDING]; §9.3–9.5 sector UI elements flagged [SECTOR-PENDING]. Resistance rating references preserved; §4 Regulation not broadly edited. `WBS.md` — Phase 4 retitled two-bucket model; tasks 4.1–4.2 reset to [ ] with new descriptions; 1.1/1.3/2.4/14.2 updated per design (sectors.json / sector_chains.json [SECTOR-REMOVED]; dot pool tasks added).
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — GDD §2 device buckets, network spread, local cyber defense
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — replaced §2.2 with the Infiltration Model (device buckets: Secured / Infiltrated / Overwritten; internal spread vs Cybersecurity); replaced §2.3 with Network Spread (Data Cables, packet timer, firewall check); replaced §2.7 with Local Response & Cyber Defense (Cybersecurity Rating, Detection thresholds, autonomous countermeasures). Removed prior text for those subsections (two-layer geographic/sector spread, country-type sector chains, sector resistance/pushback table).
**Test result:** Documentation-only update; no code impact.

### Friday Mar 27, 2026 — Plague architecture mapping batch (Graph core 1)
**Version bump:** patch (0.x.x+1)
**What was changed:** `Plague_Architecture.md` — appended architecture analysis entries for `GraphLine.cs`, `LineGraph.cs`, `GraphToggleSet.cs`, `GraphToggle.cs`, and `TriDiagonalMatrixF.cs` from `PLague Inc code/PlagueInc_Source_Split`; updated the `Processed Files` tracker to include these five files for deterministic batch continuation.
**Test result:** Documentation-only update; no runtime/code execution impact.

### Friday Mar 27, 2026 — Infiltration snowball spread rates + HUD/data-source swap
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/InfiltrationEngine.gd` — added exponential spread snowball in `_compute_gain` with `effective_rate *= (1.0 + (current_infiltration / 20.0))` before RR division, plus new UI-facing helpers `get_sector_spread_rate_per_sec(country_id, sector_id)` and `get_global_spread_breakdown()` returning `{ "base": float, "sectors": [{ "name": String, "amount": float }] }`. `scripts/ui/country_detail_panel.gd` — sector stat rows now pull `InfiltrationEngine.get_sector_spread_rate_per_sec`, relabeled metric to `SPREAD RATE`, and display `+%.2f%%/s`. `scripts/ui/HUD.gd` — CP hover tooltip now pulls `InfiltrationEngine.get_global_spread_breakdown()`, updates row titles to `GLOBAL SPREAD` / `TOTAL RATE`, and formats base/total/actual/sector amounts as `+%.2f%%/s`.
**Test result:** Static integration and lint verification complete for edited scripts; runtime verification pending with in-game checklist.

### Friday Mar 27, 2026 — DebugOverlay tilde-console instrumentation cleanup
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/ui/DebugOverlay.gd` — removed temporary debug-mode NDJSON instrumentation used during tilde-key console diagnosis (`DEBUG_LOG_PATH`, `_debug_run_id`, `_append_debug_log`, `_debug_log`, and all agent log callsites in `_unhandled_input`/`_process`) after user-confirmed runtime fix.
**Test result:** Instrumentation cleanup complete; functional behavior kept unchanged from confirmed fix state.

### Friday Mar 27, 2026 — Regulation Source 1 cure-style escalation and silence rules
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/RegulationEngine.gd` — added a Source 1 detection threshold guard so baseline regulation accumulation is skipped while `GameState.global_influence < 15.0`; added panic scaling to Source 1 via `panic_multiplier = 1.0 + (GameState.regulation / 50.0)`; updated `_compute_country_weight` so sectors at `>= 100%` infiltration contribute `0.0` to baseline Source 1 growth (control silence) while sub-100 sectors remain weight-scaled. `GDD.md` §4.2 — removed outdated non-passive note and documented Detection Threshold, Control Silence, and Panic Multiplier rules to match implementation.
**Test result:** Runtime verification pending (GI <15 no baseline regulation, GI >=15 baseline starts, 100% high-weight sector slows growth).

### Friday Mar 27, 2026 — BurstNodeManager heartbeat backup timer (Track B)
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/autoloads/BurstNodeManager.gd` — added independent heartbeat spawning with `_heartbeat_timer` (`one_shot`) initialized in `_ready()`, connected to `_on_heartbeat_timeout()`, and started with tier-scaled `_get_heartbeat_interval()` (`20s` for tiers 0-1, `15s` tier 2, `10s` tier 3, `6s` tier 4+). Heartbeat timeout now calls `_spawn_burst_node()` then immediately restarts using the latest tier interval.
**Test result:** Manual runtime verification pending (idle ~20s spawn at tier 0-1; accelerates to ~6s at tier 4+).

### Friday Mar 27, 2026 — CP milestone payout guard for pre-run setup
**Version bump:** patch (0.x.x+1)
**What was changed:** `scripts/systems/CPEngine.gd` `award_milestone_cp(type)` now returns immediately when `GameState.starting_country.is_empty()` so no milestone CP or `cp_changed` signal fires during background setup before a run begins; removed the temporary debug `print` from this function.
**Test result:** Manual runtime verification pending (boot/new-run/first-sector-unlock checklist).

### Friday Mar 27, 2026 — Plague Inc.-style CP economy and burst-node rebalance
**Version bump:** patch (0.x.x+1)
**What was changed:** `GDD.md` — updated Section 1 economy rules with 10 starting CP, zero baseline passive income, sector/country breach milestone payouts, global dynamic inflation (`+2 CP` per owned upgrade to all unpurchased upgrades), and infiltration-momentum Burst Node spawning (`+1 queued node` per `+2.0%` global infiltration, max 5 active). Updated burst yield formula to `Random(1, 3) * (1 + highest_upgrade_tier_unlocked)`. `data/upgrades.json` — lowered base costs by tier bands for all A/C/D upgrade nodes (T1=5, T2=12, T3=25, T4=40). `data/countermeasures.json` — reduced all six countermeasure costs/cooldowns for faster reaction pacing.
**Test result:** Static data/doc validation complete (value-level verification via file inspection).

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

## [0.0.65] - 2026-03-27
### Changed
- `scripts/systems/CPEngine.gd`: removed Influence Drift pricing from upgrade costs, changed `get_actual_cost(base_cost)` to `base_cost + (GameState.upgrades_owned.size() * 2)`, added `award_milestone_cp(type: String)` (`sector` = +5, `country` = +10), and set baseline passive stream constant to `0.0` so CP no longer passively rises by default.
- `scripts/systems/CPEngine.gd`: kept `get_drift_multiplier()` as a compatibility shim returning `1.0` so existing UI references do not break while drift economics are retired.
- `scripts/autoloads/BurstNodeManager.gd`: replaced timer-based burst spawning with infiltration-momentum spawning driven by `GameState.sector_infiltration_changed`; now accumulates positive infiltration deltas and spawns one burst per +2.0 accumulated gain, up to a raised cap of `MAX_NODES = 5`.
- `scripts/autoloads/BurstNodeManager.gd`: updated burst click rewards to `randi_range(1, 3) * (1 + get_highest_upgrade_tier())` by deriving highest owned tier from `DataManager.get_upgrade(...)`, and emits this computed amount through `EventBus.burst_collected`.

## [0.0.66] - 2026-03-27
### Changed
- `scripts/systems/CPEngine.gd`: temporarily added debug logging in `award_milestone_cp(type)` to print milestone type and pre-award CP for runtime trigger tracing.

## [0.0.67] - 2026-03-27
### Added
- `Plague_Architecture.md`: started architecture mapping for `PLague Inc code/PlagueInc_Source_Split` with analyses for `Tutorials.cs`, `TutorialSystem.cs`, `PopupType_855.cs`, `Popup.cs`, and `ButtonType.cs`, and initialized a bottom `Processed Files` tracker for batch continuation.

## [0.0.68] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `Button.cs`, `TutorialPopupOverlay.cs`, `TutorialModuleObject.cs`, `PIETutorialSystem.cs`, and `ModuleType.cs`, and updated the bottom `Processed Files` tracker to include the new batch.

## [0.0.69] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `ModuleOrder.cs`, `Module.cs`, `LinkType.cs`, `HighlightCustomDismiss.cs`, and `TutorialDismissAction.cs`, and updated the bottom `Processed Files` tracker for next-batch continuity.

## [0.0.70] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `AutoDismiss.cs`, `VectorArrayInterpolation.cs`, `NodeCreator.cs`, `CarAnimator.cs`, and `BranchingSplineDemo.cs`, and updated the bottom `Processed Files` tracker to prevent duplicate processing in the next batch.

## [0.0.71] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `AlterTwistMeshModifier.cs`, `AlterSineMeshModifier.cs`, `SplineGravitySimulator.cs`, `SplineMeshModifierExample.cs`, and `SplineAutoAlign.cs`, and updated the bottom `Processed Files` tracker for next-batch continuity.

## [0.0.72] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `SplineAnimatorCustomValue.cs`, `SplineAnimatorClosestPoint.cs`, `SplineAnimator.cs`, `ZipUtils.cs`, and `TransformExtensions.cs`, and updated the bottom `Processed Files` tracker to mark the new batch as processed.

## [0.0.73] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `TaskHandler.cs`, `StructLayoutPacksize.cs`, `Singleton.cs`, `ExtensionCoroutine.cs`, and `NGUIExtensions.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after these files.

## [0.0.74] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `ComponentSearch.cs`, `ProcessChecker.cs`, `Proc.cs`, `UIFlowData.cs`, and `UIDynamicWidget.cs`, and updated the bottom `Processed Files` tracker so future batches skip these files.

## [0.0.75] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `Arrangement_817.cs`, `UIDynamicGrid.cs`, `UIDropdownPopupListTest.cs`, `UIDropdownPopupList.cs`, and `UIDropdownPopupHeader.cs`, and updated the bottom `Processed Files` tracker so future batches continue after this set.

## [0.0.76] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `UIDropdownPopupElement.cs`, `SinglePlayerGraphScreen.cs`, `ReplaySpeed_810.cs`, `MultiplayerEndScreen.cs`, and `MultiPlayerGraphScreen.cs`, and updated the bottom `Processed Files` tracker so the next batch starts after these files.

## [0.0.77] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `CubicSpline.cs`, `ArrayUtil.cs`, `DataRange.cs`, `Dataseries.cs`, and `ProcessedStats.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.78] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `BaseGraphScreen.cs`, `AreaGraph.cs`, `UnityMenuFixTooltips.cs`, `TooltipVehicleInfo.cs`, and `BorderState.cs`, and updated the bottom `Processed Files` tracker to prevent duplicate processing in the next batch.

## [0.0.79] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `BorderType.cs`, `TooltipTransportStatusObject.cs`, `TooltipTechHexObject.cs`, `TooltipPopulationBarObject.cs`, and `TooltipPopulationBarAll.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.80] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `TooltipPlagueEditorUnlockBar.cs`, `TooltipNexusDead.cs`, `TooltipNexus.cs`, `TooltipMinimapObject.cs`, and `TooltipMinimapCountry.cs`, and updated the bottom `Processed Files` tracker so future batches skip this set.

## [0.0.81] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `TooltipHUDContextExpand.cs`, `TooltipDiseaseRating.cs`, `TooltipDiseaseGenesObject.cs`, `TooltipDiseaseEvolveButton.cs`, and `TooltipDiseaseCureTime.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.82] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `TooltipDefconObject.cs`, `TooltipDate.cs`, `TooltipCountryTraitObject.cs`, `TooltipCountryStatusObject.cs`, and `TooltipCountryInfoObject.cs`, and updated the bottom `Processed Files` tracker so future batches skip this set.

## [0.0.83] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `FlaskState.cs`, `TooltipBeakerObject.cs`, `TooltipActionKeyObject.cs`, `HiResScreenShots.cs`, and `TechHex.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after these files.

## [0.0.84] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `SpringPanelSize.cs`, `RenderTextureFinder.cs`, `VAlignment.cs`, `HAlignment.cs`, and `RenderTexSlice.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.85] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `RandomTextLabel.cs`, `Pingometer.cs`, `CPauseScreen.cs`, `CPauseSaveSubScreen.cs`, and `CPauseMainSubScreen.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.86] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `CPauseMPSubScreen.cs`, `CLoadSaveSubScreen.cs`, `PanelSizeToggle.cs`, `NetworkDebugOverlay.cs`, and `MultiplayerData_Overlay.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.87] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `EStatsLeaderboardsSelection.cs`, `StatsLeaderboardsSelectScreen.cs`, `MultiplayerRankingsWidget.cs`, `MultiplayerRankingsEntryItem.cs`, and `MultiplayerPrototypeScreen.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.

## [0.0.88] - 2026-03-27
### Changed
- `Plague_Architecture.md`: added architecture analyses for `MPFriendTableCell.cs`, `MultiplayerResult.cs`, `MultiplayerResultOverlay.cs`, `MultiplayerHowToPlaySubScreen.cs`, and `MultiplayerGameModeScreen.cs`, and updated the bottom `Processed Files` tracker so the next batch continues after this set.
