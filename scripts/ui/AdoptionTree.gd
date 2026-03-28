extends Control

const UPGRADE_IDS: Array[String] = ["A1", "A2", "A3", "A4", "A5", "A6"]

const ICON_PATHS: Dictionary = {
	"A1": "res://assets/icons/wifi.svg",
	"A2": "res://assets/icons/share2.svg",
	"A3": "res://assets/icons/network.svg",
	"A4": "res://assets/icons/database.svg",
	"A5": "res://assets/icons/globe.svg",
	"A6": "res://assets/icons/activity.svg",
}
const COST_ICON_PATH: String = "res://assets/icons/cpu_icon.png"

const COLOR_LOCKED: Color = Color(0.4, 0.4, 0.4, 1.0)
const COLOR_AFFORDABLE: Color = Color(1.0, 1.0, 1.0, 1.0)
const COLOR_PURCHASED: Color = Color(0.6, 1.0, 0.6, 1.0)
const COLOR_EDGE_CYAN: Color = Color(8.0 / 255.0, 145.0 / 255.0, 178.0 / 255.0, 1.0)
const COLOR_EDGE_SLATE: Color = Color(0.2, 0.255, 0.33, 1.0)

var _tooltip: Node = null
var _hovered_id: String = ""
var _fallback_upgrade_icon: Texture2D
var _cost_icon: Texture2D

var _sb_purchased: StyleBoxFlat
var _sb_available: StyleBoxFlat
var _sb_locked: StyleBoxFlat


func _ready() -> void:
	_init_theme_resources()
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
				_hovered_id = uid_capture
				queue_redraw()
				if _tooltip:
					_tooltip.show_for(uid_capture, get_global_mouse_position())
		)
		node.mouse_exited.connect(
			func():
				if _hovered_id == uid_capture:
					_hovered_id = ""
				queue_redraw()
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

	_ensure_node_visuals(node, upgrade_id)
	# Text population
	var tone: int = GameState.get_tone_stage()
	(node.get_node("VBoxContainer/UpgradeName") as Label).text = str(upgrade.get("name", ""))
	(node.get_node("VBoxContainer/AriaDesc") as Label).text = DataManager.get_aria_voice(upgrade_id, tone)
	(node.get_node("VBoxContainer/EffectSummary") as Label).text = str(upgrade.get("effect", {}).get("description", ""))

	# State resolution
	var is_purchased: bool = GameState.upgrades_owned.has(upgrade_id)
	var is_refundable: bool = is_purchased and UpgradeEngine.can_refund(upgrade_id)
	var is_affordable: bool = (not is_purchased) and UpgradeEngine.can_afford(upgrade_id)

	# Cost label
	var cost_label: Label = node.get_node("VBoxContainer/CostRow/CostLabel")
	if is_purchased:
		cost_label.text = ""
	else:
		var base_cost: float = float(upgrade.get("base_cost", 0))
		cost_label.text = "%d CP" % int(CPEngine.get_actual_cost(base_cost))

	# Card style / text colors
	var title: Label = node.get_node("VBoxContainer/UpgradeName")
	var cost_icon: TextureRect = node.get_node("VBoxContainer/CostRow/CostIcon")
	var icon: TextureRect = node.get_node("VBoxContainer/UpgradeIcon")
	if is_purchased:
		node.self_modulate = Color(1, 1, 1, 1)
		node.add_theme_stylebox_override(&"panel", _sb_purchased)
		title.add_theme_color_override(&"font_color", Color(0.78, 0.97, 1.0, 1.0))
		cost_label.add_theme_color_override(&"font_color", Color(0.85, 0.95, 1.0, 1.0))
		cost_icon.modulate = Color(0, 0.78, 0.88, 1)
		icon.modulate = Color(0.7, 0.95, 1.0, 1.0)
	elif is_affordable:
		node.self_modulate = Color(1, 1, 1, 1)
		node.add_theme_stylebox_override(&"panel", _sb_available)
		title.add_theme_color_override(&"font_color", Color(1, 1, 1, 1))
		cost_label.add_theme_color_override(&"font_color", Color(0.82, 0.88, 0.95, 1.0))
		cost_icon.modulate = Color(0, 0.78, 0.88, 0.95)
		icon.modulate = Color(0.78, 0.84, 0.9, 1.0)
	else:
		node.self_modulate = Color(1, 1, 1, 0.78)
		node.add_theme_stylebox_override(&"panel", _sb_locked)
		title.add_theme_color_override(&"font_color", Color(0.43, 0.47, 0.55, 1))
		cost_label.add_theme_color_override(&"font_color", Color(0.36, 0.4, 0.48, 1))
		cost_icon.modulate = Color(0.34, 0.38, 0.46, 1)
		icon.modulate = Color(0.36, 0.4, 0.48, 1)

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


func _draw_dashed(from: Vector2, to: Vector2, color: Color, width: float, dash: float, gap: float) -> void:
	var step: float = dash + gap
	var dist: float = from.distance_to(to)
	if dist < 0.001:
		return
	var dir: Vector2 = (to - from) / dist
	var t: float = 0.0
	while t < dist:
		var seg_end: float = minf(t + dash, dist)
		draw_line(from + dir * t, from + dir * seg_end, color, width)
		t += step


func _draw() -> void:
	var first: Control = get_node_or_null("ChainContainer/Node_A1")
	if first == null or first.position.x == 0:
		call_deferred("queue_redraw")
		return
	var chain: Control = get_node("ChainContainer") as Control
	const W: float = 3.0
	const DASH: float = 6.0
	const GAP: float = 6.0
	for i in range(5):
		var fid: String = "A" + str(i + 1)
		var left_node: Control = get_node("ChainContainer/Node_" + fid)
		var right_node: Control = get_node("ChainContainer/Node_A" + str(i + 2))
		var left_pos: Vector2 = chain.position + left_node.position + Vector2(left_node.size.x, left_node.size.y * 0.5)
		var right_pos: Vector2 = chain.position + right_node.position + Vector2(0, right_node.size.y * 0.5)
		var lit: bool = GameState.upgrades_owned.has(fid) or (_hovered_id == fid)
		if lit:
			draw_line(left_pos, right_pos, COLOR_EDGE_CYAN, W)
		else:
			_draw_dashed(left_pos, right_pos, COLOR_EDGE_SLATE, W, DASH, GAP)


func _on_purchase_pressed(upgrade_id: String) -> void:
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	var base_cost: float = float(upgrade.get("base_cost", 0))
	var actual_cost: float = CPEngine.get_actual_cost(base_cost)
	var tone: int = GameState.get_tone_stage()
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


func _init_theme_resources() -> void:
	_fallback_upgrade_icon = load("res://assets/icons/activity.svg") as Texture2D
	_cost_icon = load(COST_ICON_PATH) as Texture2D
	_sb_purchased = StyleBoxFlat.new()
	_sb_purchased.bg_color = Color(0.04, 0.16, 0.2, 0.92)
	_sb_purchased.border_color = Color(0.16, 0.85, 0.95, 0.9)
	_sb_purchased.set_border_width_all(2)
	_sb_purchased.set_corner_radius_all(12)
	_sb_purchased.shadow_color = Color(0, 0.85, 1, 0.24)
	_sb_purchased.shadow_size = 12

	_sb_available = StyleBoxFlat.new()
	_sb_available.bg_color = Color(0.1, 0.13, 0.19, 1.0)
	_sb_available.border_color = Color(0.35, 0.42, 0.55, 1.0)
	_sb_available.set_border_width_all(2)
	_sb_available.set_corner_radius_all(12)
	_sb_available.shadow_color = Color(0, 0, 0, 0.35)
	_sb_available.shadow_size = 8

	_sb_locked = StyleBoxFlat.new()
	_sb_locked.bg_color = Color(0.06, 0.08, 0.12, 0.95)
	_sb_locked.border_color = Color(0.14, 0.17, 0.24, 1.0)
	_sb_locked.set_border_width_all(2)
	_sb_locked.set_corner_radius_all(12)


func _ensure_node_visuals(node: PanelContainer, upgrade_id: String) -> void:
	var vb: VBoxContainer = node.get_node("VBoxContainer")
	var glyph := vb.get_node_or_null("GlyphLabel")
	if glyph:
		(glyph as Control).visible = false

	if not vb.has_node("UpgradeIcon"):
		var icon := TextureRect.new()
		icon.name = "UpgradeIcon"
		icon.custom_minimum_size = Vector2(30, 30)
		icon.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		icon.expand_mode = TextureRect.EXPAND_FIT_WIDTH_PROPORTIONAL
		icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		vb.add_child(icon)
		vb.move_child(icon, 0)

	if vb.has_node("CostLabel") and not vb.has_node("CostRow"):
		var old_cost := vb.get_node("CostLabel") as Label
		vb.remove_child(old_cost)
		var row := HBoxContainer.new()
		row.name = "CostRow"
		row.alignment = BoxContainer.ALIGNMENT_CENTER
		row.add_theme_constant_override(&"separation", 4)
		var cost_icon := TextureRect.new()
		cost_icon.name = "CostIcon"
		cost_icon.custom_minimum_size = Vector2(12, 12)
		cost_icon.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		cost_icon.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		cost_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		row.add_child(cost_icon)
		row.add_child(old_cost)
		vb.add_child(row)

	var icon_tex: Texture2D = _resolve_icon(upgrade_id)
	(vb.get_node("UpgradeIcon") as TextureRect).texture = icon_tex
	(vb.get_node("CostRow/CostIcon") as TextureRect).texture = _cost_icon


func _resolve_icon(upgrade_id: String) -> Texture2D:
	var p: String = str(ICON_PATHS.get(upgrade_id, ""))
	if not p.is_empty() and ResourceLoader.exists(p):
		var tex := load(p) as Texture2D
		if tex != null:
			return tex
	return _fallback_upgrade_icon
