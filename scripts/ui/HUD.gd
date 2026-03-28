extends CanvasLayer

# --- Regulation HUD (WBS §6.2, GDD §4.1) ---
@onready var _reg_meter: Control = $TopCenterIntelPanel/IntelMargin/IntelCol/RegulationSection/RegulationMeter
@onready var _reg_fill: ColorRect = $TopCenterIntelPanel/IntelMargin/IntelCol/RegulationSection/RegulationMeter/MeterFill
@onready var _reg_value_label: Label = $TopCenterIntelPanel/IntelMargin/IntelCol/RegulationSection/RegulationHeaderRow/RegulationValueLabel
@onready var CriticalOverlay: Control = $CriticalOverlay
@onready var _event_popup_manager: EventPopupManager = $EventPopupManager

@onready var _cp_panel: Control = $CPPanel
@onready var _top_intel: PanelContainer = $TopCenterIntelPanel
@onready var _cp_total_label: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPTotalLabel
@onready var _cp_rate_hover: Control = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover
@onready var _cp_rate_label: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPRateStack/CPRateLabel
@onready var _cp_gen_tooltip: PanelContainer = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip
@onready var _tooltip_base_value: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip/TooltipMargin/TooltipVBox/TooltipBaseRow/TooltipBaseValue
@onready var _tooltip_total_value: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip/TooltipMargin/TooltipVBox/TooltipTotalRow/TooltipTotalValue
@onready var _tooltip_mult_value: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip/TooltipMargin/TooltipVBox/TooltipMultRow/TooltipMultValue
@onready var _tooltip_actual_value: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip/TooltipMargin/TooltipVBox/TooltipActualRow/TooltipActualValue
@onready var _sector_rows: VBoxContainer = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateHover/CPGenTooltip/TooltipMargin/TooltipVBox/SectorIndent/SectorStripe/CPSectorRows

@onready var _pause_button: Button = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/PauseButton
@onready var _speed1_button: Button = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed1Button
@onready var _speed2_button: Button = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed2Button
@onready var _speed3_button: Button = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed3Button
@onready var _pause_icon: TextureRect = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/PauseButton/PauseIconCenter/PauseIcon
@onready var _play_icon: TextureRect = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed1Button/PlayIconCenter/PlayIcon
@onready var _fast_icon: TextureRect = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed2Button/FastIconCenter/FastIcon
@onready var _speed3_ff1: TextureRect = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed3Button/Center/DoubleFF/FF1
@onready var _speed3_ff2: TextureRect = $SpeedControls/SpeedPanel/SpeedMargin/SpeedButtons/Speed3Button/Center/DoubleFF/FF2
@onready var _settings_button: Button = $SpeedControls/SettingsGearPanel/SettingsGearMargin/SettingsButton
@onready var _settings_icon: TextureRect = $SpeedControls/SettingsGearPanel/SettingsGearMargin/SettingsButton/SettingsIconCenter/SettingsIcon

# wireframe.jsx speed buttons — Tailwind slate / cyan / amber
const COLOR_SLATE_400 := Color(0.58, 0.64, 0.72, 1.0)
const COLOR_CYAN_400 := Color(0.133, 0.827, 0.933, 1.0)
const COLOR_AMBER_400 := Color(0.984, 0.749, 0.141, 1.0)
# Countermeasures button (wireframe.jsx Defense column: slate → amber on hover)
const COLOR_CM_SLATE_ICON := Color(0.58, 0.64, 0.72, 1.0)
const COLOR_CM_AMBER_ICON := Color(0.96, 0.62, 0.04, 1.0)
const COLOR_CM_SLATE_CAPTION := Color(0.45, 0.52, 0.62, 1.0)
const COLOR_CM_AMBER_CAPTION := Color(0.96, 0.78, 0.55, 1.0)
# World Data button (wireframe.jsx left column: slate → blue on hover)
const COLOR_WORLD_SLATE_ICON := Color(0.58, 0.64, 0.72, 1.0)
const COLOR_WORLD_BLUE_ICON := Color(0.376, 0.647, 0.98, 1.0)
const COLOR_WORLD_SLATE_CAPTION := Color(0.45, 0.52, 0.62, 1.0)
const COLOR_WORLD_BLUE_CAPTION := Color(0.58, 0.77, 0.99, 1.0)

var _sb_speed_idle: StyleBoxFlat
var _sb_speed_hover: StyleBoxFlat
var _sb_speed_active_cyan: StyleBoxFlat
var _sb_speed_active_amber: StyleBoxFlat
var _last_tree_paused: bool = false

# Constants from GDD §4.1
const ZONE_GREEN_MAX   := 40.0
const ZONE_AMBER_MAX   := 70.0
const ZONE_RED_MAX     := 100.0
const ZONE_DEEP_MAX    := 115.0
const SPIKE_THRESHOLD  := 5.0
const FLASH_DURATION   := 0.2
const PULSE_PERIOD     := 1.5

const COLOR_GREEN      := Color("00c853")
const COLOR_AMBER      := Color("ffab00")
const COLOR_RED        := Color("d50000")
const COLOR_DEEP_RED   := Color("7f0000")

const TICKER_INTERVAL_SEC: float = 5.0
const TICKER_FONT_SIZE: int = 12             # GDD §9.3
const TICKER_BG_COLOUR: Color = Color(0, 0, 0, 0.8)

const TICKER_FONT_COLOURS: Array = [
	Color("#CCDDFF"),  # Stage 1
	Color("#CCDDFF"),  # Stage 2
	Color("#AACCCC"),  # Stage 3
	Color("#00FF88"),  # Stage 4
	Color("#00FF88"),  # Stage 5
]
const TICKER_BG_OPACITIES: Array = [
	0.70,  # Stage 1
	0.70,  # Stage 2
	0.80,  # Stage 3
	0.90,  # Stage 4
	0.90,  # Stage 5
]
const TICKER_DIVIDERS: Array = [
	"◆",  # Stage 1
	"◆",  # Stage 2
	"▸",  # Stage 3
	"█",  # Stage 4
	"█",  # Stage 5
]

@onready var _ticker_timer: Timer = $TickerTimer
@onready var _ticker_line: HBoxContainer = $TopCenterIntelPanel/IntelMargin/IntelCol/TickerSection/TickerViewport/TickerLine
@onready var _ticker_headline: Label = $TopCenterIntelPanel/IntelMargin/IntelCol/TickerSection/TickerViewport/TickerLine/TickerHeadline
@onready var _status_bar: Control = $BottomDashboard/BottomDashboardCol/StatusStrip/StatusBarMargin/StatusBar
@onready var _pause_menu: CanvasLayer = $PauseMenu
@onready var _upgrade_panel: Control = $UpgradePanel
@onready var _upgrades_button: Button = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarCenter/UpgradesButton
@onready var _upgrades_hover_glow: TextureRect = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarCenter/UpgradesButton/HoverGlow
@onready var _countermeasures_button: Button = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarRight/RightBarAlign/CountermeasuresButton
@onready var _cm_icon: TextureRect = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarRight/RightBarAlign/CountermeasuresButton/CmBtnLayout/CmBtnContent/ShieldIcon
@onready var _cm_caption: Label = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarRight/RightBarAlign/CountermeasuresButton/CmBtnLayout/CmBtnContent/CmCaption
@onready var _world_button: Button = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarLeft/LeftBarAlign/WorldButton
@onready var _world_icon: TextureRect = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarLeft/LeftBarAlign/WorldButton/WorldBtnLayout/WorldBtnContent/GlobeIcon
@onready var _world_caption: Label = $BottomDashboard/BottomDashboardCol/MainBottomBar/BottomBarRow/BottomBarLeft/LeftBarAlign/WorldButton/WorldBtnLayout/WorldBtnContent/WorldCaption
@onready var _world_data_panel: Control = $WorldDataLayer/WorldDataPanel
@onready var _country_detail_panel: Control = $CountryDetailLayer/CountryDetailPanel

var _sb_world_normal: StyleBoxFlat
var _sb_world_hover: StyleBoxFlat

var _prev_regulation       : float = 0.0
var _last_regulation_for_rate : float = 0.0
var _pulse_tween           : Tween = null
var _is_pulsing            : bool  = false
var _flash_tween           : Tween = null
var _ticker_items: Array[String] = []
var _ticker_index: int = 0
var _ticker_anim_tween: Tween = null
var _upgrade_hover_tween: Tween = null

const UPGRADE_HOVER_GLOW_SEC: float = 0.25
const CP_TOOLTIP_FADE_SEC: float = 0.12
## CP card is top-left; TopCenterIntelPanel must start to its right (scene used fixed 280px — too wide CP overlapped).
const CP_PANEL_PAD := Vector2(16, 12)
const CP_PANEL_MIN_W := 200.0
## Max width keeps CP right edge ≤ ~280px from screen left (16 + 264), clear of the center column default gutter.
const CP_PANEL_MAX_W := 264.0
const CP_PANEL_INTEL_GAP := 8.0

var _cp_tooltip_tween: Tween = null
var _cp_tooltip_visible: bool = false

func _ready() -> void:
	EventBus.synergy_unlocked.connect(_on_synergy_unlocked)
	GameState.regulation_changed.connect(_on_regulation_changed)
	EventBus.minor_event_fired.connect(_on_minor_event_fired)
	EventBus.event_activated.connect(_on_event_activated_ticker)
	EventBus.tone_changed.connect(_apply_ticker_stage_style)

	GameState.cp_changed.connect(_on_cp_changed)
	GameState.cp_per_sec_changed.connect(_on_cp_per_sec_changed)
	GameState.game_speed_changed.connect(_on_game_speed_changed)

	_init_speed_button_styles()
	_last_tree_paused = get_tree().paused
	_unique_speed_icon_materials()
	if is_instance_valid(_settings_icon) and _settings_icon.material != null:
		_settings_icon.material = _settings_icon.material.duplicate()
	if is_instance_valid(_cm_icon) and _cm_icon.material != null:
		_cm_icon.material = _cm_icon.material.duplicate()
	if is_instance_valid(_world_icon) and _world_icon.material != null:
		_world_icon.material = _world_icon.material.duplicate()

	_pause_button.pressed.connect(_on_pause_pressed)
	_speed1_button.pressed.connect(func(): _set_game_speed(1.0))
	_speed2_button.pressed.connect(func(): _set_game_speed(2.0))
	_speed3_button.pressed.connect(func(): _set_game_speed(3.0))
	_settings_button.pressed.connect(_on_settings_pressed)
	if is_instance_valid(_upgrades_button):
		_upgrades_button.pressed.connect(_on_upgrades_pressed)
		_upgrades_button.mouse_entered.connect(_on_upgrades_mouse_hover.bind(true))
		_upgrades_button.mouse_exited.connect(_on_upgrades_mouse_hover.bind(false))
	if is_instance_valid(_countermeasures_button):
		_countermeasures_button.mouse_entered.connect(_on_countermeasures_hover.bind(true))
		_countermeasures_button.mouse_exited.connect(_on_countermeasures_hover.bind(false))
	if is_instance_valid(_world_button):
		_world_button.pressed.connect(_on_world_pressed)
		_world_button.mouse_entered.connect(_on_world_hover.bind(true))
		_world_button.mouse_exited.connect(_on_world_hover.bind(false))
		_sb_world_normal = _world_button.get_theme_stylebox(&"normal") as StyleBoxFlat
		_sb_world_hover = _world_button.get_theme_stylebox(&"hover") as StyleBoxFlat
	if is_instance_valid(_world_data_panel):
		_world_data_panel.open_state_changed.connect(_on_world_data_open_state_changed)

	_on_cp_changed(GameState.cp)
	_on_cp_per_sec_changed(GameState.cp_per_sec)
	if is_instance_valid(_cp_rate_hover):
		_cp_rate_hover.mouse_entered.connect(_on_cp_rate_hover_entered)
		_cp_rate_hover.mouse_exited.connect(_on_cp_rate_hover_exited)
		_cp_rate_hover.resized.connect(_on_cp_rate_hover_resized)
	if is_instance_valid(_cp_gen_tooltip):
		_cp_gen_tooltip.visible = false
		_cp_gen_tooltip.modulate.a = 1.0
	_refresh_speed_buttons_visual()
	_refresh_upgrades_button_visual()
	_refresh_world_button_visual(false)

	_apply_ticker_stage_style(GameState.get_tone_stage())
	_update_regulation_bar(GameState.regulation)
	_ticker_timer.wait_time = TICKER_INTERVAL_SEC
	_ticker_timer.timeout.connect(_on_ticker_timer_timeout)
	if not _ticker_items.is_empty():
		_show_ticker_item(_ticker_index, false)
	_ticker_timer.start()

	if not get_viewport().size_changed.is_connected(_on_viewport_size_changed):
		get_viewport().size_changed.connect(_on_viewport_size_changed)


func _on_viewport_size_changed() -> void:
	_refresh_cp_panel_size()


func _on_upgrades_pressed() -> void:
	if not is_instance_valid(_upgrade_panel):
		return
	var was_open: bool = false
	if _upgrade_panel.has_method("is_panel_open"):
		was_open = bool(_upgrade_panel.call("is_panel_open"))
	if _upgrade_panel.has_method("toggle_panel"):
		_upgrade_panel.call("toggle_panel")
	_refresh_upgrades_button_visual()
	## Wireframe: opening upgrades closes World Data and country detail.
	if not was_open and _upgrade_panel.has_method("is_panel_open") and bool(_upgrade_panel.call("is_panel_open")):
		if is_instance_valid(_world_data_panel):
			_world_data_panel.close_if_open()
		if is_instance_valid(_country_detail_panel) and _country_detail_panel.has_method("close"):
			_country_detail_panel.call("close")

func _on_countermeasures_hover(is_hover: bool) -> void:
	if not is_instance_valid(_cm_icon) or not is_instance_valid(_cm_caption):
		return
	var ic: Color = COLOR_CM_AMBER_ICON if is_hover else COLOR_CM_SLATE_ICON
	var cc: Color = COLOR_CM_AMBER_CAPTION if is_hover else COLOR_CM_SLATE_CAPTION
	_set_icon_shader_tint(_cm_icon, ic)
	_cm_caption.add_theme_color_override(&"font_color", cc)

func _on_world_hover(is_hover: bool) -> void:
	if not is_instance_valid(_world_icon) or not is_instance_valid(_world_caption):
		return
	if is_instance_valid(_world_data_panel) and _world_data_panel.is_open():
		_refresh_world_button_visual(true)
		return
	var ic: Color = COLOR_WORLD_BLUE_ICON if is_hover else COLOR_WORLD_SLATE_ICON
	var cc: Color = COLOR_WORLD_BLUE_CAPTION if is_hover else COLOR_WORLD_SLATE_CAPTION
	_set_icon_shader_tint(_world_icon, ic)
	_world_caption.add_theme_color_override(&"font_color", cc)

func _on_world_pressed() -> void:
	if is_instance_valid(_world_data_panel):
		_world_data_panel.toggle()
	EventBus.world_data_toggle_requested.emit()

func _on_world_data_open_state_changed(is_open: bool) -> void:
	_refresh_world_button_visual(is_open)


func _refresh_world_button_visual(is_open: bool) -> void:
	if not is_instance_valid(_world_button) or not is_instance_valid(_world_icon) or not is_instance_valid(_world_caption):
		return
	if is_open:
		_set_icon_shader_tint(_world_icon, COLOR_WORLD_BLUE_ICON)
		_world_caption.add_theme_color_override(&"font_color", COLOR_WORLD_BLUE_CAPTION)
		if _sb_world_hover != null:
			for st: StringName in [&"normal", &"hover", &"pressed", &"focus"]:
				_world_button.add_theme_stylebox_override(st, _sb_world_hover)
	else:
		_set_icon_shader_tint(_world_icon, COLOR_WORLD_SLATE_ICON)
		_world_caption.add_theme_color_override(&"font_color", COLOR_WORLD_SLATE_CAPTION)
		if _sb_world_normal != null:
			_world_button.add_theme_stylebox_override(&"normal", _sb_world_normal)
		if _sb_world_hover != null:
			_world_button.add_theme_stylebox_override(&"hover", _sb_world_hover)
			_world_button.add_theme_stylebox_override(&"pressed", _sb_world_hover)
			_world_button.add_theme_stylebox_override(&"focus", _sb_world_normal)

func _on_upgrades_mouse_hover(is_hovering: bool) -> void:
	if not is_instance_valid(_upgrades_hover_glow):
		return
	if _upgrade_hover_tween != null and _upgrade_hover_tween.is_running():
		_upgrade_hover_tween.kill()
	_upgrade_hover_tween = create_tween().set_ease(Tween.EASE_OUT).set_trans(Tween.TRANS_CUBIC)
	var target_alpha: float = 1.0 if is_hovering else 0.0
	_upgrade_hover_tween.tween_property(_upgrades_hover_glow, "modulate:a", target_alpha, UPGRADE_HOVER_GLOW_SEC)

func _refresh_upgrades_button_visual() -> void:
	# UpgradePanel tracks its own open/closed state internally; keep the toggle button aligned.
	if not is_instance_valid(_upgrades_button) or not is_instance_valid(_upgrade_panel):
		return
	var is_open := false
	if _upgrade_panel.get("visible") == true:
		# When opening, UpgradePanel.show() happens immediately; when closing, hide() is delayed by tween.
		# Treat "visible" as the source of truth for UI state.
		is_open = true
	_upgrades_button.button_pressed = is_open

func _process(delta: float) -> void:
	var p := get_tree().paused
	if p != _last_tree_paused:
		_last_tree_paused = p
		_refresh_speed_buttons_visual()
		if _cp_tooltip_visible:
			_refresh_cp_tooltip()

	if delta > 0.0:
		var current := GameState.regulation
		var rate := (current - _last_regulation_for_rate) / delta
		_reg_value_label.text = "%.1f%%  (%s%.2f%%/s)" % [
			current,
			"+" if rate >= 0.0 else "",
			rate
		]
	_last_regulation_for_rate = GameState.regulation

func _on_regulation_changed(new_value: float) -> void:
	if (new_value - _prev_regulation) >= SPIKE_THRESHOLD:
		_flash_bar()
	_prev_regulation = new_value
	_update_regulation_bar(new_value)

func _update_regulation_bar(value: float) -> void:
	var frac := clampf(value / ZONE_DEEP_MAX, 0.0, 1.0)
	var w := maxf(0.0, _reg_meter.size.x * frac)
	_reg_fill.size = Vector2(w, _reg_meter.size.y)

	var fill_color: Color
	if value <= ZONE_GREEN_MAX:
		fill_color = COLOR_GREEN
	elif value <= ZONE_AMBER_MAX:
		fill_color = COLOR_AMBER
	elif value <= ZONE_RED_MAX:
		fill_color = COLOR_RED
	else:
		fill_color = COLOR_DEEP_RED
	_reg_fill.color = fill_color

	if value >= ZONE_AMBER_MAX and not _is_pulsing:
		_start_pulse()
	elif value < ZONE_AMBER_MAX and _is_pulsing:
		_stop_pulse()
	CriticalOverlay.visible = (value >= ZONE_RED_MAX)

func _flash_bar() -> void:
	if _flash_tween and _flash_tween.is_valid():
		_flash_tween.kill()
	_reg_fill.modulate = Color(2, 2, 2, 1)
	_flash_tween = create_tween()
	_flash_tween.tween_property(_reg_fill, "modulate", Color.WHITE, FLASH_DURATION)

func _start_pulse() -> void:
	_is_pulsing = true
	if _pulse_tween and _pulse_tween.is_valid():
		_pulse_tween.kill()
	_pulse_tween = create_tween()
	_pulse_tween.set_loops(0)
	_pulse_tween.tween_property(_reg_fill, "modulate", Color(1, 1, 1, 0.35), PULSE_PERIOD * 0.5).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_SINE)
	_pulse_tween.tween_property(_reg_fill, "modulate", Color.WHITE, PULSE_PERIOD * 0.5).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_SINE)

func _stop_pulse() -> void:
	_is_pulsing = false
	if _pulse_tween and _pulse_tween.is_valid():
		_pulse_tween.kill()
	_pulse_tween = null
	_reg_fill.modulate = Color.WHITE

func _on_synergy_unlocked(_synergy_id: String, synergy_name: String) -> void:
	_show_synergy_toast(synergy_name)

func _show_synergy_toast(synergy_name: String) -> void:
	var label := Label.new()
	label.text = "SYNERGY UNLOCKED: " + synergy_name
	label.anchor_left   = 0.5
	label.anchor_right  = 0.5
	label.anchor_top    = 0.05
	label.anchor_bottom = 0.05
	label.offset_left   = -200.0
	label.offset_right  =  200.0
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	add_child(label)

	var t := Timer.new()
	t.one_shot  = true
	t.wait_time = 3.0
	label.add_child(t)
	t.timeout.connect(func(): label.queue_free())
	t.start()

## Enqueue a headline string into the ticker.
## Called by event signal handlers.
func _enqueue_ticker(headline: String) -> void:
	_ticker_items.append(headline)
	if _ticker_items.size() == 1:
		_ticker_index = 0
		_show_ticker_item(_ticker_index, true)

## Apply stage-appropriate colours to ticker elements. GDD §9.3.
func _apply_ticker_stage_style(stage: int) -> void:
	var idx: int = clampi(stage - 1, 0, 4)
	_ticker_headline.add_theme_color_override("font_color", TICKER_FONT_COLOURS[idx])
	_ticker_headline.add_theme_font_size_override("font_size", TICKER_FONT_SIZE)

## Receives MINOR event signal — feeds ticker_text into scroll queue.
func _on_minor_event_fired(event_id: String) -> void:
	var event_data: Dictionary = DataManager.get_event(event_id)
	if event_data.is_empty():
		return
	var ticker_text: String = event_data.get("ticker_text", "")
	if not ticker_text.is_empty():
		_enqueue_ticker(ticker_text)

## Receives MAJOR/CRISIS event_activated — feeds ticker_text simultaneously with popup.
## GDD §9.3: major/crisis headlines appear in ticker at the same time as their popup card.
func _on_event_activated_ticker(event_id: String, event_data: Dictionary) -> void:
	var ticker_text: String = event_data.get("ticker_text", "")
	if not ticker_text.is_empty():
		_enqueue_ticker(ticker_text)

func _on_ticker_timer_timeout() -> void:
	if _ticker_items.is_empty():
		return
	_ticker_index = (_ticker_index + 1) % _ticker_items.size()
	_show_ticker_item(_ticker_index, true)

func _show_ticker_item(idx: int, animate: bool) -> void:
	if _ticker_items.is_empty():
		_ticker_headline.text = ""
		return

	_ticker_headline.text = _ticker_items[clampi(idx, 0, _ticker_items.size() - 1)]

	if not animate:
		_ticker_line.position.y = 0.0
		_ticker_line.modulate = Color(1, 1, 1, 1)
		return

	if _ticker_anim_tween and _ticker_anim_tween.is_valid():
		_ticker_anim_tween.kill()

	# Slide-up + fade-in like the React wireframe
	var h := maxf(16.0, _ticker_line.size.y)
	_ticker_line.position.y = h
	_ticker_line.modulate = Color(1, 1, 1, 0.0)
	_ticker_anim_tween = create_tween()
	_ticker_anim_tween.set_parallel(true)
	_ticker_anim_tween.tween_property(_ticker_line, "position:y", 0.0, 0.5).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	_ticker_anim_tween.tween_property(_ticker_line, "modulate:a", 1.0, 0.5).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func show_aria_final(type: String) -> void:
	_status_bar.show_final_message(type)

func show_aria_pause(stage: int) -> void:
	_status_bar.show_pause_message(stage)

func clear_aria_pause() -> void:
	_status_bar.clear_pause_message()

func _on_cp_changed(new_value: float) -> void:
	_cp_total_label.text = "%s" % comma_format(floori(new_value))
	_refresh_cp_panel_size()

func _on_cp_per_sec_changed(new_value: float) -> void:
	if is_instance_valid(_cp_rate_label):
		_cp_rate_label.text = "+%.1f/s" % new_value
	if _cp_tooltip_visible:
		_refresh_cp_tooltip()
	_refresh_cp_panel_size()

func _refresh_cp_panel_size() -> void:
	if not is_instance_valid(_cp_panel):
		return
	# Defer one frame so Label/LabelSettings and HBox min sizes are final; then add slack for glow.
	call_deferred("_sync_cp_panel_rect")


func _sync_cp_panel_rect() -> void:
	if not is_instance_valid(_cp_panel):
		return
	_cp_panel.queue_sort()
	_cp_panel.reset_size()
	var min_size: Vector2 = _cp_panel.get_combined_minimum_size()
	print("TEST - CPRatePad Min Size: ", _cp_panel.get_node("CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad").get_minimum_size())
	print("TEST - CPRateHover Min Size: ", _cp_rate_hover.get_minimum_size())
	# get_combined_minimum_size() under-counts Label + LabelSettings glow slightly; pad stays modest to avoid covering the intel strip.
	min_size += CP_PANEL_PAD
	min_size.x = clampf(min_size.x, CP_PANEL_MIN_W, CP_PANEL_MAX_W)
	# CPPanel is top-left anchored; offsets are absolute edges.
	_cp_panel.offset_right = _cp_panel.offset_left + min_size.x
	_cp_panel.offset_bottom = _cp_panel.offset_top + min_size.y
	if is_instance_valid(_top_intel):
		_top_intel.offset_left = _cp_panel.offset_right + CP_PANEL_INTEL_GAP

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

func _on_pause_pressed() -> void:
	if not is_instance_valid(_pause_menu):
		return
	if get_tree().paused:
		if _pause_menu.has_method("close_pause"):
			_pause_menu.call("close_pause")
	else:
		if _pause_menu.has_method("open_pause"):
			_pause_menu.call("open_pause")
	_refresh_speed_buttons_visual()

func _on_settings_pressed() -> void:
	if is_instance_valid(_pause_menu) and _pause_menu.has_method("open_pause"):
		_pause_menu.open_pause(true)

func _set_game_speed(speed: float) -> void:
	if is_instance_valid(_pause_menu) and get_tree().paused and _pause_menu.has_method("close_pause"):
		_pause_menu.call("close_pause")
	GameState.game_speed = speed
	Engine.time_scale = GameState.game_speed

func _on_game_speed_changed(_value: float) -> void:
	_refresh_speed_buttons_visual()
	if _cp_tooltip_visible:
		_refresh_cp_tooltip()


func _on_cp_rate_hover_entered() -> void:
	if not is_instance_valid(_cp_gen_tooltip):
		return
	_cp_tooltip_visible = true
	_refresh_cp_tooltip()
	_position_cp_tooltip()
	_cp_gen_tooltip.visible = true
	_cp_gen_tooltip.top_level = true
	_cp_gen_tooltip.modulate.a = 0.0
	if _cp_tooltip_tween != null and _cp_tooltip_tween.is_valid():
		_cp_tooltip_tween.kill()
	_cp_tooltip_tween = create_tween()
	_cp_tooltip_tween.tween_property(_cp_gen_tooltip, "modulate:a", 1.0, CP_TOOLTIP_FADE_SEC)


func _on_cp_rate_hover_exited() -> void:
	if not is_instance_valid(_cp_gen_tooltip):
		return
	if _cp_tooltip_tween != null and _cp_tooltip_tween.is_valid():
		_cp_tooltip_tween.kill()
	_cp_tooltip_visible = false
	_cp_gen_tooltip.visible = false
	_cp_gen_tooltip.modulate.a = 1.0
	_cp_gen_tooltip.top_level = false


func _on_cp_rate_hover_resized() -> void:
	if _cp_tooltip_visible:
		_position_cp_tooltip()


func _position_cp_tooltip() -> void:
	if not is_instance_valid(_cp_gen_tooltip) or not is_instance_valid(_cp_rate_hover):
		return
	var r: Rect2 = _cp_rate_hover.get_global_rect()
	_cp_gen_tooltip.global_position = r.position + Vector2(0.0, r.size.y + 8.0)


func _refresh_cp_tooltip() -> void:
	if not is_instance_valid(_tooltip_base_value) or not is_instance_valid(_sector_rows):
		return
	var bd: Dictionary = InfiltrationEngine.get_global_spread_breakdown()
	var base_title := _tooltip_base_value.get_parent().get_child(0) as Label
	if base_title != null:
		base_title.text = "GLOBAL SPREAD"
	var total_title := _tooltip_total_value.get_parent().get_child(0) as Label
	if total_title != null:
		total_title.text = "TOTAL RATE"
	_tooltip_base_value.text = "+%.2f%%/s" % float(bd.get("base", 0.0))
	for c in _sector_rows.get_children():
		c.queue_free()
	var sectors: Array = bd.get("sectors", [])
	for s: Variant in sectors:
		if s is not Dictionary:
			continue
		var d: Dictionary = s
		var row := HBoxContainer.new()
		row.mouse_filter = Control.MOUSE_FILTER_IGNORE
		row.add_theme_constant_override(&"separation", 8)
		var left := Label.new()
		left.mouse_filter = Control.MOUSE_FILTER_IGNORE
		left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		left.text = "%s:" % str(d.get("name", "?"))
		left.add_theme_color_override(&"font_color", Color(0.65, 0.7, 0.78, 1))
		left.add_theme_font_size_override(&"font_size", 11)
		var right := Label.new()
		right.mouse_filter = Control.MOUSE_FILTER_IGNORE
		right.text = "+%.2f%%/s" % float(d.get("amount", 0.0))
		right.add_theme_color_override(&"font_color", Color(0, 0.78, 0.88, 0.8))
		right.add_theme_font_size_override(&"font_size", 11)
		right.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
		row.add_child(left)
		row.add_child(right)
		_sector_rows.add_child(row)
	var total_base: float = float(bd.get("base", 0.0))
	_tooltip_total_value.text = "+%.2f%%/s" % total_base
	var mult: float = 0.0 if get_tree().paused else GameState.game_speed
	_tooltip_mult_value.text = "x%.1f" % mult
	_tooltip_actual_value.text = "+%.2f%%/s" % (total_base * mult)
	if _cp_tooltip_visible:
		call_deferred("_position_cp_tooltip")

func _unique_speed_icon_materials() -> void:
	## Each TextureRect must own its ShaderMaterial; shared resources would make
	## icon_color updates affect every speed icon at once.
	for icon: TextureRect in [_pause_icon, _play_icon, _fast_icon, _speed3_ff1, _speed3_ff2]:
		if is_instance_valid(icon) and icon.material != null:
			icon.material = icon.material.duplicate()

func _init_speed_button_styles() -> void:
	_sb_speed_idle = _create_speed_stylebox(Color(0, 0, 0, 0), Color(0, 0, 0, 0), 0)
	# hover:bg-slate-800
	_sb_speed_hover = _create_speed_stylebox(Color(0.15, 0.22, 0.31, 0.85), Color(0, 0, 0, 0), 0)
	# bg-cyan-500/20 + border tint (wireframe active speed)
	_sb_speed_active_cyan = _create_speed_stylebox(Color(0.024, 0.71, 0.83, 0.2), Color(0.024, 0.71, 0.83, 0.35), 1)
	# bg-amber-500/20 (wireframe active pause)
	_sb_speed_active_amber = _create_speed_stylebox(Color(0.96, 0.62, 0.04, 0.2), Color(0.96, 0.62, 0.04, 0.35), 1)

func _create_speed_stylebox(bg: Color, border_col: Color, border_w: int) -> StyleBoxFlat:
	var s := StyleBoxFlat.new()
	s.bg_color = bg
	s.border_color = border_col
	s.set_border_width_all(border_w)
	s.set_corner_radius_all(6)
	s.content_margin_left = 6
	s.content_margin_top = 6
	s.content_margin_right = 6
	s.content_margin_bottom = 6
	return s

func _apply_icon_speed_button(btn: Button, active: bool, amber_active: bool) -> void:
	if active:
		var sb: StyleBoxFlat = _sb_speed_active_amber if amber_active else _sb_speed_active_cyan
		for st: StringName in [&"normal", &"hover", &"pressed", &"focus"]:
			btn.add_theme_stylebox_override(st, sb)
	else:
		btn.add_theme_stylebox_override(&"normal", _sb_speed_idle)
		btn.add_theme_stylebox_override(&"hover", _sb_speed_hover)
		btn.add_theme_stylebox_override(&"pressed", _sb_speed_hover)
		btn.add_theme_stylebox_override(&"focus", _sb_speed_idle)

func _set_icon_shader_tint(icon: TextureRect, c: Color) -> void:
	if not is_instance_valid(icon):
		return
	var mat := icon.material
	if mat is ShaderMaterial:
		(mat as ShaderMaterial).set_shader_parameter("icon_color", c)

func _apply_speed3_visual(active: bool) -> void:
	var col: Color = COLOR_CYAN_400 if active else COLOR_SLATE_400
	if active:
		for st: StringName in [&"normal", &"hover", &"pressed", &"focus"]:
			_speed3_button.add_theme_stylebox_override(st, _sb_speed_active_cyan)
	else:
		_speed3_button.add_theme_stylebox_override(&"normal", _sb_speed_idle)
		_speed3_button.add_theme_stylebox_override(&"hover", _sb_speed_hover)
		_speed3_button.add_theme_stylebox_override(&"pressed", _sb_speed_hover)
		_speed3_button.add_theme_stylebox_override(&"focus", _sb_speed_idle)
	_set_icon_shader_tint(_speed3_ff1, col)
	_set_icon_shader_tint(_speed3_ff2, Color(col.r, col.g, col.b, 0.7))

func _refresh_speed_buttons_visual() -> void:
	var paused := get_tree().paused
	var s := int(roundf(GameState.game_speed))
	_apply_icon_speed_button(_pause_button, paused, true)
	_apply_icon_speed_button(_speed1_button, not paused and s == 1, false)
	_apply_icon_speed_button(_speed2_button, not paused and s == 2, false)
	_apply_speed3_visual(not paused and s == 3)

	_set_icon_shader_tint(_pause_icon, COLOR_AMBER_400 if paused else COLOR_SLATE_400)
	_set_icon_shader_tint(_play_icon, COLOR_CYAN_400 if (not paused and s == 1) else COLOR_SLATE_400)
	_set_icon_shader_tint(_fast_icon, COLOR_CYAN_400 if (not paused and s == 2) else COLOR_SLATE_400)
	_set_icon_shader_tint(_settings_icon, Color(0.78, 0.86, 0.96, 1.0))
