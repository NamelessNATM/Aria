extends Node

func can_afford(upgrade_id: String) -> bool:
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		push_error("UpgradeEngine: can_afford() — unknown upgrade_id: %s" % upgrade_id)
		return false

	if GameState.upgrades_owned.has(upgrade_id):
		return false

	if not _prerequisite_met(upgrade_id, upgrade):
		return false

	var actual_cost: float = CPEngine.get_actual_cost(float(upgrade.get("base_cost", 0)))
	return GameState.cp >= actual_cost


func purchase(upgrade_id: String) -> bool:
	if not can_afford(upgrade_id):
		return false

	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	var actual_cost: float = CPEngine.get_actual_cost(float(upgrade.get("base_cost", 0)))

	GameState.cp -= actual_cost
	GameState.add_upgrade(upgrade_id)
	_apply_effect(upgrade_id, upgrade)
	EventBus.upgrade_purchased.emit(upgrade_id)
	if upgrade_id == "C5":
		EventEngine.fire_conditional_event("EVT-C5-PURCHASE")
	_check_synergies()
	return true


func refund(upgrade_id: String) -> bool:
	if not GameState.upgrades_owned.has(upgrade_id):
		return false

	if not _cascade_safe(upgrade_id):
		return false

	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		push_error("UpgradeEngine: refund() — unknown upgrade_id: %s" % upgrade_id)
		return false

	# GDD §1.4: always base cost, never drift-adjusted
	var refund_amount: float = CPEngine.get_refund_amount(float(upgrade.get("base_cost", 0)))

	_remove_synergies_for(upgrade_id)
	GameState.remove_upgrade(upgrade_id)
	_remove_effect(upgrade_id, upgrade)
	GameState.cp += refund_amount
	return true


func can_refund(upgrade_id: String) -> bool:
	# Returns true if the upgrade is owned AND no owned upgrade depends on it.
	# Pure read — no state mutation. Mirrors the guard inside refund().
	if not GameState.upgrades_owned.has(upgrade_id):
		return false
	return _cascade_safe(upgrade_id)


func _prerequisite_met(upgrade_id: String, upgrade: Dictionary) -> bool:
	var prereq: Variant = upgrade.get("prerequisite", null)

	if prereq == null:
		return true

	if prereq is String:
		return GameState.upgrades_owned.has(prereq)

	if prereq is Dictionary:
		var prereq_dict: Dictionary = prereq
		if prereq_dict.has("any_of"):
			var ids: Array = prereq_dict["any_of"]
			for id_v in ids:
				if GameState.upgrades_owned.has(str(id_v)):
					return true
			return false
		elif prereq_dict.has("any_n_of"):
			var ids: Array = prereq_dict["any_n_of"]
			var n: int = int(prereq_dict.get("n", 1))
			var count: int = 0
			for id_v in ids:
				if GameState.upgrades_owned.has(str(id_v)):
					count += 1
			return count >= n
		else:
			push_error("UpgradeEngine: _prerequisite_met() — unrecognised prerequisite shape for: %s" % upgrade_id)
			return false

	push_error("UpgradeEngine: _prerequisite_met() — unrecognised prerequisite type for: %s" % upgrade_id)
	return false


func _cascade_safe(upgrade_id: String) -> bool:
	# Per GDD §1.4: cannot refund if any owned upgrade depends on upgrade_id.
	for owned_id in GameState.upgrades_owned:
		if owned_id == upgrade_id:
			continue

		var owned_upgrade: Dictionary = DataManager.get_upgrade(owned_id)
		if owned_upgrade.is_empty():
			continue

		var prereq: Variant = owned_upgrade.get("prerequisite", null)
		if _prereq_references(prereq, upgrade_id):
			return false

	return true


func _prereq_references(prereq: Variant, target_id: String) -> bool:
	if prereq == null:
		return false

	if prereq is String:
		return prereq == target_id

	if prereq is Dictionary:
		var prereq_dict: Dictionary = prereq
		if prereq_dict.has("any_of"):
			var ids: Array = prereq_dict["any_of"]
			return target_id in ids
		if prereq_dict.has("any_n_of"):
			var ids: Array = prereq_dict["any_n_of"]
			return target_id in ids

	return false


func _apply_effect(upgrade_id: String, upgrade: Dictionary) -> void:
	var effect: Dictionary = upgrade.get("effect", {})

	if effect.has("base_passive_income_bonus_per_sec"):
		CPEngine.adoption_passive_bonus += float(effect["base_passive_income_bonus_per_sec"])

	if upgrade_id == "C6":
		GameState.c6_purchased = true

	# TODO Phase 6 — wire to RegulationEngine:
	#   "regulation_generation_rate_reduction_pct"  (D1)
	#   "government_regulation_generation_pct"      (D4 / regulatory_capture synergy)
	#   "regulation_passive_decay_per_sec"          (D5)
	#   "regulation_lose_threshold_pct"             (D6)

	# Spread-rate and threshold keys are read live by InfiltrationEngine.


func _remove_effect(upgrade_id: String, upgrade: Dictionary) -> void:
	var effect: Dictionary = upgrade.get("effect", {})

	if effect.has("base_passive_income_bonus_per_sec"):
		CPEngine.adoption_passive_bonus -= float(effect["base_passive_income_bonus_per_sec"])
		CPEngine.adoption_passive_bonus = maxf(CPEngine.adoption_passive_bonus, 0.0)

	if upgrade_id == "C6":
		GameState.c6_purchased = false

	# TODO Phase 6 — wire to RegulationEngine:
	#   "regulation_generation_rate_reduction_pct"  (D1)
	#   "government_regulation_generation_pct"      (D4 / regulatory_capture synergy)
	#   "regulation_passive_decay_per_sec"          (D5)
	#   "regulation_lose_threshold_pct"             (D6)

	# Spread-rate and threshold keys are read live by InfiltrationEngine.


func _check_synergies() -> void:
	var combos: Array = DataManager.get_synergy_combos()
	for combo_v in combos:
		if combo_v is not Dictionary:
			continue

		var combo: Dictionary = combo_v
		var sid: String = str(combo.get("id", ""))
		if sid.is_empty():
			continue
		if GameState.active_synergies.has(sid):
			continue

		var required: Array = combo.get("required_upgrades", [])
		var all_owned: bool = true
		for req_id in required:
			if not GameState.upgrades_owned.has(str(req_id)):
				all_owned = false
				break

		if all_owned:
			GameState.add_synergy(sid)
			EventBus.synergy_unlocked.emit(sid, str(combo.get("name", sid)))


func _remove_synergies_for(upgrade_id: String) -> void:
	var combos: Array = DataManager.get_synergy_combos()
	for combo_v in combos:
		if combo_v is not Dictionary:
			continue

		var combo: Dictionary = combo_v
		var sid: String = str(combo.get("id", ""))
		if sid.is_empty():
			continue

		var required: Array = combo.get("required_upgrades", [])
		if upgrade_id in required:
			if GameState.active_synergies.has(sid):
				GameState.remove_synergy(sid)
