extends Control
## Decorative map panel: abstract continents, grid, pulsing nodes, scanner sweep.
## Matches `main_menu_wireframe.jsx` proportions (right-side 1200×600, ~20% past edge).

const MAP_W := 1200.0
const MAP_H := 600.0

const MAP_NODES: Array[Dictionary] = [
	{"id": "can", "x": 0.22, "y": 0.22, "active": false},
	{"id": "usa", "x": 0.20, "y": 0.35, "active": true},
	{"id": "bra", "x": 0.30, "y": 0.65, "active": false},
	{"id": "uk", "x": 0.46, "y": 0.25, "active": true},
	{"id": "fra", "x": 0.48, "y": 0.32, "active": false},
	{"id": "ger", "x": 0.51, "y": 0.28, "active": false},
	{"id": "rus", "x": 0.68, "y": 0.22, "active": false},
	{"id": "chn", "x": 0.74, "y": 0.38, "active": true},
	{"id": "jpn", "x": 0.85, "y": 0.36, "active": false},
	{"id": "ind", "x": 0.68, "y": 0.48, "active": false},
	{"id": "sau", "x": 0.58, "y": 0.46, "active": false},
	{"id": "sgp", "x": 0.76, "y": 0.58, "active": true},
	{"id": "zaf", "x": 0.53, "y": 0.72, "active": false},
	{"id": "aus", "x": 0.84, "y": 0.75, "active": false},
]

var _scanner_angle: float = 0.0


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_IGNORE


func _process(delta: float) -> void:
	_scanner_angle += delta * TAU / 10.0
	queue_redraw()


func _draw() -> void:
	var sz := get_size()
	if sz.x < 1.0 or sz.y < 1.0:
		return

	# Full-viewport grid (50px, cyan ~5% wireframe opacity)
	var grid_c := Color(0.22, 0.74, 0.96, 0.028)
	var x := 0.0
	while x <= sz.x:
		draw_line(Vector2(x, 0), Vector2(x, sz.y), grid_c, 1.0)
		x += 50.0
	var y := 0.0
	while y <= sz.y:
		draw_line(Vector2(0, y), Vector2(sz.x, y), grid_c, 1.0)
		y += 50.0

	# Map panel: anchored right, vertically centred, shifted ~20% past right edge
	var map_origin := Vector2(sz.x - MAP_W * 0.8, (sz.y - MAP_H) * 0.5)
	var vb := Vector2(1000.0, 500.0)

	var continent_fill := Color(0.15, 0.2, 0.25, 0.3)
	var polys: Array[PackedVector2Array] = [
		PackedVector2Array([
			_map_pt(map_origin, vb, Vector2(180, 150)),
			_map_pt(map_origin, vb, Vector2(300, 180)),
			_map_pt(map_origin, vb, Vector2(250, 280)),
			_map_pt(map_origin, vb, Vector2(150, 200)),
		]),
		PackedVector2Array([
			_map_pt(map_origin, vb, Vector2(450, 100)),
			_map_pt(map_origin, vb, Vector2(600, 150)),
			_map_pt(map_origin, vb, Vector2(550, 250)),
			_map_pt(map_origin, vb, Vector2(450, 180)),
		]),
		PackedVector2Array([
			_map_pt(map_origin, vb, Vector2(650, 120)),
			_map_pt(map_origin, vb, Vector2(850, 200)),
			_map_pt(map_origin, vb, Vector2(750, 350)),
			_map_pt(map_origin, vb, Vector2(600, 250)),
		]),
	]
	for p in polys:
		draw_colored_polygon(p, continent_fill)

	var t_ms := Time.get_ticks_msec() / 1000.0
	for node in MAP_NODES:
		var pos := map_origin + Vector2(node["x"] * MAP_W, node["y"] * MAP_H)
		var active: bool = node["active"]
		if active:
			var ping: float = 0.35 + 0.65 * abs(sin(t_ms * 3.2))
			draw_circle(pos, 16.0, Color(0.02, 0.65, 0.76, 0.12 * ping))
		var dot_r := 3.0 if active else 2.25
		var dot_c := Color(0.13, 0.83, 0.93, 1.0) if active else Color(0.28, 0.33, 0.41, 1.0)
		draw_circle(pos, dot_r, dot_c)
		if active:
			draw_arc(pos, dot_r + 1.0, 0.0, TAU, 24, Color(0.13, 0.83, 0.93, 0.45), 2.0, true)

	# Scanner sweep — thin bar rotating ~10s/rev (wireframe `animate-spin` 10s)
	var mc := map_origin + Vector2(MAP_W * 0.5, MAP_H * 0.5)
	var bar_len := maxf(MAP_W, MAP_H) * 1.1
	var bar_h := 6.0
	draw_set_transform(mc, _scanner_angle, Vector2.ONE)
	draw_rect(
		Rect2(0, -bar_h * 0.5, bar_len, bar_h),
		Color(0.02, 0.71, 0.83, 0.14),
		true
	)
	draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)


func _map_pt(origin: Vector2, view_box: Vector2, p: Vector2) -> Vector2:
	return origin + Vector2(p.x / view_box.x * MAP_W, p.y / view_box.y * MAP_H)
