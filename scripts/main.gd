extends Node
class_name Main

func _ready() -> void:
	get_tree().change_scene_to_file.call_deferred("res://scenes/screens/main_menu.tscn")
	print("[Main] boot → main_menu.tscn")
