extends Control
## Dashed underline under CP rate (wireframe.jsx: border-dashed border-cyan-500/50).

@export var line_color: Color = Color(0, 0.78, 0.88, 0.5)
@export var dash_length: float = 4.0
@export var gap_length: float = 2.0
@export var line_width: float = 1.0

func _ready() -> void:
	resized.connect(queue_redraw)

func _draw() -> void:
	var y := size.y * 0.5
	var x := 0.0
	var w := size.x
	while x < w:
		var seg_end: float = minf(x + dash_length, w)
		draw_line(Vector2(x, y), Vector2(seg_end, y), line_color, line_width)
		x += dash_length + gap_length
