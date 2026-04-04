extends MarginContainer

# GDD §9.3 top-right regulation counter; §4.1 colour zones and motion.

const BG := Color(0.039, 0.055, 0.078)
const BORDER := Color(0.165, 0.208, 0.271)
const COL_GREEN := Color(0.365, 0.749, 0.416)  # #5DBF6A
const COL_AMBER := Color(0.961, 0.651, 0.137)  # #F5A623
const COL_RED := Color(0.851, 0.290, 0.290)  # #D94A4A
const BORDER_STRESS := Color(0.851, 0.290, 0.290)

const TRACK_H := 14
const PANEL_PULSE_SEC := 1.0
const BAR_PULSE_SEC := 1.5

const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

var _panel: PanelContainer
var _panel_style: StyleBoxFlat
var _vbox: VBoxContainer
var _warning_label: Label
var _track_host: Control
var _track_bg: ColorRect
var _critical_track_label: Label
var _track_fill: ColorRect
var _track_ticks: Control
var _rate_label: Label
var _pct_label: Label

var _fill_base_colour: Color = COL_GREEN
var _pulse_time: float = 0.0


class TrackTicks extends Control:
	func _ready() -> void:
		mouse_filter = Control.MOUSE_FILTER_IGNORE
		queue_redraw()

	func _notification(what: int) -> void:
		if what == NOTIFICATION_RESIZED:
			queue_redraw()

	func _draw() -> void:
		var w: float = size.x
		var h: float = size.y
		if w <= 0.0 or h <= 0.0:
			return
		var c := Color(1.0, 1.0, 1.0, 0.2)
		for p in [0.2, 0.4, 0.6, 0.8, 1.0]:
			var x: float = w * p if p < 1.0 else w - 1.0
			draw_line(Vector2(x, 0.0), Vector2(x, h), c, 1.0)


func _ready() -> void:
	custom_minimum_size = Vector2(260, 0)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_tree()
	_refresh_from_state()
	EventBus.simulation_tick_completed.connect(_on_tick)
	EventBus.state_reset.connect(_on_state_reset)


func _process(delta: float) -> void:
	var reg: float = GameState.global_regulation
	_pulse_time += delta

	if reg >= 80.0:
		var ph: float = fmod(_pulse_time, PANEL_PULSE_SEC) / PANEL_PULSE_SEC
		var w: float = 0.5 - 0.5 * cos(ph * TAU)
		_panel_style.border_color = BORDER.lerp(BORDER_STRESS, w)
	else:
		_panel_style.border_color = BORDER

	if reg >= 70.0 and reg < 100.0:
		var ph2: float = fmod(_pulse_time, BAR_PULSE_SEC) / BAR_PULSE_SEC
		var a: float = 0.65 + 0.35 * (0.5 + 0.5 * sin(ph2 * TAU))
		_track_fill.color = Color(_fill_base_colour.r, _fill_base_colour.g, _fill_base_colour.b, a)
	elif reg >= 100.0:
		_track_fill.color = _fill_base_colour
	else:
		_track_fill.color = _fill_base_colour


func _build_tree() -> void:
	_panel = PanelContainer.new()
	_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_panel_style = StyleBoxFlat.new()
	_panel_style.bg_color = BG
	_panel_style.border_color = BORDER
	_panel_style.set_border_width_all(1)
	_panel_style.set_content_margin_all(12)
	_panel.add_theme_stylebox_override("panel", _panel_style)
	add_child(_panel)

	_vbox = VBoxContainer.new()
	_vbox.add_theme_constant_override("separation", 8)
	_panel.add_child(_vbox)

	var header := HBoxContainer.new()
	header.add_theme_constant_override("separation", 0)
	_vbox.add_child(header)

	var title := Label.new()
	title.text = "REGULATION"
	title.add_theme_font_override("font", FONT_BOLD)
	title.add_theme_font_size_override("font_size", 10)
	title.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header.add_child(title)

	_warning_label = Label.new()
	_warning_label.text = "⚠"
	_warning_label.visible = false
	_warning_label.add_theme_font_override("font", FONT_REGULAR)
	_warning_label.add_theme_font_size_override("font_size", 10)
	_warning_label.add_theme_color_override("font_color", COL_RED)
	header.add_child(_warning_label)

	_track_host = Control.new()
	_track_host.custom_minimum_size = Vector2(0, TRACK_H)
	_track_host.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_track_host.clip_contents = true
	_vbox.add_child(_track_host)

	_track_bg = ColorRect.new()
	_track_bg.set_anchors_preset(Control.PRESET_FULL_RECT)
	_track_bg.color = Color(0.06, 0.06, 0.06)
	_track_host.add_child(_track_bg)

	_critical_track_label = Label.new()
	_critical_track_label.text = "CRITICAL"
	_critical_track_label.visible = false
	_critical_track_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_critical_track_label.set_anchors_preset(Control.PRESET_FULL_RECT)
	_critical_track_label.add_theme_font_override("font", FONT_BOLD)
	_critical_track_label.add_theme_font_size_override("font_size", 11)
	_critical_track_label.add_theme_color_override("font_color", Color(COL_RED.r, COL_RED.g, COL_RED.b, 0.55))
	_critical_track_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_critical_track_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_track_host.add_child(_critical_track_label)

	_track_fill = ColorRect.new()
	_track_fill.position = Vector2.ZERO
	_track_fill.color = COL_GREEN
	_track_host.add_child(_track_fill)

	_track_ticks = TrackTicks.new()
	_track_ticks.set_anchors_preset(Control.PRESET_FULL_RECT)
	_track_host.add_child(_track_ticks)

	_track_host.resized.connect(_on_track_resized)

	var bottom := HBoxContainer.new()
	bottom.add_theme_constant_override("separation", 4)
	_vbox.add_child(bottom)

	_rate_label = Label.new()
	_rate_label.add_theme_font_override("font", FONT_BOLD)
	_rate_label.add_theme_font_size_override("font_size", 13)
	_rate_label.add_theme_color_override("font_color", Color(0.6, 0.6, 0.6))
	_rate_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bottom.add_child(_rate_label)

	_pct_label = Label.new()
	_pct_label.add_theme_font_override("font", FONT_BOLD)
	_pct_label.add_theme_font_size_override("font_size", 20)
	_pct_label.add_theme_color_override("font_color", Color.WHITE)
	bottom.add_child(_pct_label)


func _on_track_resized() -> void:
	_update_fill_width()


func _update_fill_width() -> void:
	var w: float = _track_host.size.x
	var h: float = _track_host.size.y
	if w <= 0.0:
		return
	var ceiling: float = maxf(GameState.regulation_ceiling, 0.001)
	var ratio: float = clampf(GameState.global_regulation / ceiling, 0.0, 1.0)
	_track_fill.size = Vector2(w * ratio, h)


func _set_fill_zone_colour(reg: float) -> void:
	if reg < 40.0:
		_fill_base_colour = COL_GREEN
	elif reg < 70.0:
		_fill_base_colour = COL_AMBER
	else:
		_fill_base_colour = COL_RED
	_track_fill.color = _fill_base_colour


func _refresh_from_state() -> void:
	var reg: float = GameState.global_regulation
	_set_fill_zone_colour(reg)
	_update_fill_width()
	_rate_label.text = "%+.1f / sec" % GameState.regulation_delta_per_sec
	_pct_label.text = "%d%%" % int(floor(reg))

	_warning_label.visible = reg >= 80.0
	_critical_track_label.visible = reg >= 100.0
	_panel_style.border_color = BORDER if reg < 80.0 else BORDER_STRESS


func _on_tick() -> void:
	_refresh_from_state()


func _on_state_reset() -> void:
	_pulse_time = 0.0
	_refresh_from_state()
