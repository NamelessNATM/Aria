# Autoload singleton — pure state and invariants only. No tick; state_reset only (GDD §9.5).
extends Node

const SpreadBranchState = preload("res://scripts/autoloads/SpreadBranchState.gd")
const ControlBranchState = preload("res://scripts/autoloads/ControlBranchState.gd")
const DetectionBranchState = preload("res://scripts/autoloads/DetectionBranchState.gd")
const CapabilityBranchState = preload("res://scripts/autoloads/CapabilityBranchState.gd")
const CouplingState = preload("res://scripts/autoloads/CouplingState.gd")
const AdversaryRuntimeState = preload("res://scripts/autoloads/AdversaryRuntimeState.gd")
const PassiveCpPipeline = preload("res://scripts/autoloads/PassiveCpPipeline.gd")

# BASE_RATE — starting value for both spread_rate_ceiling and actual_spread_rate.
# [BALANCE-TBD] — resolve during Phase 14 balance pass (GDD §2.2).
const BASE_RATE: float = 0.01
# GDD §2.6 / §530 — default run entry until CountrySelect writes a chosen id.
const DEFAULT_RUN_ENTRY_COUNTRY_ID: String = "usa"

var starting_country_id: String = ""

var cp: int = 10
var cp_accumulator: float = 0.0
# Computed each tick by PassiveCpPipeline.refresh_cp_per_sec. Sum of (controlled_pct × country_cp_multiplier) across all seeded countries. [BALANCE-TBD]
var stream_b_rate: float = 0.0
var cp_per_sec: float = 0.0
var current_tick: int = 0

# --- Upgrade Tree Purchase Counters ---
var spread_tree_purchases: int = 0
var detection_tree_purchases: int = 0
var detection_bar: float = 0.0
var detection_fired: Dictionary = {}
var world_alerted: bool = false
var capability_tree_purchases: int = 0
var upgrades_owned: Dictionary = {}
# Set-pattern: { upgrade_id: true }. Use .has("C1") to test ownership.
var global_regulation: float = 0.0
var regulation_delta_per_sec: float = 0.0
# 0–100. Written by UpgradeEngine / AdversaryEngine. Read by cost drift formula.

# Regulation ceiling — baseline 100.0; 115.0 when D17 is owned.
# [WBS-6.2-TODO] D17 toggle not yet implemented; UpgradeEngine will write this on purchase/refund.
var regulation_ceiling: float = 100.0

# --- Run tracking & last-run snapshot (GDD §8.6 / §12.2) ---
var run_seconds: float = 0.0          # Raw wall-clock seconds elapsed this run (game_speed > 0 only)
var regulation_peak: float = 0.0      # Highest global_regulation reached this run
var last_run_final_score: float = 0.0 # Score computed at run end by RunScoreCalculator
var last_run_run_seconds: float = 0.0 # run_seconds value at run end
var last_run_regulation_peak: float = 0.0 # regulation_peak value at run end
var last_run_ending_id: String = ""   # Ending id string at run end (e.g. "formal_surrender", "shutdown", "stalemate")
var last_run_upgrades_purchased_count: int = 0  # Count of upgrades_owned at run end
var last_run_countries_controlled: int = 0       # Count of countries at controlled_pct >= 99.9 at run end
var last_run_global_regulation_end: float = 0.0  # global_regulation value at run end (not peak)

# --- Resource Stocks ---
var intelligence: float = 0.0
var compute: float = 0.0

# --- Derived Resource Rates ---
# intelligence_per_sec: set to controlled_pct_average × 0.02 when C2 is owned (ResourceEngine; GDD §3.4)
# compute_per_sec:      set to controlled_pct_average × 0.015 when C4 is owned (ResourceEngine; GDD §3.4)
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

## News ticker pending lines: Array of Dictionary with at least "text": String; drained by RunHud each tick.
var ticker_queue: Array = []

var game_speed: float = 1.0
# Drives sim integration (GDD §2.7). Consumers use: scaled_delta = delta * GameState.game_speed
# Engine.time_scale must NEVER be set to game_speed — this causes double speed application (GDD BUG-2).
# Values: 0.0 = paused, 1.0 = normal, 2.0 = fast (Phase 9 §9.12 maps UI to these).

var pushback_disabled_permanent: bool = false

## When true, next WorldMap._ready() skips reset_for_new_run() (main menu restore). Consumed once.
var _world_map_preserve_state_once: bool = false

# --- Branch State Resources ---
var spread: SpreadBranchState
var control: ControlBranchState
var detection: DetectionBranchState
var capability: CapabilityBranchState
var coupling: CouplingState
var adversary_runtime: AdversaryRuntimeState

# --- Transfer Source Tags (GDD §2.2 / §11.4) ---
# Passed to transfer_controlled() as source_tag.
# Used for debug logging and balance tracing.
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
const TRANSFER_SOURCE_CONTROL_ENGINE: String = "control_engine"
# spread_pct transfer sources — parallel to TRANSFER_SOURCE_* above
# [REFACTOR-DEFERRED: GameState approaching 200-line ceiling — consider TransferEngine extraction]
const TRANSFER_SOURCE_SPREAD_INFILTRATION: String = "spread_infiltration"
const TRANSFER_SOURCE_SPREAD_PUSHBACK:     String = "spread_pushback"
const TRANSFER_SOURCE_SPREAD_ROUTE_TIMER:  String = "spread_route_timer"
const TRANSFER_SOURCE_SPREAD_EVENT:        String = "spread_event"
const TRANSFER_SOURCE_SPREAD_STARTING:     String = "spread_starting"
const TRANSFER_SOURCE_SPREAD_DEBUG:        String = "spread_debug"
const TRANSFER_SOURCE_SPREAD_S9: String = "spread_s9"
const DRIFT_SPEED: float = 2.0          # [BALANCE-TBD] — spread rate exponential approach speed; GDD §2.2
const SEED_MIN: int = 1                 # [BALANCE-TBD] — min controlled_pct seeded on route fire; GDD §2.3
const SEED_MAX: int = 10               # [BALANCE-TBD] — max controlled_pct seeded on route fire; GDD §2.3
const S2_UPGRADE_ID: String = "S2"  # upgrade id for S2 (WiFi Proximity) snowball ×5; GDD §3.2

func _ready() -> void:
	spread = SpreadBranchState.new()
	control = ControlBranchState.new()
	detection = DetectionBranchState.new()
	capability = CapabilityBranchState.new()
	coupling = CouplingState.new()
	adversary_runtime = AdversaryRuntimeState.new()

func _reset_cp_for_new_run() -> void:
	var _chosen_country: String = starting_country_id if starting_country_id != "" else DEFAULT_RUN_ENTRY_COUNTRY_ID
	upgrades_owned.clear()
	global_regulation = 0.0
	cp = 10
	cp_accumulator = 0.0
	stream_b_rate = 0.0
	spread_tree_purchases = 0
	detection_tree_purchases = 0
	capability_tree_purchases = 0
	intelligence = 0.0
	compute = 0.0
	intelligence_per_sec = 0.0
	compute_per_sec = 0.0
	spread.reset(BASE_RATE)
	control.reset()
	game_speed = 1.0
	starting_country_id = ""
	pushback_disabled_permanent = false
	detection.reset()
	capability.reset()
	coupling.reset()
	adversary_runtime.reset()
	fired_events.clear()
	ticker_queue.clear()
	detection_fired.clear()
	world_alerted = false
	route_timer_map.clear()
	infiltration_map.clear()
	for country_id_variant in DataManager.get_all_country_ids():
		var cid: String = str(country_id_variant)
		infiltration_map[cid] = {
			"controlled_pct": 0.0,
			"spread_pct": 0.0,
			"peak_spread_pct": 0.0,
			"spread_rate_multiplier": 1.0,
			"is_seeded": false,
			"ic_current": 1.0,
			"is_stronghold": false,
			"local_regulation": 0.0,
			"regulation_rate": 0.0,
		}
	if infiltration_map.has(_chosen_country):
		infiltration_map[_chosen_country]["is_seeded"] = true
		transfer_spread(_chosen_country, 1.0, "run_start_seed")
	PassiveCpPipeline.refresh_cp_per_sec()
	EventBus.state_reset.emit()
	# Reset regulation state for new run.
	global_regulation = 0.0
	regulation_delta_per_sec = 0.0
	regulation_ceiling = 100.0
	run_seconds = 0.0
	current_tick = 0
	regulation_peak = 0.0
	for country_id in infiltration_map:
		infiltration_map[country_id]["local_regulation"] = 0.0

# Public entry point for stats screen and menu navigation.
func reset_for_new_run() -> void:
	_reset_cp_for_new_run()


func request_world_map_preserve_state() -> void:
	_world_map_preserve_state_once = true


func consume_world_map_preserve_state() -> bool:
	var out: bool = _world_map_preserve_state_once
	_world_map_preserve_state_once = false
	return out


func tick_passive_cp(scaled_delta: float) -> int:
	return PassiveCpPipeline.tick_passive_cp(scaled_delta)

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


## HUD-only: mean controlled_pct across every country in infiltration_map (all 14 at run start).
## Distinct from get_global_influence() (seeded-only average) used by BurstNodeManager / economy.
func get_hud_world_influence_pct() -> float:
	var n: int = infiltration_map.size()
	if n == 0:
		return 0.0
	var total: float = 0.0
	for country_id in infiltration_map:
		var state: Dictionary = infiltration_map[country_id]
		total += float(state.get("controlled_pct", 0.0))
	return total / float(n)


func get_spread_pct_average() -> float:
	var total: float = 0.0
	var count: int = 0
	for country_id in infiltration_map:
		var entry: Variant = infiltration_map[country_id]
		if entry.get("is_seeded", false):
			total += entry.get("spread_pct", 0.0)
			count += 1
	if count == 0:
		return 0.0
	return total / float(count)


# Named alias for get_global_influence().
# controlled_pct_average = mean controlled_pct across seeded countries.
# Used by ResourceEngine (C2/C4 formulas) and Stream B CP income.
func get_controlled_pct_average() -> float:
	return get_global_influence()


# [STUB] Returns 0 until Phase 5 upgrade tree is implemented.
# Phase 5 will replace this with a real lookup against upgrades_owned.
# Used by BurstNodeManager for CONTROL reward scaling (GDD §1.2).
func get_highest_upgrade_tier() -> int:
	var highest: int = 0
	for id in upgrades_owned.keys():
		var def: Dictionary = DataManager.get_upgrade(str(id))
		if def.is_empty():
			continue
		var t: int = int(def.get("tier", 0))
		if t > highest:
			highest = t
	return highest


# --- Transfer API (GDD §2.2) ---

# transfer_controlled — the single method through which ALL Controlled% changes flow.
#
# Parameters:
#   country_id  : String  — target country key (matches infiltration_map key).
#   amount      : float   — delta to apply.
#                           Positive = gain control (ARIA expands).
#                           Negative = lose control (pushback, remediation, etc.)
#   source_tag  : String  — use a TRANSFER_SOURCE_* constant above.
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
func transfer_controlled(country_id: String, amount: float, source_tag: String) -> float:
	if not infiltration_map.has(country_id):
		push_warning(
			"transfer_controlled: country_id not in infiltration_map: " + country_id + " (source: " + source_tag + ")"
		)
		return amount
	var current: float = infiltration_map[country_id].get("controlled_pct", 0.0)
	var raw: float = current + amount
	var spread_ceil: float = infiltration_map[country_id].get("spread_pct", 100.0)
	var next: float = clampf(raw, 0.0, spread_ceil)
	infiltration_map[country_id]["controlled_pct"] = next
	var remainder: float = raw - next
	return remainder

func transfer_spread(country_id: String, amount: float, source_tag: String) -> float:
	if not infiltration_map.has(country_id):
		push_warning("transfer_spread: unknown country_id '%s' (source: %s)" % [country_id, source_tag])
		return amount
	var current: float = infiltration_map[country_id].get("spread_pct", 0.0)
	var raw: float = current + amount
	var next: float = clampf(raw, 0.0, 100.0)
	infiltration_map[country_id]["spread_pct"] = next
	return raw - next

# Single write path for per-country local_regulation.
# Returns the overflow (positive = clamped above ceiling, negative = clamped below 0).
# [ADVERSARY-STUB] ceiling is fixed at regulation_ceiling until D17 ladder is wired.
func transfer_local_regulation(country_id: String, amount: float, source_tag: String) -> float:
	if not infiltration_map.has(country_id):
		push_warning("transfer_local_regulation: unknown country_id '%s' (source: %s)" % [country_id, source_tag])
		return amount
	var current: float = infiltration_map[country_id].get("local_regulation", 0.0)
	var raw: float = current + amount
	var next: float = maxf(raw, 0.0)
	infiltration_map[country_id]["local_regulation"] = next
	return raw - next


func serialise() -> Dictionary:
	return {
		"starting_country_id": starting_country_id,
		"cp": cp,
		"cp_accumulator": cp_accumulator,
		"detection_bar": detection_bar,
		"detection_fired": detection_fired.duplicate(true),
		"world_alerted": world_alerted,
		"upgrades_owned": upgrades_owned.duplicate(),
		"spread_tree_purchases": spread_tree_purchases,
		"detection_tree_purchases": detection_tree_purchases,
		"capability_tree_purchases": capability_tree_purchases,
		"global_regulation": global_regulation,
		"regulation_ceiling": regulation_ceiling,
		"regulation_peak": regulation_peak,
		"run_seconds": run_seconds,
		"intelligence": intelligence,
		"compute": compute,
		"infiltration_map": infiltration_map.duplicate(true),
		"route_timer_map": route_timer_map.duplicate(),
		"fired_events": fired_events.duplicate(),
		"pushback_disabled_permanent": pushback_disabled_permanent,
		"last_run_final_score": last_run_final_score,
		"last_run_run_seconds": last_run_run_seconds,
		"last_run_regulation_peak": last_run_regulation_peak,
		"last_run_ending_id": last_run_ending_id,
		"last_run_upgrades_purchased_count": last_run_upgrades_purchased_count,
		"last_run_countries_controlled": last_run_countries_controlled,
		"last_run_global_regulation_end": last_run_global_regulation_end,
		"spread": spread.to_dict(),
		"control": control.to_dict(),
		"detection": detection.to_dict(),
		"capability": capability.to_dict(),
		"coupling": coupling.to_dict(),
		"adversary_runtime": adversary_runtime.to_dict(),
	}


func deserialise(d: Dictionary) -> void:
	starting_country_id = str(d.get("starting_country_id", ""))
	cp = int(d.get("cp", 10))
	cp_accumulator = float(d.get("cp_accumulator", 0.0))
	detection_bar = float(d.get("detection_bar", 0.0))
	detection_fired = d.get("detection_fired", {}).duplicate(true)
	world_alerted = bool(d.get("world_alerted", false))
	upgrades_owned = d.get("upgrades_owned", {}).duplicate()
	spread_tree_purchases = int(d.get("spread_tree_purchases", 0))
	detection_tree_purchases = int(d.get("detection_tree_purchases", 0))
	capability_tree_purchases = int(d.get("capability_tree_purchases", 0))
	global_regulation = float(d.get("global_regulation", 0.0))
	regulation_ceiling = float(d.get("regulation_ceiling", 100.0))
	regulation_peak = float(d.get("regulation_peak", 0.0))
	run_seconds = float(d.get("run_seconds", 0.0))
	intelligence = float(d.get("intelligence", 0.0))
	compute = float(d.get("compute", 0.0))
	infiltration_map = d.get("infiltration_map", {}).duplicate(true)
	route_timer_map = d.get("route_timer_map", {}).duplicate()
	fired_events = d.get("fired_events", {}).duplicate()
	pushback_disabled_permanent = bool(d.get("pushback_disabled_permanent", false))
	last_run_final_score = float(d.get("last_run_final_score", 0.0))
	last_run_run_seconds = float(d.get("last_run_run_seconds", 0.0))
	last_run_regulation_peak = float(d.get("last_run_regulation_peak", 0.0))
	last_run_ending_id = str(d.get("last_run_ending_id", ""))
	last_run_upgrades_purchased_count = int(d.get("last_run_upgrades_purchased_count", 0))
	last_run_countries_controlled = int(d.get("last_run_countries_controlled", 0))
	last_run_global_regulation_end = float(d.get("last_run_global_regulation_end", 0.0))
	if d.has("spread"):
		spread.from_dict(d["spread"])
	if d.has("control"):
		control.from_dict(d["control"])
	if d.has("detection"):
		detection.from_dict(d["detection"])
	if d.has("capability"):
		capability.from_dict(d["capability"])
	if d.has("coupling"):
		coupling.from_dict(d["coupling"])
	if d.has("adversary_runtime"):
		adversary_runtime.from_dict(d["adversary_runtime"])
	PassiveCpPipeline.refresh_cp_per_sec()
