class_name CountryNode
extends Node2D

signal country_clicked(country_id: String)

var country_id: String = ""
var _display_name: String = ""
var _polygon: PackedVector2Array = PackedVector2Array()
var _poly_node: Polygon2D


func initialise(id: String, packed: PackedVector2Array, display_name: String) -> void:
	country_id = id
	_polygon = packed
	_poly_node = Polygon2D.new()
	_poly_node.polygon = packed
	# GDD §9.5 — untouched state fill colour; hex matches WorldMap.gd `COLOR_UNTOUCHED_FILL`
	_poly_node.color = Color("#1A2030")
	add_child(_poly_node)
	_display_name = display_name

	# Compute polygon centroid — arithmetic mean of all vertex positions (1920×1080 map space)
	var centroid := Vector2.ZERO
	for pt: Vector2 in packed:
		centroid += pt
	if packed.size() > 0:
		centroid /= float(packed.size())

	# GDD §9.5 — Stage 1 primary text colour
	const COLOR_LABEL := Color("#8FBAAA")
	# GDD §9.5 / Phase 14.8 — font size 11px; font resource wired in Phase 14.8
	const LABEL_FONT_SIZE := 11

	var label := Label.new()
	label.name = "NameLabel"
	label.text = display_name
	label.add_theme_color_override("font_color", COLOR_LABEL)
	label.add_theme_font_size_override("font_size", LABEL_FONT_SIZE)
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	# Size the label generously so text is not clipped; pivot at centre so position = centroid
	label.custom_minimum_size = Vector2(120.0, 24.0)
	label.size = Vector2(120.0, 24.0)
	label.pivot_offset = label.size * 0.5
	label.position = centroid - label.pivot_offset
	# TODO Phase 14.8 — wire Inter-Regular.ttf once font assets are imported
	add_child(label)

	set_process_unhandled_input(true)


func _unhandled_input(event: InputEvent) -> void:
	if event is not InputEventMouseButton:
		return
	var mb := event as InputEventMouseButton
	if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
		return
	var local_pos := to_local(get_global_mouse_position())
	if Geometry2D.is_point_in_polygon(local_pos, _polygon):
		country_clicked.emit(country_id)
		get_viewport().set_input_as_handled()
