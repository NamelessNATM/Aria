class_name CountryNode
extends Node2D

signal country_clicked(country_id: String)

var country_id: String = ""
var _polygon: PackedVector2Array = PackedVector2Array()
var _poly_node: Polygon2D


func initialise(id: String, packed: PackedVector2Array) -> void:
	country_id = id
	_polygon = packed
	_poly_node = Polygon2D.new()
	_poly_node.polygon = packed
	# GDD §9.5 — untouched state fill colour; hex matches WorldMap.gd `COLOR_UNTOUCHED_FILL`
	_poly_node.color = Color("#1A2030")
	add_child(_poly_node)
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
