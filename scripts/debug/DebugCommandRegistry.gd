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
	_registry["set_controlled"] = {
		"usage": "set_controlled <country_id> <0-100>",
		"description": "Sets controlled_pct for a country in GameState.infiltration_map for dot lattice testing.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_set_controlled"),
	}
	_registry["grow_controlled"] = {
		"usage": "grow_controlled <country_id> <rate_per_sec>",
		"description": "Increments controlled_pct for a country at rate_per_sec each second until 100%.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_grow_controlled"),
	}


static func _route_pulse(args: PackedStringArray) -> String:
	EventBus.route_timer_fired.emit(args[0], args[1])
	return ""


static func _set_controlled(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var pct: float = clampf(float(args[1]), 0.0, 100.0)
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	GameState.infiltration_map[country_id]["controlled_pct"] = pct
	return "set %s controlled_pct -> %.1f" % [country_id, pct]


static func _grow_controlled(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var rate: float = absf(float(args[1]))
	if rate <= 0.0:
		return "rate_per_sec must be > 0"
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var state: Dictionary = GameState.infiltration_map[country_id]
	if float(state.get("controlled_pct", 0.0)) >= 100.0:
		return "%s is already at 100%%" % country_id
	var tree: SceneTree = Engine.get_main_loop() as SceneTree
	if tree == null:
		return "SceneTree unavailable"
	var interval: float = 0.05
	var steps: int = ceili(100.0 / (rate * interval))
	var step_count: Array = [0]
	var timer_ref: Array = [null]
	var t: Timer = Timer.new()
	t.wait_time = interval
	t.one_shot = false
	t.autostart = false
	tree.root.add_child(t)
	timer_ref[0] = t
	t.timeout.connect(func() -> void:
		step_count[0] += 1
		var s: Dictionary = GameState.infiltration_map.get(country_id, {})
		var cur: float = float(s.get("controlled_pct", 0.0))
		var next_pct: float = minf(cur + rate * interval, 100.0)
		GameState.infiltration_map[country_id]["controlled_pct"] = next_pct
		if next_pct >= 100.0 or step_count[0] >= steps + 10:
			var tm: Timer = timer_ref[0] as Timer
			tm.stop()
			tm.queue_free()
	)
	t.start()
	return "growing %s at %.1f%%/sec" % [country_id, rate]
