extends Node

var current_theme: Dictionary = {}
var target_theme: Dictionary = {}
var lerp_progress: float = 0.0

func update_stage(new_stage: int) -> void:
	pass

func tick(delta: float) -> void:
	pass

func get_current_colour(key: String) -> Color:
	return Color.BLACK

func get_current_font(key: String) -> Font:
	return null
