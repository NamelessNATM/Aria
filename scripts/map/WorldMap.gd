extends Node2D

signal country_selected(country_id: String)

## World map: country polygons from data/country_polygons.json, pan/zoom camera.
## Colours: GDD §9.5 Map Visual Specifications

# --- GDD §9.5 — explicit hex values only -------------------------------------------------
const COLOR_MAP_BACKGROUND := Color("#0A0E14") ## Map background (near-black)
const COLOR_OCEAN_BACKGROUND := Color("#0D1520") ## Ocean / background (dark navy)
const COLOR_UNTOUCHED_FILL := Color("#1A2030") ## Untouched state fill (near-black)
const COLOR_BORDER_DIM := Color("#2A3545") ## Country borders dim (reserved for future border draw)
const COLOR_PUSHBACK_RED := Color("#E74C3C") ## Pushback active border
const COLOR_TREATY_BORDER := Color("#2980B9") ## Treaty Nation border (dashed — style TBD)
const COLOR_NEXUS_BORDER := Color("#E67E22") ## NEXUS territory border dim

const VIEWPORT_WIDTH := 1920.0
const VIEWPORT_HEIGHT := 1080.0
const ZOOM_MIN := 0.3
const ZOOM_MAX := 3.0

const PATH_POLYGONS := "res://data/country_polygons.json"
const PATH_COUNTRIES := "res://data/countries.json"
const COUNTRY_NODE_SCENE := preload("res://scenes/map/country_node.tscn")
const CountryDetailPanel := preload("res://scripts/ui/country_detail_panel.gd")

@onready var _camera: Camera2D = $Camera2D
@onready var _map_root: Node2D = $MapRoot
@onready var _background: Sprite2D = $MapRoot/Background
@onready var _country_layer: Node2D = $MapRoot/CountryLayer

var _countries_json: Dictionary = {}
var _polygons_json: Dictionary = {}
var _country_nodes: Dictionary = {} # country_id (String) → CountryNode
var _ui_layer: CanvasLayer = null
var _upgrade_panel: Node = null
@onready var _country_detail_panel: CountryDetailPanel = $HUD/CountryDetailLayer/CountryDetailPanel
@onready var _world_data_panel: Control = $HUD/WorldDataLayer/WorldDataPanel

var _panning: bool = false
## When true (embedded in country select), country clicks do not open the in-game country detail panel.
var country_select_mode: bool = false


func _ready() -> void:
	_camera.make_current()
	# Map polygons are in [0, VIEWPORT_WIDTH] × [0, VIEWPORT_HEIGHT]; center camera on that rect.
	_camera.position = Vector2(VIEWPORT_WIDTH * 0.5, VIEWPORT_HEIGHT * 0.5)

	_load_json_files()
	if _countries_json.has("countries"):
		push_warning("WorldMap: countries.json missing top-level \"countries\"")
	_apply_background_size()
	_build_country_nodes()
	_ui_layer = CanvasLayer.new()
	_ui_layer.layer = 10
	add_child(_ui_layer)
	var panel_scene: PackedScene = load("res://scenes/ui/upgrade_panel.tscn")
	if panel_scene != null:
		_upgrade_panel = panel_scene.instantiate()
		_ui_layer.add_child(_upgrade_panel)
	else:
		push_error("WorldMap: could not load upgrade_panel.tscn")
	_clamp_camera_to_playfield()
	GameState.active_effects_changed.connect(_on_active_effects_changed)
	GameState.state_reset.connect(_on_state_reset)
	GameState.sector_infiltration_changed.connect(_on_sector_infiltration_changed)
	EventBus.pushback_triggered.connect(_on_pushback_triggered)
	EventBus.route_timer_fired.connect(_on_route_timer_fired)
	_sync_country_fill_from_state()

	EventBus.game_won.connect(func(_ending_id: String) -> void:
		SaveManager.stop_autosave()
	)
	EventBus.game_lost.connect(func(_ending_id: String) -> void:
		SaveManager.stop_autosave()
	)
	# Only autosave during active gameplay (not when this map is embedded in country-select).
	if not country_select_mode:
		SaveManager.start_autosave()

func _process(delta: float) -> void:
	InfiltrationEngine.tick(delta)
	RegulationEngine.tick(delta)
	EventEngine.tick(delta)
	ToneEngine.tick(delta)
	AdversaryEngine.apply_pending_spikes_phase()


func _clamp_camera_to_playfield() -> void:
	## Keep the 1920×1080 map rect in view; when zoomed out past the playfield, lock to center.
	var zoom := _camera.zoom.x
	var vs := get_viewport().get_visible_rect().size
	var half_w := vs.x / (2.0 * zoom)
	var half_h := vs.y / (2.0 * zoom)
	var cx := _camera.position.x
	var cy := _camera.position.y
	if half_w >= VIEWPORT_WIDTH * 0.5:
		cx = VIEWPORT_WIDTH * 0.5
	else:
		cx = clampf(cx, half_w, VIEWPORT_WIDTH - half_w)
	if half_h >= VIEWPORT_HEIGHT * 0.5:
		cy = VIEWPORT_HEIGHT * 0.5
	else:
		cy = clampf(cy, half_h, VIEWPORT_HEIGHT - half_h)
	_camera.position = Vector2(cx, cy)


func _load_json_files() -> void:
	_polygons_json = _load_json(PATH_POLYGONS)
	_countries_json = _load_json(PATH_COUNTRIES)


func _load_json(path: String) -> Dictionary:
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		push_error("WorldMap: failed to open %s — %s" % [path, FileAccess.get_open_error()])
		return {}
	var text := f.get_as_text()
	var data: Variant = JSON.parse_string(text)
	if data == null or not data is Dictionary:
		push_error("WorldMap: invalid JSON: %s" % path)
		return {}
	return data as Dictionary


func _apply_background_size() -> void:
	_background.position = Vector2.ZERO
	if _background.texture != null:
		var tex_size := _background.texture.get_size()
		_background.scale = Vector2(VIEWPORT_WIDTH / tex_size.x, VIEWPORT_HEIGHT / tex_size.y)
	else:
		_background.scale = Vector2(VIEWPORT_WIDTH / 2000.0, VIEWPORT_HEIGHT / 857.0)


func _build_country_nodes() -> void:
	var meta: Variant = _polygons_json.get("_meta", {})
	if meta is not Dictionary:
		push_error("WorldMap: country_polygons.json missing _meta")
		return
	var vb_w: float = float(meta.get("viewbox_width", 1.0))
	var vb_h: float = float(meta.get("viewbox_height", 1.0))
	if vb_w <= 0.0 or vb_h <= 0.0:
		push_error("WorldMap: invalid viewbox dimensions in country_polygons.json")
		return

	var scale_x := VIEWPORT_WIDTH / vb_w
	var scale_y := VIEWPORT_HEIGHT / vb_h

	var by_country: Variant = _polygons_json.get("countries", {})
	if by_country is not Dictionary:
		push_error("WorldMap: country_polygons.json missing countries")
		return
	var cmap: Dictionary = by_country

	for country_id in GameState.COUNTRY_IDS:
		if not cmap.has(country_id):
			push_warning("WorldMap: no polygon data for country_id=%s" % country_id)
			continue
		var entry: Variant = cmap[country_id]
		if entry is not Dictionary:
			continue
		var pts: Variant = entry.get("points", [])
		if pts is not Array or (pts as Array).is_empty():
			push_warning("WorldMap: empty points for %s" % country_id)
			continue

		var packed := _scale_points_to_viewport(pts as Array, scale_x, scale_y)
		if packed.size() < 3:
			push_warning("WorldMap: polygon too small for %s" % country_id)
			continue

		var cn: CountryNode = COUNTRY_NODE_SCENE.instantiate()
		cn.name = country_id
		_country_layer.add_child(cn)
		var countries_list: Array = _countries_json.get("countries", [])
		var display_name := country_id
		for c_entry: Variant in countries_list:
			if c_entry is Dictionary and c_entry.get("id", "") == country_id:
				display_name = str(c_entry.get("name", country_id))
				break
		cn.initialise(country_id, packed, display_name)
		cn.country_clicked.connect(_on_country_clicked)
		_country_nodes[country_id] = cn
	get_tree().process_frame.connect(_enable_country_input, CONNECT_ONE_SHOT)


func _enable_country_input() -> void:
	for child in _country_layer.get_children():
		if child.has_method("enable_input"):
			child.enable_input()


func _scale_points_to_viewport(raw: Array, scale_x: float, scale_y: float) -> PackedVector2Array:
	var out := PackedVector2Array()
	for item in raw:
		if item is not Array:
			continue
		var pair: Array = item
		if pair.size() < 2:
			continue
		var x := float(pair[0])
		var y := float(pair[1])
		out.append(Vector2(x * scale_x, y * scale_y))
	return out


func _on_country_clicked(country_id: String) -> void:
	EventBus.close_world_data_requested.emit()
	if not country_select_mode and _country_detail_panel != null:
		_country_detail_panel.open(country_id)
	country_selected.emit(country_id)


func _on_active_effects_changed(country_id: String, effects: Array) -> void:
	if _country_nodes.has(country_id):
		_country_nodes[country_id]._sync_status_effects(effects)


func _on_sector_infiltration_changed(country_id: String, sector_id: String, value: float) -> void:
	if not _country_nodes.has(country_id):
		return
	var cn: CountryNode = _country_nodes[country_id]
	if not is_instance_valid(cn):
		return
	cn.update_infiltration({sector_id: value})


func _sync_country_fill_from_state() -> void:
	for country_id: String in GameState.COUNTRY_IDS:
		if not _country_nodes.has(country_id):
			continue
		var cn: CountryNode = _country_nodes[country_id]
		if not is_instance_valid(cn):
			continue
		var sector_data: Dictionary = {}
		for sector_id: String in GameState.SECTOR_IDS:
			sector_data[sector_id] = GameState.get_sector_infiltration(country_id, sector_id)
		cn.update_infiltration(sector_data)


func _on_state_reset() -> void:
	for cid in _country_nodes:
		_country_nodes[cid]._sync_status_effects([])


func _on_pushback_triggered(country_id: String, _sector_id: String, _reduce_amount: float, _reg_spike: float) -> void:
	if not _country_nodes.has(country_id):
		return
	var cn: CountryNode = _country_nodes[country_id]
	if is_instance_valid(cn):
		cn.trigger_pushback_flash()


func _on_route_timer_fired(source_id: String, dest_id: String) -> void:
	# TODO [DESIGN-TBD]: animate visual pulse dot along connection line from source to destination country.
	# Travel time: [BALANCE-TBD] seconds. Appearance: small bright dot, fades on arrival.
	# Direction: source → destination only.
	pass


func _unhandled_input(event: InputEvent) -> void:
	# TODO: GDD §9.8 lists Space for pause — implement when game-speed controls are built.
	if event is InputEventKey and event.pressed and \
			event.keycode == KEY_ESCAPE and not event.echo:
		if get_tree().paused:
			pass  # PauseMenu handles its own close while paused
		else:
			var pm := get_node_or_null("HUD/PauseMenu")
			if pm == null:
				var hud := get_tree().get_first_node_in_group("hud")
				if hud != null:
					pm = hud.get_node_or_null("PauseMenu")
			if pm != null and pm.has_method("open_pause"):
				pm.call("open_pause")
			get_viewport().set_input_as_handled()
		return
	if event is InputEventKey and event.is_action_pressed("ui_upgrade_panel"):
		if _upgrade_panel != null:
			_upgrade_panel.toggle_panel()
		get_viewport().set_input_as_handled()
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_MIDDLE:
			if mb.pressed:
				_panning = true
			else:
				_panning = false
			get_viewport().set_input_as_handled()
			return
		if mb.pressed:
			var click_pos: Vector2 = mb.global_position
			var over_ui := _is_mouse_over_ui(click_pos)

			if mb.button_index == MOUSE_BUTTON_LEFT:
				if _country_detail_panel != null and _country_detail_panel.visible:
					var panel_rect: Rect2 = _country_detail_panel.get_global_rect()
					if not panel_rect.has_point(click_pos):
						_country_detail_panel.close()
						get_viewport().set_input_as_handled()
						return
				elif _world_data_panel != null and _world_data_panel.has_method("is_open") and _world_data_panel.is_open():
					var wrect: Rect2 = _world_data_panel.get_global_rect()
					if not wrect.has_point(click_pos):
						_world_data_panel.close()
						get_viewport().set_input_as_handled()
						return

			if mb.button_index == MOUSE_BUTTON_WHEEL_UP:
				if not over_ui:
					_zoom_camera(1.1)
					get_viewport().set_input_as_handled()
				return
			if mb.button_index == MOUSE_BUTTON_WHEEL_DOWN:
				if not over_ui:
					_zoom_camera(1.0 / 1.1)
					get_viewport().set_input_as_handled()
				return
	elif event is InputEventMouseMotion and _panning:
		var mm := event as InputEventMouseMotion
		_camera.position -= mm.relative / _camera.zoom
		_clamp_camera_to_playfield()
		get_viewport().set_input_as_handled()


func _zoom_camera(factor: float) -> void:
	var z := _camera.zoom.x * factor
	z = clampf(z, ZOOM_MIN, ZOOM_MAX)
	_camera.zoom = Vector2(z, z)
	_clamp_camera_to_playfield()


func _is_mouse_over_ui(pos: Vector2) -> bool:
	if _country_detail_panel != null and _country_detail_panel.visible and _country_detail_panel.get_global_rect().has_point(pos):
		return true
	if _world_data_panel != null and _world_data_panel.has_method("is_open") and _world_data_panel.is_open() and _world_data_panel.get_global_rect().has_point(pos):
		return true
	if _upgrade_panel != null and _upgrade_panel.visible and _upgrade_panel.get_global_rect().has_point(pos):
		return true
	var cm_panel = get_node_or_null("HUD/CountermeasuresPanel")
	if cm_panel != null and cm_panel.visible and cm_panel.get_global_rect().has_point(pos):
		return true
	return false
