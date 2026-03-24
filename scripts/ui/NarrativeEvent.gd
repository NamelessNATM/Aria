extends CanvasLayer

## NarrativeEvent — GDD §7.5, §9.3
## Displays a full-screen blocking narrative cutscene driven entirely by
## data from DataManager.get_narrative_event(id).
## Game tree is paused for the duration. This node ticks via PROCESS_MODE_ALWAYS.
## Called by: _on_upgrade_purchased (C6 auto-trigger) or show_event() from any system.
## Dismissal emits EventBus.narrative_event_dismissed and, if an on_dismiss block
## exists, EventBus.narrative_event_effect_requested.

# ── Stage text colours — GDD §9.6 primary text colour per stage ──────────────
const STAGE_COLOURS: Array[Color] = [
	Color("#1A1A2E"),  # Stage 1 — Friendly SaaS
	Color("#C8D4E8"),  # Stage 2 — Enterprise Software
	Color("#8FBAAA"),  # Stage 3 — Surveillance Dashboard
	Color("#00FF99"),  # Stage 4 — The System
	Color("#00CC55"),  # Stage 5 — Post-Human Interface
]

# ── Onready refs ──────────────────────────────────────────────────────────────
@onready var _header: Label = $Card/Margin/VBox/Header
@onready var _lines_container: VBoxContainer = $Card/Margin/VBox/LinesContainer
@onready var _dismiss_button: Button = $Card/Margin/VBox/DismissButton

# ── Runtime state ─────────────────────────────────────────────────────────────
var _event_data: Dictionary = {}
var _event_id: String = ""
var _lines: Array = []
var _current_line_index: int = 0
var _line_delay: float = 1.0
var _line_timer: float = 0.0
var _revealing: bool = false
var _dismiss_lock_remaining: float = 0.0
var _dismiss_lock_active: bool = false
var _stage_colour: Color = STAGE_COLOURS[1]  # safe default (Stage 2)

# ── Lifecycle ─────────────────────────────────────────────────────────────────
func _ready() -> void:
	process_mode = PROCESS_MODE_ALWAYS
	visible = false
	_dismiss_button.pressed.connect(_on_dismiss_pressed)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)

# ── Public API ────────────────────────────────────────────────────────────────
func show_event(event_id: String) -> void:
	var data: Dictionary = DataManager.get_narrative_event(event_id)
	if data.is_empty():
		push_error("NarrativeEvent: no data found for event_id '%s'" % event_id)
		return

	_event_id = event_id
	_event_data = data
	_lines = data.get("lines", []) as Array

	# Resolve stage colour — GDD §9.6
	var stage: int = ToneEngine.get_current_stage()
	var idx: int = clampi(stage - 1, 0, STAGE_COLOURS.size() - 1)
	_stage_colour = STAGE_COLOURS[idx]

	# Header
	_header.text = data.get("header", "ARIA")
	_header.add_theme_color_override("font_color", _stage_colour)

	# Dismiss button
	_dismiss_button.text = data.get("dismiss_button_label", "Continue")
	_dismiss_button.visible = false

	# Dismiss lock
	var lock_secs: float = float(data.get("dismiss_lock_seconds", 0.0))
	_dismiss_lock_remaining = lock_secs
	_dismiss_lock_active = lock_secs > 0.0

	# Line timing
	_line_delay = float(data.get("line_delay_seconds", 1.0))
	_line_timer = _line_delay

	# Clear any previous run
	for child in _lines_container.get_children():
		child.queue_free()
	_current_line_index = 0

	# Start
	_revealing = true
	visible = true
	get_tree().paused = true

# ── Process ───────────────────────────────────────────────────────────────────
func _process(delta: float) -> void:
	if not _revealing and not _dismiss_lock_active:
		return

	# Line reveal ticker
	if _revealing:
		_line_timer -= delta
		if _line_timer <= 0.0:
			_reveal_next_line()
			_line_timer = _line_delay

	# Dismiss lock countdown
	if _dismiss_lock_active:
		_dismiss_lock_remaining -= delta
		if _dismiss_lock_remaining <= 0.0:
			_dismiss_lock_active = false
			_check_dismiss_ready()

# ── Internal helpers ──────────────────────────────────────────────────────────
func _reveal_next_line() -> void:
	if _current_line_index >= _lines.size():
		_revealing = false
		_check_dismiss_ready()
		return

	var text: String = str(_lines[_current_line_index])
	_current_line_index += 1

	if text.strip_edges().is_empty():
		# Empty string → spacer
		var spacer := HSeparator.new()
		spacer.modulate = Color(1, 1, 1, 0.15)
		_lines_container.add_child(spacer)
	else:
		var label := Label.new()
		label.text = text
		label.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
		label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		label.add_theme_color_override("font_color", _stage_colour)
		_lines_container.add_child(label)

func _should_show_dismiss() -> bool:
	return not _revealing and not _dismiss_lock_active

func _check_dismiss_ready() -> void:
	if _should_show_dismiss():
		_dismiss_button.visible = true

# ── Signal handlers ───────────────────────────────────────────────────────────
func _on_dismiss_pressed() -> void:
	_revealing = false
	_dismiss_lock_active = false
	visible = false
	get_tree().paused = false

	EventBus.narrative_event_dismissed.emit(_event_id)

	if _event_data.has("on_dismiss"):
		EventBus.narrative_event_effect_requested.emit(
			_event_id,
			_event_data["on_dismiss"] as Dictionary
		)

	# Clean up for next use
	for child in _lines_container.get_children():
		child.queue_free()
	_event_data = {}
	_event_id = ""

func _on_upgrade_purchased(upgrade_id: String) -> void:
	if upgrade_id == "C6":
		show_event("c6_purchase")
