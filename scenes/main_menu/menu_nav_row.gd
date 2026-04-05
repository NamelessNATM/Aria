extends MarginContainer

const COLOR_ACCENT = Color(0.0, 1.334, 1.066)

signal row_activated(action: StringName)
signal pointer_entered_row

const COLOUR_WHITE := Color(1.85, 1.9, 1.95, 1.0)
const COLOUR_DIM_RESTORE := Color(0.608, 0.631, 0.686, 1.0) # #9CA3AF

@export var row_action: StringName = &""

@onready var _chevron: Label = $RowHBox/ChevronLabel
@onready var _text_label: Label = $RowHBox/TextLabel

var _interactive: bool = true
var _base_text_colour: Color = COLOUR_WHITE


func _ready() -> void:
	focus_mode = Control.FOCUS_NONE
	add_theme_constant_override("margin_left", 0)
	mouse_entered.connect(_on_mouse_entered)
	gui_input.connect(_on_gui_input)
	_chevron.modulate.a = 0.0
	_chevron.add_theme_color_override("font_color", COLOR_ACCENT)
	if row_action == &"restore":
		apply_restore_palette(false)


func set_row_text(label: String) -> void:
	_text_label.text = label


func is_interactive() -> bool:
	return _interactive


func set_nav_selected(selected: bool) -> void:
	if selected:
		_text_label.add_theme_color_override("font_color", COLOR_ACCENT)
		add_theme_constant_override("margin_left", 10)
		_chevron.modulate.a = 1.0
	else:
		_text_label.add_theme_color_override("font_color", _base_text_colour)
		add_theme_constant_override("margin_left", 0)
		_chevron.modulate.a = 0.0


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
	pointer_entered_row.emit()


func _on_gui_input(event: InputEvent) -> void:
	if not _interactive:
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
			row_activated.emit(row_action)
