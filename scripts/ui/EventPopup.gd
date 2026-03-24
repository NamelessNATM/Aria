# EventPopup.gd
# Single event popup card. Instanced by EventPopupManager on event_activated.
# References: GDD §9.7, GDD §5.2

class_name EventPopup
extends Control

signal dismissed(event_id: String)

## Timeout values — GDD §9.7 (MAJOR) and GDD §5.5 (CRISIS default).
## CRS-03 is a special case: its 15-second window is enforced by EventEngine,
## not by this popup. This value covers all other CRISIS events.
const AUTO_DISMISS_SECS_MAJOR: float = 6.0
const AUTO_DISMISS_SECS_CRISIS: float = 30.0

const TIER_COLOUR_MAJOR: Color = Color("#FF9900")
const TIER_COLOUR_CRISIS: Color = Color("#FF3333")
const TIER_COLOUR_FALLBACK: Color = Color("#666666")

## Padding values applied to Card via add_theme_constant_override
const CARD_MARGIN: int = 12

@onready var _card: PanelContainer = $Card
@onready var _tier_bar: ColorRect = $Card/TierBar
@onready var _tier_dot: ColorRect = $Card/VBox/HeaderRow/TierDot
@onready var _headline_label: Label = $Card/VBox/HeaderRow/HeadlineLabel
@onready var _body_label: Label = $Card/VBox/BodyLabel
@onready var _aria_comment: Label = $Card/VBox/AriaComment
@onready var _button_row: HBoxContainer = $Card/VBox/ButtonRow
@onready var _counter_button_1: Button = $Card/VBox/ButtonRow/CounterButton1
@onready var _counter_button_2: Button = $Card/VBox/ButtonRow/CounterButton2
@onready var _timer_bar: ProgressBar = $Card/VBox/TimerBar
@onready var _ignore_button: Button = $Card/IgnoreButton

var _event_id: String = ""
var _event_data: Dictionary = {}
var _elapsed: float = 0.0
var _timeout: float = AUTO_DISMISS_SECS_MAJOR
var _dismissed: bool = false

## Called immediately after instancing. Populates all UI from event data.
func initialise(event_id: String, event_data: Dictionary) -> void:
	_event_id = event_id
	_event_data = event_data

	_card.add_theme_constant_override("margin_left", CARD_MARGIN)
	_card.add_theme_constant_override("margin_top", CARD_MARGIN)
	_card.add_theme_constant_override("margin_right", CARD_MARGIN)
	_card.add_theme_constant_override("margin_bottom", CARD_MARGIN)
	_headline_label.add_theme_font_size_override("font_size", 18)
	_aria_comment.add_theme_font_size_override("font_size", 13)

	var tier: String = event_data.get("tier", "MAJOR")
	var tier_colour: Color = _tier_colour_for(tier)

	# Tier accent
	_tier_bar.color = tier_colour
	_tier_dot.color = tier_colour

	# Timeout
	_timeout = AUTO_DISMISS_SECS_CRISIS if tier == "CRISIS" else AUTO_DISMISS_SECS_MAJOR

	# Headline
	_headline_label.text = event_data.get("popup_headline", "")

	# Body
	_body_label.text = event_data.get("popup_body", "")

	# ARIA comment — stage-indexed, clamped to valid range
	var stage_index: int = clampi(GameState.tone_stage - 1, 0, 4)
	var aria_comments: Variant = event_data.get("aria_comments", null)
	if aria_comments is Array and aria_comments.size() > stage_index:
		_aria_comment.text = "ARIA: \"%s\"" % aria_comments[stage_index]
	else:
		_aria_comment.visible = false

	# Countermeasure option buttons
	var options: Array = event_data.get("countermeasure_options", [])
	_build_counter_buttons(options)

	# Ignore button
	_ignore_button.pressed.connect(_on_ignore_pressed)

	# Allow click-anywhere-to-dismiss on the root Control
	gui_input.connect(_on_gui_input)

func _process(delta: float) -> void:
	if _dismissed:
		return
	_elapsed += delta
	_timer_bar.value = 1.0 - (_elapsed / _timeout)
	if _elapsed >= _timeout:
		_auto_dismiss()

## Build 0, 1, or 2 countermeasure shortcut buttons from the event's options array.
func _build_counter_buttons(options: Array) -> void:
	var buttons: Array[Button] = [_counter_button_1, _counter_button_2]

	if options.is_empty():
		_button_row.visible = false
		return

	for i in range(buttons.size()):
		if i >= options.size():
			buttons[i].visible = false
			continue

		var cm_id: String = options[i]
		var cm_data: Dictionary = DataManager.get_countermeasure(cm_id)
		if cm_data.is_empty():
			buttons[i].visible = false
			continue

		var cm_name: String = cm_data.get("name", cm_id)
		var cm_cost: int = int(cm_data.get("cost", 0))
		buttons[i].text = "%s  [%d CP]" % [cm_name, cm_cost]
		buttons[i].visible = true
		buttons[i].pressed.connect(_on_counter_pressed.bind(cm_id))

func _on_counter_pressed(countermeasure_id: String) -> void:
	if _dismissed:
		return
	EventEngine.resolve_event(_event_id, "counter")
	_dismiss()

func _on_ignore_pressed() -> void:
	if _dismissed:
		return
	EventEngine.resolve_event(_event_id, "ignore")
	_dismiss()

func _auto_dismiss() -> void:
	# Auto-resolution is a negative outcome — treated as ignore. GDD §7.1.
	_on_ignore_pressed()

func _on_gui_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
			_on_ignore_pressed()

func _dismiss() -> void:
	_dismissed = true
	dismissed.emit(_event_id)
	queue_free()

## Returns the tier accent colour for a given tier string.
func _tier_colour_for(tier: String) -> Color:
	match tier:
		"CRISIS":
			return TIER_COLOUR_CRISIS
		"MAJOR":
			return TIER_COLOUR_MAJOR
		_:
			return TIER_COLOUR_FALLBACK
