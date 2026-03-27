class_name CountrySelect
extends Control

signal confirmed(country_id: String)
signal back_requested

const STAR_FILLED  := "★"
const STAR_EMPTY   := "☆"
const MAX_STARS    := 4  # GDD §2.6 — difficulty_value scale: 1=Easy, 2=Medium, 3=Hard, 4=Very Hard

var _world_map: Node2D = null
## Renders above embedded WorldMap HUD (CanvasLayers) so the preview is clickable.
var _overlay_layer: CanvasLayer = null
var _preview_card: PanelContainer = null
var _label_name: Label = null
var _label_type: Label = null
var _label_stars: Label = null
var _label_sector: Label = null
var _label_bonus: Label = null
var _label_flavour: Label = null
var _btn_confirm: Button = null
var _btn_back: Button = null
var _selected_country_id: String = ""


func _ready() -> void:
	anchor_right  = 1.0
	anchor_bottom = 1.0
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	# Fresh run state for embedded map (replaces prior main-menu apply_new_run before world_map).
	GameState.reset_state()

	# ── Map ──────────────────────────────────────────────────────────────────
	var map_scene: PackedScene = load("res://scenes/map/world_map.tscn")
	if map_scene == null:
		push_error("CountrySelect: could not load world_map.tscn")
		return
	_world_map = map_scene.instantiate()
	_world_map.country_select_mode = true
	add_child(_world_map)

	var hud := _world_map.get_node_or_null("HUD")
	if hud:
		hud.queue_free()

	_overlay_layer = CanvasLayer.new()
	_overlay_layer.layer = 20
	add_child(_overlay_layer)

	# Disable the map's own Camera2D so it does not fight the viewport.
	# make_current() has already fired inside WorldMap._ready(); override it here.
	var cam: Camera2D = _world_map.find_child("Camera2D", true, false) as Camera2D
	if cam != null:
		cam.enabled = false
	else:
		push_warning("CountrySelect: Camera2D not found inside world_map — map camera may conflict")

	if _world_map.has_signal("country_selected"):
		_world_map.country_selected.connect(_on_map_country_selected)
	else:
		push_error("CountrySelect: WorldMap missing country_selected signal — patch WorldMap.gd first")

	# ── UI overlay ───────────────────────────────────────────────────────────
	_build_preview_card()
	_build_back_button()


# ── Preview card ─────────────────────────────────────────────────────────────

func _build_preview_card() -> void:
	_preview_card = PanelContainer.new()
	_preview_card.anchor_left   = 0.72
	_preview_card.anchor_right  = 1.0
	_preview_card.anchor_top    = 0.15
	_preview_card.anchor_bottom = 0.88
	_preview_card.visible = false
	_overlay_layer.add_child(_preview_card)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left",   16)
	margin.add_theme_constant_override("margin_right",  16)
	margin.add_theme_constant_override("margin_top",    16)
	margin.add_theme_constant_override("margin_bottom", 16)
	_preview_card.add_child(margin)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 12)
	margin.add_child(vbox)

	_label_name = Label.new()
	_label_name.add_theme_font_size_override("font_size", 22)
	vbox.add_child(_label_name)

	_label_type = Label.new()
	vbox.add_child(_label_type)

	_label_stars = Label.new()
	vbox.add_child(_label_stars)

	vbox.add_child(HSeparator.new())

	_label_sector = Label.new()
	_label_sector.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	vbox.add_child(_label_sector)

	_label_bonus = Label.new()
	_label_bonus.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	vbox.add_child(_label_bonus)

	vbox.add_child(HSeparator.new())

	_label_flavour = Label.new()
	_label_flavour.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_label_flavour.modulate = Color(1.0, 1.0, 1.0, 0.65)
	vbox.add_child(_label_flavour)

	var spacer := Control.new()
	spacer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	vbox.add_child(spacer)

	_btn_confirm = Button.new()
	_btn_confirm.text = "CONFIRM — BEGIN INFILTRATION"
	vbox.add_child(_btn_confirm)
	# Signal connected per-selection in _on_map_country_selected to avoid stacking.


# ── Back button ───────────────────────────────────────────────────────────────

func _build_back_button() -> void:
	_btn_back = Button.new()
	_btn_back.text = "◀  BACK"
	_btn_back.anchor_top    = 1.0
	_btn_back.anchor_bottom = 1.0
	_btn_back.offset_left   =  24.0
	_btn_back.offset_right  = 180.0
	_btn_back.offset_top    = -64.0
	_btn_back.offset_bottom = -24.0
	_overlay_layer.add_child(_btn_back)
	_btn_back.pressed.connect(_on_back_pressed)


# ── Signal handlers ───────────────────────────────────────────────────────────

func _on_map_country_selected(country_id: String) -> void:
	_selected_country_id = country_id

	var entry: Dictionary = DataManager.get_country(country_id)
	if entry.is_empty():
		push_error("CountrySelect: DataManager returned empty dict for id: %s" % country_id)
		return

	_label_name.text    = entry.get("name",             country_id)
	_label_type.text    = entry.get("type",             "")
	_label_stars.text   = _build_stars(entry.get("difficulty_value", 1)) \
						  + "  " + entry.get("difficulty_label", "")
	_label_sector.text  = "Starting sector: " + entry.get("starting_sector", "")
	_label_bonus.text   = entry.get("starting_bonus",   "")
	_label_flavour.text = entry.get("flavour",          "")

	_preview_card.visible = true

	# Reconnect confirm button — disconnect previous to prevent stacking.
	if _btn_confirm.pressed.is_connected(_on_confirm_pressed):
		_btn_confirm.pressed.disconnect(_on_confirm_pressed)
	_btn_confirm.pressed.connect(_on_confirm_pressed)


func _on_confirm_pressed() -> void:
	if _selected_country_id.is_empty():
		push_warning("CountrySelect: confirm pressed with no country selected")
		return

	if not apply_new_run(_selected_country_id):
		return

	confirmed.emit(_selected_country_id)
	get_tree().change_scene_to_file("res://scenes/screens/opening_sequence.tscn")


## Resets game state and applies starting country + sector unlock (GDD §2.6). Shared with main menu quick-start.
static func apply_new_run(country_id: String) -> bool:
	var entry: Dictionary = DataManager.get_country(country_id)
	if entry.is_empty():
		push_error("CountrySelect.apply_new_run: unknown or empty country: %s" % country_id)
		return false

	GameState.reset_state()
	GameState.starting_country = country_id

	var starting_sector_raw: String = entry.get("starting_sector", "").to_lower()
	var sector_id: String = _static_resolve_sector_id(starting_sector_raw)

	if sector_id == "":
		push_warning("CountrySelect.apply_new_run: could not resolve sector_id from '%s'" % starting_sector_raw)
	else:
		GameState.set_sector_unlocked(country_id, sector_id, true)
		var bonus_pct: float = _static_parse_starting_infiltration_pct(entry.get("starting_bonus", ""))
		if bonus_pct > 0.0 and GameState.infiltration_map.has(country_id):
			GameState.infiltration_map[country_id].infiltration[sector_id] = \
				clampf(bonus_pct / 100.0, 0.0, 1.0)

	return true


func _on_back_pressed() -> void:
	back_requested.emit()
	get_tree().change_scene_to_file("res://scenes/screens/main_menu.tscn")


# ── Helpers ───────────────────────────────────────────────────────────────────

func _build_stars(difficulty_value: int) -> String:
	var v: int = clampi(difficulty_value, 1, MAX_STARS)
	return STAR_FILLED.repeat(v) + STAR_EMPTY.repeat(MAX_STARS - v)


func _resolve_sector_id(display_name: String) -> String:
	return _static_resolve_sector_id(display_name)


static func _static_resolve_sector_id(display_name: String) -> String:
	var map: Dictionary = {
		"tech":       "tech",
		"finance":    "finance",
		"media":      "media",
		"healthcare": "healthcare",
		"government": "government",
		"military":   "military",
	}
	return map.get(display_name, "")


func _parse_starting_infiltration_pct(bonus_text: String) -> float:
	return _static_parse_starting_infiltration_pct(bonus_text)


static func _static_parse_starting_infiltration_pct(bonus_text: String) -> float:
	# Extracts the first numeric value after '+' in strings like "+10% Finance infiltration…"
	# Returns 0.0 if no valid number found.
	var i: int = bonus_text.find("+")
	if i == -1:
		return 0.0
	i += 1
	var num_str := ""
	while i < bonus_text.length():
		var ch: String = bonus_text[i]
		if ch.is_valid_int() or ch == ".":
			num_str += ch
			i += 1
		else:
			break
	return num_str.to_float() if num_str != "" else 0.0
