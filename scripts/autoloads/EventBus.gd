extends Node

## cp_changed
## Emitted by: GameState
## Listened to by: HUD, any system that reacts to CP thresholds
## When: CP value changes for any reason (spend, gain, tick)
## Payload:
##   new_value: float — the updated CP total after the change
signal cp_changed(new_value: float)

## regulation_changed
## Emitted by: GameState
## Listened to by: HUD, EventSystem, any system gated on regulation level
## When: Global regulation value changes
## Payload:
##   new_value: float — the updated regulation value after the change
signal regulation_changed(new_value: float)

## infiltration_changed
## Emitted by: InfiltrationManager
## Listened to by: MapView, any system tracking per-sector infiltration
## When: Infiltration level changes for a specific sector within a country
## Payload:
##   country_id: String — the ID of the affected country
##   sector_id: String — the ID of the affected sector within that country
##   new_value: float — the updated infiltration value for that sector
signal infiltration_changed(country_id: String, sector_id: String, new_value: float)

## upgrade_purchased
## Emitted by: UpgradeManager
## Listened to by: GameState, any system that unlocks behaviour on upgrade
## When: The player successfully purchases an upgrade
## Payload:
##   upgrade_id: String — the ID key matching the upgrades JSON data file
signal upgrade_purchased(upgrade_id: String)

## synergy_unlocked
## Emitted by: UpgradeEngine
## Listened to by: HUD (toast notification), any system gated on synergy activation
## When: A new synergy combo is activated for the first time this run
## Payload:
##   synergy_id: String — the id key from upgrades.json synergy_combos
##   synergy_name: String — the human-readable name (for toast display)
signal synergy_unlocked(synergy_id: String, synergy_name: String)

## burst_collected
## Emitted by: BurstSystem
## Listened to by: GameState, HUD
## When: The player collects a CP burst
## Payload:
##   amount: float — the CP value of the collected burst
signal burst_collected(amount: float)

## event_fired
## Emitted by: EventSystem
## Listened to by: DialogueManager, GameState, any system that reacts to events
## When: A scripted or dynamic event is triggered
## Payload:
##   event_id: String — the ID key matching the events JSON data file
signal event_fired(event_id: String)
signal minor_event_fired(event_id: String)
signal event_activated(event_id: String, event_data: Dictionary)
signal event_resolved(event_id: String, player_choice: String)
signal event_expired(event_id: String)
signal countermeasure_used(id: String)
signal countermeasure_cooldown_changed(id: String, remaining: float)
signal countermeasure_backfired(id: String)

## tone_changed
## Emitted by: GameState
## Listened to by: DialogueManager, HUD, any system with tone-dependent behaviour
## When: ARIA's tone/personality axis changes
## Payload:
##   new_stage: int — the updated tone index (0 = neutral, ascending = more extreme)
signal tone_changed(new_stage: int)

## tone_stage_changed
## Emitted by: ToneEngine
## Listened to by: NarrativeEventSystem, HUD, any system that needs both the
##   previous and incoming stage (e.g. to look up transition text in narrative_events.json)
## When: ToneEngine._evaluate_stage() produces a stage change
## Payload:
##   from_stage: int — the stage that is ending
##   to_stage:   int — the stage that is beginning
signal tone_stage_changed(from_stage: int, to_stage: int)

## stage_advanced
## Emitted by: GameState
## Listened to by: EventSystem, HUD, any system gated on game stage
## When: The game advances to a new narrative/progression stage
## Payload:
##   new_stage: int — the index of the stage now entered
signal stage_advanced(new_stage: int)

## game_over
## Emitted by: GameState
## Listened to by: SceneManager, HUD
## When: A lose condition is met
## Payload:
##   reason: String — a data-file key identifying the failure condition
signal game_over(reason: String)

## game_won
## Emitted by: GameState
## Listened to by: SceneManager, HUD
## When: A win condition is met
## Payload:
##   ending_id: String — the ID key matching the endings JSON data file
signal game_won(ending_id: String)
signal game_lost(lose_state_id: String)

## Ending sequence beats — emitted by EndingSequencePlayer
## Listeners: DefeatScreen (defeat_screen beat), StatsScreen (stats_screen beat),
##            future cinematic beat handlers (Phase 11+)

signal ending_defeat_screen_requested(beat_data: Dictionary)
## beat_data keys: lines (Array), hold_seconds (float), style (String)

signal ending_beat_acknowledged()
## Emitted by DefeatScreen after hold_seconds elapses.
## EndingSequencePlayer awaits this to continue the sequence past defeat_screen beats.

signal ending_stats_screen_requested(payload: Dictionary)
## payload keys: score, rating, run_seconds, regulation_peak, sectors_controlled,
##               deception_score, countermeasures_used, starting_country,
##               difficulty, ending_id, closing_text, buttons

signal ending_title_card_requested(beat_data: Dictionary)
signal ending_terminal_requested(beat_data: Dictionary)
signal ending_news_ticker_sequence_requested(beat_data: Dictionary)
signal ending_ascii_images_requested(beat_data: Dictionary)
signal ending_fade_to_black_requested()

signal sector_permanently_locked(country_id: String, sector_id: String)

## map_fx_requested
## Emitted by: EndConditionEngine (win announcement; Phase 10.2 wires visuals)
signal map_fx_requested(effect: String)

## news_ticker_requested
## Emitted by: EndConditionEngine (win announcement; Phase 11 wires HUD)
signal news_ticker_requested(text: String)

## status_bar_text_requested
## Emitted by: EndConditionEngine (win announcement status beat)
signal status_bar_text_requested(text: String, duration_seconds: float)

signal pushback_predicted(country_id: String, sector_id: String, seconds_remaining: float)
signal pushback_triggered(country_id: String, sector_id: String, reduce_amount: float, reg_spike: float)

## route_timer_fired
## Emitted by: InfiltrationEngine
## Listened to by: WorldMap (visual pulse along connection line)
## When: Route timer successfully seeds a previously unseeded neighbour (§2.3)
## Payload:
##   source_country_id: String — seeded source
##   destination_country_id: String — newly seeded destination
signal route_timer_fired(source_country_id: String, destination_country_id: String)

## threat_node_countered
## Emitted by: BurstNodeManager
## Listened to by: AdversaryEngine (halve pending spike), HUD
## When: Player clicks a THREAT burst node
signal threat_node_countered(country_id: String, action_id: String)

## adversary_action_fired
## Emitted by: AdversaryEngine.notify_adversary_action
## Listened to by: BurstNodeManager (spawn THREAT node), HUD / WorldMap ticker
## When: An adversary action is registered; spike applies next Phase 8 unless THREAT halves it
signal adversary_action_fired(country_id: String, action_id: String)

## burst_node_expired
## Emitted by: BurstNodeManager when a node times out uncollected
signal burst_node_expired(burst_type: int)

## world_data_toggle_requested
## Emitted by: HUD (World Data bottom-bar button) — optional; HUD now toggles `WorldDataPanel` directly.
## Listened to by: legacy hooks / analytics (GDD §12.5)
## When: The player clicks the WORLD control to open or focus the World Data panel
signal world_data_toggle_requested()

## close_world_data_requested
## Emitted by: WorldMap (before opening country detail), or other flows that must dismiss the panel.
## Listened to by: `WorldDataPanel` — closes if open (wireframe exclusivity with country detail).
signal close_world_data_requested()

## regulation_threshold_crossed
## Emitted by: RegulationEngine
## Listened to by: MapView, EventEngine, HUD — any system that applies threshold consequences
## When: Global regulation crosses a tracked threshold for the first time this run
## Payload:
##   threshold_pct: float — the threshold that was just crossed (20.0 / 40.0 / 60.0 / 80.0 / 100.0)
signal regulation_threshold_crossed(threshold_pct: float)

## narrative_event_dismissed
## Emitted by: NarrativeEvent
## Listened to by: ToneEngine (_on_narrative_event_effect for C6 on_dismiss handling)
## When: The player clicks the dismiss button on a narrative cutscene overlay
## Payload:
##   event_id: String — the id of the event that was dismissed
signal narrative_event_dismissed(event_id: String)

## narrative_event_effect_requested
## Emitted by: NarrativeEvent (only when event_data contains an "on_dismiss" key)
## Listened to by: ToneEngine — triggers C6 stage-boost for 60 seconds
## When: Dismiss is pressed on an event that has an on_dismiss effect block
## Payload:
##   event_id: String
##   effect: Dictionary — the on_dismiss block verbatim from narrative_events.json
signal narrative_event_effect_requested(event_id: String, effect: Dictionary)

## Emitted by: `UserSettings` / pause menu **Apply** when **Show influence drift** changes.
## Listened to by: `StatusBar` — toggles drift readout visibility (wireframe **GAMEPLAY**).
signal show_influence_drift_changed(visible: bool)

## Emitted by: pause menu **Reset tutorial tips** (no persistence layer yet).
signal tutorial_tips_reset_requested()
