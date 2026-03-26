extends Control

const COUNTERMEASURE_CARD_SCENE: PackedScene = preload("res://scenes/ui/countermeasure_card.tscn")
const COUNTERMEASURES_DATA_PATH: String = "res://data/countermeasures.json"

var _countermeasures: Array = []
var _pending_id: String = ""
var _exclusive_event_ids: Array = []
var _target_country_id: String = ""

@onready var _title: Label = $PanelContainer/VBoxContainer/Header/Title
@onready var _regulation_display: Label = $PanelContainer/VBoxContainer/Header/RegulationDisplay
@onready var _close_button: Button = $PanelContainer/VBoxContainer/Header/CloseButton
@onready var _card_grid: GridContainer = $PanelContainer/VBoxContainer/ScrollContainer/CardArea/CardGrid
@onready var _lock_banner: Label = $PanelContainer/VBoxContainer/ScrollContainer/CardArea/LockBanner
@onready var _confirmation_popup: PanelContainer = $ConfirmationPopup
@onready var _popup_text: Label = $ConfirmationPopup/VBoxContainer/PopupText
@onready var _confirm_button: Button = $ConfirmationPopup/VBoxContainer/ButtonRow/ConfirmButton
@onready var _cancel_button: Button = $ConfirmationPopup/VBoxContainer/ButtonRow/CancelButton
@onready var _tooltip_panel: PanelContainer = $TooltipPanel
@onready var _tooltip_label: Label = $TooltipPanel/TooltipLabel

func _ready() -> void:
	_load_countermeasures()
	_build_cards()
	EventBus.countermeasure_cooldown_changed.connect(_on_cooldown_changed)
	EventBus.countermeasure_used.connect(_on_countermeasure_used)
	EventBus.cp_changed.connect(func(_new_value: float): _on_cp_changed())
	EventBus.event_activated.connect(_on_event_activated_from_bus)
	_close_button.pressed.connect(close)
	_confirm_button.pressed.connect(_on_confirm_deploy)
	_cancel_button.pressed.connect(_on_cancel_deploy)
	if EventBus.has_signal("event_dismissed"):
		EventBus.event_dismissed.connect(_on_event_cleared)
	EventBus.event_expired.connect(_on_event_cleared)
	_confirmation_popup.hide()
	_lock_banner.hide()
	hide()

func open(country_id: String = "") -> void:
	_target_country_id = country_id
	if _target_country_id.is_empty():
		_title.text = "GLOBAL COUNTERMEASURES"
	else:
		var country: Dictionary = DataManager.get_country(_target_country_id)
		var country_name: String = String(country.get("name", "Unknown"))
		_title.text = "COUNTERMEASURES: %s" % country_name.to_upper()
	show()
	_refresh_all_cards()
	_update_regulation_display()

func close() -> void:
	hide()
	_confirmation_popup.hide()
	_pending_id = ""
	_target_country_id = ""

func _build_cards() -> void:
	for child in _card_grid.get_children():
		child.queue_free()

	for cm_var in _countermeasures:
		if not (cm_var is Dictionary):
			continue
		var card := COUNTERMEASURE_CARD_SCENE.instantiate()
		_card_grid.add_child(card)
		card.setup(cm_var)
		card.deploy_requested.connect(_on_deploy_requested)
		card.tooltip_requested.connect(_on_card_tooltip_requested)
		card.tooltip_dismissed.connect(hide_tooltip)
		if not _exclusive_event_ids.is_empty() and card.has_method("set_locked"):
			card.set_locked(true)

func _refresh_all_cards() -> void:
	for child in _card_grid.get_children():
		if child.has_method("refresh_state"):
			child.refresh_state()

func _update_regulation_display() -> void:
	var regulation_pct: float = _resolve_regulation_pct()
	var regulation_rate: float = _resolve_regulation_rate()
	var sign: String = "+" if regulation_rate >= 0.0 else "-"
	_regulation_display.text = "REG: %.1f%%  ▲%s%.1f%%/s" % [regulation_pct, sign, absf(regulation_rate)]

func _on_cooldown_changed(id: String, remaining: float) -> void:
	var card := _find_card_by_id(id)
	if card != null and card.has_method("set_cooldown"):
		card.set_cooldown(remaining)

func _on_countermeasure_used(id: String) -> void:
	var card := _find_card_by_id(id)
	if card != null and card.has_method("refresh_state"):
		card.refresh_state()

func _on_cp_changed() -> void:
	_refresh_all_cards()

func _find_card_by_id(countermeasure_id: String) -> Node:
	for child in _card_grid.get_children():
		if child.has_method("get_countermeasure_id"):
			if child.get_countermeasure_id() == countermeasure_id:
				return child
	return null

func _load_countermeasures() -> void:
	var payload: Variant = DataManager._load_json(COUNTERMEASURES_DATA_PATH)
	if not (payload is Dictionary):
		push_error("CountermeasuresPanel: failed to load %s" % COUNTERMEASURES_DATA_PATH)
		_countermeasures = []
		return
	_countermeasures = (payload as Dictionary).get("countermeasures", [])

func _on_deploy_requested(id: String) -> void:
	var countermeasure: Dictionary = {}
	for cm_var in _countermeasures:
		if cm_var is Dictionary and String((cm_var as Dictionary).get("id", "")) == id:
			countermeasure = cm_var as Dictionary
			break
	if countermeasure.is_empty():
		return

	var cost: int = 0
	var card := _find_card_by_id(id)
	if card != null and card.has_method("_get_effective_cost"):
		cost = int(card.call("_get_effective_cost"))

	var effect: Dictionary = countermeasure.get("effect", {})
	var popup_text: String = "%s\nCost: %d CP\n%s" % [
		String(countermeasure.get("name", "UNKNOWN COUNTERMEASURE")),
		cost,
		String(effect.get("description", ""))
	]

	if id == "deploy_disinformation":
		var backfire: Dictionary = effect.get("backfire", {})
		var chance_pct: int = int(backfire.get("chance_pct", 0))
		var regulation_spike_pct: int = int(backfire.get("regulation_spike_pct", 0))
		popup_text += "\n⚠ %d%% chance: +%d%% Regulation backfire" % [chance_pct, regulation_spike_pct]

	_popup_text.text = popup_text
	_confirmation_popup.show()
	_pending_id = id

func _on_confirm_deploy() -> void:
	if _pending_id.is_empty():
		return
	CountermeasureEngine.use(_pending_id, _target_country_id)
	_confirmation_popup.hide()
	_pending_id = ""

func _on_cancel_deploy() -> void:
	_confirmation_popup.hide()
	_pending_id = ""

func show_tooltip(text: String, global_pos: Vector2) -> void:
	_tooltip_label.text = text
	_tooltip_panel.visible = true
	await get_tree().process_frame
	_tooltip_panel.size = Vector2(220, min(_tooltip_panel.size.y, 120))
	_tooltip_panel.global_position = Vector2(global_pos.x - 220, global_pos.y)

func hide_tooltip() -> void:
	_tooltip_panel.visible = false

func _on_card_tooltip_requested(text: String, global_pos: Vector2) -> void:
	show_tooltip(text, global_pos)

func _on_event_activated_from_bus(event_id: String, event_data: Dictionary) -> void:
	var payload: Dictionary = event_data.duplicate(true)
	if not payload.has("id"):
		payload["id"] = event_id
	_on_event_activated(payload)

func _on_event_activated(event: Dictionary) -> void:
	if bool(event.get("countermeasure_options_exclusive", false)):
		var event_id: String = String(event.get("id", ""))
		if not event_id.is_empty() and not _exclusive_event_ids.has(event_id):
			_exclusive_event_ids.append(event_id)
			_set_panel_locked(true)

func _on_event_cleared(event_id: String) -> void:
	_exclusive_event_ids.erase(event_id)
	if _exclusive_event_ids.is_empty():
		_set_panel_locked(false)

func _set_panel_locked(locked: bool) -> void:
	_lock_banner.visible = locked
	for child in _card_grid.get_children():
		if child.has_method("set_locked"):
			child.set_locked(locked)
	if not locked:
		_refresh_all_cards()

func _resolve_regulation_pct() -> float:
	var regulation_pct: float = float(GameState.get("regulation_pct") if GameState.get("regulation_pct") != null else 0.0)
	if regulation_pct != null:
		return float(regulation_pct)
	return float(GameState.regulation)

func _resolve_regulation_rate() -> float:
	var regulation_rate: float = float(GameState.get("regulation_rate") if GameState.get("regulation_rate") != null else 0.0)
	if regulation_rate != null:
		return float(regulation_rate)
	return 0.0
