extends Node

var cp: float = 0.0
var cp_per_sec: float = 0.0
var regulation: float = 0.0
var global_influence: float = 0.0
var game_speed: float = 1.0
var tone_stage: int = 1
var run_time: float = 0.0
var regulation_peak: float = 0.0
var deception_score: float = 0.0
var countermeasures_used: int = 0
var c6_purchased: bool = false
var difficulty: int = 0
var starting_country: String = ""
var countries: Dictionary = {}
var upgrades_owned: Array[String] = []
var active_synergies: Array[String] = []

func reset_state() -> void:
	cp = 0.0
	cp_per_sec = 0.0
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
	countries = {}
	upgrades_owned = []
	active_synergies = []

func serialise() -> Dictionary:
	return {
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
		"countries": countries,
		"upgrades_owned": upgrades_owned,
		"active_synergies": active_synergies,
	}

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
	countries = data.get("countries", {})
	upgrades_owned = data.get("upgrades_owned", [])
	active_synergies = data.get("active_synergies", [])
