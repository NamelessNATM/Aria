extends Control
class_name RunHudCountryDetailPanel
## Slide-in country inspector — hud_wireframe.html parity (GDD §9.4 width/timing).

const PANEL_W := 420
const SLIDE_SEC := 0.15

const BG := Color(0.039, 0.055, 0.078, 0.95)
const BORDER := Color(0.165, 0.208, 0.271)
const BORDER_CYAN := Color(0.0, 1.0, 0.8, 0.3)
const CYAN := Color(0.0, 1.0, 0.8)
const COL_GREEN := Color(0.365, 0.749, 0.416)
const RED := Color(0.851, 0.290, 0.290)
const TEXT_DIM := Color(0.7, 0.72, 0.76)

const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

const IC_COLLAPSE_THRESHOLD := 0.15

var _run_hud: Node = null

var _country_id: String = ""
var _panel_open: bool = false

var _tween: Tween

var _name_label: Label
var _ds_label: Label
var _iq_label: Label
var _ic_base_label: Label
var _spread_val: Label
var _spread_track: Control
var _spread_fill: ColorRect
var _control_val: Label
var _control_track: Control
var _control_fill: ColorRect
var _ic_current: Label
var _ic_status: Label
var _ic_warning: ColorRect
var _adv_actions: Label
var _adv_isolated: Label
var _conn_count: Label
var _conn_list: VBoxContainer


func setup(run_hud: Node) -> void:
	_run_hud = run_hud


func _ready() -> void:
	z_index = 8
	mouse_filter = Control.MOUSE_FILTER_STOP
	anchor_left = 0.0
	anchor_right = 0.0
	anchor_top = 0.0
	anchor_bottom = 1.0
	offset_top = 28.0
	offset_left = -float(PANEL_W)
	offset_right = float(PANEL_W)
	visible = false
	_build_ui()
	if not EventBus.simulation_tick_completed.is_connected(_on_simulation_tick_completed):
		EventBus.simulation_tick_completed.connect(_on_simulation_tick_completed)
	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)


func _exit_tree() -> void:
	if EventBus.simulation_tick_completed.is_connected(_on_simulation_tick_completed):
		EventBus.simulation_tick_completed.disconnect(_on_simulation_tick_completed)
	if EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.disconnect(_on_state_reset)


func is_showing() -> bool:
	return _panel_open


func country_detail_show(country_id: String) -> void:
	_country_id = country_id
	visible = true
	_refresh_all()
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT).set_trans(Tween.TRANS_CUBIC)
	_tween.tween_property(self, "offset_left", 0.0, SLIDE_SEC)
	_panel_open = true


func country_detail_hide_animated() -> void:
	if not _panel_open:
		return
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT).set_trans(Tween.TRANS_CUBIC)
	_tween.tween_property(self, "offset_left", -float(PANEL_W), SLIDE_SEC)
	_tween.finished.connect(_on_hide_tween_finished, CONNECT_ONE_SHOT)


func _on_simulation_tick_completed() -> void:
	if _panel_open and not _country_id.is_empty():
		_refresh_all()


func _on_state_reset() -> void:
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_panel_open = false
	_country_id = ""
	offset_left = -float(PANEL_W)
	visible = false


func _on_hide_tween_finished() -> void:
	_panel_open = false
	visible = false
	_country_id = ""


func _build_ui() -> void:
	var shell := PanelContainer.new()
	shell.set_anchors_preset(Control.PRESET_FULL_RECT)
	shell.offset_left = 0.0
	shell.offset_top = 0.0
	shell.offset_right = 0.0
	shell.offset_bottom = 0.0
	var shell_style := StyleBoxFlat.new()
	shell_style.bg_color = BG
	shell_style.set_border_width_all(1)
	shell_style.border_color = BORDER_CYAN
	shell_style.set_content_margin_all(0)
	shell.add_theme_stylebox_override("panel", shell_style)
	add_child(shell)

	var outer := VBoxContainer.new()
	outer.set_anchors_preset(Control.PRESET_FULL_RECT)
	outer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	shell.add_child(outer)

	var header := MarginContainer.new()
	header.add_theme_constant_override("margin_left", 24)
	header.add_theme_constant_override("margin_right", 16)
	header.add_theme_constant_override("margin_top", 20)
	header.add_theme_constant_override("margin_bottom", 16)
	outer.add_child(header)

	var head_row := HBoxContainer.new()
	head_row.add_theme_constant_override("separation", 12)
	header.add_child(head_row)

	var head_text := VBoxContainer.new()
	head_text.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	head_row.add_child(head_text)

	var target_lbl := Label.new()
	target_lbl.text = "TARGET NODE"
	target_lbl.add_theme_font_override("font", FONT_BOLD)
	target_lbl.add_theme_font_size_override("font_size", 10)
	target_lbl.add_theme_color_override("font_color", CYAN)
	head_text.add_child(target_lbl)

	_name_label = Label.new()
	_name_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_name_label.add_theme_font_override("font", FONT_BOLD)
	_name_label.add_theme_font_size_override("font_size", 26)
	_name_label.add_theme_color_override("font_color", Color.WHITE)
	head_text.add_child(_name_label)

	var close_btn := Button.new()
	close_btn.flat = true
	close_btn.custom_minimum_size = Vector2(36, 36)
	close_btn.focus_mode = Control.FOCUS_NONE
	close_btn.text = "✕"
	close_btn.add_theme_font_override("font", FONT_BOLD)
	close_btn.add_theme_font_size_override("font_size", 18)
	close_btn.add_theme_color_override("font_color", TEXT_DIM)
	close_btn.add_theme_color_override("font_hover_color", Color.WHITE)
	close_btn.pressed.connect(_on_close_pressed)
	head_row.add_child(close_btn)

	var sep := HSeparator.new()
	sep.add_theme_constant_override("separation", 1)
	outer.add_child(sep)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	scroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_AUTO
	outer.add_child(scroll)

	var body_pad := MarginContainer.new()
	body_pad.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body_pad.add_theme_constant_override("margin_left", 24)
	body_pad.add_theme_constant_override("margin_right", 20)
	body_pad.add_theme_constant_override("margin_top", 20)
	body_pad.add_theme_constant_override("margin_bottom", 24)
	scroll.add_child(body_pad)

	var body := VBoxContainer.new()
	body.add_theme_constant_override("separation", 28)
	body.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	body_pad.add_child(body)

	body.add_child(_build_stat_triple())
	body.add_child(_build_infiltration_block())
	body.add_child(_build_ic_adversary_row())
	body.add_child(_build_connections_block())


func _build_stat_triple() -> Control:
	var grid := GridContainer.new()
	grid.columns = 3
	grid.add_theme_constant_override("h_separation", 10)
	grid.add_theme_constant_override("v_separation", 0)
	for title: String in ["DS", "IQ", "IC BASE"]:
		var cell := PanelContainer.new()
		var st := StyleBoxFlat.new()
		st.bg_color = Color(0.0, 0.0, 0.0, 0.55)
		st.set_border_width_all(1)
		st.border_color = Color(0.2, 0.2, 0.22)
		st.set_content_margin_all(10)
		cell.add_theme_stylebox_override("panel", st)
		var vb := VBoxContainer.new()
		cell.add_child(vb)
		var t := Label.new()
		t.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		t.text = title
		t.add_theme_font_override("font", FONT_BOLD)
		t.add_theme_font_size_override("font_size", 9)
		t.add_theme_color_override("font_color", TEXT_DIM)
		vb.add_child(t)
		var val := Label.new()
		val.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		val.add_theme_font_override("font", FONT_BOLD)
		val.add_theme_font_size_override("font_size", 20)
		val.add_theme_color_override("font_color", CYAN)
		vb.add_child(val)
		grid.add_child(cell)
		if title == "DS":
			_ds_label = val
		elif title == "IQ":
			_iq_label = val
		else:
			_ic_base_label = val
	return grid


func _build_infiltration_block() -> Control:
	var wrap := PanelContainer.new()
	var st := StyleBoxFlat.new()
	st.bg_color = Color(0.102, 0.125, 0.188, 0.35)
	st.set_border_width_all(1)
	st.border_color = BORDER
	st.set_content_margin_all(14)
	wrap.add_theme_stylebox_override("panel", st)
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 18)
	wrap.add_child(v)

	v.add_child(_make_bar_row("SPREAD PRESENCE", COL_GREEN, true))
	v.add_child(_make_bar_row("ACTIVE CONTROL", CYAN, false))
	return wrap


func _make_bar_row(title: String, col: Color, is_spread: bool) -> Control:
	var block := VBoxContainer.new()
	block.add_theme_constant_override("separation", 4)
	var top := HBoxContainer.new()
	var tl := Label.new()
	tl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tl.text = title
	tl.add_theme_font_override("font", FONT_BOLD)
	tl.add_theme_font_size_override("font_size", 11)
	tl.add_theme_color_override("font_color", col)
	top.add_child(tl)
	var pct := Label.new()
	pct.add_theme_font_override("font", FONT_BOLD)
	pct.add_theme_font_size_override("font_size", 18)
	pct.add_theme_color_override("font_color", col)
	top.add_child(pct)
	if is_spread:
		_spread_val = pct
	else:
		_control_val = pct
	block.add_child(top)
	var track := Control.new()
	track.custom_minimum_size = Vector2(0, 10)
	track.clip_contents = true
	var track_bg := ColorRect.new()
	track_bg.set_anchors_preset(Control.PRESET_FULL_RECT)
	track_bg.color = Color(0.06, 0.06, 0.08)
	track.add_child(track_bg)
	var fill := ColorRect.new()
	fill.color = col
	fill.position = Vector2.ZERO
	fill.custom_minimum_size = Vector2(0, 10)
	track.add_child(fill)
	if is_spread:
		_spread_track = track
		_spread_fill = fill
	else:
		_control_track = track
		_control_fill = fill
	track.resized.connect(_on_bar_tracks_resized)
	block.add_child(track)
	return block


func _build_ic_adversary_row() -> Control:
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 14)

	var ic_box := PanelContainer.new()
	ic_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var ic_st := StyleBoxFlat.new()
	ic_st.bg_color = Color(0.039, 0.055, 0.078)
	ic_st.set_border_width_all(1)
	ic_st.border_color = BORDER
	ic_st.set_content_margin_all(14)
	ic_box.add_theme_stylebox_override("panel", ic_st)
	var ic_v := VBoxContainer.new()
	ic_v.add_theme_constant_override("separation", 6)
	ic_box.add_child(ic_v)
	var ic_hdr := Label.new()
	ic_hdr.text = "CURRENT IC"
	ic_hdr.add_theme_font_override("font", FONT_BOLD)
	ic_hdr.add_theme_font_size_override("font_size", 11)
	ic_hdr.add_theme_color_override("font_color", TEXT_DIM)
	ic_v.add_child(ic_hdr)
	_ic_current = Label.new()
	_ic_current.add_theme_font_override("font", FONT_BOLD)
	_ic_current.add_theme_font_size_override("font_size", 28)
	_ic_current.add_theme_color_override("font_color", Color.WHITE)
	ic_v.add_child(_ic_current)
	_ic_status = Label.new()
	_ic_status.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_ic_status.add_theme_font_override("font", FONT_REGULAR)
	_ic_status.add_theme_font_size_override("font_size", 10)
	_ic_status.add_theme_color_override("font_color", TEXT_DIM)
	ic_v.add_child(_ic_status)
	_ic_warning = ColorRect.new()
	_ic_warning.custom_minimum_size = Vector2(0, 4)
	_ic_warning.color = RED
	_ic_warning.visible = false
	ic_v.add_child(_ic_warning)
	row.add_child(ic_box)

	var adv := PanelContainer.new()
	adv.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var adv_st := StyleBoxFlat.new()
	adv_st.bg_color = Color(0.039, 0.055, 0.078)
	adv_st.set_border_width_all(1)
	adv_st.border_color = Color(RED.r, RED.g, RED.b, 0.45)
	adv_st.set_content_margin_all(14)
	adv.add_theme_stylebox_override("panel", adv_st)
	var adv_v := VBoxContainer.new()
	adv_v.add_theme_constant_override("separation", 8)
	adv.add_child(adv_v)
	var adv_hdr := Label.new()
	adv_hdr.text = "ADVERSARY"
	adv_hdr.add_theme_font_override("font", FONT_BOLD)
	adv_hdr.add_theme_font_size_override("font_size", 11)
	adv_hdr.add_theme_color_override("font_color", RED)
	adv_v.add_child(adv_hdr)
	var r1 := HBoxContainer.new()
	var a1 := Label.new()
	a1.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	a1.text = "ACTIONS TAKEN"
	a1.add_theme_font_override("font", FONT_REGULAR)
	a1.add_theme_font_size_override("font_size", 9)
	a1.add_theme_color_override("font_color", TEXT_DIM)
	r1.add_child(a1)
	_adv_actions = Label.new()
	_adv_actions.add_theme_font_override("font", FONT_BOLD)
	_adv_actions.add_theme_font_size_override("font_size", 14)
	r1.add_child(_adv_actions)
	adv_v.add_child(r1)
	var r2 := HBoxContainer.new()
	var a2 := Label.new()
	a2.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	a2.text = "SELF-ISOLATED"
	a2.add_theme_font_override("font", FONT_REGULAR)
	a2.add_theme_font_size_override("font_size", 9)
	a2.add_theme_color_override("font_color", TEXT_DIM)
	r2.add_child(a2)
	_adv_isolated = Label.new()
	_adv_isolated.add_theme_font_override("font", FONT_BOLD)
	_adv_isolated.add_theme_font_size_override("font_size", 14)
	r2.add_child(_adv_isolated)
	adv_v.add_child(r2)
	row.add_child(adv)
	return row


func _build_connections_block() -> Control:
	var block := VBoxContainer.new()
	block.add_theme_constant_override("separation", 8)
	var hdr := HBoxContainer.new()
	var h := Label.new()
	h.text = "NETWORK CONNECTIONS"
	h.add_theme_font_override("font", FONT_BOLD)
	h.add_theme_font_size_override("font_size", 11)
	h.add_theme_color_override("font_color", TEXT_DIM)
	hdr.add_child(h)
	_conn_count = Label.new()
	_conn_count.add_theme_font_override("font", FONT_REGULAR)
	_conn_count.add_theme_font_size_override("font_size", 9)
	_conn_count.add_theme_color_override("font_color", TEXT_DIM)
	hdr.add_child(_conn_count)
	block.add_child(hdr)
	var line := HSeparator.new()
	block.add_child(line)
	_conn_list = VBoxContainer.new()
	_conn_list.add_theme_constant_override("separation", 4)
	block.add_child(_conn_list)
	return block


func _on_close_pressed() -> void:
	if _run_hud != null and _run_hud.has_method(&"country_detail_hide"):
		_run_hud.country_detail_hide()


func _refresh_all() -> void:
	if _country_id.is_empty():
		return
	var data: Dictionary = DataManager.get_country(_country_id)
	if data.is_empty():
		return
	_name_label.text = str(data.get("name", _country_id)).to_upper()

	_ds_label.text = _fmt_float(DataManager.get_ds(_country_id))
	_iq_label.text = _fmt_float(DataManager.get_iq(_country_id))
	_ic_base_label.text = _fmt_float(DataManager.get_ic_base(_country_id))

	var st: Dictionary = GameState.infiltration_map.get(_country_id, {})
	var spread: float = float(st.get("spread_pct", 0.0))
	var ctrl: float = float(st.get("controlled_pct", 0.0))
	_spread_val.text = "%d%%" % int(roundf(spread))
	_control_val.text = "%d%%" % int(roundf(ctrl))
	_apply_bar_widths(clampf(spread / 100.0, 0.0, 1.0), clampf(ctrl / 100.0, 0.0, 1.0))

	var ic_cur: float = float(st.get("ic_current", 0.0))
	_ic_current.text = "%.2f" % ic_cur
	if ic_cur < IC_COLLAPSE_THRESHOLD:
		_ic_current.add_theme_color_override("font_color", RED)
		_ic_status.text = "Institutions collapsed."
		_ic_status.add_theme_color_override("font_color", RED)
		_ic_warning.visible = true
	else:
		_ic_current.add_theme_color_override("font_color", Color.WHITE)
		_ic_status.text = "Institutions stable."
		_ic_status.add_theme_color_override("font_color", TEXT_DIM)
		_ic_warning.visible = false

	var taken: Array = GameState.adversary_runtime.adversary_actions_taken.get(_country_id, [])
	_adv_actions.text = str(taken.size())

	var iso: bool = GameState.coupling.self_isolated_countries.has(_country_id)
	if iso:
		_adv_isolated.text = "YES"
		_adv_isolated.add_theme_color_override("font_color", RED)
	else:
		_adv_isolated.text = "NO"
		_adv_isolated.add_theme_color_override("font_color", TEXT_DIM)

	var conns: Array = DataManager.get_country_connections(_country_id)
	_conn_count.text = "  %d" % conns.size()
	for c: Node in _conn_list.get_children():
		c.queue_free()
	for conn_variant: Variant in conns:
		if typeof(conn_variant) != TYPE_DICTIONARY:
			continue
		var cd: Dictionary = conn_variant
		var peer: String = str(cd.get("country_id", ""))
		if peer.is_empty():
			continue
		var row := PanelContainer.new()
		var rst := StyleBoxFlat.new()
		rst.bg_color = Color(0, 0, 0, 0.35)
		rst.set_border_width_all(1)
		rst.border_color = Color(0.15, 0.15, 0.18)
		rst.set_content_margin_all(6)
		row.add_theme_stylebox_override("panel", rst)
		var hb := HBoxContainer.new()
		row.add_child(hb)
		var nm := Label.new()
		nm.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		nm.text = str(DataManager.get_country(peer).get("name", peer))
		nm.add_theme_font_override("font", FONT_REGULAR)
		nm.add_theme_font_size_override("font_size", 13)
		nm.add_theme_color_override("font_color", Color.WHITE)
		hb.add_child(nm)
		var fq := Label.new()
		var f: float = DataManager.get_connection_frequency(_country_id, peer)
		fq.text = "FREQ: %.2f" % f
		fq.add_theme_font_override("font", FONT_REGULAR)
		fq.add_theme_font_size_override("font_size", 9)
		fq.add_theme_color_override("font_color", CYAN)
		hb.add_child(fq)
		_conn_list.add_child(row)


func _on_bar_tracks_resized() -> void:
	if _country_id.is_empty():
		return
	var st: Dictionary = GameState.infiltration_map.get(_country_id, {})
	var spread: float = float(st.get("spread_pct", 0.0))
	var ctrl: float = float(st.get("controlled_pct", 0.0))
	_apply_bar_widths(clampf(spread / 100.0, 0.0, 1.0), clampf(ctrl / 100.0, 0.0, 1.0))


func _apply_bar_widths(spread_frac: float, control_frac: float) -> void:
	if is_instance_valid(_spread_track) and is_instance_valid(_spread_fill):
		var w: float = _spread_track.size.x
		var h: float = maxf(_spread_track.size.y, 10.0)
		_spread_fill.size = Vector2(w * spread_frac, h)
	if is_instance_valid(_control_track) and is_instance_valid(_control_fill):
		var w2: float = _control_track.size.x
		var h2: float = maxf(_control_track.size.y, 10.0)
		_control_fill.size = Vector2(w2 * control_frac, h2)


static func _fmt_float(v: float) -> String:
	return "%.2f" % v
