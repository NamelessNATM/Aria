extends RefCounted

## Outcome resolver for EventEngine. Handles IF/ELSEIF/ELSE/ALWAYS/WEIGHTED branching.

const TIER_MINOR := 0
const TIER_MAJOR := 1
const TIER_CRISIS := 2

func resolve_outcomes(outcomes: Array, context: Dictionary) -> Dictionary:
	var always_outcomes: Array = []
	var weighted_outcomes: Array = []
	var conditional_resolved: Dictionary = {}
	var conditional_failed := false

	var last_conditional_passed := false

	for outcome_variant in outcomes:
		if typeof(outcome_variant) != TYPE_DICTIONARY:
			continue
		var outcome: Dictionary = outcome_variant
		var logical_op := str(outcome.get("logical_op", "ALWAYS")).to_upper()

		match logical_op:
			"ALWAYS":
				always_outcomes.append(outcome)
			"WEIGHTED":
				weighted_outcomes.append(outcome)
			"IF":
				last_conditional_passed = _outcome_conditions_pass(outcome, context)
				if last_conditional_passed:
					conditional_resolved = outcome
			"ELSEIF":
				if conditional_resolved.is_empty() and not last_conditional_passed:
					last_conditional_passed = _outcome_conditions_pass(outcome, context)
					if last_conditional_passed:
						conditional_resolved = outcome
			"ELSE":
				if conditional_resolved.is_empty() and not last_conditional_passed:
					conditional_resolved = outcome

	var result_effects: Array = []
	var result_presentation: Dictionary = {}

	if not conditional_resolved.is_empty():
		result_effects.append_array(_outcome_effects(conditional_resolved))
		_merge_presentation(result_presentation, conditional_resolved)

	for always_outcome in always_outcomes:
		result_effects.append_array(_outcome_effects(always_outcome))
		if result_presentation.is_empty():
			_merge_presentation(result_presentation, always_outcome)

	if not weighted_outcomes.is_empty():
		var picked := _pick_weighted(weighted_outcomes)
		if not picked.is_empty():
			result_effects.append_array(_outcome_effects(picked))
			if result_presentation.is_empty():
				_merge_presentation(result_presentation, picked)

	return {
		"effects": result_effects,
		"presentation": result_presentation,
	}


func tier_from_string(tier_str: String) -> int:
	match tier_str.to_upper():
		"MAJOR":
			return TIER_MAJOR
		"CRISIS":
			return TIER_CRISIS
	return TIER_MINOR


# --- Helpers ---


func _outcome_conditions_pass(outcome: Dictionary, context: Dictionary) -> bool:
	var conditions: Array = outcome.get("conditions", [])
	for cond_variant in conditions:
		if typeof(cond_variant) != TYPE_DICTIONARY:
			continue
		var cond: Dictionary = cond_variant
		var field := str(cond.get("field", ""))
		var op := str(cond.get("op", "=="))
		var required: Variant = cond.get("value", true)
		var actual: Variant = outcome.get(field, null)
		if actual == null:
			return false
		if not _simple_compare(actual, op, required):
			return false
	return true


func _outcome_effects(outcome: Dictionary) -> Array:
	var effects: Variant = outcome.get("effects", [])
	if typeof(effects) != TYPE_ARRAY:
		return []
	return effects as Array


func _merge_presentation(target: Dictionary, source: Dictionary) -> void:
	for key in ["popup_headline", "popup_body", "aria_dialogue", "ticker_text"]:
		if source.has(key) and not target.has(key):
			target[key] = source[key]


func _pick_weighted(weighted: Array) -> Dictionary:
	var total_weight := 0.0
	for w_variant in weighted:
		if typeof(w_variant) != TYPE_DICTIONARY:
			continue
		total_weight += float((w_variant as Dictionary).get("weight", 1.0))
	if total_weight <= 0.0:
		return {}
	var roll := randf() * total_weight
	var cumulative := 0.0
	for w_variant in weighted:
		if typeof(w_variant) != TYPE_DICTIONARY:
			continue
		var w: Dictionary = w_variant
		cumulative += float(w.get("weight", 1.0))
		if roll <= cumulative:
			return w
	return weighted[weighted.size() - 1] as Dictionary


func _simple_compare(actual: Variant, op: String, required: Variant) -> bool:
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
