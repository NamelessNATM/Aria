extends Control

const PANEL_WIDTH := 420.0
const SLIDE_DURATION := 0.15
const PATH_COUNTRIES := "res://data/countries.json"
const PATH_SECTORS := "res://data/sectors.json"
const PATH_SECTOR_CHAINS := "res://data/sector_chains.json"
const DISPLAY_SECTOR_ORDER: Array[String] = [
	"government",
	"military",
	"finance",
	"healthcare",
	"tech",
	"media",
]

@onready var _panel_container: PanelContainer = $PanelContainer
@onready var _margin_container: MarginContainer = $PanelContainer/MarginContainer
@onready var _vbox: VBoxContainer = $PanelContainer/MarginContainer/VBoxContainer
@onready var _close_button: Button = $PanelContainer/MarginContainer/VBoxContainer/Header/CloseButton
@onready var _country_name: Label = $PanelContainer/MarginContainer/VBoxContainer/Header/CountryName
@onready var _country_type: Label = $PanelContainer/MarginContainer/VBoxContainer/Header/CountryType
@onready var _connections_label: Label = $PanelContainer/MarginContainer/VBoxContainer/ConnectionsLabel
@onready var _unlock_chain: Label = $PanelContainer/MarginContainer/VBoxContainer/UnlockChain
@onready var _status_label: Label = $PanelContainer/MarginContainer/VBoxContainer/StatusLabel
@onready var _regulation_label: Label = $PanelContainer/MarginContainer/VBoxContainer/RegulationLabel
@onready var _seeding_label: Label = $PanelContainer/MarginContainer/VBoxContainer/SeedingLabel

var _tween: Tween = null
var _countries_data: Dictionary = {}
var _sectors_data: Dictionary = {}
var _sector_chains_data: Dictionary = {}
var _country_by_id: Dictionary = {}
var _country_name_by_id: Dictionary = {}
var _sector_by_id: Dictionary = {}
var _chain_by_country_type: Dictionary = {}


func _ready() -> void:
	custom_minimum_size = Vector2(PANEL_WIDTH, 0)
	_load_static_data()
	_close_button.pressed.connect(close)
	position = Vector2(-PANEL_WIDTH, 0)
	visible = false
	call_deferred("_apply_layout")


func open(country_id: String) -> void:
	_kill_tween_if_running()
	# TODO Step 2: populate country data from JSON + game state using country_id.
	_populate(country_id)
	visible = true
	_apply_layout()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_SINE)
	_tween.tween_property(self, "position:x", 0.0, SLIDE_DURATION)


func close() -> void:
	_kill_tween_if_running()
	_tween = create_tween()
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.set_ease(Tween.EASE_OUT)
	_tween.tween_property(self, "position:x", -PANEL_WIDTH, SLIDE_DURATION)
	await _tween.finished
	visible = false


func _kill_tween_if_running() -> void:
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = null


func _populate(country_id: String) -> void:
	if not _country_by_id.has(country_id):
		_country_name.text = country_id
		_country_type.text = "Unknown"
		_connections_label.text = "Connected to: —"
		_unlock_chain.text = "Unlock chain: —"
		_status_label.text = "STATUS: Unknown"
		_regulation_label.text = "Regulation contribution: TODO (country_regulation_contribution_level)"
		_seeding_label.text = "Seeding available: TODO (seeding_available_text)"
		_clear_sector_rows()
		return

	var country: Dictionary = _country_by_id[country_id]
	var type_label := str(country.get("type", ""))
	var stars := "⭐".repeat(int(country.get("difficulty_value", 0)))
	_country_name.text = str(country.get("name", country_id))
	_country_type.text = "%s %s" % [type_label, stars]

	var connected_names: Array[String] = []
	for conn_v: Variant in country.get("connections", []):
		if conn_v is Dictionary:
			var conn: Dictionary = conn_v
			var conn_id := str(conn.get("country_id", ""))
			if _country_name_by_id.has(conn_id):
				connected_names.append(str(_country_name_by_id[conn_id]))
	if connected_names.is_empty():
		_connections_label.text = "Connected to: —"
	else:
		_connections_label.text = "Connected to: %s" % ", ".join(connected_names)

	var country_type_key := _country_type_to_key(type_label)
	_unlock_chain.text = "Unlock chain: %s" % _build_unlock_chain(country_type_key)

	for sector_id in DISPLAY_SECTOR_ORDER:
		var row := $PanelContainer/MarginContainer/VBoxContainer/SectorList.get_node_or_null("Row_%s" % _title_case_sector_id(sector_id))
		if row == null:
			continue
		var row_hb := row as HBoxContainer
		var sector_name := row_hb.get_node("SectorName") as Label
		var bar := row_hb.get_node("Bar") as ProgressBar
		var percent := row_hb.get_node("Percent") as Label
		var resistance := row_hb.get_node("ResistanceTag") as Label

		sector_name.text = _sector_display_name(sector_id)
		var infiltration_pct := GameState.get_sector_infiltration(country_id, sector_id)
		bar.value = infiltration_pct
		percent.text = "%d%%" % int(round(infiltration_pct))
		var unlocked := GameState.is_sector_unlocked(country_id, sector_id)
		if unlocked:
			var rr := _resistance_rating(sector_id, country_type_key)
			resistance.text = "[RR: %d]" % rr
		else:
			resistance.text = "[LOCKED]"

	var active_effects: Array = GameState.get_active_effects(country_id)
	var status_text := _status_text_from_effects(active_effects)
	# TODO Step 2 runtime: status_timer_seconds should come from EventManager/RegulationSystem.
	var status_timer_seconds: Variant = null
	if status_timer_seconds == null:
		_status_label.text = "STATUS: %s" % status_text
	else:
		_status_label.text = "STATUS: %s (%ss)" % [status_text, str(status_timer_seconds)]

	# TODO Step 2 runtime: country_regulation_contribution_level expected from RegulationSystem (e.g. LOW/MED/HIGH).
	var country_regulation_contribution_level: String = "TODO (country_regulation_contribution_level)"
	_regulation_label.text = "Regulation contribution: %s" % country_regulation_contribution_level

	# TODO Step 2 runtime: seeding_available_text expected from InfiltrationSystem neighbour-seeding evaluation.
	var seeding_available_text: String = "TODO (seeding_available_text)"
	_seeding_label.text = "Seeding available: %s" % seeding_available_text


func _clear_sector_rows() -> void:
	for sector_id in DISPLAY_SECTOR_ORDER:
		var row := $PanelContainer/MarginContainer/VBoxContainer/SectorList.get_node_or_null("Row_%s" % _title_case_sector_id(sector_id))
		if row == null:
			continue
		var row_hb := row as HBoxContainer
		(row_hb.get_node("SectorName") as Label).text = _sector_display_name(sector_id)
		(row_hb.get_node("Bar") as ProgressBar).value = 0.0
		(row_hb.get_node("Percent") as Label).text = "0%"
		(row_hb.get_node("ResistanceTag") as Label).text = "[LOCKED]"


func _load_static_data() -> void:
	_countries_data = _load_json(PATH_COUNTRIES)
	_sectors_data = _load_json(PATH_SECTORS)
	_sector_chains_data = _load_json(PATH_SECTOR_CHAINS)

	for country_v: Variant in _countries_data.get("countries", []):
		if country_v is Dictionary:
			var country: Dictionary = country_v
			var cid := str(country.get("id", ""))
			if cid != "":
				_country_by_id[cid] = country
				_country_name_by_id[cid] = str(country.get("name", cid))

	for sector_v: Variant in _sectors_data.get("sectors", []):
		if sector_v is Dictionary:
			var sector: Dictionary = sector_v
			var sid := str(sector.get("id", ""))
			if sid != "":
				_sector_by_id[sid] = sector

	for chain_v: Variant in _sector_chains_data.get("sector_chains", []):
		if chain_v is Dictionary:
			var chain_entry: Dictionary = chain_v
			var ctype := str(chain_entry.get("country_type", ""))
			if ctype != "":
				_chain_by_country_type[ctype] = chain_entry


func _load_json(path: String) -> Dictionary:
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		push_error("CountryDetailPanel: failed to open %s — %s" % [path, FileAccess.get_open_error()])
		return {}
	var parsed: Variant = JSON.parse_string(f.get_as_text())
	if parsed == null or parsed is not Dictionary:
		push_error("CountryDetailPanel: invalid JSON at %s" % path)
		return {}
	return parsed as Dictionary


func _country_type_to_key(type_label: String) -> String:
	return (
		type_label
		.to_lower()
		.replace(".", "")
		.replace(" ", "_")
	)


func _title_case_sector_id(sector_id: String) -> String:
	if sector_id.is_empty():
		return ""
	return sector_id.substr(0, 1).to_upper() + sector_id.substr(1)


func _sector_display_name(sector_id: String) -> String:
	if _sector_by_id.has(sector_id):
		return str((_sector_by_id[sector_id] as Dictionary).get("name", _title_case_sector_id(sector_id)))
	return _title_case_sector_id(sector_id)


func _resistance_rating(sector_id: String, country_type_key: String) -> int:
	if not _sector_by_id.has(sector_id):
		return 0
	var sector: Dictionary = _sector_by_id[sector_id]
	var ratings: Dictionary = sector.get("resistance_ratings", {})
	return int(ratings.get(country_type_key, 0))


func _build_unlock_chain(country_type_key: String) -> String:
	if not _chain_by_country_type.has(country_type_key):
		return "—"
	var chain_entry: Dictionary = _chain_by_country_type[country_type_key]
	var pieces: Array[String] = []
	for node_v: Variant in chain_entry.get("chain", []):
		if node_v is Dictionary:
			var node: Dictionary = node_v
			var sector_id := str(node.get("sector_id", ""))
			if sector_id != "":
				pieces.append(_sector_short_code(sector_id))
	return " → ".join(pieces) if not pieces.is_empty() else "—"


func _sector_short_code(sector_id: String) -> String:
	match sector_id:
		"government":
			return "GOV"
		"military":
			return "MIL"
		"finance":
			return "FIN"
		"healthcare":
			return "HLT"
		"tech":
			return "TECH"
		"media":
			return "MED"
		_:
			return sector_id.to_upper()


func _status_text_from_effects(active_effects: Array) -> String:
	if active_effects.is_empty():
		return "No active effects"
	var labels: Array[String] = []
	for e in active_effects:
		var raw := str(e)
		var words := raw.split("_")
		for i in range(words.size()):
			var w: String = words[i]
			if w.length() > 0:
				words[i] = w.substr(0, 1).to_upper() + w.substr(1)
		labels.append(" ".join(words))
	return ", ".join(labels)


func _apply_layout() -> void:
	var h := get_viewport().get_visible_rect().size.y
	size = Vector2(PANEL_WIDTH, h)
	_panel_container.size = Vector2(PANEL_WIDTH, h)
	_margin_container.size = Vector2(PANEL_WIDTH, h)
	_vbox.size.x = PANEL_WIDTH - 24
	_vbox.queue_sort()
