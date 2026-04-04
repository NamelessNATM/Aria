extends PanelContainer

## GDD §9.10 — bottom ARIA strip (wireframe): mark, dialogue, world-average global influence %.

const BAR_H := 36
const CYAN := Color(0.0, 1.0, 0.8)
const ACCENT := Color(0.0, 0.667, 0.533)
const BG := Color(0.0, 0.0, 0.0, 0.9)
const SEPARATOR := Color(0.12, 0.12, 0.14, 1.0)

const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

var _dialogue_label: Label
var _gi_value: Label
var _mark_inner: ColorRect
var _mark_tween: Tween
var _influence_override: bool = false


func _ready() -> void:
	# No super._ready(): native PanelContainer chain has no GDScript _ready() to dispatch to.
	custom_minimum_size = Vector2(0, BAR_H)
	mouse_filter = Control.MOUSE_FILTER_STOP
	_build_panel_style()
	_build_content()
	_start_mark_pulse()


func _build_panel_style() -> void:
	var st := StyleBoxFlat.new()
	st.bg_color = BG
	st.set_border_width(SIDE_TOP, 1)
	st.border_color = Color(ACCENT.r, ACCENT.g, ACCENT.b, 0.5)
	st.set_content_margin(SIDE_LEFT, 24)
	st.set_content_margin(SIDE_RIGHT, 24)
	st.set_content_margin(SIDE_TOP, 0)
	st.set_content_margin(SIDE_BOTTOM, 0)
	add_theme_stylebox_override("panel", st)


func _build_content() -> void:
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 16)
	row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(row)

	var mark_host := CenterContainer.new()
	mark_host.custom_minimum_size = Vector2(20, 20)
	mark_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	row.add_child(mark_host)

	var ring := PanelContainer.new()
	ring.custom_minimum_size = Vector2(16, 16)
	ring.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var ring_st := StyleBoxFlat.new()
	ring_st.bg_color = Color(0, 0, 0, 0)
	ring_st.set_border_width_all(1)
	ring_st.border_color = ACCENT
	ring_st.set_corner_radius_all(8)
	ring_st.shadow_color = Color(ACCENT.r, ACCENT.g, ACCENT.b, 0.35)
	ring_st.shadow_size = 4
	ring.add_theme_stylebox_override("panel", ring_st)
	mark_host.add_child(ring)

	var inner_mc := MarginContainer.new()
	inner_mc.add_theme_constant_override("margin_left", 5)
	inner_mc.add_theme_constant_override("margin_top", 5)
	inner_mc.add_theme_constant_override("margin_right", 5)
	inner_mc.add_theme_constant_override("margin_bottom", 5)
	inner_mc.mouse_filter = Control.MOUSE_FILTER_IGNORE
	ring.add_child(inner_mc)

	_mark_inner = ColorRect.new()
	_mark_inner.custom_minimum_size = Vector2(6, 6)
	_mark_inner.color = ACCENT
	inner_mc.add_child(_mark_inner)

	_dialogue_label = Label.new()
	_dialogue_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_dialogue_label.clip_text = true
	_dialogue_label.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
	var dialogue_font := FontVariation.new()
	dialogue_font.base_font = FONT_REGULAR
	dialogue_font.variation_opentype = { 0x736c6e74: -12.0 }
	_dialogue_label.add_theme_font_override("font", dialogue_font)
	_dialogue_label.add_theme_font_size_override("font_size", 13)
	_dialogue_label.add_theme_color_override("font_color", Color(0.7, 0.72, 0.76))
	row.add_child(_dialogue_label)

	var sep := ColorRect.new()
	sep.custom_minimum_size = Vector2(1, 22)
	sep.color = SEPARATOR
	sep.mouse_filter = Control.MOUSE_FILTER_IGNORE
	row.add_child(sep)

	var gi_row := HBoxContainer.new()
	gi_row.add_theme_constant_override("separation", 8)
	gi_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	row.add_child(gi_row)

	var gi_cap := Label.new()
	gi_cap.text = "GLOBAL INFLUENCE:"
	gi_cap.add_theme_font_override("font", FONT_BOLD)
	gi_cap.add_theme_font_size_override("font_size", 10)
	gi_cap.add_theme_color_override("font_color", Color.WHITE)
	gi_row.add_child(gi_cap)

	_gi_value = Label.new()
	_gi_value.add_theme_font_override("font", FONT_BOLD)
	_gi_value.add_theme_font_size_override("font_size", 13)
	_gi_value.add_theme_color_override("font_color", CYAN)
	gi_row.add_child(_gi_value)

	var pct := Label.new()
	pct.text = "%"
	pct.add_theme_font_override("font", FONT_BOLD)
	pct.add_theme_font_size_override("font_size", 13)
	pct.add_theme_color_override("font_color", CYAN)
	gi_row.add_child(pct)

	refresh_influence_display()


func _start_mark_pulse() -> void:
	if not is_instance_valid(_mark_inner):
		return
	if _mark_tween != null and _mark_tween.is_valid():
		_mark_tween.kill()
	_mark_inner.modulate = Color(1, 1, 1, 1)
	_mark_tween = create_tween().set_loops()
	_mark_tween.tween_property(_mark_inner, "modulate:a", 0.35, 0.6)
	_mark_tween.tween_property(_mark_inner, "modulate:a", 1.0, 0.6)


## Event flavour lines — optional ASCII quotes around copy.
func set_dialogue_display(text: String, use_quotes: bool) -> void:
	var t: String = text.strip_edges()
	if t.is_empty():
		_dialogue_label.text = ""
		return
	if use_quotes:
		_dialogue_label.text = "\"%s\"" % t
	else:
		_dialogue_label.text = t


func refresh_influence_display() -> void:
	if _influence_override:
		_gi_value.text = "100"
		return
	var raw: float = GameState.get_hud_world_influence_pct()
	var v: int = clampi(int(floorf(raw)), 0, 100)
	_gi_value.text = str(v)


func set_influence_override_100(active: bool) -> void:
	_influence_override = active
	refresh_influence_display()


func _exit_tree() -> void:
	if _mark_tween != null and _mark_tween.is_valid():
		_mark_tween.kill()
	_mark_tween = null
