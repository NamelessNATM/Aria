# UpgradeEngine.gd
# Handles upgrade purchase, refund, effect application, and C1–C4 capability hooks.
# GDD ref: §1.3 (cost/refund), §1.4 (refund rules), §3.1 (tree structure), §3.2–§3.4 (effects)
# Signals are emitted on EventBus only. No class_name (project rule).

extends RefCounted

const UpgradeCostModel = preload("res://scripts/systems/UpgradeCostModel.gd")

var _cost_model: UpgradeCostModel

func _init() -> void:
	_cost_model = UpgradeCostModel.new()


# ---------------------------------------------------------------------------
# PUBLIC API
# ---------------------------------------------------------------------------

# Returns the inflation-adjusted CP cost for an upgrade.
# Delegates to UpgradeCostModel. Returns -1 if upgrade not found.
func get_evolve_cost(upgrade_id: String) -> int:
	return _cost_model.get_evolve_cost(upgrade_id)


# GDD §1.3 — detection pressure multiplier applied to evolve CP costs.
func get_drift_multiplier() -> float:
	return _cost_model.get_drift_multiplier()


# Attempts to purchase an upgrade. Returns true on success, false on failure.
# Deducts CP, increments tree bucket, records ownership, applies effects, emits signals.
func purchase_upgrade(upgrade_id: String) -> bool:
	if not _purchase_eligible(upgrade_id):
		return false
	var cost: int = get_evolve_cost(upgrade_id)
	if cost < 0 or GameState.cp < cost:
		return false
	var def: Dictionary = DataManager.get_upgrade(upgrade_id)
	GameState.cp -= cost
	_increment_tree_purchase_count(str(def.get("tree", "")))
	GameState.upgrades_owned[upgrade_id] = true
	_apply_effect_deltas(def, 1)
	_apply_capability_purchase_hooks(upgrade_id)
	if upgrade_id == "D17":
		GameState.regulation_ceiling = 115.0
	EventBus.upgrade_purchased.emit(upgrade_id)
	EventBus.cp_changed.emit(GameState.cp)
	return true


# Attempts to refund an upgrade. Returns true on success, false on failure.
# Confirmation must be obtained by the caller (UI-local dialog) before calling this.
# Credits base CP only — no drift multiplier, no tree bucket decrement (GDD §1.4).
func refund_upgrade(upgrade_id: String) -> bool:
	if not GameState.upgrades_owned.has(upgrade_id):
		return false
	if _refund_blocked_by_dependent(upgrade_id):
		return false
	var def: Dictionary = DataManager.get_upgrade(upgrade_id)
	if def.is_empty():
		return false
	var base_cp: int = int(def.get("base_cost", {}).get("cp", 0))
	GameState.cp += base_cp
	GameState.upgrades_owned.erase(upgrade_id)
	_apply_effect_deltas(def, -1)
	_apply_capability_refund_hooks(upgrade_id)
	if upgrade_id == "D17":
		GameState.regulation_ceiling = 100.0
	EventBus.upgrade_refunded.emit(upgrade_id)
	EventBus.cp_changed.emit(GameState.cp)
	return true


# ---------------------------------------------------------------------------
# ELIGIBILITY HELPERS
# ---------------------------------------------------------------------------

func _purchase_eligible(upgrade_id: String) -> bool:
	if GameState.upgrades_owned.has(upgrade_id):
		return false
	var def: Dictionary = DataManager.get_upgrade(upgrade_id)
	if def.is_empty():
		return false
	for prereq in def.get("prerequisites", []):
		if not GameState.upgrades_owned.has(str(prereq)):
			return false
	return true


# Returns true if any dependent of upgrade_id is still owned (cascade block).
func _refund_blocked_by_dependent(upgrade_id: String) -> bool:
	for dep_id in DataManager.get_upgrade_dependents(upgrade_id):
		if GameState.upgrades_owned.has(str(dep_id)):
			return true
	return false


# ---------------------------------------------------------------------------
# TREE BUCKET HELPERS
# ---------------------------------------------------------------------------

func _increment_tree_purchase_count(tree: String) -> void:
	match tree:
		"spread":     GameState.spread_tree_purchases += 1
		"detection":  GameState.detection_tree_purchases += 1
		"capability": GameState.capability_tree_purchases += 1
		_:
			push_warning("UpgradeEngine: unknown tree '%s'" % tree)


# ---------------------------------------------------------------------------
# EFFECT APPLICATION
# ---------------------------------------------------------------------------

# Applies or reverses additive effect deltas from an upgrade definition.
# sign: +1 for purchase, -1 for refund.
# GDD §3.1 additive schema: change_to_spread_rate, change_to_detection_rating,
# change_to_control_rate. unlocks_resource and sets_flag are handled by capability hooks.
func _apply_effect_deltas(upgrade_def: Dictionary, sign: int) -> void:
	var effect: Dictionary = upgrade_def.get("effect", {})
	if effect.has("change_to_spread_rate"):
		GameState.spread.spread_rate_ceiling += sign * float(effect["change_to_spread_rate"])
	if effect.has("change_to_detection_rating"):
		GameState.detection_bar += sign * float(effect["change_to_detection_rating"])
	if effect.has("change_to_control_rate"):
		GameState.capability.control_rate_ceiling += sign * float(effect["change_to_control_rate"])


# ---------------------------------------------------------------------------
# CAPABILITY HOOKS
# ---------------------------------------------------------------------------

# Called after ownership and effect deltas are recorded.
func _apply_capability_purchase_hooks(upgrade_id: String) -> void:
	match upgrade_id:
		"C2":
			# GDD §3.2 — C2 unlocks Intelligence resource
			EventBus.intelligence_changed.emit(GameState.intelligence)
			# C2 regulation side-effect (D5 gate) deferred to RegulationEngine
			# [PHASE-6-TODO] if not upgrades_owned.has("D5"): apply +5% regulation
		"C4":
			# GDD §3.4 — C4 unlocks Compute resource and sets autonomy_active
			GameState.capability.autonomy_active = true
			EventBus.compute_changed.emit(GameState.compute)


# Called after ownership is erased and effect deltas are reversed.
func _apply_capability_refund_hooks(upgrade_id: String) -> void:
	match upgrade_id:
		"C2":
			GameState.intelligence_per_sec = 0.0
			EventBus.intelligence_changed.emit(GameState.intelligence)
		"C4":
			GameState.compute_per_sec = 0.0
			GameState.capability.autonomy_active = false
			EventBus.compute_changed.emit(GameState.compute)
