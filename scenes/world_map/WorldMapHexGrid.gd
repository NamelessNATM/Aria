extends RefCounted
class_name WorldMapHexGrid
## Flat-topped hex lattice in data (viewbox) space; drawn via CanvasItem in local space.


static func draw_hex_grid(
	ci: CanvasItem,
	viewbox_size: Vector2,
	data_to_local: Callable,
	cell_radius: float,
	colour: Color
) -> void:
	if cell_radius <= 0.0:
		return
	## Flat-top hex, circumradius = cell_radius (odd-r horizontal stagger; Red Blob Games layout).
	var x_step := sqrt(3.0) * cell_radius
	var y_step := 1.5 * cell_radius
	var cols := int(ceil(viewbox_size.x / x_step)) + 3
	var rows := int(ceil(viewbox_size.y / y_step)) + 3
	for row in range(-1, rows):
		var centre_y := cell_radius + float(row) * y_step
		for col in range(-1, cols):
			var centre_x := x_step * (float(col) + 0.5 * float(row % 2)) + cell_radius
			var centre_data := Vector2(centre_x, centre_y)
			if centre_data.x < -x_step or centre_data.y < -y_step:
				continue
			if centre_data.x > viewbox_size.x + x_step or centre_data.y > viewbox_size.y + y_step:
				continue
			_draw_one_hex_outline(ci, centre_data, cell_radius, colour, data_to_local)


static func _draw_one_hex_outline(
	ci: CanvasItem,
	centre_data: Vector2,
	cell_radius: float,
	colour: Color,
	data_to_local: Callable
) -> void:
	var pts: PackedVector2Array = PackedVector2Array()
	for i in range(6):
		var ang := PI / 3.0 * float(i) - PI / 6.0
		var p_data := centre_data + Vector2(cos(ang), sin(ang)) * cell_radius
		pts.append(data_to_local.call(p_data))
	if pts.size() == 6:
		pts.append(pts[0])
		ci.draw_polyline(pts, colour, 1.0, true)
