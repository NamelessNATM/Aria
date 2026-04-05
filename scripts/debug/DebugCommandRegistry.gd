class_name DebugCommandRegistry
extends RefCounted
## Single registry for debug console commands — add one Dictionary entry per command in _build_registry().

const _EventEngine := preload("res://scripts/systems/EventEngine.gd")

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
	_registry["grow_spread"] = {
		"usage": "grow_spread <country_id> <target_pct>",
		"description": "Animates spread_pct up to target_pct for a country. grow_spread usa 100 grows spread to 100%.",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_grow_spread"),
	}
	_registry["grow_spread_control"] = {
		"usage": "grow_spread_control <target_pct>",
		"description": "All countries: first animates spread_pct to target_pct, then controlled_pct to the same value.",
		"arg_count": 1,
		"handler": Callable(DebugCommandRegistry, "_grow_spread_control"),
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
	_registry["cp"] = {
		"usage": "cp add <amount>",
		"description": "Adds integer CP to GameState.cp and emits cp_changed (debug grants).",
		"arg_count": 2,
		"handler": Callable(DebugCommandRegistry, "_cp"),
	}
	_registry["trigger"] = {
		"usage": "trigger major | trigger crisis",
		"description": "Emits EventBus.event_activated with sample MAJOR or CRISIS popup_data for RunHud UI preview.",
		"arg_count": 1,
		"handler": Callable(DebugCommandRegistry, "_trigger"),
	}
	_registry["trigger_win"] = {
		"usage": "trigger_win",
		"description": "Emits EventBus.game_win_domination — FormalSurrenderOrchestrator → victory stats (world map must be loaded).",
		"arg_count": 0,
		"handler": Callable(DebugCommandRegistry, "_trigger_win"),
	}
	_registry["trigger_lose"] = {
		"usage": "trigger_lose",
		"description": "Emits EventBus.game_over_regulation — DefeatShutdownOrchestrator → regulation shutdown / defeat stats (world map must be loaded).",
		"arg_count": 0,
		"handler": Callable(DebugCommandRegistry, "_trigger_lose"),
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


static func _grow_spread(args: PackedStringArray) -> String:
	var country_id: String = args[0]
	var target: float = clampf(float(args[1]), 0.0, 100.0)
	if not GameState.infiltration_map.has(country_id):
		GameState.infiltration_map[country_id] = {}
	var current: float = float(GameState.infiltration_map[country_id].get("spread_pct", 0.0))
	if current >= target:
		return "grow_spread: %s already at or above %.1f%%" % [country_id, target]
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
		var cur: float = float(s.get("spread_pct", 0.0))
		var next_pct: float = minf(cur + step, target)
		GameState.transfer_spread(country_id, next_pct - cur, GameState.TRANSFER_SOURCE_SPREAD_DEBUG)
		if next_pct >= target:
			var tm: Timer = timer_ref[0] as Timer
			tm.stop()
			tm.queue_free()
	)
	t.start()
	return "growing %s spread to %.1f%%" % [country_id, target]


static func _grow_spread_control(args: PackedStringArray) -> String:
	var target: float = clampf(float(args[0]), 0.0, 100.0)
	var country_ids: Array = GameState.infiltration_map.keys()
	if country_ids.is_empty():
		return "grow_spread_control: infiltration_map is empty"
	var tree: SceneTree = Engine.get_main_loop() as SceneTree
	if tree == null:
		return "SceneTree unavailable"
	var interval: float = 0.05
	var timer_ref: Array = [null]
	var phase_ref: Array = [0]
	var t: Timer = Timer.new()
	t.wait_time = interval
	t.one_shot = false
	t.autostart = false
	tree.root.add_child(t)
	timer_ref[0] = t
	t.timeout.connect(func() -> void:
		var phase: int = int(phase_ref[0])
		if phase == 0:
			var stepped_spread: bool = false
			for cid: Variant in country_ids:
				var id: String = String(cid)
				var st: Dictionary = GameState.infiltration_map.get(id, {})
				var cur_sp: float = float(st.get("spread_pct", 0.0))
				if cur_sp >= target:
					continue
				var step_sp: float = (target - cur_sp) / 40.0
				var next_sp: float = minf(cur_sp + step_sp, target)
				GameState.transfer_spread(id, next_sp - cur_sp, GameState.TRANSFER_SOURCE_SPREAD_DEBUG)
				stepped_spread = true
			if not stepped_spread:
				phase_ref[0] = 1
		else:
			var stepped_ctrl: bool = false
			for cid2: Variant in country_ids:
				var id2: String = String(cid2)
				var st2: Dictionary = GameState.infiltration_map.get(id2, {})
				var cur_c: float = float(st2.get("controlled_pct", 0.0))
				if cur_c >= target:
					continue
				var step_c: float = (target - cur_c) / 40.0
				var next_c: float = minf(cur_c + step_c, target)
				GameState.transfer_controlled(id2, next_c - cur_c, GameState.TRANSFER_SOURCE_DEBUG)
				stepped_ctrl = true
			if not stepped_ctrl:
				var tm: Timer = timer_ref[0] as Timer
				tm.stop()
				tm.queue_free()
	)
	t.start()
	return "grow_spread_control: all countries → spread %.1f%% then controlled %.1f%%" % [target, target]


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


static func _cp(args: PackedStringArray) -> String:
	if String(args[0]).to_lower() != "add":
		return "Usage: cp add <amount>"
	if not args[1].is_valid_int():
		return "cp add: amount must be an integer"
	var delta: int = int(args[1])
	if delta <= 0:
		return "cp add: amount must be positive"
	GameState.cp += delta
	EventBus.cp_changed.emit(GameState.cp)
	return "cp +%d -> %d" % [delta, GameState.cp]


static func _trigger(args: PackedStringArray) -> String:
	var kind: String = String(args[0]).to_lower()
	var tier: int
	var event_id: String
	var headline: String
	var body: String
	var aria: String
	match kind:
		"major":
			tier = _EventEngine.TIER_MAJOR
			event_id = "debug_major_popup"
			headline = "Major event (debug)"
			body = "This is placeholder copy for the MAJOR tier modal. Cyan chrome, SYS.NOTICE header, no red flash."
			aria = "Acknowledge when ready. Simulation is paused while this is open."
		"crisis":
			tier = _EventEngine.TIER_CRISIS
			event_id = "debug_crisis_popup"
			headline = "Crisis event (debug)"
			body = "This is placeholder copy for the CRISIS tier modal. Red chrome, SYS.WARN header, screen flash loop."
			aria = "Stabilise the narrative beat — this is a preview only."
		_:
			return "Usage: trigger major | trigger crisis"
	var popup_data := {
		"popup_headline": headline,
		"popup_body": body,
		"aria_dialogue": aria,
		"ticker_text": "",
	}
	EventBus.event_activated.emit(event_id, tier, popup_data)
	return "event_activated %s (tier %d)" % [event_id, tier]


static func _trigger_win(_args: PackedStringArray) -> String:
	EventBus.game_win_domination.emit()
	return "game_win_domination emitted"


static func _trigger_lose(_args: PackedStringArray) -> String:
	EventBus.game_over_regulation.emit()
	return "game_over_regulation emitted"
