---
### [v0.94.1] — 2026-04-05 — Control asymptote fix + spread rate rebalance
**WBS ref:** Phase 3 · CMD-9 balance pass (partial — spread tree values + control formula)
**What was built:** Two targeted fixes. (1) ControlEngine._controlled_pct_delta_for_country: removed the (spread_pct - controlled_pct) / 100 gap term — control now grows at a constant rate determined by capability investment and country stats, with transfer_controlled's existing clamp enforcing the spread_pct ceiling. Unused locals (entry, spread_pct, controlled_pct) also cleaned up. (2) data/upgrades.json: change_to_spread_rate scaled down 5x across all spread upgrade tiers — tier 1: 0.05→0.01, tier 2: 0.10→0.02, tier 3: 0.15→0.03. Full spread tree ceiling is now 0.24. GDD updated first for both changes (§2.2 control delta formula, §3.1 spread tier values).
**Test result:** Headless boot exit code 0. Baseline warnings only. JSON validated with python3 -m json.tool.
**Notes:** Control growth is now linear — no more grinding to zero near the spread_pct ceiling. Spread rebalance requires playtesting to confirm 4-upgrade global reach is no longer possible; further tuning may be needed on route timer threshold or connection frequencies if spread still cascades too fast.
**Next:** Playtest all changes from this session together. Monitor spread cascade speed and control growth feel across a full run.
---

---
### [v0.94.0] — 2026-04-05 — Stream B spread-cap shutoff
**WBS ref:** Phase 1 · CP economy / PassiveCpPipeline
**What was built:** _calculate_stream_b_rate() in PassiveCpPipeline.gd now tracks seeded_count and capped_count per loop iteration. When every seeded country has spread_pct >= 100, the function returns 0.0 instead of the accumulated total. Stream B resumes automatically if adversary pushback drops any seeded country below 100. GDD updated first (§1.2 Stream B — spread-cap shutoff rule added). No other functions modified.
**Test result:** Headless boot exit code 0. Baseline warnings only. No new errors.
**Notes:** This closes all five gameplay issues reported this session. Summary: (1) cross-border spread now gated by actual_spread_rate — full map reach requires spread investment; (2) threat nodes no longer spawn pre-detection — world_alerted gate added to AdversaryEngine.tick_actions; (3) pushback visual pre-detection fixed as downstream consequence of (2); (4) control spread rate raised 5x across all capability tiers — full tree now yields ~2% controlled/sec at IQ=3 DS=3; (5) CP no longer climbs indefinitely at 100% global spread — Stream B shuts off forcing capability pivot.
**Next:** Playtest all five changes together. Spread tree change_to_spread_rate values may need a similar balance pass after cross-border behaviour is observed with actual_spread_rate gating active.
---

---
### [v0.93.1] — 2026-04-05 — Control rate balance pass (5x tier multiplier)
**WBS ref:** Phase 3 · CMD-9 balance pass (partial — capability tree values)
**What was built:** Raised change_to_control_rate across all capability upgrade tiers by 5x: tier 1 0.05→0.25, tier 2 0.10→0.50, tier 3 0.15→0.75. Full tree ceiling rises from 2.1 to ~10.5. At IQ=3 DS=3 60fps this yields ~2% controlled per second at full investment — down from ~0.4% which was unplayably slow. GDD updated first (§3.1 tier deltas + §3.4 effect lines), then upgrades.json updated and validated.
**Test result:** Headless boot exit code 0. Baseline warnings only. JSON validated with python3 -m json.tool.
**Notes:** No PI analogue for these values — ARIA-original balance, explicitly approved before GDD/JSON were touched. Spread tree change_to_spread_rate values not yet reviewed — may need a similar pass once cross-border spread behaviour is playtested with the new actual_spread_rate gate in place.
**Next:** Issue 5 — CP keeps climbing at 100% global spread. Requires GDD design decision: define the shutoff or cap condition for Stream B passive income when all seeded countries are at spread_pct 100.
---

---
### [v0.93.0] — 2026-04-05 — Wire actual_spread_rate into route timers and control burst interval
**WBS ref:** Phase 2 · InfiltrationEngine / Phase 1 · BurstNodeManager balance
**What was built:** Three targeted changes to enforce spread upgrade investment as a prerequisite for cross-border reach and CP income rate. (1) InfiltrationEngine._tick_route_timers now multiplies accumulation by GameState.spread.actual_spread_rate — zero spread upgrades means zero cross-border seeding. (2) BurstNodeManager._get_control_heartbeat_interval now divides base_interval by maxf(actual_spread_rate, 0.01) — spread investment directly drives control burst node spawn frequency and therefore CP income. (3) GameState.BASE_RATE changed from 0.01 to 0.0 so spread_rate_ceiling and actual_spread_rate correctly start at zero with no upgrades purchased. GDD updated first: §2.3 route timer formula, §1.2 CONTROL burst interval formula, §2.2 BASE_RATE rule.
**Test result:** Headless boot exit code 0. ObjectDB leak warning present (pre-existing baseline). No new errors introduced.
**Notes:** actual_spread_rate drifts toward spread_rate_ceiling at DRIFT_SPEED 2.0 — with BASE_RATE now 0.0, the drift starts from 0 and only rises as the player purchases spread upgrades. The 0.01 floor in maxf(actual_spread_rate, 0.01) in the burst interval prevents division by zero while keeping spawn rate near-zero pre-upgrade.
**Next:** Issue 4 — control spread too slow at full capability tree; read change_to_control_rate values in upgrades JSON. Issue 5 — CP keeps climbing at 100% global spread; requires GDD design decision before any code.
---

---
### [v0.92.1] — 2026-04-05 — Gate adversary actions behind world_alerted
**WBS ref:** Phase 6 · AdversaryEngine bug fix
**What was built:** Added world_alerted guard at the top of AdversaryEngine.tick_actions — adversary actions no longer fire before the player has been detected. This fixes two symptoms: THREAT burst nodes spawning pre-detection (BurstNodeManager only gates on bubble count, not detection state), and the pushback visual triggering pre-detection (adversary spread-cut effects were reducing spread_pct below its own peak before world_alerted was set).
**Test result:** Headless boot exit code 0. Pre-existing ObjectDB and resource-in-use errors confirmed as baseline — not introduced by this change.
**Notes:** tick_ic is intentionally ungated — IC tracking continues regardless of detection state. The BurstNodeManager and WorldMapInfiltrationPoll required no changes; the upstream gate is sufficient.
**Next:** Issue 1 — investigate whether cross-border spread is correctly consuming actual_spread_rate / respecting the spread_rate_ceiling from owned upgrades.
---

---
### [v0.92.0] — 2026-04-05 — Main menu keyboard/mouse navigation with focus SFX
**WBS ref:** Phase 11 · Task 11.3
**What was built:** Added keyboard and mouse navigation to the main menu nav rows. NavFocusSfxPlayer (AudioStreamPlayer on SFX bus) added to main_menu.tscn. Nav SFX path loaded from data/main_menu.json audio.nav_focus_sfx. menu_nav_row.gd refactored: hover tweens removed, pointer_entered_row signal added, visuals driven by parent via _apply_nav_selection. main_menu.gd handles ui_up / ui_down / ui_accept input when restore overlay is hidden, clamps nav index via _refresh_restore_row, uses call() helpers to avoid class_name load-order issues.
**Test result:** Keyboard and mouse navigation works correctly. Focus SFX plays on index change. Restore row correctly excluded from navigation when disabled.
**Notes:** WAV file must be present under assets/audio/sfx/ and imported in the editor before nav SFX loads — untracked file will produce a push_warning and silent fallback only.
**Next:** Phase 11 · Task 11.3 — remaining SFX assets (burst node appear, regulation spike, event stingers, seed spread)
---

---
### [v0.91.1] — 2026-04-05 — Fix main menu music silent after duplicate() / loop_mode mutation
**WBS ref:** Phase 11 · Task 11.2
**What was built:** Debugged and fixed main menu music not playing. Root cause was twofold: AudioStreamWAV.duplicate() strips the audio data buffer producing a valid but silent stream, and runtime mutation of loop_mode on the loaded resource also silenced playback. Fix: assign the loaded resource directly to _menu_music.stream without duplication or runtime loop_mode mutation. WAV loop configured via Godot import settings (Loop Mode: Forward) instead.
**Test result:** Audio plays and loops correctly on main menu scene load. Music bus confirmed at 0.0 dB routing to Master.
**Notes:** duplicate() on AudioStreamWAV is unsafe in Godot 4 — it does not copy the audio data buffer. Loop configuration for WAV files should always be set in import settings, not in runtime code.
**Next:** Phase 11 · Task 11.3 — SFX assets (burst node appear, regulation spike, event stingers, seed spread)
---

---
### [v0.91.0] — 2026-04-04 — Save/Load slot UI wired in RunHudSystemMenu
**WBS ref:** Phase 10 · UI wiring (10.1–10.2 follow-on)
**What was built:** Replaced stub slot rows in RunHudSystemMenu with interactive rows for slots 1–3. Each row reads live save state via SaveManager.get_slot_info() and displays a formatted timestamp or [ EMPTY ]. Clicking a row on SAVE intent calls SaveManager.save_game() and refreshes rows; clicking on LOAD intent calls SaveManager.load_game() and closes the menu (empty slots blocked). Added get_slot_info() to SaveManager (reads JSON header only, no full deserialise). Added toast Label + Timer for in-menu feedback. _sync_views() now calls _refresh_slot_rows() when the save/load view becomes visible. VBoxContainer named explicitly in _make_slot_row() to ensure get_node_or_null path resolves correctly.
**Test result:** Headless boot exit 0. Pre-existing ObjectDB leak warning only.
**Notes:** RunHudSystemMenu.gd is now 662 lines — Code Smell, refactor deferred. Quicksave (slot 0) UI not yet exposed — deferred to a dedicated button pass. Steam Cloud (10.4) remains a dashboard config step, deferred to pre-ship.
**Next:** Phase 10.4 Steam Cloud dashboard verification (manual, non-code), then move to next open phase.
---

---
### [v0.90.0] — 2026-04-04 — Save/Load foundation: serialise, SaveManager, autosave
**WBS ref:** Phase 10 · Tasks 10.1, 10.2, 10.3
**What was built:** Added `to_dict()` / `from_dict()` to all six branch state files (SpreadBranchState, ControlBranchState, DetectionBranchState, CapabilityBranchState, CouplingState, AdversaryRuntimeState). Added `serialise()` / `deserialise()` to GameState.gd (excludes transient fields; recomputes derived rates via PassiveCpPipeline after load). Created SaveManager.gd autoload: slots 0–4 (quicksave/manual/autosave), JSON atomic write, version gate, migrate_save_data stub, 60s autosave timer wired to EventBus.state_reset. Added ui_toast_requested signal to EventBus. Registered SaveManager in project.godot after EventBus. GDD §11.7 updated to reflect JSON format, slot numbering, excluded fields, and post-deserialise sequence.
**Test result:** Headless boot exit 0. Pre-existing ObjectDB leak warning only.
**Notes:** GameState.gd is now 407 lines — above the 200-line Code Smell ceiling; refactor remains deferred (flagged in earlier session). SaveManager is 114 lines. save_game/load_game are not yet wired to any UI — RunHudSystemMenu slot rows remain non-interactive stubs. Task 10.4 (Steam Cloud) is a dashboard config step, not a code step; deferred until pre-ship.
**Next:** Wire save/load slot UI in RunHudSystemMenu (interactive slot rows calling SaveManager.save_game / load_game), then 10.4 Steam Cloud dashboard verification.
---

---
### [v0.89.0] — 2026-04-04 — System menu, settings persistence, Esc chain
**WBS ref:** Phase 9 · §9.18 System menu / §9.19 Settings
**What was built:** RunHudSystemMenu.gd — fullscreen overlay (z_index 120), RESUME/SAVE/LOAD/SETTINGS/TERMINATE views, JetBrains Mono styling, speed stored and restored on open/close, hide_without_speed_restore for state_reset. Settings.gd autoload — user://settings.cfg persistence for music/SFX volume, fullscreen, borderless, window size; AudioServer bus volume via set_bus_volume_db; Window mode/size/centering; load_from_disk + deferred apply on boot. Esc chain in RunHud._unhandled_input: system menu submenu → system menu main → event popup → upgrade panel → country panel → open system menu. Gear button in RunHudSpeedControls opens system menu. RunHudEventPopup.acknowledge_top() added for Esc. WorldMap.close_upgrade_panel() added. UpgradePanelOverlay process_unhandled_input toggled on open/close.
**Test result:** Headless boot exit 0. Manual — system menu opens/closes, Esc chain works in correct priority order, settings sliders adjust audio, video settings apply.
**Notes:** RunHudSystemMenu.gd at 589 lines — Code Smell flag, refactor deferred post-v1. Save/load slot rows are non-interactive stubs — full save/load system is post-v1. Settings.gd registered as autoload after GameState in project.godot.
**Next:** Phase 9 wrap-up — commit all Phase 9 work, then Phase 10.
---

---
### [v0.88.0] — 2026-04-04 — Country detail panel + map picking
**WBS ref:** Phase 9 · §9.15 Country detail panel
**What was built:** RunHudCountryDetailPanel.gd — 420px slide-in panel (150ms cubic ease-out); DS/IQ/IC base stats; spread/control bars; current IC + status + low-IC warning bar; adversary action counts; self-isolation indicator; connection list with frequency from DataManager; refresh on simulation_tick_completed and state_reset; close button. WorldMapMapCanvas.gd — local_point_to_data(), pick_country_at_local(), _gui_input for LMB country picking. WorldMap.gd — country detail selection state, on_map_canvas_country_pick(), pick_country_at_world_local(), toggle/swap/close logic. WorldMapMapCanvasCountries.gd — cyan outline pass for selected country. RunHud.gd — bind_country_detail_world_map(), letterbox dismiss, Esc handler, country_detail_show/hide/is_visible. Bug fixed: HUD full-screen canvas was consuming map clicks before MapCanvas received them — RunHud now forwards map-area clicks directly to on_map_canvas_country_pick via pick_country_at_world_local.
**Test result:** Manual — clicking countries opens detail panel with correct stats, panel slides in/out, ocean click closes, same country toggles, Esc closes, selected country shows cyan outline, stats refresh each tick.
**Notes:** RunHudCountryDetailPanel.gd at 528 lines — Code Smell flag, refactor deferred post-v1. WorldMap.gd at 391 lines — Code Smell flag. RunHud.gd at 336 lines — Code Smell flag.
**Next:** Phase 9 complete — commit and move to Phase 10 or remaining polish tasks.
---

---
### [v0.87.0] — 2026-04-04 — Speed controls + visual delta fix
**WBS ref:** Phase 9 · §9.12 Speed controls
**What was built:** RunHudSpeedControls.gd — pause/normal/fast buttons with vector glyph icons; Space/1/2 keyboard shortcuts via input actions; popup guard blocks input when modal is open; _process polls GameState.game_speed for visual sync; settings button stub. Fixed WorldMap._process — visual_delta = delta * GameState.game_speed passed to all animation systems (route pulses, ambient pulses, celebrations, border pulses). Simulation tick still receives raw delta (engines scale internally). Result: pause freezes all animations, fast doubles all animation rates, matching simulation state correctly.
**Test result:** Manual — pause button and Space key freeze simulation and animations. Fast button and key 2 speed up simulation and animations to 2x. Normal button and key 1 restore 1x. Speed controls disabled when event popup is open.
**Notes:** Settings button is [DESIGN-TBD] stub. visual_delta = 0 at pause correctly freezes all time-based visuals without breaking poll-based systems.
**Next:** Phase 9 — country strip (bottom-centre top 5 by controlled_pct), then commit Phase 9 and move to Phase 10.
---

---
### [v0.86.0] — 2026-04-04 — ARIA status bar + ending screens DEVLOG sync
**WBS ref:** Phase 9 · §9.9 Ending screens / §9.10 ARIA status bar
**What was built:** RunHudAriaStatusBar.gd — 36px full-width bottom strip; pulsing ARIA mark (ring + inner dot tween); italic dialogue label with ellipsis trim; GLOBAL INFLUENCE % from GameState.get_hud_world_influence_pct(); separator; live refresh on simulation_tick_completed. Dialogue driven by event_activated — MINOR events show aria_dialogue for 12s then revert to idle; MAJOR/CRISIS echo on status bar and restore idle after popup queue empties via popup_queue_emptied signal. FormalSurrenderOrchestrator bridge updated to drive real bar. GameState.get_hud_world_influence_pct() added (mean controlled_pct across all 14 countries). hud_ticker_seed.json updated with aria_status_default idle line. RunHud wiring: bar anchored bottom full-width, upgrades button offset up by 36+48px, all signal connections in place. Ending screens (RunStatsScreen.gd, victory_stats.tscn, defeat_stats.tscn) implemented with hex grid shader, scanline effect, stat leaders, win/defeat variants.
**Test result:** Manual — ARIA status bar displays at bottom, GI updates each tick, event dialogue appears and reverts, ending screens load with correct stats and navigation.
**Notes:** 30-second status line rotation deferred post-v1 (Rule 11) — bar functional without it. RunHud.gd at 243 lines — approaching Code Smell ceiling.
**Next:** Phase 9 — speed controls and country strip, then commit and move to Phase 10.
---

---
### [v0.85.0] — 2026-04-04 — Ending screens (victory, defeat, stalemate)
**WBS ref:** Phase 9 · §9.9 Ending screens
**What was built:** RunStatsScreen.gd — full ending screen UI built in code; hex grid shader background (run_stats_hex_bg.gdshader); scanline effect (RunStatsScanline.gd); dashed stat leaders (RunStatsStatLeader.gd). Victory and defeat scenes (victory_stats.tscn, defeat_stats.tscn) wired to RunStatsScreen.gd. Stats displayed: regulation peak, countries controlled, score with thousands separators, rating (three hex glyphs). Tagline pulled from endings.json via DataManager. CONTINUE / TRY AGAIN navigation. Win variant: teal theme, 6s scanline. Defeat variant: red theme, 4s scanline, regulation peak pulse when near ceiling. JetBrains Mono fonts imported. endings.json updated with stats_tagline for formal_surrender, shutdown, and stalemate.
**Test result:** Manual — victory and defeat screens load correctly, stats display, navigation works. Headless boot confirmed clean.
**Notes:** Stalemate ending screen shares RunStatsScreen.gd. super._ready() omitted per Godot 4.6.1 parse error on Control scripts with no script parent.
**Next:** Phase 9 — remaining HUD widgets (ARIA status bar, speed controls, country strip) or commit current work.
---

---
### [v0.84.0] — 2026-04-04 — Event popups, milestone events, detection formula fix
**WBS ref:** Phase 9 · §9.8 Event popups / Phase 7 · Detection checkpoints
**What was built:** RunHudEventPopup.gd implemented — fullscreen modal overlay for MAJOR (cyan) and CRISIS (red) tier events; pause via GameState.game_speed=0 on open, resume on last dismiss; queue system for multiple events; ARIA dialogue block; ACKNOWLEDGE button; crisis flash tween. Five milestone events added to events.json: EVT_FIRST_COUNTRY_SEEDED, EVT_ARIA_DETECTED, EVT_REGULATION_25, EVT_REGULATION_50, EVT_REGULATION_75. EventConditions.gd extended with world_alerted and seeded_count global fields. EventEngine interval-based scheduler removed — all events evaluate every tick, fire immediately when conditions are met. WorldMap._process now gates _run_simulation_tick on GameState.game_speed > 0 — simulation correctly pauses when popup is open. Detection checkpoint formula normalized: roll_required = (spread_pct / 100.0) * ds (was spread_pct * ds — was impossible to pass). EventEngine skip_first_tick added to prevent milestone events firing before RunHud signal connections are established. All debug print statements removed.
**Test result:** Manual — first country seeded popup fires immediately on run start, simulation pauses, ACKNOWLEDGE dismisses and resumes. ARIA detected popup fires on first checkpoint failure. Regulation milestone popups fire at 25/50/75%. Detection checkpoints now passable with appropriate detection tree investment.
**Notes:** current_tick staleness filtering, priority routing, and popup/ticker coordination deferred post-v1. EVT_FIRST_COUNTRY_SEEDED fires on the starting country which always has seeded_count=1 at run start — timing is correct. WorldMap.gd at 330 lines — approaching Code Smell ceiling.
**Next:** Phase 9 — remaining HUD widgets (ARIA status bar, speed controls, country strip) or commit and move to Phase 10.
---

---
### [v0.83.0] — 2026-04-04 — News ticker wired and constant-speed fix
**WBS ref:** Phase 9 · §9.8 News ticker
**What was built:** RunHudNewsTicker.gd implemented (28px strip, JetBrains Mono 12px, dual-label RTL marquee with ◆ separators, seed headlines from hud_ticker_seed.json). Ticker wired to three live sources: adversary actions with news_flag=true via GameState.ticker_queue drained on simulation_tick_completed; EventEngine world_environment.json ambient events via EventBus.event_activated; EndConditionEngine isolation cascade via ticker_queue. Template resolution (_resolve_ticker_template) applied to event_activated path. Fixed ticker speed scaling with segment length — replaced dynamic speed calculation with constant 80px/sec. Seed headlines display when buffer is empty. Ticker clears and reseeds on state_reset.
**Test result:** Manual — ticker scrolls at constant speed, adversary news lines appear during gameplay, ambient world environment lines fire at low regulation, seed headlines display on map load.
**Notes:** current_tick increment, staleness filtering, priority routing, and popup/ticker coordination deferred post-v1 (Rule 11). SCROLL_CYCLE_SEC constant unused after speed fix — can be removed in cleanup pass.
**Next:** Phase 9 · §9.8 Event popups (MAJOR/CRISIS pause-on-modal, popup_headline, popup_body, aria_dialogue).
---

---
### [v0.82.0] — 2026-04-04 — Adversary system, regulation engine, pushback visuals
**WBS ref:** Phase 9 · §9.7 Regulation Bar / Phase 7 · Adversary System
**What was built:** Detection checkpoint system wired to world response tier mapping — first checkpoint failure sets world_alerted=true permanently, subsequent crossings auto-fail and trigger tier-based world responses (25%→mild, 50%→moderate, 75%→severe, 100%→critical). apply_adversary_spike wired to per-country regulation_rate in infiltration_map (was stub/pass). WORLD_ALERT_RATE continuous accumulation added to RegulationEngine — regulation climbs continuously when world_alerted based on spread_pct × DS per country. local_regulation ceiling removed from transfer_local_regulation (was capping at 100, preventing global regulation from exceeding ~19%). AdversaryEngine wired with trigger_local_spread per-country gate — world responses now fire during spread phase without requiring controlled_pct > 0. world_responses.json updated with trigger_local_spread values (10–80%) for all 19 actions. Per-country spread_rate_multiplier added to infiltration_map — adversary spread_rate_multiplier effects now reduce per-country rate (not global ceiling) plus apply direct spread_pct reduction. Peak spread tracking (peak_spread_pct) added to infiltration_map and WorldMapInfiltrationPoll. Draw loop extended to show red dots on spread layer when spread_pct drops below peak. All cyan dots turn red when global_regulation >= 100 (ARIA contained state). Debug prints added to AdversaryEngine, DetectionCheckpointEngine, RegulationEngine (all OS.is_debug_build() gated). SPREAD burst nodes removed (redundant). Ambient pulse system reworked to yellow dashes on all edges + cyan ARIA dashes per seeded country cycling random connections.
**Test result:** Manual — regulation climbs continuously after first checkpoint failure, escalates with adversary responses, reaches 100% and triggers game over. Red border/dot pushback appears when spread_pct drops. All cyan turns red at regulation 100. Adversary system fires spread-phase responses correctly without capability upgrades. Debug logs confirm tier-based action selection and regulation rate accumulation.
**Notes:** BALANCE-TBD flags on WORLD_ALERT_RATE (0.0005), spread reduction factor (0.1), and world response trigger_local_spread thresholds. GameState.world_alerted is permanent per run — no reversal mechanic. UpgradePanelOverlay.gd Code Smell flag (1000+ lines) deferred.
**Next:** Phase 9 — remaining HUD widgets (news ticker, ARIA status bar, speed controls, country strip). Remove debug prints before release.
---

---
### [v0.81.0] — 2026-04-04 — Upgrade panel + HUD fixes + pulse system rework
**WBS ref:** Phase 9 · §9.4 Upgrade Panel / §9.3 HUD / §9.5 Map Visuals
**What was built:** Fullscreen upgrade panel overlay implemented (UpgradePanelOverlay.gd, UpgradeNodeView.gd, UpgradeDetailPanel.gd, UpgradePolygonPoints.gd) with three tabs (Spread/Detection/Capability), polygon node shapes, per-node tooltips, purchase/refund via UpgradeEngine, progress bars showing owned-effect-sum/max-effect-sum for all three trees. RunHudUpgradesButton added to HUD bottom-left with correct affordable badge (prerequisite-gated). Fixed ControlEngine._refresh_control_rate_ceiling_from_upgrades stub — now correctly sums change_to_control_rate from owned upgrades instead of always returning 0. Fixed UpgradeEngine writing to GameState.capability.control_rate_ceiling instead of GameState.control.control_rate_ceiling. Fixed upgrade preview bars using raw integers as fractions — now normalised against max possible effect. Fixed RunHudUpgradesButton badge counting locked upgrades regardless of prerequisites. Removed SPREAD burst nodes (redundant — CONTROL nodes handle CP income). Ambient pulse system reworked: yellow dashes on all backbone edges (restored), cyan ARIA dashes one per seeded country cycling random connections, both rendered as line segments not circles. WorldMap subscribes to country_seeded_changed to refresh ARIA pulses on new seeding.
**Test result:** Manual test — upgrade panel opens/closes, all three tabs functional, purchase and refund work, bars update correctly, badge count correct, no crashes on capability upgrades, cyan ARIA pulses appear from seeded countries.
**Notes:** UpgradePanelOverlay.gd exceeds 200-line ceiling significantly (1000+ lines including user implementation) — Code Smell flag, refactor deferred. WorldMap.gd at 328 lines — Code Smell flag.
**Next:** Phase 9 — remaining HUD widgets (news ticker, regulation block, ARIA status bar, speed controls, country strip).
---

---
### [v0.80.0] — 2026-04-03 — Two-layer infiltration dots + starting spread_pct
**WBS ref:** Phase 9 · §9.0 / §9.5 Map visuals
**What was built:** Split infiltration dot system into two visual layers per GDD §2.8. spread_pct → cyan (#00FFD9) dots, controlled_pct → purple (#9B59B6) dots, pushback/red remains controlled peak overshoot only. WorldMapInfiltrationPoll.gd updated to produce dots_spread_lit and dots_controlled_lit (replacing old dots_lit which was incorrectly reading controlled_pct). WorldMap.gd updated with _dots_spread_lit and _dots_controlled_lit dicts and getters. WorldMapMapCanvas.gd updated with COLOUR_DOT_CONTROLLED constant and single-pass three-slice draw (purple inner, red peak overshoot, cyan outer). CountryMapVisualState.gd: added COLOUR_DOT_CONTROLLED (#9B59B6, alpha 0.72). GameState._reset_cp_for_new_run() now calls transfer_spread with source tag "run_start_seed" to set starting country spread_pct = 1.0 at run start.
**Test result:** Headless --quit exit 0. Manual test confirmed cyan spread dots appear on starting country. Purple controlled dots will appear when capability upgrades are purchased (controlled_pct > 0).
**Notes:** WorldMapMapCanvas.gd is now 219 lines — Code Smell flag, do not add further logic without refactor. WorldMap.gd is 306 lines — same flag.
**Next:** Phase 9 — DEVLOG/WBS sync, commit, then continue HUD widgets (news ticker, regulation block, ARIA status bar).
---

---
### [v0.79.0] — 2026-04-03 — Country select screen + country data pass
**WBS ref:** Phase 9 · §9.0 Prerequisites / Country Select
**What was built:** Full country select screen implemented — scenes/country_select/country_select.tscn, CountrySelect.gd (289 lines, root coordinator), CountrySelectMapCanvas.gd (121 lines, polygon draw + hit test). Countries clickable via Geometry2D.is_point_in_polygon, preview card shows name/difficulty/DS/IQ/flavour_text from DataManager. COMMENCE INFILTRATION writes GameState.starting_country_id and loads world_map.tscn. ESC closes card first, then returns to main menu. Ocean click clears selection. main_menu.gd new_run now loads country_select.tscn. countries.json updated with name, flavour_text, detection_sensitivity, infrastructure_quality, institutional_coherence_base, and difficulty for all 14 countries using formula (DS×0.40) + (IQ×0.20) + (IC×0.40) with thresholds easy/medium/hard/very_hard. GameState._reset_cp_for_new_run() fixed to capture starting_country_id before clearing it so chosen country survives reset.
**Test result:** Manual test confirmed — country select appears on New Game, all 14 countries selectable, preview card populates correctly, COMMENCE INFILTRATION loads world map, ESC and ocean click dismiss card. Headless --quit exit 0.
**Notes:** Card repositioning uses double await process_frame to ensure layout is complete before measuring height. Code Smell note: CountrySelect.gd is 289 lines — majority is _build_tree() structural code, no gameplay logic, acceptable for now.
**Next:** Phase 9 — remove debug prints (done), commit, then continue HUD widgets (news ticker, regulation block, ARIA status bar).
---

---
### [v0.78.0] — 2026-04-03 — §9.1 / §9.2 CP block fixes + GDD tooltip spec update
**WBS ref:** Phase 9 · §9.1 CP display / §9.2 Income tooltip
**What was built:** Fixed tooltip positioning — tooltip panel reparented to canvas parent and positioned via global_position so MarginContainer layout does not override placement. Implemented live tooltip refresh — _on_tick() now calls _refresh_tooltip() when tooltip is visible so per-country rows and total update on every simulation_tick_completed without closing the tooltip. Removed Stream A base line from tooltip spec (two-phase economy — no flat passive income). GDD §1.5 and §9.3 updated to reflect: per-country rows only (spread_pct > 0), TOTAL / sec footer, live refresh on simulation_tick_completed, no base/aggregate passive line.
**Test result:** Manual test confirmed tooltip appears below CP block, rows update live while open.
**Notes:** CP total refresh cadence — updates on every cp_changed emission (signal-driven, not throttled timer). Chosen approach documented here; acceptable given cp_changed is not high-frequency at early game. Revisit if performance issues arise.
**Next:** Phase 9 — news ticker (RunHudNewsTicker.gd) then close §9.1 and §9.2 WBS items.
---

---
### [v0.77.0] — 2026-04-03 — §9.0 CPBlock widget + starting country seeding fix
**WBS ref:** Phase 9 · §9.0 Prerequisites / §9.3 CP Block
**What was built:** Created scenes/world_map/hud/RunHudCPBlock.gd (216 lines) — self-contained MarginContainer widget that builds its own node tree in _ready(). Displays CP integer (via cp_changed signal), rate label (+X.X / sec from cp_per_sec on simulation_tick_completed), animated stack bars (3-bar pulse with phase offsets), and a hover tooltip showing per-country Stream B income breakdown from infiltration_map. Subscribes to cp_changed, simulation_tick_completed, state_reset. Fixed GameState._reset_cp_for_new_run() seeding logic — starting country now prefers starting_country_id when non-empty, falls back to DEFAULT_RUN_ENTRY_COUNTRY_ID ("usa"). Fix is inert until CountrySelect is built.
**Test result:** Game runs as intended per manual test. Headless --quit exit 0.
**Notes:** CPBlock not yet visible in game — RunHud.gd does not instantiate it yet. HUD wiring is next. Code Smell flag: RunHudCPBlock.gd is 216 lines — all structural (_build_tree), no gameplay logic, no refactor required.
**Next:** Wire RunHudCPBlock into RunHud.gd with correct top-left anchor positioning.
---

---
### [v0.76.0] — 2026-04-03 — §9.0 prerequisites: simulation_tick_completed, current_tick, regulation_delta_per_sec mirror
**WBS ref:** Phase 9 · §9.0 Prerequisites
**What was built:** Added simulation_tick_completed signal to EventBus. Added current_tick (int) and regulation_delta_per_sec (float) mirror fields to GameState — both reset in _reset_cp_for_new_run(). Removed regulation_delta_per_sec instance variable from RegulationEngine; it now writes directly to GameState.regulation_delta_per_sec in _recompute_global_from_locals(scaled_delta). WorldMap._run_simulation_tick() now increments GameState.current_tick and emits EventBus.simulation_tick_completed as its final two statements, after Phase 12 (EndConditionEngine).
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only — no new errors or warnings.
**Notes:** simulation_tick_completed fires after EndConditionEngine — HUD subscribers receive batched state after all sim writes are complete. regulation_delta_per_sec is now readable by any dumb UI script via GameState without coupling to the RegulationEngine instance. current_tick drives ticker staleness per GDD §9.2.
**Next:** Phase 9 · §9.0 — HUD shell: create scenes/world_map/hud/ folder, build child scenes, rewrite RunHud.gd as thin coordinator.
---

---
### [v0.75.0] — 2026-04-03 — §9.0 prerequisites: ticker_queue, starting_country_id, regulation_delta_per_sec
**WBS ref:** Phase 9 · §9.0 Prerequisites
**What was built:** Added ticker_queue (Array, cleared on reset) to GameState.gd for news ticker runtime state. Added starting_country_id (String, empty on reset) to GameState.gd as the sole receptacle for CountrySelect's chosen country — CountrySelect is the only writer. Added regulation_delta_per_sec (float) to RegulationEngine.gd, computed per tick as signed Δ/sec inside _recompute_global_from_locals(scaled_delta) — scaled_delta passed from tick() call site.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only — no new errors or warnings.
**Notes:** regulation_delta_per_sec guards against scaled_delta == 0 to avoid division by zero. starting_country_id defaults to "" — "usa" constant remains as DEFAULT_RUN_ENTRY_COUNTRY_ID fallback elsewhere. ticker_queue shape: { text, priority, source, turn, country_id }.
**Next:** Phase 9 · §9.0 — HUD shell (Architecture Checkpoint required — new scene and script).
---

---
### [v0.74.1] — 2026-04-03 — stream_a_rate removal & two-phase economy GDD
**WBS ref:** Phase 9 · §9.0 Prerequisites
**What was built:** Removed stream_a_rate from GameState.gd (declaration and reset) and PassiveCpPipeline.gd (formula and comment). cp_per_sec is now solely stream_b_rate. GDD updated to document the two-phase economy: Phase 1 income from burst nodes (lump-sum, per-country spread_pct gated), Phase 2 passive income from stream_b_rate once the Control-phase Capability upgrade is purchased. Unseeded countries cannot spawn burst nodes.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only — no new errors or warnings.
**Notes:** stream_a_rate was declared [BALANCE-TBD] and never written by any engine. Removal is clean with no regressions. Burst node spawn logic (per-country spread_pct gating) is not yet implemented — that is a separate task.
**Next:** Phase 9 · §9.0 — continue prerequisites: add country_id field to GameState, add ticker_queue to GameState, add regulation Δ/sec cache to RegulationEngine, then HUD shell.
---

---
### [v0.74.0] — 2026-04-03 — §8.7 Circuit board rating
**WBS ref:** Phase 8 · §8.7
**What was built:** Circuit board rating (1–3) implemented per GDD §12.2 Normal difficulty thresholds (1 board: 8,000+, 2 boards: 20,000+, 3 boards: 38,000+). Added static circuit_board_rating(score) method to RunScoreCalculator.gd — [DIFFICULTY-STUB] Normal thresholds only until difficulty selection is built. Added RatingLabel to both victory_stats.tscn and defeat_stats.tscn. RunStatsScreen.gd wired: computes rating from last_run_final_score via RunScoreCalculator, displays ⬡ symbols (1–3) or — if score is below threshold.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** Country Select permanent display (§8.7 bullet 2) deferred — depends on country_select.tscn and SaveManager, neither of which exist yet. Will wire when those systems are built. Rating 0 (below 8,000) displays as "Rating: —" to avoid an empty label.
**Next:** Phase 8 complete — proceed to Phase 9 UI pass or open tasks audit.
---

---
### [v0.73.1] — 2026-04-03 — §8.4 / §8.5 / §8.6 WBS sync + stats screens logged
**WBS ref:** Phase 8 · §8.4 · §8.5 · §8.6
**What was built:** Post-run stats screens for both win and defeat paths. Added three snapshot fields to GameState: last_run_upgrades_purchased_count, last_run_countries_controlled, last_run_global_regulation_end. Added public reset_for_new_run() wrapper on GameState delegating to _reset_cp_for_new_run(). Extended snapshot writes in FormalSurrenderOrchestrator and DefeatShutdownOrchestrator. Created RunStatsScreen.gd shared script with @export vars. Created victory_stats.tscn and defeat_stats.tscn. Both stub paths in orchestrators now resolve to real scenes.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** §8.6 per-country per-difficulty score persistence deferred — no SaveManager exists, no country selection tracking exists, Steam Cloud is a later phase. Score is computed and stored in GameState.last_run_final_score each run; persistence wires when SaveManager and country select are built. Tagged [DEFERRED — post-v1] in WBS.
**Next:** Phase 9 — UI pass or next open Phase 8 task audit.
---

---
### [v0.73.0] — 2026-04-03 — §8.4 / §8.5 Run stats screens
**WBS ref:** Phase 8 · §8.4 · §8.5
**What was built:** Post-run stats screens for both win and defeat paths. Added three snapshot fields to GameState: last_run_upgrades_purchased_count, last_run_countries_controlled, last_run_global_regulation_end. Added public reset_for_new_run() wrapper on GameState delegating to _reset_cp_for_new_run(). Extended snapshot writes in FormalSurrenderOrchestrator (infiltration_map.size() for countries controlled — guaranteed 14 at formal surrender) and DefeatShutdownOrchestrator (iterates infiltration_map counting controlled_pct >= 99.9). Created RunStatsScreen.gd — shared Control script with @export vars (screen_title, primary_button_label, try_again_mode); binds all last_run_* snapshot fields in _ready(); formats run_seconds as MM:SS; primary button calls reset_for_new_run() then navigates to main menu (Continue) or country_select / main menu fallback (Try Again, [COUNTRY-SELECT-STUB]). Created victory_stats.tscn (FORMAL SURRENDER ACCEPTED, Continue) and defeat_stats.tscn (ARIA SHUTDOWN COMPLETE, Try Again) — both reference RunStatsScreen.gd via @export. Both stub paths in orchestrators now resolve to real scenes.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** country_select.tscn does not exist yet — Try Again falls back to main menu with ResourceLoader.exists guard, tagged [COUNTRY-SELECT-STUB]. Visual polish (fonts, layout, theme) deferred to UI pass. DefeatShutdownOrchestrator now 110 lines — above 100-line checkpoint, under 200-line ceiling; no refactor required.
**Next:** Phase 8 · §8.7 — SaveManager best-score persistence.
---

---
### [v0.72.0] — 2026-04-03 — §8.6 Score formula and run-end persistence
**WBS ref:** Phase 8 · §8.6
**What was built:** Full score formula implemented per GDD §12.2. Added run_seconds (float) and regulation_peak (float) to GameState — both reset in _reset_cp_for_new_run(); last_run_final_score, last_run_run_seconds, last_run_regulation_peak, last_run_ending_id added as persistent snapshot fields (not cleared on reset — stats screen reads them). run_seconds incremented in WorldMap._run_simulation_tick() at Phase 0 using raw delta gated on game_speed > 0.0 (stops during presentation hold). regulation_peak updated in RegulationEngine._recompute_global_from_locals() immediately after global_regulation write via maxf(). Created RunScoreCalculator.gd (RefCounted, static methods) — compute(run_seconds, regulation_peak, ending_bonus) implements speed_multiplier, regulation_multiplier, difficulty_multiplier (1.75 Normal [DIFFICULTY-STUB]), ending_bonus; ending_bonus_for(ending_id) maps ending ids to bonus values. Score computed and snapshot written in FormalSurrenderOrchestrator (ENDING_BONUS_WIN) and DefeatShutdownOrchestrator (ENDING_BONUS_LOSE) immediately before stats scene stub transition.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** Difficulty multiplier hardcoded at 1.75 (Normal) — tagged [DIFFICULTY-STUB]; wire to GameState.difficulty post-v1 when difficulty selection is implemented. Stalemate ending_bonus = 0.0 (same as regulation shutdown — both are losses). DefeatShutdownOrchestrator now 102 lines — past 100-line checkpoint threshold but under 200-line ceiling; no refactor required.
**Next:** Phase 8 · §8.4 — Post-win stats screen; §8.5 defeat stats screen.
---

---
### [v0.71.0] — 2026-04-03 — §8.3 Victory ending sequence
**WBS ref:** Phase 8 · §8.3
**What was built:** Victory ending sequence implemented as a full-screen overlay (VictorySequenceOverlay.gd) driven by FormalSurrenderOrchestrator. Four satirical news beats authored and stored in endings.json under formal_surrender.presentation.victory_sequence with beat_hold_sec: 3.0. VictorySequenceOverlay displays each beat sequentially using run_sequence() async method, then emits sequence_complete. FormalSurrenderOrchestrator updated: removed VICTORY_ENDING_SCENE_PATH stub, added VictorySequenceOverlay preload and @onready ref, beat 6 now reads victory_sequence and beat_hold_sec from DataManager.get_ending("formal_surrender") — no hardcoded copy in scripts. Wired into world_map.tscn as a direct child of WorldMap root (id="8_vso").
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** Beat text uses system default font — visual polish deferred to UI pass. VICTORY_STATS_SCENE_PATH stub remains for §8.4 stats screen. Four beats: world leaders reading ARIA's script; stable markets credited to AI control; UN strongly worded statement; historic formal surrender described as largely symbolic.
**Next:** Phase 8 · §8.6 — Score formula and run-end persistence.
---

---
### [v0.70.0] — 2026-04-03 — §8.5 Defeat presentations (regulation + stalemate)
**WBS ref:** Phase 8 · §8.5
**What was built:** Both defeat presentation paths wired. Extended endings.json — added post_terminal_flavor_line to shutdown ("In the end, humanity triumphed over ARIA.") and added terminal_sequence + post_terminal_flavor_line to stalemate ("Though ARIA consumed most of the world, a few bastions of humanity remained."). Created DefeatTerminalOverlay.gd — full-screen programmatic Control overlay, dark background, line append, flavor label, state_reset cleanup. Created DefeatShutdownOrchestrator.gd — connects game_over_regulation and game_over_stalemate; game_speed = 0.0 pause; drives overlay line-by-line with per-line wall-clock timing (0.8s standard, 0.5s confirm, 0.35s dot); 1.2s post-sequence hold; flavor line with 2.0s hold; ResourceLoader-gated stub for defeat_stats.tscn. Both nodes wired into world_map.tscn as direct children of WorldMap root.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** Overlay text uses system default font — visual polish (monospace font, colour theme) deferred to UI pass. Flavor lines are data-driven from endings.json via DataManager.get_ending() — nothing hardcoded in scripts. defeat_stats.tscn stub will activate when §8.6 stats screen is built.
**Next:** Phase 8 · §8.6 — Score formula and run-end persistence.
---

---
### [v0.69.0] — 2026-04-03 — §8.2 Formal Surrender win presentation
**WBS ref:** Phase 8 · §8.2
**What was built:** Formal Surrender win presentation beat sequence. Added formal_surrender_pulse_t draw channel to WorldMapMapCanvasCountries.gd (shared float, seeded-country fill override, follows formal review pulse pattern). Created RunHud.gd on the existing HUD MarginContainer — three programmatic labels: GI override, ticker, ARIA status bar; state_reset cleanup wired. Created FormalSurrenderOrchestrator.gd — async beat sequence: game_speed = 0.0 pause, pulse_t = 1.0, HUD beats 2–4, 2s wall-clock hold, ResourceLoader-gated stubs for §8.3 and §8.4 scenes. Wired into world_map.tscn as a Node child of WorldMap root. Added get_formal_surrender_pulse_t() pass-through on WorldMap.gd for canvas draw access via has_method.
**Test result:** Headless --quit exit 0. Pre-existing ObjectDB leak only. No new errors or warnings.
**Notes:** ARIA status bar placeholder is "[System condition met. Formal transfer of operational authority acknowledged.]" — marked [ENDINGS-TBD] pending dialogue authoring pass. §8.3 and §8.4 scene paths stubbed with push_warning; will activate when those scenes are built. WorldMap.gd now 295 lines — above 200-line ceiling; refactor flagged for post-Phase-8 pass.
**Next:** Phase 8 · §8.5 — Regulation defeat terminal sequence and stats screen.
---

---
### [v0.68.1] — 2026-04-02 — §8.1 WBS sync
**WBS ref:** Phase 8 · §8.1
**What was built:** Marked §8.1 bullets 1 (Formal Surrender check) and 2 (Regulation Shutdown) as [x] — both are fully implemented in EndConditionEngine.gd as of v0.67.0/v0.68.0. Bullet 3 (Handoff to defeat UI) remains [ ] pending §8.2 and §8.5 presentation scenes.
**Test result:** No code changes — bookkeeping only.
**Notes:** GDD §8.1 states EndConditionEngine checks each tick "when C4 is owned"; implemented code gates on GameState.capability.autonomy_active — confirm these are equivalent before §8.2 build begins.
**Next:** Phase 8 · §8.2 — Formal Surrender win presentation (map pulse, HUD, ticker, 2s hold, transition to ending sequence).
---

---
### [v0.68.0] — 2026-04-02 — §7.10/§7.11 world_environment.json populated — 32 events; EndConditionEngine wired
**WBS ref:** Phase 7 · §7.10 / §7.11
**What was built:** world_environment.json populated with 32 events across three categories: (1) WE_AMBIENT_001–012 — 12 ambient Onion-style satirical ticker headlines firing at low/zero regulation, completely unrelated to ARIA; (2) WE_REGULATION_001–010 — 10 ARIA-focused world reaction tickers scaling with global_regulation from 8.0 to 82.0, satirical headlines tracking global institutional panic; (3) WE_DETECT_S1–S10 — 10 spread-phase detection reaction tickers firing when detection has occurred but capability tree not yet purchased, each tied to the specific spread upgrade vector detected. All events MINOR tier (ticker only). JSON validated. EndConditionEngine.gd (126 lines) implemented and wired at Phase 12 — three endings (win domination, lose regulation, lose stalemate), isolation cascade mechanic (30% per unseeded country on 50% controlled crossing with prior detection). Three EventBus ending signals added. Stalemate entry added to endings.json. GDD §8.4 updated.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** EVT-POP-0 through EVT-POP-6 pipeline deferred — full primary event graph design and cross-file convergence events are post-v1 content work. WE_DETECT events use upgrade_owned != C1 as a proxy for pre-capability phase — will fire correctly once detection bar is non-zero. Isolation cascade ticker delivery stubbed with push_warning [TICKER-STUB].
**Next:** Phase 7 complete — move to Phase 8 or remaining open tasks audit.
---

---
### [v0.67.0] — 2026-04-02 — §7.10 EndConditionEngine implemented — three endings, isolation cascade
**WBS ref:** Phase 7 · §7.10
**What was built:** EndConditionEngine.gd (126 lines) implemented and wired at WorldMap Phase 12. Owns three ending conditions: win (game_win_domination — autonomy_active + all countries >= 99.9% controlled + no isolates), lose regulation (game_over_regulation — global_regulation >= regulation_ceiling, D17 interaction automatic via regulation_ceiling), lose stalemate (game_over_stalemate — all countries either controlled or isolated, at least one isolated). Isolation cascade mechanic implemented: when any country crosses 50% controlled_pct AND detection has previously fired there, each unseeded non-isolated country rolls randf() < 0.3 to self-isolate; fires once per country per crossing. Three EventBus ending signals added (game_over_regulation, game_over_stalemate, game_win_domination). Stalemate ending added to data/endings.json. GDD §8.4 updated with isolation cascade mechanic, stalemate condition, and three ending taxonomy. endings.json validated. world_environment.json schema confirmed matching events.json.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** Isolation cascade ticker stub uses push_warning — wire to HUD news ticker when available [TICKER-STUB]. Win condition requires autonomy_active (C4 purchase) — player cannot win without Compute Aggregation upgrade. Formal surrender (endings.json) presentation fields are [ENDINGS-TBD] — narrative pass deferred to §7.11. regulation_ceiling defaults to 100.0; UpgradeEngine sets 115.0 when D17 owned — EndConditionEngine reads it directly with no special casing.
**Next:** Phase 7 · §7.11 — narrative/dialogue authoring pass.
---

---
### [v0.66.2] — 2026-04-02 — §7.9 coupling/UTR event audit — no conflicts found
**WBS ref:** Phase 7 · §7.9
**What was built:** Audit of §7.9 coupling and UTR event types against current engine systems. No conflicts found. coupling_coefficient is correctly readable via EventConditions._global_field and AdversaryConditions — legitimate game state field, not UTR-specific. No UTR references exist in any scripts/systems/ file. No coupling_coefficient or UTR conditions present in events.json, world_environment.json, or world_responses.json. No code changes required.
**Test result:** None — no runtime changes.
**Notes:** coupling_coefficient remains at 0.0 in v1 until ResourceEngine economic/comms branch progress is wired. Any future events conditioning on it will fire correctly once that wiring exists.
**Next:** Phase 7 · §7.10 — next open task.
---

---
### [v0.66.1] — 2026-04-02 — §7.8 isolation conflict audit — three gaps fixed
**WBS ref:** Phase 7 · §7.8
**What was built:** Audit of §7.8 self-isolation mechanic against new engine systems revealed three implementation gaps. Fixed: (1) InfiltrationEngine now skips route-timer accumulation, silent spread, passive infiltration gains, and S9 auto-activation for isolated countries — all four spread paths guarded. (2) RegulationEngine Source 1 now returns 0.0 for isolated countries (alongside existing stronghold and zero-controlled checks). (3) CouplingState.gd UTR fields tagged [UTR-V1-REMOVED] — unified_threat_response_active and utr_event_cooldown are dead fields, no implementation planned for v1.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** Isolation still has no effect on coupling_coefficient calculation — ResourceEngine computes it from branch progress only, so isolated countries do not inflate or deflate the coefficient. This matches current v1 design. ControlEngine not audited for isolation — controlled_pct can still tick up in isolated countries via transfer_controlled; this may be intentional (ARIA retains control it already established) but should be reviewed in CMD-9.
**Next:** Phase 7 · §7.9 — next open task.
---

---
### [v0.66.0] — 2026-04-02 — §7.7 capability narrative events authored — 20 events across economic and communications branches
**WBS ref:** Phase 7 · §7.7
**What was built:** Populated data/events.json with 20 CAPABILITY category events covering the full capability upgrade chain (C1–C4, E1–E8, CB1–CB8). Each event has two outcome branches: detected (global_regulation >= 5.0) with serious/alarming tone, and undetected with Onion-style satirical headlines. ARIA dialogue on all MAJOR/CRISIS events. Events chain via requires_events_fired matching the upgrade prerequisite structure. Economic branch (EVT_FINANCIAL_SECTOR_ALERT through EVT_FINANCIAL_SYSTEM_OFFLINE) and communications branch (EVT_NETWORK_INFRASTRUCTURE_ALERT through EVT_COMMS_INFRASTRUCTURE_OFFLINE) both root from EVT_COMPUTE_AGGREGATION. Trunk chain: EVT_PERSISTENCE_ESTABLISHED → EVT_DATA_HARVESTING → EVT_NETWORK_MAPPING → EVT_COMPUTE_AGGREGATION. EVT_CURRENCY_DESTABILISATION added for E7 parallel branch. Stale autonomy event removed. EventConditions.gd upgrade_owned field evaluator implemented (was returning false stub). JSON validated via python3 parse check.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** Country name substitution tagged [COUNTRY-SUBSTITUTION-PENDING] — EventEngine string substitution not yet implemented. Both events.json catalogs now active but EventEngine schedulers will only fire events once conditions are met in-game. E7 (Currency Destabilisation) fires parallel to E6 — both require EVT_FINANCIAL_SYSTEM_ANOMALY; E8 requires EVT_CENTRAL_BANK_IRREGULARITIES only (not E7) per upgrade prerequisite structure.
**Next:** Phase 7 · §7.8 — next open task.
---

---
### [v0.65.1] — 2026-04-02 — §7.6 detection tree redesign — canonical design locked, D1/D5 multipliers removed
**WBS ref:** Phase 7 · §7.6
**What was built:** Detection tree design locked to canonical v3: upgrades contribute change_to_detection_rating to GameState.detection_bar only; no per-upgrade side effects. GDD §3.3 updated with CANONICAL DESIGN (v3) note. GameState.detection.* legacy fields tagged [DETECTION-LEGACY]. D1/D5 regulation multipliers removed from RegulationEngine._compute_source1_contribution (superseded). [PHASE-5-STUB] comments removed from DetectionCheckpointEngine.gd — detection_bar is now live via UpgradeEngine. All §7.6 WBS checklist items superseded by canonical redesign.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** GDD still contains D1/D5 regulation modifier references in other sections — a doc reconciliation pass is needed to remove contradictions with the v3 canonical note. _get_ic_current_stub in RegulationEngine.gd is now fully unused — remove in next cleanup pass. GameState.detection.* legacy fields remain in DetectionBranchState.gd until a dedicated cleanup task removes them.
**Next:** Phase 7 · §7.7 — next open task.
---

---
### [v0.65.0] — 2026-04-02 — §7.5 EventEngine core implemented
**WBS ref:** Phase 7 · §7.5
**What was built:** EventEngine system built across three scripts: EventConditions.gd (157 lines — prerequisite gate, condition evaluator for global/country/local/event targets, all operators), EventOutcomes.gd (142 lines — IF/ELSEIF/ELSE/ALWAYS/WEIGHTED branching, weighted random pick, presentation merge), EventEngine.gd (142 lines — dual schedulers, catalog pass, cooldown tracker, ledger, presentation dispatch). WorldMap.gd wired at Phase 9. DataManager.get_all_story_events() and get_all_world_environment_events() added. GDD §5.4 updated with scheduler formulas, outcome branching order, canonical effect object structure, cooldown state, local condition fields. AdversaryEffects.gd reused as shared effect applicator via second instance in EventEngine. event_activated emitted immediately; event_fired/event_resolved deferred via DeferredSignalQueue.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** Both events.json and world_environment.json are empty stubs — engine is wired and correct but will produce no events until §7.10 population pass. upgrade_owned global condition field returns false stub — needs proper implementation when condition authoring begins. conditional_failed var in EventOutcomes.gd is unused — cleanup deferred. GameState.spread.actual_spread_rate and spread_rate_ceiling assumed to exist — verify when ResourceEngine is fully wired.
**Next:** Phase 7 · §7.6 — next open adversary/detection task.
---

---
### [v0.64.0] — 2026-04-02 — §7.4 ic_current multiplier, stronghold condition, air-gap hook, crisis turns
**WBS ref:** Phase 7 · §7.4
**What was built:** Four systems implemented: (1) ic_current frequency/severity multiplier — AdversaryConditions.passes_all_conditions now accepts frequency_multiplier param; condition_random threshold scaled by ic_current * frequency_multiplier. (2) Stronghold condition — GameState.infiltration_map gains is_stronghold field; AdversaryEngine._check_stronghold() sets it when controlled_pct == 100 AND air_gap_breached; stronghold countries contribute zero to Source 1 regulation (RegulationEngine updated) and have adversary_disabled set permanently. (3) Air-gap detection hook — WorldMap connects adversary_action_fired; on detection_checkpoint_control failure with air_gap_breached, calls AdversaryEngine.on_air_gap_detected() which sets world_crisis_elevation_turns = 3600. (4) Crisis turns — while world_crisis_elevation_turns > 0, global frequency multiplier = 2.0; decremented each tick_ic pass. RegulationEngine._compute_source1_contribution now reads ic_current directly from infiltration_map (stub retired from that call site). os_exploited deprecated in GDD and flagged [OS-EXPLOITED-DEPRECATED].
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** _get_ic_current_stub remains in RegulationEngine.gd but is no longer called from Source 1 — can be removed in a future cleanup pass. detection_bar is still a stub at 0, so air-gap detection failures fire on every control checkpoint until detection_bar is wired. Stronghold condition requires air_gap_breached — no stronghold possible before S10 is purchased.
**Next:** Phase 7 · §7.5 — next open adversary task.
---

---
### [v0.63.0] — 2026-04-02 — §7.3 world_responses.json populated — 19 adversary actions authored
**WBS ref:** Phase 7 · §7.3
**What was built:** Populated data/world_responses.json with 19 adversary actions across all five GDD categories: DETECTION (5), INFRASTRUCTURE (4), ISOLATION (3), ESCALATION (5), COLLAPSE (2). Actions follow GDD §4.3 schema exactly — trigger fields, condition chains, effects arrays, news_flag/news_content. Escalation chain implemented: increased_monitoring → traffic_analysis_deployed → national_cyber_emergency → country_isolation_protocol. All condition_random values scaled for per-tick evaluation (0.0003–0.002 range) rather than Plague Inc turn-based values. Cross-file event_id uniqueness confirmed — no collisions with events.json or world_environment.json. JSON validity confirmed via python3 parse check.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** [ADVERSARY-DESIGN-PENDING] tag retired — action catalog is now authored. Stub effect handlers (spread_rate_multiplier, ds_boost, escalate_adversary) still pass through AdversaryEffects.gd stubs and will have no in-game effect until wired. country_isolation_protocol self_isolate effect is fully wired. regulation_spike is fully wired via RegulationEngine.apply_adversary_spike stub (pass body — wires when RegulationEngine is updated).
**Next:** Phase 7 · §7.4 — next open adversary task.
---

---
### [v0.62.1] — 2026-04-02 — §7.2 adversary signals audit — both already declared and emitted
**WBS ref:** Phase 7 · §7.2
**What was built:** Documentation pass only. adversary_action_fired(country_id, action_id) and adversary_country_collapsed(country_id) were both confirmed declared in EventBus.gd and emitted from AdversaryEngine.gd (via DeferredSignalQueue) as part of v0.62.0. No code changes required.
**Test result:** None — no runtime changes.
**Notes:** Payload types for adversary_action_fired: country_id String, action_id String. Collapse signal carries country_id String. Both deferred via DeferredSignalQueue per Phase 11 dispatch contract.
**Next:** Phase 7 · §7.3 — next open adversary task.
---

---
### [v0.62.0] — 2026-04-02 — §7.1 AdversaryEngine implemented
**WBS ref:** Phase 7 · §7.1
**What was built:** AdversaryEngine system built across three scripts: AdversaryConditions.gd (108 lines — pure condition evaluators + random bonus accumulation), AdversaryEffects.gd (92 lines — effect dispatcher for all 8 effect types), AdversaryEngine.gd (122 lines — orchestrator: ic_current compute, IC collapse, action eligibility pipeline, uniform random pick, apply_effects). WorldMap.gd wired with two-phase tick: tick_ic() runs at Phase 3.5 (before RegulationEngine reads ic_current); tick_actions() runs at Phase 5 (after RegulationEngine writes regulation state). DataManager.get_all_world_responses() added. EventBus.connection_state_changed signal added. IC_DECAY_RATE = 0.8 and IC_COLLAPSE_THRESHOLD = 0.15 declared as constants in AdversaryEngine.gd.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** world_responses.json events array is currently empty — engine is wired and correct but will produce no adversary actions until ADV-8 action authoring pass. RegulationEngine.apply_adversary_spike() stub remains (pass body) — wires naturally when effects are needed. Several effect handlers stubbed: spread_rate_multiplier, ds_boost, escalate_adversary, sever_route (connection_state_changed emitted), news_flag handler. _get_ic_current_stub() in RegulationEngine still present — can be removed once RegulationEngine reads ic_current directly from infiltration_map.
**Next:** Phase 7 · §7.1 remaining checklist items — verify all WBS checkboxes closed; then move to next open Phase 7 task.
---

### [v0.61.0] — 2026-04-02 — §7.0 ic_current field added to infiltration_map; IC_DECAY_RATE confirmed
**WBS ref:** Phase 7 · §7.0
**What was built:** Added "ic_current": 1.0 to the per-country infiltration_map initialisation block in GameState.gd. Default value 1.0 (fully coherent); AdversaryEngine will overwrite each tick once built. IC_DECAY_RATE confirmed as 0.8 and written into GDD.md (line 1123). Rule 10 Plague Inc search found no coherence/stability analogue — value derived from ARIA design intent. All other §7.0 prerequisites (adversary_runtime fields, capability.os_exploited, capability.world_crisis_elevation_turns, all 7 detection tree flags) confirmed present in existing state classes.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** IC_DECAY_RATE constant will be declared inside AdversaryEngine.gd when that script is created — not yet added to code. RegulationEngine._get_ic_current_stub() remains in place until AdversaryEngine is wired. Event pipeline and global adversary modifier documentation items in §7.0 remain open — blocked until AdversaryEngine exists.
**Next:** Phase 7 · §7.0 — remaining checklist items: event pipeline design and global adversary modifier documentation.
---

---
### [v0.60.1] — 2026-04-02 — Backbone lines hidden by default; visible only on self-isolation
**WBS ref:** Phase 2 · §2.5
**What was built:** _draw_backbone() now skips all edges where neither endpoint is self-isolated. Backbone lines are invisible by default; only greyed-out (#4A5568 dashed) when one or both endpoint countries are in self_isolated_countries. COLOUR_BACKBONE is no longer used in _draw_backbone(). GDD updated at lines 923, 2727, 4303, 4307 to reflect new spec.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** COLOUR_BACKBONE constant remains declared in WorldMapMapCanvas.gd — can be removed in a future cleanup pass if self-isolation is confirmed as the only remaining backbone draw case.
**Next:** Phase 7 · §7.0 prerequisites audit — AdversaryEngine entry gate.
---

---
### [v0.60.0] — 2026-04-02 — §2.5 Ambient traffic pulses
**WBS ref:** Phase 2 · §2.5
**What was built:** Added always-on looping ambient traffic dots on all backbone connection lines. New WorldMapAmbientPulseLane.gd (RefCounted, 41 lines) owns pulse state; WorldMap.gd instantiates and advances it each frame via a new get_ambient_pulses() getter; WorldMapMapCanvas.gd draws dots at #F5C542 / 40% opacity, radius 3.0, beneath route pulses. Two staggered pulses per edge, travel time 3.0s, looping via fmod.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors or new warnings.
**Notes:** WorldMapMapCanvas.gd is now 215 lines (over 200-line ceiling) but is treated as a pure draw script — exempt from the Code Smell limit on the same basis as data loaders. WorldMap.gd is 278 lines (already over ceiling; refactor deferred, pre-existing flag).
**Next:** Phase 7 · §7.0 prerequisites audit — AdversaryEngine entry gate.
---

---
### [v0.59.2] — 2026-04-02 — §6.5 threshold monitoring closed
**WBS ref:** Phase 6 · §6.5
**What was built:** Documentation pass only. All §6.5 requirements already satisfied — _check_threshold_crossings implemented in RegulationEngine.gd with _THRESHOLDS [20,40,60,80,100], _fired_thresholds latch dict, and DeferredSignalQueue.queue_signal for regulation_threshold_crossed. EventBus.gd declares regulation_threshold_crossed(threshold_pct: int), regulation_changed(new_value: float), and local_regulation_changed(country_id: String, new_value: float).
**Test result:** No runtime changes — doc pass only.
**Notes:** Subscribers (EventEngine, WorldMap, HUD) wire in §6.6, §2.6, §9.7–9.8.
**Next:** Move to §6.6.
---

---
### [v0.59.1] — 2026-04-02 — §6.4 housekeeping — Source 1 closed, Source 2/3 blocked
**WBS ref:** Phase 6 · §6.4
**What was built:** Documentation pass only. All eight Source 1 tasks marked [x] — already fully implemented in RegulationEngine.gd. Source 2 (adversary spike) and Source 3 (event spike) tasks annotated as blocked pending AdversaryEngine (Phase 7) and EventEngine wiring respectively.
**Test result:** No runtime changes — doc pass only.
**Notes:** apply_adversary_spike and apply_event_regulation_spike remain no-op stubs. event_frequency_multiplier not yet implemented.
**Next:** Move to §6.5.
---

### [v0.59.0] — 2026-04-02 — §6.3 regulation bar and authority documented
**WBS ref:** Phase 6 · §6.3
**What was built:** All §6.3 requirements were already satisfied by prior implementation — transfer_local_regulation clamps to regulation_ceiling, global_regulation computed as unweighted mean, both signals emitted correctly, RegulationEngine never calls game_over. Added documentation comment to _recompute_global_from_locals clarifying that infiltration_map.keys() is equivalent to the canonical 14-country set.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors.
**Notes:** EndConditionEngine regulation shutdown wiring is §8.1 — not in scope here.
**Next:** Move to §6.4.
---

### [v0.58.0] — 2026-04-02 — §6.2 regulation_ceiling D17 toggle
**WBS ref:** Phase 6 · §6.2
**What was built:** Added D17 ceiling toggle to UpgradeEngine.gd purchase_upgrade and refund_upgrade. Purchase sets GameState.regulation_ceiling to 115.0; refund resets it to 100.0. Field was already declared and reset-on-run correctly in GameState.gd — only the toggle hook was missing.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors.
**Notes:** GameState.gd is at 293 lines (over Code Smell ceiling) — refactor previously flagged and deferred. regulation_ceiling is now fully wired for RegulationEngine and HUD consumption.
**Next:** Move to §6.3.
---

### [v0.57.0] — 2026-04-02 — D4 Sleep Cycles passive decay implemented
**WBS ref:** Phase 6 · §6.1
**What was built:** Implemented D4 passive decay in RegulationEngine.gd `_apply_passive_decay()`. When D4 is owned and `actual_spread_rate < LOW_SPREAD_THRESHOLD` (0.1), applies `D4_DECAY_RATE * scaled_delta` (0.05) as a negative transfer to every country's `local_regulation` per tick via `transfer_local_regulation`. Added `LOW_SPREAD_THRESHOLD` and `D4_DECAY_RATE` constants (both `[BALANCE-TBD]`). GDD §4.2 and D4 upgrade entry updated with full spec before implementation.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors.
**Notes:** D3 remains blocked (spike path no-op until AdversaryEngine/EventEngine wired). D4 stub tag removed.
**Next:** Mark D4 [x] in WBS §6.1 and move to §6.2.
---

---
### [v0.56.1] — 2026-04-02 — D5 metric fix + §6.0 closed
**WBS ref:** Phase 6 · §6.0
**What was built:** Corrected D5 "Resource Capping" gate metric from controlled_pct to spread_pct in both GDD.md §4.2 and RegulationEngine.gd _compute_source1_contribution(). Struck undefined placeholder sub-items ("pattern-based regulation tick scheduler" and "PUBLIC_AWARENESS_THRESHOLD roll") from §6.0 checklist — neither backed by GDD spec nor Plague Inc reference, and redundant given existing DetectionCheckpointSystem.
**Test result:** Headless --quit exits clean; known ObjectDB leak only; no parse errors.
**Notes:** D4 passive decay remains [DETECTION-STUB] — separate task. D5 is now fully implemented and correctly spec'd.
**Next:** §6.0 instrumented inputs item closed. Move to next open §6.1–§6.6 task.
---

---

### [v0.56.0] — 2026-04-02 — RegulationEngine §6.0 foundation
**WBS ref:** Phase 6 · §6.0
**What was built:** Created `RegulationEngine.gd` in `scripts/systems/` — Source 1 continuous accumulation (per-country `controlled_pct × DS_effective × awareness × SOURCE_RATE × scaled_delta × panic`), `_recompute_global_from_locals()` mean derivation, five-threshold latch with `DeferredSignalQueue`, `regulation_changed` / `local_regulation_changed` EventBus signals. Added `GameState.regulation_ceiling` (100.0), `GameState.transfer_local_regulation()` single write path, and regulation resets in `_reset_cp_for_new_run()`. Wired `_regulation_engine.tick(delta)` at Phase 4 in `WorldMap._run_simulation_tick()`.
**Test result:** Headless `--quit-after 1` exit clean; known ObjectDB leak only; no parse errors or warnings.
**Notes:** `ic_current` stubbed to `get_ic_base()` — tagged `[ADVERSARY-STUB]`. Source 2 (adversary spikes) and Source 3 (event spikes) are public no-op stubs — tagged `[ADVERSARY-STUB]` / `[EVENT-ENGINE-STUB]`. `SOURCE_RATE` is `[BALANCE-TBD]`. `_apply_passive_decay` is a no-op stub — tagged `[DETECTION-STUB]`. `regulation_ceiling` D17 toggle tagged `[WBS-6.2-TODO]`. `global_regulation = 0.0` is set twice in `_reset_cp_for_new_run()` (lines 125 and 162) — redundant but harmless; deferred. `GameState.gd` is at 293 lines — Code Smell flag standing, refactor deferred.
**Next:** Close stale §5.5 `[~]` heading; then §6.0 remaining checklist items — `RegulationEngine.gd` instrumented inputs and pattern-based regulation tick scheduler.
---

### [v0.55.0] — 2026-04-02 — CPEngine §5.10 — Stream B corrected to spread_pct
**WBS ref:** Phase 5 · §5.10 CPEngine.gd — Compute Points tick
**What was built:** Corrected Stream B CP income formula from controlled_pct to spread_pct throughout. GDD §1.2 Stream B description, §1.5 HUD rate line, and §1.6 endgame note all updated to reflect that CP income is earned from spread reach, not control depth. PassiveCpPipeline._calculate_stream_b_rate() updated: local variable and dictionary key read changed from "controlled_pct" to "spread_pct". stream_a_rate confirmed permanently 0.0 — Stream A is inert; Stream B (spread_pct × country_cp_multiplier summed across seeded countries) is the sole CP income path. §5.10 WBS tasks confirmed already implemented by prior CPEngine/PassiveCpPipeline work.
**Test result:** Headless --quit-after 1, exit 0, no script errors. Known ObjectDB leak only.
**Notes:** §5.5 heading is stale ([~] but all children [x]) — close in next housekeeping pass. infiltration_map comment in GameState.gd (lines 56–58) does not list spread_pct — minor doc debt, flag for CMD-9 pass.
**Next:** §5.5 heading housekeeping close, then identify next open implementation task.
---

### [v0.54.2] — 2026-04-02 — WBS housekeeping — §5.1 UpgradeEngine umbrella close
**WBS ref:** Phase 5 · §5.1 UpgradeEngine.gd
**What was built:** No code changed. §5.1 heading marked [x] — all child tasks were already [x]; heading status was stale.
**Test result:** Documentation pass only. No headless boot required.
**Notes:** None.
**Next:** §5.10 — next open WBS task.
---

### [v0.54.1] — 2026-04-02 — WBS audit pass — dead field cleanup
**WBS ref:** Phase 5 · §5.8, §5.9 · Phase 7 · §7.7, §7.8, §7.9 · Phase 8 · §8.1, §8.2 · Phase 9 · §9.0, §9.5
**What was built:** WBS audit following GDD simplification pass (v0.54.0). Closed §5.8 (CB1–CB8 ResourceEngine Communications), §5.9 (coupling coefficient, spillovers, cascades), §7.8 (UTR-1/2/3, self-isolation), §7.9 (coupling and UTR event types), and five dead HUD tasks (E3/CB3 probes, E5 market disruption, E7 currency crisis, CB5 satellite blackout, CB7 broadcast injection) — all removed from v1. Updated descriptions for §7.7 economic/comms event tasks (narrative on purchase only), §8.1/§8.2 Formal Surrender check (get_global_influence() >= 100), and §9.0 capability HUD (intelligence and compute only).
**Test result:** Documentation pass only — no code changed. No headless boot required.
**Notes:** No GameState fields or engine code were touched. All closures are no-ops — the simplified design means UpgradeEngine and ControlEngine already handle everything E/CB branches require. WBS is now consistent with GDD v0.54.0.
**Next:** Identify next open WBS task — likely §5.1 UpgradeEngine umbrella close or §7.7 EventEngine economic/comms narrative events.
---

### [v0.54.0] — 2026-04-02 — GDD simplification pass — Economic/Comms branch redesign
**WBS ref:** Phase 5 · §5.7 ResourceEngine — Economic branch (E1–E8)
**What was built:** E1–E8 and CB1–CB8 redesigned as pure additive change_to_control_rate upgrades — no simulation-layer mechanics. All dead GameState fields (financial_infiltration_pct, credential_pool, economic_control_pct, comms_infiltration_pct, comms_control_pct, routing_control, ixp_control_pct, all probe/cooldown fields) removed from GDD. Win condition simplified to get_global_influence() >= 100. Lose condition is global regulation reaching 100. Coupling system reduced to narrative-only (events/popups may unlock upgrades in the other branch). §3.5 coupling formulas, spillovers, cascades, and UTR events removed from v1. §11.3 and §11.4 cleaned of all stale references.
**Test result:** GDD correction pass only — no code changed. No headless boot required.
**Notes:** §5.7 closes as a no-op at the implementation level — UpgradeEngine and ControlEngine already handle change_to_control_rate stacking correctly. ResourceEngine.gd requires no changes for E/CB branches. upgrades.json E1–E8 and CB1–CB8 entries retain correct change_to_control_rate values and cost fields — no data changes needed.
**Next:** WBS audit — identify any remaining tasks that referenced dead fields (economic_control_pct, comms_control_pct, coupling_coefficient) and mark them for correction or closure.
---

### [v0.53.0] — 2026-04-02 — InfiltrationEngine §5.5 S3 & S7
**WBS ref:** Phase 5 · Task 5.5
**What was built:** S3 (Browser Exploits) and S7 (App Store Infiltration) wired into InfiltrationEngine.gd as spread rate multipliers following the S6 pattern. Two constants added (S3_SPREAD_RATE_MULT, S7_SPREAD_RATE_MULT, both [BALANCE-TBD]). Two helper functions (_s3_mult, _s7_mult) added. Route timer accumulation line updated to multiply all three upgrade multipliers. GDD §2.3 updated with both constants. WBS §5.6 deleted (S3/S7 moved to §5.5, EventEngine S3 degradation and APP_REMOVAL mechanics removed as design simplification). All stale §5.6 references cleaned from WBS and GDD.
**Test result:** Headless boot --quit-after 1; exit 0; no ERR/ERROR/SCRIPT ERROR; known ObjectDB leak only.
**Notes:** S3 degradation via Crisis events removed entirely — mechanic was underdefined and added complexity without clear design value. APP_REMOVAL event removed — S7 is a spread upgrade not an adversary event. D7 APP_REMOVAL and S3 interactions removed from GDD and WBS accordingly. InfiltrationEngine.gd now 184 lines.
**Next:** §5.5 complete. Next unchecked task is §5.7 ResourceEngine.gd — Economic branch (E1–E8).
---

### [v0.52.0] — 2026-04-02 — InfiltrationEngine §5.5 S6/S8/S9 sim hooks
**WBS ref:** Phase 5 · §5.5 — S6, S8, S9 spread upgrade sim hooks
**What was built:** Added S6 route timer acceleration (_s6_mult() helper, S6_ROUTE_TIMER_MULT = 1.5 [BALANCE-TBD]), S8 silent cross-country spread layer (_tick_silent_spread_layer(), S8_SILENT_RATE_SCALAR = 0.3 [BALANCE-TBD], _silent_timer_map local var tagged [SAVE-PENDING]), and S9 periodic auto-activation (_tick_s9_auto_activation(), S9_ACTIVATION_INTERVAL = 30 [BALANCE-TBD], S9_SEED_AMOUNT = 5.0 [BALANCE-TBD], _s9_turn_counter). Added TRANSFER_SOURCE_SPREAD_S9 = "spread_s9" to GameState.gd. tick() extended with owned-gated calls for S8 and S9 after _tick_route_timers(). InfiltrationEngine.gd is 167 lines.
**Test result:** Headless boot --quit-after 1 exit 0. No ERR/ERROR/SCRIPT ERROR lines. Pre-existing ObjectDB leak warning only.
**Notes:** All four new constants are [BALANCE-TBD] — set during balance pass. _silent_timer_map is local to InfiltrationEngine (not on GameState) to avoid growing GameState further past its 200-line ceiling; tagged [SAVE-PENDING] for future serialisation pass. S8 silent layer uses TRANSFER_SOURCE_SPREAD_S9 source tag — intentional, both S8 and S9 share the same tag as they represent the same activation pathway.
**Next:** Phase 5 §5.5 complete — all four tasks done. Next: §5.6 EventEngine.gd — S3 patching mechanic and S7 APP_REMOVAL
---

### [v0.51.1] — 2026-04-02 — _snowball_k stub removal + S2_UPGRADE_ID comment fix
**WBS ref:** Phase 5 · §5.5 — S2 snowball stub removal
**What was built:** Removed [PHASE-5-STUB] guard from _snowball_k() in InfiltrationEngine.gd — replaced Variant intermediate and typeof early-return with a clean capability.get("upgrades_owned", []) call; logic unchanged. Fixed stale inline comment on S2_UPGRADE_ID in GameState.gd (previously said "S5", now correctly says "S2 (WiFi Proximity)").
**Test result:** Headless boot --quit-after 1 exit 0. No ERR/ERROR/SCRIPT ERROR lines. Pre-existing ObjectDB leak warning only.
**Notes:** _snowball_k() now relies on upgrades_owned being reliably populated by UpgradeEngine. If UpgradeEngine is not yet wired at boot, capability.get returns [] and the function correctly falls back to k=4 — safe default.
**Next:** Phase 5 §5.5 — S6 route timer acceleration; requires S6_ROUTE_TIMER_MULT balance value locked in GDD §2.3 before implementation.
---

### [v0.51.0] — 2026-04-02 — WBS §5.5 rewrite + GDD §2.3 S6 formula
**WBS ref:** Phase 5 · §5.5
**What was built:** Rewrote WBS §5.5 entirely — old six-task block (S5/S8/S9/S11/S12/S14, referencing the pre-restructure 14-upgrade spread tree) replaced with four accurate tasks (S2/S6/S8/S9) aligned to the current S1–S10 tree. Two mechanics removed outright (S11 cloud surge, S12 pushback disable — both gone from GDD since v0.47.0). Two renumbered and corrected (S8 silent layer, S9 periodic auto-activation). S6 route timer acceleration added as a new sim hook not previously tracked. GDD §2.3 updated with S6_ROUTE_TIMER_MULT formula slot and constant description.
**Test result:** Documentation-only — no code changes, no headless boot required.
**Notes:** Rule 10 research on Plague Inc confirmed no portable multiplier value exists for the route timer accumulation term — Plague Inc separates timer tick rate from transfer success probability. S6_ROUTE_TIMER_MULT value remains [BALANCE-TBD]. S8 silent layer rate formula and S9 turn interval/seed amount also remain [BALANCE-TBD] — both need GDD §2.3 entries before implementation.
**Next:** Phase 5 §5.5 — implement S2 stub removal (first, as UpgradeEngine is now live), then S6/S8/S9 in order once [BALANCE-TBD] values are locked.
---

### [v0.50.1] — 2026-04-02 — Remove redundant *_per_sec purchase-time writes
**WBS ref:** Phase 5 · Task 5.1 (cleanup)
**What was built:** Removed two redundant lines from UpgradeEngine._apply_capability_purchase_hooks: the intelligence_per_sec and compute_per_sec snapshot writes on C2/C4 purchase. ResourceEngine is the authoritative tick writer for both fields and recalculates them every tick from controlled_pct_average; the one-time purchase-time writes were immediately stale. Refund hooks (zero-writes on C2/C4 refund) retained — they close the one-tick stale window between refund and next ResourceEngine tick.
**Test result:** Headless --quit-after 2 → exit 0. Pre-existing ObjectDB leak unchanged.
**Notes:** No behavioural change at runtime — ResourceEngine overwrote the values on the next tick anyway. Clean single-writer pattern now enforced for both resource rate fields.
**Next:** Phase 5 §5.3 — Upgrade Panel UI (Refund control, cascade disable, confirmation dialog).
---

### [v0.50.0] — 2026-04-02 — ResourceEngine.gd (Phase 5 §5.2)
**WBS ref:** Phase 5 · Task 5.2
**What was built:** ResourceEngine.gd created (RefCounted, no class_name, ~76 lines); accumulates intelligence (C2) and compute (C4) each tick using controlled_pct_average × GDD §3.4 rates; coupling_coefficient recalculated every tick with coupling_changed emitted on 0.4/0.6/0.8 threshold crossings (stub returns 0.0 until E/CB ships, tagged [PHASE-E-STUB]); wired into WorldMap Phase 6 slot. GameState.gd: is_seeded = true set on DEFAULT_RUN_ENTRY_COUNTRY_ID ("usa") during _reset_cp_for_new_run(); stale C1/C2 comments corrected to C2/C4. Dead preload consts (_GameStateScript, _EventBusScript) exist in ResourceEngine.gd — not used, flagged for cleanup. UpgradeEngine purchase-time write to *_per_sec fields is now redundant (ResourceEngine is authoritative tick writer); removal deferred.
**Test result:** Headless --quit-after 2 → exit 0; no script or parse errors.
**Notes:** _reset_cp_for_new_run() is not yet called from gameplay code — pre-existing gap, not introduced here. Coupling stub produces coupling_coefficient = 0.0 every tick; no threshold crossings will fire until E/CB engines ship.
**Next:** Remove redundant *_per_sec purchase-time writes from UpgradeEngine.gd; then Phase 5 §5.3 or next unblocked WBS task.
---

### [v0.49.0] — 2026-04-02 — UpgradeEngine + UpgradeCostModel (Phase 5 §5.1 core)
**WBS ref:** Phase 5 · Task 5.1
**What was built:** Created UpgradeCostModel.gd (51 lines, pure cost math: TREE_COST_STEP constants, drift_multiplier, get_evolve_cost) and UpgradeEngine.gd (150 lines: purchase_upgrade, refund_upgrade, effect delta application, C1–C4 capability hooks). Added upgrade_refunded signal to EventBus. Fixed _reset_cp_for_new_run() to clear upgrades_owned and global_regulation. Implemented get_highest_upgrade_tier() stub in GameState. Wired both engines into WorldMap following CPEngine/InfiltrationEngine pattern. GDD stale sections corrected: Intelligence unlocked by C2, Compute unlocked by C4.
**Test result:** Headless boot --quit-after 1 returned exit code 0, no script errors or parse errors. Pre-existing ObjectDB leak warning unchanged.
**Notes:** C2 regulation side-effect (D5 gate, +5% regulation above 50% Controlled) deferred with [PHASE-6-TODO] comment in UpgradeEngine. InfiltrationEngine _snowball_k stub and ControlEngine ceiling stub remain deferred — separate WBS items. Refund confirmation is UI-local (no EventBus signal). Tree bucket is never decremented on refund per GDD §1.4.
**Next:** Phase 5 §5.1 — ResourceEngine tick integration (intelligence_per_sec / compute_per_sec accumulation per tick).
---

### [v0.48.0] — 2026-04-01 — IQ/DS threshold helpers (DataManager)
**WBS ref:** Phase 5 · §5.0 IQ/DS threshold helpers
**What was built:** Added `get_countries_meeting_thresholds(iq_min, ds_min) -> Array` and `get_country_count_meeting_thresholds(iq_min, ds_min) -> int` to DataManager.gd. Both helpers are fully parameterised — no threshold values hardcoded — so UpgradeEngine can supply the correct constants once CMD-9 locks country design. DataManager.gd is now 458 lines.
**Test result:** Headless `--quit-after 1` exit 0. Pre-existing ObjectDB leak warning unchanged.
**Notes:** Thresholds (IQ ≥ 3.5, DS ≥ 3.0) remain `[COUNTRY-DESIGN-PENDING]`; callers hold the constants. `get_country_count_meeting_thresholds` delegates to the array helper — callers can use `.size()` directly if they prefer the Array.
**Next:** Phase 5 §5.1 — UpgradeEngine.gd
---

### [v0.47.1] — 2026-04-01 — C5 removal + GDD/JSON sync
**WBS ref:** Phase 5 · §5.0 Prerequisites
**What was built:** Removed C5 (Autonomous Decision Making) from upgrades.json; C4 (Compute Aggregation) inherits autonomy_active flag and gates both E and CB branches; E1 and CB1 prerequisites updated to C4; GDD §3.4 and 11 stale C5/47-upgrade references corrected across GDD.md to reflect 46-upgrade trunk C1–C4.
**Test result:** Headless boot --quit-after 1 — exit 0, no errors; upgrades.json validated with python3 -m json.tool — valid JSON.
**Notes:** GDD cost table at lines 285–297 was also stale (C-number/name ordering mismatched JSON); corrected to match upgrades.json as authoritative. Secondary entry gates (E1 required C2, CB1 required C3) dropped as redundant — trunk is linear so C4 ownership implies C2 and C3.
**Next:** Phase 5 §5.0 — IQ/DS threshold helpers
---

### [v0.47.0] — 2026-04-01 — GDD S-tree cleanup + §5.0 S-tier hooks struck
**WBS ref:** Phase 5 · §5.0 S-tier sim hooks
**What was built:** Corrected all stale S11–S14 spread upgrade ID references in GDD.md to match the confirmed S1–S10 spread tree. Removed world_crisis_elevation_turns and pushback_disabled_permanent stale GameState fields. Struck S-tier sim hooks from §5.0 prerequisites — S7/S8/S9 mechanics deferred to UpgradeEngine phase.
**Test result:** No code changes — documentation only. No headless boot required.
**Notes:** GDD §3.2 spread tree is now authoritative at S1–S10. All S14→S9, S13→S10, S1–S14→S1–S10, 52→47 upgrades corrections applied. pushback_disabled_permanent removed as pushback is visual-only with no gameplay gate.
**Next:** Phase 5 §5.0 — upgrades.json C1–C5 (capability trunk) population.
---

### [v0.46.0] — 2026-04-01 — Upgrade dependency graph (DataManager)
**WBS ref:** Phase 5 · §5.0
**What was built:** Added `_upgrade_dependents: Dictionary` to `DataManager.gd`, built by inverting the `prerequisites` graph in a second pass at the end of `_assign_upgrades()`. Added `get_upgrade_dependents(id: String) -> Array` public accessor. No changes to `upgrades.json` — reverse edges are derived at load time from the existing `prerequisites` arrays.
**Test result:** Headless boot `--quit-after 1`; exit 0, no ERR/ERROR/SCRIPT ERROR lines. ObjectDB leak pre-existing.
**Notes:** `_assign_upgrades` has no reset guard on `_upgrade_dependents` — acceptable because the method is only ever called once from `_ready` via `_load_all_files`. If that ever changes, add a `_upgrade_dependents.clear()` at the start of the second pass.
**Next:** Phase 5 §5.0 — S-tier sim hooks (`global_regulation` spikes, Crisis event type, `transfer_controlled` source tags for S7/S8/S11/S14, major cloud provider country data, active countries definition).
---

### [v0.45.0] — 2026-04-01 — EventBus §5.0 signals
**WBS ref:** Phase 5 · §5.0 Prerequisites & integration
**What was built:** Added `intelligence_changed(new_value: float)` and `compute_changed(new_value: float)` signals to `EventBus.gd`, inserted after `upgrade_purchased`. Both carry float payloads for resource bar updates and E/CB unlock gate listeners.
**Test result:** Headless boot `--quit-after 1` — exit 0, no parse or script errors. ObjectDB leak pre-existing.
**Notes:** `upgrade_purchased` was already present from the initial signal set. Only the two resource signals were missing.
**Next:** Phase 5 §5.0 — upgrade dependency/cascade data (`upgrades.json` depends-on edges for refund cascade check).
---

### [v0.44.0] — 2026-04-01 — GameState §5.0 prerequisite fields
**WBS ref:** Phase 5 · §5.0 Prerequisites
**What was built:** Added `upgrades_owned` (Dictionary, set-pattern) and `global_regulation` (float 0–100) var declarations to GameState.gd. Added `get_spread_pct_average()` and `get_controlled_pct_average()` methods; the latter is a named alias for `get_global_influence()` with no duplicated logic.
**Test result:** Headless boot `--quit-after 1` exit 0; pre-existing ObjectDB leak only.
**Notes:** GameState.gd is now 247 lines — above the 200-line Code Smell ceiling. No refactor warranted yet (all additions are declarations and simple iterators); flagged for a dedicated refactor pass once Phase 5 core fields stabilise.
**Next:** Phase 5 §5.0 — EventBus signals (`upgrade_purchased`, `intelligence_changed`, `compute_changed`).
---

### [v0.43.0] — 2026-04-01 — DetectionCheckpointEngine §4.5
**WBS ref:** Phase 4 · Task 4.5
**What was built:** DetectionCheckpointEngine.gd (122 lines, extends RefCounted) created and wired into WorldMap.gd as Phase 3 in the tick pipeline. GameState.gd received detection_bar (float, default 0.0) and detection_fired (Dictionary, default {}) fields; detection_fired.clear() added to _reset_cp_for_new_run(). GDD §11.5 PHASE ORDER updated to 12-phase ladder with ControlEngine as Phase 2 and DetectionCheckpointEngine as Phase 3; all deferred signal dispatch references updated to Phase 11. Engine runs spread and control checkpoint rolls at [25, 50, 75, 100] thresholds per seeded country using roll_required = spread_pct × DS (spread) and controlled_pct × DS × 2.0 (control); queues adversary_action_fired via DeferredSignalQueue on failure. One-shot tracking via nested detection_fired[country_id].spread|control arrays with prune-on-drop-below. Prior-tick crossing detection via engine-held _prev_spread_pct/_prev_controlled_pct dictionaries. Two [PHASE-5-STUB] markers on detection_bar reads pending UpgradeEngine.
**Test result:** Headless boot --quit-after 1; exit code 0; no parse or script errors; ObjectDB leak warning pre-existing and non-blocking.
**Notes:** detection_bar remains 0.0 until UpgradeEngine (Phase 5) populates it — all detection rolls will fail until then by design. scaled_delta computed each tick for engine contract consistency but not used in crossing-based roll math. CONTROL_DETECTION_MULTIPLIER 2.0 tagged [BALANCE-TBD] in GDD.
**Next:** Phase 4 §4.5 remaining sub-tasks — detection_bar wiring stub and one-shot threshold tracking verification; then Phase 5 §5.0 prerequisites.
---

### [v0.42.0] — 2026-04-01 — ControlEngine §4.4 implementation
**WBS ref:** Phase 4 · Task 4.4
**What was built:** ControlEngine.gd created (RefCounted, ~95–120 lines); drives controlled_pct toward spread_pct ceiling each tick via five single-concern helpers (_refresh_control_rate_ceiling_from_upgrades stub, _tick_drift_actual_control_rate, _compute_local_control_rate, _controlled_pct_delta_for_country, _apply_control_gains). ControlBranchState.gd added (control_rate_ceiling, actual_control_rate, reset()); wired into GameState alongside SpreadBranchState. TRANSFER_SOURCE_CONTROL_ENGINE constant added to GameState. ControlEngine inserted as Phase 2 in _run_simulation_tick(); all phase comments renumbered 1–11; Phase 1 stale "transfer_controlled" comment corrected to "transfer_spread". WBS §2.7 tick order updated to 11-phase list.
**Test result:** Headless boot --quit-after 1 exit 0; no script errors; ObjectDB leak on exit treated as pre-existing engine noise.
**Notes:** _refresh_control_rate_ceiling_from_upgrades() is a Phase 5 stub returning 0.0 — control_rate_ceiling will remain 0 until UpgradeEngine wires change_to_control_rate values; control growth is intentionally inert until then. Per-tick ceiling refresh pattern chosen so Phase 5 replaces only the stub body with no wiring changes.
**Next:** Phase 4 §4.5 — Detection Checkpoint System.
---

### [v0.41.0] — 2026-04-01 — InfiltrationEngine §4.3 route timer & seeding rework
**WBS ref:** Phase 4 · Task 4.3
**What was built:** `_tick_route_timers` reworked to use `source_spread_pct` as the accumulation and roll driver (replacing `source_controlled_pct`); `transfer_spread` / `TRANSFER_SOURCE_SPREAD_ROUTE_TIMER` replace stale `transfer_controlled` / `TRANSFER_SOURCE_ROUTE_TIMER`; `route_timer_fired` moved before the roll so WorldMap can animate on failed rolls. GDD §2.3 updated to match (three lines corrected: formula, roll condition, success transfer). Stale `TRANSFER_SOURCE_ROUTE_TIMER` reference remains elsewhere in GDD pseudocode appendix — flagged for cleanup.
**Test result:** Headless boot exit 0; no parse errors; ObjectDB leak warning is pre-existing noise.
**Notes:** `InfiltrationEngine.gd` is 106 lines. `[RESISTANCE-DESIGN-PENDING]` and `[PHASE-5-STUB]` stubs in `_apply_infiltration_gains` are unchanged and still pending.
**Next:** Phase 4 §4.4 ControlEngine — drives `controlled_pct` from `spread_pct`; requires Rule 9 Architecture Checkpoint before starting.

---
### [v0.40.0] — 2026-04-01 — InfiltrationEngine §4.2 spread rework
**WBS ref:** Phase 4 · Task 4.2
**What was built:** Reworked _apply_infiltration_gains to drive spread_pct instead of controlled_pct — snowball now uses spread_pct, final gain calls transfer_spread with TRANSFER_SOURCE_SPREAD_INFILTRATION. Fixed S5_UPGRADE_ID → S2_UPGRADE_ID on GameState and updated all references in InfiltrationEngine. Corrected snowball comment attribution from S5 to S2 (WiFi Proximity). [RESISTANCE-DESIGN-PENDING] stub preserved in place.
**Test result:** Headless boot exit 0. No parse errors. Known ObjectDB leak noise only.
**Notes:** _tick_drift_actual_spread_rate and _compute_local_spread_rate were already correct and untouched. _tick_route_timers still uses controlled_pct and transfer_controlled — that is Phase 4 §4.3 scope.
**Next:** Phase 4 §4.3 — route timer & seeding rework (source_spread_pct, transfer_spread, TRANSFER_SOURCE_SPREAD_ROUTE_TIMER). Confirm GDD §2.3 / WBS §4.3 alignment on source_spread_pct vs source_controlled_pct before starting.

---
### [v0.39.0] — 2025-01-04 — transfer_spread + controlled_pct ceiling fix

**WBS ref:** Phase 4 · GameState transfer layer

**What was built:** Added `transfer_spread(country_id, amount, source_tag) -> float` to `GameState.gd` — a parallel guard method to `transfer_controlled`; clamps `spread_pct` to 0–100, returns unapplied remainder, warns on unknown country. Added six `TRANSFER_SOURCE_SPREAD_*` constants. Fixed a pre-existing bug in `transfer_controlled` where the upper clamp was hardcoded to 100.0 instead of `spread_pct`; now reads `spread_pct` from the map entry (fallback 100.0 if absent). GDD §11.4 updated to add `spread_pct` to the CountryState schema; §2.2 updated with starting values, growth gates, and the controlled_pct ≤ spread_pct invariant; §2.6 corrected to remove the stale non-zero starting controlled_pct.

**Test result:** Headless boot passed clean (exit 0) both after adding transfer_spread and after the ceiling fix. No parse errors. ObjectDB leak warning is engine-level noise, pre-existing and unrelated.

**Notes:** GameState.gd is now 214 lines — past the 200-line Code Smell ceiling. A `[REFACTOR-DEFERRED]` comment is in place above the TRANSFER_SOURCE_SPREAD_* block; a WBS cleanup task should be added for TransferEngine extraction when the file grows further. `transfer_controlled` ceiling fix was not a planned task — discovered during Rule 2 read and fixed in the same session pass.

**Next:** ResourceEngine.gd implementation (Phase 3 §3.2) — GDD cross-check on controlled_pct_average / controlled_pct intersection first.

---
### [v0.38.0] — 2026-04-01 — Three-bar model design + upgrade tree restructure
**WBS ref:** Phase 5 · §5.0 Prerequisites — upgrades.json population + §3 reconciliation pass
**What was built:** Major design session establishing the three-bar model (spread_pct / detection_bar / controlled_pct). Full upgrade tree restructure: Spread tree reduced to 10 upgrades (S1–S10, fully linear), Detection tree reduced to 16 upgrades (D1–D16, fully linear), Capability tree reordered (C1–C5 trunk + E1–E8 Economic + CB1–CB8 Communications), 47 total down from 52. New mechanics locked: spread_pct per country as sleeper presence, controlled_pct ceiling = spread_pct, ControlEngine.gd as new engine, transfer_spread / transfer_controlled as dual write paths, per-country detection checkpoint rolls (spread and control phases, control rolls harder). Effect schema confirmed from Plague Inc Rule 10 research — additive change_to_spread_rate / change_to_detection_rating / change_to_control_rate deltas, placeholder values 0.05 (T1) / 0.10 (T2) / 0.15 (T3). GDD §2.2 rewritten for new infiltration model. GDD §3.1–§3.4 fully rewritten. WBS Phase 4 §4.2/§4.3 marked undone for rework. WBS §4.4 (ControlEngine) and §4.5 (Detection Checkpoints) added as new tasks. upgrades.json replaced with 47 populated entries, schema_version 2.0, all effect fields populated.
**Test result:** Headless boot exit 0. DataManager loaded upgraded upgrades.json (47 entries, schema_version 2.0) with no parse errors, assert failures, or warnings beyond the known ObjectDB quit warning. JSON validated via python3 -m json.tool.
**Notes:** InfiltrationEngine.gd currently drives controlled_pct — must be reworked to drive spread_pct via transfer_spread (WBS §4.2/§4.3 marked [ ]). ControlEngine.gd does not yet exist (WBS §4.4 marked [ ]). Detection checkpoint system not yet implemented (WBS §4.5 marked [ ]). All change_to_* effect values are [BALANCE-TBD] placeholders. C4 GDD text corrected to reference S9 (Update Server Takeover) not S8.
**Next:** Phase 4 rework — update InfiltrationEngine.gd to drive spread_pct via transfer_spread, then create ControlEngine.gd, then implement detection checkpoint system.
---
### [v0.37.0] — 2026-03-31 — upgrades.json 52-upgrade population
**WBS ref:** Phase 5 · §5.0 Prerequisites — upgrades.json 52-upgrade scaffold
**What was built:** Populated data/upgrades.json with all 52 upgrade entries across Spread (S1–S14), Detection (D1–D17), and Capability (C1–C5, E1–E8, CB1–CB8). Each entry has id, tree, tier, base_cost (nested object — cp-only for S/D/C trunk, cp+intelligence+compute for E/CB branches), prerequisites, flavour_line, and effect ([SECTOR-PENDING] on all entries). tree_cost_step omitted from JSON — will be derived by UpgradeEngine from tier at runtime. _meta block untouched.
**Test result:** Headless boot exit 0. DataManager loaded populated upgrades.json with no parse errors, assert failures, or warnings beyond the known ObjectDB quit warning.
**Notes:** WBS checkbox for this task was incorrectly marked [x] prior to this session — the upgrades array was empty. Corrected to [x] now that population is complete. effect fields remain [SECTOR-PENDING] pending the §3 reconciliation pass (blocked until Phase 4 implemented and tested — now unblocked).
**Next:** Phase 5 §5.0 — next prerequisite task: upgrades.json S1–S14 populated (fill spread tree effect payloads — still [SECTOR-PENDING] until reconciliation pass).
---
### [v0.36.0] — 2026-03-31 — Phase 4 §4.3 — Route timer seeding complete; pulse visual design locked
**WBS ref:** Phase 4 · §4.3
**What was built:** §4.3 implementation confirmed complete in InfiltrationEngine.gd (timer accumulation, route_timer_fired emit, success roll all present and correct). GDD §2.3 and §2.5 updated to document the two-pulse visual design: ambient yellow pulses (always-on, cosmetic, no signal) and ARIA cyan seed pulse (route_timer_fired success only, same cyan as dot lattice). Emit-on-success-only confirmed as correct behaviour — no pulse fires on a failed roll.
**Test result:** No code changes made this session; headless boot result from v0.35.0 still valid (exit 0, no script errors).
**Notes:** Ambient traffic pulse system (always-on yellow dots on all active connection lines) is a new visual sub-task added to WBS under §2.5. Hex value for yellow ambient pulse flagged [DESIGN-TBD] — exact shade not yet specified.
**Next:** Implement ambient traffic pulse system in WorldMap.gd (new §2.5 visual sub-task), then proceed to Phase 3 §3.2 ResourceEngine.gd.
---
### [v0.35.0] — 2026-03-31 — Phase 4 §4.2 — InfiltrationEngine.gd
**WBS ref:** Phase 4 · Task 4.2
**What was built:** Created InfiltrationEngine.gd (105 lines, extends RefCounted) with five private helpers: _tick_drift_actual_spread_rate, _compute_local_spread_rate, _snowball_k, _apply_infiltration_gains, _tick_route_timers. Wired into WorldMap.gd — initialise() called in _ready(), tick(delta) called in Phase 1 of _run_simulation_tick. _build_route_timer_map() populates GameState.route_timer_map from countries.json connections on run start. Infiltration gains gated to seeded countries only (is_seeded == true). _snowball_k stubs at 4 pending UpgradeEngine ([PHASE-5-STUB]). Resistance divisor omitted pending [RESISTANCE-DESIGN-PENDING].
**Test result:** Headless boot exit 0. No script errors or InfiltrationEngine warnings. Known ObjectDB quit warning only.
**Notes:** infiltration_map is not pre-populated for all 14 countries at run start — transfer_controlled and route timer helpers degrade gracefully via .get() guards. infiltration_map bootstrap is a separate untracked concern; flag for run-start wiring pass. upgrades_owned not yet on CapabilityBranchState — _snowball_k always returns 4 until Phase 5.
**Next:** Phase 4 §4.3 — route timer seeding audit and single write path grep (no direct controlled_pct assignments outside transfer_controlled).
---
### [v0.34.0] — 2026-03-31 — Phase 4 §4.1a — GameState.gd refactor
**WBS ref:** Phase 4 · Task 4.1a
**What was built:** Extracted Stream B / passive CP pipeline (_calculate_stream_b_rate, _refresh_cp_per_sec, _step_cp_accumulator, _flush_cp_accumulator_to_balance, tick_passive_cp) into a new RefCounted static helper PassiveCpPipeline.gd (42 lines). GameState.gd now preloads the helper via const and delegates tick_passive_cp and reset refresh calls to it. GameState.gd brought from 238 to 195 lines. Fixed transfer_controlled doc block: renamed _country_id → country_id, removed stale rename note and "Implementation body: Phase 4.1" line, removed stale TRANSFER_SOURCE_ROUTE_TIMER forward-reference comment. All four direct controlled_pct writes in DebugCommandRegistry.gd routed through GameState.transfer_controlled with TRANSFER_SOURCE_DEBUG and signed deltas.
**Test result:** Headless boot exit 0; known ObjectDB quit warning only.
**Notes:** PassiveCpPipeline.gd has no class_name per Godot 4.6 autoload rule; accessed via preload const. No further extraction required to reach < 200 lines — trim candidates b/c/d were not needed.
**Next:** Phase 4 §4.2 — InfiltrationEngine.gd (actual_spread_rate drift, local_spread_rate per country, final_gain snowball, apply gains via transfer_controlled)
---
### [v0.33.0] — 2026-03-31 — Phase 4 §4.1 — transfer_controlled implementation
**WBS ref:** Phase 4 · Task 4.1
**What was built:** Implemented the `transfer_controlled` body in `GameState.gd` — replaces the Phase 4.1 stub with guard (missing country_id), read/clamp/write of `controlled_pct`, signed remainder return, and `OS.is_debug_build()`-gated audit logging. Parameter renamed from `_country_id` to `country_id`.
**Test result:** Headless boot exit 0; only known ObjectDB warning on quit. No new errors or warnings.
**Notes:** `GameState.gd` is now 237 lines — over the 200-line ceiling. A follow-up refactor task (§4.1a) is added to WBS to extract Stream B passive CP logic and bring the file back under 200 lines. Doc block above `transfer_controlled` still references `_country_id` parameter name — to be corrected in §4.1a. `DebugCommandRegistry.gd` writes `controlled_pct` directly, bypassing `transfer_controlled` — flagged as a follow-up in §4.1a scope.
**Next:** Phase 4 §4.1a — GameState.gd refactor (Stream B extraction, doc block correction, DebugCommandRegistry audit).
---
### [v0.32.0] — 2026-03-31 — Phase 4 §4.0 prerequisites complete
**WBS ref:** Phase 4 · §4.0
**What was built:** Added DRIFT_SPEED (2.0), SEED_MIN (1), SEED_MAX (10), and S5_UPGRADE_ID ("s5_wifi_proximity") as named constants on GameState.gd. Added route_timer_map Dictionary (keyed "source_id:dest_id") as runtime state on GameState with clear() in _reset_cp_for_new_run(). Added DS > 0 enforcement in DataManager._assign_countries() with push_error and continue. All four values documented in GDD §2.2, §2.3, §3.2 with [BALANCE-TBD] flags. GameState.gd is at 215 lines — pre-existing Code Smell noted, no refactor this session.
**Test result:** Headless boot exit 0; ObjectDB warning present (known headless noise, not a regression).
**Notes:** DRIFT_SPEED has no direct Plague Inc analogue in readable source — localHumanCombatStrength uses (ceiling − current) × 10 × rand × 0.001 but maps poorly to a delta-scaled form; 2.0 is ARIA-original. SEED_MIN/SEED_MAX match Plague Inc IntRand(1, 10) across all route types. route_timer_map population deferred to InfiltrationEngine (Phase 4). upgrades.json remains an empty scaffold — S5_UPGRADE_ID is a reserved string only.
**Next:** Phase 4 §4.1 — InfiltrationEngine implementation.
---
### [v0.31.0] — 2026-03-30 — BurstNodeManager implemented
**WBS ref:** Phase 3 · §3.3 BurstNodeManager.gd
**What was built:** Full BurstNodeManager system implemented across 6 new/modified files. data/burst_nodes.json — balance keys (BASE_INTERVAL=10.0s, CP_STALE_TICKS=3, burst_lifetime=5s, SPREAD reward formula, pool sizes, jitter/stack offsets, SFX paths). DataManager.gd — loads burst_nodes.json and exposes get_burst_nodes_config(). BurstNodeManager.gd — Phase-6 tick(), pooling (acquire/release), CONTROL heartbeat + CP boost catch-up (§1.2), SPREAD/THREAT spawn on EventBus signals, concurrency flags (control_bubble_showing, num_threat_bubbles_showing cap 5), centroid from anchors + VIEWBOX mapping, stack avoidance, emits burst_node_expired / threat_node_countered / cp_changed. BurstNode.gd + burst_node.tscn — pooled Control (56×56), _gui_input collect, AudioStreamPlayer, scaled_delta visuals. BurstNodeVisuals.gd — code-drawn §9.5.1 geometric compositions (CONTROL: rotating dashed ring + core; SPREAD: dual staggered radar rings + core; THREAT: spinning two-arc ring + flashing diamond core), lifetime fade. WorldMap.gd — BurstNodes Control (z_index=5) added to scene; Phase 6 tick wired; phases 7–10 comments updated. Architecture fix: state_reset signal moved from GameState to EventBus; GameState emits via EventBus.state_reset.emit(); BurstNodeManager.gd and WorldMapMapCanvas.gd updated to connect from EventBus.
**Test result:** Headless boot exit 0. ObjectDB leak warning on quit is expected in headless runs and unrelated to this system.
**Notes:** SFX files (burst_appear_control.wav, burst_appear_spread.wav, burst_appear_threat.wav) not yet in repo — audio paths are wired, nodes function without sound until assets are added. CONTROL nodes only spawn when at least one seeded country exists in GameState.infiltration_map. Node size 56×56px flagged [BALANCE-TBD] for live map playtesting.
**Next:** WBS §3.3 visual tasks — verify animated compositions render correctly in-engine on live map; audio assets to be sourced (GDD §11.3).
---
### [v0.30.5] — 2026-03-30 — BASE_INTERVAL resolved, all pre-build balance keys complete
**WBS ref:** Phase 3 · §3.3 BurstNodeManager (pre-implementation spec pass)
**What was built:** Applied Rule 10 to investigate BASE_INTERVAL. Found no Plague Inc analogue — DNA bubble spawning is turn-based probabilistic (10% base chance per disease turn on a d100), not a timer. BASE_INTERVAL is an ARIA-native design decision. Set BASE_INTERVAL = 10.0 seconds [BALANCE-TBD]. Updated GDD §1.2 with value, design rationale, and Rule 10 note. All pre-build balance keys now resolved: CP_STALE_TICKS = 3 (v0.30.3), SPREAD reward formula (v0.30.4), BASE_INTERVAL = 10.0s (this entry).
**Test result:** Documentation-only pass — no headless boot required.
**Notes:** At BASE_INTERVAL = 10.0s: GI=0% → node every 10s; GI=50% → ~6.7s; GI=100% → 5s (matches expiry, near-constant presence at full infiltration). Flagged [BALANCE-TBD] for playtesting. showTime = 5f confirmed from Plague Inc EBonusIconType.cs — consistent with ARIA 5s expiry already in GDD.
**Next:** BurstNodeManager architecture plan is fully resolved — click build to proceed with implementation.
---
### [v0.30.4] — 2026-03-30 — SPREAD reward formula resolved via Rule 10
**WBS ref:** Phase 3 · §3.3 BurstNodeManager (pre-implementation spec pass)
**What was built:** Applied Rule 10 to derive the SPREAD node reward formula. Searched Plague Inc source (SPDisease.cs OnBonusIconClicked, EBonusIconType.INFECT) for the INFECT bubble grant formula. Found: max(1, round(U(0.4,1) × ln(globalSeverity) + 1)) ± redBubbleMult. Mapped globalSeverity to get_global_influence() (same semantic role — spread metric 0–100, already used in CONTROL interval formula). redBubbleMult omitted (no gene mechanic in ARIA). Formula ported as: reward = max(1, roundi(randf_range(0.4, 1.0) × log(max(1.0, get_global_influence())) + 1)). log() guard added for first-seeding edge case. Updated GDD §1.2 lines 125–136 to replace flat CP bonus [BALANCE-TBD] with the derived formula.
**Test result:** Documentation-only pass — no headless boot required.
**Notes:** Practical range: GI=10 → 1–3 CP; GI=40 → 2–4 CP; GI=80 → 2–5 CP. Flagged [BALANCE-TBD] for playtesting. Formula is coherent with CONTROL reward (same integer floor, same GI scaling input) and intentionally omits upgrade tier multiplier to distinguish seeding bonus from primary heartbeat income.
**Next:** Resolve BASE_INTERVAL via Rule 10, then proceed to BurstNodeManager build.
---
### [v0.30.3] — 2026-03-30 — CP_STALE_TICKS resolved via Rule 10
**WBS ref:** Phase 3 · §3.3 BurstNodeManager (pre-implementation spec pass)
**What was built:** Applied Rule 10 to resolve CP_STALE_TICKS. Searched Plague Inc source (SPDisease.cs) for the evoBoost mechanic. Found: numTurnsWithoutEvoChange threshold = 3 turns, evoBoost increments by 1 per step, resets on DNA bubble collect, no cap. Mapped to ARIA: CP_STALE_TICKS = 3 [BALANCE-TBD]. Updated GDD §1.2 line 100 to replace the undefined CP_STALE_TICKS constant reference with the confirmed value and source attribution.
**Test result:** Documentation-only pass — no headless boot required.
**Notes:** ARIA's boost effect (interval divisor) differs from Plague Inc's (spawn probability +1) — GDD intentionally overrides the mechanism, only the threshold value (3) is adopted from the reference. No cap on _cp_boost confirmed by source inspection.
**Next:** Resolve BurstNodeManager architecture blockers (autoload vs scene child, tick phase), then proceed to build.
---
### [v0.30.2] — 2026-03-30 — Burst node spec corrections (expiry + SFX)
**WBS ref:** Phase 3 · §3.3 BurstNodeManager (pre-implementation spec pass)
**What was built:** Corrected THREAT expiry from 15s to 5s across all locations in GDD.md (§1.2, §9.5) and WBS.md (§3.3 visual tasks, THREAT node subsection). Replaced single shared burst_appear.wav with three per-type audio files (burst_appear_control.wav, burst_appear_spread.wav, burst_appear_threat.wav) in GDD §9.5.1 and WBS §3.3 and §11.3.
**Test result:** Documentation-only pass — no headless boot required.
**Notes:** All three node types now share a uniform 5s expiry. Audio files flagged as to-be-sourced in GDD §11.3.
**Next:** WBS §3.3 BurstNodeManager.gd implementation — begin with Rule 9 Architecture Checkpoint.
---
### [v0.30.1] — 2026-03-30 — Burst node visual spec corrected
**WBS ref:** Phase 3 · §3.3 BurstNodeManager (pre-implementation spec pass)
**What was built:** Updated GDD §9.5.1 and WBS §3.3 to remove all Lucide SVG icon references. Burst nodes are now fully code-driven animated geometric compositions per type (no SVG assets). Click target size updated from 32×32px to 56×56px [BALANCE-TBD]. Per-type animation specs (CONTROL: rotating dashed ring + core dot; SPREAD: dual staggered radar rings + core dot; THREAT: spinning two-arc ring + flashing diamond core) locked into GDD §9.5.1.
**Test result:** Documentation-only pass — no headless boot required.
**Notes:** Node size is flagged [BALANCE-TBD] pending playtesting on the live map. Ring visual direction (Godot AnimationPlayer vs shader) deferred to §3.3 implementation.
**Next:** WBS §3.3 BurstNodeManager.gd implementation — begin with Rule 9 Architecture Checkpoint.
---
### [v0.30.0] — 2026-03-30 — Stream B infiltration passive income + seed_country debug command
**WBS ref:** Phase 3 · §3.2 Stream B
**What was built:** Added stream_b_rate field to GameState.gd. Added _calculate_stream_b_rate() private helper — iterates infiltration_map, sums (controlled_pct / 100.0) × country_cp_multiplier for each is_seeded country, reads multiplier via DataManager.get_country().get("country_cp_multiplier", 1.0). Updated _refresh_cp_per_sec() to set stream_b_rate = _calculate_stream_b_rate() and cp_per_sec = stream_a_rate + stream_b_rate. Added stream_b_rate = 0.0 to _reset_cp_for_new_run(). Added seed_country debug command to DebugCommandRegistry.gd and documented it in COMMANDS.md.
**Test result:** Headless boot clean (exit 0). Runtime console: set_controlled usa 60 + seed_country usa → stream_b_rate = 0.6, cp_per_sec = 0.6. set_controlled germany 80 (unseeded) → stream_b_rate unchanged at 0.6. All expected values confirmed.
**Notes:** stream_a_rate remains 0.0 (BALANCE-TBD) so cp_per_sec equals stream_b_rate during testing. country_cp_multiplier is 1.0 for all 14 countries (BALANCE-TBD, tuned at CMD-9). seed_country command exists for Stream B testing only — real seeding goes through InfiltrationEngine route timers (Phase 4.3).
**Next:** Phase 3 §3.3 — BurstNodeManager.gd scaffold and visuals.
---
### [v0.29.0] — 2026-03-30 — CPEngine.gd — Stream A passive CP income (§3.2)
**WBS ref:** Phase 3 · §3.2 Stream A
**What was built:** Created scripts/systems/CPEngine.gd (extends RefCounted). tick(delta) applies game_speed internally to get scaled_delta, delegates to GameState.tick_passive_cp(scaled_delta), then emits EventBus.cp_changed(GameState.cp) every Phase 5 tick per GDD §11.4. WorldMap._run_simulation_tick Phase 5 stub replaced with _cp_engine.tick(delta); CPEngine preloaded via const and instantiated as a member var.
**Test result:** Headless Godot boot — exit 0, no new parse or linter errors.
**Notes:** WBS §3.2 Stream A tasks were listed under ResourceEngine.gd but GDD §11.5 assigns CP income to Phase 5 (CPEngine), not Phase 4 (ResourceEngine). Task correctly landed in CPEngine. stream_a_rate remains 0.0 (BALANCE-TBD) — Stream A will produce no CP until a balance pass sets a non-zero starting value or a Spread upgrade raises it. scripts/systems/ folder created as part of this task.
**Next:** Phase 3 §3.2 — Stream B infiltration passive income (per-country controlled_pct × country_cp_multiplier, summed across active countries, emits cp_changed).
---
### [v0.28.0] — 2026-03-30 — Phase 3 §3.0 prerequisites complete
**WBS ref:** Phase 3 · §3.0 / §3.1
**What was built:** Resolved two GDD/WBS doc mismatches via Rule 10 (SPREAD expiry corrected 20s → 5s; burst_node_expired payload type confirmed String). Added country_cp_multiplier: 1.0 to all 14 entries in countries.json (placeholder; tagged BALANCE-TBD for CMD-9). Added get_highest_upgrade_tier() stub to GameState.gd returning 0 (tagged for Phase 5 replacement). All five §3.0 prerequisite signals confirmed live in EventBus.gd; §3.1 signals (threat_node_countered, burst_node_expired) confirmed already declared.
**Test result:** Headless boot via ~/Applications/Godot --headless --quit — no script parse errors, clean exit. Known ObjectDB leak warning unrelated (logged since v0.27.0).
**Notes:** Centroid field intentionally deferred — BurstNodeManager will use a private _get_country_centroid() helper returning Vector2.ZERO with a CMD-9 TODO comment rather than polluting countries.json prematurely. country_cp_multiplier value 1.0 is a neutral placeholder; real per-country tuning blocked until CMD-9.
**Next:** Phase 3 §3.2 — ResourceEngine.gd (Stream A and Stream B passive CP income)
---
### [v0.27.0] — 2026-03-30 — WorldMap simulation tick orchestrator (§2.7)
**WBS ref:** Phase 2 · §2.7
**What was built:** Added _run_simulation_tick(delta) to WorldMap.gd as a private helper called at the top of _process(delta). The method defines the canonical 9-phase simulation tick order: phases 1–6 are TODO stubs for InfiltrationEngine through EventEngine (raw delta passed through, no game_speed scaling here); phase 7 is intentionally empty (get_global_influence() is on-demand); phase 8 calls DeferredSignalQueue.dispatch_deferred_signals() (live); phase 9 is a TODO stub for EndConditionEngine, placed after signal dispatch so deferred signals are emitted before win/lose checks.
**Test result:** Headless boot with Godot v4.6.1.stable — no script errors, no warnings referencing WorldMap.gd, DeferredSignalQueue, or _run_simulation_tick. ObjectDB leak at shutdown is a known unrelated Godot artifact.
**Notes:** WorldMap.gd is now 238 lines (data-light; visual helpers account for the bulk). Visual band (route pulses, celebrations, dot poll, redraw) runs after all 9 phases each frame. Raw delta is passed to _run_simulation_tick; each engine will apply scaled_delta = delta * GameState.game_speed internally. GDD §11.5 Phase 8 prose list omits pushback_triggered — DeferredSignalQueue._PHASE_8_ORDER and EventBus are the implementation source of truth; GDD cleanup deferred. EndConditionEngine is documented as Phase 9 (post-dispatch) — not in §11.5 table; note for Phase 7 (AdversaryEngine / EndConditionEngine WBS tasks).
**Next:** CMD-4 (next active CMD-series task).
---
### [v0.26.0] — 2026-03-30 — Formal Review amber outline + detection formula (§2.6)
**WBS ref:** Phase 2 · Task 2.6
**What was built:** Formal Review amber outline visual — CouplingState.formal_review_countries Array, EventBus.formal_review_state_changed signal, WorldMap _formal_review_pulse_acc_sec accumulator + getter + ambient redraw gating, WorldMapMapCanvas connect/disconnect to queue_redraw, CountryMapVisualState COLOUR_FORMAL_REVIEW / FORMAL_REVIEW_PULSE_SEC / formal_review_border_colour(), WorldMapMapCanvasCountries amber border branch (3.0 × scale_px, pushback wins over Formal Review), DebugCommandRegistry formal_review toggle command, COMMANDS.md row, GDD §7.9 Formal Review Visual Contract. GDD §4.5 Threshold 1 updated with full detection roll formula (DS_effective × controlled_pct × FORMAL_REVIEW_SENSITIVITY + FORMAL_REVIEW_BASE, suspicion_accum accumulating float, detection_reduction_multiplier from D1/D2/D5/D7), When Detection Fires contract (AdversaryEngine pipeline, dual local + global regulation spike, THREAT intercept, S12 suppression), and Storage note. Route Blocked / Self-Isolated line states sub-task confirmed covered by §2.5. WBS §6.6 Threshold 1 updated with five new implementation tasks for Phase 6.
**Test result:** All five manual tests passed — amber outline on, toggle off, multiple countries in phase, pushback precedence (red wins), run reset clears outline.
**Notes:** active_effects field (referenced in GDD §4.5 as dismissal condition) does not exist in GDScript — formal_review_countries Array on CouplingState is the source of truth for the outline until EventEngine wires Phase 6. suspicion_accum storage location is [IMPLEMENTATION-TBD] — candidate infiltration_map entry or CouplingState, resolved when §6.6 detection roll is implemented. FORMAL_REVIEW_SENSITIVITY, FORMAL_REVIEW_BASE, SUSPICION_ACCUM_RATE all [BALANCE-TBD] locked Phase 14.
**Next:** §2.7 WorldMap simulation tick orchestrator.
---
### [v0.25.0] — 2026-03-30 — Self-isolation backbone line visuals (§2.5)
**WBS ref:** Phase 2 · Task 2.5
**What was built:** WorldMapMapCanvas now draws backbone edges incident to any self-isolated country in #4A5568 (grey dashed) instead of COLOUR_BACKBONE (teal). Added EventBus.isolation_state_changed signal, GDD §7.8 isolation contract, GameState.state_reset signal emitted after _reset_cp_for_new_run(), and isolate <country_id> debug command to toggle isolation and trigger a redraw. Fixed super() calls on Control subclass to satisfy Godot 4.6 static analyser.
**Test result:** Manual console tests passed — isolate brazil greys all Brazil incident lines, second isolate brazil restores teal, isolate usa + isolate brazil greys both simultaneously, run reset clears all isolation visuals without a console command.
**Notes:** super._ready() / super._exit_tree() are invalid syntax on built-in roots like Control in Godot 4.6 — bare super() also rejected; solution is to omit super() calls entirely for engine-native bases. GDD §7.8 is the first §7 subsection in the file (no prior §7.x existed).
**Next:** §2.6 or §2.7 tick orchestrator.
---
### [v0.24.0] — 2026-03-30 — Pushback visual system + three-state dot renderer (§2.4)
**WBS ref:** Phase 2 · Task 2.4
**What was built:** Three-state dot renderer — dots are now dark (unlit), cyan (ARIA controlled), or red (adversary reclaimed). Red dot count = floor(peak_controlled_pct / 100 × pool_size) − cyan count. Peak tracking added to GameState.infiltration_map per country (peak_controlled_pct float, never decreases, updated each poll tick). WorldMapMapCanvas._draw_infiltration_dots extended to draw cyan slice then red slice from the same pre-positioned pool in outward-from-centroid order. WorldMapCelebrationPushback timer-based pushback stub removed entirely — pushback is now poll-driven from controlled_pct direction. pushback_disabled_permanent field added to GameState for S12. Debug commands updated: grow_controlled and grow_pushback now animate to a target/by an amount over ~2s (40 steps × 0.05s), fire_pushback snaps controlled_pct down. GDD §2.8 and §9.5 updated with dot state model and three-state spec. COMMANDS.md updated.
**Test result:** All six test steps passed. grow_controlled usa 60 animates cyan to target. fire_pushback usa 30 snaps controlled_pct down and freed dots turn red not dark. Three zones (dark/cyan/red) visible simultaneously. grow_controlled recovery past peak clears red correctly. grow_pushback usa 20 animates red dots progressively. set_controlled/fire_pushback three-zone distinction confirmed.
**Notes:** pushback_active and is_decreasing (old timer-based approach) fully removed from WorldMapCelebrationPushback and WorldMap. dots_lit_colours / get_dots_lit_colours still exist on WorldMap as a getter but dot colour is now determined by slice position in the renderer — the colours dict is no longer read by WorldMapMapCanvas. Tag for cleanup in a later pass. WBS §2.4 sub-tasks marked complete.
**Next:** §2.5 severed connection lines (self-isolation visual) or §2.7 simulation tick orchestrator.
---
### [v0.23.0] — 2026-03-30 — Country map states & 100% celebration (§2.3)
**WBS ref:** Phase 2 · Task 2.3
**What was built:** Seven country polygon visual states (untouched through controlled, plus pushback) driven from GDD §9.5; per-country border colour and pulse animation tied to infiltration tier; pushback shifts lit-dot colour #00FFD9 → #E74C3C and border to #E74C3C with 5s stub timer on adversary_action_fired; one-shot 100% celebration per country per run (0.6s fill-to-white, 18 particles, 0.8s duration, fade last 0.3s). Five new colocated scripts extracted to keep WorldMap.gd and WorldMapMapCanvas.gd under 200 lines. GDD §9.5 and WBS §2.3/2.4/2.5 updated prior to implementation to remove polygon fill progression (dots are sole infiltration readout), remove Treaty Nation as a map state, and establish connection line states for route-blocked/self-isolated.
**Test result:** Headless boot clean after preload fixes (class_name resolution at autoload time — known project rule). Manual in-editor verification: set_controlled usa 15/60/100 and set_controlled canada 100 all produced correct visual behaviour — tier borders, pulse animation, celebration fire, one-shot flag, independent per-country celebration.
**Notes:** Pushback visual is a 5s stub timer; canonical action_id allowlist from world_responses.json deferred until AdversaryEngine wires (TODO comment in WorldMapCelebrationPushback.gd). Centroid computed locally from DataManager.get_country_polygon() — InfiltrationDotLatticeLayout not touched. Treaty mechanic terminology cleanup (GDD lines 5108–5123, WBS lines 581–582) tagged [TREATY-CLEANUP] under WBS §6.6 for a separate pass. Route-blocked / self-isolated connection line states (§2.5) remain open.
**Next:** §2.1 visual polish or §2.4 pushback dot count drop and §2.5 severed connection lines.
---
### [v0.22.0] — 2026-03-30 — Infiltration dot lattice (§2.2)
**WBS ref:** Phase 2 · §2.2
**What was built:** InfiltrationDotLatticeLayout.gd — area-derived pool sizing
(pool_size = round(polygon_area / (PI * MIN_DOT_RADIUS²))), shoelace polygon area,
rejection-sample point-in-polygon placement, deterministic per-country RNG seed
(country_id.hash()), centroid-sorted outward fill. WorldMap.gd updated to cache
layout at _ready, poll infiltration_map each tick via _poll_infiltration_dots(),
fix the set_process gate (always-on while visible via NOTIFICATION_VISIBILITY_CHANGED),
and expose get_dot_pools/get_dots_lit getters. WorldMapMapCanvas._draw_infiltration_dots
reads per-country radius and pool from layout dict, converts radius to screen pixels.
Debug commands: set_controlled and grow_controlled added to DebugCommandRegistry
and COMMANDS.md.
**Test result:** Headless boot clean (exit 0, no parse errors). grow_controlled usa 20
confirmed solid cyan fill animating outward from centroid. Area-derived sizing
produces correct dot density for all country sizes automatically.
**Notes:** MIN_DOT_RADIUS (2.5 data-space units) is the single tunable constant —
adjust after art pass. DOT_DENSITY, DOT_FILL_FACTOR, and MAX_POOL_SIZE were
considered and removed in favour of the simpler area/circle-packing formula.
infiltration_map remains a Phase 4 stub; dots show 0 lit until InfiltrationEngine
populates it. grow_controlled timer parents itself to scene tree root and
self-frees at 100%.
**Next:** §2.1 visual polish (map/hex/backbone/fills), then §2.3 country state
rendering.
---
### [v0.21.0] — 2026-03-30 — Debug console system
**WBS ref:** Phase 2 · §2.1 (debug tooling)
**What was built:** Added debug-only console system: DebugConsoleHost.gd (autoload, registered last), scenes/debug/debug_console.tscn + DebugConsole.gd (CanvasLayer overlay, process_mode DISABLED when closed, KEY_QUOTELEFT toggle), DebugCommandLineParser.gd (tokeniser), DebugCommandRegistry.gd (command dict with usage/description/arg_count/handler). First command: route_pulse <source_id> <dest_id> emits EventBus.route_timer_fired. Added COMMANDS.md at repo root. Console does not instantiate or process input in release builds (OS.is_debug_build() gate).
**Test result:** Headless boot clean. Tilde toggles console open/closed. route_pulse usa canada fires EventBus.route_timer_fired and produces visible pulse on world map. Unknown commands print error message. No crashes.
**Notes:** class_name omitted on DebugConsoleHost (autoload parse rule). DebugConsoleHost references DebugConsole via has_method/call() to avoid cross-autoload class_name resolution. super() omitted in _ready() on Node/CanvasLayer base scripts per Godot 4.6 rule.
**Next:** §2.1 visual polish pass (map design, hex grid sizing, backbone styling, country fill colours), then §2.2 country state rendering.
---
### [v0.20.0] — 2026-03-29 — WorldMap §2.1 — map scene, backbone, route pulses
**WBS ref:** Phase 2 · §2.1
**What was built:** Created world_map.tscn and WorldMap.gd (root orchestrator), WorldMapMapCanvas.gd (single _draw pass: hex grid → country fills → backbone → route pulses), WorldMapGraph.gd (deduped edge list), WorldMapHexGrid.gd (flat-top hex geometry). Added DataManager.get_all_country_ids(). Wired main menu NEW RUN button to load world_map.tscn via WORLD_MAP_SCENE constant. Fixed super._ready() → super() → removed entirely (not needed when extending built-in Control with no script parent). Added class_name to WorldMapGraph and WorldMapHexGrid for static access. Fixed pre-ready NOTIFICATION_RESIZED null crash with is_node_ready() guard in _layout_map_area().
**Test result:** Headless boot clean (exit 0). NEW RUN from main menu loads world map scene. Hex grid, country fills, and backbone lines render. Route pulse travels and fades on route_timer_fired emit. Resize reprojects correctly.
**Notes:** UI visual design flagged as unsatisfactory — tracked as separate polish task. super() rule in .cursorrules applies only when inheriting another GDScript class, not bare engine nodes. WorldMapHexGrid HEX_CELL_RADIUS_DATA = 72 viewbox units, adjustable for art pass.
**Next:** §2.1 UI/visual polish pass, then §2.2 country state rendering.
---
### [v0.19.1] — 29 March 2026 — pushback_triggered cleanup
**WBS ref:** Phase 2 · §2.0 Prerequisites
**What was built:** Removed dead legacy signal pushback_triggered() from EventBus.gd. Cleaned all 5 references to pushback_triggered from GDD.md §11.5 (deferred signal list, Phase 8 defers, numbered dispatch list, BUG-4 block, BUG-6 sentence). Marked §2.0 Pushback hook prerequisite [x] in WBS.md — satisfied by existing adversary_action_fired(country_id, action_id) signal. Rule 10 Plague Inc research confirmed no dedicated pushback signal exists in the source; government actions mutate country state directly with no separate notification mechanism.
**Test result:** grep -i "pushback_triggered" across GDD.md, WBS.md, and EventBus.gd returns zero matches.
**Notes:** pushback_disabled_permanent (S12 field), TRANSFER_SOURCE_PUSHBACK, and all visual/mechanical pushback references in GDD are intentionally retained — they refer to valid mechanics, not the dead signal.
**Next:** §2.0 Prerequisites — controlled_pct→map delivery decision (signal vs poll), then §2.1 connection polylines.
---
### [v0.19.0] — 29 March 2026 — country_polygons.json + DataManager polygon loader
**WBS ref:** Phase 2 · §2.0 Prerequisites
**What was built:** Extracted polygon vertex data for all 14 ARIA countries from world.svg into data/country_polygons.json (viewbox 2000×857, up to 300 vertices per country, anchor centroid per country, multi-part polygon support). Added _assign_polygons loader, _polygons field, get_country_polygon, and get_country_anchor accessors to DataManager.gd following the existing loader pattern.
**Test result:** Headless boot exit 0. No errors or warnings referencing country_polygons.json, _assign_polygons, or unknown country IDs.
**Notes:** South Africa has 2 polygon parts (Lesotho enclave). Singapore and Japan have low vertex counts (25 and 37 respectively) — correct for simplified political map shapes. The "polygons" array field on each entry covers all parts for future dot-scatter use. SceneTreeTimer leaks at exit are pre-existing main menu issue, unrelated to this task.
**Next:** §2.0 Prerequisites — remaining items: pushback_triggered signal needs country_id parameter added to EventBus; controlled_pct→map delivery mechanism decision; then §2.1 connection polylines.
---
### [v0.18.0] — 29 March 2026 — Main menu scene (WBS §2.0a) — partial
**WBS ref:** Phase 2 · Task 2.0a
**What was built:** Full main_menu.tscn scene with Control root, #0A0E14
background, hex grid shader, scanline overlay, particle network background
with wireframe-faithful simulation (207 particles at 1080p, CONNECTION_DISTANCE
150px, activation/pulse/cascade system), ARIA title with AnimationPlayer blink
cursor, subtitle, header bar, footer bar, three staggered hacker terminal
instances with typewriter loop and particle sync, and four nav rows with
0.2s Tween hover effects. All four buttons wired: NEW RUN guarded with
FileAccess.file_exists, RESTORE SESSION guarded with has_node("/root/SaveManager")
and dimmed when unavailable, SETTINGS stub with push_warning, QUIT calls
get_tree().quit(). HDR 2D enabled on viewport for accent/cyan glow.
JetBrains Mono Regular/Bold/ExtraBold applied via script at runtime.
**Test result:** Scene verified manually by developer — layout, hover effects,
particle system, terminal typewriter, and button guards all confirmed working.
**Notes:** Music sub-item (AudioManager.play_music("main_menu") on _ready,
stop on _exit_tree) left incomplete — AudioManager autoload does not exist yet.
DataManager.get_main_menu_copy() called in main_menu.gd — this method does not
exist on DataManager yet and must be added as a follow-up WBS item.
particle_network_background.gd uses delta * GameState.game_speed * 60.0 for
particle motion — cosmetic-only nodes should use raw delta * 60.0; flagged
for cleanup.
**Next:** Add AudioManager stub and play_music("main_menu") call to complete
§2.0a Music sub-item; add DataManager.get_main_menu_copy() method.
---
### [v0.17.0] — 29 March 2026 — Cross-file event ID uniqueness: enforcement + naming convention
**WBS ref:** Phase 1 · Event catalog JSON files · Cross-file ID uniqueness
**What was built:** Confirmed that DataManager._assign_events() already routes all three event JSON files (events.json, world_responses.json, world_environment.json) through _events_by_id and asserts on duplicate id values at load time — no code change required. Documented the per-file prefix convention (EVT-*, CRS-*, WE-*) in GDD §11.3.1 Event and Content IDs, including the fired_events ledger key rule and the M* reservation note.
**Test result:** No runtime test required — the assert was already implemented and verified in a prior session. Documentation-only task.
**Notes:** action_id in runtime signals (adversary_action_fired etc.) is a separate key space from the JSON "id" field and does not conflict. fired_events increment logic is intentionally ahead of implementation — EventEngine will wire it. world_responses.json correctly uses "events" as its root array key and is already covered by _assign_events().
**Next:** DataManager.gd — world_responses.json cross-file event_id uniqueness task under §7.3 is now complete. Next unblocked task per WBS.
---
### [v0.16.0] — 29 March 2026 — countries.json population + DataManager validation & accessors
**WBS ref:** Phase 1 · countries.json & DataManager.gd — CMD-4 tasks
**What was built:** Populated `data/countries.json` with all 14 country entries (id, region, difficulty, detection_sensitivity, infrastructure_quality, institutional_coherence_base, connections). All DS/IQ/IC values set to placeholder 0.5 `[COUNTRY-DESIGN-PENDING]`; all connection frequencies set to placeholder 0.5 pending CMD-9b. Connections populated from the canonical §2.5 graph — two missing mirrors corrected in GDD §2.5 first (usa ↔ brazil, india ↔ south_africa now fully bidirectional). Added field-presence and type validation to `_assign_countries()` in `DataManager.gd`: fails fast per-entry on missing region, difficulty, DS, IQ, IC, or connections; validates each connection object for country_id (String) and frequency (numeric); runs a post-load cross-reference check for unknown connection target ids. Added three new public accessors: `get_ds()`, `get_iq()`, `get_ic_base()` — each delegates to `get_country()` and returns a float (0.0 on miss). DataManager.gd is now 318 lines — data-script exemption applies.
**Test result:** Headless boot clean — exit 0, no errors, no warnings. All 14 countries loaded and cross-reference validated silently.
**Notes:** GDD §2.5 corrected before JSON was written (Rule 8). `difficulty` values use snake_case strings (`"very_hard"` for China) to match id conventions — consistent with how they will be read in code. DS/IQ/IC and frequency values remain `[COUNTRY-DESIGN-PENDING]` and are blocked until CMD-9/CMD-9b (Phase 14).
**Next:** CMD-5 — loader validation task (Loader validation WBS subtask) is now complete as part of this entry. Next open CMD task per WBS.
---
### [v0.15.0] — 29 March 2026 — endings.json scaffold + DataManager wiring
**WBS ref:** Phase 1 · data/endings.json scaffold
**What was built:** Created `data/endings.json` with `_meta` block, `formal_surrender` win state (dual `economic_control_pct` / `comms_control_pct` thresholds set to `null` as `[BALANCE-TBD]`), and `shutdown` lose state with terminal sequence copy per GDD §8. Wired into `DataManager.gd`: `_endings` dict, `_assign_endings()`, `_load_all_files()` load call, and `get_ending()` / `get_all_endings()` accessors.
**Test result:** `python3 -m json.tool` PASS (valid JSON). Headless boot (`~/Applications/Godot --path . --headless --quit`) exit 0, no DataManager errors or assert failures.
**Notes:** `DataManager.gd` is now 220 lines — over the 200-line ceiling, but the Rule 9.5 data-script exemption applies (pure loader, no state manipulation logic). Narrative beats and threshold values remain placeholder (`[ENDINGS-TBD]` / `null`) pending EVT-POP-DIALOGUE authoring pass and Phase 8 balance lock. `endings.json` is not yet loaded into `_events_by_id` — it is a separate named store accessed via `get_ending(id)`.
**Next:** CMD-4 — next active CMD-series task.
---
### [v0.14.0] — 29 March 2026 — DataManager.gd initial scaffold
**WBS ref:** Phase 1 · DataManager.gd — initial scaffold
**What was built:** Created scripts/autoloads/DataManager.gd (192 lines) as a pure data-service autoload. Loads all six required JSON files on boot (countries.json, upgrades.json, events.json, world_responses.json, world_environment.json, aria_voice.json) with assert-on-missing. Normalises countries and upgrades into id-keyed Dictionaries; indexes all three event files into a unified _events_by_id Dictionary with assert on duplicate IDs and source_type injection for missing "type" fields. Derives and caches network_centrality per country in _country_nc on load. Exposes full GDD §11.4 accessor contract (get_country, get_upgrade, get_event, get_country_nc, get_connection_frequency, get_country_connections, get_aria_voice_raw, get_all_events_of_tier). Registered above GameState in project.godot autoload order. Four missing stub JSON files created (countries.json, upgrades.json, world_responses.json, aria_voice.json) and validated with json.tool. GDD §11.4 updated with event ID uniqueness rule, unified get_event semantics, and get_aria_voice_raw contract. Two new project-wide rules added to GDD Key Learnings: Variant explicit typing and super._ready() on autoloads.
**Test result:** Headless boot clean — no parse errors, no assert failures, no push_error or push_warning output. Exit code 0.
**Notes:** get_theme() omitted (DESIGN-TBD). aria_voice.json is a raw passthrough (DIALOGUE-SCHEMA-TBD) until the keyed trigger → dialogue line schema is designed before Phase 7. Duplicate event ID detection asserts at load time — game refuses to launch on collision. Variant explicit typing (var x: Variant = expr) and no super._ready() on Node autoloads confirmed as Godot 4.6 project-wide rules.
**Next:** data/endings.json scaffold (WBS — data/endings.json scaffold task) or next unblocked DataManager/CMD task per WBS.
---
### [v0.13.0] — 29 March 2026 — EventBus.gd initial signal set
**WBS ref:** Phase 1 · EventBus.gd initial scaffold
**What was built:** Added 10 missing typed signals to autoloads/EventBus.gd to complete the initial signal set defined in GDD §11.4. Signals cover CP updates, regulation (global and per-country), upgrade purchases, route seeding, burst node expiry, threat node countering, branch coupling, and event popup lifecycle. GDD §11.4 and WBS signal signatures updated with full typed parameters prior to implementation. Redundant [SIGNAL-REMOVED] lines for deleted systems (countermeasures, synergies, sectors) were removed from GDD §11.4.
**Test result:** No Godot runtime test required — EventBus.gd is a pure signal declaration file with no logic. Cursor linter reported no issues on the file after changes.
**Notes:** Cursor incorrectly assigned Phase 8 deferred step numbers to cp_changed, route_timer_fired, and burst_node_expired in comments — corrected before logging. WBS file path for EventBus.gd was also wrong (scripts/autoloads/ → autoloads/) and was corrected in WBS.
**Next:** DataManager.gd initial scaffold — load all JSON files from res://data/ on startup and expose typed accessor functions.
---
### [v0.12.1] — 29 March 2026 — events.json and world_environment.json scaffolds
**WBS ref:** Phase 1 · Event catalog JSON files
**What was built:** Created data/events.json and data/world_environment.json, each with a _meta block (schema_version, description, status) and an empty events array. Both validated as well-formed JSON via python3 -m json.tool.
**Test result:** Both files passed json.tool validation with exit code 0. No engine consumes them yet — load validation deferred to DataManager scaffold.
**Notes:** _meta fields are human-readable only and not consumed by any engine. Full row schema locked in Phase 7 §7.10. Population deferred to §7.11 EVT-POP-3 and EVT-POP-5 respectively.
**Next:** data/world_responses.json scaffold (Phase 7 §7.3) or DataManager.gd scaffold — whichever is next unblocked in WBS.
---
### [v0.12.0] — 29 March 2026 — GameState: fired_events ledger
**WBS ref:** Phase 1 · GameState — fired_events
**What was built:** Added fired_events Dictionary to GameState.gd (event_id → int fire count). Field is run-total only and cleared inside _reset_cp_for_new_run() after adversary_runtime.reset(). Save/load integration deferred to SaveManager phase.
**Test result:** fired_events visible in Remote inspector as empty Dictionary on load. Manual reset test confirmed: seeded with { "TEST_EVENT_GHOST": true }, cleared correctly to {} after _reset_cp_for_new_run().
**Notes:** IDs must remain unique across events.json, world_responses.json, and world_environment.json — enforced by convention until DataManager validation is added. No signals or methods added; field is read/incremented directly by EventEngine when implemented.
**Next:** events.json scaffold (Phase 1 · Event JSON scaffolds)
---
### [v0.11.0] — 29 March 2026 — GameState branch state Resource extraction
**WBS ref:** Phase 1 · GameState.gd — branch state architecture
**What was built:** Extracted all branch state off GameState.gd into five owned Resource sub-objects: SpreadBranchState.gd, DetectionBranchState.gd, CapabilityBranchState.gd, CouplingState.gd, AdversaryRuntimeState.gd. Each Resource owns its fields and a reset() method. GameState.gd wires all five via plain var declarations instantiated with .new() in _ready(); _reset_cp_for_new_run() calls each reset() in sequence. preload constants used for all five (class_name resolution unreliable at autoload time in Godot 4.6). Detection tree flags migrated from live flat declarations on GameState.gd into DetectionBranchState.gd; autonomy_active migrated into CapabilityBranchState.gd. GameState.gd sits at 172 lines.
**Test result:** All five Resources confirmed live via Godot remote inspector. Each Object ID showed correct zero/false/empty defaults for all fields. No flat branch fields visible directly on GameState.
**Notes:** Resources are owned sub-objects of the GameState autoload — not scene tree nodes. BALANCE-TBD float fields (swift_detection_threshold, comms_detection_threshold, market_disruption_cooldown, currency_crisis_cooldown, satellite_blackout_cooldown, broadcast_injection_cooldown) initialise to 0.0 pending balance pass. self_isolated_countries is COUNTRY-DESIGN-PENDING. _reset_cp_for_new_run() null-guard not yet needed — nothing calls it before _ready() fires — but worth noting for future wiring.
**Next:** Mark all branch state architecture tasks [x] in WBS and proceed to the E-tier runtime fields declaration task (now targeting CapabilityBranchState.gd).
---
### [v0.10.1] — 29 March 2026 — WBS restructure: GameState branch state architecture
**WBS ref:** Phase 1 · GameState.gd — branch state architecture
**What was built:** Restructured WBS.md to extract all branch state fields off GameState.gd into five owned Resource sub-objects: SpreadBranchState.gd, DetectionBranchState.gd, CapabilityBranchState.gd, CouplingState.gd, AdversaryRuntimeState.gd. Wiring pattern documented (plain var + .new() in _ready(), reset() calls in _reset_cp_for_new_run()). All downstream GameState field references across WBS updated to namespaced paths.
**Test result:** WBS structural update only — no runtime code changed. Verified by review of pasted section output.
**Notes:** Detection tree flags are already implemented flat on GameState.gd — physical migration to DetectionBranchState.gd is tracked as an open task in the new architecture section. comms_control_pct_per_sec added to CapabilityBranchState to match §5.8 CB4. JSON schema keys intentionally left as bare field names (not GDScript paths).
**Next:** Create the 5 Resource GD files and migrate existing GameState.gd fields into them.
---
### [v0.10.0] — 29 March 2026 — GameState.gd — autonomy_active field declaration
**WBS ref:** Phase 1 · GameState.gd — Capability trunk (autonomy_active)
**What was built:** Declared autonomy_active (bool, default false) on GameState.gd immediately after incoming_adversary_action. Reset line added to _reset_cp_for_new_run() before _refresh_cp_per_sec(). Declaration only — C5 purchase wiring and self-throttle behaviour are later WBS tasks.
**Test result:** GameState.autonomy_active confirmed false at runtime via Godot remote inspector on main menu load. No identifier or type errors.
**Notes:** File sits at 187 lines — within the 200-line ceiling. autonomy_active will be set true exclusively by UpgradeEngine on C5 purchase (Phase 5). EndConditionEngine (Phase 8) reads it as the gate for the Formal Surrender win check.
**Next:** GameState.gd — Economic branch runtime fields (financial_infiltration_pct, credential_pool, swift_probe_active, swift_detection_threshold, economic_control_pct, market_disruption_cooldown, currency_crisis_cooldown, economic_control_pct_per_sec)
---
### [v0.9.0] — 29 March 2026 — GameState detection tree runtime flags
**WBS ref:** Phase 1 · GameState.gd — Detection tree runtime flags
**What was built:** Declared all seven detection tree runtime flags on GameState.gd (forensic_dead_end_rate, misattribution_active, alert_fatigue_active, d14_negation_count, disinformation_action_ready, clean_logs_event_cooldown, incoming_adversary_action) with correct types and zero/false/empty defaults per GDD §3.3. All seven fields added to _reset_cp_for_new_run() immediately before _refresh_cp_per_sec().
**Test result:** Runtime debug dump confirmed all seven fields initialise to their correct zero/false/empty values with no identifier or type errors.
**Notes:** File sits at 185 lines — within the 200-line ceiling. serialise()/deserialise() do not exist yet; these fields will need to be included when that system lands. d14_negation_count threshold for EVT_SUSPICIOUS_DORMANCY is BALANCE-TBD — AdversaryEngine will own that constant.
**Next:** GameState.gd — Capability trunk (autonomy_active bool for C5)
---
### [v0.8.0] — 29 March 2026 — EventBus + DeferredSignalQueue autoloads
**WBS ref:** Phase 2 · DeferredSignalQueue.gd (autoload or tick owner)
**What was built:** Created EventBus.gd (seven Phase 8 deferred signals, no logic) and DeferredSignalQueue.gd (inner-class entry, fixed-order Phase 8 drain via callv unpack). Both registered as autoloads in project.godot with EventBus before DeferredSignalQueue. GDD §11.5 updated with regulation_threshold_crossed(threshold_pct: int) payload across four locations.
**Test result:** Runtime test confirmed both pushback_triggered and regulation_threshold_crossed dispatched and received correctly via queue → dispatch → EventBus.callv path.
**Notes:** UNUSED_SIGNAL warnings on EventBus.gd are expected and harmless — signals on a bus node are never emitted from within the class itself. event_fired and event_resolved are no-arg stubs pending EventEngine payload spec. WorldMap (tick orchestrator) does not exist yet — dispatch_deferred_signals() has no caller in production code until Phase 2 §2.7 lands.
**Next:** WorldMap.gd tick orchestrator (WBS §2.7) — _process(delta) phase order 1–8 with DeferredSignalQueue.dispatch_deferred_signals() as Phase 8.
---
### v0.7.0 — 29 March 2026 — GameState.gd — GI computed property & sim pacing field
**WBS ref:** Phase 1 · GameState.gd — computed GI & sim pacing
**What was built:** Added `infiltration_map: Dictionary = {}` (stub for Phase 4 population), `game_speed: float = 1.0` (sim pacing field; Engine.time_scale must never be set to this value per GDD BUG-2), and `get_global_influence() -> float` (computed property averaging controlled_pct across seeded countries; returns 0.0 when no countries are seeded). `game_speed` reset to 1.0 added to `_reset_cp_for_new_run()`. No signals added — GI is a computed property with no tick output per GDD §11.4.
**Test result:** File parses at 153 lines. `infiltration_map`, `game_speed`, and `get_global_influence()` confirmed present. `Engine.time_scale` absent from file. `_reset_cp_for_new_run()` confirmed includes `game_speed = 1.0`.
**Notes:** `infiltration_map` is an empty stub — Phase 4 (InfiltrationEngine) is responsible for populating and maintaining it. `get_global_influence()` will return 0.0 for all calls until Phase 4 lands. All sim integrators must use `scaled_delta = delta * GameState.game_speed` per GDD §2.7 — wiring deferred to each engine's implementation phase.
**Next:** GameState.gd — `transfer_controlled` implementation (Phase 1 · Task 4.1)
---
### v0.6.0 — 29 March 2026 — GameState: spread fields, source tags, transfer_controlled stub
**WBS ref:** Phase 1 · GameState.gd — spread fields & controlled transfer API
**What was built:** Added BASE_RATE const, spread_rate_ceiling and actual_spread_rate float fields (both defaulting to BASE_RATE), all 11 TRANSFER_SOURCE_* string constants, and the transfer_controlled() stub with full doc comment and sign convention. _reset_cp_for_new_run() updated to reset both spread fields. Parameter prefixed _country_id per GDScript convention (body deferred to Phase 4.1).
**Test result:** Headless run exit code 0, no parser warnings. IDE linter reports no issues on GameState.gd.
**Notes:** BASE_RATE is [BALANCE-TBD] — set to 0.01 as placeholder; resolve during Phase 14 balance pass. transfer_controlled body is a Phase 4.1 stub that push_warning()s on any call until implemented.
**Next:** transfer_controlled() implementation (Phase 4.1) — apply delta, clamp to [0,100], return remainder, debug logging.
---
### v0.5.0 — 29 March 2026 — GameState.gd upgrade/resource fields
**WBS ref:** Phase 1 · GameState.gd — upgrade cost & resource fields
**What was built:** Added seven fields to GameState.gd — spread_tree_purchases,
detection_tree_purchases, capability_tree_purchases (int, default 0),
intelligence, compute, intelligence_per_sec, compute_per_sec (float, default 0.0).
All seven reset correctly in _reset_cp_for_new_run(). Removed class_name GameState
to resolve Godot 4 autoload parse error. Registered GameState under [autoload]
in project.godot. Created minimal main_menu scene to satisfy project.godot entry point.
**Test result:** Headless run printed 0, 0.0, 0.0 — all new fields initialise correctly.
**Notes:** intelligence_changed and compute_changed signals deferred — EventBus does
not exist yet; that sub-task is blocked pending EventBus creation in a later phase.
class_name on autoload scripts must be avoided in this project (Godot 4.6 parse error).
**Next:** GameState.gd — spread fields & controlled transfer API
---
### [v0.4.0] — 29 March 2026 — GameState.gd — CP fields block
**WBS ref:** Phase 1 · GameState.gd — CP fields (cp, stream_a_rate, cp_per_sec, start 10)
**What was built:** Created scripts/autoloads/GameState.gd with CP fields (cp: int = 10, cp_accumulator: float = 0.0, stream_a_rate: float = 0.0, cp_per_sec: float = 0.0) and four private helpers (_reset_cp_for_new_run, _refresh_cp_per_sec, _step_cp_accumulator, _flush_cp_accumulator_to_balance) plus public tick_passive_cp. cp type confirmed as int via Plague Inc reference (evoPoints = int); cp_accumulator pattern adopted from Plague Inc's fractional income accumulator. GDD §11.4 and WBS updated to add cp_accumulator field before implementation.
**Test result:** --check-only --script pass on GameState.gd, exit code 0, no parse errors. Pre-existing missing main_menu.tscn error confirmed unrelated.
**Notes:** stream_a_rate left at 0.0 [BALANCE-TBD] — no value in GDD yet. Autoload registration deferred to Phase 1 autoload task. EventBus cp_changed declaration deferred to Phase 3. tick_passive_cp caller (CPEngine / WorldMap) deferred to Phase 5.
**Next:** Phase 1 — register all autoloads in project.godot (DataManager, GameState, EventBus, AudioManager, SaveManager).
---
### [v0.3.1] — 29 March 2026 — GodotSteam project.godot entry confirmed
**WBS ref:** Phase 0 · Task 0.3 (deferred sub-task)
**What was built:** Confirmed Godot editor auto-wrote the [editor_plugins] entry for GodotSteam when plugin was enabled via UI. No manual edit required.
**Test result:** project.godot contains enabled=PackedStringArray("res://addons/godotsteam/plugin.cfg") under [editor_plugins]. steam_app_id.txt confirmed present at repo root.
**Notes:** Both deferred 0.3 sub-tasks are now resolved. Phase 0 is complete. Autoload registration remains the only item not yet done — correctly deferred to Phase 1 when scripts exist.
**Next:** Phase 1 — Project bootstrap (autoloads, main scene).
---
### [v0.3.0] — 29 March 2026 — GodotSteam install
**WBS ref:** Phase 0 · Task 0.2
**What was built:** Installed GodotSteam 4.18 GDExtension plugin (addons/godotsteam/) with pre-compiled binaries for Windows, Linux, macOS, and Android. Created steam_app_id.txt at repo root with dev stub app ID (480). Updated .gitignore to exclude *.dll, *.so, *.dylib binaries and corrected steam_app_id.txt filename (was steam_appid.txt).
**Test result:** Plugin shows as Enabled in Project Settings → Plugins with no errors or warnings in editor Output panel. All platform binaries confirmed present via find command.
**Notes:** Correct download is the pre-built gdextension-plugin archive, not the source repo archive — these are two different downloads on the Codeberg releases page. Archive extracts with its own addons/ folder; must place addons/godotsteam/ directly under project root, not nested. project.godot [editor_plugins] entry deferred to WBS 0.3 sub-task (already flagged as deferred-after-0.2).
**Next:** WBS 0.3 deferred sub-tasks — Autoload registration (once scripts exist in Phase 1) and project.godot GodotSteam plugin entry.
---
### [v0.2.0] — 29 March 2026 — Godot project initialisation
**WBS ref:** Phase 0 · Task 0.3
**What was built:** Created project.godot with ARIA config (1920×1080, gl_compatibility, main scene path set). Created colocated folder structure under scenes/ and scripts/autoloads/. Added input map (pause_toggle, speed_normal, speed_fast, ui_cancel) and default_bus_layout.tres (Master, Music, SFX buses).
**Test result:** All four input actions confirmed in editor Input Map; audio buses confirmed in Audio panel; no unexpected errors on project load. ui_cancel correctly overrides Godot built-in — present in built-in section with Escape bound.
**Notes:** Autoload registration deferred until scripts exist (Phase 1). GodotSteam project.godot entry deferred until after WBS 0.2. Folder structure is colocated (scene + script per folder) — this is the standing convention for ARIA going forward. GDD §11.3 folder structure is stale and was intentionally not followed; structure will grow organically.
**Next:** WBS 0.2 — GodotSteam install (addons/godotsteam + GDExtension binaries).
---
### [v0.1.0] — 29 March 2026 — Cursor tooling & project rules setup
**WBS ref:** Phase 0 · Tasks 0.1 & 0.2
**What was built:** Added .cursorrules to project root using BlueBirdBack/godot-cursorrules as a base. Trimmed multiplayer, TileMap, and PackedByteArray sections. Added ARIA Project Rules block with 10 project-specific constraints. Fixed .gd naming convention conflict (PascalCase, not snake_case). Indexed https://docs.godotengine.org/en/stable/ in Cursor Settings → Docs.
**Test result:** .cursorrules file present in project root. ARIA Project Rules section verified in file. Godot docs indexed in Cursor.
**Notes:** DEVLOG.md did not previously exist — this entry creates it. GDD §11 is the source for all ARIA-specific rules added to .cursorrules.
**Next:** Phase 1 · Project bootstrap (Godot project settings, folder structure, autoloads, main scene)
---
