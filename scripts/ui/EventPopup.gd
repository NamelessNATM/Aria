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

@onready var _card: PanelContainer = $Card
@onready var _tier_bar: ColorRect = $Card/Row/TierBar
@onready var _tier_dot: PanelContainer = $Card/Row/VBox/Margins/Content/HeaderRow/TierDot
@onready var _headline_label: Label = $Card/Row/VBox/Margins/Content/HeaderRow/HeadlineLabel
@onready var _body_label: Label = $Card/Row/VBox/Margins/Content/BodyLabel
@onready var _aria_panel: PanelContainer = $Card/Row/VBox/Margins/Content/AriaPanel
@onready var _aria_comment: Label = $Card/Row/VBox/Margins/Content/AriaPanel/AriaComment
@onready var _button_row: HBoxContainer = $Card/Row/VBox/Margins/Content/ButtonRow
@onready var _counter_button_1: Button = $Card/Row/VBox/Margins/Content/ButtonRow/CounterButton1
@onready var _ignore_button: Button = $Card/Row/VBox/Margins/Content/ButtonRow/IgnoreButton
@onready var _timer_bar: ProgressBar = $Card/Row/VBox/TimerBar

var _event_id: String = ""
var _event_data: Dictionary = {}
var _elapsed: float = 0.0
var _timeout: float = AUTO_DISMISS_SECS_MAJOR
var _dismissed: bool = false

## Called immediately after instancing. Populates all UI from event data.
func initialise(event_id: String, event_data: Dictionary) -> void:
	_event_id = event_id
	_event_data = event_data
	_dismissed = false
	_elapsed = 0.0
	modulate = Color(1, 1, 1, 0)

	var tier: String = event_data.get("tier", "MAJOR")
	var tier_colour: Color = _tier_colour_for(tier)

	# Tier accent
	_tier_bar.color = tier_colour
	_apply_tier_glow(tier_colour)

	# Timeout
	_timeout = AUTO_DISMISS_SECS_CRISIS if tier == "CRISIS" else AUTO_DISMISS_SECS_MAJOR

	# Headline
	_headline_label.text = event_data.get("popup_headline", "")

	# Body
	_body_label.text = event_data.get("popup_body", "")

	# ARIA comment — stage-indexed, clamped to valid range
	var stage_index: int = clampi(GameState.get_tone_stage() - 1, 0, 4)
	var aria_comments: Variant = event_data.get("aria_comments", null)
	if aria_comments is Array and aria_comments.size() > stage_index:
		_aria_comment.text = "\"%s\"" % aria_comments[stage_index]
		_aria_panel.visible = true
	else:
		_aria_panel.visible = false

	# Countermeasure option buttons
	var options: Array = event_data.get("countermeasure_options", [])
	_build_counter_buttons(options)

	# Ignore button
	_ignore_button.pressed.connect(_on_ignore_pressed)

	# Allow click-anywhere-to-dismiss on the root Control
	gui_input.connect(_on_gui_input)
	_play_intro_animation()

func _play_intro_animation() -> void:
	position.y -= 18.0
	var tween: Tween = create_tween()
	tween.set_trans(Tween.TRANS_CUBIC).set_ease(Tween.EASE_OUT)
	tween.parallel().tween_property(self, "position:y", position.y + 18.0, 0.28)
	tween.parallel().tween_property(self, "modulate:a", 1.0, 0.2)

func _process(delta: float) -> void:
	if _dismissed:
		return
	_elapsed += delta
	_timer_bar.value = 1.0 - (_elapsed / _timeout)
	if _elapsed >= _timeout:
		_auto_dismiss()

## Build 0, 1, or 2 countermeasure shortcut buttons from the event's options array.
func _build_counter_buttons(options: Array) -> void:
	if options.is_empty():
		_counter_button_1.visible = false
		_ignore_button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		return

	var cm_id: String = str(options[0])
	var cm_data: Dictionary = DataManager.get_countermeasure(cm_id)
	if cm_data.is_empty():
		_counter_button_1.visible = false
		_ignore_button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		return

	var cm_name: String = cm_data.get("name", cm_id)
	_counter_button_1.text = cm_name.to_upper()
	_counter_button_1.visible = true
	_counter_button_1.pressed.connect(_on_counter_pressed.bind(cm_id))
	_ignore_button.size_flags_horizontal = Control.SIZE_FILL

func _apply_tier_glow(tier_colour: Color) -> void:
	_tier_bar.color = tier_colour

	var tier_dot_style := StyleBoxFlat.new()
	tier_dot_style.bg_color = tier_colour
	tier_dot_style.corner_radius_top_left = 2
	tier_dot_style.corner_radius_top_right = 2
	tier_dot_style.corner_radius_bottom_left = 2
	tier_dot_style.corner_radius_bottom_right = 2
	tier_dot_style.shadow_size = 5
	tier_dot_style.shadow_color = Color(tier_colour.r, tier_colour.g, tier_colour.b, 0.5)

	_tier_dot.set("theme_override_styles/panel", tier_dot_style)

func _on_counter_pressed(_countermeasure_id: String) -> void:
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
