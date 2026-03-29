# Autoload singleton — pure state and invariants only. No tick, no signals.
extends Node

# BASE_RATE — starting value for both spread_rate_ceiling and actual_spread_rate.
# [BALANCE-TBD] — resolve during Phase 14 balance pass (GDD §2.2).
const BASE_RATE: float = 0.01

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
# --- Spread Rate Fields (GDD §2.2) ---
# spread_rate_ceiling: max spread rate achievable given current upgrades.
#   default = BASE_RATE. Raised by Spread Tree upgrades; lowered by
#   AdversaryEngine effects and upgrade refunds.
# actual_spread_rate: current real spread rate; drifts toward ceiling each tick.
#   Formula: actual_spread_rate += (spread_rate_ceiling - actual_spread_rate) × DRIFT_SPEED × delta
#   Drift runs in both directions. Never snaps instantly. Never exceeds ceiling.
var spread_rate_ceiling: float = BASE_RATE
var actual_spread_rate: float = BASE_RATE

var infiltration_map: Dictionary = {}
# Keys: country_id (String). Values: Dictionary with at minimum:
#   controlled_pct (float), is_seeded (bool), local_regulation (float).
# Populated by Phase 4 (InfiltrationEngine). Empty until then.

var game_speed: float = 1.0
# Drives sim integration (GDD §2.7). Consumers use: scaled_delta = delta * GameState.game_speed
# Engine.time_scale must NEVER be set to game_speed — this causes double speed application (GDD BUG-2).
# Values: 0.0 = paused, 1.0 = normal, 2.0 = fast (Phase 9 §9.12 maps UI to these).

# --- Detection Tree Runtime Flags (GDD §3.3) ---
var forensic_dead_end_rate: float = 0.0
# D9: fraction of investigation events converted to dead ends. Read by AdversaryEngine.

var misattribution_active: bool = false
# D12: when true, government-response events roll for redirection. Read by AdversaryEngine.

var alert_fatigue_active: bool = false
# D13: when true, passive regulation decays each turn and adversary event frequency is reduced.

var d14_negation_count: int = 0
# D14: incremented each time a successful investigation is negated. Triggers EVT_SUSPICIOUS_DORMANCY
# when threshold is hit (threshold is BALANCE-TBD — AdversaryEngine will own the constant).

var disinformation_action_ready: bool = false
# D15: BAIT action gate. Set true by AdversaryEngine timer; cleared on player use (HUD §9.4).

var clean_logs_event_cooldown: float = 0.0
# D16: countdown timer between EVT_CLEAN_LOGS firings. Driven by AdversaryEngine each tick.

var incoming_adversary_action: String = ""
# D17: populated by AdversaryEngine when D17 owned. Empty string = no warning active.
# UI reads this each frame; AdversaryEngine is sole writer.

var autonomy_active: bool = false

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
	spread_rate_ceiling = BASE_RATE
	actual_spread_rate = BASE_RATE
	game_speed = 1.0
	# Detection tree flags:
	forensic_dead_end_rate = 0.0
	misattribution_active = false
	alert_fatigue_active = false
	d14_negation_count = 0
	disinformation_action_ready = false
	clean_logs_event_cooldown = 0.0
	incoming_adversary_action = ""
	autonomy_active = false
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
func transfer_controlled(_country_id: String, amount: float, source_tag: String) -> float:
	# [PHASE-4.1-STUB] — body not yet implemented.
	# infiltration_map and controlled_pct are defined in Phase 1 country state work.
	push_warning("transfer_controlled called before Phase 4.1 implementation: " + source_tag)
	return amount
