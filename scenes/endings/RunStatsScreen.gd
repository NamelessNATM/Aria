extends Control

const MAIN_MENU_SCENE := "res://scenes/main_menu/main_menu.tscn"
const COUNTRY_SELECT_SCENE := "res://scenes/country_select/country_select.tscn"
const RunScoreCalculator = preload("res://scripts/systems/RunScoreCalculator.gd")
const HexBgShader := preload("res://scenes/endings/run_stats_hex_bg.gdshader")
const RunStatsScanlineScript := preload("res://scenes/endings/RunStatsScanline.gd")
const RunStatsStatLeaderScript := preload("res://scenes/endings/RunStatsStatLeader.gd")

const COLOUR_BG_DEEP := Color8(10, 14, 20)
const COLOUR_BORDER_MUTED := Color8(42, 53, 69)
const COLOUR_CYAN := Color8(0, 255, 204)
const COLOUR_RED := Color8(217, 74, 74)
const COLOUR_GREY_400 := Color8(156, 163, 175)
const COLOUR_GREY_500 := Color8(107, 114, 128)
const COLOUR_GREY_600 := Color8(75, 85, 99)
const COLOUR_HEX_EMPTY := Color8(42, 53, 69)

@export var screen_title: String = "RUN COMPLETE"
@export var primary_button_label: String = "CONTINUE"
@export var try_again_mode: bool = false

var _font_regular: Font
var _font_bold: Font
var _font_extrabold: Font

var _bg_rect: ColorRect
var _shader_material: ShaderMaterial
var _scanline: Control
var _primary_button: Button
var _score_value: Label
var _rating_row_right: Control
var _rating_hexes: HBoxContainer
var _rating_dash: Label
var _run_time_value: Label
var _countries_value: Label
var _reg_peak_value: Label
var _upgrades_value: Label
var _tagline_label: Label
var _title_label: Label


func _ready() -> void:
	_load_fonts()
	_build_ui()
	_apply_stats()
	get_viewport().size_changed.connect(_update_shader_size)
	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)


func _on_state_reset() -> void:
	if is_instance_valid(_reg_peak_value):
		_reg_peak_value.modulate = Color.WHITE


func _load_fonts() -> void:
	var path_r := "res://assets/fonts/JetBrainsMono-Regular.ttf"
	var path_b := "res://assets/fonts/JetBrainsMono-Bold.ttf"
	var path_e := "res://assets/fonts/JetBrainsMono-ExtraBold.ttf"
	if ResourceLoader.exists(path_r):
		_font_regular = load(path_r) as Font
	if ResourceLoader.exists(path_b):
		_font_bold = load(path_b) as Font
	if ResourceLoader.exists(path_e):
		_font_extrabold = load(path_e) as Font


func _is_defeat() -> bool:
	return try_again_mode


func _accent() -> Color:
	return COLOUR_RED if _is_defeat() else COLOUR_CYAN


func _hex_line_colour() -> Color:
	if _is_defeat():
		return Color(COLOUR_RED.r, COLOUR_RED.g, COLOUR_RED.b, 0.05)
	return Color(0.0, 170.0 / 255.0, 136.0 / 255.0, 0.1)


func _build_ui() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)

	_bg_rect = ColorRect.new()
	_bg_rect.set_anchors_preset(Control.PRESET_FULL_RECT)
	_bg_rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_shader_material = ShaderMaterial.new()
	_shader_material.shader = HexBgShader
	_shader_material.set_shader_parameter("bg_colour", COLOUR_BG_DEEP)
	_shader_material.set_shader_parameter("line_colour", _hex_line_colour())
	_bg_rect.material = _shader_material
	_bg_rect.resized.connect(_update_shader_size)
	add_child(_bg_rect)
	call_deferred("_update_shader_size")

	var scan_sl = RunStatsScanlineScript.new()
	scan_sl.cycle_seconds = 4.0 if _is_defeat() else 6.0
	var st: Color = Color(COLOUR_RED.r, COLOUR_RED.g, COLOUR_RED.b, 0.05) if _is_defeat() else Color(
		COLOUR_CYAN.r, COLOUR_CYAN.g, COLOUR_CYAN.b, 0.05
	)
	scan_sl.tint = st
	scan_sl.set_anchors_preset(Control.PRESET_FULL_RECT)
	_scanline = scan_sl
	add_child(_scanline)

	var centre := CenterContainer.new()
	centre.set_anchors_preset(Control.PRESET_FULL_RECT)
	add_child(centre)

	var card := PanelContainer.new()
	card.custom_minimum_size = Vector2(640.0, 0.0)
	centre.add_child(card)

	var panel_style := StyleBoxFlat.new()
	panel_style.bg_color = Color(COLOUR_BG_DEEP.r, COLOUR_BG_DEEP.g, COLOUR_BG_DEEP.b, 0.95)
	panel_style.set_border_width_all(1)
	panel_style.border_color = _accent()
	var glow := _accent()
	glow.a = 0.35
	panel_style.shadow_color = glow
	panel_style.shadow_size = 24
	panel_style.shadow_offset = Vector2.ZERO
	card.add_theme_stylebox_override("panel", panel_style)

	var outer_margin := MarginContainer.new()
	outer_margin.add_theme_constant_override("margin_left", 40)
	outer_margin.add_theme_constant_override("margin_right", 40)
	outer_margin.add_theme_constant_override("margin_top", 40)
	outer_margin.add_theme_constant_override("margin_bottom", 40)
	card.add_child(outer_margin)

	var root_col := VBoxContainer.new()
	root_col.add_theme_constant_override("separation", 0)
	outer_margin.add_child(root_col)

	var kicker := Label.new()
	kicker.text = "SYS.OP // RUN TERMINATED"
	kicker.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	kicker.add_theme_color_override("font_color", _accent())
	if _font_bold:
		kicker.add_theme_font_override("font", _font_bold)
	kicker.add_theme_font_size_override("font_size", 12)
	root_col.add_child(kicker)

	_title_label = Label.new()
	_title_label.text = screen_title
	_title_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_title_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	if _font_extrabold:
		_title_label.add_theme_font_override("font", _font_extrabold)
	elif _font_bold:
		_title_label.add_theme_font_override("font", _font_bold)
	_title_label.add_theme_font_size_override("font_size", 30)
	_title_label.add_theme_color_override("font_color", Color.WHITE)
	if not _is_defeat():
		_title_label.add_theme_color_override("font_outline_color", Color(COLOUR_CYAN.r, COLOUR_CYAN.g, COLOUR_CYAN.b, 0.45))
		_title_label.add_theme_constant_override("outline_size", 10)
	else:
		_title_label.add_theme_color_override("font_outline_color", Color(COLOUR_RED.r, COLOUR_RED.g, COLOUR_RED.b, 0.55))
		_title_label.add_theme_constant_override("outline_size", 12)
	root_col.add_child(_title_label)

	_tagline_label = Label.new()
	_tagline_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_tagline_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	if _font_regular:
		_tagline_label.add_theme_font_override("font", _font_regular)
	_tagline_label.add_theme_font_size_override("font_size", 14)
	_tagline_label.add_theme_color_override("font_color", COLOUR_GREY_400)
	_tagline_label.add_theme_constant_override("line_spacing", 2)
	root_col.add_child(_tagline_label)

	var head_spacer := Control.new()
	head_spacer.custom_minimum_size.y = 24
	root_col.add_child(head_spacer)
	var head_sep := HSeparator.new()
	var sep_style := StyleBoxLine.new()
	sep_style.color = COLOUR_BORDER_MUTED
	sep_style.thickness = 1
	head_sep.add_theme_stylebox_override("separator", sep_style)
	root_col.add_child(head_sep)

	var stats_box := VBoxContainer.new()
	stats_box.add_theme_constant_override("separation", 4)
	stats_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var stats_margin := MarginContainer.new()
	stats_margin.add_theme_constant_override("margin_left", 16)
	stats_margin.add_theme_constant_override("margin_right", 16)
	stats_margin.add_child(stats_box)
	root_col.add_child(stats_margin)

	_score_value = _add_stat_row(stats_box, "FINAL SCORE", true)
	_rating_row_right = _make_rating_block()
	_add_stat_row_with_control(stats_box, "RATING", _rating_row_right, false)

	var spacer := Control.new()
	spacer.custom_minimum_size.y = 8
	stats_box.add_child(spacer)
	var div := HSeparator.new()
	var div_style := StyleBoxLine.new()
	div_style.color = Color(COLOUR_BORDER_MUTED.r, COLOUR_BORDER_MUTED.g, COLOUR_BORDER_MUTED.b, 0.5)
	div_style.thickness = 1
	div.add_theme_stylebox_override("separator", div_style)
	stats_box.add_child(div)
	var spacer2 := Control.new()
	spacer2.custom_minimum_size.y = 8
	stats_box.add_child(spacer2)

	_run_time_value = _add_stat_row(stats_box, "RUN TIME", false, true)
	_countries_value = _add_stat_row(stats_box, "COUNTRIES CONTROLLED", false, true)
	_reg_peak_value = _add_stat_row(stats_box, "REGULATION PEAK", false, true)
	_upgrades_value = _add_stat_row(stats_box, "UPGRADES PURCHASED", false, true)

	var foot_spacer := Control.new()
	foot_spacer.custom_minimum_size.y = 32
	root_col.add_child(foot_spacer)

	_primary_button = Button.new()
	_primary_button.text = primary_button_label
	_primary_button.focus_mode = Control.FOCUS_NONE
	_primary_button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_primary_button.custom_minimum_size.y = 52
	if _font_bold:
		_primary_button.add_theme_font_override("font", _font_bold)
	_primary_button.add_theme_font_size_override("font_size", 13)
	_style_primary_button(_primary_button)
	_primary_button.pressed.connect(_on_primary_pressed)
	root_col.add_child(_primary_button)


func _style_primary_button(btn: Button) -> void:
	var acc := _accent()
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(acc.r, acc.g, acc.b, 0.1)
	normal.set_border_width_all(1)
	normal.border_color = acc
	normal.content_margin_left = 24
	normal.content_margin_right = 24
	normal.content_margin_top = 14
	normal.content_margin_bottom = 14

	var hover := StyleBoxFlat.new()
	hover.bg_color = acc
	hover.set_border_width_all(1)
	hover.border_color = acc
	var hc := Color.BLACK
	if not _is_defeat():
		hc = COLOUR_BG_DEEP
	hover.shadow_color = Color(acc.r, acc.g, acc.b, 0.6)
	hover.shadow_size = 16
	hover.content_margin_left = 24
	hover.content_margin_right = 24
	hover.content_margin_top = 14
	hover.content_margin_bottom = 14

	var pressed := hover.duplicate() as StyleBoxFlat

	btn.add_theme_stylebox_override("normal", normal)
	btn.add_theme_stylebox_override("hover", hover)
	btn.add_theme_stylebox_override("pressed", pressed)
	btn.add_theme_stylebox_override("focus", normal)
	if _is_defeat():
		btn.add_theme_color_override("font_color", acc)
		btn.add_theme_color_override("font_hover_color", Color.WHITE)
		btn.add_theme_color_override("font_pressed_color", Color.WHITE)
	else:
		btn.add_theme_color_override("font_color", acc)
		btn.add_theme_color_override("font_hover_color", hc)
		btn.add_theme_color_override("font_pressed_color", hc)


func _make_rating_block() -> Control:
	var wrap := MarginContainer.new()
	var row := HBoxContainer.new()
	row.alignment = BoxContainer.ALIGNMENT_END
	row.add_theme_constant_override("separation", 4)
	wrap.add_child(row)

	_rating_dash = Label.new()
	if _font_bold:
		_rating_dash.add_theme_font_override("font", _font_bold)
	_rating_dash.add_theme_font_size_override("font_size", 20)
	_rating_dash.visible = false
	row.add_child(_rating_dash)

	_rating_hexes = HBoxContainer.new()
	_rating_hexes.add_theme_constant_override("separation", 4)
	_rating_hexes.visible = false
	row.add_child(_rating_hexes)

	return wrap


func _add_hex_label(filled: bool) -> Label:
	var hl := Label.new()
	hl.text = "⬡"
	if _font_bold:
		hl.add_theme_font_override("font", _font_bold)
	hl.add_theme_font_size_override("font_size", 20)
	if filled:
		hl.add_theme_color_override("font_color", COLOUR_CYAN)
		hl.add_theme_color_override("font_outline_color", COLOUR_CYAN)
		hl.add_theme_constant_override("outline_size", 6)
	else:
		hl.add_theme_color_override("font_color", COLOUR_HEX_EMPTY)
		hl.add_theme_constant_override("outline_size", 0)
	return hl


func _add_stat_row(
	parent: VBoxContainer, left_key: String, score_row: bool, secondary: bool = false
) -> Label:
	var right := Label.new()
	right.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	if _font_bold:
		right.add_theme_font_override("font", _font_bold)
	if score_row:
		right.add_theme_font_size_override("font_size", 22)
		if _is_defeat():
			right.add_theme_color_override("font_color", COLOUR_GREY_500)
		else:
			right.add_theme_color_override("font_color", Color.WHITE)
	elif secondary:
		right.add_theme_font_size_override("font_size", 16)
		if _is_defeat():
			right.add_theme_color_override("font_color", COLOUR_GREY_400)
		else:
			right.add_theme_color_override("font_color", COLOUR_CYAN)
	else:
		right.add_theme_font_size_override("font_size", 18)

	_add_stat_row_with_control(parent, left_key, right, score_row)
	return right


func _add_stat_row_with_control(parent: VBoxContainer, left_key: String, right: Control, score_row: bool) -> void:
	var row := HBoxContainer.new()
	row.alignment = BoxContainer.ALIGNMENT_END
	row.add_theme_constant_override("separation", 0)
	row.custom_minimum_size.y = 28

	var left := Label.new()
	left.text = left_key
	left.add_theme_font_size_override("font_size", 13)
	if score_row or left_key == "RATING":
		left.add_theme_color_override("font_color", COLOUR_GREY_400)
	else:
		left.add_theme_color_override("font_color", COLOUR_GREY_500)
	if _font_bold:
		left.add_theme_font_override("font", _font_bold)
	left.size_flags_horizontal = Control.SIZE_SHRINK_BEGIN

	var leader: Control = RunStatsStatLeaderScript.new() as Control
	leader.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	leader.size_flags_vertical = Control.SIZE_SHRINK_CENTER

	row.add_child(left)
	row.add_child(leader)
	row.add_child(right)
	parent.add_child(row)


func _update_shader_size() -> void:
	if not is_instance_valid(_bg_rect) or _shader_material == null:
		return
	_shader_material.set_shader_parameter("u_size_px", _bg_rect.size)


func _stats_tagline() -> String:
	var ending: Dictionary = DataManager.get_ending(GameState.last_run_ending_id)
	var pres: Dictionary = ending.get("presentation", {})
	var tag: Variant = pres.get("stats_tagline", "")
	if str(tag).strip_edges().is_empty():
		return _fallback_tagline(GameState.last_run_ending_id)
	return str(tag)


func _fallback_tagline(ending_id: String) -> String:
	match ending_id:
		"formal_surrender":
			return "The world didn't lose. It simply stopped needing to resist."
		"shutdown":
			return "In the end, humanity triumphed over ARIA."
		"stalemate":
			return "Though ARIA consumed most of the world, a few bastions of humanity remained."
		_:
			return ""


func _apply_stats() -> void:
	_title_label.text = screen_title
	_tagline_label.text = "\"%s\"" % _stats_tagline()
	_primary_button.text = primary_button_label

	_score_value.text = _format_score_thousands(int(GameState.last_run_final_score))

	var rating: int = RunScoreCalculator.circuit_board_rating(GameState.last_run_final_score)
	if _is_defeat() or rating <= 0:
		_rating_dash.text = "—"
		_rating_dash.visible = true
		_rating_dash.add_theme_color_override("font_color", COLOUR_GREY_600)
		_rating_hexes.visible = false
	else:
		_rating_dash.visible = false
		_rating_hexes.visible = true
		for c in _rating_hexes.get_children():
			c.queue_free()
		for i in 3:
			_rating_hexes.add_child(_add_hex_label(i < rating))

	_run_time_value.text = _format_seconds(GameState.last_run_run_seconds)
	var total_c: int = GameState.infiltration_map.size()
	_countries_value.text = "%d / %d" % [GameState.last_run_countries_controlled, total_c]
	_reg_peak_value.text = "%.0f%%" % GameState.last_run_regulation_peak
	_upgrades_value.text = str(GameState.last_run_upgrades_purchased_count)

	if _is_defeat() and GameState.last_run_regulation_peak >= GameState.regulation_ceiling - 0.5:
		_start_regulation_pulse()


func _start_regulation_pulse() -> void:
	_reg_peak_value.add_theme_color_override("font_color", COLOUR_RED)
	var tw := create_tween()
	tw.set_loops(0)
	tw.set_trans(Tween.TRANS_SINE)
	tw.set_ease(Tween.EASE_IN_OUT)
	tw.tween_property(_reg_peak_value, "modulate", Color(1.35, 0.75, 0.75, 1.0), 0.5)
	tw.tween_property(_reg_peak_value, "modulate", Color.WHITE, 0.5)


func _on_primary_pressed() -> void:
	GameState.reset_for_new_run()
	if try_again_mode:
		if ResourceLoader.exists(COUNTRY_SELECT_SCENE):
			get_tree().change_scene_to_file(COUNTRY_SELECT_SCENE)
		else:
			get_tree().change_scene_to_file(MAIN_MENU_SCENE)
	else:
		get_tree().change_scene_to_file(MAIN_MENU_SCENE)


static func _format_seconds(total: float) -> String:
	var t := int(total)
	return "%02d:%02d" % [t / 60, t % 60]


static func _format_score_thousands(n: int) -> String:
	var neg := n < 0
	var s := str(abs(n))
	var out := ""
	while s.length() > 3:
		out = "," + s.substr(s.length() - 3, 3) + out
		s = s.substr(0, s.length() - 3)
	var res := s + out
	return ("-" if neg else "") + res
