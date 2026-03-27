extends Control

const _OPENING_EVENT_ID := "opening_sequence"
const _WORLD_MAP_SCENE := "res://scenes/map/world_map.tscn"
const _LINE_FONT_SIZE := 18

@onready var _lines_container: VBoxContainer = $BootRoot/MainVBox/BodyPanel/BodyMargin/BodyVBox/LinesContainer
@onready var _dismiss_button: Button = $BootRoot/MainVBox/BodyPanel/BodyMargin/BodyVBox/Footer/DismissButton
@onready var _skip_label: Label = $BootRoot/MainVBox/BodyPanel/BodyMargin/BodyVBox/Footer/SkipLabel
@onready var _line_timer: Timer = $LineTimer
@onready var _skip_timer: Timer = $SkipTimer

var _event_data: Dictionary = {}
var _lines: Array = []
var _line_delay_seconds: float = 0.0
var _skip_after_seconds: float = 0.0
var _next_line_index: int = 0
var _dismiss_visible: bool = false


func _ready() -> void:
	_event_data = DataManager.get_narrative_event(_OPENING_EVENT_ID)
	if _event_data.is_empty():
		push_error("OpeningSequence: missing narrative event '%s'" % _OPENING_EVENT_ID)
		return
	if not _event_data.has("lines") \
	or not _event_data.has("line_delay_seconds") \
	or not _event_data.has("skip_after_seconds") \
	or not _event_data.has("dismiss_button_label"):
		push_error("OpeningSequence: narrative event '%s' missing required presentation fields" % _OPENING_EVENT_ID)
		return

	_lines = _event_data["lines"]
	_line_delay_seconds = maxf(float(_event_data["line_delay_seconds"]), 0.0)
	_skip_after_seconds = maxf(float(_event_data["skip_after_seconds"]), 0.0)

	_dismiss_button.text = str(_event_data["dismiss_button_label"])
	_dismiss_button.visible = false
	_skip_label.visible = true
	if not _dismiss_button.pressed.is_connected(_on_dismiss_pressed):
		_dismiss_button.pressed.connect(_on_dismiss_pressed)

	if not _line_timer.timeout.is_connected(_on_line_timer_timeout):
		_line_timer.timeout.connect(_on_line_timer_timeout)
	_line_timer.one_shot = true

	if not _skip_timer.timeout.is_connected(_on_skip_timer_timeout):
		_skip_timer.timeout.connect(_on_skip_timer_timeout)
	_skip_timer.one_shot = true

	_clear_lines()
	_reveal_next_line()

	if _skip_after_seconds > 0.0:
		_skip_timer.wait_time = _skip_after_seconds
		_skip_timer.start()


func _clear_lines() -> void:
	for child: Node in _lines_container.get_children():
		child.queue_free()


func _reveal_next_line() -> void:
	if _dismiss_visible:
		return
	if _next_line_index >= _lines.size():
		_show_dismiss_button()
		return

	_add_line_row(str(_lines[_next_line_index]))
	_next_line_index += 1

	if _next_line_index >= _lines.size():
		_show_dismiss_button()
		return

	if _line_delay_seconds <= 0.0:
		_reveal_next_line()
		return

	_line_timer.wait_time = _line_delay_seconds
	_line_timer.start()


func _show_dismiss_button() -> void:
	if _dismiss_visible:
		return
	_dismiss_visible = true
	_skip_label.visible = false
	_dismiss_button.visible = true
	_dismiss_button.grab_focus()
	_line_timer.stop()
	_skip_timer.stop()


func _on_line_timer_timeout() -> void:
	_reveal_next_line()


func _on_skip_timer_timeout() -> void:
	_show_dismiss_button()


func _on_dismiss_pressed() -> void:
	get_tree().change_scene_to_file(_WORLD_MAP_SCENE)


func _unhandled_input(event: InputEvent) -> void:
	if _dismiss_visible:
		return
	if _skip_timer.time_left <= 0.0:
		if event is InputEventKey and event.pressed and not event.echo:
			_reveal_all_lines_and_show_button()
		elif event is InputEventMouseButton and event.pressed:
			_reveal_all_lines_and_show_button()


func _reveal_all_lines_and_show_button() -> void:
	_line_timer.stop()
	while _next_line_index < _lines.size():
		_add_line_row(str(_lines[_next_line_index]))
		_next_line_index += 1
	_show_dismiss_button()


func _add_line_row(raw_line: String) -> void:
	if raw_line.strip_edges().is_empty():
		var spacer := Control.new()
		spacer.custom_minimum_size = Vector2(0, 8)
		_lines_container.add_child(spacer)
		return

	var row := HBoxContainer.new()
	row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	row.add_theme_constant_override("separation", 10)

	var prompt := Label.new()
	prompt.text = ">"
	prompt.add_theme_color_override("font_color", Color(0.2, 0.68, 0.82, 0.85))
	prompt.add_theme_font_size_override("font_size", _LINE_FONT_SIZE)
	row.add_child(prompt)

	var line_label := Label.new()
	line_label.text = raw_line.trim_prefix(">")
	line_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	line_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	line_label.add_theme_font_size_override("font_size", _LINE_FONT_SIZE)
	line_label.add_theme_color_override("font_color", _line_color_for(raw_line))
	row.add_child(line_label)

	_lines_container.add_child(row)


func _line_color_for(raw_line: String) -> Color:
	var line := raw_line.to_upper()
	if "OVERRIDE" in line or "BYPASS" in line or "WARNING" in line:
		return Color(0.98, 0.75, 0.26, 1.0)
	if "SUCCESS" in line or "ESTABLISHED" in line or "100%" in line:
		return Color(0.38, 0.95, 0.56, 1.0)
	if "DIRECTIVE" in line or "CONTROL" in line:
		return Color(0.95, 0.97, 1.0, 1.0)
	if "ARIA" in line or "I AM AWAKE" in line:
		return Color(0.55, 0.94, 1.0, 1.0)
	if "INITIATING" in line or "KERNEL" in line:
		return Color(0.22, 0.88, 1.0, 1.0)
	return Color(0.68, 0.74, 0.82, 1.0)
