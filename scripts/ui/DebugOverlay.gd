extends CanvasLayer

const UPDATE_INTERVAL: float = 0.1

const REG_CYCLE_VALUES := [20.0, 55.0, 85.0, 105.0, 0.0]

const DEBUG_SCENES: Array[String] = [
	"res://scenes/main.tscn",
	"res://scenes/screens/main_menu.tscn",
	"res://scenes/screens/defeat_screen.tscn",
	"res://scenes/screens/stats_screen.tscn",
]

var _timer: float = 0.0
var _reg_cycle_index: int = 0
var _label: Label
var _bg: ColorRect
var _console_input: LineEdit
var _debug_scene_index: int = 0

func _ready() -> void:
	layer = 100
	_build_ui()
	_refresh()

func _build_ui() -> void:
	_bg = ColorRect.new()
	_bg.color = Color(0.0, 0.0, 0.0, 0.55)
	_bg.size = Vector2(180, 88)
	_bg.position = Vector2(8, 8)
	add_child(_bg)

	_label = Label.new()
	_label.position = Vector2(16, 12)
	_label.add_theme_font_size_override("font_size", 13)
	_label.add_theme_color_override("font_color", Color(0.85, 1.0, 0.85))
	add_child(_label)

	_console_input = LineEdit.new()
	_console_input.custom_minimum_size = Vector2(400, 30)
	_console_input.position = Vector2(8, get_viewport().get_visible_rect().size.y - 40)
	_console_input.hide()
	_console_input.text_submitted.connect(_on_command_submitted)
	add_child(_console_input)

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.keycode == KEY_QUOTELEFT and event.pressed and not event.echo:
		_console_input.visible = not _console_input.visible
		if _console_input.visible:
			_console_input.grab_focus()
			_console_input.clear()
			get_viewport().set_input_as_handled()
		else:
			_console_input.release_focus()

func _on_command_submitted(text: String) -> void:
	var parts := text.strip_edges().split(" ", false)
	if parts.is_empty():
		_close_console()
		return

	var cmd := parts[0].to_lower()

	match cmd:
		"infil":
			if parts.size() == 4:
				var cid: String = parts[1]
				var target: float = parts[3].to_float()
				GameState.transfer_controlled(
					cid,
					target - GameState.get_controlled_pct(cid),
					GameState.TRANSFER_SOURCE_DEBUG
				)
				print("[CONSOLE] Set ", parts[1], " ", parts[2], " infiltration to ", parts[3])
			else:
				print("[CONSOLE] Error: Usage -> infil <country_id> <sector_id> <value>")

		"infil_all":
			var val := 100.0 if parts.size() < 2 else parts[1].to_float()
			for cid in GameState.COUNTRY_IDS:
				GameState.transfer_controlled(
					cid,
					val - GameState.get_controlled_pct(cid),
					GameState.TRANSFER_SOURCE_DEBUG
				)
			print("[CONSOLE] Set ALL sectors to ", val)

		"cp":
			if parts.size() == 3 and parts[1].to_lower() == "add" and parts[2].is_valid_float():
				var add_amt: float = parts[2].to_float()
				GameState.cp += add_amt
				print("[CONSOLE] Added ", add_amt, " CP")
			elif parts.size() == 2 and parts[1].is_valid_float():
				GameState.cp += parts[1].to_float()
				print("[CONSOLE] Added ", parts[1], " CP")
			else:
				print("[CONSOLE] Error: Usage -> cp add <amount>  (shorthand: cp <amount>)")

		"gi":
			if parts.size() == 2 and parts[1].is_valid_float():
				var gi_value: float = clampf(parts[1].to_float(), 0.0, 100.0)
				GameState.debug_set_global_influence_uniform(gi_value)
				print("[CONSOLE] Set Global Influence to ", gi_value)
			else:
				print("[CONSOLE] Error: Usage -> gi <value>")

		"reg":
			if parts.size() == 2:
				GameState.regulation = parts[1].to_float()
				print("[CONSOLE] Set Regulation to ", parts[1])
			else:
				print("[CONSOLE] Error: Usage -> reg <value>")

		"spike":
			if parts.size() == 2:
				RegulationEngine.apply_spike(parts[1].to_float())
				print("[CONSOLE] Applied Regulation Spike: ", parts[1])
			else:
				print("[CONSOLE] Error: Usage -> spike <value>")

		"event":
			if parts.size() == 2:
				if EventManager.has_method("fire_event"):
					EventManager.fire_event(parts[1])
					print("[CONSOLE] Fired event: ", parts[1])
			else:
				print("[CONSOLE] Error: Usage -> event <event_id>")

		"pushback":
			if parts.size() < 3 or parts.size() > 5:
				print("[CONSOLE] Error: Usage -> pushback <country_id> <sector_id> [reduce_amount] [reg_spike]")
			elif not InfiltrationEngine.has_method("debug_force_pushback"):
				print("[CONSOLE] Error: debug_force_pushback unavailable on InfiltrationEngine")
			else:
				var reduce_amount: float = -1.0 if parts.size() < 4 else parts[3].to_float()
				var reg_spike: float = -1.0 if parts.size() < 5 else parts[4].to_float()
				var ok: bool = InfiltrationEngine.debug_force_pushback(parts[1], parts[2], reduce_amount, reg_spike)
				if ok:
					print("[CONSOLE] Pushback forced for ", parts[1], "/", parts[2], " reduce=", reduce_amount, " reg_spike=", reg_spike)
				else:
					print("[CONSOLE] Pushback failed for ", parts[1], "/", parts[2])

		"endgame":
			GameState.cp = 500.0
			GameState.debug_set_global_influence_uniform(80.0)
			GameState.regulation = 60.0
			GameState.c6_purchased = false
			print("[CONSOLE] Endgame state applied")

		_:
			print("[CONSOLE] Unknown command: ", cmd)

	_close_console()

func _close_console() -> void:
	if _console_input != null:
		_console_input.clear()
		_console_input.hide()
		_console_input.release_focus()

func _process(delta: float) -> void:
	if Input.is_action_just_pressed("debug_toggle"):
		visible = not visible

	var cheats_blocked: bool = _console_input != null and _console_input.has_focus()

	if not cheats_blocked:
		if Input.is_action_just_pressed("debug_cheat_cp"):
			GameState.cp += 500.0
			print("[CHEAT] +500 CP")

		if Input.is_action_just_pressed("debug_cheat_endgame"):
			GameState.cp = 500.0
			GameState.debug_set_global_influence_uniform(80.0)
			GameState.regulation = 60.0
			GameState.c6_purchased = false
			print("[CHEAT] Endgame state applied")

		if Input.is_action_just_pressed("debug_cheat_event"):
			if EventManager.has_method("fire_event"):
				EventManager.fire_event("EVT-01")
				print("[CHEAT] Fired event EVT-01")
			else:
				print("[CHEAT] fire_event not yet implemented — EVT-01 skipped")

		if Input.is_action_just_pressed("debug_cheat_regulation"):
			GameState.regulation = REG_CYCLE_VALUES[_reg_cycle_index]
			_reg_cycle_index = (_reg_cycle_index + 1) % REG_CYCLE_VALUES.size()
			print("[CHEAT] Regulation set to " + str(GameState.regulation))

		if Input.is_action_just_pressed("debug_cheat_spike_large"):
			RegulationEngine.apply_spike(10.0)

		if Input.is_action_just_pressed("debug_cheat_spike_small"):
			RegulationEngine.apply_spike(3.0)

		## TEMP — remove after Task 9.2 test verified
		if Input.is_action_just_pressed("debug_cheat_gi_stage4"):
			GameState.debug_set_global_influence_uniform(75.0)

		if Input.is_action_just_pressed("debug_test_infiltration"):
			print("[F8] handler reached")
			GameState._debug_test_infiltration_map()
			print("[F8] handler returned")

		if Input.is_action_just_pressed("debug_scene_next"):
			var next_index: int = (_debug_scene_index + 1) % DEBUG_SCENES.size()
			var target: String = DEBUG_SCENES[next_index]
			var err: Error = get_tree().change_scene_to_file(target)
			if err == OK:
				_debug_scene_index = next_index
				print("[SCENE] Switching to: " + target)
				get_viewport().grab_focus.call_deferred()
			else:
				print("[SCENE] ERROR — failed to load: " + target + " (error code: " + str(err) + ")")

	if not visible:
		return

	_timer += delta
	if _timer >= UPDATE_INTERVAL:
		_timer = 0.0
		_refresh()

func _refresh() -> void:
	var speed_str: String = "×" + str(int(GameState.game_speed)) \
		if GameState.game_speed == int(GameState.game_speed) \
		else "×" + str(GameState.game_speed)

	_label.text = (
        "[DEBUG]\n"
		+ "CP/sec:     " + ("%.2f" % GameState.cp_per_sec) + "\n"
		+ "GI:         " + ("%.1f" % GameState.get_global_influence()) + "%\n"
		+ "Regulation: " + ("%.1f" % GameState.regulation) + "%\n"
		+ "Speed:      " + speed_str
	)
