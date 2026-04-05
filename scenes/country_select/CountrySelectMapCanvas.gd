extends Control

# ── Signals ──────────────────────────────────────────────────────────────────
signal country_selected(country_id: String)
signal selection_cleared
signal country_pointer_entered(country_id: String)

# ── Constants ────────────────────────────────────────────────────────────────
const VIEWBOX_SIZE       := Vector2(2000.0, 857.0)
const FILL_DEFAULT       := Color(0.102, 0.125, 0.188)       # #1A2030
const FILL_HOVER         := Color(0.133, 0.169, 0.251)       # #222B40
const FILL_SELECTED      := Color(0.0,   0.667, 0.533, 0.25) # #00AA88 25%
const BORDER_DEFAULT     := Color(0.165, 0.208, 0.271)       # #2A3545
const BORDER_HOVER       := Color(0.0,   0.667, 0.533)       # #00AA88
const BORDER_SELECTED    := Color(0.0,   1.0,   0.8)         # #00FFD9
const BORDER_WIDTH       := 2.0
const BORDER_WIDTH_SEL   := 3.0

# ── State ────────────────────────────────────────────────────────────────────
var _selected_id: String = ""
var _hovered_id:  String = ""

# ── Cached polygon data (local space) ────────────────────────────────────────
# { country_id: PackedVector2Array }
var _local_polygons: Dictionary = {}

# ────────────────────────────────────────────────────────────────────────────
func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_STOP
	set_process(false)
	_build_local_polygons()

func _build_local_polygons() -> void:
	for country_id in DataManager.get_all_country_ids():
		var poly_data: Dictionary = DataManager.get_country_polygon(country_id)
		if poly_data.is_empty():
			continue
		var raw_points: Array = poly_data.get("points", [])
		if raw_points.size() < 3:
			continue
		var local_pts := PackedVector2Array()
		for pt in raw_points:
			local_pts.append(_viewbox_to_local(Vector2(pt[0], pt[1])))
		_local_polygons[country_id] = local_pts

# ── Coordinate transform ─────────────────────────────────────────────────────
func _viewbox_to_local(pt: Vector2) -> Vector2:
	var scale: float = minf(size.x / VIEWBOX_SIZE.x, size.y / VIEWBOX_SIZE.y)
	var offset := (size - VIEWBOX_SIZE * scale) * 0.5
	return pt * scale + offset

# ── Rebuild on resize ────────────────────────────────────────────────────────
func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_build_local_polygons()
		queue_redraw()

# ── Draw ─────────────────────────────────────────────────────────────────────
func _draw() -> void:
	for country_id in _local_polygons:
		var pts: PackedVector2Array = _local_polygons[country_id]
		if pts.size() < 3:
			continue
		var fill: Color
		var border: Color
		var border_w: float
		if country_id == _selected_id:
			fill     = FILL_SELECTED
			border   = BORDER_SELECTED
			border_w = BORDER_WIDTH_SEL
		elif country_id == _hovered_id:
			fill     = FILL_HOVER
			border   = BORDER_HOVER
			border_w = BORDER_WIDTH
		else:
			fill     = FILL_DEFAULT
			border   = BORDER_DEFAULT
			border_w = BORDER_WIDTH
		draw_colored_polygon(pts, fill)
		var loop := PackedVector2Array(pts)
		loop.append(pts[0])
		draw_polyline(loop, border, border_w, true)

# ── Input ────────────────────────────────────────────────────────────────────
func _gui_input(event: InputEvent) -> void:
	if event is InputEventMouseMotion:
		var hit := _country_at(event.position)
		if hit != _hovered_id:
			_hovered_id = hit
			queue_redraw()
			if hit != "":
				country_pointer_entered.emit(hit)
	elif event is InputEventMouseButton:
		if event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
			var hit := _country_at(event.position)
			if hit != "":
				_selected_id = hit
				queue_redraw()
				country_selected.emit(hit)
			else:
				_selected_id = ""
				_hovered_id = ""
				queue_redraw()
				selection_cleared.emit()

# ── Hit test ─────────────────────────────────────────────────────────────────
func _country_at(local_pos: Vector2) -> String:
	# Iterate in reverse so countries drawn last (on top) are picked first
	var ids: Array = _local_polygons.keys()
	for i in range(ids.size() - 1, -1, -1):
		var cid: String = ids[i]
		if Geometry2D.is_point_in_polygon(local_pos, _local_polygons[cid]):
			return cid
	return ""

# ── Public API ───────────────────────────────────────────────────────────────
func set_selected(country_id: String) -> void:
	_selected_id = country_id
	queue_redraw()

func clear_selection() -> void:
	_selected_id = ""
	_hovered_id  = ""
	queue_redraw()
