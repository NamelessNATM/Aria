extends RefCounted

## Event prerequisite and condition evaluator for EventEngine.

func passes_prerequisites(event: Dictionary) -> bool:
	var event_id := str(event.get("id", ""))
	var fires_once := bool(event.get("fires_once", true))
	var is_primary := bool(event.get("is_primary", false))
	if fires_once:
		if GameState.fired_events.get(event_id, 0) >= 1:
			return false
	if not is_primary:
		var requires_fired: Array = event.get("requires_events_fired", [])
		for req_variant in requires_fired:
			var req := str(req_variant)
			if GameState.fired_events.get(req, 0) < 1:
				return false
	var any_fired: Array = event.get("any_events_fired", [])
	if not any_fired.is_empty():
		var any_satisfied := false
		for req_variant in any_fired:
			if GameState.fired_events.get(str(req_variant), 0) >= 1:
				any_satisfied = true
				break
		if not any_satisfied:
			return false
	var requires_not_fired: Array = event.get("requires_events_not_fired", [])
	for req_variant in requires_not_fired:
		if GameState.fired_events.get(str(req_variant), 0) >= 1:
			return false
	return true


func evaluate_conditions(conditions: Array, context: Dictionary) -> bool:
	for cond_variant in conditions:
		if typeof(cond_variant) != TYPE_DICTIONARY:
			continue
		if not _evaluate_condition(cond_variant as Dictionary, context):
			return false
	return true


# --- Condition evaluator ---

func _evaluate_condition(condition: Dictionary, context: Dictionary) -> bool:
	var target := str(condition.get("target", "global"))
	var field := str(condition.get("field", ""))
	var op := str(condition.get("op", ">="))
	var required: Variant = condition.get("value", 0)
	var actual: Variant = _field_value_for_target(target, field, context)
	if field == "upgrade_owned" and target == "global":
		var upgrade_id := str(required)
		if op == "==":
			return GameState.upgrades_owned.has(upgrade_id)
		elif op == "!=":
			return not GameState.upgrades_owned.has(upgrade_id)
		return false
	return _compare(actual, op, required)


func _field_value_for_target(target: String, field: String, context: Dictionary) -> Variant:
	match target:
		"global":
			return _global_field(field)
		"country":
			var country_id := str(context.get("country_id", ""))
			return _country_field(field, country_id)
		"local":
			var country_id := str(context.get("country_id", ""))
			return _local_field(field, country_id)
		"event":
			return _event_field(field)
	return null


func _global_field(field: String) -> Variant:
	match field:
		"global_regulation":
			return GameState.global_regulation
		"controlled_pct_average":
			return GameState.get_controlled_pct_average()
		"coupling_coefficient":
			return GameState.coupling.coupling_coefficient
		"economic_control_pct":
			return GameState.capability.economic_control_pct
		"comms_control_pct":
			return GameState.capability.comms_control_pct
		"intelligence":
			return GameState.intelligence
		"compute":
			return GameState.compute
		"spread_rate_ceiling":
			return GameState.spread.spread_rate_ceiling
		"upgrade_owned":
			return false  # value is upgrade_id String; handled by caller via op "==" check
		"difficulty":
			return GameState.difficulty
		"world_alerted":
			return float(1.0 if GameState.world_alerted else 0.0)
		"seeded_count":
			var count := 0
			for cid in GameState.infiltration_map:
				if bool(GameState.infiltration_map[cid].get("is_seeded", false)):
					count += 1
			return float(count)
	return null


func _country_field(field: String, country_id: String) -> Variant:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	match field:
		"controlled_pct":
			return float(entry.get("controlled_pct", 0.0))
		"ic_current":
			return float(entry.get("ic_current", 1.0))
		"local_regulation":
			return float(entry.get("local_regulation", 0.0))
		"detection_sensitivity":
			return float(DataManager.get_ds(country_id))
		"infrastructure_quality":
			return float(DataManager.get_ic_base(country_id))
		"is_seeded":
			return bool(entry.get("is_seeded", false))
		"adversary_disabled":
			return bool(GameState.adversary_runtime.adversary_disabled.get(country_id, false))
	return null


func _local_field(field: String, country_id: String) -> Variant:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	match field:
		"controlled_pct":
			return float(entry.get("controlled_pct", 0.0))
		"spread_pct":
			return float(entry.get("spread_pct", 0.0))
		"is_seeded":
			return bool(entry.get("is_seeded", false))
		"ic_current":
			return float(entry.get("ic_current", 1.0))
		"local_regulation":
			return float(entry.get("local_regulation", 0.0))
		"is_stronghold":
			return bool(entry.get("is_stronghold", false))
	return null


func _event_field(field: String) -> Variant:
	match field:
		"event_fired", "event_not_fired", "event_fire_count":
			return 0
	return null


# --- Comparison ---

func _compare(actual: Variant, op: String, required: Variant) -> bool:
	if actual == null:
		return false
	match op:
		">=":
			return float(actual) >= float(required)
		"<=":
			return float(actual) <= float(required)
		"==":
			return actual == required
		"!=":
			return actual != required
		">":
			return float(actual) > float(required)
		"<":
			return float(actual) < float(required)
	return false
