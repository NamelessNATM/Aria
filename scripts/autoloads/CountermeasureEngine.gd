extends Node

var _cooldowns: Dictionary = {}
var _suppress_next_event: bool = false

func _ready() -> void:
	if not (GameState.countermeasure_cooldowns is Dictionary):
		GameState.countermeasure_cooldowns = {}
	_cooldowns = GameState.countermeasure_cooldowns

func _process(delta: float) -> void:
	for id in GameState.countermeasure_cooldowns.keys():
		var remaining: float = float(GameState.countermeasure_cooldowns.get(id, 0.0))
		remaining = maxf(remaining - (delta * GameState.game_speed), 0.0)
		GameState.countermeasure_cooldowns[id] = remaining
		EventBus.countermeasure_cooldown_changed.emit(id, remaining)
	_cooldowns = GameState.countermeasure_cooldowns

func use(countermeasure_id: String, target_country_id: String = "") -> bool:
	var data: Dictionary = DataManager.get_countermeasure(countermeasure_id)
	if data.is_empty():
		push_error("CountermeasureEngine: use() — missing data for id: %s" % countermeasure_id)
		return false

	if is_on_cooldown(countermeasure_id):
		return false

	var cost: float = get_effective_cost(countermeasure_id)
	if GameState.cp < cost:
		return false

	GameState.cp -= cost
	_apply_effect(data, target_country_id)

	var cooldown: float = float(data.get("cooldown", 0.0))
	GameState.countermeasure_cooldowns[countermeasure_id] = cooldown
	EventBus.countermeasure_cooldown_changed.emit(countermeasure_id, cooldown)

	_cooldowns = GameState.countermeasure_cooldowns
	GameState.countermeasures_used += 1
	EventBus.countermeasure_used.emit(countermeasure_id)
	return true

func is_on_cooldown(id: String) -> bool:
	return float(GameState.countermeasure_cooldowns.get(id, 0.0)) > 0.0

func get_cooldown_remaining(id: String) -> float:
	return float(GameState.countermeasure_cooldowns.get(id, 0.0))

func get_effective_cost(countermeasure_id: String) -> float:
	var data: Dictionary = DataManager.get_countermeasure(countermeasure_id)
	if data.is_empty():
		push_error("CountermeasureEngine: get_effective_cost() — missing data for id: %s" % countermeasure_id)
		return 0.0

	var base_cost: float = float(data.get("cost", 0.0))
	var drift_mult: float = 1.0 + (GameState.get_global_influence() / 100.0) * 1.5
	var cost: float = base_cost * drift_mult

	var special_rules: Array = data.get("special_rules", [])
	for rule_var in special_rules:
		if not (rule_var is Dictionary):
			continue
		var rule: Dictionary = rule_var
		var condition: String = rule.get("condition", "")
		if condition == "regulation_pct >= 60" and GameState.regulation >= 60.0:
			cost *= float(rule.get("value", 1.0))

	return cost

func consume_event_suppression() -> bool:
	if _suppress_next_event:
		_suppress_next_event = false
		return true
	return false

func _apply_effect(data: Dictionary, target_country_id: String) -> void:
	var effect: Dictionary = data.get("effect", {})
	var reg_reduction: float = float(effect.get("regulation_reduction_pct", 0))
	if reg_reduction > 0.0:
		var backfire: Variant = effect.get("backfire", null)
		if backfire != null and backfire is Dictionary:
			var backfire_dict: Dictionary = backfire
			if randf() < (float(backfire_dict.get("chance_pct", 0.0)) / 100.0):
				RegulationEngine.apply_spike(float(backfire_dict.get("regulation_spike_pct", 0.0)))
				EventBus.countermeasure_backfired.emit(String(data.get("id", "")))
				return
		RegulationEngine.apply_spike(-reg_reduction, target_country_id)

	if bool(effect.get("suppresses_next_event", false)):
		_suppress_next_event = true

	if effect.has("sector_defense_boost"):
		pass
