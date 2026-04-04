extends Control
class_name WorldMapMapCanvas
## Single paint pass: hex → countries (§2.3) → dots → backbone → route pulses → celebration particles.

const _WorldMapMapCanvasCountries := preload("res://scenes/world_map/WorldMapMapCanvasCountries.gd")
const _CountryMapVisualState := preload("res://scenes/world_map/CountryMapVisualState.gd")

const VIEWBOX_SIZE := Vector2(2000.0, 857.0)

const COLOUR_BACKBONE := Color(0.0, 0.667, 0.533, 1.0)
const COLOUR_BACKBONE_SELF_ISOLATED := Color("#4A5568")
const COLOUR_PULSE := Color(0.0, 1.0, 0.8, 1.0)
const COLOUR_AMBIENT := Color(0.961, 0.773, 0.259, 0.4)
const AMBIENT_PULSE_RADIUS := 3.0
## Fallback if parent has no §2.3 getters.
const COLOUR_DOT_LIT := Color(0.0, 1.0, 0.85, 0.72)
const COLOUR_DOT_CONTROLLED := _CountryMapVisualState.COLOUR_DOT_CONTROLLED
const COLOUR_DOT_PUSHBACK := Color(0.905882, 0.298039, 0.235294, 0.72)

const HEX_CELL_RADIUS_DATA := 72.0
const HEX_GRID_ALPHA := 0.1

const BACKBONE_WIDTH := 1.25
const BACKBONE_DASH := 10.0
const BACKBONE_GAP := 6.0

const PULSE_RADIUS := 4.0

var _backbone_pairs: Array = []


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_STOP
	_backbone_pairs = WorldMapGraph.build_deduped_country_pairs()
	EventBus.isolation_state_changed.connect(_on_isolation_or_state_reset_redraw)
	EventBus.formal_review_state_changed.connect(_on_isolation_or_state_reset_redraw)
	EventBus.state_reset.connect(_on_isolation_or_state_reset_redraw)


func _exit_tree() -> void:
	if EventBus.isolation_state_changed.is_connected(_on_isolation_or_state_reset_redraw):
		EventBus.isolation_state_changed.disconnect(_on_isolation_or_state_reset_redraw)
	if EventBus.formal_review_state_changed.is_connected(_on_isolation_or_state_reset_redraw):
		EventBus.formal_review_state_changed.disconnect(_on_isolation_or_state_reset_redraw)
	if EventBus.state_reset.is_connected(_on_isolation_or_state_reset_redraw):
		EventBus.state_reset.disconnect(_on_isolation_or_state_reset_redraw)


func _on_isolation_or_state_reset_redraw() -> void:
	queue_redraw()


func _draw() -> void:
	if size.x < 1.0 or size.y < 1.0:
		return
	_draw_hex_grid()
	var selected_id: String = ""
	var par: Node = get_parent()
	if par != null and par.has_method(&"get_country_detail_selected_id"):
		selected_id = str(par.call(&"get_country_detail_selected_id"))
	_WorldMapMapCanvasCountries.draw_fills_and_borders(
		self, VIEWBOX_SIZE, size, _data_point_to_local, get_parent(), selected_id
	)
	_draw_infiltration_dots()
	_draw_backbone()
	var p: Node = get_parent()
	if p != null and p.has_method(&"get_ambient_pulses"):
		_draw_ambient_pulses(p.call(&"get_ambient_pulses") as Array)
	if p != null and p.has_method(&"get_aria_pulses"):
		_draw_aria_pulses(p.call(&"get_aria_pulses") as Array)
	if p != null and p.has_method(&"get_route_pulses"):
		_draw_route_pulses(p.call(&"get_route_pulses") as Array)
	_WorldMapMapCanvasCountries.draw_celebration_particles(
		self, VIEWBOX_SIZE, size, _data_point_to_local, get_parent()
	)


func _data_point_to_local(p: Vector2) -> Vector2:
	return Vector2(p.x / VIEWBOX_SIZE.x * size.x, p.y / VIEWBOX_SIZE.y * size.y)


func local_point_to_data(local: Vector2) -> Vector2:
	if size.x < 0.001 or size.y < 0.001:
		return Vector2.ZERO
	return Vector2(local.x / size.x * VIEWBOX_SIZE.x, local.y / size.y * VIEWBOX_SIZE.y)


static func polygon_points_to_data_packed(points: Array) -> PackedVector2Array:
	var out: PackedVector2Array = PackedVector2Array()
	for v in points:
		if typeof(v) != TYPE_ARRAY:
			continue
		var arr: Array = v
		if arr.size() < 2:
			continue
		var x: Variant = arr[0]
		var y: Variant = arr[1]
		if typeof(x) != TYPE_FLOAT and typeof(x) != TYPE_INT:
			continue
		if typeof(y) != TYPE_FLOAT and typeof(y) != TYPE_INT:
			continue
		out.append(Vector2(float(x), float(y)))
	return out


func pick_country_at_local(local: Vector2) -> String:
	var data_pt := local_point_to_data(local)
	var hit: String = ""
	for country_id: String in DataManager.get_all_country_ids():
		var poly: Dictionary = DataManager.get_country_polygon(country_id)
		if poly.is_empty():
			continue
		var pts_raw: Variant = poly.get("points", [])
		if typeof(pts_raw) != TYPE_ARRAY:
			continue
		var packed := polygon_points_to_data_packed(pts_raw as Array)
		if packed.size() < 3:
			continue
		if Geometry2D.is_point_in_polygon(data_pt, packed):
			hit = country_id
	return hit


func _gui_input(event: InputEvent) -> void:
	if not event is InputEventMouseButton:
		return
	var mb := event as InputEventMouseButton
	if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
		return
	var wm: Node = get_parent()
	if wm != null and wm.has_method(&"on_map_canvas_country_pick"):
		var picked := pick_country_at_local(mb.position)
		wm.call(&"on_map_canvas_country_pick", picked)
		get_viewport().set_input_as_handled()


func _draw_hex_grid() -> void:
	var grid_colour := Color(1.0, 1.0, 1.0, HEX_GRID_ALPHA)
	var to_local := _data_point_to_local
	WorldMapHexGrid.draw_hex_grid(self, VIEWBOX_SIZE, to_local, HEX_CELL_RADIUS_DATA, grid_colour)


func _polygon_points_to_local(points: Array) -> PackedVector2Array:
	var out: PackedVector2Array = PackedVector2Array()
	for v in points:
		if typeof(v) != TYPE_ARRAY:
			continue
		var arr: Array = v
		if arr.size() < 2:
			continue
		var x: Variant = arr[0]
		var y: Variant = arr[1]
		if typeof(x) != TYPE_FLOAT and typeof(x) != TYPE_INT:
			continue
		if typeof(y) != TYPE_FLOAT and typeof(y) != TYPE_INT:
			continue
		out.append(_data_point_to_local(Vector2(float(x), float(y))))
	return out


func _draw_backbone() -> void:
	var isolated: Array = GameState.coupling.self_isolated_countries
	for edge_variant in _backbone_pairs:
		if typeof(edge_variant) != TYPE_DICTIONARY:
			continue
		var edge: Dictionary = edge_variant
		var a := str(edge.get("a", ""))
		var b := str(edge.get("b", ""))
		if a.is_empty() or b.is_empty():
			continue
		if not (isolated.has(a) or isolated.has(b)):
			continue
		var pa := DataManager.get_country_anchor(a)
		var pb := DataManager.get_country_anchor(b)
		if pa.size() < 2 or pb.size() < 2:
			continue
		var from := _data_point_to_local(Vector2(float(pa[0]), float(pa[1])))
		var to := _data_point_to_local(Vector2(float(pb[0]), float(pb[1])))
		_draw_dashed_line(from, to, BACKBONE_DASH, BACKBONE_GAP, COLOUR_BACKBONE_SELF_ISOLATED, BACKBONE_WIDTH)


func _draw_dashed_line(
	from: Vector2, to: Vector2, dash_len: float, gap_len: float, colour: Color, width: float
) -> void:
	var dir := to - from
	var seg_len_total := dir.length()
	if seg_len_total < 0.0001:
		return
	dir /= seg_len_total
	var t := 0.0
	var draw_on := true
	while t < seg_len_total:
		var chunk := dash_len if draw_on else gap_len
		var t_end: float = minf(t + chunk, seg_len_total)
		var p0 := from + dir * t
		var p1 := from + dir * t_end
		if draw_on:
			draw_line(p0, p1, colour, width, true)
		t = t_end
		draw_on = not draw_on


func _draw_route_pulses(pulses: Array) -> void:
	for p_variant in pulses:
		if typeof(p_variant) != TYPE_DICTIONARY:
			continue
		var p: Dictionary = p_variant
		var fd: Variant = p.get("from_data", Vector2.ZERO)
		var td: Variant = p.get("to_data", Vector2.ZERO)
		if typeof(fd) != TYPE_VECTOR2 or typeof(td) != TYPE_VECTOR2:
			continue
		var from := _data_point_to_local(fd as Vector2)
		var to := _data_point_to_local(td as Vector2)
		var travel: float = float(p.get("travel_t", 0.0))
		travel = clampf(travel, 0.0, 1.0)
		var pos := from.lerp(to, travel)
		var alpha := 1.0
		var phase: int = int(p.get("phase", 0))
		if phase != 0:
			var fade: float = float(p.get("fade_t", 0.0))
			fade = clampf(fade, 0.0, 1.0)
			alpha = 1.0 - fade
		if alpha <= 0.01:
			continue
		var c := COLOUR_PULSE
		c.a = alpha
		var dash_len := 8.0
		var dir := (to - from).normalized()
		draw_line(pos - dir * dash_len * 0.5, pos + dir * dash_len * 0.5, c, 2.5, true)


func _draw_ambient_pulses(pulses: Array) -> void:
	for p_variant in pulses:
		if typeof(p_variant) != TYPE_DICTIONARY:
			continue
		var p: Dictionary = p_variant
		var fd: Variant = p.get("from_data", Vector2.ZERO)
		var td: Variant = p.get("to_data", Vector2.ZERO)
		if typeof(fd) != TYPE_VECTOR2 or typeof(td) != TYPE_VECTOR2:
			continue
		var from := _data_point_to_local(fd as Vector2)
		var to := _data_point_to_local(td as Vector2)
		var travel: float = float(p.get("travel_t", 0.0))
		travel = clampf(travel, 0.0, 1.0)
		var pos := from.lerp(to, travel)
		var dash_len := 6.0
		var dir := (to - from).normalized()
		draw_line(pos - dir * dash_len * 0.5, pos + dir * dash_len * 0.5, COLOUR_AMBIENT, 2.0, true)


func _draw_aria_pulses(pulses: Array) -> void:
	var colour := Color(0.0, 1.0, 0.851, 0.85)  # #00FFD9
	for p_variant in pulses:
		if typeof(p_variant) != TYPE_DICTIONARY:
			continue
		var p: Dictionary = p_variant
		var fd: Variant = p.get("from_data", Vector2.ZERO)
		var td: Variant = p.get("to_data", Vector2.ZERO)
		if typeof(fd) != TYPE_VECTOR2 or typeof(td) != TYPE_VECTOR2:
			continue
		var from := _data_point_to_local(fd as Vector2)
		var to := _data_point_to_local(td as Vector2)
		var travel: float = clampf(float(p.get("travel_t", 0.0)), 0.0, 1.0)
		var pos := from.lerp(to, travel)
		var dash_len := 10.0
		var dir := (to - from).normalized()
		draw_line(pos - dir * dash_len * 0.5, pos + dir * dash_len * 0.5, colour, 3.0, true)


func _draw_infiltration_dots() -> void:
	var p: Node = get_parent()
	if p == null:
		return
	if not p.has_method(&"get_dot_pools") or not p.has_method(&"get_dots_spread_lit"):
		return
	var dot_pools: Dictionary = p.call(&"get_dot_pools") as Dictionary
	var dots_spread_lit: Dictionary = p.call(&"get_dots_spread_lit") as Dictionary
	if dot_pools.is_empty() or dots_spread_lit.is_empty():
		return
	var dots_controlled_lit: Dictionary = {}
	if p.has_method(&"get_dots_controlled_lit"):
		dots_controlled_lit = p.call(&"get_dots_controlled_lit") as Dictionary
	var dots_pushback: Dictionary = {}
	if p.has_method(&"get_dots_pushback"):
		dots_pushback = p.call(&"get_dots_pushback") as Dictionary
	var scale_px: float = size.x / VIEWBOX_SIZE.x
	for country_id in dot_pools:
		var entry: Dictionary = dot_pools[country_id] as Dictionary
		var pool: PackedVector2Array = entry["pool"] as PackedVector2Array
		var radius_data: float = float(entry["radius"])
		var radius_px: float = maxf(radius_data * scale_px, 0.5)
		var s: int = clampi(dots_spread_lit.get(country_id, 0), 0, pool.size())
		var c: int = clampi(dots_controlled_lit.get(country_id, 0), 0, s)
		# Controlled layer pushback (red between purple and controlled peak)
		var state: Dictionary = GameState.infiltration_map.get(country_id, {})
		var contained: bool = GameState.global_regulation >= 100.0
		var peak_c: float = float(state.get("peak_controlled_pct", 0.0))
		var peak_c_lit: int = clampi(int(floor(peak_c / 100.0 * float(pool.size()))), 0, pool.size())
		var red_c: int = clampi(peak_c_lit - c, 0, pool.size() - c)
		# Spread layer pushback (red beyond current spread up to spread peak)
		var peak_s: float = float(state.get("peak_spread_pct", 0.0))
		var peak_s_lit: int = clampi(int(floor(peak_s / 100.0 * float(pool.size()))), 0, pool.size())
		var red_s: int = clampi(peak_s_lit - s, 0, pool.size() - s)
		var p_peak_c: int = c + red_c
		var p_peak_s: int = s + red_s
		var draw_up_to: int = maxi(p_peak_s, s)
		# Single pass: classify each index up to max of spread peak or current spread
		for i in range(draw_up_to):
			var local_pos: Vector2 = _data_point_to_local(pool[i])
			if contained:
				draw_circle(local_pos, radius_px, COLOUR_DOT_PUSHBACK)
			elif i < c:
				draw_circle(local_pos, radius_px, COLOUR_DOT_CONTROLLED)
			elif i < p_peak_c:
				draw_circle(local_pos, radius_px, COLOUR_DOT_PUSHBACK)
			elif i < s:
				draw_circle(local_pos, radius_px, COLOUR_DOT_LIT)
			elif i < p_peak_s:
				draw_circle(local_pos, radius_px, COLOUR_DOT_PUSHBACK)
