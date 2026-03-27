extends Control
## Main menu — layout and copy match `main_menu_wireframe.jsx`. New Game → country select → world map; Continue → load save or country select.

const WORLD_MAP := "res://scenes/map/world_map.tscn"
const COUNTRY_SELECT := "res://scenes/screens/country_select.tscn"

const _COL_SLATE200 := Color(0.89, 0.91, 0.94)
const _COL_SLATE400 := Color(0.58, 0.64, 0.69)
const _COL_SLATE500 := Color(0.39, 0.45, 0.55)
const _COL_SLATE600 := Color(0.28, 0.33, 0.41)
const _COL_CYAN300 := Color(0.56, 0.94, 1.0)
const _COL_CYAN400 := Color(0.13, 0.83, 0.93)
const _COL_CYAN500 := Color(0.02, 0.71, 0.83)

@onready var _view_main: Control = $Foreground/MainColumn/ViewMain
@onready var _view_settings: Control = $Foreground/MainColumn/ViewSettings
@onready var _cursor_block: Control = $Foreground/MainColumn/ViewMain/TitleBlock/TitleRow/CursorBlock
@onready var _footer: Control = $FooterLabel
@onready var _settings_master_value: Label = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/AudioCol/PanelMaster/MasterVBox/MasterTop/SettingsMasterValue as Label
)
@onready var _settings_master_slider: HSlider = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/AudioCol/PanelMaster/MasterVBox/SettingsMasterSlider as HSlider
)
@onready var _settings_music_value: Label = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/AudioCol/PanelMusic/MusicVBox/MusicTop/SettingsMusicValue as Label
)
@onready var _settings_music_slider: HSlider = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/AudioCol/PanelMusic/MusicVBox/SettingsMusicSlider as HSlider
)
@onready var _settings_res_option: OptionButton = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/VideoCol/PanelRes/ResVBox/SettingsResolutionOption as OptionButton
)
@onready var _settings_fullscreen_label: Label = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/VideoCol/PanelFs/SettingsFullscreenLabel as Label
)
@onready var _btn_settings_return: Button = (
	$Foreground/MainColumn/ViewSettings/SettingsHeader/BtnSettingsReturn as Button
)
@onready var _panel_settings_fs: PanelContainer = (
	$Foreground/MainColumn/ViewSettings/SettingsGrid/VideoCol/PanelFs as PanelContainer
)
@onready var _row_continue: PanelContainer = (
	$Foreground/MainColumn/ViewMain/MenuBlock/MenuInner/RowContinue as PanelContainer
)
@onready var _main_menu_music: AudioStreamPlayer = $MainMenuMusic

var _hovered_row: String = ""
var _cursor_on: bool = true
var _menu_rows: Dictionary = {} # id → { chevron, title, subtitle, panel }
var _has_continue: bool = false


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_STOP
	_view_settings.visible = false
	_footer.visible = _view_main.visible

	_menu_rows = {
		"continue": _row_refs("Continue"),
		"new_game": _row_refs("NewGame"),
		"settings": _row_refs("Settings"),
		"quit": _row_refs("Quit"),
	}

	_refresh_continue_row()

	for id: String in _menu_rows:
		var d: Dictionary = _menu_rows[id]
		var p: Control = d["panel"]
		if id == "continue":
			continue
		p.mouse_entered.connect(_on_row_mouse_entered.bind(id))
		p.mouse_exited.connect(_on_row_mouse_exited)
		p.gui_input.connect(_on_row_gui_input.bind(id))

	_refresh_row_visuals()

	var timer := Timer.new()
	timer.wait_time = 0.5
	timer.timeout.connect(_toggle_cursor)
	add_child(timer)
	timer.start()

	if _btn_settings_return:
		_btn_settings_return.pressed.connect(_on_settings_return_pressed)
	_setup_settings_panels()
	_refresh_settings_labels()
	_modulate_fade_in()

	var s := _main_menu_music.stream
	if s is AudioStreamOggVorbis:
		var dup := (s as AudioStreamOggVorbis).duplicate() as AudioStreamOggVorbis
		dup.loop = true
		_main_menu_music.stream = dup
	_main_menu_music.play()


func _exit_tree() -> void:
	_main_menu_music.stop()


func _refresh_continue_row() -> void:
	_has_continue = SaveManager.has_continue_available()
	if _row_continue == null:
		return
	_row_continue.visible = _has_continue
	if _has_continue:
		var subtitle := _row_continue.get_node("HBox/VBox/Subtitle") as Label
		if subtitle:
			subtitle.text = SaveManager.get_continue_timestamp()
		if not _row_continue.mouse_entered.is_connected(_on_row_mouse_entered.bind("continue")):
			_row_continue.mouse_entered.connect(_on_row_mouse_entered.bind("continue"))
			_row_continue.mouse_exited.connect(_on_row_mouse_exited)
			_row_continue.gui_input.connect(_on_row_gui_input.bind("continue"))
	else:
		if _row_continue.mouse_entered.is_connected(_on_row_mouse_entered.bind("continue")):
			_row_continue.mouse_entered.disconnect(_on_row_mouse_entered.bind("continue"))
			_row_continue.mouse_exited.disconnect(_on_row_mouse_exited)
			_row_continue.gui_input.disconnect(_on_row_gui_input.bind("continue"))


func _notification(what: int) -> void:
	if what == NOTIFICATION_VISIBILITY_CHANGED and is_visible_in_tree():
		_refresh_settings_labels()


func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		if _view_settings.visible:
			_show_main()
			var vp := get_viewport()
			if vp:
				vp.set_input_as_handled()


func _toggle_cursor() -> void:
	_cursor_on = not _cursor_on
	if _cursor_block:
		_cursor_block.modulate.a = 1.0 if _cursor_on else 0.0


func _row_refs(suffix: String) -> Dictionary:
	var base := "Foreground/MainColumn/ViewMain/MenuBlock/MenuInner/Row" + suffix
	return {
		"panel": get_node_or_null(base) as Control,
		"chevron": get_node_or_null(base + "/HBox/Chevron") as CanvasItem,
		"title": get_node_or_null(base + "/HBox/VBox/Title") as Label,
		"subtitle": get_node_or_null(base + "/HBox/VBox/Subtitle") as Label,
	}


func _title_color_rest(id: String) -> Color:
	if id == "continue" and (_menu_rows["continue"]["panel"] as Control).visible:
		return _COL_SLATE200 if _has_continue else _COL_SLATE400
	if id == "new_game":
		return _COL_SLATE200 if not _has_continue else _COL_SLATE400
	return _COL_SLATE400


func _on_row_mouse_entered(id: String) -> void:
	_hovered_row = id
	_refresh_row_visuals()


func _on_row_mouse_exited() -> void:
	_hovered_row = ""
	_refresh_row_visuals()


func _style_menu_panel(on: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.set_content_margin(SIDE_LEFT, 24)
	sb.set_content_margin(SIDE_RIGHT, 24)
	sb.set_content_margin(SIDE_TOP, 16)
	sb.set_content_margin(SIDE_BOTTOM, 16)
	sb.border_width_left = 2
	if on:
		sb.bg_color = Color(0.02, 0.2, 0.22, 0.2)
		sb.border_color = _COL_CYAN400
	else:
		sb.bg_color = Color(0, 0, 0, 0)
		sb.border_color = Color(0.15, 0.18, 0.25, 0)
	return sb


func _refresh_row_visuals() -> void:
	for id: String in _menu_rows:
		var d: Dictionary = _menu_rows[id]
		var panel: PanelContainer = d["panel"] as PanelContainer
		if panel == null or not panel.visible:
			continue
		var chevron: CanvasItem = d["chevron"]
		var title: Label = d["title"]
		var subtitle: Label = d["subtitle"]
		var on := id == _hovered_row
		if chevron:
			chevron.modulate.a = 1.0 if on else 0.0
		if title:
			title.add_theme_color_override(
				"font_color", _COL_CYAN300 if on else _title_color_rest(id)
			)
		if subtitle:
			subtitle.add_theme_color_override("font_color", _COL_CYAN500 if on else _COL_SLATE600)
		panel.add_theme_stylebox_override("panel", _style_menu_panel(on))


func _on_row_gui_input(event: InputEvent, id: String) -> void:
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
			_activate(id)
			var vp := get_viewport()
			if vp:
				vp.set_input_as_handled()


func _activate(id: String) -> void:
	match id:
		"continue":
			_go_world_map_continue()
		"new_game":
			_go_world_map_new()
		"settings":
			_view_main.visible = false
			_view_settings.visible = true
			_footer.visible = false
			_refresh_settings_labels()
		"quit":
			get_tree().quit()


func _show_main() -> void:
	_view_main.visible = true
	_view_settings.visible = false
	_footer.visible = true


func _go_world_map_new() -> void:
	get_tree().change_scene_to_file(COUNTRY_SELECT)


func _go_world_map_continue() -> void:
	if SaveManager.try_continue_run():
		get_tree().change_scene_to_file(WORLD_MAP)
		return
	get_tree().change_scene_to_file(COUNTRY_SELECT)


func _on_settings_return_pressed() -> void:
	_show_main()


func _setup_settings_panels() -> void:
	if _panel_settings_fs:
		_panel_settings_fs.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND
	if _settings_fullscreen_label:
		_settings_fullscreen_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if _settings_master_slider:
		_settings_master_slider.value_changed.connect(_on_master_slider_changed)
	if _settings_music_slider:
		_settings_music_slider.value_changed.connect(_on_music_slider_changed)
	_populate_resolution_option()
	if _settings_res_option:
		_settings_res_option.item_selected.connect(_on_resolution_option_selected)
	if _panel_settings_fs:
		_panel_settings_fs.gui_input.connect(_on_settings_fs_gui_input)


func _persist_user_settings(apply_audio: bool, apply_video: bool) -> void:
	UserSettings.save_to_disk()
	if apply_audio:
		UserSettings.apply_audio()
	if apply_video:
		UserSettings.apply_video()
	_refresh_settings_labels()


func _on_master_slider_changed(v: float) -> void:
	UserSettings.master_volume = clampi(int(roundf(v)), 0, 100)
	if _settings_master_value:
		_settings_master_value.text = "%d%%" % UserSettings.master_volume
	UserSettings.save_to_disk()
	UserSettings.apply_audio()


func _on_music_slider_changed(v: float) -> void:
	UserSettings.music_volume = clampi(int(roundf(v)), 0, 100)
	if _settings_music_value:
		_settings_music_value.text = "%d%%" % UserSettings.music_volume
	UserSettings.save_to_disk()
	UserSettings.apply_audio()


func _populate_resolution_option() -> void:
	if _settings_res_option == null:
		return
	_settings_res_option.clear()
	for i: int in range(UserSettings.RESOLUTIONS.size()):
		_settings_res_option.add_item(UserSettings.resolution_label_at(i))


func _on_resolution_option_selected(index: int) -> void:
	UserSettings.resolution_index = clampi(index, 0, UserSettings.RESOLUTIONS.size() - 1)
	UserSettings.save_to_disk()
	UserSettings.apply_video()


func _on_settings_fs_gui_input(event: InputEvent) -> void:
	if not (event is InputEventMouseButton):
		return
	var mb := event as InputEventMouseButton
	if not mb.pressed:
		return
	var changed := false
	match mb.button_index:
		MOUSE_BUTTON_LEFT:
			UserSettings.fullscreen = not UserSettings.fullscreen
			changed = true
		MOUSE_BUTTON_RIGHT:
			UserSettings.fullscreen = false
			changed = true
		MOUSE_BUTTON_WHEEL_UP:
			UserSettings.fullscreen = true
			changed = true
		MOUSE_BUTTON_WHEEL_DOWN:
			UserSettings.fullscreen = false
			changed = true
	if not changed:
		return
	_persist_user_settings(false, true)
	var vp := get_viewport()
	if vp:
		vp.set_input_as_handled()


func _refresh_settings_labels() -> void:
	if _settings_master_slider:
		_settings_master_slider.set_value_no_signal(float(UserSettings.master_volume))
	if _settings_master_value:
		_settings_master_value.text = "%d%%" % UserSettings.master_volume
	if _settings_music_slider:
		_settings_music_slider.set_value_no_signal(float(UserSettings.music_volume))
	if _settings_music_value:
		_settings_music_value.text = "%d%%" % UserSettings.music_volume
	if _settings_res_option:
		var ri: int = clampi(UserSettings.resolution_index, 0, UserSettings.RESOLUTIONS.size() - 1)
		_settings_res_option.set_block_signals(true)
		_settings_res_option.select(ri)
		_settings_res_option.set_block_signals(false)
	if _settings_fullscreen_label:
		_settings_fullscreen_label.text = (
			"Fullscreen [ ENABLED ]" if UserSettings.fullscreen else "Fullscreen [ DISABLED ]"
		)
		_settings_fullscreen_label.add_theme_color_override(
			"font_color", _COL_CYAN400 if UserSettings.fullscreen else _COL_SLATE400
		)


func _modulate_fade_in() -> void:
	modulate.a = 0.0
	var tw := create_tween()
	tw.tween_property(self, "modulate:a", 1.0, 0.5).set_ease(Tween.EASE_OUT)
