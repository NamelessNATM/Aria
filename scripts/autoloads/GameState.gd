# Autoload singleton — pure state and invariants only. No tick, no signals.
extends Node

var cp: int = 10
var cp_accumulator: float = 0.0
var stream_a_rate: float = 0.0 # [BALANCE-TBD] — no starting value in GDD.
var cp_per_sec: float = 0.0

# --- Upgrade Tree Purchase Counters ---
var spread_tree_purchases: int = 0
var detection_tree_purchases: int = 0
var capability_tree_purchases: int = 0

# --- Resource Stocks ---
var intelligence: float = 0.0
var compute: float = 0.0

# --- Derived Resource Rates ---
# intelligence_per_sec: set to controlled_pct_average × 0.02 on C1 purchase (ResourceEngine)
# compute_per_sec:      set to controlled_pct_average × 0.015 on C2 purchase (ResourceEngine)
# Both are 0.0 until the corresponding capability upgrade is owned.
var intelligence_per_sec: float = 0.0
var compute_per_sec: float = 0.0


func _reset_cp_for_new_run() -> void:
	cp = 10
	cp_accumulator = 0.0
	stream_a_rate = 0.0
	spread_tree_purchases = 0
	detection_tree_purchases = 0
	capability_tree_purchases = 0
	intelligence = 0.0
	compute = 0.0
	intelligence_per_sec = 0.0
	compute_per_sec = 0.0
	_refresh_cp_per_sec()


func _refresh_cp_per_sec() -> void:
	# Stream A only until Stream B exists.
	cp_per_sec = stream_a_rate


func _step_cp_accumulator(scaled_delta: float) -> void:
	# cp_per_sec used as integrand — equals stream_a_rate until Stream B lands.
	cp_accumulator += cp_per_sec * scaled_delta


func _flush_cp_accumulator_to_balance() -> int:
	var delta_cp: int = 0
	while cp_accumulator >= 1.0:
		var whole: int = int(cp_accumulator)
		cp += whole
		delta_cp += whole
		cp_accumulator = fmod(cp_accumulator, 1.0)
	return delta_cp


func tick_passive_cp(scaled_delta: float) -> int:
	_refresh_cp_per_sec()
	_step_cp_accumulator(scaled_delta)
	return _flush_cp_accumulator_to_balance()
