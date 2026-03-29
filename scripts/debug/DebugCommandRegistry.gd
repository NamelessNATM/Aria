class_name DebugCommandRegistry
extends RefCounted
## Single registry for debug console commands — add one Dictionary entry per command in _build_registry().

static var _registry: Dictionary = {}


static func get_registry() -> Dictionary:
	if _registry.is_empty():
		_build_registry()
	return _registry


static func _build_registry() -> void:
	_registry.clear()
	_registry["route_pulse"] = {
		"usage": "route_pulse <source_id> <dest_id>",
		"description": "Emits EventBus.route_timer_fired(source_id, dest_id) for map pulse debugging.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_route_pulse"),
	}


static func _route_pulse(args: PackedStringArray) -> String:
	EventBus.route_timer_fired.emit(args[0], args[1])
	return ""
