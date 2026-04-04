extends MarginContainer

const _EventEngine := preload("res://scripts/systems/EventEngine.gd")
const _AriaBarScript := preload("res://scenes/world_map/hud/RunHudAriaStatusBar.gd")
const _CountryDetailPanel := preload("res://scenes/world_map/hud/RunHudCountryDetailPanel.gd")

const STATUS_BAR_H := 36
const UPGRADE_GAP_ABOVE_BAR := 48
const MINOR_DIALOGUE_SEC := 12.0

## FormalSurrenderOrchestrator — GI override for §8.2 beat (world bar shows 100%).
var _gi_override_active: bool = false

## RunHudNewsTicker — full-width top strip (GDD §9.3 / wireframe).
var _news_ticker: Control

## GDD §5.9 — MAJOR/CRISIS modal (single EventBus.event_activated path via _on_event_activated).
var _event_popup: RunHudEventPopup

## GDD §9.10 — bottom ARIA strip + world-average influence display.
var _aria_status_bar: PanelContainer

## Slide-in country inspector (hud_wireframe / GDD §9.4).
var _country_detail: RunHudCountryDetailPanel

## Pause / system menu (hud_wireframe SYS.OP overlay).
var _system_menu: RunHudSystemMenu

var _canvas: Control
var _world_map: Node = null
var _minor_dialogue_token: int = 0
var _major_status_echo: bool = false

signal upgrade_panel_requested


func _ready() -> void:
	# No super._ready(): native Control ancestors have no GDScript _ready() to dispatch to.
	# Full-rect layout canvas — widgets anchor inside this
	_canvas = Control.new()
	_canvas.set_anchors_preset(Control.PRESET_FULL_RECT)
	# PASS so widgets (speed controls, upgrades, etc.) receive clicks; IGNORE would block every child.
	_canvas.mouse_filter = Control.MOUSE_FILTER_PASS
	add_child(_canvas)
	_canvas.gui_input.connect(_on_hud_canvas_gui_input)

	var ticker_script: Script = load("res://scenes/world_map/hud/RunHudNewsTicker.gd") as Script
	_news_ticker = ticker_script.new() as Control
	_news_ticker.anchor_left = 0.0
	_news_ticker.anchor_right = 1.0
	_news_ticker.anchor_top = 0.0
	_news_ticker.anchor_bottom = 0.0
	_news_ticker.offset_left = 0.0
	_news_ticker.offset_right = 0.0
	_news_ticker.offset_top = 0.0
	_news_ticker.offset_bottom = 28.0
	_canvas.add_child(_news_ticker)
	_news_ticker.set_seed_headlines(DataManager.get_hud_ticker_seed_headlines())

	# CP block — top-left, 16px below ticker bottom per GDD §9.3 (28 + 16 = 44)
	var cp_block: MarginContainer = load("res://scenes/world_map/hud/RunHudCPBlock.gd").new()
	cp_block.set_anchor_and_offset(SIDE_LEFT,   0, 16)
	cp_block.set_anchor_and_offset(SIDE_TOP,    0, 44)
	cp_block.set_anchor_and_offset(SIDE_RIGHT,  0, 16)
	cp_block.set_anchor_and_offset(SIDE_BOTTOM, 0, 16)
	_canvas.add_child(cp_block)

	# Regulation block — top-right, 16px below ticker per GDD §9.3
	var reg_block: MarginContainer = load("res://scenes/world_map/hud/RunHudRegulationBlock.gd").new()
	reg_block.anchor_left = 1.0
	reg_block.anchor_right = 1.0
	reg_block.anchor_top = 0.0
	reg_block.anchor_bottom = 0.0
	reg_block.offset_top = 44
	reg_block.offset_right = -16
	reg_block.offset_left = -(260 + 16)
	_canvas.add_child(reg_block)

	# Top-centre speed controls + settings (GDD §9.12 / hud_wireframe.html)
	var speed_band := Control.new()
	speed_band.anchor_left = 0.0
	speed_band.anchor_right = 1.0
	speed_band.anchor_top = 0.0
	speed_band.anchor_bottom = 0.0
	speed_band.offset_left = 0.0
	speed_band.offset_right = 0.0
	speed_band.offset_top = 44.0
	speed_band.offset_bottom = 92.0
	speed_band.mouse_filter = Control.MOUSE_FILTER_PASS
	_canvas.add_child(speed_band)
	var speed_centre := CenterContainer.new()
	speed_centre.set_anchors_preset(Control.PRESET_FULL_RECT)
	speed_centre.mouse_filter = Control.MOUSE_FILTER_PASS
	speed_band.add_child(speed_centre)
	var speed_controls: HBoxContainer = load("res://scenes/world_map/hud/RunHudSpeedControls.gd").new() as HBoxContainer
	speed_centre.add_child(speed_controls)

	# Upgrades button — bottom-left; vertical inset reserves §9.10 bar + wireframe gap
	var upgrades_btn: MarginContainer = load("res://scenes/world_map/hud/RunHudUpgradesButton.gd").new()
	upgrades_btn.layout_mode = 0
	upgrades_btn.position = Vector2(16, 0)
	_canvas.add_child(upgrades_btn)
	upgrades_btn.upgrade_panel_requested.connect(func(): upgrade_panel_requested.emit())
	upgrades_btn.set_deferred("position", Vector2(16, 0))

	_aria_status_bar = _AriaBarScript.new() as PanelContainer
	_aria_status_bar.anchor_left = 0.0
	_aria_status_bar.anchor_right = 1.0
	_aria_status_bar.anchor_top = 1.0
	_aria_status_bar.anchor_bottom = 1.0
	_aria_status_bar.offset_left = 0.0
	_aria_status_bar.offset_right = 0.0
	_aria_status_bar.offset_top = -float(STATUS_BAR_H)
	_aria_status_bar.offset_bottom = 0.0
	_canvas.add_child(_aria_status_bar)
	_apply_aria_idle_line()

	_event_popup = RunHudEventPopup.new()
	_event_popup.set_anchors_preset(Control.PRESET_FULL_RECT)
	_event_popup.offset_left = 0.0
	_event_popup.offset_top = 0.0
	_event_popup.offset_right = 0.0
	_event_popup.offset_bottom = 0.0
	_canvas.add_child(_event_popup)
	speed_controls.setup_event_popup(_event_popup)
	_event_popup.popup_queue_emptied.connect(_on_event_popup_queue_emptied)

	_country_detail = _CountryDetailPanel.new() as RunHudCountryDetailPanel
	_country_detail.setup(self)
	_canvas.add_child(_country_detail)

	_system_menu = RunHudSystemMenu.new()
	_canvas.add_child(_system_menu)
	speed_controls.setup_system_menu(_system_menu, Callable(self, &"_is_upgrade_panel_open_on_map"))

	set_process_unhandled_input(true)

	await get_tree().process_frame
	await get_tree().process_frame
	# Ticker clip width resolves after canvas layout; rebuild marquee segment width.
	_news_ticker.set_seed_headlines(DataManager.get_hud_ticker_seed_headlines())
	reg_block.offset_bottom = reg_block.offset_top + reg_block.size.y
	var bottom_inset: float = float(STATUS_BAR_H + UPGRADE_GAP_ABOVE_BAR)
	upgrades_btn.position = Vector2(16, _canvas.size.y - upgrades_btn.size.y - bottom_inset)

	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)
	if not EventBus.event_activated.is_connected(_on_event_activated):
		EventBus.event_activated.connect(_on_event_activated)
	if not EventBus.simulation_tick_completed.is_connected(_on_simulation_tick_completed):
		EventBus.simulation_tick_completed.connect(_on_simulation_tick_completed)


func bind_country_detail_world_map(world_map: Node) -> void:
	_world_map = world_map


func _is_upgrade_panel_open_on_map() -> bool:
	var wm: Node = _world_map if _world_map != null else get_parent()
	if wm != null and wm.has_method(&"is_upgrade_panel_open"):
		return bool(wm.call(&"is_upgrade_panel_open"))
	return false


func country_detail_show(country_id: String) -> void:
	if is_instance_valid(_country_detail):
		_country_detail.country_detail_show(country_id)


func country_detail_hide() -> void:
	if not is_instance_valid(_country_detail) or not _country_detail.is_showing():
		return
	var wm: Node = _world_map if _world_map != null else get_parent()
	if wm != null and wm.has_method(&"clear_country_detail_selection"):
		wm.clear_country_detail_selection()
	_country_detail.country_detail_hide_animated()


func country_detail_is_visible() -> bool:
	return is_instance_valid(_country_detail) and _country_detail.is_showing()


func _on_hud_canvas_gui_input(event: InputEvent) -> void:
	if not event is InputEventMouseButton:
		return
	var mb := event as InputEventMouseButton
	if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
		return
	var wm: Node = _world_map if _world_map != null else get_parent()
	if wm == null or not wm.has_method(&"get_map_rect"):
		return
	var map_rect: Rect2 = wm.call(&"get_map_rect") as Rect2
	var mouse_wm: Vector2 = wm.get_local_mouse_position()
	if map_rect.has_point(mouse_wm):
		var picked: String = ""
		if wm.has_method(&"pick_country_at_world_local"):
			picked = str(wm.call(&"pick_country_at_world_local", mouse_wm))
		var _burst_consumed: bool = false
		if wm.has_method(&"try_consume_burst"):
			_burst_consumed = bool(wm.call(&"try_consume_burst", picked, mouse_wm))
		if _burst_consumed:
			get_viewport().set_input_as_handled()
			return
		if wm.has_method(&"on_map_canvas_country_pick"):
			wm.call(&"on_map_canvas_country_pick", picked)
		get_viewport().set_input_as_handled()
		return
	if not country_detail_is_visible():
		return
	if wm.has_method(&"notify_country_detail_letterbox_click"):
		wm.call(&"notify_country_detail_letterbox_click")
	get_viewport().set_input_as_handled()


func _unhandled_input(event: InputEvent) -> void:
	if not event.is_action_pressed(&"ui_cancel"):
		return
	var wm: Node = _world_map if _world_map != null else get_parent()

	if is_instance_valid(_system_menu) and _system_menu.is_open():
		_system_menu.handle_escape()
		get_viewport().set_input_as_handled()
		return
	if is_instance_valid(_event_popup) and _event_popup.visible:
		_event_popup.acknowledge_top()
		get_viewport().set_input_as_handled()
		return
	if wm != null and wm.has_method(&"is_upgrade_panel_open"):
		if bool(wm.call(&"is_upgrade_panel_open")):
			if wm.has_method(&"close_upgrade_panel"):
				wm.call(&"close_upgrade_panel")
			get_viewport().set_input_as_handled()
			return
	if country_detail_is_visible():
		country_detail_hide()
		get_viewport().set_input_as_handled()
		return
	if is_instance_valid(_system_menu):
		_system_menu.open_menu()
		get_viewport().set_input_as_handled()


func _apply_aria_idle_line() -> void:
	if not is_instance_valid(_aria_status_bar):
		return
	if _gi_override_active:
		return
	_aria_status_bar.set_dialogue_display(DataManager.get_hud_aria_status_default(), true)


func _begin_minor_dialogue_revert_timer() -> void:
	_minor_dialogue_token += 1
	var token: int = _minor_dialogue_token
	get_tree().create_timer(MINOR_DIALOGUE_SEC).timeout.connect(
		func() -> void: _on_minor_dialogue_timeout(token)
	)


func _on_minor_dialogue_timeout(token: int) -> void:
	if token != _minor_dialogue_token:
		return
	if _gi_override_active:
		return
	if _major_status_echo and is_instance_valid(_event_popup) and _event_popup.visible:
		return
	_apply_aria_idle_line()


func _on_event_popup_queue_emptied() -> void:
	if not _major_status_echo:
		return
	_major_status_echo = false
	if _gi_override_active:
		return
	_apply_aria_idle_line()


func _resolve_ticker_template(raw: String, country_id: String) -> String:
	var out: String = raw
	var cid: String = country_id.strip_edges()
	if cid.is_empty():
		out = out.replace("{country}", "Global authorities")
	else:
		var nm: String = str(DataManager.get_country(cid).get("name", cid))
		out = out.replace("{country}", nm)
	out = out.replace("{regulation}", str(int(GameState.global_regulation)))
	if not cid.is_empty():
		var entry: Dictionary = GameState.infiltration_map.get(cid, {})
		out = out.replace("{controlled}", str(int(float(entry.get("controlled_pct", 0.0)))))
	else:
		out = out.replace("{controlled}", "0")
	return out


func _extract_aria_dialogue(popup_data: Dictionary) -> String:
	var aria_raw: Variant = popup_data.get("aria_dialogue", null)
	if aria_raw == null:
		return ""
	return str(aria_raw).strip_edges()


func _on_event_activated(event_id: String, tier: int, popup_data: Dictionary) -> void:
	var raw: String = str(popup_data.get("ticker_text", "")).strip_edges()
	if not raw.is_empty():
		var resolved: String = _resolve_ticker_template(raw, "")
		_news_ticker.push_headline(resolved)

	var aria: String = _extract_aria_dialogue(popup_data)
	if not aria.is_empty():
		if tier == _EventEngine.TIER_MINOR:
			if is_instance_valid(_aria_status_bar):
				_aria_status_bar.set_dialogue_display(aria, true)
			_begin_minor_dialogue_revert_timer()
		elif tier == _EventEngine.TIER_MAJOR or tier == _EventEngine.TIER_CRISIS:
			_minor_dialogue_token += 1
			if is_instance_valid(_aria_status_bar):
				_aria_status_bar.set_dialogue_display(aria, true)
			_major_status_echo = true

	if is_instance_valid(_event_popup):
		_event_popup.on_event_activated(event_id, tier, popup_data)


func _on_simulation_tick_completed() -> void:
	for item_variant: Variant in GameState.ticker_queue:
		if typeof(item_variant) != TYPE_DICTIONARY:
			continue
		var item: Dictionary = item_variant as Dictionary
		var t: String = str(item.get("text", "")).strip_edges()
		if not t.is_empty():
			_news_ticker.push_headline(t)
	GameState.ticker_queue.clear()
	if is_instance_valid(_aria_status_bar):
		_aria_status_bar.refresh_influence_display()


# ── FormalSurrenderOrchestrator bridge ──────────────────────────────────────
func set_global_influence_display_override(show_as_full: bool) -> void:
	_gi_override_active = show_as_full
	_minor_dialogue_token += 1
	if is_instance_valid(_aria_status_bar):
		_aria_status_bar.set_influence_override_100(show_as_full)


func enqueue_ticker_message(text: String) -> void:
	var t: String = text.strip_edges()
	if t.is_empty() or not is_instance_valid(_news_ticker):
		return
	_news_ticker.push_headline(t)


func set_aria_status_line(text: String) -> void:
	_minor_dialogue_token += 1
	if is_instance_valid(_aria_status_bar):
		_aria_status_bar.set_dialogue_display(text, false)


# ── State reset ──────────────────────────────────────────────────────────────
func _on_state_reset() -> void:
	_gi_override_active = false
	_minor_dialogue_token += 1
	_major_status_echo = false
	if is_instance_valid(_aria_status_bar):
		_aria_status_bar.set_influence_override_100(false)
		_aria_status_bar.refresh_influence_display()
		_aria_status_bar.set_dialogue_display(DataManager.get_hud_aria_status_default(), true)
	if is_instance_valid(_news_ticker):
		_news_ticker.clear_on_reset()
		_news_ticker.set_seed_headlines(DataManager.get_hud_ticker_seed_headlines())
	if is_instance_valid(_event_popup):
		_event_popup.on_state_reset()
	if is_instance_valid(_system_menu):
		_system_menu.hide_without_speed_restore()
