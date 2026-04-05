class_name RunHudEventPopup
extends Control

## GDD §5.9 — MAJOR / CRISIS modal: pause via GameState.game_speed, acknowledge to dismiss.

signal popup_queue_emptied

const _EventEngine := preload("res://scripts/systems/EventEngine.gd")

const CYAN := Color(0.0, 1.0, 0.8)
const ACCENT := Color(0.0, 0.667, 0.533)
const BG := Color(0.039, 0.055, 0.078)
const BORDER := Color(0.165, 0.208, 0.271)
const RED := Color(0.851, 0.290, 0.290)
const TEXT_DIM := Color(0.7, 0.72, 0.76)
const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

var _backdrop: ColorRect
var _flash: ColorRect
var _panel: PanelContainer
var _panel_style: StyleBoxFlat
var _header_type: Label
var _header_icon: Label
var _headline: Label
var _body: Label
var _aria_block: MarginContainer
var _aria_label: Label
var _ack_btn: Button
var _ack_sfx_player: AudioStreamPlayer

var _queue: Array[Dictionary] = []
var _saved_game_speed: float = 1.0
var _paused_by_this_popup: bool = false
var _flash_tween: Tween


func _ready() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)
	offset_left = 0.0
	offset_top = 0.0
	offset_right = 0.0
	offset_bottom = 0.0
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	visible = false
	_build_ui()
	_setup_ack_sfx_from_data()


func _load_ack_sfx_audio_stream(path: String) -> AudioStream:
	var res: Resource = load(path)
	if res != null:
		var as_stream: AudioStream = res as AudioStream
		if as_stream != null:
			return as_stream
	# Missing/corrupt .godot .sample: bypass ResourceLoader — read raw WAV bytes and decode (load_from_file is unreliable for some res:// cases).
	if not path.to_lower().ends_with(".wav"):
		return null
	var bytes: PackedByteArray = FileAccess.get_file_as_bytes(path)
	if bytes.is_empty():
		return null
	var wav: AudioStreamWAV = AudioStreamWAV.load_from_buffer(bytes)
	if wav == null:
		return null
	if is_zero_approx(wav.get_length()):
		return null
	return wav


## Binds acknowledge SFX from DataManager. Safe to call multiple times; retries at play time if still unbound.
func _bind_ack_sfx_stream_if_needed() -> bool:
	if not is_instance_valid(_ack_sfx_player):
		return false
	if _ack_sfx_player.stream != null:
		return true
	var path: String = DataManager.get_event_popup_acknowledge_sfx_path()
	if path.is_empty():
		return false
	var stream: AudioStream = _load_ack_sfx_audio_stream(path)
	if stream == null:
		push_warning("Event popup: could not load acknowledge SFX: %s" % path)
		return false
	_ack_sfx_player.stream = stream
	return true


func _setup_ack_sfx_from_data() -> void:
	_bind_ack_sfx_stream_if_needed()


func _play_ack_sfx() -> void:
	_bind_ack_sfx_stream_if_needed()
	if is_instance_valid(_ack_sfx_player) and _ack_sfx_player.stream != null:
		_ack_sfx_player.play()


func _build_ui() -> void:
	_backdrop = ColorRect.new()
	_backdrop.set_anchors_preset(Control.PRESET_FULL_RECT)
	_backdrop.offset_left = 0.0
	_backdrop.offset_top = 0.0
	_backdrop.offset_right = 0.0
	_backdrop.offset_bottom = 0.0
	_backdrop.color = Color(0.0, 0.0, 0.0, 0.78)
	_backdrop.mouse_filter = Control.MOUSE_FILTER_STOP
	add_child(_backdrop)

	_flash = ColorRect.new()
	_flash.set_anchors_preset(Control.PRESET_FULL_RECT)
	_flash.color = Color(RED.r, RED.g, RED.b, 0.0)
	_flash.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_flash)

	var centre := CenterContainer.new()
	centre.set_anchors_preset(Control.PRESET_FULL_RECT)
	centre.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(centre)

	_panel = PanelContainer.new()
	_panel.custom_minimum_size = Vector2(400, 200)
	_panel.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	_panel.mouse_filter = Control.MOUSE_FILTER_STOP
	centre.add_child(_panel)

	_panel_style = StyleBoxFlat.new()
	_panel_style.bg_color = Color(BG.r, BG.g, BG.b, 0.95)
	_panel_style.set_border_width_all(1)
	_panel_style.set_corner_radius_all(0)
	_panel_style.set_content_margin_all(0)
	_panel.add_theme_stylebox_override("panel", _panel_style)

	var root_v := VBoxContainer.new()
	root_v.add_theme_constant_override("separation", 0)
	_panel.add_child(root_v)

	var header := HBoxContainer.new()
	header.add_theme_constant_override("separation", 12)
	header.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var header_margin := MarginContainer.new()
	header_margin.add_theme_constant_override("margin_left", 24)
	header_margin.add_theme_constant_override("margin_right", 24)
	header_margin.add_theme_constant_override("margin_top", 12)
	header_margin.add_theme_constant_override("margin_bottom", 12)
	header_margin.add_child(header)
	root_v.add_child(header_margin)

	_header_type = Label.new()
	_header_type.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_header_type.add_theme_font_override("font", FONT_BOLD)
	_header_type.add_theme_font_size_override("font_size", 11)
	header.add_child(_header_type)

	_header_icon = Label.new()
	_header_icon.add_theme_font_override("font", FONT_BOLD)
	_header_icon.add_theme_font_size_override("font_size", 18)
	header.add_child(_header_icon)

	var sep := HSeparator.new()
	sep.add_theme_constant_override("separation", 0)
	root_v.add_child(sep)

	var body_margin := MarginContainer.new()
	body_margin.add_theme_constant_override("margin_left", 32)
	body_margin.add_theme_constant_override("margin_right", 32)
	body_margin.add_theme_constant_override("margin_top", 24)
	body_margin.add_theme_constant_override("margin_bottom", 16)
	body_margin.custom_minimum_size.x = 520
	root_v.add_child(body_margin)

	var body_v := VBoxContainer.new()
	body_v.add_theme_constant_override("separation", 16)
	body_margin.add_child(body_v)

	_headline = Label.new()
	_headline.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_headline.add_theme_font_override("font", FONT_BOLD)
	_headline.add_theme_font_size_override("font_size", 26)
	_headline.add_theme_color_override("font_color", Color.WHITE)
	body_v.add_child(_headline)

	_body = Label.new()
	_body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_body.add_theme_font_override("font", FONT_REGULAR)
	_body.add_theme_font_size_override("font_size", 13)
	_body.add_theme_color_override("font_color", TEXT_DIM)
	body_v.add_child(_body)

	_aria_block = MarginContainer.new()
	_aria_block.add_theme_constant_override("margin_top", 8)
	var aria_panel := PanelContainer.new()
	var aria_st := StyleBoxFlat.new()
	aria_st.bg_color = Color(0, 0, 0, 0.35)
	aria_st.set_border_width_all(1)
	aria_st.border_color = BORDER
	aria_st.set_content_margin_all(12)
	aria_panel.add_theme_stylebox_override("panel", aria_st)
	_aria_block.add_child(aria_panel)
	_aria_label = Label.new()
	_aria_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_aria_label.add_theme_font_override("font", FONT_REGULAR)
	_aria_label.add_theme_font_size_override("font_size", 12)
	_aria_label.add_theme_color_override("font_color", ACCENT)
	aria_panel.add_child(_aria_label)
	body_v.add_child(_aria_block)

	var footer := MarginContainer.new()
	footer.add_theme_constant_override("margin_left", 32)
	footer.add_theme_constant_override("margin_right", 32)
	footer.add_theme_constant_override("margin_top", 8)
	footer.add_theme_constant_override("margin_bottom", 24)
	root_v.add_child(footer)

	var footer_row := HBoxContainer.new()
	footer_row.alignment = BoxContainer.ALIGNMENT_END
	footer.add_child(footer_row)

	_ack_btn = Button.new()
	_ack_btn.text = "ACKNOWLEDGE"
	_ack_btn.focus_mode = Control.FOCUS_NONE
	_ack_btn.add_theme_font_override("font", FONT_BOLD)
	_ack_btn.add_theme_font_size_override("font_size", 11)
	_ack_btn.pressed.connect(_on_ack_pressed)
	footer_row.add_child(_ack_btn)

	_ack_sfx_player = AudioStreamPlayer.new()
	_ack_sfx_player.bus = &"SFX"
	add_child(_ack_sfx_player)


## Called from RunHud (single EventBus.event_activated subscription).
func on_event_activated(event_id: String, tier: int, popup_data: Dictionary) -> void:
	if tier != _EventEngine.TIER_MAJOR and tier != _EventEngine.TIER_CRISIS:
		return
	var entry: Dictionary = {
		"id": event_id,
		"tier": tier,
		"data": popup_data,
	}
	_queue.append(entry)
	if not visible:
		_open_first_in_queue()


func _open_first_in_queue() -> void:
	if _queue.is_empty():
		return
	if GameState.game_speed > 0.0:
		_saved_game_speed = GameState.game_speed
		GameState.game_speed = 0.0
		_paused_by_this_popup = true
	else:
		_paused_by_this_popup = false

	visible = true
	mouse_filter = Control.MOUSE_FILTER_STOP
	_apply_entry(_queue[0])


func _apply_entry(entry: Dictionary) -> void:
	var tier: int = int(entry.get("tier", _EventEngine.TIER_MINOR))
	if tier != _EventEngine.TIER_CRISIS:
		_kill_flash_tween()
	var data: Dictionary = entry.get("data", {}) as Dictionary
	var headline: String = str(data.get("popup_headline", "")).strip_edges()
	var body: String = str(data.get("popup_body", "")).strip_edges()
	var aria_raw: Variant = data.get("aria_dialogue", null)
	var aria: String = ""
	if aria_raw != null:
		aria = str(aria_raw).strip_edges()

	_headline.text = headline if not headline.is_empty() else "—"
	_body.text = body
	if aria.is_empty():
		_aria_block.visible = false
	else:
		_aria_block.visible = true
		_aria_label.text = "ARIA // " + aria

	if tier == _EventEngine.TIER_CRISIS:
		_apply_crisis_chrome()
		_play_crisis_flash()
	else:
		_apply_major_chrome()


func _apply_major_chrome() -> void:
	_header_type.text = "SYS.NOTICE // MAJOR EVENT"
	_header_type.add_theme_color_override("font_color", CYAN)
	_header_icon.text = "ℹ"
	_header_icon.add_theme_color_override("font_color", CYAN)
	_panel_style.border_color = Color(CYAN.r, CYAN.g, CYAN.b, 0.5)
	_panel_style.bg_color = Color(BG.r, BG.g, BG.b, 0.95)
	_panel_style.shadow_color = Color(CYAN.r, CYAN.g, CYAN.b, 0.12)
	_panel_style.shadow_size = 12
	_style_ack_button(true)


func _apply_crisis_chrome() -> void:
	_header_type.text = "SYS.WARN // CRITICAL CRISIS"
	_header_type.add_theme_color_override("font_color", RED)
	_header_icon.text = "⚠"
	_header_icon.add_theme_color_override("font_color", RED)
	_panel_style.border_color = RED
	_panel_style.bg_color = Color(BG.r, BG.g, BG.b, 0.95)
	_panel_style.shadow_color = Color(RED.r, RED.g, RED.b, 0.35)
	_panel_style.shadow_size = 18
	_style_ack_button(false)


func _style_ack_button(major: bool) -> void:
	var normal := StyleBoxFlat.new()
	normal.set_border_width_all(1)
	normal.set_content_margin_all(10)
	var hover := StyleBoxFlat.new()
	hover.set_border_width_all(1)
	hover.set_content_margin_all(10)
	if major:
		normal.bg_color = Color(0, 0, 0, 0.4)
		normal.border_color = CYAN
		normal.shadow_color = Color(CYAN.r, CYAN.g, CYAN.b, 0.2)
		normal.shadow_size = 6
		_ack_btn.add_theme_color_override("font_color", CYAN)
		_ack_btn.add_theme_color_override("font_hover_color", BG)
		hover.bg_color = CYAN
		hover.border_color = CYAN
	else:
		normal.bg_color = Color(0, 0, 0, 0.45)
		normal.border_color = RED
		normal.shadow_color = Color(RED.r, RED.g, RED.b, 0.25)
		normal.shadow_size = 8
		_ack_btn.add_theme_color_override("font_color", RED)
		_ack_btn.add_theme_color_override("font_hover_color", Color.WHITE)
		hover.bg_color = RED
		hover.border_color = RED
	_ack_btn.add_theme_stylebox_override("normal", normal)
	_ack_btn.add_theme_stylebox_override("hover", hover)
	_ack_btn.add_theme_stylebox_override("pressed", hover)
	_ack_btn.add_theme_stylebox_override("focus", normal)


func _play_crisis_flash() -> void:
	_kill_flash_tween()
	_flash.color = Color(RED.r, RED.g, RED.b, 0.0)
	_flash_tween = create_tween()
	_flash_tween.set_loops(3)
	var set_flash_a := func(alpha: float) -> void:
		_flash.color = Color(RED.r, RED.g, RED.b, alpha)
	_flash_tween.tween_method(set_flash_a, 0.0, 0.38, 0.12)
	_flash_tween.tween_method(set_flash_a, 0.38, 0.0, 0.22)


func _kill_flash_tween() -> void:
	if _flash_tween != null and _flash_tween.is_valid():
		_flash_tween.kill()
	_flash_tween = null
	if is_instance_valid(_flash):
		_flash.color = Color(RED.r, RED.g, RED.b, 0.0)


func acknowledge_top() -> void:
	_on_ack_pressed()


func _on_ack_pressed() -> void:
	if _queue.is_empty():
		return
	_play_ack_sfx()
	var event_id: String = str(_queue[0].get("id", ""))
	EventBus.event_popup_dismissed.emit(event_id)
	_queue.remove_at(0)
	if _queue.is_empty():
		_close_overlay()
	else:
		_apply_entry(_queue[0])


func _close_overlay() -> void:
	_kill_flash_tween()
	visible = false
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	if _paused_by_this_popup:
		GameState.game_speed = _saved_game_speed
	_paused_by_this_popup = false
	popup_queue_emptied.emit()


func on_state_reset() -> void:
	_queue.clear()
	_kill_flash_tween()
	if visible:
		visible = false
		mouse_filter = Control.MOUSE_FILTER_IGNORE
	_paused_by_this_popup = false
