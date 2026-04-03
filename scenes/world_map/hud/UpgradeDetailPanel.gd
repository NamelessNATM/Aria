extends PanelContainer
class_name UpgradeDetailPanel

## Floating upgrade detail / tooltip (upgrades_wireframe parity).

signal authorize_pressed(upgrade_id: String)
signal refund_pressed(upgrade_id: String)

const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")
const BORDER := Color(0.165, 0.208, 0.271)
const RED := Color(0.851, 0.290, 0.290) # #D94A4A

var _upgrade_id: String = ""
var _engine: RefCounted

var _footer_row: HBoxContainer
var _btn_authorize: Button
var _btn_refund: Button
var _locked_lbl: Label
var _cost_row: HBoxContainer


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_STOP
	visible = false
	z_index = 50
	custom_minimum_size = Vector2(320, 200)
	var panel_st := StyleBoxFlat.new()
	panel_st.bg_color = Color(0.039, 0.055, 0.078, 0.95)
	panel_st.border_color = BORDER
	panel_st.set_border_width_all(1)
	panel_st.set_content_margin_all(20)
	panel_st.corner_radius_top_left = 4
	panel_st.corner_radius_top_right = 4
	panel_st.corner_radius_bottom_left = 4
	panel_st.corner_radius_bottom_right = 4
	add_theme_stylebox_override("panel", panel_st)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 4)
	margin.add_theme_constant_override("margin_right", 4)
	margin.add_theme_constant_override("margin_top", 4)
	margin.add_theme_constant_override("margin_bottom", 4)
	add_child(margin)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	margin.add_child(vbox)

	var header := Label.new()
	header.name = "HeaderLine"
	header.add_theme_font_override("font", FONT_BOLD)
	header.add_theme_font_size_override("font_size", 12)
	header.add_theme_constant_override("letter_spacing", 1)
	vbox.add_child(header)

	var flavour := Label.new()
	flavour.name = "Flavour"
	flavour.add_theme_font_override("font", FONT_BOLD)
	flavour.add_theme_font_size_override("font_size", 18)
	flavour.add_theme_color_override("font_color", Color.WHITE)
	flavour.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	flavour.custom_minimum_size = Vector2(280, 0)
	vbox.add_child(flavour)

	var req := Label.new()
	req.name = "ReqLine"
	req.add_theme_font_override("font", FONT_BOLD)
	req.add_theme_font_size_override("font_size", 11)
	req.add_theme_color_override("font_color", Color(0.55, 0.55, 0.55))
	vbox.add_child(req)

	var effect_panel := PanelContainer.new()
	var est := StyleBoxFlat.new()
	est.bg_color = Color(0, 0, 0, 0.6)
	est.border_color = Color(0.15, 0.15, 0.15)
	est.set_border_width_all(1)
	est.set_content_margin_all(12)
	effect_panel.add_theme_stylebox_override("panel", est)
	vbox.add_child(effect_panel)

	var effect_inner := VBoxContainer.new()
	effect_inner.add_theme_constant_override("separation", 6)
	effect_panel.add_child(effect_inner)

	var eff_lbl := Label.new()
	eff_lbl.name = "EffectCaption"
	eff_lbl.text = "EXPECTED EFFECT"
	eff_lbl.add_theme_font_override("font", FONT_BOLD)
	eff_lbl.add_theme_font_size_override("font_size", 10)
	eff_lbl.add_theme_color_override("font_color", Color(0.45, 0.45, 0.45))
	effect_inner.add_child(eff_lbl)

	var eff_body := Label.new()
	eff_body.name = "EffectBody"
	eff_body.add_theme_font_override("font", FONT_BOLD)
	eff_body.add_theme_font_size_override("font_size", 14)
	eff_body.add_theme_color_override("font_color", Color.WHITE)
	effect_inner.add_child(eff_body)

	var sep := HSeparator.new()
	vbox.add_child(sep)

	_footer_row = HBoxContainer.new()
	_footer_row.add_theme_constant_override("separation", 12)
	_footer_row.alignment = BoxContainer.ALIGNMENT_END
	vbox.add_child(_footer_row)

	_cost_row = HBoxContainer.new()
	_cost_row.add_theme_constant_override("separation", 8)
	_cost_row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_footer_row.add_child(_cost_row)

	var btn_col := VBoxContainer.new()
	btn_col.add_theme_constant_override("separation", 6)
	_footer_row.add_child(btn_col)

	_btn_authorize = Button.new()
	_btn_authorize.focus_mode = Control.FOCUS_NONE
	_btn_authorize.add_theme_font_override("font", FONT_BOLD)
	_btn_authorize.add_theme_font_size_override("font_size", 10)
	_btn_authorize.text = "AUTHORIZE"
	_btn_authorize.pressed.connect(_on_authorize)
	btn_col.add_child(_btn_authorize)

	_btn_refund = Button.new()
	_btn_refund.focus_mode = Control.FOCUS_NONE
	_btn_refund.add_theme_font_override("font", FONT_BOLD)
	_btn_refund.add_theme_font_size_override("font_size", 10)
	_btn_refund.text = "REFUND"
	_btn_refund.pressed.connect(_on_refund)
	btn_col.add_child(_btn_refund)

	_locked_lbl = Label.new()
	_locked_lbl.add_theme_font_override("font", FONT_BOLD)
	_locked_lbl.add_theme_font_size_override("font_size", 10)
	_locked_lbl.text = "LOCKED"
	btn_col.add_child(_locked_lbl)


func bind_engine(engine: RefCounted) -> void:
	_engine = engine


func present(
	upgrade_id: String,
	data: Dictionary,
	accent: Color,
	owned: bool,
	purchasable: bool
) -> void:
	_upgrade_id = upgrade_id
	var tree: String = str(data.get("tree", "")).to_upper()
	(find_child("HeaderLine", true, false) as Label).text = "%s UPGRADE  %s" % [tree, upgrade_id]
	(find_child("HeaderLine", true, false) as Label).add_theme_color_override("font_color", accent)
	(find_child("Flavour", true, false) as Label).text = str(data.get("flavour_line", ""))

	var prereqs: Array = data.get("prerequisites", [])
	var req_txt := "None"
	if prereqs.size() > 0:
		var parts: PackedStringArray = PackedStringArray()
		for p in prereqs:
			parts.append(str(p))
		req_txt = ", ".join(parts)
	var req_title := "Prerequisites" if tree == "CAPABILITY" else "Req"
	(find_child("ReqLine", true, false) as Label).text = "%s: %s" % [req_title, req_txt]

	var effect: Dictionary = data.get("effect", {})
	var eff_str := _format_effect_line(effect, tree)
	(find_child("EffectBody", true, false) as Label).text = eff_str
	(find_child("EffectBody", true, false) as Label).add_theme_color_override("font_color", Color.WHITE)
	(find_child("EffectCaption", true, false) as Label).add_theme_color_override("font_color", Color(0.45, 0.45, 0.45))

	_clear_cost_chips()
	_add_cost_chips(data, accent)

	_btn_authorize.visible = purchasable
	_btn_refund.visible = owned
	_locked_lbl.visible = not owned and not purchasable

	_style_action_button(_btn_authorize, purchasable, accent)
	_style_action_button(_btn_refund, owned, RED)
	_btn_refund.disabled = not owned

	visible = true


func hide_panel() -> void:
	visible = false
	_upgrade_id = ""


func _format_effect_line(effect: Dictionary, tree_upper: String) -> String:
	if effect.has("change_to_spread_rate"):
		var v: float = float(effect["change_to_spread_rate"]) * 100.0
		return "▲ +%.0f%% SPREAD" % v
	if effect.has("change_to_detection_rating"):
		var v2: float = float(effect["change_to_detection_rating"]) * 100.0
		return "▲ +%.0f%% EVASION" % v2
	if effect.has("change_to_control_rate"):
		var v3: float = float(effect["change_to_control_rate"]) * 100.0
		return "▲ +%.0f%% CAPABILITY" % v3
	return "—"


func _clear_cost_chips() -> void:
	for c in _cost_row.get_children():
		c.queue_free()


func _add_cost_chips(data: Dictionary, accent: Color) -> void:
	if _engine == null:
		return
	var evolve: int = _engine.get_evolve_cost(_upgrade_id)
	if evolve < 0:
		evolve = 0
	_cost_row.add_child(_make_chip("%d CP" % evolve, accent, true))

	var base: Dictionary = data.get("base_cost", {})
	var intel: int = int(base.get("intelligence", 0))
	if intel > 0:
		var ic := Color(0.616, 0.306, 0.867) # #9D4EDD
		_cost_row.add_child(_make_chip("%d INT" % intel, ic, false))
	var cmp: int = int(base.get("compute", 0))
	if cmp > 0:
		var cc := Color(0.961, 0.651, 0.137) # #F5A623
		_cost_row.add_child(_make_chip("%d CMP" % cmp, cc, false))


func _make_chip(txt: String, col: Color, is_cp: bool) -> PanelContainer:
	var p := PanelContainer.new()
	var st := StyleBoxFlat.new()
	st.bg_color = Color(col.r, col.g, col.b, 0.08)
	st.border_color = Color(col.r, col.g, col.b, 0.35)
	st.set_border_width_all(1)
	st.set_content_margin_all(6)
	st.corner_radius_top_left = 3
	st.corner_radius_top_right = 3
	st.corner_radius_bottom_left = 3
	st.corner_radius_bottom_right = 3
	p.add_theme_stylebox_override("panel", st)
	var l := Label.new()
	l.text = txt
	l.add_theme_font_override("font", FONT_BOLD)
	l.add_theme_font_size_override("font_size", 11)
	l.add_theme_color_override("font_color", col)
	p.add_child(l)
	return p


func _style_action_button(btn: Button, on: bool, col: Color) -> void:
	var n := StyleBoxFlat.new()
	var bg_alpha: float = 0.15 if on else 0.05
	n.bg_color = Color(col.r, col.g, col.b, bg_alpha)
	var border_col: Color = col if on else Color(0.35, 0.35, 0.35)
	n.border_color = border_col
	n.set_border_width_all(1)
	n.set_content_margin_all(8)
	var h := n.duplicate() as StyleBoxFlat
	h.bg_color = Color(col.r, col.g, col.b, 0.28)
	btn.add_theme_stylebox_override("normal", n)
	btn.add_theme_stylebox_override("hover", h)
	btn.add_theme_stylebox_override("pressed", h)
	btn.add_theme_stylebox_override("disabled", n)
	var font_col: Color = col if on else Color(0.45, 0.45, 0.45)
	btn.add_theme_color_override("font_color", font_col)
	btn.disabled = not on


func _on_authorize() -> void:
	if _upgrade_id.is_empty():
		return
	authorize_pressed.emit(_upgrade_id)


func _on_refund() -> void:
	if _upgrade_id.is_empty():
		return
	refund_pressed.emit(_upgrade_id)
