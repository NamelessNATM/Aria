extends Control

const UPGRADE_IDS: Array[String] = ["D1", "D2", "D3", "D4", "D5", "D6"]

const GLYPH_MAP: Dictionary = {
	"D1": "☀️", "D2": "📋", "D3": "🧯",
	"D4": "🌫", "D5": "📰", "D6": "👁"
}

const COLOR_LOCKED: Color = Color(0.4, 0.4, 0.4, 1.0)
const COLOR_AFFORDABLE: Color = Color(1.0, 1.0, 1.0, 1.0)
const COLOR_PURCHASED: Color = Color(0.6, 1.0, 0.6, 1.0)
const COLOR_CONNECTOR: Color = Color(0.55, 0.55, 0.55, 1.0)
const COLOR_CONNECTOR_TIER: Color = Color(0.45, 0.45, 0.45, 0.6)

var _tier2_was_unlocked: bool = false
var _tooltip: Node = null


func _ready() -> void:
	_refresh_all_nodes()
	_connect_hover_signals()
	var tooltip_scene = load("res://scenes/ui/upgrade_tooltip.tscn")
	_tooltip = tooltip_scene.instantiate()
	add_child(_tooltip)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)
	EventBus.cp_changed.connect(_on_cp_changed)
	EventBus.tone_changed.connect(_on_tone_changed)
	call_deferred("queue_redraw")


func _tier1_owned_count() -> int:
	var count: int = 0
	for uid in ["D1", "D2", "D3"]:
		if GameState.upgrades_owned.has(uid):
			count += 1
	return count


func _check_tier2_unlock() -> void:
	var now_unlocked: bool = _tier1_owned_count() >= 2
	if now_unlocked and not _tier2_was_unlocked:
		_play_tier2_flash()
	_tier2_was_unlocked = now_unlocked


func _play_tier2_flash() -> void:
	var flash: Label = get_node("TierUnlockFlash")
	flash.text = "TIER 2 UNLOCKED"
	flash.show()
	var timer: SceneTreeTimer = get_tree().create_timer(1.5)
	timer.timeout.connect(func(): flash.hide())


func _refresh_all_nodes() -> void:
	_check_tier2_unlock()
	for uid in UPGRADE_IDS:
		_refresh_node(uid)
	call_deferred("queue_redraw")


func _draw_row_connectors(ids: Array, colour: Color) -> void:
	for i in range(ids.size() - 1):
		var left_node: PanelContainer = _get_node_for(ids[i])
		var right_node: PanelContainer = _get_node_for(ids[i + 1])
		if left_node == null or right_node == null:
			continue
		var row_node: Control = left_node.get_parent()
		var row_offset: Vector2 = row_node.position
		var left_pos: Vector2 = row_offset + left_node.position + Vector2(left_node.size.x, left_node.size.y * 0.5)
		var right_pos: Vector2 = row_offset + right_node.position + Vector2(0, right_node.size.y * 0.5)
		draw_line(left_pos, right_pos, colour, 2.0)


func _draw() -> void:
	var t1r: Control = get_node_or_null("Tier1Row")
	if t1r == null or t1r.size.y > 150:
		call_deferred("queue_redraw")
		return
	_draw_row_connectors(["D1", "D2", "D3"], COLOR_CONNECTOR)
	_draw_row_connectors(["D4", "D5", "D6"], COLOR_CONNECTOR)
	var pairs: Array = [["D1", "D4"], ["D2", "D5"], ["D3", "D6"]]
	for pair in pairs:
		var top_node: PanelContainer = _get_node_for(pair[0])
		var bot_node: PanelContainer = _get_node_for(pair[1])
		if top_node == null or bot_node == null:
			continue
		var tier1_offset: Vector2 = get_node("Tier1Row").position
		var tier2_offset: Vector2 = get_node("Tier2Row").position
		var top_pos: Vector2 = tier1_offset + top_node.position + Vector2(top_node.size.x * 0.5, top_node.size.y)
		var bot_pos: Vector2 = tier2_offset + bot_node.position + Vector2(bot_node.size.x * 0.5, 0.0)
		draw_line(top_pos, bot_pos, COLOR_CONNECTOR_TIER, 1.5)


func _get_node_for(upgrade_id: String) -> PanelContainer:
	var tier: String = "Tier1Row" if upgrade_id in ["D1", "D2", "D3"] else "Tier2Row"
	return get_node_or_null(tier + "/Node_" + upgrade_id)


func _refresh_node(upgrade_id: String) -> void:
	var node: PanelContainer = _get_node_for(upgrade_id)
	if node == null:
		push_error("DeceptionTree: node not found for " + upgrade_id)
		return
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		push_error("DeceptionTree: upgrade data missing for " + upgrade_id)
		return

	(node.get_node("VBoxContainer/GlyphLabel") as Label).text = GLYPH_MAP.get(upgrade_id, "")
	(node.get_node("VBoxContainer/UpgradeName") as Label).text = str(upgrade.get("name", ""))

	var is_purchased: bool = GameState.upgrades_owned.has(upgrade_id)
	var is_refundable: bool = is_purchased and UpgradeEngine.can_refund(upgrade_id)
	var is_affordable: bool = (not is_purchased) and UpgradeEngine.can_afford(upgrade_id)
	var tier2_locked: bool = upgrade_id in ["D4", "D5", "D6"] and _tier1_owned_count() < 2

	var cost_label: Label = node.get_node("VBoxContainer/CostLabel")
	if is_purchased:
		cost_label.text = ""
	else:
		cost_label.text = "%d CP" % int(CPEngine.get_actual_cost(float(upgrade.get("base_cost", 0))))

	var btn: Button = node.get_node("VBoxContainer/ActionButton")
	var purchase_callable = _on_purchase.bind(upgrade_id)
	var refund_callable = _on_refund.bind(upgrade_id)
	if btn.pressed.is_connected(purchase_callable):
		btn.pressed.disconnect(purchase_callable)
	if btn.pressed.is_connected(refund_callable):
		btn.pressed.disconnect(refund_callable)

	if tier2_locked:
		node.modulate = COLOR_LOCKED
		btn.text = "Locked"
		btn.disabled = true
	elif is_purchased:
		node.modulate = COLOR_PURCHASED
		btn.text = "[Refund]" if is_refundable else "Owned"
		btn.disabled = not is_refundable
		if is_refundable:
			btn.pressed.connect(refund_callable)
	elif is_affordable:
		node.modulate = COLOR_AFFORDABLE
		btn.text = "Purchase"
		btn.disabled = false
		btn.pressed.connect(purchase_callable)
	else:
		node.modulate = COLOR_LOCKED
		btn.text = "Purchase"
		btn.disabled = true


func _on_purchase(upgrade_id: String) -> void:
	UpgradeEngine.purchase(upgrade_id)


func _on_refund(upgrade_id: String) -> void:
	UpgradeEngine.refund(upgrade_id)
	_refresh_all_nodes()


func _connect_hover_signals() -> void:
	for uid in UPGRADE_IDS:
		var node = _get_node_for(uid)
		if node == null:
			continue
		var uid_capture = uid
		node.mouse_entered.connect(
			func(): if _tooltip: _tooltip.show_for(uid_capture, get_global_mouse_position())
		)
		node.mouse_exited.connect(
			func(): if _tooltip: _tooltip.hide_tooltip()
		)


func _on_upgrade_purchased(_id: String) -> void:
	_refresh_all_nodes()


func _on_cp_changed(_val: float) -> void:
	_refresh_all_nodes()


func _on_tone_changed(_stage: int) -> void:
	_refresh_all_nodes()
