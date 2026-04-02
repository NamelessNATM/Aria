extends RefCounted

## Pure condition evaluators for AdversaryEngine. No side-effects except random bonus accumulation.

const RANDOM_BONUS_INCREMENT := 0.01

func passes_all_conditions(country_id: String, action: Dictionary, frequency_multiplier: float = 1.0) -> bool:
	if action.has("condition_controlled_pct"):
		if not _cond_controlled_pct(country_id, float(action["condition_controlled_pct"])):
			return false
	if action.has("condition_global_regulation"):
		if not _cond_global_regulation(float(action["condition_global_regulation"])):
			return false
	if action.has("condition_local_regulation"):
		if not _cond_local_regulation(country_id, float(action["condition_local_regulation"])):
			return false
	if action.has("condition_ic_below"):
		if not _cond_ic_below(country_id, float(action["condition_ic_below"])):
			return false
	if action.has("condition_ds_above"):
		if not _cond_ds_above(country_id, float(action["condition_ds_above"])):
			return false
	if action.has("condition_upgrade_owned"):
		if not _cond_upgrade_owned(str(action["condition_upgrade_owned"])):
			return false
	if action.has("condition_upgrade_not_owned"):
		if not _cond_upgrade_not_owned(str(action["condition_upgrade_not_owned"])):
			return false
	if action.has("condition_action_taken"):
		if not _cond_action_taken(country_id, str(action["condition_action_taken"])):
			return false
	if action.has("condition_action_not_taken"):
		if not _cond_action_not_taken(country_id, str(action["condition_action_not_taken"])):
			return false
	if action.has("condition_coupling_above"):
		if not _cond_coupling_above(float(action["condition_coupling_above"])):
			return false
	if action.has("condition_random"):
		var action_id := str(action.get("id", ""))
		var random_increase_flag := bool(action.get("random_increase_flag", false))
		if not _cond_random(country_id, action_id, float(action["condition_random"]), random_increase_flag, frequency_multiplier):
			return false
	return true

func reset_random_bonus(action_id: String, country_id: String) -> void:
	var key := _random_bonus_key(action_id, country_id)
	GameState.adversary_runtime.adversary_random_bonuses[key] = 0.0

# --- Condition evaluators ---

func _cond_controlled_pct(country_id: String, required: float) -> bool:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	return float(entry.get("controlled_pct", 0.0)) >= required

func _cond_global_regulation(required: float) -> bool:
	return GameState.global_regulation >= required

func _cond_local_regulation(country_id: String, required: float) -> bool:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	return float(entry.get("local_regulation", 0.0)) >= required

func _cond_ic_below(country_id: String, required: float) -> bool:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {})
	return float(entry.get("ic_current", 1.0)) <= required

func _cond_ds_above(country_id: String, required: float) -> bool:
	return float(DataManager.get_country_ds(country_id)) >= required

func _cond_upgrade_owned(upgrade_id: String) -> bool:
	return GameState.upgrades_owned.has(upgrade_id)

func _cond_upgrade_not_owned(upgrade_id: String) -> bool:
	return not GameState.upgrades_owned.has(upgrade_id)

func _cond_action_taken(country_id: String, required_action_id: String) -> bool:
	var taken: Array = GameState.adversary_runtime.adversary_actions_taken.get(country_id, [])
	return taken.has(required_action_id)

func _cond_action_not_taken(country_id: String, required_action_id: String) -> bool:
	var taken: Array = GameState.adversary_runtime.adversary_actions_taken.get(country_id, [])
	return not taken.has(required_action_id)

func _cond_coupling_above(required: float) -> bool:
	return GameState.coupling.coupling_coefficient >= required

func _cond_random(country_id: String, action_id: String, base_chance: float, random_increase_flag: bool, frequency_multiplier: float = 1.0) -> bool:
	var bonus := _get_random_bonus(action_id, country_id)
	var roll := randf()
	var threshold := minf(1.0, (base_chance + bonus) * frequency_multiplier)
	if roll <= threshold:
		return true
	if random_increase_flag:
		_bump_random_bonus(action_id, country_id)
	return false

# --- Random bonus helpers ---

func _random_bonus_key(action_id: String, country_id: String) -> String:
	return "%s:%s" % [action_id, country_id]

func _get_random_bonus(action_id: String, country_id: String) -> float:
	var key := _random_bonus_key(action_id, country_id)
	return float(GameState.adversary_runtime.adversary_random_bonuses.get(key, 0.0))

func _bump_random_bonus(action_id: String, country_id: String) -> void:
	var key := _random_bonus_key(action_id, country_id)
	var current := float(GameState.adversary_runtime.adversary_random_bonuses.get(key, 0.0))
	GameState.adversary_runtime.adversary_random_bonuses[key] = current + RANDOM_BONUS_INCREMENT
