extends RefCounted
## Code-driven burst visuals — GDD §9.5.1 (geometry only; colours and timing per type).

const COLOUR_CONTROL := Color("#4A90D9")
const COLOUR_SPREAD := Color("#5DBF6A")
const COLOUR_THREAT := Color("#D94A4A")


static func colour_for_type(burst_type: String) -> Color:
	match burst_type:
		"SPREAD":
			return COLOUR_SPREAD
		"THREAT":
			return COLOUR_THREAT
		_:
			return COLOUR_CONTROL


static func draw_burst(
	canvas: Control, burst_type: String, anim_time_sec: float, fade_t: float
) -> void:
	var centre := canvas.size * 0.5
	var r: float = minf(canvas.size.x, canvas.size.y) * 0.5 - 2.0
	var col := colour_for_type(burst_type)
	col.a *= fade_t
	var fill_col := Color(col.r, col.g, col.b, col.a * 0.05)
	var border_col := Color(col.r, col.g, col.b, col.a * 0.2)
	canvas.draw_circle(centre, r, fill_col)
	canvas.draw_arc(centre, r - 1.0, 0.0, TAU, 64, border_col, 1.0, true)
	match burst_type:
		"CONTROL":
			_draw_control(canvas, centre, r, col, anim_time_sec)
		"SPREAD":
			_draw_spread(canvas, centre, r, col, anim_time_sec)
		"THREAT":
			_draw_threat(canvas, centre, r, col, anim_time_sec)
		_:
			_draw_control(canvas, centre, r, col, anim_time_sec)


static func _draw_control(
	canvas: Control, centre: Vector2, r: float, col: Color, anim_time_sec: float
) -> void:
	var ring_r: float = r * 0.72
	var rot := anim_time_sec * 0.35
	var segments: int = 16
	var dash := TAU / float(segments)
	for i in range(segments):
		if i % 2 == 1:
			continue
		var a0 := rot + float(i) * dash
		var a1 := a0 + dash * 0.85
		canvas.draw_arc(centre, ring_r, a0, a1, 12, col, 2.5, true)
	var core_r: float = r * 0.22
	canvas.draw_circle(centre, core_r, col)


static func _draw_spread(
	canvas: Control, centre: Vector2, r: float, col: Color, anim_time_sec: float
) -> void:
	var loop: float = fposmod(anim_time_sec, 1.5)
	var loop2: float = fposmod(anim_time_sec - 0.75, 1.5)
	for lt in [loop, loop2]:
		var t: float = lt / 1.5
		var ring_r: float = lerpf(r * 0.15, r * 0.95, t)
		var alpha := col.a * (1.0 - t) * 0.85
		var rc := Color(col.r, col.g, col.b, alpha)
		canvas.draw_arc(centre, ring_r, 0.0, TAU, 48, rc, 2.0, true)
	var core_r: float = r * 0.22
	canvas.draw_circle(centre, core_r, col)


static func _draw_threat(
	canvas: Control, centre: Vector2, r: float, col: Color, anim_time_sec: float
) -> void:
	var spin := fposmod(anim_time_sec / 0.6, 1.0) * TAU
	var ring_r: float = r * 0.7
	var arc := PI * 0.42
	var gaps: Array = [[-PI * 0.5 - arc * 0.5, -PI * 0.5 + arc * 0.5], [PI * 0.5 - arc * 0.5, PI * 0.5 + arc * 0.5]]
	for gr in gaps:
		var a0: float = spin + float(gr[0])
		var a1: float = spin + float(gr[1])
		canvas.draw_arc(centre, ring_r, a0, a1, 16, col, 3.0, true)
	var pulse := 0.5 + 0.5 * sin(anim_time_sec * TAU)
	var dscale := lerpf(0.8, 1.3, pulse)
	var dalpha := lerpf(0.7, 1.0, pulse) * col.a
	var side: float = r * 0.2 * dscale
	var pts := PackedVector2Array([
		centre + Vector2(0.0, -side),
		centre + Vector2(side, 0.0),
		centre + Vector2(0.0, side),
		centre + Vector2(-side, 0.0)
	])
	var dc := Color(col.r, col.g, col.b, dalpha)
	var colours := PackedColorArray([dc, dc, dc, dc])
	canvas.draw_polygon(pts, colours)
