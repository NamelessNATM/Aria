# UpgradeCostModel.gd
# Pure cost calculation for the upgrade system.
# GDD ref: §1.3 (cost formula), §3.1 (TREE_COST_STEP per tier and tree)
# No signals. No state mutation. Reads GameState and DataManager only.

extends RefCounted

# GDD §3.1 — cost step added per prior purchase in the same tree bucket
const CAPABILITY_TREE_COST_STEP: int = 6
const TIER_TREE_COST_STEP: Dictionary = { 1: 3, 2: 5, 3: 8 }

# Returns the tree cost step for a given upgrade definition.
# Capability tree uses a flat step regardless of tier.
func _tree_cost_step_for_upgrade(upgrade_def: Dictionary) -> int:
	if str(upgrade_def.get("tree", "")) == "capability":
		return CAPABILITY_TREE_COST_STEP
	var tier: int = int(upgrade_def.get("tier", 0))
	if not TIER_TREE_COST_STEP.has(tier):
		push_warning("UpgradeCostModel: unknown tier %d — defaulting step to 0" % tier)
		return 0
	return TIER_TREE_COST_STEP[tier]

# GDD §3.1 — drift_multiplier = 1.0 + (global_regulation / 100) × 0.8
func _drift_multiplier() -> float:
	return 1.0 + (GameState.global_regulation / 100.0) * 0.8


## Current detection pressure cost multiplier (read-only; HUD / upgrade terminal).
func get_drift_multiplier() -> float:
	return _drift_multiplier()

# Returns the number of prior purchases in the same tree bucket.
func _tree_purchase_count(tree: String) -> int:
	match tree:
		"spread":      return GameState.spread_tree_purchases
		"detection":   return GameState.detection_tree_purchases
		"capability":  return GameState.capability_tree_purchases
		_:
			push_warning("UpgradeCostModel: unknown tree '%s'" % tree)
			return 0

# GDD §1.3 cost formula:
# actual_cost = ceil((base_cost_cp + tree_purchases × step) × drift_multiplier)
# Intelligence/Compute parts of E/CB costs are fixed — no tree-purchase inflation.
# Returns -1 if the upgrade_id is not found in DataManager.
func get_evolve_cost(upgrade_id: String) -> int:
	var def: Dictionary = DataManager.get_upgrade(upgrade_id)
	if def.is_empty():
		push_warning("UpgradeCostModel: upgrade '%s' not found" % upgrade_id)
		return -1
	var base_cp: int = int(def.get("base_cost", {}).get("cp", 0))
	var tree: String = str(def.get("tree", ""))
	var step: int = _tree_cost_step_for_upgrade(def)
	var purchases: int = _tree_purchase_count(tree)
	var raw: float = (base_cp + purchases * step) * _drift_multiplier()
	return ceili(raw)
