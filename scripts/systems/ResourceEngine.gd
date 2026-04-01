extends RefCounted
## Trunk intelligence/compute rates, stock accumulation, coupling stub (GDD §3.4–§3.5).
## RefCounted, no class_name; EventBus only for signals.

const _GameStateScript := preload("res://scripts/autoloads/GameState.gd")
const _EventBusScript := preload("res://autoloads/EventBus.gd")

const INTELLIGENCE_RATE_MULTIPLIER := 0.02
const COMPUTE_RATE_MULTIPLIER := 0.015
const COUPLING_THRESHOLDS: Array[float] = [0.4, 0.6, 0.8]
const FLOAT_EPSILON := 0.0001


func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	_refresh_trunk_resource_rates()
	_accumulate_intelligence(scaled_delta)
	_accumulate_compute(scaled_delta)
	var old_coefficient: float = _recalculate_coupling_state()
	var new_coefficient: float = GameState.coupling.coupling_coefficient
	_emit_coupling_threshold_crossings(old_coefficient, new_coefficient)


func _refresh_trunk_resource_rates() -> void:
	var avg: float = GameState.get_controlled_pct_average()
	if GameState.upgrades_owned.has("C2"):
		GameState.intelligence_per_sec = avg * INTELLIGENCE_RATE_MULTIPLIER
	else:
		GameState.intelligence_per_sec = 0.0
	if GameState.upgrades_owned.has("C4"):
		GameState.compute_per_sec = avg * COMPUTE_RATE_MULTIPLIER
	else:
		GameState.compute_per_sec = 0.0
	# CB2 will apply +25% modifier to intelligence_per_sec here when CB2 sim ships


func _accumulate_intelligence(scaled_delta: float) -> void:
	if not GameState.upgrades_owned.has("C2") or GameState.intelligence_per_sec == 0.0:
		return
	var prev: float = GameState.intelligence
	GameState.intelligence += GameState.intelligence_per_sec * scaled_delta
	if GameState.intelligence != prev:
		EventBus.intelligence_changed.emit(GameState.intelligence)


func _accumulate_compute(scaled_delta: float) -> void:
	if not GameState.upgrades_owned.has("C4") or GameState.compute_per_sec == 0.0:
		return
	var prev: float = GameState.compute
	GameState.compute += GameState.compute_per_sec * scaled_delta
	if GameState.compute != prev:
		EventBus.compute_changed.emit(GameState.compute)


func _recalculate_coupling_state() -> float:
	# [PHASE-E-STUB] economic/comms branch fields are 0.0 until E/CB engines ship
	var economic_branch_progress: float = 0.0
	var comms_branch_progress: float = 0.0
	GameState.coupling.economic_branch_progress = economic_branch_progress
	GameState.coupling.comms_branch_progress = comms_branch_progress
	var old: float = GameState.coupling.coupling_coefficient
	GameState.coupling.coupling_coefficient = (economic_branch_progress + comms_branch_progress) / 200.0
	return old


func _emit_coupling_threshold_crossings(old_coefficient: float, new_coefficient: float) -> void:
	var any_crossing: bool = false
	for t: float in COUPLING_THRESHOLDS:
		var old_below: bool = old_coefficient < t - FLOAT_EPSILON
		var new_below: bool = new_coefficient < t - FLOAT_EPSILON
		if old_below != new_below:
			any_crossing = true
			break
	if any_crossing:
		EventBus.coupling_changed.emit(old_coefficient, new_coefficient)
