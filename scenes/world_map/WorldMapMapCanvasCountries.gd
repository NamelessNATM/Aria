extends RefCounted
class_name WorldMapMapCanvasCountries
## Country fill, border (§9.5), celebration fill lerp + particles — keeps WorldMapMapCanvas smaller.
## Pushback: if `get_pushback_active` is true for the country, border uses #E74C3C and tier pulse is skipped (GDD §9.5).
## Formal Review: amber pulsing outline replaces tier border when listed in GameState.coupling.formal_review_countries (unless pushback).

const _CountryMapVisualState := preload("res://scenes/world_map/CountryMapVisualState.gd")
const _WorldMapCelebrationFX := preload("res://scenes/world_map/WorldMapCelebrationFX.gd")


static func polygon_points_to_local(
	points: Array, to_local: Callable
) -> PackedVector2Array:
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
		out.append(to_local.call(Vector2(float(x), float(y))))
	return out


const COLOUR_DETAIL_SELECTED_BORDER := Color(0.0, 1.0, 0.8, 1.0)  # wireframe #00FFCC


static func draw_fills_and_borders(
	canvas: CanvasItem,
	viewbox_size: Vector2,
	canvas_size: Vector2,
	to_local: Callable,
	parent: Node,
	selected_country_id: String = ""
) -> void:
	if parent == null:
		return
	if not parent.has_method(&"get_country_tiers"):
		_draw_fallback_fill_only(canvas, to_local, parent)
		return
	var tiers: Dictionary = parent.call(&"get_country_tiers") as Dictionary
	var pulse_acc: Dictionary = parent.call(&"get_border_pulse_accum_sec") as Dictionary
	var push_active_by_country: Dictionary = parent.call(&"get_pushback_active") as Dictionary
	var celeb_fill: Dictionary = parent.call(&"get_celebration_fill_t") as Dictionary
	var scale_px: float = canvas_size.x / maxf(viewbox_size.x, 1.0)
	var border_width: float = maxf(1.25 * scale_px, 1.0)
	var formal_width: float = maxf(3.0 * scale_px, 1.0)
	var formal_review: Array = GameState.coupling.formal_review_countries
	var fr_pulse: float = 0.0
	if parent.has_method(&"get_formal_review_pulse_accum_sec"):
		fr_pulse = float(parent.call(&"get_formal_review_pulse_accum_sec"))
	var surrender_t: float = 0.0
	if parent.has_method(&"get_formal_surrender_pulse_t"):
		surrender_t = clampf(float(parent.call(&"get_formal_surrender_pulse_t")), 0.0, 1.0)
	for country_id: String in DataManager.get_all_country_ids():
		var poly: Dictionary = DataManager.get_country_polygon(country_id)
		if poly.is_empty():
			continue
		var pts_raw: Variant = poly.get("points", [])
		if typeof(pts_raw) != TYPE_ARRAY:
			continue
		var local_pts := polygon_points_to_local(pts_raw as Array, to_local)
		if local_pts.size() < 3:
			continue
		var fill_col: Color = _CountryMapVisualState.COLOUR_FILL
		if celeb_fill.has(country_id):
			var ft: float = clampf(float(celeb_fill[country_id]), 0.0, 1.0)
			var e: float = _CountryMapVisualState.ease_in_out(ft)
			fill_col = fill_col.lerp(Color(1.0, 1.0, 1.0, fill_col.a), e)
		var is_seeded: bool = GameState.infiltration_map[country_id].get("is_seeded", false)
		if is_seeded and surrender_t > 0.0:
			fill_col = fill_col.lerp(Color(1.0, 1.0, 1.0, fill_col.a), surrender_t)
		canvas.draw_colored_polygon(local_pts, fill_col)
		var tier: int = int(tiers.get(country_id, 0))
		var push_active: bool = bool(push_active_by_country.get(country_id, false))
		var bcol: Color
		var line_width: float = border_width
		if push_active:
			bcol = _CountryMapVisualState.COLOUR_PUSHBACK
		elif formal_review.has(country_id):
			bcol = _CountryMapVisualState.formal_review_border_colour(fr_pulse)
			line_width = formal_width
		else:
			bcol = _CountryMapVisualState.base_border_colour(tier)
			bcol = _CountryMapVisualState.apply_pulse_to_border_colour(
				bcol, tier, float(pulse_acc.get(country_id, 0.0))
			)
		_draw_closed_polyline_on(canvas, local_pts, bcol, line_width)

	if not selected_country_id.is_empty():
		var sel_poly: Dictionary = DataManager.get_country_polygon(selected_country_id)
		if not sel_poly.is_empty():
			var sel_raw: Variant = sel_poly.get("points", [])
			if typeof(sel_raw) == TYPE_ARRAY:
				var sel_local := polygon_points_to_local(sel_raw as Array, to_local)
				if sel_local.size() >= 3:
					var sel_w: float = maxf(3.0 * scale_px, 2.0)
					_draw_closed_polyline_on(canvas, sel_local, COLOUR_DETAIL_SELECTED_BORDER, sel_w)


static func _draw_fallback_fill_only(canvas: CanvasItem, to_local: Callable, _parent: Node) -> void:
	for country_id: String in DataManager.get_all_country_ids():
		var poly: Dictionary = DataManager.get_country_polygon(country_id)
		if poly.is_empty():
			continue
		var pts_raw: Variant = poly.get("points", [])
		if typeof(pts_raw) != TYPE_ARRAY:
			continue
		var local_pts := polygon_points_to_local(pts_raw as Array, to_local)
		if local_pts.size() >= 3:
			canvas.draw_colored_polygon(local_pts, _CountryMapVisualState.COLOUR_FILL)


static func _draw_closed_polyline_on(
	canvas: CanvasItem, pts: PackedVector2Array, col: Color, width: float
) -> void:
	if pts.size() < 2:
		return
	var loop := PackedVector2Array()
	loop.append_array(pts)
	loop.append(pts[0])
	canvas.draw_polyline(loop, col, width, true)


static func draw_celebration_particles(
	canvas: CanvasItem,
	viewbox_size: Vector2,
	canvas_size: Vector2,
	to_local: Callable,
	parent: Node
) -> void:
	if parent == null or not parent.has_method(&"get_celebration_particles_by_country"):
		return
	var by_c: Dictionary = parent.call(&"get_celebration_particles_by_country") as Dictionary
	var scale_px: float = canvas_size.x / maxf(viewbox_size.x, 1.0)
	var half: float = maxf(_WorldMapCelebrationFX.PARTICLE_HALF_SIZE_PX * scale_px, 0.5)
	for _cid: Variant in by_c:
		var arr: Variant = by_c[_cid]
		if typeof(arr) != TYPE_ARRAY:
			continue
		for p_variant: Variant in arr as Array:
			if typeof(p_variant) != TYPE_DICTIONARY:
				continue
			var p: Dictionary = p_variant
			var pos_d: Vector2 = _WorldMapCelebrationFX.particle_position_data(p)
			var local: Vector2 = to_local.call(pos_d) as Vector2
			var age: float = float(p.get("age", 0.0))
			var alpha: float = _WorldMapCelebrationFX.particle_alpha(age)
			if alpha <= 0.001:
				continue
			var c := Color(1.0, 1.0, 1.0, alpha)
			var sz: float = half * 2.0
			canvas.draw_rect(Rect2(local - Vector2(half, half), Vector2(sz, sz)), c)
