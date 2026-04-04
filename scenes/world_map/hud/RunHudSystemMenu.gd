class_name RunHudSystemMenu
extends Control
## Full-screen pause / system menu (hud_wireframe.html SYS.OP overlay).

signal closed

const CYAN := Color(0.0, 1.0, 0.8)
const ACCENT := Color(0.0, 0.667, 0.533)
const BG := Color(0.039, 0.055, 0.078)
const BORDER := Color(0.165, 0.208, 0.271)
const RED := Color(0.851, 0.290, 0.290)
const TEXT_DIM := Color(0.7, 0.72, 0.76)
const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

const MAIN_SCENE := "res://scenes/main_menu/main_menu.tscn"

enum _View { MAIN, SAVE_LOAD, SETTINGS }
enum _SaveLoadIntent { SAVE, LOAD }

var _saved_game_speed: float = 1.0

var _backdrop: ColorRect
var _subtitle: Label
var _title: Label
var _stack: Control

var _view_main: VBoxContainer
var _view_saveload: VBoxContainer
var _view_settings: VBoxContainer

var _current_view: _View = _View.MAIN
var _save_load_intent: _SaveLoadIntent = _SaveLoadIntent.SAVE

var _music_slider: HSlider
var _music_pct_lbl: Label
var _sfx_slider: HSlider
var _sfx_pct_lbl: Label
var _btn_fullscreen: Button
var _btn_borderless: Button
var _resolution_option: OptionButton
var _resolution_choices: Array[Vector2i] = []

var _quit_dialog: ConfirmationDialog

var _slot_rows: Array = []
var _toast_timer: Timer = null
var _toast_label: Label = null


func _ready() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)
	offset_left = 0.0
	offset_top = 0.0
	offset_right = 0.0
	offset_bottom = 0.0
	z_index = 120
	visible = false
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_ui()


func is_open() -> bool:
	return visible


func open_menu() -> void:
	if visible:
		return
	_saved_game_speed = GameState.game_speed
	GameState.game_speed = 0.0
	_current_view = _View.MAIN
	_refresh_settings_controls_from_settings()
	_sync_views()
	visible = true
	mouse_filter = Control.MOUSE_FILTER_STOP


func close_menu() -> void:
	if not visible:
		return
	visible = false
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	var restore: float = _saved_game_speed if _saved_game_speed > 0.0 else 1.0
	GameState.game_speed = restore
	closed.emit()


## Hide overlay without restoring speed (e.g. GameState.state_reset will set game_speed).
func hide_without_speed_restore() -> void:
	if not visible:
		return
	visible = false
	mouse_filter = Control.MOUSE_FILTER_IGNORE


func handle_escape() -> void:
	if not visible:
		return
	match _current_view:
		_View.SAVE_LOAD, _View.SETTINGS:
			_show_view(_View.MAIN)
		_View.MAIN:
			close_menu()


func _build_ui() -> void:
	_backdrop = ColorRect.new()
	_backdrop.set_anchors_preset(Control.PRESET_FULL_RECT)
	_backdrop.mouse_filter = Control.MOUSE_FILTER_STOP
	_backdrop.color = Color(0.0, 0.0, 0.0, 0.9)
	add_child(_backdrop)

	var centre := CenterContainer.new()
	centre.set_anchors_preset(Control.PRESET_FULL_RECT)
	centre.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(centre)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 24)
	margin.add_theme_constant_override("margin_right", 24)
	margin.add_theme_constant_override("margin_top", 24)
	margin.add_theme_constant_override("margin_bottom", 24)
	margin.custom_minimum_size = Vector2(400, 200)
	centre.add_child(margin)

	_stack = VBoxContainer.new()
	_stack.add_theme_constant_override("separation", 0)
	_stack.custom_minimum_size.x = 480
	_stack.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	margin.add_child(_stack)

	_subtitle = Label.new()
	_subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_subtitle.add_theme_font_override("font", FONT_BOLD)
	_subtitle.add_theme_font_size_override("font_size", 11)
	_subtitle.add_theme_color_override("font_color", CYAN)
	_subtitle.text = "SYS.OP // PAUSED"

	_title = Label.new()
	_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_title.add_theme_font_override("font", FONT_BOLD)
	_title.add_theme_font_size_override("font_size", 32)
	_title.add_theme_color_override("font_color", Color.WHITE)
	_title.text = "SYSTEM MENU"

	var header_box := VBoxContainer.new()
	header_box.add_theme_constant_override("separation", 8)
	header_box.add_child(_subtitle)
	header_box.add_child(_title)
	_stack.add_child(header_box)

	var header_rule := HSeparator.new()
	header_rule.add_theme_constant_override("separation", 16)
	_stack.add_child(header_rule)

	_view_main = _build_main_view()
	_stack.add_child(_view_main)

	_view_saveload = _build_saveload_view()
	_view_saveload.visible = false
	_stack.add_child(_view_saveload)

	_view_settings = _build_settings_view()
	_view_settings.visible = false
	_stack.add_child(_view_settings)

	_quit_dialog = ConfirmationDialog.new()
	_quit_dialog.dialog_text = "Terminate session and return to main menu?"
	_quit_dialog.ok_button_text = "TERMINATE"
	_quit_dialog.cancel_button_text = "RESUME"
	add_child(_quit_dialog)
	_quit_dialog.confirmed.connect(_on_quit_confirmed)


func _build_main_view() -> VBoxContainer:
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 16)
	v.size_flags_horizontal = Control.SIZE_EXPAND_FILL

	var btn_resume := _make_primary_button("RESUME", ACCENT)
	btn_resume.pressed.connect(close_menu)
	v.add_child(btn_resume)

	var btn_save := _make_secondary_button("SAVE")
	btn_save.pressed.connect(func() -> void:
		_save_load_intent = _SaveLoadIntent.SAVE
		_show_view(_View.SAVE_LOAD)
	)
	v.add_child(btn_save)

	var btn_load := _make_secondary_button("LOAD")
	btn_load.pressed.connect(func() -> void:
		_save_load_intent = _SaveLoadIntent.LOAD
		_show_view(_View.SAVE_LOAD)
	)
	v.add_child(btn_load)

	var btn_settings := _make_secondary_button("SETTINGS")
	btn_settings.pressed.connect(func() -> void:
		_show_view(_View.SETTINGS)
	)
	v.add_child(btn_settings)

	var spacer := Control.new()
	spacer.custom_minimum_size.y = 24
	v.add_child(spacer)

	var btn_quit := _make_secondary_button("TERMINATE (QUIT)")
	var qn := StyleBoxFlat.new()
	qn.bg_color = Color(0, 0, 0, 0.5)
	qn.border_color = RED
	qn.set_border_width_all(1)
	qn.set_content_margin_all(16)
	var qh := qn.duplicate() as StyleBoxFlat
	qh.bg_color = Color(RED.r, RED.g, RED.b, 0.25)
	btn_quit.add_theme_stylebox_override("normal", qn)
	btn_quit.add_theme_stylebox_override("hover", qh)
	btn_quit.add_theme_stylebox_override("pressed", qh)
	btn_quit.add_theme_color_override("font_color", RED)
	btn_quit.add_theme_color_override("font_hover_color", Color.WHITE)
	btn_quit.pressed.connect(func() -> void: _quit_dialog.popup_centered())
	v.add_child(btn_quit)

	return v


func _build_saveload_view() -> VBoxContainer:
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 12)
	v.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_slot_rows.clear()
	for slot_index in [1, 2, 3]:
		var row := _make_slot_row(slot_index)
		_slot_rows.append(row)
		v.add_child(row)
	_toast_label = Label.new()
	_toast_label.add_theme_font_override("font", FONT_REGULAR)
	_toast_label.add_theme_font_size_override("font_size", 11)
	_toast_label.add_theme_color_override("font_color", Color(0.9, 0.5, 0.3))
	_toast_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_toast_label.visible = false
	_toast_label.text = ""
	v.add_child(_toast_label)
	_toast_timer = Timer.new()
	_toast_timer.one_shot = true
	_toast_timer.wait_time = 2.5
	_toast_timer.timeout.connect(func() -> void:
		if is_instance_valid(_toast_label):
			_toast_label.visible = false
	)
	v.add_child(_toast_timer)
	var back := _make_back_button()
	back.pressed.connect(func() -> void: _show_view(_View.MAIN))
	v.add_child(back)
	return v


func _make_slot_row(slot_index: int) -> PanelContainer:
	var panel := PanelContainer.new()
	panel.mouse_filter = Control.MOUSE_FILTER_STOP
	panel.set_meta("slot_index", slot_index)
	panel.tooltip_text = ""
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0, 0, 0, 0.5)
	sb.border_color = BORDER
	sb.set_border_width_all(1)
	sb.set_content_margin_all(16)
	panel.add_theme_stylebox_override("panel", sb)
	var left := VBoxContainer.new()
	left.name = "VBoxContainer"
	left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var slot_l := Label.new()
	slot_l.add_theme_font_override("font", FONT_REGULAR)
	slot_l.add_theme_font_size_override("font_size", 11)
	slot_l.add_theme_color_override("font_color", Color(0.55, 0.57, 0.62))
	slot_l.text = "SLOT 0%d" % slot_index
	var status_l := Label.new()
	status_l.add_theme_font_override("font", FONT_BOLD)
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
			_on_slot_row_pressed(slot_index)
	)
	return panel


func _build_settings_view() -> VBoxContainer:
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 24)
	v.size_flags_horizontal = Control.SIZE_EXPAND_FILL

	v.add_child(_settings_section_header("AUDIO"))

	var music_row := _settings_slider_row("MUSIC VOLUME")
	_music_slider = music_row.slider
	_music_pct_lbl = music_row.pct_label
	_music_slider.value_changed.connect(func(val: float) -> void:
		_music_pct_lbl.text = "%d%%" % int(round(val))
		Settings.set_music_volume_percent(val)
	)
	v.add_child(music_row.root)

	var sfx_row := _settings_slider_row("SFX VOLUME")
	_sfx_slider = sfx_row.slider
	_sfx_pct_lbl = sfx_row.pct_label
	_sfx_slider.value_changed.connect(func(val: float) -> void:
		_sfx_pct_lbl.text = "%d%%" % int(round(val))
		Settings.set_sfx_volume_percent(val)
	)
	v.add_child(sfx_row.root)

	v.add_child(_settings_section_header("VIDEO"))

	var fs_row := HBoxContainer.new()
	fs_row.add_theme_constant_override("separation", 12)
	var fs_l := Label.new()
	fs_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	fs_l.add_theme_font_override("font", FONT_REGULAR)
	fs_l.add_theme_font_size_override("font_size", 11)
	fs_l.add_theme_color_override("font_color", TEXT_DIM)
	fs_l.text = "FULL SCREEN"
	fs_row.add_child(fs_l)
	_btn_fullscreen = _make_toggle_chrome()
	_btn_fullscreen.pressed.connect(func() -> void:
		Settings.set_fullscreen_enabled(not Settings.fullscreen)
		_refresh_settings_controls_from_settings()
	)
	fs_row.add_child(_btn_fullscreen)
	v.add_child(fs_row)

	var bd_row := HBoxContainer.new()
	bd_row.add_theme_constant_override("separation", 12)
	var bd_l := Label.new()
	bd_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bd_l.add_theme_font_override("font", FONT_REGULAR)
	bd_l.add_theme_font_size_override("font_size", 11)
	bd_l.add_theme_color_override("font_color", TEXT_DIM)
	bd_l.text = "BORDERLESS WINDOW"
	bd_row.add_child(bd_l)
	_btn_borderless = _make_toggle_chrome()
	_btn_borderless.pressed.connect(func() -> void:
		Settings.set_borderless_enabled(not Settings.borderless)
		_refresh_settings_controls_from_settings()
	)
	bd_row.add_child(_btn_borderless)
	v.add_child(bd_row)

	var res_row := HBoxContainer.new()
	res_row.add_theme_constant_override("separation", 12)
	var res_l := Label.new()
	res_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	res_l.add_theme_font_override("font", FONT_REGULAR)
	res_l.add_theme_font_size_override("font_size", 11)
	res_l.add_theme_color_override("font_color", TEXT_DIM)
	res_l.text = "RESOLUTION"
	res_row.add_child(res_l)
	_resolution_option = OptionButton.new()
	_resolution_option.focus_mode = Control.FOCUS_NONE
	_resolution_option.add_theme_font_override("font", FONT_REGULAR)
	_resolution_option.add_theme_font_size_override("font_size", 11)
	_style_option_button(_resolution_option)
	_resolution_option.item_selected.connect(_on_resolution_item_selected)
	res_row.add_child(_resolution_option)
	v.add_child(res_row)

	var back := _make_back_button()
	back.pressed.connect(func() -> void: _show_view(_View.MAIN))
	v.add_child(back)

	return v


class _SliderRow:
	var root: VBoxContainer
	var slider: HSlider
	var pct_label: Label


func _settings_slider_row(label_text: String) -> _SliderRow:
	var out := _SliderRow.new()
	out.root = VBoxContainer.new()
	out.root.add_theme_constant_override("separation", 8)

	var top := HBoxContainer.new()
	top.add_theme_constant_override("separation", 8)
	var lab := Label.new()
	lab.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	lab.add_theme_font_override("font", FONT_REGULAR)
	lab.add_theme_font_size_override("font_size", 11)
	lab.add_theme_color_override("font_color", TEXT_DIM)
	lab.text = label_text
	top.add_child(lab)
	out.pct_label = Label.new()
	out.pct_label.add_theme_font_override("font", FONT_REGULAR)
	out.pct_label.add_theme_font_size_override("font_size", 11)
	out.pct_label.add_theme_color_override("font_color", TEXT_DIM)
	out.pct_label.text = "0%"
	top.add_child(out.pct_label)
	out.root.add_child(top)

	out.slider = HSlider.new()
	out.slider.min_value = 0.0
	out.slider.max_value = 100.0
	out.slider.step = 1.0
	out.slider.custom_minimum_size.y = 24
	_style_slider(out.slider)
	out.root.add_child(out.slider)

	return out


func _settings_section_header(t: String) -> VBoxContainer:
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 8)
	var lab := Label.new()
	lab.add_theme_font_override("font", FONT_BOLD)
	lab.add_theme_font_size_override("font_size", 11)
	lab.add_theme_color_override("font_color", CYAN)
	lab.text = t
	box.add_child(lab)
	var rule := ColorRect.new()
	rule.custom_minimum_size.y = 1
	rule.color = Color(0.15, 0.16, 0.18)
	box.add_child(rule)
	return box


func _style_slider(s: HSlider) -> void:
	var track := StyleBoxFlat.new()
	track.bg_color = Color(BG.r + 0.05, BG.g + 0.05, BG.b + 0.05)
	track.border_color = BORDER
	track.set_border_width_all(1)
	track.set_content_margin_all(4)
	s.add_theme_stylebox_override("slider", track)
	var grabber := StyleBoxFlat.new()
	grabber.bg_color = ACCENT
	grabber.set_content_margin_all(6)
	s.add_theme_stylebox_override("grabber_highlight", grabber)


func _style_option_button(ob: OptionButton) -> void:
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0, 0, 0, 1.0)
	sb.border_color = BORDER
	sb.set_border_width_all(1)
	sb.set_content_margin_all(8)
	ob.add_theme_stylebox_override("normal", sb)
	var sb_h := sb.duplicate() as StyleBoxFlat
	sb_h.border_color = CYAN
	ob.add_theme_stylebox_override("hover", sb_h)
	ob.add_theme_stylebox_override("pressed", sb_h)
	ob.add_theme_color_override("font_color", CYAN)
	ob.add_theme_color_override("font_hover_color", CYAN)


func _make_toggle_chrome() -> Button:
	var btn := Button.new()
	btn.focus_mode = Control.FOCUS_NONE
	btn.custom_minimum_size = Vector2(72, 28)
	btn.flat = false
	return btn


func _refresh_toggle_visual(btn: Button, on: bool, active_col: Color = ACCENT) -> void:
	var n := StyleBoxFlat.new()
	n.set_border_width_all(1)
	n.set_content_margin_all(6)
	if on:
		n.bg_color = Color(active_col.r, active_col.g, active_col.b, 0.12)
		n.border_color = active_col
		btn.add_theme_color_override("font_color", active_col)
		btn.text = "ON"
	else:
		n.bg_color = Color(0, 0, 0, 1.0)
		n.border_color = Color(0.35, 0.38, 0.42)
		btn.add_theme_color_override("font_color", Color(0.45, 0.48, 0.52))
		btn.text = "OFF"
	btn.add_theme_stylebox_override("normal", n)
	btn.add_theme_stylebox_override("hover", n)
	btn.add_theme_stylebox_override("pressed", n)


func _refresh_settings_controls_from_settings() -> void:
	if _music_slider == null:
		return
	_music_slider.set_value_no_signal(Settings.music_volume_pct)
	_music_pct_lbl.text = "%d%%" % int(round(Settings.music_volume_pct))
	_sfx_slider.set_value_no_signal(Settings.sfx_volume_pct)
	_sfx_pct_lbl.text = "%d%%" % int(round(Settings.sfx_volume_pct))

	_refresh_toggle_visual(_btn_fullscreen, Settings.fullscreen)
	_btn_borderless.disabled = Settings.fullscreen
	_refresh_toggle_visual(_btn_borderless, Settings.borderless and not Settings.fullscreen)

	_resolution_option.set_block_signals(true)
	_resolution_option.clear()
	_resolution_choices = Settings.get_resolution_choices_for_screen()
	var sel_idx := 0
	for i: int in _resolution_choices.size():
		var sz: Vector2i = _resolution_choices[i]
		_resolution_option.add_item("%d×%d" % [sz.x, sz.y], i)
		if sz.x == Settings.window_width and sz.y == Settings.window_height:
			sel_idx = i
	if _resolution_choices.is_empty():
		_resolution_choices.append(Vector2i(Settings.window_width, Settings.window_height))
		_resolution_option.add_item("%d×%d" % [Settings.window_width, Settings.window_height], 0)
		sel_idx = 0
	_resolution_option.select(sel_idx)
	_resolution_option.set_block_signals(false)


func _on_resolution_item_selected(idx: int) -> void:
	if idx < 0 or idx >= _resolution_choices.size():
		return
	var sz: Vector2i = _resolution_choices[idx]
	Settings.set_resolution_pixels(sz.x, sz.y)
	_refresh_settings_controls_from_settings()


func _make_primary_button(text: String, accent: Color) -> Button:
	var btn := Button.new()
	btn.text = text
	btn.focus_mode = Control.FOCUS_NONE
	var n := StyleBoxFlat.new()
	n.bg_color = Color(0, 0, 0, 0.35)
	n.border_color = accent
	n.set_border_width_all(1)
	n.set_content_margin_all(16)
	var h := n.duplicate() as StyleBoxFlat
	h.bg_color = Color(accent.r, accent.g, accent.b, 0.15)
	btn.add_theme_stylebox_override("normal", n)
	btn.add_theme_stylebox_override("hover", h)
	btn.add_theme_stylebox_override("pressed", h)
	btn.add_theme_font_override("font", FONT_BOLD)
	btn.add_theme_font_size_override("font_size", 12)
	btn.add_theme_color_override("font_color", accent)
	btn.add_theme_color_override("font_hover_color", accent)
	return btn


func _make_secondary_button(text: String) -> Button:
	var btn := Button.new()
	btn.text = text
	btn.focus_mode = Control.FOCUS_NONE
	var n := StyleBoxFlat.new()
	n.bg_color = Color(0, 0, 0, 0.5)
	n.border_color = BORDER
	n.set_border_width_all(1)
	n.set_content_margin_all(16)
	var h := n.duplicate() as StyleBoxFlat
	h.border_color = CYAN
	btn.add_theme_stylebox_override("normal", n)
	btn.add_theme_stylebox_override("hover", h)
	btn.add_theme_stylebox_override("pressed", h)
	btn.add_theme_font_override("font", FONT_BOLD)
	btn.add_theme_font_size_override("font_size", 12)
	btn.add_theme_color_override("font_color", TEXT_DIM)
	btn.add_theme_color_override("font_hover_color", CYAN)
	return btn


func _make_back_button() -> Button:
	var btn := Button.new()
	btn.text = "BACK"
	btn.focus_mode = Control.FOCUS_NONE
	var n := StyleBoxFlat.new()
	n.bg_color = Color(0, 0, 0, 0.35)
	n.border_color = Color(0.4, 0.42, 0.45)
	n.set_border_width_all(1)
	n.set_content_margin_all(12)
	var h := n.duplicate() as StyleBoxFlat
	h.border_color = Color.WHITE
	btn.add_theme_stylebox_override("normal", n)
	btn.add_theme_stylebox_override("hover", h)
	btn.add_theme_stylebox_override("pressed", h)
	btn.add_theme_font_override("font", FONT_BOLD)
	btn.add_theme_font_size_override("font_size", 11)
	btn.add_theme_color_override("font_color", Color(0.55, 0.57, 0.62))
	btn.add_theme_color_override("font_hover_color", Color.WHITE)
	btn.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	return btn


func _show_view(v: _View) -> void:
	_current_view = v
	_sync_views()


func _sync_views() -> void:
	_view_main.visible = (_current_view == _View.MAIN)
	_view_saveload.visible = (_current_view == _View.SAVE_LOAD)
	_view_settings.visible = (_current_view == _View.SETTINGS)
	match _current_view:
		_View.MAIN:
			_title.text = "SYSTEM MENU"
		_View.SAVE_LOAD:
			_title.text = "SAVE SESSION" if _save_load_intent == _SaveLoadIntent.SAVE else "LOAD SESSION"
			_refresh_slot_rows()
		_View.SETTINGS:
			_title.text = "PARAMETERS"


func _on_quit_confirmed() -> void:
	close_menu()
	var st: SceneTree = get_tree()
	if st != null:
		st.change_scene_to_file(MAIN_SCENE)


func _refresh_slot_rows() -> void:
	for row in _slot_rows:
		if not is_instance_valid(row):
			continue
		var slot_index: int = row.get_meta("slot_index", -1)
		if slot_index < 0:
			continue
		var info: Dictionary = SaveManager.get_slot_info(slot_index)
		var status_l: Label = row.get_node_or_null("VBoxContainer/StatusLabel") as Label
		if status_l == null:
			continue
		if info["exists"]:
			status_l.text = _format_timestamp(float(info["timestamp"]))
			status_l.add_theme_color_override("font_color", Color(0.7, 0.75, 0.8))
		else:
			status_l.text = "[ EMPTY ]"
			status_l.add_theme_color_override("font_color", Color(0.45, 0.47, 0.52))


func _on_slot_row_pressed(slot_index: int) -> void:
	if _save_load_intent == _SaveLoadIntent.SAVE:
		SaveManager.save_game(slot_index)
		_show_toast("SAVED TO SLOT 0%d" % slot_index)
		_refresh_slot_rows()
	else:
		var info: Dictionary = SaveManager.get_slot_info(slot_index)
		if not info["exists"]:
			_show_toast("SLOT 0%d IS EMPTY" % slot_index)
			return
		SaveManager.load_game(slot_index)
		close_menu()


func _format_timestamp(unix: float) -> String:
	if unix <= 0.0:
		return "[ UNKNOWN ]"
	var dt: Dictionary = Time.get_datetime_dict_from_unix_time(int(unix))
	return "%04d-%02d-%02d  %02d:%02d" % [dt["year"], dt["month"], dt["day"], dt["hour"], dt["minute"]]


func _show_toast(message: String) -> void:
	if not is_instance_valid(_toast_label) or not is_instance_valid(_toast_timer):
		return
	_toast_label.text = message
	_toast_label.visible = true
	_toast_timer.start()
