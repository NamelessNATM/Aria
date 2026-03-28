# EventPopupManager.gd
# Spawns and stacks EventPopup instances in response to EventBus.event_activated.
# Listens for event_expired to force-dismiss lingering popups.
# Attached as child of HUD (CanvasLayer) so popups render above the map.
# References: GDD §9.7

class_name EventPopupManager
extends Node

const POPUP_SCENE: PackedScene = preload("res://scenes/ui/event_popup.tscn")

## GDD §9.3: ticker height is 28px. Popups stack below it with a top margin.
const TICKER_HEIGHT: int = 28
const STACK_MARGIN_TOP: int = 88
const STACK_GAP: int = 4

## GDD §9.7: up to 3 visible simultaneously.
const MAX_VISIBLE_POPUPS: int = 3

## Tracks active popup nodes. Index 0 = topmost (newest).
var _active_popups: Array = []
var _paused_by_popup: bool = false

func _ready() -> void:
	EventBus.event_activated.connect(_on_event_activated)
	EventBus.event_expired.connect(_on_event_expired)

func _on_event_activated(event_id: String, event_data: Dictionary) -> void:
	# MINOR events are ticker-only — GDD §5.2. No popup.
	var tier: String = event_data.get("tier", "MINOR")
	if tier == "MINOR":
		return
	if tier == "CRISIS":
		AudioManager.play_sfx("event_crisis")
	elif tier == "MAJOR":
		AudioManager.play_sfx("event_major")

	if not _paused_by_popup and (tier == "MAJOR" or tier == "CRISIS"):
		get_tree().paused = true
		_paused_by_popup = true

	if _active_popups.size() >= MAX_VISIBLE_POPUPS:
		return

	var popup: EventPopup = POPUP_SCENE.instantiate() as EventPopup
	add_child(popup)

	# Newest popup goes to the top of the stack
	_active_popups.insert(0, popup)
	_reflow_positions()
	popup.dismissed.connect(_on_popup_dismissed)
	popup.initialise(event_id, event_data)

func _on_popup_dismissed(_event_id: String) -> void:
	# Remove freed node from tracking array and reflow
	_active_popups = _active_popups.filter(func(p): return is_instance_valid(p) and p._event_id != _event_id)
	if _active_popups.is_empty() and _paused_by_popup:
		get_tree().paused = false
		_paused_by_popup = false
	_reflow_positions()

func _on_event_expired(event_id: String) -> void:
	# Force-dismiss the popup for this event if it is still alive
	for popup in _active_popups:
		if is_instance_valid(popup) and popup._event_id == event_id:
			popup._auto_dismiss()
			return

func _reflow_positions() -> void:
	var viewport_width: float = get_viewport().get_visible_rect().size.x
	var card_width: float = 380.0  # GDD §9.7
	var x: float = (viewport_width / 2.0) - (card_width / 2.0)
	var y: float = float(TICKER_HEIGHT + STACK_MARGIN_TOP)

	for popup in _active_popups:
		if not is_instance_valid(popup):
			continue
		popup.position = Vector2(x, y)
		# Advance y by this popup's current height (may not be known until frame renders;
		# use minimum_size as a safe estimate — Godot updates it after first layout pass)
		var popup_height: float = popup.get_combined_minimum_size().y
		if popup_height == 0.0:
			popup_height = 120.0  # safe fallback before first layout pass
		y += popup_height + float(STACK_GAP)
