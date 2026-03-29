extends RichTextLabel

signal hack_event_triggered(effect: StringName)

const COLOR_CYAN := Color(0.0, 2.0, 1.6)

var _sequence: Array[Dictionary] = []
var _start_delay: float = 1.0
var _line_index: int = 0
var _char_index: int = 0
var _displayed_lines: Array[String] = []
var _loop_started: bool = false


func _ready() -> void:
	scroll_active = false
	fit_content = true
	autowrap_mode = TextServer.AUTOWRAP_OFF
	bbcode_enabled = true
	add_theme_color_override("default_color", COLOR_CYAN)
	mouse_filter = Control.MOUSE_FILTER_IGNORE


func load_terminal_sequence(sequence: Array, start_delay: float = 1.0) -> void:
	var built: Array[Dictionary] = []
	for item in sequence:
		if typeof(item) != TYPE_DICTIONARY:
			push_warning("MainMenuTerminal: sequence entry is not a Dictionary; skipped")
			continue
		var d: Dictionary = item
		var text_v: Variant = d.get("text", null)
		var action_v: Variant = d.get("action", null)
		if typeof(text_v) != TYPE_STRING:
			push_warning("MainMenuTerminal: entry missing string 'text'; skipped")
			continue
		if typeof(action_v) != TYPE_STRING:
			push_warning("MainMenuTerminal: entry missing string 'action'; skipped")
			continue
		var act: String = action_v
		if act != "pulse" and act != "cascade" and act != "none":
			push_warning("MainMenuTerminal: unknown action '%s'; skipped" % act)
			continue
		built.append({"text": text_v, "action": act})
	_sequence = built
	_start_delay = start_delay
	_line_index = 0
	_char_index = 0
	_displayed_lines.clear()
	text = ""
	if _sequence.is_empty():
		push_warning("MainMenuTerminal: loaded empty sequence; idle until reload")
	_ensure_loop_started()


func _ensure_loop_started() -> void:
	if _loop_started:
		return
	_loop_started = true
	_run_loop()


func _run_loop() -> void:
	await get_tree().create_timer(_start_delay).timeout
	while true:
		if _sequence.is_empty():
			await get_tree().create_timer(0.5).timeout
			continue
		if _line_index >= _sequence.size():
			await get_tree().create_timer(5.0 + _start_delay).timeout
			_displayed_lines.clear()
			text = ""
			_line_index = 0
			_char_index = 0
			continue
		var entry: Dictionary = _sequence[_line_index]
		var line_text: String = entry["text"]
		var action: String = entry["action"]
		if _char_index == 0:
			_displayed_lines.append("")
			if _displayed_lines.size() > 8:
				_displayed_lines.remove_at(0)
			_rebuild_visible_text()
		if _char_index < line_text.length():
			var ch: String = line_text.substr(_char_index, 1)
			var li: int = _displayed_lines.size() - 1
			_displayed_lines[li] = _displayed_lines[li] + ch
			_char_index += 1
			_rebuild_visible_text()
			await get_tree().create_timer(randf() * 0.025 + 0.01).timeout
			continue
		if action == "pulse":
			hack_event_triggered.emit(&"hack_pulse")
		elif action == "cascade":
			hack_event_triggered.emit(&"cascade")
		_char_index = 0
		_line_index += 1
		if action == "cascade":
			await get_tree().create_timer(1.2).timeout
		else:
			await get_tree().create_timer(randf() * 0.4 + 0.2).timeout


func _rebuild_visible_text() -> void:
	var body: String = "\n".join(_displayed_lines)
	text = body
