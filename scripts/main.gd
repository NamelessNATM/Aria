extends Node
class_name Main

func _ready() -> void:
	get_tree().change_scene_to_file.call_deferred("res://scenes/screens/country_select.tscn")
	print("[Main] boot → country_select.tscn")
