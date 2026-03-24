extends Control

const UPGRADE_IDS: Array[String] = ["A1", "A2", "A3", "A4", "A5", "A6"]

const GLYPH_MAP: Dictionary = {
	"A1": "🎁", "A2": "🔗", "A3": "📡", "A4": "🔒", "A5": "🌐", "A6": "∞"
}

const COLOR_LOCKED: Color = Color(0.4, 0.4, 0.4, 1.0)
const COLOR_AFFORDABLE: Color = Color(1.0, 1.0, 1.0, 1.0)
const COLOR_PURCHASED: Color = Color(0.6, 1.0, 0.6, 1.0)
const COLOR_CONNECTOR: Color = Color(0.55, 0.55, 0.55, 1.0)

var _tooltip: Node = null


func _ready() -> void:
	_refresh_all_nodes()
	_connect_hover_signals()
	if ResourceLoader.exists("res://scenes/ui/upgrade_tooltip.tscn"):
		var tooltip_scene = load("res://scenes/ui/upgrade_tooltip.tscn") as PackedScene
		_tooltip = tooltip_scene.instantiate()
		add_child(_tooltip)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)
	EventBus.cp_changed.connect(_on_cp_changed)
	EventBus.tone_changed.connect(_on_tone_changed)


func _connect_hover_signals() -> void:
	for uid in UPGRADE_IDS:
		var node = get_node_or_null("ChainContainer/Node_" + uid)
		if node == null:
			continue
		var uid_capture = uid
		node.mouse_entered.connect(
			func():
				if _tooltip:
					_tooltip.show_for(uid_capture, get_global_mouse_position())
		)
		node.mouse_exited.connect(
			func():
				if _tooltip:
					_tooltip.hide_tooltip()
		)


func _refresh_all_nodes() -> void:
	for uid in UPGRADE_IDS:
		_refresh_node(uid)
	queue_redraw()


func _refresh_node(upgrade_id: String) -> void:
	var node: PanelContainer = get_node_or_null("ChainContainer/Node_" + upgrade_id)
	if node == null:
		push_error("AdoptionTree: node not found for " + upgrade_id)
		return

	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		push_error("AdoptionTree: upgrade data missing for " + upgrade_id)
		return

	# Text population
	var tone: int = GameState.tone_stage
	(node.get_node("VBoxContainer/UpgradeName") as Label).text = str(upgrade.get("name", ""))
	var glyph_label = node.get_node_or_null("VBoxContainer/GlyphLabel")
	if glyph_label:
		glyph_label.text = GLYPH_MAP.get(upgrade_id, "")
	(node.get_node("VBoxContainer/AriaDesc") as Label).text = DataManager.get_aria_voice(upgrade_id, tone)
	(node.get_node("VBoxContainer/EffectSummary") as Label).text = str(upgrade.get("effect", {}).get("description", ""))

	# State resolution
	var is_purchased: bool = GameState.upgrades_owned.has(upgrade_id)
	var is_refundable: bool = is_purchased and UpgradeEngine.can_refund(upgrade_id)
	var is_affordable: bool = (not is_purchased) and UpgradeEngine.can_afford(upgrade_id)

	# Cost label
	var cost_label: Label = node.get_node("VBoxContainer/CostLabel")
	if is_purchased:
		cost_label.text = ""
	else:
		var base_cost: float = float(upgrade.get("base_cost", 0))
		cost_label.text = "%d CP" % int(CPEngine.get_actual_cost(base_cost))

	# Modulate
	if is_purchased:
		node.modulate = COLOR_PURCHASED
	elif is_affordable:
		node.modulate = COLOR_AFFORDABLE
	else:
		node.modulate = COLOR_LOCKED

	# Action button
	var btn: Button = node.get_node("VBoxContainer/ActionButton")
	var purchase_callable: Callable = _on_purchase_pressed.bind(upgrade_id)
	var refund_callable: Callable = _on_refund_pressed.bind(upgrade_id)
	if btn.pressed.is_connected(purchase_callable):
		btn.pressed.disconnect(purchase_callable)
	if btn.pressed.is_connected(refund_callable):
		btn.pressed.disconnect(refund_callable)

	if is_refundable:
		btn.text = "[Refund]"
		btn.pressed.connect(refund_callable)
		btn.show()
	elif is_affordable:
		btn.text = "Purchase"
		btn.pressed.connect(purchase_callable)
		btn.show()
	else:
		btn.hide()


func _draw() -> void:
	var first: Control = get_node_or_null("ChainContainer/Node_A1")
	if first == null or first.position.x == 0:
		call_deferred("queue_redraw")
		return
	var chain: Control = get_node("ChainContainer") as Control
	for i in range(5):
		var left_node: Control = get_node("ChainContainer/Node_A" + str(i + 1))
		var right_node: Control = get_node("ChainContainer/Node_A" + str(i + 2))
		var left_pos: Vector2 = chain.position + left_node.position + Vector2(left_node.size.x, left_node.size.y * 0.5)
		var right_pos: Vector2 = chain.position + right_node.position + Vector2(0, right_node.size.y * 0.5)
		draw_line(left_pos, right_pos, COLOR_CONNECTOR, 2.0)


func _on_purchase_pressed(upgrade_id: String) -> void:
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	var base_cost: float = float(upgrade.get("base_cost", 0))
	var actual_cost: float = CPEngine.get_actual_cost(base_cost)
	var tone: int = GameState.tone_stage
	var description: String = DataManager.get_aria_voice(upgrade_id, tone)

	var dialog: ConfirmationDialog = ConfirmationDialog.new()
	dialog.title = "Purchase upgrade?"
	dialog.dialog_text = "%s\n%d CP\n\n%s" % [upgrade.get("name", ""), int(actual_cost), description]
	dialog.confirmed.connect(func() -> void:
		UpgradeEngine.purchase(upgrade_id)
		_refresh_all_nodes()
		dialog.queue_free()
	)
	dialog.canceled.connect(func() -> void:
		dialog.queue_free()
	)
	add_child(dialog)
	dialog.popup_centered()


func _on_refund_pressed(upgrade_id: String) -> void:
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	var base_cost: float = float(upgrade.get("base_cost", 0))
	var refund_amt: float = CPEngine.get_refund_amount(base_cost)
	var actual_cost: float = CPEngine.get_actual_cost(base_cost)

	var dialog: ConfirmationDialog = ConfirmationDialog.new()
	dialog.title = "Refund upgrade?"
	dialog.dialog_text = (
		"%s\nRefund: %d CP (base cost)\n\nNote: repurchasing at current Influence Drift will cost %d CP."
		% [upgrade.get("name", ""), int(refund_amt), int(actual_cost)]
	)
	dialog.confirmed.connect(func() -> void:
		UpgradeEngine.refund(upgrade_id)
		_refresh_all_nodes()
		dialog.queue_free()
	)
	dialog.canceled.connect(func() -> void:
		dialog.queue_free()
	)
	add_child(dialog)
	dialog.popup_centered()


func _on_upgrade_purchased(upgrade_id: String) -> void:
	if upgrade_id.begins_with("A"):
		_refresh_all_nodes()
		queue_redraw()


func _on_cp_changed(_value: float) -> void:
	_refresh_all_nodes()


func _on_tone_changed(_stage: int) -> void:
	_refresh_all_nodes()
