extends Control

const PANEL_HEIGHT: float = 320.0

var _active_tab: int = 0
var _is_open: bool = false
var _tween: Tween = null

@onready var _drift_badge: Label = $PanelContainer/VBoxContainer/Header/DriftBadge
@onready var _tab_buttons: Array = [
	$PanelContainer/VBoxContainer/Header/TabAdoption,
	$PanelContainer/VBoxContainer/Header/TabCapabilities,
	$PanelContainer/VBoxContainer/Header/TabDeception
]
@onready var _containers: Array = [
	$PanelContainer/VBoxContainer/ContentArea/AdoptionContainer,
	$PanelContainer/VBoxContainer/ContentArea/CapabilitiesContainer,
	$PanelContainer/VBoxContainer/ContentArea/DeceptionContainer
]
@onready var _close_btn: Button = $PanelContainer/VBoxContainer/Header/CloseButton

func _ready() -> void:
	_instance_trees()
	_wire_tabs()
	_close_btn.pressed.connect(toggle_panel)
	EventBus.cp_changed.connect(_on_cp_changed)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)
	_set_active_tab(0)
	_refresh_drift_badge()
	hide()

func _instance_trees() -> void:
	var scenes: Array = [
		"res://scenes/ui/adoption_tree.tscn",
		"res://scenes/ui/capabilities_tree.tscn",
		"res://scenes/ui/deception_tree.tscn"
	]
	for i in range(scenes.size()):
		if ResourceLoader.exists(scenes[i]):
			var packed: PackedScene = load(scenes[i])
			if packed != null:
				_containers[i].add_child(packed.instantiate())
		else:
			push_error("UpgradePanel: could not find " + scenes[i])

func _wire_tabs() -> void:
	for i in range(_tab_buttons.size()):
		var idx: int = i
		_tab_buttons[i].pressed.connect(func(): _set_active_tab(idx))

func _set_active_tab(index: int) -> void:
	_active_tab = index
	for i in range(_containers.size()):
		_containers[i].visible = (i == index)
	for i in range(_tab_buttons.size()):
		_tab_buttons[i].button_pressed = (i == index)

func toggle_panel() -> void:
	if _tween:
		_tween.kill()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_CUBIC)
	if _is_open:
		_tween.tween_property(self, "offset_top", 0.0, 0.15)
		_tween.tween_callback(hide)
		_is_open = false
	else:
		show()
		_tween.tween_property(self, "offset_top", -PANEL_HEIGHT, 0.15)
		_is_open = true

func _refresh_drift_badge() -> void:
	var drift: float = CPEngine.get_drift_multiplier()
	_drift_badge.text = "INFLUENCE DRIFT ×%.1f" % drift

func _on_cp_changed(_val: float) -> void:
	_refresh_drift_badge()

func _on_upgrade_purchased(_id: String) -> void:
	_refresh_drift_badge()
