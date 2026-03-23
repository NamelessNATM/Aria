extends Node2D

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

@onready var _camera: Camera2D = $Camera2D
@onready var _map_root: Node2D = $MapRoot
@onready var _background: ColorRect = $MapRoot/Background
@onready var _country_layer: Node2D = $MapRoot/CountryLayer

var _countries_json: Dictionary = {}
var _polygons_json: Dictionary = {}

var _panning: bool = false


func _ready() -> void:
	_camera.make_current()
	# Map polygons are in [0, VIEWPORT_WIDTH] × [0, VIEWPORT_HEIGHT]; center camera on that rect.
	_camera.position = Vector2(VIEWPORT_WIDTH * 0.5, VIEWPORT_HEIGHT * 0.5)
	_background.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_background.color = COLOR_OCEAN_BACKGROUND

	_load_json_files()
	if not _countries_json.has("countries"):
		push_warning("WorldMap: countries.json missing top-level \"countries\"")
	_apply_background_size()
	_build_country_nodes()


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
	_background.size = Vector2(VIEWPORT_WIDTH, VIEWPORT_HEIGHT)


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

		var holder := Node2D.new()
		holder.name = country_id
		holder.set_meta("country_id", country_id)
		_country_layer.add_child(holder)

		var poly := Polygon2D.new()
		poly.polygon = packed
		poly.color = COLOR_UNTOUCHED_FILL
		holder.add_child(poly)

		var area := Area2D.new()
		area.name = "Area2D"
		area.input_pickable = true
		area.monitoring = true
		area.monitorable = true
		holder.add_child(area)

		var col := CollisionPolygon2D.new()
		col.polygon = packed
		col.build_mode = CollisionPolygon2D.BUILD_SEGMENTS
		area.add_child(col)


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
	print("Clicked: ", country_id)


func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT and mb.pressed:
			var world := get_global_mouse_position()
			var children := _country_layer.get_children()
			for i in range(children.size() - 1, -1, -1):
				var holder := children[i] as Node2D
				if holder == null:
					continue
				var poly := holder.get_child(0) as Polygon2D
				if poly == null or poly.polygon.size() < 3:
					continue
				if Geometry2D.is_point_in_polygon(holder.to_local(world), poly.polygon):
					_on_country_clicked(holder.get_meta("country_id") as String)
					get_viewport().set_input_as_handled()
					return
		if mb.button_index == MOUSE_BUTTON_MIDDLE:
			if mb.pressed:
				_panning = true
			else:
				_panning = false
			get_viewport().set_input_as_handled()
			return
		if mb.pressed:
			if mb.button_index == MOUSE_BUTTON_WHEEL_UP:
				_zoom_camera(1.1)
				get_viewport().set_input_as_handled()
				return
			if mb.button_index == MOUSE_BUTTON_WHEEL_DOWN:
				_zoom_camera(1.0 / 1.1)
				get_viewport().set_input_as_handled()
				return
	elif event is InputEventMouseMotion and _panning:
		var mm := event as InputEventMouseMotion
		_camera.position -= mm.relative / _camera.zoom
		get_viewport().set_input_as_handled()


func _zoom_camera(factor: float) -> void:
	var z := _camera.zoom.x * factor
	z = clampf(z, ZOOM_MIN, ZOOM_MAX)
	_camera.zoom = Vector2(z, z)
