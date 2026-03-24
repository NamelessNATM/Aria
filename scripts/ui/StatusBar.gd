extends Control

## StatusBar.gd — GDD §7.3, §9.3
## Manages the ARIA status bar beneath the main HUD.
## Two modes:
##   IDLE     — rotates stage-appropriate messages every 15–30 seconds
##   REACTIVE — interrupts idle to show an event-driven message for REACTIVE_HOLD seconds
## All text sourced via DataManager. No strings hardcoded here.

# ── Constants ─────────────────────────────────────────────────────────────────
const IDLE_INTERVAL_MIN: float = 15.0
const IDLE_INTERVAL_MAX: float = 30.0
const REACTIVE_HOLD: float = 8.0
const CURSOR_BLINK_INTERVAL: float = 0.5

# ── Node refs ─────────────────────────────────────────────────────────────────
@onready var _bg: ColorRect = $Background
@onready var _icon: Label = $AriaIcon
@onready var _msg: Label = $MessageLabel
@onready var _cursor: Label = $CursorBlink
@onready var _gi_label: Label = $GILabel

# ── State ──────────────────────────────────────────────────────────────────────
var _idle_timer: float = 0.0
var _reactive_timer: float = 0.0
var _is_reactive: bool = false
var _blink_timer: float = 0.0
var _blink_visible: bool = true
var _idle_index: Dictionary = {}
var _seeded_countries: Dictionary = {}  # country_id → true once first infiltration seen
var _ready_complete: bool = false

# ── Lifecycle ─────────────────────────────────────────────────────────────────
func _ready() -> void:
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)
	EventBus.regulation_threshold_crossed.connect(_on_regulation_threshold)
	EventBus.infiltration_changed.connect(_on_infiltration_changed)
	EventBus.tone_changed.connect(_on_tone_changed)
	GameState.global_influence_changed.connect(_on_gi_changed)

	_idle_timer = randf_range(IDLE_INTERVAL_MIN, IDLE_INTERVAL_MAX)
	_refresh_gi_label()
	_show_idle_message()
	_ready_complete = true

func _process(delta: float) -> void:
	if not _ready_complete:
		return
	_tick_reactive(delta)
	_tick_idle(delta)
	_tick_cursor(delta)

# ── Tick ──────────────────────────────────────────────────────────────────────
func _tick_idle(delta: float) -> void:
	if _is_reactive:
		return
	_idle_timer -= delta
	if _idle_timer <= 0.0:
		_show_idle_message()

func _tick_reactive(delta: float) -> void:
	if not _is_reactive:
		return
	_reactive_timer -= delta
	if _reactive_timer <= 0.0:
		_is_reactive = false
		_show_idle_message()

func _tick_cursor(delta: float) -> void:
	var stage: int = GameState.tone_stage
	if stage < 4:
		if _cursor.visible:
			_cursor.visible = false
		return
	_blink_timer -= delta
	if _blink_timer <= 0.0:
		_blink_visible = not _blink_visible
		_cursor.visible = _blink_visible
		_blink_timer = CURSOR_BLINK_INTERVAL

# ── Message display ───────────────────────────────────────────────────────────
func _show_idle_message() -> void:
	var stage: int = ToneEngine.get_current_stage()
	var pool: Array = DataManager.get_status_bar_idle(stage)
	if pool.is_empty():
		return
	var idx: int = _idle_index.get(stage, 0)
	_msg.text = _resolve_vars(str(pool[idx % pool.size()]))
	_idle_index[stage] = (idx + 1) % pool.size()
	_idle_timer = randf_range(IDLE_INTERVAL_MIN, IDLE_INTERVAL_MAX)

func _show_reactive_message(key: String) -> void:
	var stage: int = ToneEngine.get_current_stage()
	var raw: String = DataManager.get_status_bar_reactive(key, stage)
	if raw.is_empty():
		return
	_msg.text = _resolve_vars(raw)
	_is_reactive = true
	_reactive_timer = REACTIVE_HOLD

# ── Public API ────────────────────────────────────────────────────────────────
## Called by HUD.show_aria_final() just before win or lose screen loads.
## Pins the bar to the final message indefinitely (until scene change).
func show_final_message(type: String) -> void:
	var stage: int = ToneEngine.get_current_stage()
	var raw: String = DataManager.get_status_bar_final(type, stage)
	if raw.is_empty():
		return
	_msg.text = _resolve_vars(raw)
	_is_reactive = true
	_reactive_timer = 99999.0

func show_pause_message(stage: int) -> void:
	_msg.text = DataManager.get_pause_comment(stage)
	_is_reactive = true
	_reactive_timer = 99999.0

func clear_pause_message() -> void:
	_is_reactive = false
	_reactive_timer = 0.0

# ── Variable resolution ───────────────────────────────────────────────────────
func _resolve_vars(text: String) -> String:
	text = text.replace("{GI}",          "%.0f" % GameState.global_influence)
	text = text.replace("{REG}",         "%.0f" % GameState.regulation)
	text = text.replace("{CP}",          "%d"   % int(GameState.cp))
	text = text.replace("{TOP_SECTOR}",  _get_top_sector())
	text = text.replace("{TOP_COUNTRY}", _get_top_country())
	return text

func _get_top_sector() -> String:
	var countries: Variant = GameState.get("countries")
	if countries == null or (countries as Dictionary).is_empty():
		return "—"
	var best_id: String = "—"
	var best_avg: float = -1.0
	for sector_id: String in GameState.SECTOR_IDS:
		var total: float = 0.0
		var count: int = 0
		for country_id: String in (countries as Dictionary):
			total += GameState.get_sector_infiltration(country_id, sector_id)
			count += 1
		if count > 0:
			var avg: float = total / float(count)
			if avg > best_avg:
				best_avg = avg
				best_id = sector_id
	return best_id

func _get_top_country() -> String:
	var countries: Variant = GameState.get("countries")
	if countries == null or (countries as Dictionary).is_empty():
		return "—"
	var best_id: String = "—"
	var best_avg: float = -1.0
	for country_id: String in (countries as Dictionary):
		var total: float = 0.0
		var count: int = 0
		for sector_id: String in GameState.SECTOR_IDS:
			total += GameState.get_sector_infiltration(country_id, sector_id)
			count += 1
		if count > 0:
			var avg: float = total / float(count)
			if avg > best_avg:
				best_avg = avg
				best_id = country_id
	return best_id

func _refresh_gi_label() -> void:
	_gi_label.text = "GLOBAL INFLUENCE: %.0f%%" % GameState.global_influence

# ── Signal handlers ───────────────────────────────────────────────────────────
func _on_upgrade_purchased(_id: String) -> void:
	_show_reactive_message("upgrade_purchased")

func _on_regulation_threshold(_pct: float) -> void:
	_show_reactive_message("regulation_spike")

func _on_infiltration_changed(country_id: String, _sector_id: String, new_value: float) -> void:
	if _seeded_countries.get(country_id, false):
		return
	if new_value > 0.0:
		_seeded_countries[country_id] = true
		_show_reactive_message("country_seeded")

func _on_gi_changed(_new_value: float) -> void:
	_refresh_gi_label()

func _on_tone_changed(_new_stage: int) -> void:
	_cursor.visible = false
	_blink_visible = true
	_blink_timer = 0.0
