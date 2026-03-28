extends Control

## Wireframe `wireframe.jsx` World Data panel: left slide-out (~460px), Overview / Data tabs,
## exclusive with country detail and upgrades (HUD coordinates).

const PANEL_WIDTH := 460.0
const INSET_TOP := 112.0
const INSET_BOTTOM := 112.0
const SLIDE_DURATION := 0.3

signal open_state_changed(is_open: bool)

const COLOR_CYAN := Color(0.024, 0.714, 0.831, 1)
const COLOR_PURPLE := Color(0.659, 0.333, 0.969, 1)
const COLOR_RED := Color(0.863, 0.149, 0.149, 1)

@onready var _root_panel: PanelContainer = $RootPanel
@onready var _tab_overview: Button = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/TabOverview
@onready var _tab_data: Button = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/TabData
@onready var _close_button: Button = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/CloseButton
@onready var _scroll_overview: ScrollContainer = $RootPanel/OuterVBox/ScrollOverview
@onready var _overview_vbox: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox
@onready var _influence_fill: ColorRect = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/GlobalCard/GlobalVBox/InfluenceBlock/InfluenceMeter/InfluenceFill
@onready var _influence_value: Label = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/GlobalCard/GlobalVBox/InfluenceBlock/InfluenceHeader/InfluenceValue
@onready var _regulation_fill: ColorRect = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/GlobalCard/GlobalVBox/RegulationBlock/RegulationMeter/RegulationFill
@onready var _regulation_value: Label = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/GlobalCard/GlobalVBox/RegulationBlock/RegulationHeader/RegulationValue
@onready var _cp_breakdown_vbox: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/CPBreakdownSection/CPBreakdownVBox
@onready var _most_compromised_vbox: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/LeaderboardsRow/MostCompromised/MostVBox
@onready var _least_compromised_vbox: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/LeaderboardsRow/LeastCompromised/LeastVBox
@onready var _active_effects_vbox: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/OverviewMargin/OverviewVBox/ActiveEffectsSection/ActiveEffectsVBox
@onready var _data_tree: Tree = $RootPanel/OuterVBox/TreeData

var _tween: Tween = null
var _panel_open: bool = false
var _world_tab: int = 0 ## 0 overview, 1 data
var _data_dirty: bool = false
var _overview_dirty: bool = false

## Sort: column index maps to Tree columns; 0=name, 1=avg, 2=min, 3+=sector index
var _sort_column: int = 1
var _sort_descending: bool = true

var _style_tab_idle: StyleBoxFlat
var _style_tab_active: StyleBoxFlat


func _ready() -> void:
	#region agent log
	var _gs_script: Script = GameState.get_script()
	var _has_sector := false
	var _const_keys: Array = []
	if _gs_script is GDScript:
		var _cm: Dictionary = (_gs_script as GDScript).get_script_constant_map()
		_const_keys = _cm.keys()
		_has_sector = _const_keys.has("SECTOR_IDS")
	var _sig_names: PackedStringArray = []
	for _p in GameState.get_signal_list():
		if _p is Dictionary:
			_sig_names.append(str(_p.get("name", "")))
	var _f := FileAccess.open("/home/hamza/Storage/Aria/.cursor/debug.log", FileAccess.APPEND)
	if _f:
		_f.store_line(JSON.stringify({
			"timestamp": Time.get_ticks_msec(),
			"location": "world_data_panel.gd:_ready:probe",
			"message": "GameState API probe before SECTOR_IDS use",
			"data": {
				"has_sector_ids_const": _has_sector,
				"gamestate_script": str(_gs_script.resource_path) if _gs_script else "",
				"has_sector_infiltration_signal": _sig_names.has("sector_infiltration_changed"),
				"constant_key_count": _const_keys.size()
			},
			"hypothesisId": "H1-H4"
		}))
		_f.close()
	#endregion
	custom_minimum_size = Vector2(PANEL_WIDTH, 0)
	_style_tab_idle = _make_tab_stylebox(false)
	_style_tab_active = _make_tab_stylebox(true)
	_tab_overview.pressed.connect(func() -> void: _set_world_tab(0))
	_tab_data.pressed.connect(func() -> void: _set_world_tab(1))
	_close_button.pressed.connect(close)
	_data_tree.hide_root = true
	_data_tree.columns = 9
	_data_tree.column_titles_visible = true
	_data_tree.set_column_title(0, "NODE")
	_data_tree.set_column_title(1, "AVG")
	_data_tree.set_column_title(2, "MIN")
	var abbrevs: PackedStringArray = ["TEC", "FIN", "MED", "HLC", "GOV", "MIL"]
	for i in range(GameState.SECTOR_IDS.size()):
		_data_tree.set_column_title(i + 3, abbrevs[i])
	_data_tree.set_column_expand(0, true)
	_data_tree.set_column_expand(1, false)
	_data_tree.set_column_expand(2, false)
	for j in range(3, 9):
		_data_tree.set_column_expand(j, false)
	_data_tree.set_column_custom_minimum_width(1, 44)
	_data_tree.set_column_custom_minimum_width(2, 44)
	for k in range(3, 9):
		_data_tree.set_column_custom_minimum_width(k, 40)
	if not _data_tree.column_title_clicked.is_connected(_on_tree_column_title_clicked):
		_data_tree.column_title_clicked.connect(_on_tree_column_title_clicked)
	if not _data_tree.item_mouse_selected.is_connected(_on_tree_item_mouse_selected):
		_data_tree.item_mouse_selected.connect(_on_tree_item_mouse_selected)

	GameState.regulation_changed.connect(func(_v: float) -> void: _refresh_overview_if_visible())
	GameState.cp_per_sec_changed.connect(func(_v: float) -> void: _refresh_overview_if_visible())
	GameState.upgrades_owned_changed.connect(func(_u: Array[String]) -> void: _refresh_overview_if_visible())
	GameState.sector_infiltration_changed.connect(_on_sector_infiltration_changed)
	GameState.state_reset.connect(_on_game_state_reset)

	EventBus.close_world_data_requested.connect(close_if_open)

	position = Vector2(-PANEL_WIDTH, INSET_TOP)
	visible = false
	_set_world_tab(0)
	call_deferred("_apply_layout")


func is_open() -> bool:
	return _panel_open


func toggle() -> void:
	if _panel_open:
		close()
	else:
		open()


func open() -> void:
	_close_exclusive_panels()
	_kill_tween_if_running()
	_refresh_all_content()
	_panel_open = true
	open_state_changed.emit(true)
	visible = true
	_apply_layout()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.tween_property(self, "position:x", 0.0, SLIDE_DURATION)


func close() -> void:
	if not _panel_open:
		return
	_kill_tween_if_running()
	_panel_open = false
	open_state_changed.emit(false)
	_tween = create_tween()
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.set_ease(Tween.EASE_IN)
	_tween.tween_property(self, "position:x", -PANEL_WIDTH, SLIDE_DURATION)
	await _tween.finished
	visible = false


func close_if_open() -> void:
	if _panel_open:
		close()


func _close_exclusive_panels() -> void:
	var hud: CanvasLayer = get_tree().get_first_node_in_group("hud") as CanvasLayer
	if hud == null:
		return
	var up: Node = hud.get_node_or_null("UpgradePanel")
	if up != null and up.has_method("close_if_open"):
		up.call("close_if_open")
	var cd: Node = hud.get_node_or_null("CountryDetailLayer/CountryDetailPanel")
	if cd != null and cd.has_method("close"):
		cd.call("close")


func _kill_tween_if_running() -> void:
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = null


func _apply_layout() -> void:
	var h: float = get_viewport_rect().size.y - INSET_TOP - INSET_BOTTOM
	size = Vector2(PANEL_WIDTH, h)
	if is_instance_valid(_root_panel):
		_root_panel.custom_minimum_size = Vector2(PANEL_WIDTH, h)


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_apply_layout()


func _make_tab_stylebox(active: bool) -> StyleBoxFlat:
	var s := StyleBoxFlat.new()
	s.bg_color = Color(0, 0, 0, 0)
	s.set_border_width_all(0)
	s.set_border_width(SIDE_BOTTOM, 2)
	s.border_color = Color(0.133, 0.827, 0.933, 1.0) if active else Color(0, 0, 0, 0)
	s.content_margin_left = 8
	s.content_margin_right = 8
	s.content_margin_top = 10
	s.content_margin_bottom = 10
	return s


func _set_world_tab(tab: int) -> void:
	_world_tab = clampi(tab, 0, 1)
	var overview_on := _world_tab == 0
	_scroll_overview.visible = overview_on
	_data_tree.visible = not overview_on
	var active_c := Color(0.133, 0.827, 0.933, 1.0)
	var idle_c := Color(0.45, 0.52, 0.62, 1.0)
	_tab_overview.add_theme_color_override(&"font_color", active_c if overview_on else idle_c)
	_tab_data.add_theme_color_override(&"font_color", active_c if not overview_on else idle_c)
	_tab_overview.add_theme_stylebox_override(&"normal", _style_tab_active if overview_on else _style_tab_idle)
	_tab_overview.add_theme_stylebox_override(&"hover", _tab_overview.get_theme_stylebox(&"normal"))
	_tab_overview.add_theme_stylebox_override(&"pressed", _tab_overview.get_theme_stylebox(&"normal"))
	_tab_overview.add_theme_stylebox_override(&"focus", _tab_overview.get_theme_stylebox(&"normal"))
	_tab_data.add_theme_stylebox_override(&"normal", _style_tab_active if not overview_on else _style_tab_idle)
	_tab_data.add_theme_stylebox_override(&"hover", _tab_data.get_theme_stylebox(&"normal"))
	_tab_data.add_theme_stylebox_override(&"pressed", _tab_data.get_theme_stylebox(&"normal"))
	_tab_data.add_theme_stylebox_override(&"focus", _tab_data.get_theme_stylebox(&"normal"))
	if overview_on:
		_refresh_overview()
	else:
		_rebuild_data_tree()


func _on_sector_infiltration_changed(_country_id: String, _sector_id: String, _value: float) -> void:
	_refresh_data_if_visible()
	_refresh_overview_if_visible()


func _on_game_state_reset() -> void:
	if visible:
		_refresh_all_content()


func _refresh_overview_if_visible() -> void:
	if visible and _world_tab == 0:
		_overview_dirty = true


func _refresh_data_if_visible() -> void:
	if visible and _world_tab == 1:
		_data_dirty = true


func _process(_delta: float) -> void:
	if not visible:
		return
	if _overview_dirty and _world_tab == 0:
		_refresh_overview()
		_overview_dirty = false
	if _data_dirty and _world_tab == 1:
		_rebuild_data_tree()
		_data_dirty = false


func _refresh_all_content() -> void:
	_refresh_overview()
	if _world_tab == 1:
		_rebuild_data_tree()


func _refresh_overview() -> void:
	var gi: float = GameState.get_global_influence()
	var reg: float = GameState.regulation
	_influence_value.text = "%.2f%%" % gi
	_regulation_value.text = "%.1f%%" % reg
	call_deferred("_sync_global_meters")

	for c in _cp_breakdown_vbox.get_children():
		c.queue_free()
	var bd: Dictionary = CPEngine.get_income_breakdown()
	var base_rate: float = float(bd.get("base", 0.0))
	_cp_breakdown_vbox.add_child(_make_cp_row("Base Income", base_rate))
	var sectors: Array = bd.get("countries", bd.get("sectors", []))
	for s: Variant in sectors:
		if s is not Dictionary:
			continue
		var d: Dictionary = s
		var nm: String = str(d.get("name", "?"))
		var rate: float = float(d.get("rate", 0.0))
		_cp_breakdown_vbox.add_child(_make_cp_row(nm, rate))

	_fill_leaderboard(_most_compromised_vbox, _top_country_ids_by_avg(true, 3), true)
	_fill_leaderboard(_least_compromised_vbox, _top_country_ids_by_avg(false, 3), false)

	for c in _active_effects_vbox.get_children():
		c.queue_free()
	for uid: String in GameState.upgrades_owned:
		var udata: Dictionary = DataManager.get_upgrade(uid)
		if udata.is_empty():
			continue
		var tree: String = str(udata.get("tree", ""))
		if tree != "capabilities" and tree != "deception":
			continue
		var title: String = str(udata.get("name", uid))
		var eff: Variant = udata.get("effect", {})
		var desc: String = ""
		if eff is Dictionary:
			desc = str(eff.get("description", ""))
		if desc.length() > 120:
			desc = desc.substr(0, 117) + "..."
		_active_effects_vbox.add_child(_make_effect_row(title, desc if not desc.is_empty() else "Active."))


func _make_cp_row(label: String, rate: float) -> HBoxContainer:
	var row := HBoxContainer.new()
	row.add_theme_constant_override(&"separation", 8)
	var left := Label.new()
	left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	left.text = label
	left.add_theme_color_override(&"font_color", Color(0.55, 0.6, 0.7, 1))
	left.add_theme_font_size_override(&"font_size", 12)
	var right := Label.new()
	right.text = "+%.1f/s" % rate
	right.add_theme_color_override(&"font_color", Color(0, 0.78, 0.88, 1))
	right.add_theme_font_size_override(&"font_size", 12)
	row.add_child(left)
	row.add_child(right)
	return row


func _make_effect_row(title: String, subtitle: String) -> PanelContainer:
	var wrap := PanelContainer.new()
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.06, 0.09, 0.15, 0.6)
	sb.set_border_width_all(1)
	sb.border_color = Color(0.2, 0.25, 0.32, 0.5)
	sb.content_margin_left = 8
	sb.content_margin_top = 8
	sb.content_margin_right = 8
	sb.content_margin_bottom = 8
	wrap.add_theme_stylebox_override(&"panel", sb)
	var inner := HBoxContainer.new()
	inner.add_theme_constant_override(&"separation", 10)
	var mark := Label.new()
	mark.text = "✓"
	mark.add_theme_color_override(&"font_color", Color(0, 0.78, 0.88, 1))
	var col := VBoxContainer.new()
	var t := Label.new()
	t.text = title
	t.add_theme_color_override(&"font_color", Color(0.7, 0.95, 1, 1))
	t.add_theme_font_size_override(&"font_size", 12)
	var s := Label.new()
	s.text = subtitle
	s.add_theme_color_override(&"font_color", Color(0.55, 0.6, 0.65, 1))
	s.add_theme_font_size_override(&"font_size", 10)
	s.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	col.add_child(t)
	col.add_child(s)
	inner.add_child(mark)
	inner.add_child(col)
	wrap.add_child(inner)
	return wrap


func _fill_leaderboard(box: VBoxContainer, ids: Array, high: bool) -> void:
	for c in box.get_children():
		c.queue_free()
	for cid: Variant in ids:
		if cid is not String:
			continue
		var id: String = cid
		var nm := id
		var cdata: Dictionary = DataManager.get_country(id)
		if not cdata.is_empty():
			nm = str(cdata.get("name", id))
		var row := HBoxContainer.new()
		var name_l := Label.new()
		name_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		name_l.text = nm
		name_l.add_theme_font_size_override(&"font_size", 11)
		name_l.add_theme_color_override(&"font_color", Color(0.75, 0.8, 0.88, 1) if high else Color(0.55, 0.58, 0.62, 1))
		var val := Label.new()
		var av := _average_infiltration(id)
		val.text = "%d%%" % int(round(av))
		val.add_theme_font_size_override(&"font_size", 11)
		val.add_theme_color_override(&"font_color", Color(0, 0.78, 0.88, 1) if high else Color(0.45, 0.5, 0.55, 1))
		row.add_child(name_l)
		row.add_child(val)
		box.add_child(row)


func _average_infiltration(country_id: String) -> float:
	var sum := 0.0
	for sector_id in GameState.SECTOR_IDS:
		sum += GameState.get_sector_infiltration(country_id, sector_id)
	return sum / float(GameState.SECTOR_IDS.size())


## Live order from `GameState` infiltration (same average as country detail / Data tab). Tie-break: stable country id.
func _ordered_country_ids_by_avg(highest_first: bool) -> Array[String]:
	var ids: Array[String] = []
	ids.assign(GameState.COUNTRY_IDS)
	ids.sort_custom(func(a: String, b: String) -> bool:
		var av_a: float = _average_infiltration(a)
		var av_b: float = _average_infiltration(b)
		if is_equal_approx(av_a, av_b):
			return a < b
		if highest_first:
			return av_a > av_b
		return av_a < av_b
	)
	return ids


func _top_country_ids_by_avg(highest_first: bool, count: int) -> Array[String]:
	var ordered := _ordered_country_ids_by_avg(highest_first)
	var n: int = mini(count, ordered.size())
	return ordered.slice(0, n)


func _on_tree_column_title_clicked(column: int, _mb: int) -> void:
	if column == _sort_column:
		_sort_descending = not _sort_descending
	else:
		_sort_column = column
		_sort_descending = column != 0
	_rebuild_data_tree()


func _rebuild_data_tree() -> void:
	_data_tree.clear()
	var root := _data_tree.create_item()
	var rows: Array[Dictionary] = []
	for cid in GameState.COUNTRY_IDS:
		var avg := _average_infiltration(cid)
		var min_v := 100.0
		var max_v := 0.0
		var sectors: Dictionary = {}
		for s in GameState.SECTOR_IDS:
			var v: float = GameState.get_sector_infiltration(cid, s)
			sectors[s] = v
			min_v = minf(min_v, v)
			max_v = maxf(max_v, v)
		var cdata: Dictionary = DataManager.get_country(cid)
		var nm: String = str(cdata.get("name", cid)) if not cdata.is_empty() else cid
		rows.append({
			"id": cid,
			"name": nm,
			"avg": avg,
			"min": min_v,
			"max": max_v,
			"sectors": sectors,
		})

	rows.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		return _compare_rows(a, b)
	)

	for row: Dictionary in rows:
		var it := _data_tree.create_item(root)
		var cid: String = row["id"]
		it.set_metadata(0, cid)
		it.set_text(0, row["name"])
		it.set_text(1, "%d%%" % int(round(row["avg"])))
		it.set_text(2, "%d%%" % int(round(row["min"])))
		for i in range(GameState.SECTOR_IDS.size()):
			var sid: String = GameState.SECTOR_IDS[i]
			var val: float = float(row["sectors"].get(sid, 0.0))
			var is_locked := val <= 0.001
			if is_locked:
				it.set_text(i + 3, "—")
				it.set_custom_color(i + 3, Color(0.45, 0.52, 0.62, 1))
			else:
				it.set_text(i + 3, "%d%%" % int(round(val)))
				var intensity := val / 100.0
				var bg := Color(0.024, 0.714, 0.831, intensity * 0.5)
				it.set_custom_bg_color(i + 3, bg)
				var tc := Color.WHITE if val > 60.0 else Color(0.8, 0.85, 0.9, 1)
				it.set_custom_color(i + 3, tc)
		it.set_custom_color(1, Color(0, 0.78, 0.88, 1))


func _compare_rows(a: Dictionary, b: Dictionary) -> bool:
	var col := _sort_column
	var va: Variant
	var vb: Variant
	if col == 0:
		va = str(a["name"]).to_lower()
		vb = str(b["name"]).to_lower()
	elif col == 1:
		va = float(a["avg"])
		vb = float(b["avg"])
	elif col == 2:
		va = float(a["min"])
		vb = float(b["min"])
	else:
		var si: int = col - 3
		if si >= 0 and si < GameState.SECTOR_IDS.size():
			var sid: String = GameState.SECTOR_IDS[si]
			va = float(a["sectors"].get(sid, 0.0))
			vb = float(b["sectors"].get(sid, 0.0))
		else:
			va = 0.0
			vb = 0.0
	var less: bool = false
	if va is String:
		less = (va as String) < (vb as String)
	else:
		less = (va as float) < (vb as float)
	if _sort_descending:
		return not less
	return less


func _sync_global_meters() -> void:
	var p_inf := _influence_fill.get_parent() as Control
	var p_reg := _regulation_fill.get_parent() as Control
	if p_inf == null or p_reg == null:
		return
	var meter_w: float = maxf(40.0, p_inf.size.x)
	var gi: float = GameState.get_global_influence()
	var reg: float = GameState.regulation
	_influence_fill.size = Vector2(meter_w * clampf(gi / 100.0, 0.0, 1.0), _influence_fill.size.y)
	_regulation_fill.size = Vector2(meter_w * clampf(reg / 100.0, 0.0, 1.0), _regulation_fill.size.y)


func _on_tree_item_mouse_selected(item: TreeItem, mouse_button_index: int) -> void:
	if mouse_button_index != MOUSE_BUTTON_LEFT:
		return
	if item == null:
		return
	var cid: Variant = item.get_metadata(0)
	if cid == null:
		return
	var s := str(cid)
	if s.is_empty():
		return
	_open_country_from_data(s)


func _open_country_from_data(country_id: String) -> void:
	close()
	var hud: CanvasLayer = get_tree().get_first_node_in_group("hud") as CanvasLayer
	if hud == null:
		return
	var cdp: Node = hud.get_node_or_null("CountryDetailLayer/CountryDetailPanel")
	if cdp != null and cdp.has_method("open"):
		cdp.call("open", country_id)
