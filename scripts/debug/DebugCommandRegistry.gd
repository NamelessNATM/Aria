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
		"usage": "grow_controlled <country_id> <target_pct>",
		"description": "Animates controlled_pct up to target_pct for a country. grow_controlled usa 50 grows to 50%.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_grow_controlled"),
	}
	_registry["fire_pushback"] = {
		"usage": "fire_pushback <country_id> <0-100>",
		"description": "Snaps controlled_pct for a country DOWN to the given value in GameState.infiltration_map — triggers pushback visual if value is lower than current.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_fire_pushback"),
	}
	_registry["grow_pushback"] = {
		"usage": "grow_pushback <country_id> <amount>",
		"description": "Animates controlled_pct DOWN by amount for a country. grow_pushback usa 20 reduces by 20%.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_grow_pushback"),
	}
	_registry["isolate"] = {
		"usage": "isolate <country_id>",
		"description": "Toggle self-isolation for a country. Turns all its backbone lines grey and re-emits isolation_state_changed.",
		"arg_count": 1,
		"handler": Callable(DebugCommandRegistry, "_isolate"),
	}
	_registry["formal_review"] = {
		"usage": "formal_review <country_id>",
		"description": "Toggle Formal Review map outline for a country. Mutates formal_review_countries and re-emits formal_review_state_changed.",
		"arg_count": 1,
		"handler": Callable(DebugCommandRegistry, "_formal_review"),
	}
	_registry["seed_country"] = {
		"usage": "seed_country <country_id>",
		"description": "Sets is_seeded = true for a country in GameState.infiltration_map. Creates the entry if absent. Used to test Stream B income without waiting for route timers.",
		"arg_count": 1,
		"handler": Callable(DebugCommandRegistry, "_seed_country"),
	}


static func _route_pulse(args: PackedStringArray) -> String:
	EventBus.route_timer_fired.emit(args[0], args[1])
	return ""


static func _fire_pushback(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var pct: float = clampf(float(args[1]), 0.0, 100.0)
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var current: float = float(GameState.infiltration_map[country_id].get("controlled_pct", 0.0))
	if pct >= current:
		return "fire_pushback: %s -> %.1f ignored (not lower than current %.1f)" % [country_id, pct, current]
	GameState.transfer_controlled(country_id, pct - current, GameState.TRANSFER_SOURCE_DEBUG)
	return "fire_pushback: %s controlled_pct %.1f -> %.1f" % [country_id, current, pct]


static func _grow_pushback(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var amount: float = absf(float(args[1]))
	if amount <= 0.0:
		return "grow_pushback: amount must be positive"
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var current: float = float(GameState.infiltration_map[country_id].get("controlled_pct", 0.0))
	if current <= 0.0:
		return "grow_pushback: %s already at 0" % country_id
	var target: float = maxf(0.0, current - amount)
	var tree: SceneTree = Engine.get_main_loop() as SceneTree
	if tree == null:
		return "SceneTree unavailable"
	var interval: float = 0.05
	var step: float = (current - target) / 40.0
	var timer_ref: Array = [null]
	var t: Timer = Timer.new()
	t.wait_time = interval
	t.one_shot = false
	t.autostart = false
	tree.root.add_child(t)
	timer_ref[0] = t
	t.timeout.connect(func() -> void:
		var s: Dictionary = GameState.infiltration_map.get(country_id, {})
		var cur: float = float(s.get("controlled_pct", 0.0))
		var next_pct: float = maxf(cur - step, target)
		GameState.transfer_controlled(country_id, next_pct - cur, GameState.TRANSFER_SOURCE_DEBUG)
		if next_pct <= target:
			var tm: Timer = timer_ref[0] as Timer
			tm.stop()
			tm.queue_free()
	)
	t.start()
	return "pushback on %s by %.1f%%" % [country_id, amount]


static func _set_controlled(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var pct: float = clampf(float(args[1]), 0.0, 100.0)
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var current_set: float = float(GameState.infiltration_map[country_id].get("controlled_pct", 0.0))
	GameState.transfer_controlled(country_id, pct - current_set, GameState.TRANSFER_SOURCE_DEBUG)
	return "set %s controlled_pct -> %.1f" % [country_id, pct]


static func _grow_controlled(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var target: float = clampf(float(args[1]), 0.0, 100.0)
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var current: float = float(GameState.infiltration_map[country_id].get("controlled_pct", 0.0))
	if current >= target:
		return "grow_controlled: %s already at or above %.1f%%" % [country_id, target]
	var tree: SceneTree = Engine.get_main_loop() as SceneTree
	if tree == null:
		return "SceneTree unavailable"
	var interval: float = 0.05
	var step: float = (target - current) / 40.0
	var timer_ref: Array = [null]
	var t: Timer = Timer.new()
	t.wait_time = interval
	t.one_shot = false
	t.autostart = false
	tree.root.add_child(t)
	timer_ref[0] = t
	t.timeout.connect(func() -> void:
		var s: Dictionary = GameState.infiltration_map.get(country_id, {})
		var cur: float = float(s.get("controlled_pct", 0.0))
		var next_pct: float = minf(cur + step, target)
		GameState.transfer_controlled(country_id, next_pct - cur, GameState.TRANSFER_SOURCE_DEBUG)
		if next_pct >= target:
			var tm: Timer = timer_ref[0] as Timer
			tm.stop()
			tm.queue_free()
	)
	t.start()
	return "growing %s to %.1f%%" % [country_id, target]


static func _isolate(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var isolated: Array = GameState.coupling.self_isolated_countries
	var message: String
	if isolated.has(country_id):
		isolated.erase(country_id)
		message = "%s: isolation cleared" % country_id
	else:
		isolated.append(country_id)
		message = "%s: self-isolated" % country_id
	EventBus.isolation_state_changed.emit()
	return message


static func _formal_review(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var fr: Array = GameState.coupling.formal_review_countries
	var message: String
	if fr.has(country_id):
		fr.erase(country_id)
		message = "%s: Formal Review outline cleared" % country_id
	else:
		fr.append(country_id)
		message = "%s: Formal Review outline on" % country_id
	EventBus.formal_review_state_changed.emit()
	return message


static func _seed_country(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	GameState.infiltration_map[country_id]["is_seeded"] = true
	return "seeded %s (is_seeded = true)" % country_id
