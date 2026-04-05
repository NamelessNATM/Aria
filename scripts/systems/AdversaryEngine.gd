extends RefCounted

## Adversary system orchestrator. Computes ic_current per country and evaluates world_responses.json actions each tick.

const _ConditionsScript := preload("res://scripts/systems/AdversaryConditions.gd")
const _EffectsScript := preload("res://scripts/systems/AdversaryEffects.gd")

const IC_DECAY_RATE := 0.8
const IC_COLLAPSE_THRESHOLD := 0.15
const WORLD_CRISIS_ELEVATION_TURNS := 3600
const CRISIS_FREQUENCY_MULTIPLIER := 2.0

var _conditions: _ConditionsScript = _ConditionsScript.new()
var _effects: _EffectsScript = _EffectsScript.new()
var _actions: Array = []

func initialise(regulation_engine: Object) -> void:
	_effects.initialise(regulation_engine)
	_actions = DataManager.get_all_world_responses()

func on_air_gap_detected(country_id: String) -> void:
	if not GameState.capability.air_gap_breached:
		return
	GameState.capability.world_crisis_elevation_turns = WORLD_CRISIS_ELEVATION_TURNS
	_evaluate_actions_for_country(country_id, CRISIS_FREQUENCY_MULTIPLIER)

func tick_ic(delta: float) -> void:
	for country_id in GameState.infiltration_map.keys():
		var ic := _compute_ic_current(country_id)
		_write_ic_current(country_id, ic)
		_check_ic_collapse(country_id, ic)
		_check_stronghold(country_id)
	_decrement_crisis_turns()

func tick_actions(delta: float) -> void:
	if not GameState.world_alerted:
		return
	var frequency_multiplier := _get_frequency_multiplier()
	for country_id in GameState.infiltration_map.keys():
		if bool(GameState.adversary_runtime.adversary_disabled.get(country_id, false)):
			continue
		_evaluate_actions_for_country(country_id, frequency_multiplier)

func apply_action_by_id(country_id: String, action_id: String) -> void:
	for action_variant in _actions:
		if typeof(action_variant) != TYPE_DICTIONARY:
			continue
		var action: Dictionary = action_variant
		if str(action.get("id", "")) == action_id:
			_apply_action(country_id, action)
			return
	# Fallback: queue signal directly if action not found in data
	DeferredSignalQueue.queue_signal(&"adversary_action_fired", [country_id, action_id])

# --- IC compute ---

func _compute_ic_current(country_id: String) -> float:
	var ic_base := DataManager.get_ic_base(country_id)
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	var controlled_pct := float(entry.get("controlled_pct", 0.0))
	var ic := ic_base * (1.0 - (controlled_pct / 100.0) * IC_DECAY_RATE)
	return maxf(ic, 0.0)

func _write_ic_current(country_id: String, ic: float) -> void:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	if entry.is_empty():
		return
	entry["ic_current"] = ic

func _check_ic_collapse(country_id: String, ic: float) -> void:
	if ic >= IC_COLLAPSE_THRESHOLD:
		return
	if bool(GameState.adversary_runtime.adversary_disabled.get(country_id, false)):
		return
	_effects._effect_disable_adversary(country_id)
	DeferredSignalQueue.queue_signal(&"adversary_country_collapsed", [country_id])

func _check_stronghold(country_id: String) -> void:
	if not GameState.capability.air_gap_breached:
		return
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	if entry.is_empty():
		return
	if bool(entry.get("is_stronghold", false)):
		return
	if float(entry.get("controlled_pct", 0.0)) < 100.0:
		return
	entry["is_stronghold"] = true
	GameState.adversary_runtime.adversary_disabled[country_id] = true
	DeferredSignalQueue.queue_signal(&"adversary_country_collapsed", [country_id])

func _decrement_crisis_turns() -> void:
	if GameState.capability.world_crisis_elevation_turns > 0:
		GameState.capability.world_crisis_elevation_turns -= 1

func _get_frequency_multiplier() -> float:
	if GameState.capability.world_crisis_elevation_turns > 0:
		return CRISIS_FREQUENCY_MULTIPLIER
	return 1.0

# --- Action eligibility pipeline ---

func _evaluate_actions_for_country(country_id: String, frequency_multiplier: float = 1.0) -> void:
	var eligible := _eligible_actions_for_country(country_id, frequency_multiplier)
	if eligible.is_empty():
		return
	var action: Dictionary = _pick_uniform_random(eligible)
	_apply_action(country_id, action)

func _eligible_actions_for_country(country_id: String, frequency_multiplier: float = 1.0) -> Array:
	var out: Array = []
	for action_variant in _actions:
		if typeof(action_variant) != TYPE_DICTIONARY:
			continue
		var action: Dictionary = action_variant
		if not _passes_one_shot_gate(country_id, action):
			continue
		if not _passes_priority_gate(country_id, action):
			continue
		if not _conditions.passes_all_conditions(country_id, action, frequency_multiplier):
			continue
		out.append(action)
	return out

func _passes_one_shot_gate(country_id: String, action: Dictionary) -> bool:
	var action_id := str(action.get("id", ""))
	var taken: Array = GameState.adversary_runtime.adversary_actions_taken.get(country_id, [])
	if taken.has(action_id):
		return false
	return true

func _passes_priority_gate(country_id: String, action: Dictionary) -> bool:
	var trigger_controlled := float(action.get("trigger_local_controlled", 0.0))
	var trigger_regulation := float(action.get("trigger_global_regulation", 0.0))
	var trigger_spread := float(action.get("trigger_local_spread", 0.0))
	# If no triggers defined, gate is skipped
	if trigger_controlled <= 0.0 and trigger_regulation <= 0.0 and trigger_spread <= 0.0:
		return true
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	if trigger_controlled > 0.0 and float(entry.get("controlled_pct", 0.0)) >= trigger_controlled:
		return true
	if trigger_regulation > 0.0 and GameState.global_regulation >= trigger_regulation:
		return true
	if trigger_spread > 0.0 and float(entry.get("spread_pct", 0.0)) >= trigger_spread:
		return true
	return false

func _pick_uniform_random(eligible: Array) -> Dictionary:
	return eligible[randi() % eligible.size()] as Dictionary

# --- Action application ---

func _apply_action(country_id: String, action: Dictionary) -> void:
	var action_id := str(action.get("id", ""))
	_mark_action_taken(country_id, action_id)
	_conditions.reset_random_bonus(action_id, country_id)
	DeferredSignalQueue.queue_signal(&"adversary_action_fired", [country_id, action_id])
	_handle_news_flag(country_id, action)
	_effects.apply_effects(country_id, action.get("effects", []))

func _mark_action_taken(country_id: String, action_id: String) -> void:
	if not GameState.adversary_runtime.adversary_actions_taken.has(country_id):
		GameState.adversary_runtime.adversary_actions_taken[country_id] = []
	GameState.adversary_runtime.adversary_actions_taken[country_id].append(action_id)

func _handle_news_flag(country_id: String, action: Dictionary) -> void:
	if not bool(action.get("news_flag", false)):
		return
	var template: String = str(action.get("news_content", ""))
	if template.is_empty():
		return
	var display_name: String = str(DataManager.get_country(country_id).get("name", country_id))
	var text: String
	if template.contains("%s"):
		text = template % display_name
	else:
		text = template
	var category: String = str(action.get("category", "")).to_upper()
	var priority: int = 1
	if category == "ISOLATION" or category == "COLLAPSE":
		priority = 3
	elif category == "ESCALATION":
		priority = 2
	GameState.ticker_queue.append({
		"text": text,
		"priority": priority,
		"source": "adversary",
		"turn": GameState.current_tick,
		"country_id": country_id,
	})
