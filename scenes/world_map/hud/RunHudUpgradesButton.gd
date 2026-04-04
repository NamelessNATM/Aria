extends MarginContainer

# ── Constants (hud_wireframe.html palette) ─────────────────────────────────────
const CYAN_BADGE   := Color(0.0, 1.0, 0.8)       # #00FFCC aria-cyan
const ACCENT_DIM   := Color(0.0, 0.667, 0.533)  # #00AA88 aria-accent
const BG           := Color(0.039, 0.055, 0.078) # #0A0E14
const BORDER       := Color(0.165, 0.208, 0.271) # #2A3545
const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD    := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

# ── Node references ───────────────────────────────────────────────────────────
var _btn:         Button
var _arrow:       Label
var _title_lbl:   Label
var _badge_label: Label
var _badge_dot:   Label
var _badge_panel:    PanelContainer
var _badge_style_n:  StyleBoxFlat
var _badge_style_h:  StyleBoxFlat
var _corner_tl:      PanelContainer
var _corner_br:      PanelContainer

# ── State ─────────────────────────────────────────────────────────────────────
var _affordable_count: int = 0

# ── Signals ───────────────────────────────────────────────────────────────────
signal upgrade_panel_requested

# ─────────────────────────────────────────────────────────────────────────────
func _ready() -> void:
	custom_minimum_size = Vector2(220, 44)
	_build_tree()
	_refresh_badge()
	EventBus.simulation_tick_completed.connect(_on_tick)
	EventBus.upgrade_purchased.connect(_on_upgrade_changed)
	EventBus.upgrade_refunded.connect(_on_upgrade_changed)
	EventBus.state_reset.connect(_on_state_reset)

# ── Build internal tree ───────────────────────────────────────────────────────
func _build_tree() -> void:
	_btn = Button.new()
	_btn.focus_mode = Control.FOCUS_NONE
	_btn.mouse_filter = Control.MOUSE_FILTER_STOP
	_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_btn.size_flags_vertical = Control.SIZE_EXPAND_FILL

	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(BG.r, BG.g, BG.b, 0.9)
	normal.border_color = BORDER
	normal.set_border_width_all(1)
	normal.set_content_margin_all(12)
	var hover := StyleBoxFlat.new()
	hover.bg_color = Color(BG.r, BG.g, BG.b, 0.9)
	hover.border_color = ACCENT_DIM
	hover.set_border_width_all(1)
	hover.set_content_margin_all(12)
	# Slight glow via shadow (Godot 4 StyleBoxFlat shadow)
	hover.shadow_color = Color(ACCENT_DIM.r, ACCENT_DIM.g, ACCENT_DIM.b, 0.35)
	hover.shadow_size = 6
	hover.shadow_offset = Vector2(0, 0)

	_btn.add_theme_stylebox_override("normal", normal)
	_btn.add_theme_stylebox_override("hover", hover)
	_btn.add_theme_stylebox_override("pressed", hover)
	_btn.add_theme_stylebox_override("focus", normal)
	_btn.pressed.connect(_on_btn_pressed)
	_btn.mouse_entered.connect(_on_btn_hover_in)
	_btn.mouse_exited.connect(_on_btn_hover_out)
	add_child(_btn)

	var hbox := HBoxContainer.new()
	hbox.add_theme_constant_override("separation", 12)
	hbox.set_anchors_preset(Control.PRESET_FULL_RECT)
	_btn.add_child(hbox)

	var left := HBoxContainer.new()
	left.add_theme_constant_override("separation", 12)
	left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	left.alignment = BoxContainer.ALIGNMENT_BEGIN
	hbox.add_child(left)

	_arrow = Label.new()
	_arrow.text = ">"
	_arrow.add_theme_font_override("font", FONT_BOLD)
	_arrow.add_theme_font_size_override("font_size", 12)
	_arrow.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	left.add_child(_arrow)

	_title_lbl = Label.new()
	_title_lbl.text = "UPGRADES"
	_title_lbl.add_theme_font_override("font", FONT_BOLD)
	_title_lbl.add_theme_font_size_override("font_size", 13)
	_title_lbl.add_theme_constant_override("letter_spacing", 2)
	_title_lbl.add_theme_color_override("font_color", Color.WHITE)
	left.add_child(_title_lbl)

	var badge_box := HBoxContainer.new()
	badge_box.add_theme_constant_override("separation", 6)
	badge_box.alignment = BoxContainer.ALIGNMENT_CENTER
	_badge_style_n = StyleBoxFlat.new()
	_badge_style_n.bg_color = Color(0, 0, 0, 0.6)
	_badge_style_n.border_color = BORDER
	_badge_style_n.set_border_width_all(1)
	_badge_style_n.set_content_margin_all(4)
	_badge_style_h = StyleBoxFlat.new()
	_badge_style_h.bg_color = Color(0, 0, 0, 0.6)
	_badge_style_h.border_color = Color(ACCENT_DIM.r, ACCENT_DIM.g, ACCENT_DIM.b, 0.5)
	_badge_style_h.set_border_width_all(1)
	_badge_style_h.set_content_margin_all(4)
	_badge_panel = PanelContainer.new()
	_badge_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_badge_panel.add_theme_stylebox_override("panel", _badge_style_n)
	hbox.add_child(_badge_panel)
	_badge_panel.add_child(badge_box)

	_badge_dot = Label.new()
	_badge_dot.text = "●"
	_badge_dot.add_theme_font_override("font", FONT_REGULAR)
	_badge_dot.add_theme_font_size_override("font_size", 10)
	_badge_dot.add_theme_color_override("font_color", CYAN_BADGE)
	badge_box.add_child(_badge_dot)

	_badge_label = Label.new()
	_badge_label.text = "0"
	_badge_label.add_theme_font_override("font", FONT_BOLD)
	_badge_label.add_theme_font_size_override("font_size", 12)
	_badge_label.add_theme_color_override("font_color", CYAN_BADGE)
	badge_box.add_child(_badge_label)

	_corner_tl = _make_corner_accent(true)
	_corner_br = _make_corner_accent(false)
	_btn.add_child(_corner_tl)
	_btn.add_child(_corner_br)


func _make_corner_accent(top_left: bool) -> PanelContainer:
	var p := PanelContainer.new()
	p.mouse_filter = Control.MOUSE_FILTER_IGNORE
	p.visible = false
	var st := StyleBoxFlat.new()
	st.bg_color = Color(0, 0, 0, 0)
	st.border_color = ACCENT_DIM
	if top_left:
		p.set_anchors_preset(Control.PRESET_TOP_LEFT)
		st.border_width_top = 2
		st.border_width_left = 2
	else:
		p.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
		st.border_width_bottom = 2
		st.border_width_right = 2
	st.set_expand_margin_all(0)
	p.add_theme_stylebox_override("panel", st)
	p.custom_minimum_size = Vector2(8, 8)
	p.offset_right = 8
	p.offset_bottom = 8
	if not top_left:
		p.offset_left = -8
		p.offset_top = -8
	return p


func _on_btn_hover_in() -> void:
	_arrow.add_theme_color_override("font_color", ACCENT_DIM)
	_title_lbl.add_theme_color_override("font_color", ACCENT_DIM)
	_badge_panel.add_theme_stylebox_override("panel", _badge_style_h)
	_corner_tl.visible = true
	_corner_br.visible = true


func _on_btn_hover_out() -> void:
	_arrow.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	_title_lbl.add_theme_color_override("font_color", Color.WHITE)
	_badge_panel.add_theme_stylebox_override("panel", _badge_style_n)
	_corner_tl.visible = false
	_corner_br.visible = false

# ── Badge refresh ─────────────────────────────────────────────────────────────
func _refresh_badge() -> void:
	var count := 0
	for upgrade_id in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(upgrade_id)
		if data.is_empty():
			continue
		if GameState.upgrades_owned.has(upgrade_id):
			continue
		var prereqs: Array = data.get("prerequisites", [])
		var prereqs_met: bool = prereqs.all(func(p): return GameState.upgrades_owned.has(p))
		if not prereqs_met:
			continue
		var base_cost: Dictionary = data.get("base_cost", {})
		var cost: float = float(base_cost.get("cp", 999999))
		if GameState.cp >= cost:
			count += 1
	_affordable_count = count
	_badge_label.text = str(count)
	var active := count > 0
	var c := CYAN_BADGE if active else Color(0.4, 0.4, 0.4)
	_badge_dot.add_theme_color_override("font_color", c)
	_badge_label.add_theme_color_override("font_color", c)

# ── Signal handlers ───────────────────────────────────────────────────────────
func _on_btn_pressed() -> void:
	upgrade_panel_requested.emit()

func _on_tick() -> void:
	_refresh_badge()

func _on_upgrade_changed(_id: String) -> void:
	_refresh_badge()

func _on_state_reset() -> void:
	_affordable_count = 0
	_badge_label.text = "0"
	_badge_dot.add_theme_color_override("font_color", Color(0.4, 0.4, 0.4))
	_badge_label.add_theme_color_override("font_color", Color(0.4, 0.4, 0.4))
