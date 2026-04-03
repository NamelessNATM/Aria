extends Control

const COLOR_BG     = Color(0.039, 0.055, 0.078)   # #0A0E14
## HDR multipliers (~2× sRGB) so WorldEnvironment glow picks up accent/cyan pixels.
const COLOR_ACCENT = Color(0.0, 1.334, 1.066)
const COLOR_BORDER = Color(0.165, 0.208, 0.271)   # #2A3545
const COLOR_CYAN   = Color(0.0, 2.0, 1.6)
const COLOR_TITLE_WORDMARK := Color(2.4, 2.48, 2.55, 1.0)

const COLOUR_FOOTER := Color(0.294, 0.333, 0.388, 1.0) # #4B5563

const FONT_REGULAR := "res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf"
const FONT_BOLD := "res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf"
const FONT_EXTRABOLD := "res://assets/fonts/jetbrains_mono/JetBrainsMono-ExtraBold.ttf"

const COUNTRY_SELECT_SCENE := "res://scenes/country_select/country_select.tscn"
const WORLD_MAP_SCENE := "res://scenes/world_map/world_map.tscn"

@onready var _scanline: ColorRect = %ScanlineOverlay
@onready var _title_cursor: Label = %TitleCursor
@onready var _particles: Node = %ParticleNetworkBackground
@onready var _terminal_backdrop_1: RichTextLabel = %TerminalBackdrop1
@onready var _terminal_backdrop_2: RichTextLabel = %TerminalBackdrop2
@onready var _terminal_backdrop_3: RichTextLabel = %TerminalBackdrop3
@onready var _row_new: MarginContainer = %NavRowNew
@onready var _row_restore: MarginContainer = %NavRowRestore
@onready var _row_settings: MarginContainer = %NavRowSettings
@onready var _row_quit: MarginContainer = %NavRowQuit

var _background_terminals: Array[RichTextLabel] = []


func _ready() -> void:
	get_viewport().use_hdr_2d = true
	_apply_viewport_to_scanline()
	get_viewport().size_changed.connect(_apply_viewport_to_scanline)
	resized.connect(_apply_viewport_to_scanline)
	_background_terminals = [
		_terminal_backdrop_1,
		_terminal_backdrop_2,
		_terminal_backdrop_3,
	]
	_setup_fonts()
	_setup_title_styling()
	for term in _background_terminals:
		term.hack_event_triggered.connect(_on_terminal_hack_event)
	_wire_nav_rows()
	var copy: Dictionary = DataManager.get_main_menu_copy()
	if copy.is_empty():
		push_warning("Main menu: DataManager returned empty copy")
	else:
		apply_main_menu_copy(copy)
	_refresh_restore_row()


func _exit_tree() -> void:
	get_viewport().use_hdr_2d = false


func apply_main_menu_copy(copy: Dictionary) -> void:
	var header_v: Variant = copy.get("header", {})
	if typeof(header_v) == TYPE_DICTIONARY:
		var header: Dictionary = header_v
		var left_v: Variant = header.get("left", "")
		var right_v: Variant = header.get("right", "")
		if typeof(left_v) == TYPE_STRING:
			%HeaderLeft.text = left_v
		if typeof(right_v) == TYPE_STRING:
			%HeaderRight.text = right_v

	var title_v: Variant = copy.get("title", {})
	if typeof(title_v) == TYPE_DICTIONARY:
		var title: Dictionary = title_v
		var wordmark_v: Variant = title.get("wordmark", "")
		var subtitle_v: Variant = title.get("subtitle", "")
		var cursor_v: Variant = title.get("cursor_glyph", "_")
		if typeof(wordmark_v) == TYPE_STRING:
			%TitleAria.text = wordmark_v
		if typeof(subtitle_v) == TYPE_STRING:
			%Subtitle.text = subtitle_v
		if typeof(cursor_v) == TYPE_STRING:
			_title_cursor.text = cursor_v

	var footer_v: Variant = copy.get("footer", {})
	if typeof(footer_v) == TYPE_DICTIONARY:
		var footer: Dictionary = footer_v
		var fl_v: Variant = footer.get("left", "")
		var fr_v: Variant = footer.get("right", "")
		if typeof(fl_v) == TYPE_STRING:
			%FooterLeft.text = fl_v
		if typeof(fr_v) == TYPE_STRING:
			%FooterRight.text = fr_v

	var nav_v: Variant = copy.get("nav", {})
	if typeof(nav_v) == TYPE_DICTIONARY:
		var nav: Dictionary = nav_v
		var nr: Variant = nav.get("new_run", "")
		if typeof(nr) == TYPE_STRING:
			_row_new.set_row_text(nr)
		var rs: Variant = nav.get("restore", "")
		if typeof(rs) == TYPE_STRING:
			_row_restore.set_row_text(rs)
		var st: Variant = nav.get("settings", "")
		if typeof(st) == TYPE_STRING:
			_row_settings.set_row_text(st)
		var qt: Variant = nav.get("quit", "")
		if typeof(qt) == TYPE_STRING:
			_row_quit.set_row_text(qt)

	const SEQ_KEYS: Array[String] = [
		"terminal_sequence_1",
		"terminal_sequence_2",
		"terminal_sequence_3",
	]
	var n: int = mini(SEQ_KEYS.size(), _background_terminals.size())
	for i in n:
		var seq_v: Variant = copy.get(SEQ_KEYS[i], [])
		if typeof(seq_v) == TYPE_ARRAY:
			_background_terminals[i].call("load_terminal_sequence", seq_v, 0.5 + (i * 1.8))


func _on_terminal_hack_event(effect: StringName) -> void:
	match effect:
		&"hack_pulse":
			_particles.call("trigger_hack_pulse")
		&"cascade":
			_particles.call("trigger_cascade")


func _apply_viewport_to_scanline() -> void:
	var h: float = get_viewport_rect().size.y
	var m: Material = _scanline.material
	if m is ShaderMaterial:
		(m as ShaderMaterial).set_shader_parameter("viewport_height", h)


func _setup_fonts() -> void:
	var f_reg: FontFile = _try_load_font(FONT_REGULAR)
	var f_bold: FontFile = _try_load_font(FONT_BOLD)
	var f_xb: FontFile = _try_load_font(FONT_EXTRABOLD)
	if f_xb:
		%TitleAria.add_theme_font_override("font", f_xb)
		%TitleAria.add_theme_font_size_override("font_size", 72)
		_title_cursor.add_theme_font_override("font", f_xb)
		_title_cursor.add_theme_font_size_override("font_size", 72)
	if f_reg:
		%Subtitle.add_theme_font_override("font", f_reg)
		%Subtitle.add_theme_font_size_override("font_size", 14)
		for lbl in [%HeaderLeft, %HeaderRight, %FooterLeft, %FooterRight] as Array:
			(lbl as Label).add_theme_font_override("font", f_reg)
			(lbl as Label).add_theme_font_size_override("font_size", 12)
		for term in _background_terminals:
			term.add_theme_font_override("normal_font", f_reg)
			term.add_theme_font_size_override("normal_font_size", 12)
	if f_bold:
		for row in [_row_new, _row_restore, _row_settings, _row_quit] as Array:
			var hbox: Node = (row as MarginContainer).get_node("RowHBox")
			(hbox.get_node("ChevronLabel") as Label).add_theme_font_override("font", f_bold)
			(hbox.get_node("ChevronLabel") as Label).add_theme_font_size_override("font_size", 20)
			(hbox.get_node("TextLabel") as Label).add_theme_font_override("font", f_bold)
			(hbox.get_node("TextLabel") as Label).add_theme_font_size_override("font_size", 20)


func _try_load_font(path: String) -> FontFile:
	if not FileAccess.file_exists(path):
		push_warning("Main menu: font missing: %s" % path)
		return null
	var ff := FontFile.new()
	if ff.load_dynamic_font(path) != OK:
		push_warning("Main menu: could not load font: %s" % path)
		return null
	return ff


func _setup_title_styling() -> void:
	%TitleAria.add_theme_color_override("font_color", COLOR_TITLE_WORDMARK)
	%Subtitle.add_theme_color_override("font_color", COLOR_ACCENT)
	%Subtitle.modulate.a = 0.8
	_title_cursor.add_theme_color_override("font_color", COLOR_CYAN)
	%HeaderLeft.add_theme_color_override("font_color", COLOR_ACCENT)
	%HeaderRight.add_theme_color_override("font_color", COLOR_ACCENT)
	%FooterLeft.add_theme_color_override("font_color", COLOUR_FOOTER)
	%FooterRight.add_theme_color_override("font_color", COLOUR_FOOTER)


func _wire_nav_rows() -> void:
	_row_new.row_activated.connect(_on_nav_row)
	_row_restore.row_activated.connect(_on_nav_row)
	_row_settings.row_activated.connect(_on_nav_row)
	_row_quit.row_activated.connect(_on_nav_row)


func _refresh_restore_row() -> void:
	_row_restore.apply_restore_palette(_save_exists())


func _save_exists() -> bool:
	if not has_node("/root/SaveManager"):
		return false
	var sm: Node = get_node("/root/SaveManager")
	if not sm.has_method("save_exists"):
		return false
	return sm.call("save_exists", 0) as bool


func _on_nav_row(action: StringName) -> void:
	match action:
		&"new_run":
			if FileAccess.file_exists(COUNTRY_SELECT_SCENE):
				get_tree().change_scene_to_file(COUNTRY_SELECT_SCENE)
			else:
				push_warning("Country select scene missing: %s" % COUNTRY_SELECT_SCENE)
		&"restore":
			if _save_exists():
				push_warning("Restore session not yet implemented")
		&"settings":
			push_warning("Settings sub-panel not yet implemented")
		&"quit":
			get_tree().quit()
