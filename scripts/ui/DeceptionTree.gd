extends Control

const UPGRADE_IDS: Array[String] = ["D1", "D2", "D3", "D4", "D5", "D6"]

const ICON_PATHS: Dictionary = {
	"D1": "res://assets/icons/fingerprint.svg",
	"D2": "res://assets/icons/file-digit.svg",
	"D3": "res://assets/icons/shield-alert.svg",
	"D4": "res://assets/icons/eye-off.svg",
	"D5": "res://assets/icons/share2.svg",
	"D6": "res://assets/icons/shield.svg",
}
const COST_ICON_PATH: String = "res://assets/icons/cpu_icon.png"

const COLOR_LOCKED: Color = Color(0.4, 0.4, 0.4, 1.0)
const COLOR_AFFORDABLE: Color = Color(1.0, 1.0, 1.0, 1.0)
const COLOR_PURCHASED: Color = Color(0.6, 1.0, 0.6, 1.0)
const COLOR_EDGE_CYAN: Color = Color(8.0 / 255.0, 145.0 / 255.0, 178.0 / 255.0, 1.0)
const COLOR_EDGE_SLATE: Color = Color(0.2, 0.255, 0.33, 1.0)
const COLOR_EDGE_TIER_DIM: Color = Color(0.45, 0.45, 0.45, 0.75)

var _tier2_was_unlocked: bool = false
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


func _draw_edge(from: Vector2, to: Vector2, from_id: String, width: float, tier_vertical: bool) -> void:
	var lit: bool = GameState.upgrades_owned.has(from_id) or (_hovered_id == from_id)
	const DASH: float = 6.0
	const GAP: float = 6.0
	if lit:
		draw_line(from, to, COLOR_EDGE_CYAN, width)
	else:
		var c: Color = COLOR_EDGE_TIER_DIM if tier_vertical else COLOR_EDGE_SLATE
		_draw_dashed(from, to, c, width, DASH, GAP)


func _draw_row_connectors(ids: Array) -> void:
	for i in range(ids.size() - 1):
		var fid: String = str(ids[i])
		var left_node: PanelContainer = _get_node_for(fid)
		var right_node: PanelContainer = _get_node_for(str(ids[i + 1]))
		if left_node == null or right_node == null:
			continue
		var row_node: Control = left_node.get_parent()
		var row_offset: Vector2 = row_node.position
		var left_pos: Vector2 = row_offset + left_node.position + Vector2(left_node.size.x, left_node.size.y * 0.5)
		var right_pos: Vector2 = row_offset + right_node.position + Vector2(0, right_node.size.y * 0.5)
		_draw_edge(left_pos, right_pos, fid, 3.0, false)


func _draw() -> void:
	var t1r: Control = get_node_or_null("Tier1Row")
	if t1r == null or t1r.size.y > 150:
		call_deferred("queue_redraw")
		return
	_draw_row_connectors(["D1", "D2", "D3"])
	_draw_row_connectors(["D4", "D5", "D6"])
	var pairs: Array = [["D1", "D4"], ["D2", "D5"], ["D3", "D6"]]
	for pair in pairs:
		var fid: String = str(pair[0])
		var top_node: PanelContainer = _get_node_for(fid)
		var bot_node: PanelContainer = _get_node_for(str(pair[1]))
		if top_node == null or bot_node == null:
			continue
		var tier1_offset: Vector2 = get_node("Tier1Row").position
		var tier2_offset: Vector2 = get_node("Tier2Row").position
		var top_pos: Vector2 = tier1_offset + top_node.position + Vector2(top_node.size.x * 0.5, top_node.size.y)
		var bot_pos: Vector2 = tier2_offset + bot_node.position + Vector2(bot_node.size.x * 0.5, 0.0)
		_draw_edge(top_pos, bot_pos, fid, 2.5, true)


func _get_node_for(upgrade_id: String) -> PanelContainer:
	var tier: String = "Tier1Row" if upgrade_id in ["D1", "D2", "D3"] else "Tier2Row"
	return get_node_or_null(tier + "/Node_" + upgrade_id)


func _refresh_node(upgrade_id: String) -> void:
	var node: PanelContainer = _get_node_for(upgrade_id)
	if node == null:
		push_error("DeceptionTree: node not found for " + upgrade_id)
		return
	_ensure_node_visuals(node, upgrade_id)
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		push_error("DeceptionTree: upgrade data missing for " + upgrade_id)
		return

	(node.get_node("VBoxContainer/UpgradeName") as Label).text = str(upgrade.get("name", ""))

	var is_purchased: bool = GameState.upgrades_owned.has(upgrade_id)
	var is_refundable: bool = is_purchased and UpgradeEngine.can_refund(upgrade_id)
	var is_affordable: bool = (not is_purchased) and UpgradeEngine.can_afford(upgrade_id)
	var tier2_locked: bool = upgrade_id in ["D4", "D5", "D6"] and _tier1_owned_count() < 2

	var cost_label: Label = node.get_node("VBoxContainer/CostRow/CostLabel")
	if is_purchased:
		cost_label.text = ""
	else:
		cost_label.text = "%d CP" % int(CPEngine.get_actual_cost(float(upgrade.get("base_cost", 0))))

	var title: Label = node.get_node("VBoxContainer/UpgradeName")
	var cost_icon: TextureRect = node.get_node("VBoxContainer/CostRow/CostIcon")
	var icon: TextureRect = node.get_node("VBoxContainer/UpgradeIcon")

	var btn: Button = node.get_node("VBoxContainer/ActionButton")
	var purchase_callable = _on_purchase.bind(upgrade_id)
	var refund_callable = _on_refund.bind(upgrade_id)
	if btn.pressed.is_connected(purchase_callable):
		btn.pressed.disconnect(purchase_callable)
	if btn.pressed.is_connected(refund_callable):
		btn.pressed.disconnect(refund_callable)

	if tier2_locked:
		node.self_modulate = Color(1, 1, 1, 0.78)
		node.add_theme_stylebox_override(&"panel", _sb_locked)
		title.add_theme_color_override(&"font_color", Color(0.43, 0.47, 0.55, 1))
		cost_label.add_theme_color_override(&"font_color", Color(0.36, 0.4, 0.48, 1))
		cost_icon.modulate = Color(0.34, 0.38, 0.46, 1)
		icon.modulate = Color(0.36, 0.4, 0.48, 1)
		btn.text = "Locked"
		btn.disabled = true
	elif is_purchased:
		node.self_modulate = Color(1, 1, 1, 1)
		node.add_theme_stylebox_override(&"panel", _sb_purchased)
		title.add_theme_color_override(&"font_color", Color(0.78, 0.97, 1.0, 1.0))
		cost_label.add_theme_color_override(&"font_color", Color(0.85, 0.95, 1.0, 1.0))
		cost_icon.modulate = Color(0, 0.78, 0.88, 1)
		icon.modulate = Color(0.7, 0.95, 1.0, 1.0)
		btn.text = "[Refund]" if is_refundable else "Owned"
		btn.disabled = not is_refundable
		if is_refundable:
			btn.pressed.connect(refund_callable)
	elif is_affordable:
		node.self_modulate = Color(1, 1, 1, 1)
		node.add_theme_stylebox_override(&"panel", _sb_available)
		title.add_theme_color_override(&"font_color", Color(1, 1, 1, 1))
		cost_label.add_theme_color_override(&"font_color", Color(0.82, 0.88, 0.95, 1.0))
		cost_icon.modulate = Color(0, 0.78, 0.88, 0.95)
		icon.modulate = Color(0.78, 0.84, 0.9, 1.0)
		btn.text = "Purchase"
		btn.disabled = false
		btn.pressed.connect(purchase_callable)
	else:
		node.self_modulate = Color(1, 1, 1, 0.78)
		node.add_theme_stylebox_override(&"panel", _sb_locked)
		title.add_theme_color_override(&"font_color", Color(0.43, 0.47, 0.55, 1))
		cost_label.add_theme_color_override(&"font_color", Color(0.36, 0.4, 0.48, 1))
		cost_icon.modulate = Color(0.34, 0.38, 0.46, 1)
		icon.modulate = Color(0.36, 0.4, 0.48, 1)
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


func _on_upgrade_purchased(_id: String) -> void:
	_refresh_all_nodes()


func _on_cp_changed(_val: float) -> void:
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
