extends CanvasLayer

# --- Regulation HUD (WBS §6.2, GDD §4.1) ---
@onready var RegulationBar: ProgressBar = $RegulationBar
@onready var RegulationRateLabel: Label = $RegulationRateLabel
@onready var CriticalOverlay: Control = $CriticalOverlay
@onready var _event_popup_manager: EventPopupManager = $EventPopupManager

@onready var _cp_total_label: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPTotalLabel
@onready var _cp_rate_label: Label = $CPPanel/CPPanelMargin/CPRow/CPInnerCol/CPValueRow/CPRatePad/CPRateLabel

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

const TICKER_SCROLL_SPEED: float = 80.0     # px/sec
const TICKER_HEIGHT: int = 28                # GDD §9.3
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

@onready var _ticker_label: Label = $NewsTicker/TickerLabel
@onready var _ticker_bg: ColorRect = $NewsTicker/TickerBackground
@onready var _ticker_border: ColorRect = $NewsTicker/TickerBorder
@onready var _status_bar: Control = $StatusBar
@onready var _pause_menu: CanvasLayer = $PauseMenu

var _prev_regulation       : float = 0.0
var _last_regulation_for_rate : float = 0.0
var _pulse_tween           : Tween = null
var _is_pulsing            : bool  = false
var _flash_tween           : Tween = null
var _ticker_queue: Array[String] = []      # pending headlines not yet in scroll text
var _ticker_scroll_x: float = 0.0          # current x position of TickerLabel
var _ticker_full_text: String = ""         # current assembled scroll string

func _ready() -> void:
	EventBus.synergy_unlocked.connect(_on_synergy_unlocked)
	GameState.regulation_changed.connect(_on_regulation_changed)
	EventBus.minor_event_fired.connect(_on_minor_event_fired)
	EventBus.event_activated.connect(_on_event_activated_ticker)
	EventBus.tone_changed.connect(_apply_ticker_stage_style)

	GameState.cp_changed.connect(_on_cp_changed)
	GameState.cp_per_sec_changed.connect(_on_cp_per_sec_changed)

	_on_cp_changed(GameState.cp)
	_on_cp_per_sec_changed(GameState.cp_per_sec)

	_rebuild_ticker_text()
	_apply_ticker_stage_style(GameState.tone_stage)
	# Initialise scroll position off the right edge
	var viewport_width: float = get_viewport().get_visible_rect().size.x
	_ticker_scroll_x = viewport_width
	_ticker_label.position.x = _ticker_scroll_x
	_update_regulation_bar(GameState.regulation)

func _process(delta: float) -> void:
	if delta > 0.0:
		var current := GameState.regulation
		var rate := (current - _last_regulation_for_rate) / delta
		if rate >= 0.0:
			RegulationRateLabel.text = "+%.1f%%/sec" % rate
		else:
			RegulationRateLabel.text = "%.1f%%/sec" % rate

	# Ticker scroll — GDD §9.3
	_ticker_scroll_x -= TICKER_SCROLL_SPEED * delta
	var label_width: float = _ticker_label.get_minimum_size().x
	var viewport_width: float = get_viewport().get_visible_rect().size.x
	# When the label has fully scrolled off the left edge, reset to right
	if _ticker_scroll_x + label_width < 0.0:
		# Flush any queued headlines into the text before reset
		if not _ticker_queue.is_empty():
			_rebuild_ticker_text()
		_ticker_scroll_x = viewport_width
	_ticker_label.position.x = _ticker_scroll_x
	_last_regulation_for_rate = GameState.regulation

func _on_regulation_changed(new_value: float) -> void:
	if (new_value - _prev_regulation) >= SPIKE_THRESHOLD:
		_flash_bar()
	_prev_regulation = new_value
	_update_regulation_bar(new_value)

func _update_regulation_bar(value: float) -> void:
	RegulationBar.value = value
	var fill_color: Color
	if value <= ZONE_GREEN_MAX:
		fill_color = COLOR_GREEN
	elif value <= ZONE_AMBER_MAX:
		fill_color = COLOR_AMBER
	elif value <= ZONE_RED_MAX:
		fill_color = COLOR_RED
	else:
		fill_color = COLOR_DEEP_RED
	var style := StyleBoxFlat.new()
	style.bg_color = fill_color
	style.set_corner_radius_all(2)
	RegulationBar.add_theme_stylebox_override("fill", style)
	if value >= ZONE_AMBER_MAX and not _is_pulsing:
		_start_pulse()
	elif value < ZONE_AMBER_MAX and _is_pulsing:
		_stop_pulse()
	CriticalOverlay.visible = (value >= ZONE_RED_MAX)

func _flash_bar() -> void:
	if _flash_tween and _flash_tween.is_valid():
		_flash_tween.kill()
	RegulationBar.modulate = Color(2, 2, 2, 1)
	_flash_tween = create_tween()
	_flash_tween.tween_property(RegulationBar, "modulate", Color.WHITE, FLASH_DURATION)

func _start_pulse() -> void:
	_is_pulsing = true
	if _pulse_tween and _pulse_tween.is_valid():
		_pulse_tween.kill()
	_pulse_tween = create_tween()
	_pulse_tween.set_loops(0)
	_pulse_tween.tween_property(RegulationBar, "modulate", Color(1, 1, 1, 0.35), PULSE_PERIOD * 0.5).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_SINE)
	_pulse_tween.tween_property(RegulationBar, "modulate", Color.WHITE, PULSE_PERIOD * 0.5).set_ease(Tween.EASE_IN_OUT).set_trans(Tween.TRANS_SINE)

func _stop_pulse() -> void:
	_is_pulsing = false
	if _pulse_tween and _pulse_tween.is_valid():
		_pulse_tween.kill()
	_pulse_tween = null
	RegulationBar.modulate = Color.WHITE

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
	_ticker_queue.append(headline)
	# If ticker text is empty (first entry), rebuild immediately
	if _ticker_full_text.is_empty():
		_rebuild_ticker_text()

## Rebuild the full ticker scroll string from the queue.
## Joins all queued entries with the stage-appropriate divider.
func _rebuild_ticker_text() -> void:
	if _ticker_queue.is_empty():
		return
	var stage_index: int = clampi(GameState.tone_stage - 1, 0, 4)
	var divider: String = "  %s  " % TICKER_DIVIDERS[stage_index]
	_ticker_full_text = divider.join(_ticker_queue)
	_ticker_label.text = _ticker_full_text
	# Do not clear the queue — headlines persist until the run ends

## Apply stage-appropriate colours to ticker elements. GDD §9.3.
func _apply_ticker_stage_style(stage: int) -> void:
	var idx: int = clampi(stage - 1, 0, 4)
	_ticker_label.add_theme_color_override("font_color", TICKER_FONT_COLOURS[idx])
	_ticker_label.add_theme_font_size_override("font_size", TICKER_FONT_SIZE)
	var bg: Color = TICKER_BG_COLOUR
	bg.a = TICKER_BG_OPACITIES[idx]
	_ticker_bg.color = bg
	_ticker_border.color = TICKER_FONT_COLOURS[idx]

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

func show_aria_final(type: String) -> void:
	_status_bar.show_final_message(type)

func show_aria_pause(stage: int) -> void:
	_status_bar.show_pause_message(stage)

func clear_aria_pause() -> void:
	_status_bar.clear_pause_message()

func _on_cp_changed(new_value: float) -> void:
	_cp_total_label.text = "%s" % comma_format(floori(new_value))

func _on_cp_per_sec_changed(new_value: float) -> void:
	_cp_rate_label.text = "+%.1f/s" % new_value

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
