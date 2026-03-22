extends Node

var _countries: Dictionary = {}
var _sectors: Dictionary = {}
var _sector_chains: Dictionary = {}
var _upgrades: Dictionary = {}
var _events: Dictionary = {}
var _countermeasures: Dictionary = {}
var _endings: Dictionary = {}
var _narrative_events: Dictionary = {}
var _tutorial_tips: Dictionary = {}

func _ready() -> void:
	_load_all_data()

func get_upgrade(id: String) -> Dictionary:
	return {}

func get_event(id: String) -> Dictionary:
	return {}

func get_country(id: String) -> Dictionary:
	return {}

func get_aria_voice(upgrade_id: String, stage: int) -> String:
	return ""

func get_theme(stage: int) -> Dictionary:
	return {}

func get_all_events_of_tier(tier: String) -> Array:
	return []

func _load_json(path: String) -> Variant:
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		push_error("DataManager: cannot open file: %s" % path)
		return null
	var text := file.get_as_text()
	file.close()
	var json := JSON.new()
	var err := json.parse(text)
	if err != OK:
		push_error("DataManager: JSON parse failed for %s: %s" % [path, error_string(err)])
		return null
	return json.get_data()

func _index_array(arr: Array, key: String) -> Dictionary:
	var out: Dictionary = {}
	for element in arr:
		if element is Dictionary and element.has(key):
			out[element[key]] = element
	return out

func _load_all_data() -> void:
	var data: Variant

	data = _load_json("res://data/countries.json")
	if data != null:
		_countries = _index_array(data["countries"], "id")

	data = _load_json("res://data/sectors.json")
	if data != null:
		_sectors = _index_array(data["sectors"], "id")

	data = _load_json("res://data/sector_chains.json")
	if data != null:
		_sector_chains = _index_array(data["sector_chains"], "country_type")

	data = _load_json("res://data/upgrades.json")
	if data != null:
		_upgrades = data["upgrades"]

	data = _load_json("res://data/events.json")
	if data != null:
		_events = _index_array(data["events"], "id")

	data = _load_json("res://data/countermeasures.json")
	if data != null:
		_countermeasures = _index_array(data["countermeasures"], "id")

	data = _load_json("res://data/endings.json")
	if data != null:
		_endings = data

	data = _load_json("res://data/narrative_events.json")
	if data != null:
		_narrative_events = data["events"]

	data = _load_json("res://data/tutorial_tips.json")
	if data != null:
		_tutorial_tips = _index_array(data["tips"], "id")
