extends RefCounted

## Effect dispatcher for AdversaryEngine. Applies JSON-driven adversary effects to GameState.

var _regulation_engine: Object = null

func initialise(regulation_engine: Object) -> void:
	_regulation_engine = regulation_engine


func apply_effects(country_id: String, effects: Variant) -> void:
	if typeof(effects) != TYPE_ARRAY:
		return
	for effect_variant in effects:
		if typeof(effect_variant) != TYPE_DICTIONARY:
			continue
		_apply_effect(country_id, effect_variant as Dictionary)


# --- Effect handlers ---

func _apply_effect(country_id: String, effect: Dictionary) -> void:
	var effect_type := str(effect.get("type", ""))
	match effect_type:
		"spread_rate_multiplier":
			_effect_spread_rate_multiplier(country_id, effect)
		"regulation_spike":
			_effect_regulation_spike(country_id, effect)
		"ds_boost":
			_effect_ds_boost(country_id, effect)
		"ic_accelerated_decay":
			_effect_ic_accelerated_decay(country_id, effect)
		"sever_route":
			_effect_sever_route(country_id, effect)
		"self_isolate":
			_effect_self_isolate(country_id, effect)
		"escalate_adversary":
			_effect_escalate_adversary(country_id, effect)
		"disable_adversary":
			_effect_disable_adversary(country_id)


func _effect_spread_rate_multiplier(country_id: String, effect: Dictionary) -> void:
	var params: Dictionary = effect.get("params", {})
	var multiplier: float = float(params.get("multiplier", 1.0))
	if multiplier <= 0.0 or multiplier >= 1.0:
		return
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	if entry.is_empty():
		return
	# Apply multiplicative reduction to per-country spread_rate_multiplier
	var current_mult: float = float(entry.get("spread_rate_multiplier", 1.0))
	entry["spread_rate_multiplier"] = maxf(current_mult * multiplier, 0.1)
	# Direct spread_pct reduction proportional to multiplier severity [BALANCE-TBD]
	var current_spread: float = float(entry.get("spread_pct", 0.0))
	if current_spread > 0.0:
		var reduction: float = (1.0 - multiplier) * current_spread * 0.1
		GameState.transfer_spread(country_id, -reduction, "adversary_spread_reduction")


func _effect_regulation_spike(country_id: String, effect: Dictionary) -> void:
	var amount := float(effect.get("value", 0.0))
	if amount <= 0.0:
		return
	var apply_threat_reduction := false
	# [ADVERSARY-STUB] THREAT node reduction hook — wire when THREAT system is implemented.
	if _regulation_engine != null:
		_regulation_engine.apply_adversary_spike(country_id, amount, apply_threat_reduction)


func _effect_ds_boost(country_id: String, effect: Dictionary) -> void:
	# [ADVERSARY-STUB] Temporary DS boost — wire to detection system when available.
	pass


func _effect_ic_accelerated_decay(country_id: String, effect: Dictionary) -> void:
	var amount := float(effect.get("value", 0.0))
	if amount <= 0.0:
		return
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	if entry.is_empty():
		return
	var current_ic := float(entry.get("ic_current", 1.0))
	entry["ic_current"] = maxf(current_ic - amount, 0.0)


func _effect_sever_route(country_id: String, effect: Dictionary) -> void:
	# [ADVERSARY-STUB] Route severance — wire connection graph when available.
	EventBus.emit_signal(&"connection_state_changed")


func _effect_self_isolate(country_id: String, effect: Dictionary) -> void:
	if not GameState.coupling.self_isolated_countries.has(country_id):
		GameState.coupling.self_isolated_countries.append(country_id)
		EventBus.isolation_state_changed.emit()


func _effect_escalate_adversary(country_id: String, effect: Dictionary) -> void:
	# [ADVERSARY-STUB] Adversary frequency escalation — wire to scheduling when available.
	pass


func _effect_disable_adversary(country_id: String) -> void:
	GameState.adversary_runtime.adversary_disabled[country_id] = true
