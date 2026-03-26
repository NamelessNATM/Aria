extends Node

signal cp_changed(value: float)
signal cp_per_sec_changed(value: float)
signal regulation_changed(value: float)
signal global_influence_changed(value: float)
signal game_speed_changed(value: float)
signal tone_stage_changed(value: int)
signal run_time_changed(value: float)
signal regulation_peak_changed(value: float)
signal deception_score_changed(value: float)
signal countermeasures_used_changed(value: int)
signal sector_lockouts_changed(lockouts: Dictionary)
signal c6_purchased_changed(value: bool)
signal difficulty_changed(value: int)
signal starting_country_changed(value: String)
signal sector_infiltration_changed(country_id: String, sector_id: String, value: float)
signal sector_unlocked_changed(country_id: String, sector_id: String, value: bool)
signal local_regulation_changed(country_id: String, value: float)
signal active_effects_changed(country_id: String, effects: Array)
signal upgrades_owned_changed(upgrades: Array[String])
signal active_synergies_changed(synergies: Array[String])
signal state_reset()

class CountryState:
	# infiltration: sector_id → float 0.0–100.0
	var infiltration: Dictionary = {}
	# unlocked: sector_id → bool (false = locked, true = targetable)
	var unlocked: Dictionary = {}
	# active_effects: e.g. ["pushback", "formal_review"] — populated by EventManager later
	var active_effects: Array[String] = []
	# is_seeded: true once any sector has been planted (even at 0.01%)
	var is_seeded: bool = false
	var local_regulation: float = 0.0

	func _init() -> void:
		# Source: GDD §2.3 / data/sectors.json — these 6 IDs are canonical
		for s in ["tech", "finance", "media", "healthcare", "government", "military"]:
			infiltration[s] = 0.0
			unlocked[s] = false

# Source: GDD §2.3 / data/sectors.json
const SECTOR_IDS: Array[String] = [
	"tech", "finance", "media", "healthcare", "government", "military"
]

# Source: GDD §2.4 / data/countries.json — must match id fields exactly
const COUNTRY_IDS: Array[String] = [
	"usa", "canada", "uk", "france",
	"germany", "russia", "saudi_arabia", "india",
	"brazil", "south_africa", "china", "japan",
	"australia", "singapore"
]

var cp: float = 0.0:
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

var global_influence: float = 0.0:
	set(value):
		global_influence = value
		global_influence_changed.emit(value)

var game_speed: float = 1.0:
	set(value):
		game_speed = clampf(value, 0.1, 10.0)
		Engine.time_scale = game_speed
		game_speed_changed.emit(value)

var tone_stage: int = 1:
	set(value):
		tone_stage = value
		tone_stage_changed.emit(value)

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
var sector_lockouts: Dictionary = {}
# {country_id: Array[String]} — sectors permanently locked by CRS-03 failure.
# Set via lock_sector(). Never cleared mid-run. GDD §8.8b / §11.4

func reset_state() -> void:
	cp = 0.0
	cp_per_sec = 2.0 # GDD §1.2 — base passive income rate
	regulation = 0.0
	global_influence = 0.0
	game_speed = 1.0
	tone_stage = 1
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
	# Starting country sector unlock is deferred:
	# CountrySelectScreen will call set_sector_unlocked(country_id, sector_id, true)
	# after the player confirms their choice.
	upgrades_owned = []
	active_synergies = []
	countermeasure_cooldowns = {}
	sector_lockouts = {}
	state_reset.emit()

func get_sector_infiltration(country_id: String, sector_id: String) -> float:
	if infiltration_map.has(country_id):
		return infiltration_map[country_id].infiltration.get(sector_id, 0.0)
	return 0.0

func set_sector_infiltration(country_id: String, sector_id: String, value: float) -> void:
	if infiltration_map.has(country_id):
		infiltration_map[country_id].infiltration[sector_id] = clampf(value, 0.0, 100.0)
		sector_infiltration_changed.emit(country_id, sector_id, value)

func set_country_seeded(country_id: String, value: bool) -> void:
	if infiltration_map.has(country_id):
		infiltration_map[country_id].is_seeded = value

func is_sector_unlocked(country_id: String, sector_id: String) -> bool:
	if infiltration_map.has(country_id):
		return infiltration_map[country_id].unlocked.get(sector_id, false)
	return false

func set_sector_unlocked(country_id: String, sector_id: String, state: bool) -> void:
	if infiltration_map.has(country_id):
		infiltration_map[country_id].unlocked[sector_id] = state
		sector_unlocked_changed.emit(country_id, sector_id, state)

func get_active_effects(country_id: String) -> Array:
	if infiltration_map.has(country_id):
		return infiltration_map[country_id].active_effects.duplicate()
	return []

func set_active_effects(country_id: String, effects: Array) -> void:
	if infiltration_map.has(country_id):
		infiltration_map[country_id].active_effects.assign(effects)
		active_effects_changed.emit(country_id, effects)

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

## Permanently locks a sector in a country. Called by CRS-03 failure resolution.
## Emits sector_permanently_locked (EventBus) and sector_lockouts_changed.
## GDD §8.8b
func lock_sector(country_id: String, sector_id: String) -> void:
	if not sector_lockouts.has(country_id):
		sector_lockouts[country_id] = []
	if sector_id not in sector_lockouts[country_id]:
		sector_lockouts[country_id].append(sector_id)
		sector_lockouts_changed.emit(sector_lockouts)
		EventBus.sector_permanently_locked.emit(country_id, sector_id)

## Returns true if this sector has been permanently locked out. GDD §8.8b
func is_sector_locked_out(country_id: String, sector_id: String) -> bool:
	if not sector_lockouts.has(country_id):
		return false
	return sector_id in sector_lockouts[country_id]

func serialise() -> Dictionary:
	var result := {
		"cp": cp,
		"cp_per_sec": cp_per_sec,
		"regulation": regulation,
		"global_influence": global_influence,
		"game_speed": game_speed,
		"tone_stage": tone_stage,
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
		"sector_lockouts": sector_lockouts.duplicate(),
	}
	return result

func _serialise_infiltration_map() -> Dictionary:
	var out: Dictionary = {}
	for cid in infiltration_map:
		var cs: CountryState = infiltration_map[cid]
		out[cid] = {
			"infiltration": cs.infiltration.duplicate(),
			"unlocked":     cs.unlocked.duplicate(),
			"active_effects": cs.active_effects.duplicate(),
			"is_seeded":    cs.is_seeded,
			"local_regulation": cs.local_regulation,
		}
	return out

func deserialise(data: Dictionary) -> void:
	cp = data.get("cp", 0.0)
	cp_per_sec = data.get("cp_per_sec", 0.0)
	regulation = data.get("regulation", 0.0)
	global_influence = data.get("global_influence", 0.0)
	game_speed = data.get("game_speed", 1.0)
	tone_stage = data.get("tone_stage", 1)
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
			cs.infiltration   = raw.get("infiltration",   {})
			cs.unlocked       = raw.get("unlocked",       {})
			cs.active_effects.assign(raw.get("active_effects", []))
			cs.is_seeded      = raw.get("is_seeded",      false)
			cs.local_regulation = raw.get("local_regulation", 0.0)
			infiltration_map[cid] = cs
	else:
		# No saved infiltration_map — rebuild clean (e.g. legacy save or first boot)
		for cid in COUNTRY_IDS:
			infiltration_map[cid] = CountryState.new()
	upgrades_owned.assign(data.get("upgrades_owned", []))
	active_synergies.assign(data.get("active_synergies", []))
	countermeasure_cooldowns = data.get("countermeasure_cooldowns", {})
	sector_lockouts = data.get("sector_lockouts", {})

func _ready() -> void:
	reset_state()
