extends Node

func _ready() -> void:
	pass

func get_upgrade(id: String) -> Dictionary:
	return {}

func get_event(id: String) -> Dictionary:
	return {}

func get_country(id: String) -> Dictionary:
	return {}

func get_aria_voice(upgrade_id: String, stage: int) -> String:
	return ""

func get_theme(stage: int) -> Dictionary:
	return {}

func get_all_events_of_tier(tier: String) -> Array:
	return []
