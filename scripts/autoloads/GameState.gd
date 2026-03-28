extends Node

signal cp_changed(value: float)
signal cp_per_sec_changed(value: float)
signal regulation_changed(value: float)
signal game_speed_changed(value: float)
signal tone_stage_changed(value: int)
signal run_time_changed(value: float)
signal regulation_peak_changed(value: float)
signal deception_score_changed(value: float)
signal countermeasures_used_changed(value: int)
signal c6_purchased_changed(value: bool)
signal difficulty_changed(value: int)
signal starting_country_changed(value: String)
signal controlled_pct_changed(country_id: String, value: float)
signal ic_changed(country_id: String, value: float)
signal country_seeded_changed(country_id: String, is_seeded: bool)
signal local_regulation_changed(country_id: String, value: float)
signal upgrades_owned_changed(upgrades: Array[String])
signal active_synergies_changed(synergies: Array[String])
signal state_reset()

class CountryState:
	var controlled_pct: float = 0.0
	var ic_current: float = 1.0
	var is_seeded: bool = false
	var local_regulation: float = 0.0

	func _init() -> void:
		controlled_pct = 0.0
		ic_current = 1.0
		is_seeded = false
		local_regulation = 0.0

# TODO [COUNTRY-DESIGN-PENDING]: Replace hardcoded list with dynamic load from countries.json to prevent manual sync requirement.
# Source: GDD §2.4 / data/countries.json — must match id fields exactly
const COUNTRY_IDS: Array[String] = [
	"usa", "canada", "uk", "france",
	"germany", "russia", "saudi_arabia", "india",
	"brazil", "south_africa", "china", "japan",
	"australia", "singapore"
]

# Source tags for transfer_controlled.
# Use these constants everywhere — never pass raw strings.
const TRANSFER_SOURCE_INFILTRATION = "infiltration_engine"
const TRANSFER_SOURCE_REMEDIATION = "adversary_remediation"
const TRANSFER_SOURCE_PUSHBACK = "pushback"
const TRANSFER_SOURCE_S8_CASCADE = "s8_cascade"
const TRANSFER_SOURCE_S11_CLOUD = "s11_cloud_takeover"
const TRANSFER_SOURCE_S12_SUPPLY = "s12_supply_chain"
const TRANSFER_SOURCE_S14_UPDATE = "s14_update_server"
const TRANSFER_SOURCE_EVENT = "event_effect"
const TRANSFER_SOURCE_STARTING = "starting_country"
const TRANSFER_SOURCE_DEBUG = "debug"
const TRANSFER_SOURCE_ROUTE_TIMER = "route_timer"

var cp: float = 10.0:
	set(value):
		cp = value
		cp_changed.emit(value)

var cp_per_sec: float = 0.0:
	set(value):
		cp_per_sec = value
		cp_per_sec_changed.emit(value)

var regulation: float = 0.0:
	set(value):
		regulation = value
		regulation_changed.emit(value)

var game_speed: float = 1.0:
	set(value):
		game_speed = clampf(value, 0.1, 10.0)
		Engine.time_scale = game_speed
		game_speed_changed.emit(value)

var run_time: float = 0.0:
	set(value):
		run_time = value
		run_time_changed.emit(value)

var regulation_peak: float = 0.0:
	set(value):
		regulation_peak = value
		regulation_peak_changed.emit(value)

var deception_score: float = 0.0:
	set(value):
		deception_score = value
		deception_score_changed.emit(value)

var countermeasures_used: int = 0:
	set(value):
		countermeasures_used = value
		countermeasures_used_changed.emit(value)

var c6_purchased: bool = false:
	set(value):
		c6_purchased = value
		c6_purchased_changed.emit(value)

var difficulty: int = 0:
	set(value):
		difficulty = value
		difficulty_changed.emit(value)

var starting_country: String = "":
	set(value):
		starting_country = value
		starting_country_changed.emit(value)

# infiltration_map: country_id (String) → CountryState
# 14 entries. Rebuilt from scratch by reset_state().
var infiltration_map: Dictionary = {}
var upgrades_owned: Array[String] = []
var active_synergies: Array[String] = []
var countermeasure_cooldowns: Dictionary = {}

func get_global_influence() -> float:
	var seeded: Array = COUNTRY_IDS.filter(
		func(id): return get_country_seeded(id))
	if seeded.is_empty():
		return 0.0
	var total: float = 0.0
	for id in seeded:
		total += get_controlled_pct(id)
	return total / seeded.size()

## ARIA voice / UI tone index 1–5 from mean controlled% on seeded countries.
## Thresholds match data/upgrades.json _meta (Stage 1: 0–20%, … Stage 5: 90–100%).
func get_tone_stage() -> int:
	var gi := get_global_influence()
	if gi < 20.0:
		return 1
	if gi < 40.0:
		return 2
	if gi < 70.0:
		return 3
	if gi < 90.0:
		return 4
	return 5

## Debug console / cheats: seed all countries and set each controlled% to target so GI ≈ target.
func debug_set_global_influence_uniform(target_gi: float) -> void:
	var t := clampf(target_gi, 0.0, 100.0)
	for cid in COUNTRY_IDS:
		set_country_seeded(cid, true)
		var cur := get_controlled_pct(cid)
		transfer_controlled(cid, t - cur, TRANSFER_SOURCE_DEBUG)

func get_country_seeded(country_id: String) -> bool:
	if country_id in infiltration_map:
		return infiltration_map[country_id].is_seeded
	return false

func reset_state() -> void:
	cp = 10.0
	cp_per_sec = 0.0
	regulation = 0.0
	game_speed = 1.0
	run_time = 0.0
	regulation_peak = 0.0
	deception_score = 0.0
	countermeasures_used = 0
	c6_purchased = false
	difficulty = 0
	starting_country = ""
	infiltration_map = {}
	for cid in COUNTRY_IDS:
		infiltration_map[cid] = CountryState.new()
	upgrades_owned = []
	active_synergies = []
	countermeasure_cooldowns = {}
	state_reset.emit()

func get_controlled_pct(country_id: String) -> float:
	if country_id in infiltration_map:
		return infiltration_map[country_id].controlled_pct
	return 0.0

func get_sector_infiltration(country_id: String, _sector_id: String) -> float:
	return get_controlled_pct(country_id)

# WARNING: Do not call set_controlled_pct directly from simulation engines.
# Use transfer_controlled() instead.
# set_controlled_pct is kept for internal use by transfer_controlled only.
# Direct callers: transfer_controlled, reset_state (initialisation only),
# deserialise (save load only).
func set_controlled_pct(country_id: String, value: float) -> void:
	if country_id not in infiltration_map:
		return
	infiltration_map[country_id].controlled_pct = clampf(value, 0.0, 100.0)
	controlled_pct_changed.emit(country_id, infiltration_map[country_id].controlled_pct)

func transfer_controlled(country_id: String, amount: float, source_tag: String) -> float:
	# Returns unapplied remainder (overflow above 100 or below 0)
	if country_id not in infiltration_map:
		push_error("transfer_controlled: unknown country_id " + country_id)
		return amount

	var current: float = get_controlled_pct(country_id)
	var new_value: float = clampf(current + amount, 0.0, 100.0)
	var applied: float = new_value - current
	var remainder: float = amount - applied

	if applied != 0.0:
		set_controlled_pct(country_id, new_value)
		_log_transfer(country_id, applied, source_tag)

	return remainder

func _log_transfer(country_id: String, amount: float, source_tag: String) -> void:
	# Debug audit trail for all controlled_pct changes.
	# source_tag identifies which system made the change.
	# Examples: "infiltration_engine", "adversary_remediation",
	# "s8_cascade", "s11_cloud_takeover", "event_effect", "starting_country"
	if OS.is_debug_build():
		print("[TRANSFER] %s | %s | %+.2f%% → %.2f%%" % [
			source_tag,
			country_id,
			amount,
			get_controlled_pct(country_id),
		])

func get_ic_current(country_id: String) -> float:
	if country_id in infiltration_map:
		return infiltration_map[country_id].ic_current
	return 1.0

func set_ic_current(country_id: String, value: float) -> void:
	if country_id not in infiltration_map:
		return
	var v := clampf(value, 0.0, 1.0)
	infiltration_map[country_id].ic_current = v
	ic_changed.emit(country_id, v)

func set_country_seeded(country_id: String, value: bool) -> void:
	if infiltration_map.has(country_id):
		infiltration_map[country_id].is_seeded = value
		country_seeded_changed.emit(country_id, value)

func get_local_regulation(country_id: String) -> float:
	if infiltration_map.has(country_id):
		return infiltration_map[country_id].local_regulation
	return 0.0

func set_local_regulation(country_id: String, value: float) -> void:
	if infiltration_map.has(country_id):
		var clamped_value := maxf(value, 0.0)
		infiltration_map[country_id].local_regulation = clamped_value
		local_regulation_changed.emit(country_id, clamped_value)

func add_upgrade(upgrade_id: String) -> void:
	if not upgrades_owned.has(upgrade_id):
		upgrades_owned.append(upgrade_id)
		upgrades_owned_changed.emit(upgrades_owned)

func remove_upgrade(upgrade_id: String) -> void:
	upgrades_owned.erase(upgrade_id)
	upgrades_owned_changed.emit(upgrades_owned)

func add_synergy(synergy_id: String) -> void:
	if not active_synergies.has(synergy_id):
		active_synergies.append(synergy_id)
		active_synergies_changed.emit(active_synergies)

func remove_synergy(synergy_id: String) -> void:
	active_synergies.erase(synergy_id)
	active_synergies_changed.emit(active_synergies)

func serialise() -> Dictionary:
	var result := {
		"cp": cp,
		"cp_per_sec": cp_per_sec,
		"regulation": regulation,
		"game_speed": game_speed,
		"run_time": run_time,
		"regulation_peak": regulation_peak,
		"deception_score": deception_score,
		"countermeasures_used": countermeasures_used,
		"c6_purchased": c6_purchased,
		"difficulty": difficulty,
		"starting_country": starting_country,
		"infiltration_map": _serialise_infiltration_map(),
		"upgrades_owned": upgrades_owned,
		"active_synergies": active_synergies,
		"countermeasure_cooldowns": countermeasure_cooldowns.duplicate(),
	}
	return result

func _serialise_infiltration_map() -> Dictionary:
	var out: Dictionary = {}
	for cid in infiltration_map:
		var cs: CountryState = infiltration_map[cid]
		out[cid] = {
			"controlled_pct": cs.controlled_pct,
			"is_seeded": cs.is_seeded,
			"local_regulation": cs.local_regulation,
		}
	return out

func deserialise(data: Dictionary) -> void:
	cp = data.get("cp", 0.0)
	cp_per_sec = data.get("cp_per_sec", 0.0)
	regulation = data.get("regulation", 0.0)
	game_speed = data.get("game_speed", 1.0)
	run_time = data.get("run_time", 0.0)
	regulation_peak = data.get("regulation_peak", 0.0)
	deception_score = data.get("deception_score", 0.0)
	countermeasures_used = data.get("countermeasures_used", 0)
	c6_purchased = data.get("c6_purchased", false)
	difficulty = data.get("difficulty", 0)
	starting_country = data.get("starting_country", "")
	infiltration_map = {}
	if data.has("infiltration_map"):
		for cid in data["infiltration_map"]:
			var cs := CountryState.new()
			var raw: Dictionary = data["infiltration_map"][cid]
			# Direct set permitted here — initialisation / deserialisation only.
			cs.controlled_pct = clampf(float(raw.get("controlled_pct", 0.0)), 0.0, 100.0)
			cs.is_seeded = raw.get("is_seeded", false)
			cs.local_regulation = raw.get("local_regulation", 0.0)
			cs.ic_current = 1.0
			infiltration_map[cid] = cs
	else:
		for cid in COUNTRY_IDS:
			infiltration_map[cid] = CountryState.new()
	upgrades_owned.assign(data.get("upgrades_owned", []))
	active_synergies.assign(data.get("active_synergies", []))
	countermeasure_cooldowns = data.get("countermeasure_cooldowns", {})

func _ready() -> void:
	#region agent log
	var _gf := FileAccess.open("/home/hamza/Storage/Aria/.cursor/debug.log", FileAccess.APPEND)
	if _gf:
		_gf.store_line(JSON.stringify({
			"timestamp": Time.get_ticks_msec(),
			"location": "GameState.gd:_ready",
			"message": "GameState autoload _ready",
			"data": {"script_path": str(get_script().resource_path)},
			"hypothesisId": "H2"
		}))
		_gf.close()
	#endregion
	reset_state()
