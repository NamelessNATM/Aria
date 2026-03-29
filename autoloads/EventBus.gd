extends Node

# GDD §11.5 Phase 8 (1) — deferred route-timer first seed; §11.4 EventBus.
signal country_seeded_changed(country_id: String)
# GDD §11.5 Phase 8 (2) — deferred pushback; §11.4 EventBus.
signal pushback_triggered()
# GDD §11.5 Phase 8 (3) — deferred from RegulationEngine; §11.4 threshold payload.
signal regulation_threshold_crossed(threshold_pct: int)
# GDD §11.5 Phase 8 (4) — deferred from AdversaryEngine; §11.4 / §4.3.
signal adversary_action_fired(country_id: String, action_id: String)
# GDD §11.5 Phase 8 (5) — deferred from AdversaryEngine; §11.4 / §4.3.
signal adversary_country_collapsed(country_id: String)
# GDD §11.5 Phase 8 (6) — deferred from EventEngine; §11.4 EventBus.
signal event_fired()
# GDD §11.5 Phase 8 (6) — deferred from EventEngine; §11.4 EventBus.
signal event_resolved()
