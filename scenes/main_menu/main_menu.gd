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

## Picker chrome (aligned with RunHudSystemMenu save/load panel).
const _RESTORE_CYAN := Color(0.0, 1.0, 0.8)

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
@onready var _menu_music: AudioStreamPlayer = %MusicPlayer
@onready var _nav_sfx: AudioStreamPlayer = %NavFocusSfxPlayer

var _nav_rows: Array[MarginContainer] = []
var _nav_index: int = 0

var _background_terminals: Array[RichTextLabel] = []


func _nav_row_is_interactive(row: MarginContainer) -> bool:
	return bool(row.call(&"is_interactive"))


func _nav_row_set_selected(row: MarginContainer, selected: bool) -> void:
	row.call(&"set_nav_selected", selected)

var _font_file_regular: FontFile = null
var _font_file_bold: FontFile = null
var _restore_overlay_root: Control = null
var _restore_slot_rows: Array = []
var _restore_toast_label: Label = null
var _restore_toast_timer: Timer = null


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
		_setup_menu_music_from_copy(copy)
		_setup_nav_focus_sfx_from_copy(copy)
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


func _setup_menu_music_from_copy(copy: Dictionary) -> void:
	var audio_v: Variant = copy.get("audio", {})
	if typeof(audio_v) != TYPE_DICTIONARY:
		return
	var audio: Dictionary = audio_v
	var path_v: Variant = audio.get("music_stream", "")
	if typeof(path_v) != TYPE_STRING:
		return
	var path: String = path_v
	if path.is_empty():
		return
	if not FileAccess.file_exists(path):
		push_warning("Main menu: music file missing: %s" % path)
		return
	var res: Resource = load(path)
	if res == null or not (res is AudioStream):
		push_warning("Main menu: could not load music stream: %s" % path)
		return
	_menu_music.stream = res as AudioStream
	_menu_music.play()


func _setup_nav_focus_sfx_from_copy(copy: Dictionary) -> void:
	var audio_v: Variant = copy.get("audio", {})
	if typeof(audio_v) != TYPE_DICTIONARY:
		return
	var audio: Dictionary = audio_v
	var path_v: Variant = audio.get("nav_focus_sfx", "")
	if typeof(path_v) != TYPE_STRING:
		return
	var path: String = path_v
	if path.is_empty():
		return
	if not FileAccess.file_exists(path):
		push_warning("Main menu: nav focus SFX file missing: %s" % path)
		return
	var res: Resource = load(path)
	if res == null or not (res is AudioStream):
		push_warning("Main menu: could not load nav focus SFX: %s" % path)
		return
	_nav_sfx.stream = res as AudioStream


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
	_font_file_regular = f_reg
	_font_file_bold = f_bold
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
	_nav_rows = [_row_new, _row_restore, _row_settings, _row_quit]
	var i: int = 0
	for row: MarginContainer in _nav_rows:
		row.row_activated.connect(_on_nav_row)
		row.pointer_entered_row.connect(_on_nav_row_pointer_entered.bind(i))
		i += 1


func _first_interactive_nav_index() -> int:
	var n: int = _nav_rows.size()
	for j: int in n:
		if _nav_row_is_interactive(_nav_rows[j]):
			return j
	return 0


func _clamp_nav_index_to_interactive() -> void:
	if _nav_rows.is_empty():
		return
	if _nav_index >= 0 and _nav_index < _nav_rows.size() and _nav_row_is_interactive(_nav_rows[_nav_index]):
		return
	_nav_index = _first_interactive_nav_index()


func _set_nav_index(i: int, play_sfx: bool) -> void:
	if i < 0 or i >= _nav_rows.size():
		return
	if not _nav_row_is_interactive(_nav_rows[i]):
		return
	if i == _nav_index:
		return
	_nav_index = i
	_apply_nav_selection(play_sfx)


func _apply_nav_selection(play_sfx: bool) -> void:
	var n: int = _nav_rows.size()
	for j: int in n:
		_nav_row_set_selected(_nav_rows[j], j == _nav_index)
	if play_sfx and _nav_sfx.stream != null:
		_nav_sfx.play()


func _nav_step(delta: int) -> void:
	var n: int = _nav_rows.size()
	if n == 0:
		return
	var idx: int = (_nav_index + delta + n) % n
	for _t: int in n:
		if _nav_row_is_interactive(_nav_rows[idx]):
			_set_nav_index(idx, true)
			return
		idx = (idx + delta + n) % n


func _on_nav_row_pointer_entered(index: int) -> void:
	_set_nav_index(index, true)


func _refresh_restore_row() -> void:
	_row_restore.apply_restore_palette(_any_save_exists())
	_clamp_nav_index_to_interactive()
	_apply_nav_selection(false)


func _any_save_exists() -> bool:
	for slot: int in SaveManager.SLOT_COUNT:
		if SaveManager.save_exists(slot):
			return true
	return false


func _unhandled_input(event: InputEvent) -> void:
	if _restore_overlay_root != null and _restore_overlay_root.visible:
		if event.is_action_pressed("ui_cancel"):
			_hide_restore_overlay()
			get_viewport().set_input_as_handled()
		return
	if event.is_action_pressed("ui_down"):
		_nav_step(1)
		get_viewport().set_input_as_handled()
	elif event.is_action_pressed("ui_up"):
		_nav_step(-1)
		get_viewport().set_input_as_handled()
	elif event.is_action_pressed("ui_accept"):
		if _nav_rows.is_empty():
			return
		var row: MarginContainer = _nav_rows[_nav_index]
		if _nav_row_is_interactive(row):
			var act: Variant = row.get("row_action")
			if typeof(act) == TYPE_STRING_NAME:
				_on_nav_row(act as StringName)
			get_viewport().set_input_as_handled()


func _on_nav_row(action: StringName) -> void:
	match action:
		&"new_run":
			if FileAccess.file_exists(COUNTRY_SELECT_SCENE):
				get_tree().change_scene_to_file(COUNTRY_SELECT_SCENE)
			else:
				push_warning("Country select scene missing: %s" % COUNTRY_SELECT_SCENE)
		&"restore":
			if _any_save_exists():
				_show_restore_overlay()
		&"settings":
			push_warning("Settings sub-panel not yet implemented")
		&"quit":
			get_tree().quit()


func _restore_slot_heading(slot_index: int) -> String:
	match slot_index:
		0:
			return "QUICKSAVE"
		4:
			return "AUTOSAVE"
		_:
			return "MANUAL %d" % slot_index


func _ensure_restore_overlay() -> void:
	if _restore_overlay_root != null:
		return
	var root := Control.new()
	root.name = "RestoreSessionOverlay"
	root.set_anchors_preset(Control.PRESET_FULL_RECT)
	root.offset_left = 0.0
	root.offset_top = 0.0
	root.offset_right = 0.0
	root.offset_bottom = 0.0
	root.visible = false
	root.z_index = 100
	root.mouse_filter = Control.MOUSE_FILTER_STOP
	add_child(root)
	_restore_overlay_root = root

	var backdrop := ColorRect.new()
	backdrop.set_anchors_preset(Control.PRESET_FULL_RECT)
	backdrop.mouse_filter = Control.MOUSE_FILTER_STOP
	backdrop.color = Color(0.0, 0.0, 0.0, 0.9)
	root.add_child(backdrop)

	var centre := CenterContainer.new()
	centre.set_anchors_preset(Control.PRESET_FULL_RECT)
	centre.mouse_filter = Control.MOUSE_FILTER_IGNORE
	root.add_child(centre)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 24)
	margin.add_theme_constant_override("margin_right", 24)
	margin.add_theme_constant_override("margin_top", 24)
	margin.add_theme_constant_override("margin_bottom", 24)
	margin.custom_minimum_size = Vector2(400, 200)
	centre.add_child(margin)

	var stack := VBoxContainer.new()
	stack.add_theme_constant_override("separation", 0)
	stack.custom_minimum_size.x = 480
	stack.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	margin.add_child(stack)

	var subtitle := Label.new()
	subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	if _font_file_bold:
		subtitle.add_theme_font_override("font", _font_file_bold)
	subtitle.add_theme_font_size_override("font_size", 11)
	subtitle.add_theme_color_override("font_color", _RESTORE_CYAN)
	subtitle.text = "MAIN MENU // RESTORE"
	stack.add_child(subtitle)

	var title := Label.new()
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	if _font_file_bold:
		title.add_theme_font_override("font", _font_file_bold)
	title.add_theme_font_size_override("font_size", 28)
	title.add_theme_color_override("font_color", Color.WHITE)
	title.text = "LOAD SESSION"
	stack.add_child(title)

	var header_rule := HSeparator.new()
	header_rule.add_theme_constant_override("separation", 16)
	stack.add_child(header_rule)

	var slots_box := VBoxContainer.new()
	slots_box.add_theme_constant_override("separation", 12)
	slots_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	stack.add_child(slots_box)

	_restore_slot_rows.clear()
	for slot_index: int in SaveManager.SLOT_COUNT:
		var row: PanelContainer = _make_restore_slot_row(slot_index)
		_restore_slot_rows.append(row)
		slots_box.add_child(row)

	_restore_toast_label = Label.new()
	if _font_file_regular:
		_restore_toast_label.add_theme_font_override("font", _font_file_regular)
	_restore_toast_label.add_theme_font_size_override("font_size", 11)
	_restore_toast_label.add_theme_color_override("font_color", Color(0.9, 0.5, 0.3))
	_restore_toast_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_restore_toast_label.visible = false
	_restore_toast_label.text = ""
	stack.add_child(_restore_toast_label)

	_restore_toast_timer = Timer.new()
	_restore_toast_timer.one_shot = true
	_restore_toast_timer.wait_time = 2.5
	_restore_toast_timer.timeout.connect(func() -> void:
		if is_instance_valid(_restore_toast_label):
			_restore_toast_label.visible = false
	)
	stack.add_child(_restore_toast_timer)

	var back := Button.new()
	back.text = "BACK"
	back.focus_mode = Control.FOCUS_NONE
	var bn := StyleBoxFlat.new()
	bn.bg_color = Color(0, 0, 0, 0.35)
	bn.border_color = Color(0.4, 0.42, 0.45)
	bn.set_border_width_all(1)
	bn.set_content_margin_all(12)
	var bh := bn.duplicate() as StyleBoxFlat
	bh.border_color = Color.WHITE
	back.add_theme_stylebox_override("normal", bn)
	back.add_theme_stylebox_override("hover", bh)
	back.add_theme_stylebox_override("pressed", bh)
	if _font_file_bold:
		back.add_theme_font_override("font", _font_file_bold)
	back.add_theme_font_size_override("font_size", 11)
	back.add_theme_color_override("font_color", Color(0.55, 0.57, 0.62))
	back.add_theme_color_override("font_hover_color", Color.WHITE)
	back.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	back.pressed.connect(_hide_restore_overlay)
	stack.add_child(back)


func _make_restore_slot_row(slot_index: int) -> PanelContainer:
	var panel := PanelContainer.new()
	panel.mouse_filter = Control.MOUSE_FILTER_STOP
	panel.set_meta("slot_index", slot_index)
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0, 0, 0, 0.5)
	sb.border_color = COLOR_BORDER
	sb.set_border_width_all(1)
	sb.set_content_margin_all(16)
	panel.add_theme_stylebox_override("panel", sb)
	var left := VBoxContainer.new()
	left.name = "VBoxContainer"
	left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var slot_l := Label.new()
	if _font_file_regular:
		slot_l.add_theme_font_override("font", _font_file_regular)
	slot_l.add_theme_font_size_override("font_size", 11)
	slot_l.add_theme_color_override("font_color", Color(0.55, 0.57, 0.62))
	slot_l.text = _restore_slot_heading(slot_index).to_upper()
	var status_l := Label.new()
	if _font_file_bold:
		status_l.add_theme_font_override("font", _font_file_bold)
	status_l.add_theme_font_size_override("font_size", 13)
	status_l.add_theme_color_override("font_color", Color(0.45, 0.47, 0.52))
	status_l.name = "StatusLabel"
	status_l.text = "[ EMPTY ]"
	left.add_child(slot_l)
	left.add_child(status_l)
	panel.add_child(left)
	panel.custom_minimum_size.y = 72
	panel.gui_input.connect(func(event: InputEvent) -> void:
		if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and event.pressed:
			_on_restore_slot_pressed(slot_index)
	)
	return panel


func _refresh_restore_slot_rows() -> void:
	for row in _restore_slot_rows:
		if not is_instance_valid(row):
			continue
		var slot_idx: int = row.get_meta("slot_index", -1)
		if slot_idx < 0:
			continue
		var info: Dictionary = SaveManager.get_slot_info(slot_idx)
		var status_l: Label = row.get_node_or_null("VBoxContainer/StatusLabel") as Label
		if status_l == null:
			continue
		if info["exists"]:
			status_l.text = _format_restore_timestamp(float(info["timestamp"]))
			status_l.add_theme_color_override("font_color", Color(0.7, 0.75, 0.8))
		else:
			status_l.text = "[ EMPTY ]"
			status_l.add_theme_color_override("font_color", Color(0.45, 0.47, 0.52))


func _format_restore_timestamp(unix: float) -> String:
	if unix <= 0.0:
		return "[ UNKNOWN ]"
	var dt: Dictionary = Time.get_datetime_dict_from_unix_time(int(unix))
	return "%04d-%02d-%02d  %02d:%02d" % [dt["year"], dt["month"], dt["day"], dt["hour"], dt["minute"]]


func _show_restore_overlay() -> void:
	_ensure_restore_overlay()
	_refresh_restore_slot_rows()
	_restore_overlay_root.visible = true
	_restore_overlay_root.move_to_front()


func _hide_restore_overlay() -> void:
	if _restore_overlay_root != null:
		_restore_overlay_root.visible = false
	if is_instance_valid(_restore_toast_label):
		_restore_toast_label.visible = false


func _show_restore_toast(message: String) -> void:
	if not is_instance_valid(_restore_toast_label) or not is_instance_valid(_restore_toast_timer):
		return
	_restore_toast_label.text = message
	_restore_toast_label.visible = true
	_restore_toast_timer.start()


func _on_restore_slot_pressed(slot_index: int) -> void:
	var info: Dictionary = SaveManager.get_slot_info(slot_index)
	if not info["exists"]:
		_show_restore_toast("%s — SLOT IS EMPTY" % _restore_slot_heading(slot_index).to_upper())
		return
	if SaveManager.load_game(slot_index):
		GameState.request_world_map_preserve_state()
		_hide_restore_overlay()
		if FileAccess.file_exists(WORLD_MAP_SCENE):
			get_tree().change_scene_to_file(WORLD_MAP_SCENE)
		else:
			push_warning("World map scene missing: %s" % WORLD_MAP_SCENE)
