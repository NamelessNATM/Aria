extends CanvasLayer

const MAIN_SCENE := "res://scenes/screens/main_menu.tscn"
const GLOBE_ICON := preload("res://assets/icons/globe.svg")
const CLOCK_ICON := preload("res://assets/icons/clock.svg")

enum PauseView { MAIN, SAVE, LOAD, SETTINGS }

@onready var _backdrop: ColorRect = $Backdrop
@onready var _root: Control = $Root
@onready var _pause_card: PanelContainer = $Root/Center/PauseCard
@onready var _run_time_label: Label = $Root/Center/PauseCard/CardVBox/Header/HeaderMargin/HeaderInner/StatsRow/RunTimeBlock/RunTimeLabel
@onready var _score_label: Label = $Root/Center/PauseCard/CardVBox/Header/HeaderMargin/HeaderInner/StatsRow/ScoreBlock/ScoreLabel
@onready var _aria_panel: PanelContainer = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/AriaPanel
@onready var _aria_quote: Label = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/AriaPanel/AriaMargin/AriaVBox/AriaQuote
@onready var _main_view: Control = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView
@onready var _save_load_view: Control = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SaveLoadView
@onready var _settings_view: Control = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView
@onready var _save_load_title: Label = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SaveLoadView/SaveLoadHeader/SaveLoadTitle
@onready var _slots_vbox: VBoxContainer = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SaveLoadView/SaveLoadScroll/SlotsVBox
@onready var _close_button: Button = $Root/Center/PauseCard/CardVBox/Header/HeaderMargin/HeaderInner/HeaderTop/CloseButton
@onready var _resume_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView/ResumeButton
@onready var _save_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView/SaveGameButton
@onready var _load_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView/LoadGameButton
@onready var _settings_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView/SettingsMenuButton
@onready var _quit_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/MainView/QuitButton
@onready var _back_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SaveLoadView/SaveLoadHeader/BackButton

@onready var _music_slider: HSlider = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/MusicBlock/MusicVBox/MusicSlider
@onready var _music_value: Label = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/MusicBlock/MusicVBox/MusicTop/MusicValue
@onready var _sfx_slider: HSlider = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/SfxBlock/SfxVBox/SfxSlider
@onready var _sfx_value: Label = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/SfxBlock/SfxVBox/SfxTop/SfxValue
@onready var _fullscreen_check: CheckButton = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/FullscreenRow/FullscreenHBox/FullscreenCheck
@onready var _resolution_option: OptionButton = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/ResolutionRow/ResolutionHBox/ResolutionOption
@onready var _vsync_check: CheckButton = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/VsyncRow/VsyncHBox/VsyncCheck
@onready var _default_speed_option: OptionButton = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/DefaultSpeedRow/DefaultSpeedHBox/DefaultSpeedOption
@onready var _drift_check: CheckButton = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/DriftRow/DriftHBox/DriftCheck
@onready var _reset_tutorial_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsScroll/SettingsInner/ResetTutorialButton
@onready var _settings_back_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsFooter/SettingsBackButton
@onready var _settings_apply_btn: Button = $Root/Center/PauseCard/CardVBox/BodyMargin/BodyVBox/SettingsView/SettingsFooter/SettingsApplyButton

var _view: PauseView = PauseView.MAIN
var _open_tween: Tween = null
var _globe_icon_mat: ShaderMaterial = null
var _slot_clock_mat: ShaderMaterial = null
var _slot_style_filled_n: StyleBoxFlat
var _slot_style_filled_h: StyleBoxFlat
var _slot_style_empty_n: StyleBoxFlat
var _slot_style_empty_h: StyleBoxFlat
var _overwrite_overlay: Control = null


func _ready() -> void:
	visible = false
	process_mode = Node.PROCESS_MODE_ALWAYS
	_globe_icon_mat = ShaderMaterial.new()
	_globe_icon_mat.shader = _make_icon_tint_shader()
	_globe_icon_mat.set_shader_parameter("icon_color", Color(0.024, 0.714, 0.831, 1))
	_slot_clock_mat = _globe_icon_mat.duplicate()
	_slot_clock_mat.set_shader_parameter("icon_color", Color(0.58, 0.64, 0.72, 1))
	_build_slot_styles()
	_apply_pause_menu_button_icon_colors()
	_populate_settings_options()
	_close_button.pressed.connect(close_pause)
	_resume_btn.pressed.connect(close_pause)
	_save_btn.pressed.connect(_on_save_pressed)
	_load_btn.pressed.connect(_on_load_pressed)
	_settings_btn.pressed.connect(_on_settings_menu_pressed)
	_quit_btn.pressed.connect(_on_quit_pressed)
	_back_btn.pressed.connect(_show_main_view)
	_settings_back_btn.pressed.connect(_on_settings_back_pressed)
	_settings_apply_btn.pressed.connect(_on_settings_apply_pressed)
	_reset_tutorial_btn.pressed.connect(_on_reset_tutorial_pressed)
	_music_slider.value_changed.connect(_on_music_slider_changed)
	_sfx_slider.value_changed.connect(_on_sfx_slider_changed)
	_populate_save_slots()
	SaveManager.save_completed.connect(_on_save_completed)
	SaveManager.load_completed.connect(_on_load_completed)


func _on_save_completed(slot_label: String, success: bool) -> void:
	if success:
		_show_toast("Saved: " + slot_label)
	else:
		_show_toast("Save failed!")


func _on_load_completed(slot_label: String, success: bool) -> void:
	if success:
		_show_toast("Loaded: " + slot_label)
	else:
		_show_toast("Load failed!")


func _show_toast(message: String) -> void:
	var header_top := get_node_or_null("Root/Center/PauseCard/CardVBox/Header/HeaderMargin/HeaderInner/HeaderTop")
	if header_top == null:
		return

	var card_vbox := get_node_or_null("Root/Center/PauseCard/CardVBox") as VBoxContainer
	if card_vbox == null:
		return

	# Insert the toast just below the header section.
	var header := get_node_or_null("Root/Center/PauseCard/CardVBox/Header")
	var header_index := card_vbox.get_children().find(header) if header != null else -1

	var toast_label := Label.new()
	toast_label.text = message
	toast_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	# Godot provides alignment values as global constants like
	# `HORIZONTAL_ALIGNMENT_CENTER` (not `HorizontalAlignment.CENTER`).
	toast_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	toast_label.add_theme_font_size_override(&"font_size", 12)

	var c := toast_label.modulate
	c.a = 0.0
	toast_label.modulate = c

	card_vbox.add_child(toast_label)
	if header_index >= 0:
		card_vbox.move_child(toast_label, header_index + 1)

	var tween := create_tween()
	tween.tween_property(toast_label, "modulate:a", 1.0, 0.2)
	tween.tween_interval(1.3)
	tween.tween_property(toast_label, "modulate:a", 0.0, 0.5)
	tween.tween_callback(func(): toast_label.queue_free())


func _notification(what: int) -> void:
	if what == CanvasItem.NOTIFICATION_VISIBILITY_CHANGED and visible:
		set_process(visible)


func _process(_delta: float) -> void:
	if visible:
		_refresh_header_stats()


func _unhandled_input(event: InputEvent) -> void:
	if not visible:
		return
	if event is InputEventKey and event.pressed and \
			event.keycode == KEY_ESCAPE and not event.echo:
		if _overwrite_overlay != null and is_instance_valid(_overwrite_overlay):
			_dismiss_overwrite_confirm()
			get_viewport().set_input_as_handled()
			return
		close_pause()
		get_viewport().set_input_as_handled()


func open_pause(show_system_settings: bool = false) -> void:
	var stage := ToneEngine.get_current_stage()
	_aria_quote.text = "\"%s\"" % DataManager.get_pause_comment(stage).strip_edges()
	_refresh_header_stats()
	visible = true
	get_tree().paused = true
	_backdrop.modulate.a = 0.0
	_pause_card.modulate.a = 0.0
	call_deferred("_play_open_anim")
	var hud := get_tree().get_first_node_in_group("hud")
	if hud and hud.has_method("show_aria_pause"):
		hud.show_aria_pause(stage)
	if show_system_settings:
		_show_settings_view()
	else:
		_show_main_view()


func _play_open_anim() -> void:
	if not is_instance_valid(_backdrop) or not is_instance_valid(_pause_card):
		return
	if _open_tween != null and _open_tween.is_valid():
		_open_tween.kill()
	_open_tween = create_tween()
	_open_tween.set_parallel(true)
	_open_tween.set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	_open_tween.tween_property(_backdrop, "modulate:a", 1.0, 0.2)
	_open_tween.tween_property(_pause_card, "modulate:a", 1.0, 0.2)


func close_pause() -> void:
	visible = false
	get_tree().paused = false
	Engine.time_scale = GameState.game_speed
	var hud := get_tree().get_first_node_in_group("hud")
	if hud and hud.has_method("clear_aria_pause"):
		hud.clear_aria_pause()


func _on_save_pressed() -> void:
	_view = PauseView.SAVE
	_save_load_title.text = "SAVE GAME"
	_aria_panel.visible = false
	_main_view.visible = false
	_save_load_view.visible = true
	_settings_view.visible = false
	_populate_save_slots()


func _on_load_pressed() -> void:
	_view = PauseView.LOAD
	_save_load_title.text = "LOAD GAME"
	_aria_panel.visible = false
	_main_view.visible = false
	_save_load_view.visible = true
	_settings_view.visible = false
	_populate_save_slots()


func _show_main_view() -> void:
	_view = PauseView.MAIN
	_aria_panel.visible = true
	_main_view.visible = true
	_save_load_view.visible = false
	_settings_view.visible = false


func _show_settings_view() -> void:
	_view = PauseView.SETTINGS
	_aria_panel.visible = false
	_main_view.visible = false
	_save_load_view.visible = false
	_settings_view.visible = true
	_sync_settings_ui_from_user_settings()


func _on_settings_menu_pressed() -> void:
	_show_settings_view()


func _on_settings_back_pressed() -> void:
	_show_main_view()


func _on_settings_apply_pressed() -> void:
	var prev_drift: bool = UserSettings.show_influence_drift
	UserSettings.music_volume = int(_music_slider.value)
	UserSettings.sfx_volume = int(_sfx_slider.value)
	UserSettings.fullscreen = _fullscreen_check.button_pressed
	UserSettings.resolution_index = clampi(_resolution_option.selected, 0, UserSettings.RESOLUTIONS.size() - 1)
	UserSettings.vsync = _vsync_check.button_pressed
	UserSettings.default_speed_index = clampi(_default_speed_option.selected, 0, UserSettings.DEFAULT_SPEED_LINEAR.size() - 1)
	UserSettings.show_influence_drift = _drift_check.button_pressed
	UserSettings.save_to_disk()
	UserSettings.apply_audio()
	UserSettings.apply_video()
	UserSettings.apply_gameplay_speed()
	if UserSettings.show_influence_drift != prev_drift:
		EventBus.show_influence_drift_changed.emit(UserSettings.show_influence_drift)
	_show_main_view()


func _on_reset_tutorial_pressed() -> void:
	EventBus.tutorial_tips_reset_requested.emit()


func _populate_settings_options() -> void:
	_resolution_option.clear()
	for i: int in range(UserSettings.RESOLUTIONS.size()):
		_resolution_option.add_item(UserSettings.resolution_label_at(i))
	_default_speed_option.clear()
	_default_speed_option.add_item("Slow")
	_default_speed_option.add_item("Normal")
	_default_speed_option.add_item("Fast")


func _sync_settings_ui_from_user_settings() -> void:
	_music_slider.set_value_no_signal(float(UserSettings.music_volume))
	_sfx_slider.set_value_no_signal(float(UserSettings.sfx_volume))
	_music_value.text = "%d%%" % UserSettings.music_volume
	_sfx_value.text = "%d%%" % UserSettings.sfx_volume
	_fullscreen_check.set_pressed_no_signal(UserSettings.fullscreen)
	_resolution_option.select(UserSettings.resolution_index)
	_vsync_check.set_pressed_no_signal(UserSettings.vsync)
	_default_speed_option.select(UserSettings.default_speed_index)
	_drift_check.set_pressed_no_signal(UserSettings.show_influence_drift)


func _on_music_slider_changed(v: float) -> void:
	_music_value.text = "%d%%" % int(roundf(v))


func _on_sfx_slider_changed(v: float) -> void:
	_sfx_value.text = "%d%%" % int(roundf(v))


func _on_quit_pressed() -> void:
	get_tree().paused = false
	get_tree().change_scene_to_file(MAIN_SCENE)


func _refresh_header_stats() -> void:
	_run_time_label.text = "RUN TIME: %s" % _format_hms(GameState.run_time)
	_score_label.text = "SCORE: %s" % comma_format(floori(GameState.deception_score))


func _format_hms(seconds: float) -> String:
	var t: int = maxi(0, int(seconds)) % 86400
	var h: int = t / 3600
	var m: int = (t % 3600) / 60
	var s: int = t % 60
	return "%02d:%02d:%02d" % [h, m, s]


func comma_format(n: int) -> String:
	var s := str(n)
	var result := ""
	var count := 0
	for i in range(s.length() - 1, -1, -1):
		if count > 0 and count % 3 == 0:
			result = "," + result
		result = s[i] + result
		count += 1
	return result


func _build_slot_styles() -> void:
	_slot_style_filled_n = _sb_slot(Color(0.12, 0.16, 0.22, 0.55), Color(0.2, 0.25, 0.33, 1.0), false)
	_slot_style_filled_h = _sb_slot(Color(0.14, 0.18, 0.24, 0.92), Color(0.024, 0.714, 0.831, 0.65), false)
	_slot_style_empty_n = _sb_slot(Color(0.06, 0.09, 0.14, 0.55), Color(0.12, 0.15, 0.2, 1.0), true)
	_slot_style_empty_h = _sb_slot(Color(0.1, 0.14, 0.2, 0.85), Color(0.25, 0.3, 0.38, 1.0), true)


func _sb_slot(bg: Color, border: Color, dashed: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = bg
	sb.border_color = border
	sb.set_border_width_all(1)
	sb.set_corner_radius_all(6)
	if dashed:
		sb.border_color = Color(border.r, border.g, border.b, 0.65)
	return sb


func _populate_save_slots() -> void:
	for c in _slots_vbox.get_children():
		c.queue_free()
	var slots: Array = _build_slot_data()
	for slot: Dictionary in slots:
		var filled: bool = slot.get("empty", true) == false
		var normal: StyleBoxFlat = _slot_style_filled_n if filled else _slot_style_empty_n
		var hover: StyleBoxFlat = _slot_style_filled_h if filled else _slot_style_empty_h
		var panel := PanelContainer.new()
		panel.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND
		panel.mouse_filter = Control.MOUSE_FILTER_STOP
		for st: StringName in [&"panel"]:
			panel.add_theme_stylebox_override(st, normal)
		panel.mouse_entered.connect(_apply_slot_panel_style.bind(panel, hover))
		panel.mouse_exited.connect(_apply_slot_panel_style.bind(panel, normal))
		panel.gui_input.connect(_on_slot_panel_clicked.bind(slot.get("id", "")))
		var pad := MarginContainer.new()
		pad.add_theme_constant_override(&"margin_left", 12)
		pad.add_theme_constant_override(&"margin_top", 10)
		pad.add_theme_constant_override(&"margin_right", 12)
		pad.add_theme_constant_override(&"margin_bottom", 10)
		pad.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var inner := VBoxContainer.new()
		inner.add_theme_constant_override(&"separation", 4)
		inner.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var row1 := HBoxContainer.new()
		row1.add_theme_constant_override(&"separation", 8)
		var name_l := Label.new()
		name_l.text = str(slot.get("name", ""))
		name_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		name_l.add_theme_font_size_override(&"font_size", 13)
		if filled:
			name_l.add_theme_color_override(&"font_color", Color(0.88, 0.91, 0.96, 1))
		else:
			name_l.add_theme_color_override(&"font_color", Color(0.35, 0.4, 0.48, 1))
		var date_l := Label.new()
		date_l.text = str(slot.get("date", ""))
		date_l.add_theme_font_size_override(&"font_size", 10)
		date_l.add_theme_color_override(&"font_color", Color(0.45, 0.5, 0.58, 1))
		row1.add_child(name_l)
		row1.add_child(date_l)
		if filled:
			var del_btn := Button.new()
			del_btn.text = "[ X ]"
			del_btn.flat = true
			del_btn.focus_mode = Control.FOCUS_NONE
			del_btn.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND
			del_btn.add_theme_font_size_override(&"font_size", 11)
			del_btn.add_theme_color_override(&"font_color", Color(0.82, 0.44, 0.44, 1))
			del_btn.add_theme_color_override(&"font_hover_color", Color(0.95, 0.55, 0.55, 1))
			del_btn.pressed.connect(_on_delete_pressed.bind(slot.get("id", "")))
			row1.add_child(del_btn)
		inner.add_child(row1)
		if filled:
			var row2 := HBoxContainer.new()
			row2.add_theme_constant_override(&"separation", 10)
			var globe := TextureRect.new()
			globe.texture = GLOBE_ICON
			globe.custom_minimum_size = Vector2(12, 12)
			globe.expand_mode = TextureRect.EXPAND_FIT_WIDTH_PROPORTIONAL
			globe.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			globe.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if _globe_icon_mat != null:
				globe.material = _globe_icon_mat
			var country_l := Label.new()
			country_l.text = str(slot.get("country", ""))
			country_l.add_theme_font_size_override(&"font_size", 11)
			country_l.add_theme_color_override(&"font_color", Color(0.55, 0.6, 0.68, 1))
			var sep1 := Label.new()
			sep1.text = "|"
			sep1.add_theme_color_override(&"font_color", Color(0.25, 0.3, 0.38, 1))
			var diff_l := Label.new()
			var diff := str(slot.get("diff", ""))
			diff_l.text = diff
			diff_l.add_theme_font_size_override(&"font_size", 11)
			if diff == "Hard":
				diff_l.add_theme_color_override(&"font_color", Color(0.96, 0.45, 0.45, 1))
			else:
				diff_l.add_theme_color_override(&"font_color", Color(0.96, 0.75, 0.35, 1))
			var sep2 := Label.new()
			sep2.text = "|"
			sep2.add_theme_color_override(&"font_color", Color(0.25, 0.3, 0.38, 1))
			var clock_tex := TextureRect.new()
			clock_tex.texture = CLOCK_ICON
			clock_tex.custom_minimum_size = Vector2(12, 12)
			clock_tex.expand_mode = TextureRect.EXPAND_FIT_WIDTH_PROPORTIONAL
			clock_tex.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			clock_tex.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if _slot_clock_mat != null:
				clock_tex.material = _slot_clock_mat
			var time_l := Label.new()
			time_l.text = str(slot.get("time", ""))
			time_l.add_theme_font_size_override(&"font_size", 11)
			time_l.add_theme_color_override(&"font_color", Color(0.55, 0.6, 0.68, 1))
			row2.add_child(globe)
			row2.add_child(country_l)
			row2.add_child(sep1)
			row2.add_child(diff_l)
			row2.add_child(sep2)
			row2.add_child(clock_tex)
			row2.add_child(time_l)
			inner.add_child(row2)
		else:
			var empty_l := Label.new()
			empty_l.text = "— empty —"
			empty_l.add_theme_font_size_override(&"font_size", 12)
			empty_l.add_theme_color_override(&"font_color", Color(0.35, 0.4, 0.48, 1))
			inner.add_child(empty_l)
		pad.add_child(inner)
		panel.add_child(pad)
		_slots_vbox.add_child(panel)


func _apply_pause_menu_button_icon_colors() -> void:
	var slate := Color(0.75, 0.8, 0.88)
	var resume := Color(0.88, 0.91, 0.96)
	var resume_h := Color(0.65, 0.95, 1)
	var quit := Color(0.96, 0.4, 0.4)
	var close := Color(0.45, 0.52, 0.62)
	var close_h := Color(0.96, 0.35, 0.35)
	_theme_btn_icon_colors(_close_button, close, close_h)
	_theme_btn_icon_colors(_resume_btn, resume, resume_h)
	_theme_btn_icon_colors(_save_btn, slate, slate)
	_theme_btn_icon_colors(_load_btn, slate, slate)
	_theme_btn_icon_colors(_settings_btn, slate, slate)
	_theme_btn_icon_colors(_quit_btn, quit, quit)


func _theme_btn_icon_colors(btn: Button, normal: Color, hover: Color) -> void:
	btn.add_theme_color_override(&"icon_normal_color", normal)
	btn.add_theme_color_override(&"icon_hover_color", hover)
	btn.add_theme_color_override(&"icon_pressed_color", hover)


func _make_icon_tint_shader() -> Shader:
	var s := Shader.new()
	s.code = """shader_type canvas_item;
uniform vec4 icon_color : source_color = vec4(1, 1, 1, 1);
void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	COLOR = vec4(icon_color.rgb, tex.a * icon_color.a);
}
"""
	return s


func _apply_slot_panel_style(panel: PanelContainer, style: StyleBoxFlat) -> void:
	panel.add_theme_stylebox_override(&"panel", style)


func _on_slot_panel_clicked(event: InputEvent, slot_id: String) -> void:
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT and mb.pressed:
			_on_slot_pressed(slot_id)


func _on_slot_pressed(slot_id: String) -> void:
	if _view == PauseView.SAVE:
		if _slot_occupied(slot_id):
			_show_overwrite_confirm(slot_id)
			return
		_perform_save_to_slot(slot_id)
		_show_main_view()
	elif _view == PauseView.LOAD:
		match slot_id:
			"quick":
				SaveManager.quick_load()
			"1":
				SaveManager.load_game(0)
			"2":
				SaveManager.load_game(1)
			"3":
				SaveManager.load_game(2)
		get_tree().change_scene_to_file("res://scenes/map/world_map.tscn")


func _difficulty_label_for_value(difficulty: int) -> String:
	match clampi(difficulty, 0, 2):
		0:
			return "Easy"
		1:
			return "Normal"
		2:
			return "Hard"
		_:
			return "Normal"


func _format_slot_run_time(seconds: float) -> String:
	var t: int = maxi(0, int(roundf(seconds))) % 86400
	var h: int = t / 3600
	var m: int = (t % 3600) / 60
	var s: int = t % 60
	if h > 0:
		return "%02d:%02d:%02d" % [h, m, s]
	return "%02d:%02d" % [m, s]


func _slot_occupied(slot_id: String) -> bool:
	match slot_id:
		"quick":
			return SaveEngine.quicksave_exists()
		"1":
			return SaveEngine.save_exists(0)
		"2":
			return SaveEngine.save_exists(1)
		"3":
			return SaveEngine.save_exists(2)
		_:
			return false


func _on_delete_pressed(slot_id: String) -> void:
	if SaveManager.delete_save(slot_id):
		_populate_save_slots()


func _perform_save_to_slot(slot_id: String) -> void:
	match slot_id:
		"quick":
			SaveManager.quick_save()
		"1":
			SaveManager.save_game(0)
		"2":
			SaveManager.save_game(1)
		"3":
			SaveManager.save_game(2)


func _overwrite_confirm_message(slot_id: String) -> String:
	match slot_id:
		"quick":
			return "Overwrite Quick Save?"
		"1", "2", "3":
			return "Overwrite Save in Slot %s?" % slot_id
		_:
			return "Overwrite this save?"


func _show_overwrite_confirm(slot_id: String) -> void:
	_dismiss_overwrite_confirm()
	var overlay := ColorRect.new()
	overlay.set_anchors_preset(Control.PRESET_FULL_RECT)
	overlay.offset_left = 0.0
	overlay.offset_top = 0.0
	overlay.offset_right = 0.0
	overlay.offset_bottom = 0.0
	overlay.color = Color(0.04, 0.06, 0.1, 0.72)
	overlay.mouse_filter = Control.MOUSE_FILTER_STOP
	var center := CenterContainer.new()
	center.set_anchors_preset(Control.PRESET_FULL_RECT)
	center.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var panel := PanelContainer.new()
	var pad := MarginContainer.new()
	pad.add_theme_constant_override(&"margin_left", 20)
	pad.add_theme_constant_override(&"margin_top", 16)
	pad.add_theme_constant_override(&"margin_right", 20)
	pad.add_theme_constant_override(&"margin_bottom", 16)
	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override(&"separation", 14)
	var msg := Label.new()
	msg.text = _overwrite_confirm_message(slot_id)
	msg.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	msg.add_theme_font_size_override(&"font_size", 14)
	msg.add_theme_color_override(&"font_color", Color(0.88, 0.91, 0.96, 1))
	var btn_row := HBoxContainer.new()
	btn_row.alignment = BoxContainer.ALIGNMENT_CENTER
	btn_row.add_theme_constant_override(&"separation", 12)
	var cancel_btn := Button.new()
	cancel_btn.text = "Cancel"
	cancel_btn.pressed.connect(_dismiss_overwrite_confirm)
	var confirm_btn := Button.new()
	confirm_btn.text = "Confirm"
	confirm_btn.pressed.connect(_on_overwrite_confirm_pressed.bind(slot_id))
	btn_row.add_child(cancel_btn)
	btn_row.add_child(confirm_btn)
	vbox.add_child(msg)
	vbox.add_child(btn_row)
	pad.add_child(vbox)
	panel.add_child(pad)
	center.add_child(panel)
	overlay.add_child(center)
	_root.add_child(overlay)
	_overwrite_overlay = overlay


func _dismiss_overwrite_confirm() -> void:
	if _overwrite_overlay != null and is_instance_valid(_overwrite_overlay):
		_overwrite_overlay.queue_free()
	_overwrite_overlay = null


func _on_overwrite_confirm_pressed(slot_id: String) -> void:
	_dismiss_overwrite_confirm()
	_perform_save_to_slot(slot_id)
	_show_main_view()


func _make_slot_dict(id: String, label: String, meta: Dictionary) -> Dictionary:
	var empty := meta.is_empty() or not meta.has("timestamp")
	var country_id: String = str(meta.get("country", ""))
	var country_name := ""
	if not country_id.is_empty():
		var cdata: Dictionary = DataManager.get_country(country_id)
		if not cdata.is_empty():
			country_name = str(cdata.get("name", country_id))
		else:
			country_name = country_id
	var diff_str := ""
	var time_str := ""
	var date_str := "—"
	if not empty:
		diff_str = _difficulty_label_for_value(int(meta.get("difficulty", 0)))
		time_str = _format_slot_run_time(float(meta.get("run_time", 0.0)))
		date_str = Time.get_datetime_string_from_unix_time(int(meta["timestamp"]))
	return {
		"id": id,
		"name": label,
		"country": country_name,
		"diff": diff_str,
		"time": time_str,
		"date": date_str,
		"empty": empty,
	}


func _build_slot_data() -> Array:
	var qmeta: Dictionary = {}
	if SaveEngine.quicksave_exists():
		qmeta = SaveEngine._meta_from_path(SaveEngine.QUICKSAVE_PATH)
	return [
		_make_slot_dict("quick", "Quick Save", qmeta),
		_make_slot_dict("1", "Slot 1", SaveEngine.get_save_meta(0)),
		_make_slot_dict("2", "Slot 2", SaveEngine.get_save_meta(1)),
		_make_slot_dict("3", "Slot 3", SaveEngine.get_save_meta(2)),
	]
