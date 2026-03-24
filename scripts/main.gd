extends Node
class_name Main

func _ready() -> void:
	get_tree().change_scene_to_file.call_deferred("res://scenes/screens/country_select.tscn")
	# TEMP: smoke-test synergy toast — remove after test passes
	EventBus.synergy_unlocked.emit("debug_id", "Test Synergy")
	print("[Main] boot → country_select.tscn")
