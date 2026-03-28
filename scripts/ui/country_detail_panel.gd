extends Control

## Wireframe-style country detail panel (`wireframe.jsx`): left slide-out, NODE DETAILS header,
## infiltration bar, population / regulation stat cards, sector vulnerability rows, footer CTA.

const PANEL_WIDTH := 460.0
const INSET_TOP := 112.0
const INSET_BOTTOM := 112.0
const SLIDE_DURATION := 0.3
const KERNEL_SEED_COST := 15.0

const PATH_COUNTRIES := "res://data/countries.json"
const PATH_SECTORS := "res://data/sectors.json"
const COUNTERMEASURE_CARD_SCENE: PackedScene = preload("res://scenes/ui/countermeasure_card.tscn")
const COUNTERMEASURES_DATA_PATH: String = "res://data/countermeasures.json"

const COLOR_CYAN_FILL := Color(0.024, 0.714, 0.831, 1)
const COLOR_PURPLE_FILL := Color(0.6, 0.35, 0.95, 1)
const COLOR_STATUS_PURPLE := Color(0.7, 0.55, 0.98, 1)
const COLOR_STAR_ON := Color(0.98, 0.82, 0.35, 1)
const COLOR_STAR_OFF := Color(0.22, 0.28, 0.36, 0.55)
const COLOR_FORMAL_REVIEW := Color(0.961, 0.651, 0.137, 1) ## GDD §4.4 / CountryNode
const COLOR_PUSHBACK := Color(0.906, 0.298, 0.235, 1) ## WorldMap pushback accent

## `wireframe.jsx` country panel tabs: STATUS = cyan underline/text, COUNTERMEASURES = amber.
const COLOR_TAB_TEXT_CYAN := Color(0.404, 0.91, 0.976, 1)
const COLOR_TAB_TEXT_AMBER := Color(0.988, 0.827, 0.302, 1)
const COLOR_TAB_TEXT_IDLE := Color(0.39, 0.45, 0.55, 1)
const COLOR_TAB_BORDER_CYAN := Color(0.133, 0.827, 0.933, 1)
const COLOR_TAB_BORDER_AMBER := Color(0.996, 0.75, 0.3, 1)

## Maps `countries.json` display `type` strings to keys used in `sectors.json` / `sector_chains.json`.
const _COUNTRY_TYPE_TO_KEY := {
	"Tech Hub": "tech_hub",
	"Financial Hub": "financial_hub",
	"Military State": "military_state",
	"Media Capital": "media_capital",
	"Healthcare Leader": "healthcare_leader",
	"Gov. Stronghold": "gov_stronghold",
}

@onready var _root_panel: PanelContainer = $RootPanel
@onready var _country_title: Label = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/HeaderLeft/CountryTitle
@onready var _difficulty_block: VBoxContainer = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/HeaderLeft/DifficultyBlock
@onready var _difficulty_rating_label: Label = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/HeaderLeft/DifficultyBlock/DifficultyCard/DifficultyInner/DifficultyRow/DifficultyRatingLabel
@onready var _star_hbox: HBoxContainer = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/HeaderLeft/DifficultyBlock/DifficultyCard/DifficultyInner/DifficultyRow/StarHBox
@onready var _status_value: Label = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/HeaderLeft/StatusLine/StatusValue
@onready var _close_button: Button = $RootPanel/OuterVBox/HeaderStripe/HeaderMargin/HeaderRow/CloseButton
@onready var _tab_overview: Button = $RootPanel/OuterVBox/TabMargin/TabRow/TabOverview
@onready var _tab_countermeasures: Button = $RootPanel/OuterVBox/TabMargin/TabRow/TabCountermeasures
@onready var _scroll_overview: ScrollContainer = $RootPanel/OuterVBox/ScrollOverview
@onready var _countermeasures_block: Control = $RootPanel/OuterVBox/CountermeasuresBlock
@onready var _scroll_countermeasures: ScrollContainer = $RootPanel/OuterVBox/CountermeasuresBlock/ScrollCountermeasures
@onready var _infil_pct: Label = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/InfilBlock/InfilHeaderRow/InfilPct
@onready var _infil_bar: Control = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/InfilBlock/InfilBar
@onready var _infil_fill: ColorRect = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/InfilBlock/InfilBar/InfilBarFill
@onready var _seed_bubble_section: Control = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/SeedBubbleSection
@onready var _seed_bubble_label: Label = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/SeedBubbleSection/SeedBubbleLabel
@onready var _pop_value: Label = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/StatsGrid/PopCard/PopVBox/PopValue
@onready var _reg_value: Label = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/StatsGrid/RegCard/RegVBox/RegValue
@onready var _active_status_rows: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/ActiveStatusSection/ActiveStatusRows
@onready var _sector_rows: VBoxContainer = $RootPanel/OuterVBox/ScrollOverview/ScrollMargin/ScrollVBox/SectorSection/SectorRows
@onready var _footer_deploy: Button = $RootPanel/OuterVBox/Footer/FooterMargin/FooterStack/FooterDeploy
@onready var _footer_full: Label = $RootPanel/OuterVBox/Footer/FooterMargin/FooterStack/FooterFull
@onready var _footer_progress: Label = $RootPanel/OuterVBox/Footer/FooterMargin/FooterStack/FooterProgress
@onready var _card_grid: GridContainer = $RootPanel/OuterVBox/CountermeasuresBlock/ScrollCountermeasures/CountermeasureMargin/CountermeasureVBox/CardGrid
@onready var _lock_banner: Label = $RootPanel/OuterVBox/CountermeasuresBlock/LockBanner
@onready var _confirmation_popup: PanelContainer = $ConfirmationPopup
@onready var _popup_text: Label = $ConfirmationPopup/VBoxContainer/PopupText
@onready var _confirm_button: Button = $ConfirmationPopup/VBoxContainer/ButtonRow/ConfirmButton
@onready var _cancel_button: Button = $ConfirmationPopup/VBoxContainer/ButtonRow/CancelButton
@onready var _tooltip_panel: PanelContainer = $TooltipPanel
@onready var _tooltip_label: Label = $TooltipPanel/TooltipLabel

var _tween: Tween = null
var _countries_data: Dictionary = {}
var _country_by_id: Dictionary = {}
var _sector_by_id: Dictionary = {}
var _open_country_id: String = ""
var _countermeasures: Array = []
var _pending_id: String = ""
var _exclusive_event_ids: Array = []

var _sb_deploy_normal: StyleBoxFlat
var _sb_deploy_hover: StyleBoxFlat
var _star_labels: Array[Label] = []
var _style_tab_idle: StyleBoxFlat
var _style_tab_active_cyan: StyleBoxFlat
var _style_tab_active_amber: StyleBoxFlat


func _ready() -> void:
	custom_minimum_size = Vector2(PANEL_WIDTH, 0)
	_style_tab_idle = _make_tab_stylebox(false)
	_style_tab_active_cyan = _make_tab_stylebox(true, true)
	_style_tab_active_amber = _make_tab_stylebox(true, false)
	_tab_overview.add_theme_font_size_override(&"font_size", 10)
	_tab_countermeasures.add_theme_font_size_override(&"font_size", 10)
	for c in _star_hbox.get_children():
		if c is Label:
			_star_labels.append(c as Label)
	_load_static_data()
	_load_countermeasures()
	_build_countermeasure_cards()
	_close_button.pressed.connect(close)
	_tab_overview.pressed.connect(func() -> void: _set_tab(0))
	_tab_countermeasures.pressed.connect(func() -> void: _set_tab(1))
	_footer_deploy.pressed.connect(_on_footer_deploy_pressed)
	_confirm_button.pressed.connect(_on_confirm_deploy)
	_cancel_button.pressed.connect(_on_cancel_deploy)
	_init_footer_button_styles()
	_apply_footer_button_styles()
	_confirmation_popup.hide()
	_lock_banner.hide()
	_set_tab(0)
	position = Vector2(-PANEL_WIDTH, INSET_TOP)
	visible = false
	GameState.sector_infiltration_changed.connect(_on_sector_infiltration_changed)
	GameState.sector_unlocked_changed.connect(_on_sector_unlock_state_changed)
	GameState.sector_lockouts_changed.connect(_on_sector_lockouts_changed)
	GameState.cp_changed.connect(_on_cp_changed_for_footer)
	GameState.active_effects_changed.connect(_on_active_effects_changed)
	EventBus.countermeasure_cooldown_changed.connect(_on_cooldown_changed)
	EventBus.countermeasure_used.connect(_on_countermeasure_used)
	EventBus.cp_changed.connect(func(_new_value: float): _refresh_all_cards())
	EventBus.event_activated.connect(_on_event_activated_from_bus)
	if EventBus.has_signal("event_dismissed"):
		EventBus.event_dismissed.connect(_on_event_cleared)
	EventBus.event_expired.connect(_on_event_cleared)
	if not SeedBubbleManager.active_seed_bubbles_changed.is_connected(_on_seed_bubbles_changed):
		SeedBubbleManager.active_seed_bubbles_changed.connect(_on_seed_bubbles_changed)
	set_process(false)
	call_deferred("_apply_layout")


func _on_sector_infiltration_changed(country_id: String, _sector_id: String, _value: float) -> void:
	if visible and country_id == _open_country_id:
		_populate(country_id)


func _on_sector_unlock_state_changed(country_id: String, _sector_id: String, _value: bool) -> void:
	if visible and country_id == _open_country_id:
		_populate(country_id)


func _on_sector_lockouts_changed(_lockouts: Dictionary) -> void:
	if visible and not _open_country_id.is_empty():
		_populate(_open_country_id)


func _on_cp_changed_for_footer(_v: float) -> void:
	if not visible or _open_country_id.is_empty():
		return
	_set_footer_mode(_average_infiltration(_open_country_id))


func _on_active_effects_changed(country_id: String, _effects: Array) -> void:
	if visible and country_id == _open_country_id:
		_rebuild_active_status_rows(country_id)
		_sync_active_status_process()


func _on_seed_bubbles_changed() -> void:
	if visible and not _open_country_id.is_empty():
		_update_seed_bubble_section(_open_country_id)


func open(country_id: String) -> void:
	_open_country_id = country_id
	_kill_tween_if_running()
	_populate(country_id)
	_set_tab(0)
	visible = true
	_apply_layout()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.tween_property(self, "position:x", 0.0, SLIDE_DURATION)


func close() -> void:
	set_process(false)
	_open_country_id = ""
	_confirmation_popup.hide()
	_pending_id = ""
	_kill_tween_if_running()
	_tween = create_tween()
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.set_ease(Tween.EASE_IN)
	_tween.tween_property(self, "position:x", -PANEL_WIDTH, SLIDE_DURATION)
	await _tween.finished
	visible = false


func _kill_tween_if_running() -> void:
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = null


func _populate(country_id: String) -> void:
	if not _country_by_id.has(country_id):
		_country_title.text = country_id
		if is_instance_valid(_difficulty_block):
			_difficulty_block.visible = false
		_status_value.text = "Unknown"
		_status_value.add_theme_color_override(&"font_color", Color(0.133, 0.827, 0.933, 1))
		_infil_pct.text = "0%"
		_infil_fill.size = Vector2(0, _infil_fill.size.y)
		_infil_fill.color = COLOR_CYAN_FILL
		_pop_value.text = "—"
		_reg_value.text = "0%"
		_clear_sector_rows()
		_clear_active_status_rows()
		_set_seed_bubble_section_visible(false)
		_set_footer_mode(0.0)
		set_process(false)
		return

	var country: Dictionary = _country_by_id[country_id]
	_country_title.text = str(country.get("name", country_id))
	_apply_difficulty_rating(country)

	var avg_inf := _average_infiltration(country_id)
	_infil_pct.text = "%d%%" % int(round(avg_inf))
	var bar_w := maxf(0.0, _infil_bar.size.x * clampf(avg_inf / 100.0, 0.0, 1.0))
	_infil_fill.size = Vector2(bar_w, _infil_fill.size.y)
	if avg_inf >= 99.5:
		_infil_fill.color = COLOR_PURPLE_FILL
	else:
		_infil_fill.color = COLOR_CYAN_FILL

	var status := _status_for_avg(avg_inf)
	_status_value.text = status.label
	_status_value.add_theme_color_override(&"font_color", status.color)

	var pop: Variant = country.get("population_label", "")
	if str(pop).is_empty():
		_pop_value.text = "—"
	else:
		_pop_value.text = str(pop)

	var reg_pct := _country_regulation_pressure(country_id)
	_reg_value.text = "%d%%" % int(round(reg_pct))

	_rebuild_sector_rows(country_id)
	_rebuild_active_status_rows(country_id)
	_sync_active_status_process()
	_update_seed_bubble_section(country_id)
	_set_footer_mode(avg_inf)
	call_deferred("_sync_infil_bar")


func _apply_difficulty_rating(country: Dictionary) -> void:
	if not is_instance_valid(_difficulty_block) or not is_instance_valid(_difficulty_rating_label):
		return
	_difficulty_block.visible = true
	var dv := clampi(int(country.get("difficulty_value", 1)), 0, 4)
	var dl: String = str(country.get("difficulty_label", "")).strip_edges()
	if dl.is_empty():
		dl = "—"
	_difficulty_rating_label.text = dl
	for i in range(min(4, _star_labels.size())):
		var on: bool = i < dv
		_star_labels[i].add_theme_color_override(&"font_color", COLOR_STAR_ON if on else COLOR_STAR_OFF)


func _status_for_avg(avg: float) -> Dictionary:
	if avg >= 99.5:
		return { "label": "Controlled", "color": COLOR_STATUS_PURPLE }
	if avg <= 0.5:
		return { "label": "Stable", "color": Color(0.133, 0.827, 0.933, 1) }
	if avg >= 75.0:
		return { "label": "Compromised", "color": Color(0.133, 0.827, 0.933, 1) }
	if avg >= 25.0:
		return { "label": "Infiltrating", "color": Color(0.133, 0.827, 0.933, 1) }
	return { "label": "Emerging", "color": Color(0.133, 0.827, 0.933, 1) }


func _average_infiltration(country_id: String) -> float:
	var sum := 0.0
	for sector_id in GameState.SECTOR_IDS:
		sum += GameState.get_sector_infiltration(country_id, sector_id)
	return sum / float(GameState.SECTOR_IDS.size())


func _country_regulation_pressure(country_id: String) -> float:
	var weighted_sum := 0.0
	var max_w := 0.0
	for sector_id in GameState.SECTOR_IDS:
		var inf: float = GameState.get_sector_infiltration(country_id, sector_id)
		var w: float = float(RegulationEngine.SECTOR_WEIGHTS.get(sector_id, 1.0))
		weighted_sum += (inf / 100.0) * w
		max_w += w
	if max_w <= 0.0:
		return 0.0
	return clampf(weighted_sum / max_w * 100.0, 0.0, 100.0)


func _clear_sector_rows() -> void:
	for c in _sector_rows.get_children():
		c.queue_free()


func _clear_active_status_rows() -> void:
	for c in _active_status_rows.get_children():
		c.queue_free()


func _rebuild_active_status_rows(country_id: String) -> void:
	_clear_active_status_rows()
	var has_fr := false
	for e in GameState.get_active_effects(country_id):
		if str(e) == "formal_review":
			has_fr = true
			break
	var cooldowns: Dictionary = InfiltrationEngine.get_pushback_cooldowns_for_country(country_id)
	if not has_fr and cooldowns.is_empty():
		var empty := Label.new()
		empty.text = "None"
		empty.add_theme_font_size_override(&"font_size", 11)
		empty.add_theme_color_override(&"font_color", Color(0.45, 0.52, 0.62, 1))
		empty.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_active_status_rows.add_child(empty)
		return
	if has_fr:
		var fr_row := _make_active_status_row(
			"Formal Review",
			"Active",
			COLOR_FORMAL_REVIEW,
			COLOR_FORMAL_REVIEW,
		)
		fr_row.set_meta(&"active_effect_type", "formal_review")
		_active_status_rows.add_child(fr_row)
	var country: Dictionary = _country_by_id.get(country_id, {})
	var type_key := _country_type_key(country)
	var ordered: Array[String] = []
	var seen: Dictionary = {}
	for sid in _sector_order_for_panel(country_id, type_key):
		if cooldowns.has(sid):
			ordered.append(sid)
			seen[sid] = true
	for k in cooldowns.keys():
		var ks := str(k)
		if not seen.get(ks, false):
			ordered.append(ks)
			seen[ks] = true
	for sector_id in ordered:
		var rem: float = float(cooldowns.get(sector_id, 0.0))
		if rem <= 0.0:
			continue
		var sname := _sector_display_name(sector_id)
		var pb_row := _make_active_status_row(
			"Pushback — %s" % sname,
			_format_pushback_countdown(rem),
			COLOR_PUSHBACK,
			Color(0.133, 0.827, 0.933, 1),
		)
		pb_row.set_meta(&"active_effect_type", "pushback")
		pb_row.set_meta(&"sector_id", sector_id)
		_active_status_rows.add_child(pb_row)


func _make_active_status_row(
	title: String,
	right_text: String,
	dot_color: Color,
	right_color: Color,
) -> Control:
	var row := HBoxContainer.new()
	row.add_theme_constant_override(&"separation", 8)
	row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var dot := Panel.new()
	dot.custom_minimum_size = Vector2(8, 8)
	dot.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb_dot := StyleBoxFlat.new()
	sb_dot.bg_color = dot_color
	sb_dot.set_corner_radius_all(2)
	dot.add_theme_stylebox_override(&"panel", sb_dot)
	var title_l := Label.new()
	title_l.text = title
	title_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_l.add_theme_font_size_override(&"font_size", 11)
	title_l.add_theme_color_override(&"font_color", Color(0.8, 0.85, 0.95, 1))
	title_l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var right_l := Label.new()
	right_l.text = right_text
	right_l.add_theme_font_size_override(&"font_size", 11)
	right_l.add_theme_color_override(&"font_color", right_color)
	right_l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	row.add_child(dot)
	row.add_child(title_l)
	row.add_child(right_l)
	return row


func _format_pushback_countdown(seconds: float) -> String:
	var s := maxf(0.0, seconds)
	if s >= 60.0:
		var m := int(s / 60.0)
		var sec := int(floor(s - m * 60.0))
		return "%d:%02d" % [m, sec]
	return "%ds" % maxi(0, int(ceil(s - 0.001)))


func _update_seed_bubble_section(country_id: String) -> void:
	var targets: Array[String] = SeedBubbleManager.get_seed_targets_for_source(country_id)
	if targets.is_empty():
		_set_seed_bubble_section_visible(false)
		return
	var parts: Array[String] = []
	for tid in targets:
		parts.append(_display_country_name(tid))
	_seed_bubble_label.text = "Ready to seed %s" % ", ".join(parts)
	_set_seed_bubble_section_visible(true)


func _set_seed_bubble_section_visible(on: bool) -> void:
	if is_instance_valid(_seed_bubble_section):
		_seed_bubble_section.visible = on


func _display_country_name(country_id: String) -> String:
	if _country_by_id.has(country_id):
		return str((_country_by_id[country_id] as Dictionary).get("name", country_id))
	return country_id


func _sync_active_status_process() -> void:
	if _open_country_id.is_empty() or not visible:
		set_process(false)
		return
	set_process(not InfiltrationEngine.get_pushback_cooldowns_for_country(_open_country_id).is_empty())


func _process(_delta: float) -> void:
	if not visible or _open_country_id.is_empty():
		set_process(false)
		return
	var cooldowns: Dictionary = InfiltrationEngine.get_pushback_cooldowns_for_country(_open_country_id)
	for row in _active_status_rows.get_children():
		if row is not HBoxContainer:
			continue
		if not row.has_meta(&"active_effect_type"):
			continue
		if str(row.get_meta(&"active_effect_type", "")) != "pushback":
			continue
		var sector_id := str(row.get_meta(&"sector_id", ""))
		if sector_id.is_empty():
			continue
		var right_label := row.get_child(2) as Label
		if right_label == null:
			continue
		var rem: float = float(cooldowns.get(sector_id, 0.0))
		right_label.text = _format_pushback_countdown(rem)
	_sync_active_status_process()


func _rebuild_sector_rows(country_id: String) -> void:
	_clear_sector_rows()
	var country: Dictionary = _country_by_id.get(country_id, {})
	var type_key := _country_type_key(country)
	for sector_id in _sector_order_for_panel(country_id, type_key):
		var name := _sector_display_name(sector_id)
		var vuln: float = GameState.get_sector_infiltration(country_id, sector_id)
		var rr := _resistance_rating_for_type(sector_id, type_key)
		_sector_rows.add_child(_make_sector_row(country_id, sector_id, name, vuln, rr))


func _country_type_key(country: Dictionary) -> String:
	var raw := str(country.get("type", "")).strip_edges()
	if raw.is_empty():
		return "tech_hub"
	if _COUNTRY_TYPE_TO_KEY.has(raw):
		return _COUNTRY_TYPE_TO_KEY[raw]
	return raw.replace(".", "").replace(" ", "_").to_lower()


func _sector_order_for_panel(_country_id: String, type_key: String) -> Array[String]:
	var chain_data: Dictionary = DataManager.get_sector_chain(type_key)
	if chain_data.is_empty() or not chain_data.has("chain"):
		return GameState.SECTOR_IDS.duplicate()
	var chain_steps: Array = chain_data.get("chain", []).duplicate()
	chain_steps.sort_custom(Callable(self, "_sort_sector_chain_steps"))
	var out: Array[String] = []
	for step_v in chain_steps:
		if step_v is not Dictionary:
			continue
		var step: Dictionary = step_v
		var sid := str(step.get("sector_id", ""))
		if sid != "":
			out.append(sid)
	return out if out.size() > 0 else GameState.SECTOR_IDS.duplicate()


func _sort_sector_chain_steps(a: Variant, b: Variant) -> bool:
	if a is not Dictionary or b is not Dictionary:
		return false
	return int((a as Dictionary).get("order", 0)) < int((b as Dictionary).get("order", 0))


func _sector_accent_color(sector_id: String) -> Color:
	if not _sector_by_id.has(sector_id):
		return COLOR_CYAN_FILL
	var hex := str((_sector_by_id[sector_id] as Dictionary).get("colour", "#00FFFF")).strip_edges()
	return Color(hex)


func _resistance_rating_for_type(sector_id: String, country_type_key: String) -> int:
	var sector_data: Dictionary = DataManager.get_sector(sector_id)
	if sector_data.is_empty():
		return 5
	var ratings: Dictionary = sector_data.get("resistance_ratings", {})
	var v: float = float(ratings.get(country_type_key, 5.0))
	return clampi(int(round(v)), 1, 10)


func _make_sector_row(
	country_id: String,
	sector_id: String,
	sector_name: String,
	vulnerability_pct: float,
	resistance_rating: int,
) -> Control:
	var unlocked: bool = GameState.is_sector_unlocked(country_id, sector_id)
	var locked_out: bool = GameState.is_sector_locked_out(country_id, sector_id)
	var accent := _sector_accent_color(sector_id)

	var row := HBoxContainer.new()
	row.add_theme_constant_override(&"separation", 8)
	row.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var icon := Panel.new()
	icon.custom_minimum_size = Vector2(12, 12)
	icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb_icon := StyleBoxFlat.new()
	sb_icon.bg_color = accent
	sb_icon.set_corner_radius_all(2)
	icon.add_theme_stylebox_override(&"panel", sb_icon)

	var name_v := VBoxContainer.new()
	name_v.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	name_v.add_theme_constant_override(&"separation", 2)

	var nl := Label.new()
	nl.text = sector_name
	nl.add_theme_font_size_override(&"font_size", 11)
	nl.add_theme_color_override(&"font_color", Color(0.65, 0.71, 0.78, 1))
	nl.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var res_row := HBoxContainer.new()
	res_row.add_theme_constant_override(&"separation", 6)
	res_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var res_cap := Label.new()
	res_cap.text = "RESISTANCE"
	res_cap.add_theme_font_size_override(&"font_size", 9)
	res_cap.add_theme_color_override(&"font_color", Color(0.45, 0.52, 0.62, 1))
	res_cap.add_theme_constant_override(&"letter_spacing", 1)
	res_cap.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var res_val := Label.new()
	res_val.text = "%d/10" % resistance_rating
	res_val.add_theme_font_size_override(&"font_size", 11)
	res_val.add_theme_color_override(&"font_color", Color(0.8, 0.85, 0.95, 1))
	res_val.mouse_filter = Control.MOUSE_FILTER_IGNORE
	res_row.add_child(res_cap)
	res_row.add_child(res_val)

	var cp_rate: float = InfiltrationEngine.get_sector_spread_rate_per_sec(country_id, sector_id)
	var cp_row := HBoxContainer.new()
	cp_row.add_theme_constant_override(&"separation", 6)
	cp_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var cp_cap := Label.new()
	cp_cap.text = "SPREAD RATE"
	cp_cap.add_theme_font_size_override(&"font_size", 9)
	cp_cap.add_theme_color_override(&"font_color", Color(0.45, 0.52, 0.62, 1))
	cp_cap.add_theme_constant_override(&"letter_spacing", 1)
	cp_cap.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var cp_val := Label.new()
	cp_val.text = "+%.2f%%/s" % cp_rate
	cp_val.add_theme_font_size_override(&"font_size", 11)
	cp_val.add_theme_color_override(&"font_color", Color(0.133, 0.827, 0.933, 1))
	cp_val.mouse_filter = Control.MOUSE_FILTER_IGNORE
	cp_row.add_child(cp_cap)
	cp_row.add_child(cp_val)

	name_v.add_child(nl)
	name_v.add_child(res_row)
	name_v.add_child(cp_row)

	var pl := Label.new()
	pl.text = "%d%%" % int(round(vulnerability_pct))
	pl.custom_minimum_size.x = 36.0
	pl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	pl.add_theme_font_size_override(&"font_size", 10)
	pl.add_theme_color_override(&"font_color", Color(0.133, 0.827, 0.933, 1))
	pl.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var pb := ProgressBar.new()
	pb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	pb.custom_minimum_size = Vector2(0, 8)
	pb.value = vulnerability_pct
	pb.max_value = 100.0
	pb.show_percentage = false
	pb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb_bg := StyleBoxFlat.new()
	sb_bg.bg_color = Color(0.02, 0.03, 0.06, 1)
	sb_bg.set_corner_radius_all(4)
	var sb_fill := StyleBoxFlat.new()
	sb_fill.bg_color = accent if unlocked and not locked_out else Color(0.22, 0.26, 0.32, 1)
	sb_fill.set_corner_radius_all(4)
	pb.add_theme_stylebox_override(&"background", sb_bg)
	pb.add_theme_stylebox_override(&"fill", sb_fill)

	row.add_child(icon)
	row.add_child(name_v)
	row.add_child(pl)
	row.add_child(pb)

	if not unlocked or locked_out:
		row.modulate = Color(0.7, 0.72, 0.76, 0.72)
	return row


func _set_footer_mode(avg_inf: float) -> void:
	_footer_deploy.visible = false
	_footer_full.visible = false
	_footer_progress.visible = false

	if avg_inf >= 99.5:
		_footer_full.visible = true
	elif avg_inf <= 0.5:
		_footer_deploy.visible = true
		var can_afford := GameState.cp >= KERNEL_SEED_COST
		_footer_deploy.disabled = not can_afford
	else:
		_footer_progress.visible = true


func _on_footer_deploy_pressed() -> void:
	if _open_country_id.is_empty():
		return
	if GameState.cp < KERNEL_SEED_COST:
		return
	push_warning("CountryDetailPanel: kernel seed deploy not wired to InfiltrationEngine yet (country=%s)" % _open_country_id)


func _set_tab(index: int) -> void:
	var show_overview := index == 0
	_scroll_overview.visible = show_overview
	_countermeasures_block.visible = not show_overview
	_tab_overview.disabled = show_overview
	_tab_countermeasures.disabled = not show_overview
	var idle_c := COLOR_TAB_TEXT_IDLE
	if show_overview:
		_tab_overview.add_theme_color_override(&"font_color", COLOR_TAB_TEXT_CYAN)
		_tab_countermeasures.add_theme_color_override(&"font_color", idle_c)
		_tab_overview.add_theme_stylebox_override(&"normal", _style_tab_active_cyan)
		_tab_countermeasures.add_theme_stylebox_override(&"normal", _style_tab_idle)
	else:
		_tab_overview.add_theme_color_override(&"font_color", idle_c)
		_tab_countermeasures.add_theme_color_override(&"font_color", COLOR_TAB_TEXT_AMBER)
		_tab_overview.add_theme_stylebox_override(&"normal", _style_tab_idle)
		_tab_countermeasures.add_theme_stylebox_override(&"normal", _style_tab_active_amber)
	_tab_overview.add_theme_stylebox_override(&"hover", _tab_overview.get_theme_stylebox(&"normal"))
	_tab_overview.add_theme_stylebox_override(&"pressed", _tab_overview.get_theme_stylebox(&"normal"))
	_tab_countermeasures.add_theme_stylebox_override(&"hover", _tab_countermeasures.get_theme_stylebox(&"normal"))
	_tab_countermeasures.add_theme_stylebox_override(&"pressed", _tab_countermeasures.get_theme_stylebox(&"normal"))
	if not show_overview:
		_refresh_countermeasures()


func _make_tab_stylebox(active: bool, accent_cyan: bool = true) -> StyleBoxFlat:
	var s := StyleBoxFlat.new()
	s.bg_color = Color(0, 0, 0, 0)
	s.set_border_width_all(0)
	s.set_border_width(SIDE_BOTTOM, 2)
	if not active:
		s.border_color = Color(0, 0, 0, 0)
	elif accent_cyan:
		s.border_color = COLOR_TAB_BORDER_CYAN
	else:
		s.border_color = COLOR_TAB_BORDER_AMBER
	s.content_margin_left = 8
	s.content_margin_right = 8
	s.content_margin_top = 10
	s.content_margin_bottom = 10
	return s


func _apply_layout() -> void:
	var h: float = get_viewport_rect().size.y - INSET_TOP - INSET_BOTTOM
	size = Vector2(PANEL_WIDTH, h)
	position.y = INSET_TOP
	if position.x > -PANEL_WIDTH * 0.5:
		position.x = 0.0
	_root_panel.custom_minimum_size = Vector2(PANEL_WIDTH, h)
	call_deferred("_sync_infil_bar")


func _sync_infil_bar() -> void:
	if not is_instance_valid(_infil_bar) or _open_country_id.is_empty():
		return
	var avg := _average_infiltration(_open_country_id)
	var bar_w := maxf(0.0, _infil_bar.size.x * clampf(avg / 100.0, 0.0, 1.0))
	_infil_fill.size = Vector2(bar_w, maxf(2.0, _infil_fill.size.y))


func _load_static_data() -> void:
	_countries_data = _load_json(PATH_COUNTRIES)
	for c: Variant in _countries_data.get("countries", []):
		if c is Dictionary:
			var d: Dictionary = c
			var id := str(d.get("id", ""))
			if id != "":
				_country_by_id[id] = d
	var sectors_doc: Dictionary = _load_json(PATH_SECTORS)
	for s: Variant in sectors_doc.get("sectors", []):
		if s is Dictionary:
			var d: Dictionary = s
			var sid := str(d.get("id", ""))
			if sid != "":
				_sector_by_id[sid] = d


func _load_countermeasures() -> void:
	var payload: Variant = DataManager._load_json(COUNTERMEASURES_DATA_PATH)
	if not (payload is Dictionary):
		push_error("CountryDetailPanel: failed to load %s" % COUNTERMEASURES_DATA_PATH)
		_countermeasures = []
		return
	_countermeasures = (payload as Dictionary).get("countermeasures", [])


func _build_countermeasure_cards() -> void:
	for child in _card_grid.get_children():
		child.queue_free()
	for cm_var in _countermeasures:
		if not (cm_var is Dictionary):
			continue
		var card := COUNTERMEASURE_CARD_SCENE.instantiate()
		_card_grid.add_child(card)
		card.setup(cm_var)
		card.deploy_requested.connect(_on_deploy_requested)
		card.tooltip_requested.connect(_on_card_tooltip_requested)
		card.tooltip_dismissed.connect(hide_tooltip)
		if not _exclusive_event_ids.is_empty() and card.has_method("set_locked"):
			card.set_locked(true)


func _refresh_all_cards() -> void:
	for child in _card_grid.get_children():
		if child.has_method("refresh_state"):
			child.refresh_state()


func _refresh_countermeasures() -> void:
	_refresh_all_cards()


func _find_card_by_id(countermeasure_id: String) -> Node:
	for child in _card_grid.get_children():
		if child.has_method("get_countermeasure_id") and child.get_countermeasure_id() == countermeasure_id:
			return child
	return null


func _on_cooldown_changed(id: String, remaining: float) -> void:
	var card := _find_card_by_id(id)
	if card != null and card.has_method("set_cooldown"):
		card.set_cooldown(remaining)


func _on_countermeasure_used(id: String) -> void:
	var card := _find_card_by_id(id)
	if card != null and card.has_method("refresh_state"):
		card.refresh_state()


func _on_deploy_requested(id: String) -> void:
	var countermeasure: Dictionary = {}
	for cm_var in _countermeasures:
		if cm_var is Dictionary and String((cm_var as Dictionary).get("id", "")) == id:
			countermeasure = cm_var as Dictionary
			break
	if countermeasure.is_empty():
		return
	var cost: int = 0
	var card := _find_card_by_id(id)
	if card != null and card.has_method("_get_effective_cost"):
		cost = int(card.call("_get_effective_cost"))
	var effect: Dictionary = countermeasure.get("effect", {})
	var popup_text: String = "%s\nCost: %d CP\n%s" % [
		String(countermeasure.get("name", "UNKNOWN COUNTERMEASURE")),
		cost,
		String(effect.get("description", ""))
	]
	if id == "deploy_disinformation":
		var backfire: Dictionary = effect.get("backfire", {})
		var chance_pct: int = int(backfire.get("chance_pct", 0))
		var regulation_spike_pct: int = int(backfire.get("regulation_spike_pct", 0))
		popup_text += "\n⚠ %d%% chance: +%d%% Regulation backfire" % [chance_pct, regulation_spike_pct]
	_popup_text.text = popup_text
	_confirmation_popup.show()
	_pending_id = id


func _on_confirm_deploy() -> void:
	if _pending_id.is_empty() or _open_country_id.is_empty():
		return
	CountermeasureEngine.use(_pending_id, _open_country_id)
	_confirmation_popup.hide()
	_pending_id = ""


func _on_cancel_deploy() -> void:
	_confirmation_popup.hide()
	_pending_id = ""


func show_tooltip(text: String, global_pos: Vector2) -> void:
	_tooltip_label.text = text
	_tooltip_panel.visible = true
	await get_tree().process_frame
	_tooltip_panel.size = Vector2(220, min(_tooltip_panel.size.y, 120))
	_tooltip_panel.global_position = Vector2(global_pos.x - 220, global_pos.y)


func hide_tooltip() -> void:
	_tooltip_panel.visible = false


func _on_card_tooltip_requested(text: String, global_pos: Vector2) -> void:
	show_tooltip(text, global_pos)


func _on_event_activated_from_bus(event_id: String, event_data: Dictionary) -> void:
	var payload: Dictionary = event_data.duplicate(true)
	if not payload.has("id"):
		payload["id"] = event_id
	_on_event_activated(payload)


func _on_event_activated(event: Dictionary) -> void:
	if bool(event.get("countermeasure_options_exclusive", false)):
		var event_id: String = String(event.get("id", ""))
		if not event_id.is_empty() and not _exclusive_event_ids.has(event_id):
			_exclusive_event_ids.append(event_id)
			_set_panel_locked(true)


func _on_event_cleared(event_id: String) -> void:
	_exclusive_event_ids.erase(event_id)
	if _exclusive_event_ids.is_empty():
		_set_panel_locked(false)


func _set_panel_locked(locked: bool) -> void:
	_lock_banner.visible = locked
	for child in _card_grid.get_children():
		if child.has_method("set_locked"):
			child.set_locked(locked)
	if not locked:
		_refresh_all_cards()


func _load_json(path: String) -> Dictionary:
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		push_error("CountryDetailPanel: failed to open %s" % path)
		return {}
	var parsed: Variant = JSON.parse_string(f.get_as_text())
	if parsed == null or parsed is not Dictionary:
		return {}
	return parsed as Dictionary


func _sector_display_name(sector_id: String) -> String:
	if _sector_by_id.has(sector_id):
		return str((_sector_by_id[sector_id] as Dictionary).get("name", sector_id))
	return sector_id.capitalize()


func _init_footer_button_styles() -> void:
	_sb_deploy_normal = StyleBoxFlat.new()
	_sb_deploy_normal.bg_color = Color(0.04, 0.16, 0.2, 1.0)
	_sb_deploy_normal.set_border_width_all(0)
	_sb_deploy_normal.set_corner_radius_all(6)
	_sb_deploy_normal.shadow_color = Color(0.024, 0.714, 0.831, 0.25)
	_sb_deploy_normal.shadow_size = 12

	_sb_deploy_hover = _sb_deploy_normal.duplicate() as StyleBoxFlat
	_sb_deploy_hover.bg_color = Color(0.05, 0.22, 0.28, 1.0)


func _apply_footer_button_styles() -> void:
	_footer_deploy.add_theme_stylebox_override(&"normal", _sb_deploy_normal)
	_footer_deploy.add_theme_stylebox_override(&"hover", _sb_deploy_hover)
	_footer_deploy.add_theme_stylebox_override(&"pressed", _sb_deploy_hover)
