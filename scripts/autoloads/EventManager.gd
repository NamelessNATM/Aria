extends Node

var event_cooldowns: Dictionary = {}
var event_fire_counts: Dictionary = {}
var event_queue: Array = []

func tick(delta: float) -> void:
	pass

func fire_event(id: String) -> void:
	pass

func get_next_random_event() -> String:
	return ""
