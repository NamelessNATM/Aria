extends MarginContainer

const COLOR_ACCENT = Color(0.0, 1.334, 1.066)

signal row_activated(action: StringName)

const COLOUR_WHITE := Color(1.85, 1.9, 1.95, 1.0)
const COLOUR_DIM_RESTORE := Color(0.608, 0.631, 0.686, 1.0) # #9CA3AF

@export var row_action: StringName = &""

@onready var _chevron: Label = $RowHBox/ChevronLabel
@onready var _text_label: Label = $RowHBox/TextLabel

var _hover_tween: Tween
var _interactive: bool = true
var _base_text_colour: Color = COLOUR_WHITE


func _ready() -> void:
	focus_mode = Control.FOCUS_NONE
	add_theme_constant_override("margin_left", 0)
	mouse_entered.connect(_on_mouse_entered)
	mouse_exited.connect(_on_mouse_exited)
	gui_input.connect(_on_gui_input)
	_chevron.modulate.a = 0.0
	_chevron.add_theme_color_override("font_color", COLOR_ACCENT)
	if row_action == &"restore":
		apply_restore_palette(false)


func set_row_text(label: String) -> void:
	_text_label.text = label


func apply_restore_palette(interactive: bool) -> void:
	if row_action != &"restore":
		return
	_interactive = interactive
	if interactive:
		_base_text_colour = COLOUR_WHITE
		_text_label.add_theme_color_override("font_color", COLOUR_WHITE)
		mouse_filter = Control.MOUSE_FILTER_STOP
	else:
		_base_text_colour = COLOUR_DIM_RESTORE
		_text_label.add_theme_color_override("font_color", COLOUR_DIM_RESTORE)
		mouse_filter = Control.MOUSE_FILTER_IGNORE


func _on_mouse_entered() -> void:
	if not _interactive:
		return
	_kill_hover_tween()
	_hover_tween = create_tween()
	_hover_tween.set_parallel(true)
	_hover_tween.set_ease(Tween.EASE_IN_OUT)
	_hover_tween.set_trans(Tween.TRANS_QUAD)
	_hover_tween.tween_method(_set_text_colour, _base_text_colour, COLOR_ACCENT, 0.2)
	_hover_tween.tween_method(_set_margin_left, float(get_theme_constant("margin_left")), 10.0, 0.2)
	_hover_tween.tween_property(_chevron, "modulate:a", 1.0, 0.2)


func _on_mouse_exited() -> void:
	if not _interactive:
		return
	_kill_hover_tween()
	_hover_tween = create_tween()
	_hover_tween.set_parallel(true)
	_hover_tween.set_ease(Tween.EASE_IN_OUT)
	_hover_tween.set_trans(Tween.TRANS_QUAD)
	_hover_tween.tween_method(_set_text_colour, _text_label.get_theme_color("font_color"), _base_text_colour, 0.2)
	_hover_tween.tween_method(_set_margin_left, float(get_theme_constant("margin_left")), 0.0, 0.2)
	_hover_tween.tween_property(_chevron, "modulate:a", 0.0, 0.2)


func _set_text_colour(c: Color) -> void:
	_text_label.add_theme_color_override("font_color", c)


func _set_margin_left(v: float) -> void:
	add_theme_constant_override("margin_left", int(round(v)))


func _kill_hover_tween() -> void:
	if _hover_tween != null:
		_hover_tween.kill()
	_hover_tween = null


func _on_gui_input(event: InputEvent) -> void:
	if not _interactive:
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
			row_activated.emit(row_action)
