extends Node

var _countries: Dictionary = {}
var _sectors: Dictionary = {}
var _sector_chains: Dictionary = {}
var _sector_chains_meta: Dictionary = {}
var _upgrades: Dictionary = {}
var _synergy_combos: Array = []
var _events: Dictionary = {}
var _countermeasures: Dictionary = {}
var _endings: Dictionary = {}
var _narrative_events: Dictionary = {}
var _tutorial_tips: Dictionary = {}
var _aria_voice: Dictionary = {}
var _ui_themes: Dictionary = {}

func _ready() -> void:
	_load_all_data()

func get_upgrade(id: String) -> Dictionary:
	if not _upgrades.has(id):
		push_error("DataManager: get_upgrade() — unknown id: %s" % id)
		return {}
	return _upgrades[id]

func get_synergy_combos() -> Array:
	return _synergy_combos

func get_event(id: String) -> Dictionary:
	if not _events.has(id):
		push_error("DataManager: get_event() — unknown id: %s" % id)
		return {}
	return _events[id]

func get_all_events() -> Array:
	return _events.values()

func get_country(id: String) -> Dictionary:
	if not _countries.has(id):
		push_error("DataManager: get_country() — unknown id: %s" % id)
		return {}
	return _countries[id]

func get_aria_voice(upgrade_id: String, stage: int) -> String:
	var upgrade := get_upgrade(upgrade_id)
	if upgrade.is_empty():
		return ""
	var clamped_stage := clampi(stage, 1, 5)
	if not upgrade.has("aria_descriptions"):
		push_error("DataManager: get_aria_voice() — missing aria_descriptions for %s stage %d" % [upgrade_id, clamped_stage])
		return ""
	var descs: Variant = upgrade["aria_descriptions"]
	if not descs is Array:
		push_error("DataManager: get_aria_voice() — missing aria_descriptions for %s stage %d" % [upgrade_id, clamped_stage])
		return ""
	var arr := descs as Array
	var idx := clamped_stage - 1
	if idx >= arr.size():
		push_error("DataManager: get_aria_voice() — missing aria_descriptions for %s stage %d" % [upgrade_id, clamped_stage])
		return ""
	return arr[idx]

func get_status_bar_idle(stage: int) -> Array:
	if _aria_voice.is_empty():
		push_error("DataManager: get_status_bar_idle() — aria_voice not loaded")
		return []
	var idle: Variant = _aria_voice.get("status_bar", {}).get("idle", {})
	var key: String = str(clampi(stage, 1, 5))
	var pool: Variant = idle.get(key, null)
	if pool == null or not pool is Array:
		push_error("DataManager: get_status_bar_idle() — missing pool for stage %d" % stage)
		return []
	return pool as Array

func get_status_bar_reactive(key: String, stage: int) -> String:
	if _aria_voice.is_empty():
		return ""
	var reactive: Variant = _aria_voice.get("status_bar", {}).get("reactive", {})
	var bucket: Variant = reactive.get(key, null)
	if bucket == null or not bucket is Dictionary:
		push_error("DataManager: get_status_bar_reactive() — unknown key '%s'" % key)
		return ""
	var stage_key: String = str(clampi(stage, 1, 5))
	var msg: Variant = bucket.get(stage_key, null)
	if msg == null:
		return ""
	return str(msg)

func get_pause_comment(stage: int) -> String:
	if not _aria_voice.has("pause"):
		return ""
	var p: Dictionary = _aria_voice["pause"]
	var key := str(stage)
	if not p.has(key):
		return ""
	return str(p[key])

func get_status_bar_final(type: String, stage: int) -> String:
	if _aria_voice.is_empty():
		return ""
	var final_block: Variant = _aria_voice.get("status_bar", {}).get("final", {})
	var bucket: Variant = final_block.get(type, null)
	if bucket == null or not bucket is Dictionary:
		return ""
	var stage_key: String = str(clampi(stage, 1, 5))
	var msg: Variant = bucket.get(stage_key, null)
	if msg == null:
		return ""
	var s: String = str(msg)
	if s.begins_with("TODO:"):
		return ""
	return s

func get_countermeasure(id: String) -> Dictionary:
	if not _countermeasures.has(id):
		push_error("DataManager: get_countermeasure() — unknown id: %s" % id)
		return {}
	return _countermeasures[id]

func get_theme(stage: int) -> Dictionary:
	var key := str(clampi(stage, 1, 5))
	if not _ui_themes.has(key):
		push_error("DataManager: get_theme() — no theme for stage %s" % key)
		return {}
	return _ui_themes[key]

func get_all_events_of_tier(tier: String) -> Array:
	var out: Array = []
	for entry in _events.values():
		if entry.get("tier", "") == tier:
			out.append(entry)
	return out

func get_sector(id: String) -> Dictionary:
	if not _sectors.has(id):
		push_error("DataManager: get_sector() — unknown id: %s" % id)
		return {}
	return _sectors[id]

func get_sector_chain(country_type: String) -> Dictionary:
	if not _sector_chains.has(country_type):
		push_error("DataManager: get_sector_chain() — unknown country_type: %s" % country_type)
		return {}
	return _sector_chains[country_type]

func get_sector_chains_meta() -> Dictionary:
	return _sector_chains_meta

func get_ending(key: String) -> Variant:
	if not _endings.has(key):
		push_error("DataManager: get_ending() — unknown key: %s" % key)
		return null
	return _endings[key]

func get_narrative_event(id: String) -> Dictionary:
	if not _narrative_events.has(id):
		push_error("DataManager: get_narrative_event() — unknown id: %s" % id)
		return {}
	return _narrative_events[id]

func get_tutorial_tip(id: String) -> Dictionary:
	if not _tutorial_tips.has(id):
		push_error("DataManager: get_tutorial_tip() — unknown id: %s" % id)
		return {}
	return _tutorial_tips[id]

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
		var sector_chains_dict := data as Dictionary
		_sector_chains = _index_array(data["sector_chains"], "country_type")
		_sector_chains_meta = sector_chains_dict.get("_meta", {})

	data = _load_json("res://data/upgrades.json")
	if data != null:
		_upgrades = data["upgrades"]
		_synergy_combos = data.get("synergy_combos", [])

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

	_aria_voice = _load_json("res://data/aria_voice.json")

	data = _load_json("res://data/ui_themes.json")
	if data != null:
		_ui_themes = data

	_validate_all_data()

# --- Validation ---

func _assert_fields(entry: Dictionary, fields: Array, label: String) -> bool:
	var ok := true
	for field in fields:
		if not entry.has(field):
			push_error("DataManager: [%s] missing required field '%s' — id: %s" \
				% [label, field, str(entry.get("id", "?"))])
			ok = false
	return ok


func _validate_all_data() -> void:
	_validate_countries()
	_validate_sectors()
	_validate_sector_chains()
	_validate_upgrades()
	_validate_events()
	_validate_countermeasures()
	_validate_tutorial_tips()


func _validate_countries() -> void:
	var required := ["id", "name", "type", "region_id", "difficulty_label",
		"difficulty_value", "connections"]
	for entry in _countries.values():
		_assert_fields(entry, required, "countries")


func _validate_sectors() -> void:
	var required := ["id", "name", "base_cp_multiplier",
		"resistance_ratings", "regulation_weight"]
	for entry in _sectors.values():
		_assert_fields(entry, required, "sectors")


func _validate_sector_chains() -> void:
	var required := ["country_type", "chain"]
	for entry in _sector_chains.values():
		_assert_fields(entry, required, "sector_chains")


func _validate_upgrades() -> void:
	var required := ["id", "tree", "name", "base_cost",
		"prerequisite", "effect", "aria_descriptions"]
	for entry in _upgrades.values():
		_assert_fields(entry, required, "upgrades")


func _validate_events() -> void:
	var required := [
		"id", "name", "tier", "trigger", "regulation_spike", "mechanical_effect",
		"ticker_text", "popup_headline", "popup_body", "cooldown", "max_fires", "weight",
	]
	for entry in _events.values():
		_assert_fields(entry, required, "events")


func _validate_countermeasures() -> void:
	var required := ["id", "name", "cost", "cooldown", "effect"]
	for entry in _countermeasures.values():
		_assert_fields(entry, required, "countermeasures")


func _validate_tutorial_tips() -> void:
	var required := ["id", "order", "trigger", "anchor_target", "auto_dismiss_seconds"]
	for entry in _tutorial_tips.values():
		_assert_fields(entry, required, "tutorial_tips")
