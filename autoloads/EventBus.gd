extends Node

# GDD §11.5 Phase 8 (1) — deferred route-timer first seed; §11.4 EventBus.
signal country_seeded_changed(country_id: String)
# GDD §5.10 — emitted immediately after CP update each tick; UI display only; §11.4 EventBus.
signal cp_changed(new_cp: int)
# GDD §11.4 — emitted immediately by InfiltrationEngine on successful route seed; WorldMap visual pulse only; not deferred.
signal route_timer_fired(source_country_id: String, destination_country_id: String)
# GDD §11.4 — emitted immediately on burst node expiry; HUD and analytics only; not deferred.
signal burst_node_expired(burst_type: String)
# GDD §11.5 Phase 8 (2) — deferred pushback; §11.4 EventBus.
signal pushback_triggered()
# GDD §11.5 Phase 8 (3) — deferred from RegulationEngine; §11.4 threshold payload.
signal regulation_threshold_crossed(threshold_pct: int)
# GDD §11.5 Phase 8 (10) — global regulation; RegulationEngine; §11.5; §11.4 EventBus.
signal regulation_changed(new_value: float)
# GDD §11.5 Phase 8 (11) — per-country regulation; §11.4 EventBus.
signal local_regulation_changed(country_id: String, new_value: float)
# GDD §11.5 Phase 8 (12) — upgrade purchase; §3; §11.4 EventBus.
signal upgrade_purchased(upgrade_id: String)
signal upgrade_refunded(upgrade_id: String)
# Intelligence resource updated (resource bar, E/CB unlock gates)
signal intelligence_changed(new_value: float)
# Compute resource updated (resource bar, E/CB unlock gates)
signal compute_changed(new_value: float)
# GDD §11.5 Phase 8 (4) — deferred from AdversaryEngine; §11.4 / §4.3.
signal adversary_action_fired(country_id: String, action_id: String)
# GDD §11.5 Phase 8 (13) — threat node click; §1.2 THREAT; §11.4 EventBus.
signal threat_node_countered(country_id: String, action_id: String)
# GDD §11.5 Phase 8 (5) — deferred from AdversaryEngine; §11.4 / §4.3.
signal adversary_country_collapsed(country_id: String)
signal game_over_regulation
signal game_over_stalemate
signal game_win_domination
# GDD §11.5 Phase 8 (14) — branch coupling; §3.5; §11.4 EventBus.
signal coupling_changed(old_value: float, new_value: float)
signal connection_state_changed
signal isolation_state_changed
# GDD §6.6 / §9.5 — after mutating GameState.coupling.formal_review_countries; WorldMap outline; no args.
signal formal_review_state_changed
# GDD §11.5 Phase 8 (6) — deferred from EventEngine; §11.4 EventBus.
signal event_fired()
# GDD §11.5 Phase 8 (6) — deferred from EventEngine; §11.4 EventBus.
signal event_resolved()
# GDD §11.5 Phase 8 (15) — event popup shown; §5.9; §11.4 EventBus.
signal event_activated(event_id: String, tier: int, popup_data: Dictionary)
# GDD §11.5 Phase 8 (16) — event popup closed; §5.9; §11.4 EventBus.
signal event_popup_dismissed(event_id: String)
signal state_reset
signal simulation_tick_completed
signal ui_toast_requested(message: String)
