extends Node

var _countries: Dictionary = {}
var _upgrades: Dictionary = {}
var _events_by_id: Dictionary = {}
var _aria_voice: Dictionary = {}
var _country_nc: Dictionary = {}
var _endings: Dictionary = {}


func _ready() -> void:
	_load_all_files()
	_populate_nc_cache()


func _load_json_variant(res_path: String) -> Variant:
	var file := FileAccess.open(res_path, FileAccess.READ)
	if file == null:
		push_error("DataManager: failed to open %s" % res_path)
		return null
	var parsed: Variant = JSON.parse_string(file.get_as_text())
	if parsed == null:
		push_error("DataManager: failed to parse JSON %s" % res_path)
		return null
	return parsed


func _load_all_files() -> void:
	var countries_root: Variant = _load_json_variant("res://data/countries.json")
	assert(countries_root != null)
	_assign_countries(countries_root)
	var upgrades_root: Variant = _load_json_variant("res://data/upgrades.json")
	assert(upgrades_root != null)
	_assign_upgrades(upgrades_root)
	var events_root: Variant = _load_json_variant("res://data/events.json")
	assert(events_root != null)
	_assign_events(events_root, "story_event")
	var world_responses_root: Variant = _load_json_variant("res://data/world_responses.json")
	assert(world_responses_root != null)
	_assign_events(world_responses_root, "world_response")
	var world_environment_root: Variant = _load_json_variant("res://data/world_environment.json")
	assert(world_environment_root != null)
	_assign_events(world_environment_root, "world_environment")
	var aria_root: Variant = _load_json_variant("res://data/aria_voice.json")
	assert(aria_root != null)
	_assign_aria_voice(aria_root)
	var endings_root: Variant = _load_json_variant("res://data/endings.json")
	assert(endings_root != null)
	_assign_endings(endings_root)


func _assign_countries(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var countries_raw: Variant = d.get("countries", [])
	if typeof(countries_raw) != TYPE_ARRAY:
		return
	for entry_variant in countries_raw:
		if typeof(entry_variant) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = entry_variant
		if not ed.has("id"):
			push_warning("DataManager: country entry missing id")
			continue
		_countries[str(ed["id"])] = ed


func _assign_upgrades(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var upgrades_raw: Variant = d.get("upgrades", [])
	if typeof(upgrades_raw) != TYPE_ARRAY:
		return
	for entry_variant in upgrades_raw:
		if typeof(entry_variant) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = entry_variant
		if not ed.has("id"):
			push_warning("DataManager: upgrade entry missing id")
			continue
		_upgrades[str(ed["id"])] = ed


func _assign_events(root: Variant, source_type: String) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var events_raw: Variant = d.get("events", [])
	if typeof(events_raw) != TYPE_ARRAY:
		return
	for entry_variant in events_raw:
		if typeof(entry_variant) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = (entry_variant as Dictionary).duplicate()
		if not ed.has("type"):
			ed["type"] = source_type
		if not ed.has("id"):
			push_warning("DataManager: event entry missing id")
			continue
		var entry_id := str(ed["id"])
		assert(
			not _events_by_id.has(entry_id),
			"DataManager: duplicate event id '%s' detected (source_type: '%s'). All event IDs must be unique across every file indexed by _events_by_id. Check all event-producing JSON files for collision."
			% [entry_id, source_type]
		)
		_events_by_id[entry_id] = ed


func _assign_aria_voice(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	_aria_voice = root


func _assign_endings(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var endings_raw: Variant = d.get("endings", {})
	if typeof(endings_raw) != TYPE_DICTIONARY:
		push_warning("DataManager: endings.json 'endings' block is missing or not a Dictionary")
		return
	for key in endings_raw.keys():
		var entry: Variant = endings_raw[key]
		if typeof(entry) != TYPE_DICTIONARY:
			push_warning("DataManager: endings entry '%s' is not a Dictionary" % key)
			continue
		_endings[str(key)] = entry


func _populate_nc_cache() -> void:
	for country_id in _countries.keys():
		var country: Dictionary = _countries[country_id]
		var conns_raw: Variant = country.get("connections", [])
		if typeof(conns_raw) != TYPE_ARRAY:
			_country_nc[country_id] = 0.0
			continue
		var total := 0.0
		for conn_variant in conns_raw:
			if typeof(conn_variant) != TYPE_DICTIONARY:
				push_warning("DataManager: malformed connection entry for country %s" % country_id)
				continue
			var conn: Dictionary = conn_variant
			if not conn.has("frequency"):
				push_warning("DataManager: connection missing frequency for country %s" % country_id)
				continue
			var f: Variant = conn["frequency"]
			var ft := typeof(f)
			if ft != TYPE_FLOAT and ft != TYPE_INT:
				push_warning("DataManager: connection frequency not numeric for country %s" % country_id)
				continue
			total += float(f)
		_country_nc[country_id] = total


func get_country(id: String) -> Dictionary:
	return _countries.get(id, {})


func get_upgrade(id: String) -> Dictionary:
	return _upgrades.get(id, {})


func get_event(id: String) -> Dictionary:
	return _events_by_id.get(id, {})


func get_country_nc(country_id: String) -> float:
	return float(_country_nc.get(country_id, 0.0))


func get_connection_frequency(source_id: String, dest_id: String) -> float:
	var source: Dictionary = _countries.get(source_id, {})
	var conns_raw: Variant = source.get("connections", [])
	if typeof(conns_raw) != TYPE_ARRAY:
		return 0.0
	for conn_variant in conns_raw:
		if typeof(conn_variant) != TYPE_DICTIONARY:
			continue
		var conn: Dictionary = conn_variant
		if str(conn.get("country_id", "")) != dest_id:
			continue
		var f: Variant = conn.get("frequency", 0.0)
		var ft := typeof(f)
		if ft == TYPE_FLOAT or ft == TYPE_INT:
			return float(f)
		return 0.0
	return 0.0


func get_country_connections(country_id: String) -> Array:
	var conns: Variant = _countries.get(country_id, {}).get("connections", [])
	if typeof(conns) != TYPE_ARRAY:
		return []
	return conns


func get_aria_voice_raw() -> Dictionary:
	return _aria_voice


func get_ending(id: String) -> Dictionary:
	return _endings.get(id, {})


func get_all_endings() -> Dictionary:
	return _endings


func get_all_events_of_tier(tier: String) -> Array:
	var out: Array = []
	for ev in _events_by_id.values():
		if typeof(ev) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = ev
		if str(ed.get("tier", "")) == tier:
			out.append(ed)
	return out
