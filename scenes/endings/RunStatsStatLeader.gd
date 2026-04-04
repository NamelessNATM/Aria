extends Control

## Expanding middle cell with a dashed horizontal leader (wireframe stat-leader).

const DASH_LEN := 4.0
const GAP_LEN := 4.0
const LINE_COLOUR := Color(0.164706, 0.207843, 0.270588, 1.0) # #2A3545

func _draw() -> void:
	var y := size.y * 0.5 - 1.0
	var x := 0.0
	while x < size.x:
		var dash_end: float = mini(x + DASH_LEN, size.x)
		draw_line(Vector2(x, y), Vector2(dash_end, y), LINE_COLOUR, 1.0)
		x = dash_end + GAP_LEN


func _ready() -> void:
	custom_minimum_size.y = 24.0
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	resized.connect(queue_redraw)
