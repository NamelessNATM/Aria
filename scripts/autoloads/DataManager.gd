extends Node

var _countries: Dictionary = {}
var _polygons: Dictionary = {}
var _upgrades: Dictionary = {}
var _upgrade_dependents: Dictionary = {}
var _upgrade_ui: Dictionary = {}
var _events_by_id: Dictionary = {}
var _event_popup_ui_audio: Dictionary = {}
var _aria_voice: Dictionary = {}
var _country_nc: Dictionary = {}
var _endings: Dictionary = {}
var _main_menu_copy: Dictionary = {}
var _country_select_copy: Dictionary = {}
var _burst_nodes: Dictionary = {}
var _hud_ticker_seed_headlines: PackedStringArray = PackedStringArray()
var _hud_ticker_cascade_template: String = "%s severs international connections amid escalating AI threat"
var _hud_aria_status_default: String = "Observation: Infrastructure integration proceeding at nominal parameters."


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
	var polygons_root: Variant = _load_json_variant("res://data/country_polygons.json")
	assert(polygons_root != null, "DataManager: failed to load country_polygons.json")
	_assign_polygons(polygons_root)
	var upgrades_root: Variant = _load_json_variant("res://data/upgrades.json")
	assert(upgrades_root != null)
	_assign_upgrades(upgrades_root)
	var upgrade_ui_root: Variant = _load_json_variant("res://data/upgrade_ui.json")
	if upgrade_ui_root != null:
		_assign_upgrade_ui(upgrade_ui_root)
	var events_root: Variant = _load_json_variant("res://data/events.json")
	assert(events_root != null)
	_assign_events(events_root, "story_event")
	_assign_event_popup_ui_audio(events_root)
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
	var main_menu_root: Variant = _load_json_variant("res://data/main_menu.json")
	_assign_main_menu(main_menu_root)
	var country_select_root: Variant = _load_json_variant("res://data/country_select.json")
	_assign_country_select(country_select_root)
	var burst_root: Variant = _load_json_variant("res://data/burst_nodes.json")
	assert(burst_root != null, "DataManager: failed to load burst_nodes.json")
	_assign_burst_nodes(burst_root)
	var hud_ticker_root: Variant = _load_json_variant("res://data/hud_ticker_seed.json")
	assert(hud_ticker_root != null, "DataManager: failed to load hud_ticker_seed.json")
	_assign_hud_ticker_seed(hud_ticker_root)


func _assign_main_menu(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		push_warning("DataManager: main_menu.json missing or invalid; main menu copy empty")
		_main_menu_copy = {}
		return
	_main_menu_copy = root


func _assign_country_select(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		push_warning("DataManager: country_select.json missing or invalid; country select copy empty")
		_country_select_copy = {}
		return
	_country_select_copy = root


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
		var id_value := str(ed["id"])
		var region_v: Variant = ed.get("region", null)
		if typeof(region_v) != TYPE_STRING:
			push_error("DataManager: country '%s' missing or invalid field 'region'" % id_value)
			continue
		var difficulty_v: Variant = ed.get("difficulty", null)
		if typeof(difficulty_v) != TYPE_STRING:
			push_error("DataManager: country '%s' missing or invalid field 'difficulty'" % id_value)
			continue
		var detection_v: Variant = ed.get("detection_sensitivity", null)
		var detection_t := typeof(detection_v)
		if detection_t != TYPE_FLOAT and detection_t != TYPE_INT:
			push_error(
				"DataManager: country '%s' missing or invalid field 'detection_sensitivity'" % id_value
			)
			continue
		if detection_v <= 0.0:
			push_error(
				"DataManager: country '%s' has detection_sensitivity <= 0 — must be positive" % id_value
			)
			continue
		var infra_v: Variant = ed.get("infrastructure_quality", null)
		var infra_t := typeof(infra_v)
		if infra_t != TYPE_FLOAT and infra_t != TYPE_INT:
			push_error(
				"DataManager: country '%s' missing or invalid field 'infrastructure_quality'" % id_value
			)
			continue
		var ic_base_v: Variant = ed.get("institutional_coherence_base", null)
		var ic_base_t := typeof(ic_base_v)
		if ic_base_t != TYPE_FLOAT and ic_base_t != TYPE_INT:
			push_error(
				"DataManager: country '%s' missing or invalid field 'institutional_coherence_base'"
				% id_value
			)
			continue
		var connections_v: Variant = ed.get("connections", null)
		if typeof(connections_v) != TYPE_ARRAY:
			push_error("DataManager: country '%s' missing or invalid field 'connections'" % id_value)
			continue
		var valid_conns: Array = []
		var conn_idx: int = 0
		for conn_variant in connections_v:
			if typeof(conn_variant) != TYPE_DICTIONARY:
				push_warning("DataManager: country '%s' connection index %d invalid" % [id_value, conn_idx])
				conn_idx += 1
				continue
			var cd: Dictionary = conn_variant
			var cid_v: Variant = cd.get("country_id", null)
			if typeof(cid_v) != TYPE_STRING:
				push_warning("DataManager: country '%s' connection index %d invalid" % [id_value, conn_idx])
				conn_idx += 1
				continue
			var freq_v: Variant = cd.get("frequency", null)
			var freq_t := typeof(freq_v)
			if freq_t != TYPE_FLOAT and freq_t != TYPE_INT:
				push_warning("DataManager: country '%s' connection index %d invalid" % [id_value, conn_idx])
				conn_idx += 1
				continue
			valid_conns.append(conn_variant)
			conn_idx += 1
		ed["connections"] = valid_conns
		_countries[id_value] = ed
	for src_id in _countries.keys():
		var country: Dictionary = _countries[src_id]
		var conns_check: Variant = country.get("connections", [])
		if typeof(conns_check) != TYPE_ARRAY:
			continue
		for conn_variant in conns_check:
			if typeof(conn_variant) != TYPE_DICTIONARY:
				continue
			var conn_d: Dictionary = conn_variant
			var ref_id_v: Variant = conn_d.get("country_id", "")
			if typeof(ref_id_v) != TYPE_STRING:
				continue
			var ref_id: String = str(ref_id_v)
			if not _countries.has(ref_id):
				push_error(
					"DataManager: country '%s' has connection to unknown country_id '%s'" % [src_id, ref_id]
				)


func _assign_polygons(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var countries_raw: Variant = d.get("countries", {})
	if typeof(countries_raw) != TYPE_DICTIONARY:
		push_error("DataManager: country_polygons.json 'countries' block is missing or not a Dictionary")
		return
	var countries_map: Dictionary = countries_raw
	for country_id_key in countries_map.keys():
		var entry_variant: Variant = countries_map[country_id_key]
		if typeof(entry_variant) != TYPE_DICTIONARY:
			continue
		var country_id := str(country_id_key)
		var ed: Dictionary = entry_variant
		if not ed.has("points"):
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'points'" % country_id)
			continue
		var points_v: Variant = ed["points"]
		if typeof(points_v) != TYPE_ARRAY:
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'points'" % country_id)
			continue
		var points_arr: Array = points_v
		if points_arr.is_empty():
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'points'" % country_id)
			continue
		if not ed.has("anchor"):
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'anchor'" % country_id)
			continue
		var anchor_v: Variant = ed["anchor"]
		if typeof(anchor_v) != TYPE_ARRAY:
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'anchor'" % country_id)
			continue
		var anchor_arr: Array = anchor_v
		if anchor_arr.size() != 2:
			push_warning("DataManager: polygon entry '%s' missing or invalid field 'anchor'" % country_id)
			continue
		_polygons[country_id] = ed
	for poly_id in _polygons.keys():
		if not _countries.has(poly_id):
			push_warning(
				"DataManager: polygon country_id '%s' has no matching country in countries.json" % poly_id
			)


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
	for upgrade_variant in _upgrades.values():
		if typeof(upgrade_variant) != TYPE_DICTIONARY:
			continue
		var upgrade_d: Dictionary = upgrade_variant
		var upgrade_id: String = str(upgrade_d.get("id", ""))
		var prereqs_v: Variant = upgrade_d.get("prerequisites", null)
		if typeof(prereqs_v) != TYPE_ARRAY:
			continue
		var prereqs_arr: Array = prereqs_v
		for prereq_variant in prereqs_arr:
			var prereq_id: String = str(prereq_variant)
			if not _upgrade_dependents.has(prereq_id):
				_upgrade_dependents[prereq_id] = []
			var dep_list: Array = _upgrade_dependents[prereq_id]
			dep_list.append(upgrade_id)


func _assign_upgrade_ui(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		return
	var d: Dictionary = root
	var ui_raw: Variant = d.get("ui", {})
	if typeof(ui_raw) != TYPE_DICTIONARY:
		return
	_upgrade_ui = ui_raw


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


func _assign_event_popup_ui_audio(root: Variant) -> void:
	_event_popup_ui_audio = {}
	if typeof(root) != TYPE_DICTIONARY:
		return
	var audio_v: Variant = (root as Dictionary).get("audio", {})
	if typeof(audio_v) != TYPE_DICTIONARY:
		return
	_event_popup_ui_audio = (audio_v as Dictionary).duplicate()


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


## Stable iteration order for map graph / rendering (lexicographic by id).
func get_all_country_ids() -> PackedStringArray:
	var out: PackedStringArray = PackedStringArray()
	for k in _countries.keys():
		out.append(str(k))
	out.sort()
	return out


func get_country_polygon(country_id: String) -> Dictionary:
	return _polygons.get(country_id, {})


func get_country_anchor(country_id: String) -> Array:
	if _polygons.has(country_id):
		return _polygons[country_id]["anchor"]
	return [0.0, 0.0]


func get_upgrade(id: String) -> Dictionary:
	return _upgrades.get(id, {})


func get_all_upgrade_ids() -> Array:
	return _upgrades.keys()


func get_upgrade_dependents(id: String) -> Array:
	return _upgrade_dependents.get(id, [])


## Optional presentation data (accent colour hex, optional icon path) keyed by upgrade id.
func get_upgrade_ui(id: String) -> Dictionary:
	var v: Variant = _upgrade_ui.get(id, {})
	if typeof(v) != TYPE_DICTIONARY:
		return {}
	return v


func get_event(id: String) -> Dictionary:
	return _events_by_id.get(id, {})


func get_event_popup_acknowledge_sfx_path() -> String:
	var v: Variant = _event_popup_ui_audio.get("popup_acknowledge_sfx", "")
	if typeof(v) != TYPE_STRING:
		return ""
	var path: String = str(v).strip_edges()
	return path


func get_country_nc(country_id: String) -> float:
	return float(_country_nc.get(country_id, 0.0))


func get_ds(country_id: String) -> float:
	var c: Dictionary = get_country(country_id)
	if c.is_empty():
		return 0.0
	var v: Variant = c.get("detection_sensitivity", 0.0)
	return float(v)


func get_iq(country_id: String) -> float:
	var c: Dictionary = get_country(country_id)
	if c.is_empty():
		return 0.0
	var v: Variant = c.get("infrastructure_quality", 0.0)
	return float(v)


func get_ic_base(country_id: String) -> float:
	var c: Dictionary = get_country(country_id)
	if c.is_empty():
		return 0.0
	var v: Variant = c.get("institutional_coherence_base", 0.0)
	return float(v)


func get_countries_meeting_thresholds(iq_min: float, ds_min: float) -> Array:
	if _countries.is_empty():
		return []
	var out: Array = []
	for country_id in _countries:
		var id_str: String = str(country_id)
		if get_iq(id_str) >= iq_min and get_ds(id_str) >= ds_min:
			out.append(id_str)
	return out


func get_country_count_meeting_thresholds(iq_min: float, ds_min: float) -> int:
	return get_countries_meeting_thresholds(iq_min, ds_min).size()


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


func get_main_menu_copy() -> Dictionary:
	return _main_menu_copy.duplicate(true)


func get_country_select_copy() -> Dictionary:
	return _country_select_copy.duplicate(true)


func _assign_burst_nodes(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		push_error("DataManager: burst_nodes.json root must be a Dictionary")
		_burst_nodes = {}
		return
	_burst_nodes = root


## Balance and type strings for BurstNodeManager (GDD §1.2). Read-only snapshot.
func get_burst_nodes_config() -> Dictionary:
	return _burst_nodes.duplicate(true)


func get_all_events_of_tier(tier: String) -> Array:
	var out: Array = []
	for ev in _events_by_id.values():
		if typeof(ev) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = ev
		if str(ed.get("tier", "")) == tier:
			out.append(ed)
	return out


func get_all_world_responses() -> Array:
	var out: Array = []
	for ev in _events_by_id.values():
		if typeof(ev) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = ev
		if str(ed.get("type", "")) == "world_response":
			out.append(ed)
	return out


func get_all_story_events() -> Array:
	var out: Array = []
	for ev in _events_by_id.values():
		if typeof(ev) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = ev
		if str(ed.get("type", "")) == "story_event":
			out.append(ed)
	return out


func get_all_world_environment_events() -> Array:
	var out: Array = []
	for ev in _events_by_id.values():
		if typeof(ev) != TYPE_DICTIONARY:
			continue
		var ed: Dictionary = ev
		if str(ed.get("type", "")) == "world_environment":
			out.append(ed)
	return out


func _assign_hud_ticker_seed(root: Variant) -> void:
	if typeof(root) != TYPE_DICTIONARY:
		push_warning("DataManager: hud_ticker_seed.json invalid; using defaults")
		return
	var d: Dictionary = root
	var raw: Variant = d.get("seed_headlines", [])
	_hud_ticker_seed_headlines = PackedStringArray()
	if typeof(raw) == TYPE_ARRAY:
		for v in raw as Array:
			var s: String = str(v).strip_edges()
			if not s.is_empty():
				_hud_ticker_seed_headlines.append(s)
	var tmpl: Variant = d.get("cascade_isolation_template", "")
	if typeof(tmpl) == TYPE_STRING and not str(tmpl).strip_edges().is_empty():
		_hud_ticker_cascade_template = str(tmpl)
	var aria_def: Variant = d.get("aria_status_default", "")
	if typeof(aria_def) == TYPE_STRING:
		var s: String = str(aria_def).strip_edges()
		if not s.is_empty():
			_hud_aria_status_default = s


func get_hud_ticker_seed_headlines() -> PackedStringArray:
	return _hud_ticker_seed_headlines


func get_hud_ticker_cascade_template() -> String:
	return _hud_ticker_cascade_template


func get_hud_aria_status_default() -> String:
	return _hud_aria_status_default
