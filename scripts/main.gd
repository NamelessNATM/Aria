extends Node
class_name Main

func _ready() -> void:
	get_tree().change_scene_to_file.call_deferred("res://scenes/map/world_map.tscn")
	print("[Main] _ready() called — boot handoff deferred to world_map.tscn")
