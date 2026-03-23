extends Node2D

const RADIUS := 28.0
const STROKE_WIDTH := 2.0

var _ring_color: Color = Color.WHITE


func set_ring_color(value: Color) -> void:
	_ring_color = value
	queue_redraw()


func _draw() -> void:
	var fill := Color(_ring_color.r, _ring_color.g, _ring_color.b, 0.6)
	var stroke := Color(_ring_color.r, _ring_color.g, _ring_color.b, 1.0)
	draw_circle(Vector2.ZERO, RADIUS, fill)
	draw_arc(Vector2.ZERO, RADIUS, 0.0, TAU, 64, stroke, STROKE_WIDTH)
