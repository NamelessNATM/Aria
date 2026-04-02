extends RefCounted

## EventEngine orchestrator. Dual schedulers for events.json and world_environment.json.

const _ConditionsScript := preload("res://scripts/systems/EventConditions.gd")
const _OutcomesScript := preload("res://scripts/systems/EventOutcomes.gd")
const _EffectsScript := preload("res://scripts/systems/AdversaryEffects.gd")

const ARIA_EVENT_BASE_INTERVAL := 30.0
const WORLD_EVENT_BASE_INTERVAL := 20.0

const TIER_MINOR := 0
const TIER_MAJOR := 1
const TIER_CRISIS := 2

var _conditions: _ConditionsScript = _ConditionsScript.new()
var _outcomes: _OutcomesScript = _OutcomesScript.new()
var _effects: _EffectsScript = _EffectsScript.new()

var _story_events: Array = []
var _world_events: Array = []

var _story_accum := 0.0
var _world_accum := 0.0

var _sim_tick := 0
var _last_fire_tick: Dictionary = {}
var _last_fire_time: Dictionary = {}
var _run_time := 0.0

func initialise(regulation_engine: Object) -> void:
	_effects.initialise(regulation_engine)
	_story_events = DataManager.get_all_story_events()
	_world_events = DataManager.get_all_world_environment_events()

func tick(delta: float) -> void:
	var scaled_delta := delta * GameState.game_speed
	_sim_tick += 1
	_run_time += scaled_delta
	_tick_story_scheduler(scaled_delta)
	_tick_world_environment_scheduler(scaled_delta)

# --- Schedulers ---

func _tick_story_scheduler(scaled_delta: float) -> void:
	var spread_rate := float(GameState.spread.actual_spread_rate)
	var spread_ceiling := float(GameState.spread.spread_rate_ceiling)
	var interval := ARIA_EVENT_BASE_INTERVAL
	if spread_ceiling > 0.0:
		interval = ARIA_EVENT_BASE_INTERVAL / (1.0 + spread_rate / spread_ceiling)
	_story_accum += scaled_delta
	if _story_accum >= interval:
		_story_accum -= interval
		_run_catalog_pass(_story_events)

func _tick_world_environment_scheduler(scaled_delta: float) -> void:
	var regulation := GameState.global_regulation
	var interval := WORLD_EVENT_BASE_INTERVAL / (1.0 + regulation / 100.0)
	_world_accum += scaled_delta
	if _world_accum >= interval:
		_world_accum -= interval
		_run_catalog_pass(_world_events)

# --- Catalog evaluation ---

func _run_catalog_pass(catalog: Array) -> void:
	for event_variant in catalog:
		if typeof(event_variant) != TYPE_DICTIONARY:
			continue
		var event: Dictionary = event_variant
		if not _conditions.passes_prerequisites(event):
			continue
		if not _passes_cooldown(event):
			continue
		var context := {"country_id": ""}
		if not _passes_global_conditions(event, context):
			continue
		_fire_event(event, context)

func _passes_global_conditions(event: Dictionary, context: Dictionary) -> bool:
	var global_conds: Array = event.get("global_conditions", [])
	return _conditions.evaluate_conditions(global_conds, context)

func _fire_event(event: Dictionary, context: Dictionary) -> void:
	var event_id := str(event.get("id", ""))
	var resolved := _outcomes.resolve_outcomes(event.get("outcomes", []), context)
	_record_fire(event_id)
	_record_cooldown_fire(event_id)
	var effects: Array = resolved.get("effects", [])
	var country_id := str(context.get("country_id", ""))
	_effects.apply_effects(country_id, effects)
	var tier_str := str(event.get("tier", "MINOR"))
	var tier := _outcomes.tier_from_string(tier_str)
	var presentation: Dictionary = resolved.get("presentation", {})
	_fill_presentation_fallbacks(event, presentation)
	_dispatch_presentation(event_id, tier, presentation)
	DeferredSignalQueue.queue_signal(&"event_fired", [])
	DeferredSignalQueue.queue_signal(&"event_resolved", [])

# --- Cooldown ---

func _passes_cooldown(event: Dictionary) -> bool:
	var event_id := str(event.get("id", ""))
	var fires_once := bool(event.get("fires_once", true))
	if fires_once:
		return true
	var cooldown := int(event.get("cooldown", 0))
	if cooldown > 0:
		var last_time := float(_last_fire_time.get(event_id, -INF))
		if (_run_time - last_time) < float(cooldown):
			return false
	var tick_cooldown := int(event.get("tick_cooldown", 0))
	if tick_cooldown > 0:
		var last_tick := int(_last_fire_tick.get(event_id, -1))
		if (_sim_tick - last_tick) < tick_cooldown:
			return false
	return true

func _record_cooldown_fire(event_id: String) -> void:
	_last_fire_tick[event_id] = _sim_tick
	_last_fire_time[event_id] = _run_time

# --- Ledger ---

func _record_fire(event_id: String) -> void:
	GameState.fired_events[event_id] = GameState.fired_events.get(event_id, 0) + 1

# --- Presentation ---

func _fill_presentation_fallbacks(event: Dictionary, presentation: Dictionary) -> void:
	for key in ["popup_headline", "popup_body", "aria_dialogue", "ticker_text"]:
		if event.has(key) and not presentation.has(key):
			presentation[key] = event[key]

func _dispatch_presentation(event_id: String, tier: int, presentation: Dictionary) -> void:
	var popup_data := {
		"popup_headline": presentation.get("popup_headline", ""),
		"popup_body": presentation.get("popup_body", ""),
		"aria_dialogue": presentation.get("aria_dialogue", null),
		"ticker_text": presentation.get("ticker_text", ""),
	}
	EventBus.event_activated.emit(event_id, tier, popup_data)
