# Autoload singleton — pure state and invariants only. No tick; state_reset only (GDD §9.5).
extends Node

const SpreadBranchState = preload("res://scripts/autoloads/SpreadBranchState.gd")
const DetectionBranchState = preload("res://scripts/autoloads/DetectionBranchState.gd")
const CapabilityBranchState = preload("res://scripts/autoloads/CapabilityBranchState.gd")
const CouplingState = preload("res://scripts/autoloads/CouplingState.gd")
const AdversaryRuntimeState = preload("res://scripts/autoloads/AdversaryRuntimeState.gd")

# BASE_RATE — starting value for both spread_rate_ceiling and actual_spread_rate.
# [BALANCE-TBD] — resolve during Phase 14 balance pass (GDD §2.2).
const BASE_RATE: float = 0.01

var cp: int = 10
var cp_accumulator: float = 0.0
var stream_a_rate: float = 0.0 # [BALANCE-TBD] — no starting value in GDD.
# Computed each tick by _refresh_cp_per_sec. Sum of (controlled_pct × country_cp_multiplier) across all seeded countries. [BALANCE-TBD]
var stream_b_rate: float = 0.0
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
# --- Spread Rate Fields (GDD §2.2) ---
# spread_rate_ceiling: max spread rate achievable given current upgrades.
#   default = BASE_RATE. Raised by Spread Tree upgrades; lowered by
#   AdversaryEngine effects and upgrade refunds.
# actual_spread_rate: current real spread rate; drifts toward ceiling each tick.
#   Formula: actual_spread_rate += (spread_rate_ceiling - actual_spread_rate) × DRIFT_SPEED × delta
#   Drift runs in both directions. Never snaps instantly. Never exceeds ceiling.

var infiltration_map: Dictionary = {}
var route_timer_map: Dictionary = {}   # keyed "source_id:dest_id" e.g. "usa:uk", value float; populated by InfiltrationEngine at game start; GDD §2.3
# Keys: country_id (String). Values: Dictionary with at minimum:
#   controlled_pct (float), is_seeded (bool), local_regulation (float).
# Populated by Phase 4 (InfiltrationEngine). Empty until then.

## Shared fire-count ledger used by EventEngine to gate DAG prerequisites.
## Key: event_id (String, unique across events.json / world_responses.json /
##      world_environment.json). Value: int fire count for the current run.
## Counts are run-total only — cleared in _reset_cp_for_new_run().
## Save/load integration is deferred to SaveManager (later phase).
var fired_events: Dictionary = {}

var game_speed: float = 1.0
# Drives sim integration (GDD §2.7). Consumers use: scaled_delta = delta * GameState.game_speed
# Engine.time_scale must NEVER be set to game_speed — this causes double speed application (GDD BUG-2).
# Values: 0.0 = paused, 1.0 = normal, 2.0 = fast (Phase 9 §9.12 maps UI to these).

var pushback_disabled_permanent: bool = false

# --- Branch State Resources ---
var spread: SpreadBranchState
var detection: DetectionBranchState
var capability: CapabilityBranchState
var coupling: CouplingState
var adversary_runtime: AdversaryRuntimeState

# --- Transfer Source Tags (GDD §2.2 / §11.4) ---
# Passed to transfer_controlled() as source_tag.
# Used for debug logging and balance tracing.
# Add TRANSFER_SOURCE_ROUTE_TIMER when route seeding is implemented (Phase 4.3).
const TRANSFER_SOURCE_INFILTRATION: String = "infiltration"
const TRANSFER_SOURCE_REMEDIATION:  String = "remediation"
const TRANSFER_SOURCE_PUSHBACK:     String = "pushback"
const TRANSFER_SOURCE_S8_CASCADE:   String = "s8_cascade"
const TRANSFER_SOURCE_S11_CLOUD:    String = "s11_cloud"
const TRANSFER_SOURCE_S12_SUPPLY:   String = "s12_supply"
const TRANSFER_SOURCE_S14_UPDATE:   String = "s14_update"
const TRANSFER_SOURCE_ROUTE_TIMER:  String = "route_timer"
const TRANSFER_SOURCE_EVENT:        String = "event"
const TRANSFER_SOURCE_STARTING:     String = "starting"
const TRANSFER_SOURCE_DEBUG:        String = "debug"
const DRIFT_SPEED: float = 2.0          # [BALANCE-TBD] — spread rate exponential approach speed; GDD §2.2
const SEED_MIN: int = 1                 # [BALANCE-TBD] — min controlled_pct seeded on route fire; GDD §2.3
const SEED_MAX: int = 10               # [BALANCE-TBD] — max controlled_pct seeded on route fire; GDD §2.3
const S5_UPGRADE_ID: String = "s5_wifi_proximity"  # upgrade id for S5 snowball ×5 detection; GDD §3.2

func _ready() -> void:
	spread = SpreadBranchState.new()
	detection = DetectionBranchState.new()
	capability = CapabilityBranchState.new()
	coupling = CouplingState.new()
	adversary_runtime = AdversaryRuntimeState.new()

func _reset_cp_for_new_run() -> void:
	cp = 10
	cp_accumulator = 0.0
	stream_a_rate = 0.0
	stream_b_rate = 0.0
	spread_tree_purchases = 0
	detection_tree_purchases = 0
	capability_tree_purchases = 0
	intelligence = 0.0
	compute = 0.0
	intelligence_per_sec = 0.0
	compute_per_sec = 0.0
	spread.reset(BASE_RATE)
	game_speed = 1.0
	pushback_disabled_permanent = false
	detection.reset()
	capability.reset()
	coupling.reset()
	adversary_runtime.reset()
	fired_events.clear()
	route_timer_map.clear()
	_refresh_cp_per_sec()
	EventBus.state_reset.emit()


func _calculate_stream_b_rate() -> float:
	var total: float = 0.0
	for country_id in infiltration_map:
		var state: Dictionary = infiltration_map.get(country_id, {})
		if not state.get("is_seeded", false):
			continue
		var controlled_pct: float = state.get("controlled_pct", 0.0)
		var country_cp_multiplier: float = float(
			DataManager.get_country(String(country_id)).get("country_cp_multiplier", 1.0)
		)
		total += (controlled_pct / 100.0) * country_cp_multiplier
	return total


func _refresh_cp_per_sec() -> void:
	# Stream A (flat) + Stream B (infiltration) combined rate.
	stream_b_rate = _calculate_stream_b_rate()
	cp_per_sec = stream_a_rate + stream_b_rate


func _step_cp_accumulator(scaled_delta: float) -> void:
	# cp_per_sec used as integrand — Stream A + Stream B combined (see _refresh_cp_per_sec).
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


func get_global_influence() -> float:
	# Computed property (GDD §11.4) — never stored, no signal. Average controlled_pct across seeded countries only.
	# Called directly by HUD / WorldDataPanel on each display refresh (not a tick output).
	# Returns 0.0 if no countries are seeded (edge case: run start before first seed).
	var seeded_count: int = 0
	var total_controlled: float = 0.0
	for country_id in infiltration_map:
		var state: Dictionary = infiltration_map[country_id]
		if state.get("is_seeded", false):
			total_controlled += state.get("controlled_pct", 0.0)
			seeded_count += 1
	if seeded_count == 0:
		return 0.0
	return total_controlled / float(seeded_count)


# [STUB] Returns 0 until Phase 5 upgrade tree is implemented.
# Phase 5 will replace this with a real lookup against upgrades_owned.
# Used by BurstNodeManager for CONTROL reward scaling (GDD §1.2).
func get_highest_upgrade_tier() -> int:
	return 0


# --- Transfer API (GDD §2.2) ---

# transfer_controlled — the single method through which ALL Controlled% changes flow.
#
# Parameters:
#   _country_id : String  — target country key (matches infiltration_map key).
#                           Renamed with _ prefix until Phase 4.1 body is implemented.
#   amount      : float   — delta to apply.
#                           Positive = gain control (ARIA expands).
#                           Negative = lose control (pushback, remediation, etc.)
#   source_tag  : String  — use a TRANSFER_SOURCE_* constant above; logged in debug builds.
#
# Returns:
#   float — unapplied remainder after clamping to [0, 100].
#           Positive remainder = overflow above 100 (already at cap).
#           Negative remainder = underflow below 0 (already at floor).
#           Callers may discard the return value if they do not need overflow info.
#
# Permitted to write controlled_pct directly (bypassing this method):
#   - reset_state()   — initialisation only
#   - deserialise()   — save/load only
#   All other systems MUST call this method.
#
# Implementation body: Phase 4.1
func transfer_controlled(country_id: String, amount: float, source_tag: String) -> float:
	if not infiltration_map.has(country_id):
		push_warning(
			"transfer_controlled: country_id not in infiltration_map: " + country_id + " (source: " + source_tag + ")"
		)
		return amount
	var current: float = infiltration_map[country_id].get("controlled_pct", 0.0)
	var raw: float = current + amount
	var next: float = clampf(raw, 0.0, 100.0)
	infiltration_map[country_id]["controlled_pct"] = next
	var remainder: float = raw - next
	if OS.is_debug_build():
		print(
			"transfer_controlled: ",
			country_id,
			" ",
			source_tag,
			" amount=",
			amount,
			" current=",
			current,
			" next=",
			next,
			" remainder=",
			remainder
		)
	return remainder
