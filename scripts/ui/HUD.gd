extends CanvasLayer

# --- Regulation HUD (WBS §6.2, GDD §4.1) ---
@onready var RegulationBar: ProgressBar = $RegulationBar
@onready var RegulationRateLabel: Label = $RegulationRateLabel
@onready var CriticalOverlay: Control = $CriticalOverlay
@onready var _event_popup_manager: EventPopupManager = $EventPopupManager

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

var _prev_regulation       : float = 0.0
var _last_regulation_for_rate : float = 0.0
var _pulse_tween           : Tween = null
var _is_pulsing            : bool  = false
var _flash_tween           : Tween = null

func _ready() -> void:
	EventBus.synergy_unlocked.connect(_on_synergy_unlocked)
	GameState.regulation_changed.connect(_on_regulation_changed)
	_update_regulation_bar(GameState.regulation)

func _process(delta: float) -> void:
	if delta > 0.0:
		var current := GameState.regulation
		var rate := (current - _last_regulation_for_rate) / delta
		print("[HUD] regulation=%.4f  last=%.4f  diff=%.6f  delta=%.4f  rate=%.4f" % [
			current, _last_regulation_for_rate, current - _last_regulation_for_rate, delta, rate
		])
		if rate >= 0.0:
			RegulationRateLabel.text = "+%.1f%%/sec" % rate
		else:
			RegulationRateLabel.text = "%.1f%%/sec" % rate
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
