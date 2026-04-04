extends Control

# Full-screen upgrade terminal — upgrades_wireframe.html parity.

const UpgradeNodeView := preload("res://scenes/world_map/hud/UpgradeNodeView.gd")

const BG := Color(0.039, 0.055, 0.078, 0.97)
const BORDER := Color(0.165, 0.208, 0.271)
const FONT_BOLD := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

const COLOUR_SPREAD := Color(0.365, 0.749, 0.416) # #5DBF6A
const COLOUR_DET := Color(0.290, 0.565, 0.851)   # #4A90D9
const COLOUR_CAP := Color(0.0, 1.0, 0.8)        # #00FFCC
const COLOUR_RED := Color(0.851, 0.290, 0.290)  # #D94A4A
const COLOUR_ECON := Color(0.961, 0.651, 0.137) # #F5A623
const COLOUR_COMMS := Color(0.290, 0.565, 0.851)

const TEX_HEX_TILE := preload("res://assets/upgrades/hex_tile.png")

var _upgrade_engine: RefCounted
var _vbox: VBoxContainer
var _scroll: ScrollContainer
var _tree_host: Control
var _hex_tile_rect: TextureRect
var _gradient_rect: TextureRect
var _subtitle: RichTextLabel
var _tab_buttons: Array[Button] = []
var _stat_bars: Array[StatBarDraw] = []
var _stat_pct_lbls: Array[Label] = []
var _footer_cp_value: Label
var _selected_tab: int = 0
var _detail_panel: UpgradeDetailPanel
var _refund_dialog: ConfirmationDialog
var _msg_dialog: AcceptDialog
var _pending_refund_id: String = ""
var _pinned_id: String = ""
var _hover_id: String = ""
var _nodes_by_id: Dictionary = {}
var _preview_spread: float = 0.0
var _preview_det: float = 0.0
var _preview_cap: float = 0.0


func _ready() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_STOP
	visible = false
	process_mode = Node.PROCESS_MODE_DISABLED
	_build_tree()


func setup(upgrade_engine: RefCounted) -> void:
	_upgrade_engine = upgrade_engine
	if _detail_panel:
		_detail_panel.bind_engine(upgrade_engine)


func open() -> void:
	if visible:
		return
	visible = true
	process_mode = Node.PROCESS_MODE_INHERIT
	set_process_unhandled_input(true)
	_refresh_all()
	EventBus.upgrade_purchased.connect(_on_upgrade_changed)
	EventBus.upgrade_refunded.connect(_on_upgrade_changed)
	EventBus.cp_changed.connect(_on_cp_changed)


func close() -> void:
	visible = false
	process_mode = Node.PROCESS_MODE_DISABLED
	set_process_unhandled_input(false)
	_pinned_id = ""
	_hover_id = ""
	_clear_stat_preview()
	if _detail_panel:
		_detail_panel.hide_panel()
	if EventBus.upgrade_purchased.is_connected(_on_upgrade_changed):
		EventBus.upgrade_purchased.disconnect(_on_upgrade_changed)
	if EventBus.upgrade_refunded.is_connected(_on_upgrade_changed):
		EventBus.upgrade_refunded.disconnect(_on_upgrade_changed)
	if EventBus.cp_changed.is_connected(_on_cp_changed):
		EventBus.cp_changed.disconnect(_on_cp_changed)


func _build_tree() -> void:
	var backdrop := ColorRect.new()
	backdrop.set_anchors_preset(Control.PRESET_FULL_RECT)
	backdrop.color = BG
	add_child(backdrop)

	_vbox = VBoxContainer.new()
	_vbox.set_anchors_preset(Control.PRESET_FULL_RECT)
	_vbox.add_theme_constant_override("separation", 0)
	add_child(_vbox)

	_vbox.add_child(_build_header())
	_vbox.add_child(_build_tab_row())

	var body := MarginContainer.new()
	body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body.add_theme_constant_override("margin_left", 0)
	body.add_theme_constant_override("margin_right", 0)
	body.add_theme_constant_override("margin_top", 0)
	body.add_theme_constant_override("margin_bottom", 0)
	_vbox.add_child(body)

	var body_stack := Control.new()
	body_stack.set_anchors_preset(Control.PRESET_FULL_RECT)
	body.add_child(body_stack)

	_gradient_rect = TextureRect.new()
	_gradient_rect.set_anchors_preset(Control.PRESET_FULL_RECT)
	_gradient_rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_gradient_rect.expand_mode = TextureRect.EXPAND_FIT_WIDTH_PROPORTIONAL
	_gradient_rect.stretch_mode = TextureRect.STRETCH_SCALE
	_hex_tile_rect = TextureRect.new()
	_hex_tile_rect.set_anchors_preset(Control.PRESET_FULL_RECT)
	_hex_tile_rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_hex_tile_rect.texture = TEX_HEX_TILE
	_hex_tile_rect.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_hex_tile_rect.stretch_mode = TextureRect.STRETCH_TILE
	body_stack.add_child(_hex_tile_rect)

	body_stack.add_child(_gradient_rect)
	_apply_body_gradient()

	_scroll = ScrollContainer.new()
	_scroll.set_anchors_preset(Control.PRESET_FULL_RECT)
	_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_AUTO
	_scroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_AUTO
	_scroll.mouse_filter = Control.MOUSE_FILTER_STOP
	body_stack.add_child(_scroll)

	_tree_host = Control.new()
	_tree_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_scroll.add_child(_tree_host)
	_select_tab(0)

	_vbox.add_child(_build_footer())

	_detail_panel = UpgradeDetailPanel.new()
	add_child(_detail_panel)
	_detail_panel.bind_engine(_upgrade_engine)
	_detail_panel.authorize_pressed.connect(_on_authorize)
	_detail_panel.refund_pressed.connect(_on_refund_request)

	_refund_dialog = ConfirmationDialog.new()
	_refund_dialog.ok_button_text = "Refund"
	_refund_dialog.cancel_button_text = "Cancel"
	_refund_dialog.confirmed.connect(_on_refund_confirmed)
	add_child(_refund_dialog)

	_msg_dialog = AcceptDialog.new()
	add_child(_msg_dialog)

	call_deferred("_apply_scrollbar_theme")


func _apply_body_gradient() -> void:
	var h: int = 256
	var img := Image.create(1, h, false, Image.FORMAT_RGBA8)
	for y in h:
		var t: float = float(y) / float(h - 1)
		var bottom := Color(0.02, 0.027, 0.039, 1.0)
		var top := Color(0.0, 0.0, 0.0, 0.0)
		var c: Color = top.lerp(bottom, t)
		img.set_pixel(0, y, c)
	var tex := ImageTexture.create_from_image(img)
	_gradient_rect.texture = tex


func _build_header() -> Control:
	var panel := PanelContainer.new()
	var pstyle := StyleBoxFlat.new()
	pstyle.bg_color = Color(0.039, 0.055, 0.078, 0.95)
	pstyle.border_color = BORDER
	pstyle.set_border_width_all(0)
	pstyle.border_width_bottom = 1
	pstyle.set_content_margin_all(0)
	panel.add_theme_stylebox_override("panel", pstyle)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 0)
	panel.add_child(vbox)

	var top_margin := MarginContainer.new()
	top_margin.add_theme_constant_override("margin_left", 48)
	top_margin.add_theme_constant_override("margin_right", 48)
	top_margin.add_theme_constant_override("margin_top", 20)
	top_margin.add_theme_constant_override("margin_bottom", 16)
	vbox.add_child(top_margin)

	var top_row := HBoxContainer.new()
	top_margin.add_child(top_row)

	var title_col := VBoxContainer.new()
	title_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	top_row.add_child(title_col)

	var title := Label.new()
	title.text = "ARIA UPGRADE TERMINAL"
	title.add_theme_font_override("font", FONT_BOLD)
	title.add_theme_font_size_override("font_size", 28)
	title.add_theme_color_override("font_color", Color.WHITE)
	title_col.add_child(title)

	_subtitle = RichTextLabel.new()
	_subtitle.bbcode_enabled = true
	_subtitle.fit_content = true
	_subtitle.scroll_active = false
	_subtitle.add_theme_font_override("normal_font", FONT_BOLD)
	_subtitle.add_theme_font_size_override("normal_font_size", 11)
	title_col.add_child(_subtitle)

	var close_btn := Button.new()
	close_btn.text = "× CLOSE TERMINAL"
	close_btn.add_theme_font_override("font", FONT_BOLD)
	close_btn.add_theme_font_size_override("font_size", 12)
	close_btn.add_theme_color_override("font_color", Color(0.6, 0.6, 0.6))
	var close_n := StyleBoxFlat.new()
	close_n.bg_color = Color(0, 0, 0, 0)
	close_n.border_color = BORDER
	close_n.set_border_width_all(1)
	close_n.set_content_margin_all(10)
	var close_h := close_n.duplicate() as StyleBoxFlat
	close_h.border_color = COLOUR_CAP
	close_btn.add_theme_stylebox_override("normal", close_n)
	close_btn.add_theme_stylebox_override("hover", close_h)
	close_btn.add_theme_stylebox_override("pressed", close_h)
	close_btn.add_theme_stylebox_override("focus", close_n)
	close_btn.pressed.connect(close)
	top_row.add_child(close_btn)

	var bars_margin := MarginContainer.new()
	bars_margin.add_theme_constant_override("margin_left", 48)
	bars_margin.add_theme_constant_override("margin_right", 48)
	bars_margin.add_theme_constant_override("margin_top", 0)
	bars_margin.add_theme_constant_override("margin_bottom", 20)
	vbox.add_child(bars_margin)

	var bars_row := HBoxContainer.new()
	bars_row.add_theme_constant_override("separation", 48)
	bars_margin.add_child(bars_row)

	_stat_pct_lbls.clear()
	_stat_bars.clear()

	var spread_pct: float = _get_spread_capacity_pct()
	bars_row.add_child(_make_stat_column("Spread Capacity", spread_pct, COLOUR_SPREAD, 0))

	var det_pct: float = _get_detection_capacity_pct()
	bars_row.add_child(_make_stat_column("Evasion (Detection)", det_pct, COLOUR_DET, 1))

	var cap_pct: float = _get_control_capacity_pct()
	bars_row.add_child(_make_stat_column("Active Control", cap_pct, COLOUR_CAP, 2))

	return panel


func _make_stat_column(label_text: String, fill_pct: float, col: Color, idx: int) -> Control:
	var colv := VBoxContainer.new()
	colv.add_theme_constant_override("separation", 4)
	colv.size_flags_horizontal = Control.SIZE_EXPAND_FILL

	var row := HBoxContainer.new()
	colv.add_child(row)

	var lbl := Label.new()
	lbl.text = label_text
	lbl.add_theme_font_override("font", FONT_BOLD)
	lbl.add_theme_font_size_override("font_size", 10)
	lbl.add_theme_constant_override("letter_spacing", 1)
	lbl.add_theme_color_override("font_color", col)
	lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	row.add_child(lbl)

	var pct := Label.new()
	pct.add_theme_font_override("font", FONT_BOLD)
	pct.add_theme_font_size_override("font_size", 10)
	pct.add_theme_color_override("font_color", Color(0.55, 0.55, 0.55))
	pct.text = "%d%%" % int(fill_pct * 100.0)
	row.add_child(pct)
	_stat_pct_lbls.append(pct)

	var bar := StatBarDraw.new()
	bar.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bar.set_values(fill_pct, 0.0, col)
	colv.add_child(bar)
	_stat_bars.append(bar)

	return colv


func _build_tab_row() -> PanelContainer:
	var wrap := PanelContainer.new()
	var st := StyleBoxFlat.new()
	st.bg_color = Color(0.039, 0.055, 0.078, 0.95)
	st.border_color = BORDER
	st.border_width_top = 1
	st.set_border_width_all(0)
	st.border_width_top = 1
	st.set_content_margin_all(0)
	wrap.add_theme_stylebox_override("panel", st)

	var h := HBoxContainer.new()
	h.add_theme_constant_override("separation", 0)
	wrap.add_child(h)

	_tab_buttons.clear()
	var specs: Array = [
		["SPREAD TIMELINE", 0, COLOUR_SPREAD],
		["DETECTION TIMELINE", 1, COLOUR_DET],
		["CAPABILITY TRUNK", 2, COLOUR_CAP],
	]
	for s in specs:
		var b := Button.new()
		b.text = s[0]
		b.toggle_mode = false
		b.flat = true
		b.focus_mode = Control.FOCUS_NONE
		b.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		b.add_theme_font_override("font", FONT_BOLD)
		b.add_theme_font_size_override("font_size", 13)
		b.add_theme_constant_override("letter_spacing", 1)
		var tab_idx: int = s[1]
		var tab_col: Color = s[2]
		b.pressed.connect(func(): _select_tab(tab_idx))
		h.add_child(b)
		_tab_buttons.append(b)
		b.set_meta("tab_colour", tab_col)

	return wrap


func _style_tab_button(i: int, active: bool) -> void:
	var b: Button = _tab_buttons[i]
	var col: Color = b.get_meta("tab_colour", COLOUR_SPREAD)
	var n := StyleBoxFlat.new()
	var hov := StyleBoxFlat.new()
	n.set_border_width_all(0)
	n.border_width_bottom = 2
	n.set_content_margin_all(16)
	hov.set_border_width_all(0)
	hov.border_width_bottom = 2
	hov.set_content_margin_all(16)
	if active:
		n.bg_color = Color(col.r, col.g, col.b, 0.1)
		n.border_color = col
		hov.bg_color = Color(col.r, col.g, col.b, 0.15)
		hov.border_color = col
		b.add_theme_color_override("font_color", col)
		b.add_theme_color_override("font_hover_color", col.lightened(0.08))
	else:
		n.bg_color = Color(0, 0, 0, 0)
		n.border_color = Color(0, 0, 0, 0)
		hov.bg_color = Color(1, 1, 1, 0.05)
		hov.border_color = Color(0, 0, 0, 0)
		b.add_theme_color_override("font_color", Color(0.45, 0.45, 0.45))
		b.add_theme_color_override("font_hover_color", Color(0.55, 0.55, 0.55))
	b.add_theme_stylebox_override("normal", n)
	b.add_theme_stylebox_override("hover", hov)
	b.add_theme_stylebox_override("pressed", hov)
	b.add_theme_stylebox_override("focus", n)


func _apply_scrollbar_theme() -> void:
	if _scroll == null:
		return
	var grab := StyleBoxFlat.new()
	grab.bg_color = BORDER
	grab.corner_radius_top_left = 3
	grab.corner_radius_top_right = 3
	grab.corner_radius_bottom_left = 3
	grab.corner_radius_bottom_right = 3
	var track := StyleBoxFlat.new()
	track.bg_color = Color(0.039, 0.055, 0.078, 1.0)
	for sb: ScrollBar in [_scroll.get_h_scroll_bar(), _scroll.get_v_scroll_bar()]:
		if sb == null:
			continue
		sb.add_theme_stylebox_override("grabber", grab)
		sb.add_theme_stylebox_override("grabber_highlight", grab)
		sb.add_theme_stylebox_override("grabber_pressed", grab)
		sb.add_theme_stylebox_override("scroll", track)


func _select_tab(idx: int) -> void:
	_selected_tab = idx
	for i in _tab_buttons.size():
		_style_tab_button(i, i == idx)
	_pinned_id = ""
	_hover_id = ""
	_clear_stat_preview()
	if _detail_panel:
		_detail_panel.hide_panel()
	_clear_node_selection()
	_refresh_tree_content()


func _build_footer() -> Control:
	var panel := PanelContainer.new()
	var st := StyleBoxFlat.new()
	st.bg_color = Color(0.039, 0.055, 0.078, 1.0)
	st.border_color = BORDER
	st.border_width_top = 1
	st.set_border_width_all(0)
	st.border_width_top = 1
	st.set_content_margin_all(0)
	panel.add_theme_stylebox_override("panel", st)

	var outer := CenterContainer.new()
	outer.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_top", 16)
	margin.add_theme_constant_override("margin_bottom", 16)
	outer.add_child(margin)

	var pill := PanelContainer.new()
	var pst := StyleBoxFlat.new()
	pst.bg_color = Color(0, 0, 0, 0.5)
	pst.border_color = Color(0.12, 0.12, 0.12)
	pst.set_border_width_all(1)
	pst.set_content_margin_all(12)
	pst.corner_radius_top_left = 999
	pst.corner_radius_top_right = 999
	pst.corner_radius_bottom_left = 999
	pst.corner_radius_bottom_right = 999
	pill.add_theme_stylebox_override("panel", pst)
	margin.add_child(pill)

	var h := HBoxContainer.new()
	h.add_theme_constant_override("separation", 10)
	h.alignment = BoxContainer.ALIGNMENT_CENTER
	pill.add_child(h)

	var pre := Label.new()
	pre.text = "COMPUTE:"
	pre.add_theme_font_override("font", FONT_BOLD)
	pre.add_theme_font_size_override("font_size", 14)
	pre.add_theme_color_override("font_color", COLOUR_CAP)
	h.add_child(pre)

	_footer_cp_value = Label.new()
	_footer_cp_value.add_theme_font_override("font", FONT_BOLD)
	_footer_cp_value.add_theme_font_size_override("font_size", 20)
	_footer_cp_value.add_theme_color_override("font_color", Color.WHITE)
	_footer_cp_value.text = "%d CP" % GameState.cp
	h.add_child(_footer_cp_value)

	panel.add_child(outer)
	return panel


func _refresh_all() -> void:
	_refresh_subtitle()
	_refresh_header_stats()
	_refresh_footer()
	_refresh_tree_content()


func _refresh_subtitle() -> void:
	var mult: float = 1.0
	if _upgrade_engine != null and _upgrade_engine.has_method("get_drift_multiplier"):
		mult = _upgrade_engine.get_drift_multiplier()
	_subtitle.text = (
		"[color=#808080]SYS.BOOT // MULTIPLIER: [/color][color=#%s]×%.1f[/color]"
		% [COLOUR_RED.to_html(false), mult]
	)


func _refresh_header_stats() -> void:
	var spread_pct: float = _get_spread_capacity_pct()
	var det_pct: float = _get_detection_capacity_pct()
	var cap_pct: float = _get_control_capacity_pct()
	var pcts: Array = [spread_pct, det_pct, cap_pct]
	var previews: Array = [_preview_spread, _preview_det, _preview_cap]
	var cols: Array = [COLOUR_SPREAD, COLOUR_DET, COLOUR_CAP]
	for i in mini(_stat_bars.size(), 3):
		_stat_bars[i].set_values(pcts[i], previews[i], cols[i])
	if _stat_pct_lbls.size() >= 3:
		_stat_pct_lbls[0].text = "%d%%" % int(spread_pct * 100.0)
		_stat_pct_lbls[1].text = "%d%%" % int(det_pct * 100.0)
		_stat_pct_lbls[2].text = "%d%%" % int(cap_pct * 100.0)


func _refresh_footer() -> void:
	if _footer_cp_value:
		_footer_cp_value.text = "%d CP" % GameState.cp


func _clear_stat_preview() -> void:
	_preview_spread = 0.0
	_preview_det = 0.0
	_preview_cap = 0.0


func _set_preview_from_effect(effect: Dictionary) -> void:
	_clear_stat_preview()
	if effect.has("change_to_spread_rate"):
		var max_spread := _get_max_spread_effects()
		if max_spread > 0.0:
			_preview_spread = clampf(float(effect["change_to_spread_rate"]) / max_spread, 0.0, 1.0)
	if effect.has("change_to_detection_rating"):
		_preview_det = clampf(float(effect["change_to_detection_rating"]) / 100.0, 0.0, 1.0)
	if effect.has("change_to_control_rate"):
		_preview_cap = clampf(float(effect["change_to_control_rate"]) / 100.0, 0.0, 1.0)


func _get_max_spread_effects() -> float:
	var total := 0.0
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.get("tree", "") != "spread":
			continue
		var val: float = float(data.get("effect", {}).get("change_to_spread_rate", 0.0))
		if val > 0.0:
			total += val
	return total


func _get_spread_capacity_pct() -> float:
	var owned_spread_effects: float = 0.0
	var max_spread_effects: float = 0.0
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.get("tree", "") != "spread":
			continue
		var effect: Dictionary = data.get("effect", {})
		var val: float = float(effect.get("change_to_spread_rate", 0.0))
		if val > 0.0:
			max_spread_effects += val
			if GameState.upgrades_owned.has(uid):
				owned_spread_effects += val
	if max_spread_effects <= 0.0:
		return 0.0
	return clampf(owned_spread_effects / max_spread_effects, 0.0, 1.0)


func _get_detection_capacity_pct() -> float:
	var owned: float = 0.0
	var total: float = 0.0
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.get("tree", "") != "detection":
			continue
		var val: float = float(data.get("effect", {}).get("change_to_detection_rating", 0.0))
		if val > 0.0:
			total += val
			if GameState.upgrades_owned.has(uid):
				owned += val
	return 0.0 if total <= 0.0 else clampf(owned / total, 0.0, 1.0)


func _get_control_capacity_pct() -> float:
	var owned: float = 0.0
	var total: float = 0.0
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.get("tree", "") != "capability":
			continue
		var val: float = float(data.get("effect", {}).get("change_to_control_rate", 0.0))
		if val > 0.0:
			total += val
			if GameState.upgrades_owned.has(uid):
				owned += val
	return 0.0 if total <= 0.0 else clampf(owned / total, 0.0, 1.0)


## Trailing digits from upgrade id (S10→10, CB8→8). Non-numeric suffix → 0.
func _id_trailing_number(uid: String) -> int:
	var end: int = uid.length() - 1
	while end >= 0:
		var code: int = uid.unicode_at(end)
		if code < 48 or code > 57:
			break
		end -= 1
	var tail: String = uid.substr(end + 1)
	if tail.is_empty():
		return 0
	return int(tail)


func _upgrade_sort_tuple(entry: Dictionary) -> Array:
	var data: Dictionary = entry["data"]
	var tier: int = int(data.get("tier", 0))
	var uid: String = str(entry["id"])
	return [tier, _id_trailing_number(uid), uid]


func _upgrade_sort_less(a: Dictionary, b: Dictionary) -> bool:
	var ta: Array = _upgrade_sort_tuple(a)
	var tb: Array = _upgrade_sort_tuple(b)
	if int(ta[0]) != int(tb[0]):
		return int(ta[0]) < int(tb[0])
	if int(ta[1]) != int(tb[1]):
		return int(ta[1]) < int(tb[1])
	return str(ta[2]) < str(tb[2])


func _sorted_for_tree(tree: String) -> Array:
	var out: Array = []
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.is_empty() or str(data.get("tree", "")) != tree:
			continue
		out.append({"id": uid, "data": data})
	out.sort_custom(func(a, b): return _upgrade_sort_less(a, b))
	return out


func _sorted_capability_branch(branch: String) -> Array:
	var out: Array = []
	for uid in DataManager.get_all_upgrade_ids():
		var data := DataManager.get_upgrade(uid)
		if data.is_empty() or str(data.get("tree", "")) != "capability":
			continue
		if str(data.get("branch", "")) != branch:
			continue
		out.append({"id": uid, "data": data})
	out.sort_custom(func(a, b): return _upgrade_sort_less(a, b))
	return out


func _refresh_tree_content() -> void:
	if _tree_host == null:
		return
	var n_children: int = _tree_host.get_child_count()
	for i in range(n_children - 1, -1, -1):
		_tree_host.get_child(i).free()
	_nodes_by_id.clear()

	match _selected_tab:
		0:
			_populate_timeline("spread")
		1:
			_populate_timeline("detection")
		2:
			_populate_capability()


func _populate_timeline(tree_filter: String) -> void:
	var upgrades: Array = _sorted_for_tree(tree_filter)
	if upgrades.is_empty():
		return

	const CANVAS_H := 520.0
	const CENTER_Y := 238.0
	const NODE := 96.0
	const STEP := 144.0 # 96 + 48
	const MARGIN_L := 96.0
	const SPINE_L := 48.0
	const SPINE_R_OFF := 120.0
	const TOP_Y := 48.0
	const BOTTOM_Y := 336.0
	const LINE_W := 4.0
	const LINE_C := Color(0.165, 0.208, 0.271)

	var n: int = upgrades.size()
	var total_width: float = MARGIN_L + float(n - 1) * STEP + NODE + MARGIN_L
	var spine_x2: float = total_width - SPINE_R_OFF

	var canvas := Control.new()
	canvas.custom_minimum_size = Vector2(total_width, CANVAS_H)
	canvas.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var drawer := Control.new()
	drawer.set_anchors_preset(Control.PRESET_FULL_RECT)
	drawer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canvas.add_child(drawer)

	var stems: Array = []
	for i in n:
		var uid: String = upgrades[i]["id"]
		var data: Dictionary = upgrades[i]["data"]
		var is_last: bool = (i == n - 1)
		var node_x: float = MARGIN_L + float(i) * STEP
		var node_y: float
		var cx: float = node_x + NODE * 0.5
		if is_last:
			node_y = CENTER_Y - NODE * 0.5
			stems.append({"x": cx, "y1": CENTER_Y, "y2": CENTER_Y})
		elif (i % 2) == 1:
			node_y = TOP_Y
			stems.append({"x": cx, "y1": TOP_Y + NODE, "y2": CENTER_Y})
		else:
			node_y = BOTTOM_Y
			stems.append({"x": cx, "y1": CENTER_Y, "y2": BOTTOM_Y})

		var node: Control = _build_upgrade_node(uid, data)
		node.position = Vector2(node_x, node_y)
		canvas.add_child(node)

	drawer.draw.connect(func():
		drawer.draw_line(Vector2(SPINE_L, CENTER_Y), Vector2(spine_x2, CENTER_Y), LINE_C, LINE_W)
		for s in stems:
			if abs(s["y1"] - s["y2"]) > 1.0:
				drawer.draw_line(Vector2(s["x"], s["y1"]), Vector2(s["x"], s["y2"]), LINE_C, LINE_W)
	)
	drawer.queue_redraw()

	_tree_host.custom_minimum_size = canvas.custom_minimum_size
	_tree_host.add_child(canvas)


func _populate_capability() -> void:
	var trunk: Array = _sorted_capability_branch("trunk")
	var econ: Array = _sorted_capability_branch("econ")
	var comms: Array = _sorted_capability_branch("comms")
	if trunk.is_empty() and econ.is_empty() and comms.is_empty():
		return

	const CX := 480.0
	const NODE_W := 128.0
	const NODE_H := 148.0
	## upgrades_wireframe: my-10 (40px) + node h-[148px] + my-10 → 228px between node tops
	const VSTEP := 228.0
	## Trunk column mb-16 before fork junction
	const TRUNK_TO_FORK := 64.0

	var y: float = 40.0
	var canvas := Control.new()
	canvas.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var drawer2 := Control.new()
	drawer2.set_anchors_preset(Control.PRESET_FULL_RECT)
	drawer2.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canvas.add_child(drawer2)

	var segs: Array = []
	var trunk_cx: float = CX
	var prev_trunk_cy: float = -1.0

	for item in trunk:
		var node := _build_upgrade_node(item["id"], item["data"])
		node.custom_minimum_size = Vector2(NODE_W, NODE_H)
		node.position = Vector2(CX - NODE_W * 0.5, y)
		canvas.add_child(node)
		var tcy: float = y + NODE_H * 0.5
		if prev_trunk_cy >= 0.0:
			segs.append({"a": Vector2(trunk_cx, prev_trunk_cy), "b": Vector2(trunk_cx, tcy)})
		prev_trunk_cy = tcy
		y += VSTEP

	var fork_y: float
	if trunk.is_empty():
		fork_y = y + TRUNK_TO_FORK
	else:
		fork_y = y - VSTEP + NODE_H + TRUNK_TO_FORK
	segs.append({"a": Vector2(trunk_cx, prev_trunk_cy), "b": Vector2(trunk_cx, fork_y)})
	segs.append({"a": Vector2(CX - 300.0, fork_y), "b": Vector2(CX + 300.0, fork_y)})
	segs.append({"a": Vector2(CX - 300.0, fork_y), "b": Vector2(CX - 300.0, fork_y + 40.0)})
	segs.append({"a": Vector2(CX + 300.0, fork_y), "b": Vector2(CX + 300.0, fork_y + 40.0)})

	y = fork_y + 56.0
	var h_econ := _branch_heading("ECONOMIC BRANCH", CX - 300.0, y - 44.0, COLOUR_ECON)
	var h_comms := _branch_heading("COMMS BRANCH", CX + 300.0, y - 44.0, COLOUR_COMMS)
	h_econ.z_index = 4
	h_comms.z_index = 4

	var econ_y: float = y
	var last_ecy: float = econ_y
	var econ_cx: float = CX - 300.0
	for i in econ.size():
		var node2 := _build_upgrade_node(econ[i]["id"], econ[i]["data"])
		node2.custom_minimum_size = Vector2(NODE_W, NODE_H)
		node2.position = Vector2(econ_cx - NODE_W * 0.5, econ_y)
		canvas.add_child(node2)
		var ecy: float = econ_y + NODE_H * 0.5
		if i == 0:
			segs.append({"a": Vector2(econ_cx, fork_y + 40.0), "b": Vector2(econ_cx, ecy)})
		else:
			segs.append({"a": Vector2(econ_cx, last_ecy), "b": Vector2(econ_cx, ecy)})
		last_ecy = ecy
		econ_y += VSTEP

	var comms_y: float = y
	var last_ccy: float = comms_y
	var comms_cx: float = CX + 300.0
	for j in comms.size():
		var node3 := _build_upgrade_node(comms[j]["id"], comms[j]["data"])
		node3.custom_minimum_size = Vector2(NODE_W, NODE_H)
		node3.position = Vector2(comms_cx - NODE_W * 0.5, comms_y)
		canvas.add_child(node3)
		var ccy: float = comms_y + NODE_H * 0.5
		if j == 0:
			segs.append({"a": Vector2(comms_cx, fork_y + 40.0), "b": Vector2(comms_cx, ccy)})
		else:
			segs.append({"a": Vector2(comms_cx, last_ccy), "b": Vector2(comms_cx, ccy)})
		last_ccy = ccy
		comms_y += VSTEP

	canvas.add_child(h_econ)
	canvas.add_child(h_comms)

	var total_h: float = maxf(econ_y, comms_y) + 80.0
	var total_w: float = 960.0
	canvas.custom_minimum_size = Vector2(total_w, total_h)

	drawer2.draw.connect(func():
		for sg in segs:
			drawer2.draw_line(sg["a"], sg["b"], BORDER, 2.0)
	)
	drawer2.queue_redraw()

	_tree_host.custom_minimum_size = canvas.custom_minimum_size
	_tree_host.add_child(canvas)


func _branch_heading(txt: String, centre_x: float, y: float, col: Color) -> PanelContainer:
	var p := PanelContainer.new()
	var st := StyleBoxFlat.new()
	st.bg_color = Color(0.039, 0.055, 0.078, 1.0)
	st.border_color = Color(col.r, col.g, col.b, 0.4)
	st.set_border_width_all(1)
	st.set_content_margin_all(10)
	st.corner_radius_top_left = 999
	st.corner_radius_top_right = 999
	st.corner_radius_bottom_left = 999
	st.corner_radius_bottom_right = 999
	p.add_theme_stylebox_override("panel", st)
	var l := Label.new()
	l.text = txt
	l.add_theme_font_override("font", FONT_BOLD)
	l.add_theme_font_size_override("font_size", 11)
	l.add_theme_constant_override("letter_spacing", 2)
	l.add_theme_color_override("font_color", col)
	p.add_child(l)
	p.position = Vector2(centre_x - 110.0, y)
	p.custom_minimum_size = Vector2(220, 0)
	return p


func _accent_colour(upgrade_id: String, tree: String) -> Color:
	var ui: Dictionary = DataManager.get_upgrade_ui(upgrade_id)
	if ui.has("accent"):
		var s: String = str(ui["accent"])
		return Color.from_string(s, Color.WHITE)
	match tree:
		"spread":
			return COLOUR_SPREAD
		"detection":
			return COLOUR_DET
		_:
			return COLOUR_CAP


func _icon_texture(upgrade_id: String) -> Texture2D:
	var ui: Dictionary = DataManager.get_upgrade_ui(upgrade_id)
	if not ui.has("icon"):
		return null
	var path: String = str(ui["icon"])
	if path.is_empty() or not ResourceLoader.exists(path):
		return null
	var res: Resource = load(path)
	return res as Texture2D


func _build_upgrade_node(upgrade_id: String, data: Dictionary) -> Control:
	var is_owned: bool = GameState.upgrades_owned.has(upgrade_id)
	var prereqs: Array = data.get("prerequisites", [])
	var prereqs_met: bool = prereqs.all(func(p): return GameState.upgrades_owned.has(str(p)))
	var is_purchasable: bool = not is_owned and prereqs_met
	var accent: Color = _accent_colour(upgrade_id, str(data.get("tree", "")))
	var icon_tex: Texture2D = _icon_texture(upgrade_id)

	var node: UpgradeNodeView = UpgradeNodeView.new()
	node.setup(upgrade_id, str(data.get("tree", "spread")), is_owned, is_purchasable, accent, icon_tex)
	var uid := upgrade_id
	var nref := node
	var dref := data
	node.node_clicked.connect(func(_sid: String): _on_node_clicked(uid, nref))
	node.node_hovered.connect(func(_hid: String): _on_node_hovered(uid, nref, dref))
	node.node_unhovered.connect(func(_u: String): _on_node_unhovered(uid))
	_nodes_by_id[upgrade_id] = node
	return node


func _clear_node_selection() -> void:
	for k in _nodes_by_id:
		var nv: UpgradeNodeView = _nodes_by_id[k] as UpgradeNodeView
		if nv:
			nv.set_selected(false)


func _set_selected_visual(uid: String) -> void:
	for k in _nodes_by_id:
		var nv: UpgradeNodeView = _nodes_by_id[k] as UpgradeNodeView
		if nv:
			nv.set_selected(k == uid)


func _place_detail_near(node: Control) -> void:
	if _detail_panel == null or node == null:
		return
	_detail_panel.reset_size()
	var gr: Rect2 = node.get_global_rect()
	var panel_sz: Vector2 = _detail_panel.get_combined_minimum_size()
	var pos: Vector2 = gr.position + Vector2(gr.size.x + 16.0, 0.0)
	var vp: Vector2 = get_viewport().get_visible_rect().size
	if pos.x + panel_sz.x > vp.x - 8.0:
		pos.x = gr.position.x - panel_sz.x - 16.0
	pos.x = clampf(pos.x, 8.0, vp.x - panel_sz.x - 8.0)
	pos.y = clampf(pos.y, 8.0, vp.y - panel_sz.y - 8.0)
	_detail_panel.set_global_position(pos)


func _on_node_clicked(upgrade_id: String, node: Control) -> void:
	_pinned_id = upgrade_id
	_hover_id = upgrade_id
	_set_selected_visual(upgrade_id)
	var data := DataManager.get_upgrade(upgrade_id)
	var accent := _accent_colour(upgrade_id, str(data.get("tree", "")))
	var owned := GameState.upgrades_owned.has(upgrade_id)
	var prereqs: Array = data.get("prerequisites", [])
	var ok := prereqs.all(func(p): return GameState.upgrades_owned.has(str(p)))
	var purch := not owned and ok
	_set_preview_from_effect(data.get("effect", {}))
	_refresh_header_stats()
	_detail_panel.present(upgrade_id, data, accent, owned, purch)
	_place_detail_near(node)


func _on_node_hovered(upgrade_id: String, node: Control, data: Dictionary) -> void:
	_hover_id = upgrade_id
	if not _pinned_id.is_empty():
		return
	var accent := _accent_colour(upgrade_id, str(data.get("tree", "")))
	var owned := GameState.upgrades_owned.has(upgrade_id)
	var prereqs: Array = data.get("prerequisites", [])
	var ok := prereqs.all(func(p): return GameState.upgrades_owned.has(str(p)))
	var purch := not owned and ok
	_detail_panel.present(upgrade_id, data, accent, owned, purch)
	_place_detail_near(node)


func _on_node_unhovered(upgrade_id: String) -> void:
	if _pinned_id == upgrade_id:
		return
	if _hover_id == upgrade_id:
		_hover_id = ""
	if _pinned_id.is_empty():
		_detail_panel.hide_panel()
		_clear_stat_preview()
		_refresh_header_stats()


func _on_authorize(upgrade_id: String) -> void:
	if _upgrade_engine == null:
		return
	if _upgrade_engine.purchase_upgrade(upgrade_id):
		_refresh_all()
		_pinned_id = ""
		if _detail_panel:
			_detail_panel.hide_panel()
		_clear_node_selection()
	else:
		_msg_dialog.dialog_text = "Cannot authorise upgrade (requirements or insufficient compute)."
		_msg_dialog.popup_centered()


func _on_refund_request(upgrade_id: String) -> void:
	_pending_refund_id = upgrade_id
	_refund_dialog.dialog_text = "Refund %s? Base CP only will be returned (GDD §1.4)." % upgrade_id
	_refund_dialog.popup_centered()


func _on_refund_confirmed() -> void:
	if _pending_refund_id.is_empty() or _upgrade_engine == null:
		return
	var id: String = _pending_refund_id
	_pending_refund_id = ""
	if _upgrade_engine.refund_upgrade(id):
		_refresh_all()
		_pinned_id = ""
		if _detail_panel:
			_detail_panel.hide_panel()
		_clear_node_selection()
	else:
		_msg_dialog.dialog_text = "Cannot refund: dependent upgrades still owned or invalid state."
		_msg_dialog.popup_centered()


func _unhandled_input(event: InputEvent) -> void:
	if not visible:
		return
	if event.is_action_pressed("ui_cancel"):
		close()
		get_viewport().set_input_as_handled()


func _on_upgrade_changed(_id: String) -> void:
	_refresh_all()


func _on_cp_changed(_new_cp: int) -> void:
	_refresh_footer()


class StatBarDraw extends Control:
	var _main_pct: float = 0.0
	var _preview_frac: float = 0.0
	var _fill: Color = Color.WHITE
	var _track_sb: StyleBoxFlat
	var _fill_sb: StyleBoxFlat

	func _init() -> void:
		custom_minimum_size.y = 10

	func _ready() -> void:
		_track_sb = StyleBoxFlat.new()
		_track_sb.bg_color = Color(0.12, 0.12, 0.12)
		_track_sb.corner_radius_top_left = 5
		_track_sb.corner_radius_top_right = 5
		_track_sb.corner_radius_bottom_left = 5
		_track_sb.corner_radius_bottom_right = 5
		_fill_sb = StyleBoxFlat.new()
		_fill_sb.corner_radius_top_left = 5
		_fill_sb.corner_radius_top_right = 5
		_fill_sb.corner_radius_bottom_left = 5
		_fill_sb.corner_radius_bottom_right = 5

	func set_values(main: float, preview: float, col: Color) -> void:
		_main_pct = clampf(main, 0.0, 1.0)
		_preview_frac = clampf(preview, 0.0, 1.0)
		_fill = col
		queue_redraw()

	func _draw() -> void:
		var r := Rect2(Vector2.ZERO, size)
		draw_style_box(_track_sb, r)
		var fw: float = r.size.x * _main_pct
		if fw > 0.5:
			_fill_sb.bg_color = _fill
			draw_style_box(_fill_sb, Rect2(0, 0, fw, r.size.y))
		var pw: float = r.size.x * _preview_frac
		if pw > 0.5:
			var psb := StyleBoxFlat.new()
			psb.bg_color = Color(1, 1, 1, 0.55)
			psb.corner_radius_top_left = 5
			psb.corner_radius_top_right = 5
			psb.corner_radius_bottom_left = 5
			psb.corner_radius_bottom_right = 5
			draw_style_box(psb, Rect2(0, 0, pw, r.size.y))
