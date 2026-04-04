extends HBoxContainer
## GDD §9.12 — top-centre pause / normal / fast + settings; wireframe parity ([hud_wireframe.html](hud_wireframe.html)).

const BG := Color(0.039, 0.055, 0.078, 0.9)
const BORDER := Color(0.165, 0.208, 0.271)
const ACCENT := Color(0.0, 0.667, 0.533) # wireframe aria-accent #00AA88
const DIM := Color(0.5, 0.5, 0.5)

const BTN_PAD := 10
const ICON_SZ := 16
const DIV_W := 1
const DIV_H := 32
const ROOT_SEP := 12

var _event_popup: RunHudEventPopup
var _system_menu: RunHudSystemMenu
var _upgrade_panel_open: Callable = Callable()

var _settings_btn: Button
var _pause_btn: Button
var _play_btn: Button
var _fast_btn: Button

var _glyph_settings: _SpeedGlyph
var _glyph_pause: _SpeedGlyph
var _glyph_play: _SpeedGlyph
var _glyph_fast: _SpeedGlyph

var _last_displayed_speed: float = -1.0


func setup_event_popup(popup: RunHudEventPopup) -> void:
	_event_popup = popup


func setup_system_menu(menu: RunHudSystemMenu, upgrade_panel_open: Callable = Callable()) -> void:
	_system_menu = menu
	_upgrade_panel_open = upgrade_panel_open


func _ready() -> void:
	set_process_unhandled_input(true)
	add_theme_constant_override("separation", ROOT_SEP)
	mouse_filter = Control.MOUSE_FILTER_STOP
	_build_ui()
	_last_displayed_speed = GameState.game_speed
	_refresh_all_visuals()
	set_process(true)


func _process(_delta: float) -> void:
	if not is_equal_approx(GameState.game_speed, _last_displayed_speed):
		_last_displayed_speed = GameState.game_speed
		_refresh_all_visuals()


func _unhandled_input(_event: InputEvent) -> void:
	if _is_modal_blocking():
		return
	if Input.is_action_just_pressed(&"pause_toggle"):
		if is_zero_approx(GameState.game_speed):
			GameState.game_speed = 1.0
		else:
			GameState.game_speed = 0.0
		_last_displayed_speed = GameState.game_speed
		_refresh_all_visuals()
		get_viewport().set_input_as_handled()
		return
	if Input.is_action_just_pressed(&"speed_normal"):
		GameState.game_speed = 1.0
		_last_displayed_speed = GameState.game_speed
		_refresh_all_visuals()
		get_viewport().set_input_as_handled()
		return
	if Input.is_action_just_pressed(&"speed_fast"):
		GameState.game_speed = 2.0
		_last_displayed_speed = GameState.game_speed
		_refresh_all_visuals()
		get_viewport().set_input_as_handled()


func _is_modal_blocking() -> bool:
	if is_instance_valid(_event_popup) and _event_popup.visible:
		return true
	if is_instance_valid(_system_menu) and _system_menu.is_open():
		return true
	if _upgrade_panel_open.is_valid() and bool(_upgrade_panel_open.call()):
		return true
	return false


func _build_ui() -> void:
	_settings_btn = _make_chrome_button()
	_settings_btn.tooltip_text = "Settings (Esc)"
	_settings_btn.focus_mode = Control.FOCUS_NONE
	_settings_btn.pressed.connect(_on_settings_pressed)
	_glyph_settings = _SpeedGlyph.new()
	_glyph_settings.kind = _SpeedGlyph.Kind.GEAR
	_wire_icon_button(_settings_btn, _glyph_settings)
	add_child(_settings_btn)

	var div := ColorRect.new()
	div.custom_minimum_size = Vector2(DIV_W, DIV_H)
	div.color = BORDER
	div.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(div)

	var speed_panel := PanelContainer.new()
	var panel_style := StyleBoxFlat.new()
	panel_style.bg_color = BG
	panel_style.border_color = BORDER
	panel_style.set_border_width_all(1)
	panel_style.set_content_margin_all(0)
	speed_panel.add_theme_stylebox_override(&"panel", panel_style)
	add_child(speed_panel)

	var speed_row := HBoxContainer.new()
	speed_row.add_theme_constant_override("separation", 0)
	speed_panel.add_child(speed_row)

	_pause_btn = _make_speed_button(&"Pause (Space)")
	_glyph_pause = _SpeedGlyph.new()
	_glyph_pause.kind = _SpeedGlyph.Kind.PAUSE
	_wire_icon_button(_pause_btn, _glyph_pause)
	_pause_btn.pressed.connect(func() -> void: _set_speed_if_allowed(0.0))
	speed_row.add_child(_pause_btn)

	_play_btn = _make_speed_button(&"Normal speed (1)")
	_glyph_play = _SpeedGlyph.new()
	_glyph_play.kind = _SpeedGlyph.Kind.PLAY
	_wire_icon_button(_play_btn, _glyph_play)
	_play_btn.pressed.connect(func() -> void: _set_speed_if_allowed(1.0))
	speed_row.add_child(_play_btn)

	_fast_btn = _make_speed_button(&"Fast speed (2)")
	_glyph_fast = _SpeedGlyph.new()
	_glyph_fast.kind = _SpeedGlyph.Kind.FAST
	_wire_icon_button(_fast_btn, _glyph_fast)
	_fast_btn.pressed.connect(func() -> void: _set_speed_if_allowed(2.0))
	speed_row.add_child(_fast_btn)


func _make_chrome_button() -> Button:
	var btn := Button.new()
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.custom_minimum_size = Vector2(BTN_PAD * 2 + ICON_SZ, BTN_PAD * 2 + ICON_SZ)
	return btn


func _make_speed_button(tip: String) -> Button:
	var btn := Button.new()
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.tooltip_text = tip
	btn.custom_minimum_size = Vector2(BTN_PAD * 2 + ICON_SZ, BTN_PAD * 2 + ICON_SZ)
	return btn


func _wire_icon_button(btn: Button, glyph: _SpeedGlyph) -> void:
	glyph.custom_minimum_size = Vector2(ICON_SZ, ICON_SZ)
	glyph.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var cc := CenterContainer.new()
	cc.set_anchors_preset(Control.PRESET_FULL_RECT)
	cc.mouse_filter = Control.MOUSE_FILTER_IGNORE
	cc.add_child(glyph)
	btn.add_child(cc)
	btn.mouse_entered.connect(func() -> void: glyph.queue_redraw())
	btn.mouse_exited.connect(func() -> void: glyph.queue_redraw())


func _on_settings_pressed() -> void:
	if _is_modal_blocking():
		return
	if is_instance_valid(_system_menu):
		_system_menu.open_menu()


func _set_speed_if_allowed(speed: float) -> void:
	if _is_modal_blocking():
		return
	GameState.game_speed = speed
	_last_displayed_speed = speed
	_refresh_all_visuals()


func _refresh_all_visuals() -> void:
	var blocking := _is_modal_blocking()
	_settings_btn.disabled = blocking
	_pause_btn.disabled = blocking
	_play_btn.disabled = blocking
	_fast_btn.disabled = blocking

	_apply_chrome_style(_settings_btn)
	var tier := _speed_tier()
	_apply_speed_style(_pause_btn, _glyph_pause, tier == 0)
	_apply_speed_style(_play_btn, _glyph_play, tier == 1)
	_apply_speed_style(_fast_btn, _glyph_fast, tier == 2)
	_glyph_settings.queue_redraw()


func _speed_tier() -> int:
	if is_zero_approx(GameState.game_speed):
		return 0
	if is_equal_approx(GameState.game_speed, 1.0):
		return 1
	if is_equal_approx(GameState.game_speed, 2.0):
		return 2
	if GameState.game_speed < 0.5:
		return 0
	if GameState.game_speed < 1.5:
		return 1
	return 2


func _apply_chrome_style(btn: Button) -> void:
	var n := _flat_style(false, false)
	var h := _flat_style(true, false)
	var p := _flat_style(true, true)
	btn.add_theme_stylebox_override(&"normal", n)
	btn.add_theme_stylebox_override(&"hover", h)
	btn.add_theme_stylebox_override(&"pressed", p)
	btn.add_theme_stylebox_override(&"disabled", n)
	btn.add_theme_stylebox_override(&"focus", n)


func _apply_speed_style(btn: Button, glyph: _SpeedGlyph, active: bool) -> void:
	glyph.active = active
	glyph.queue_redraw()
	var n := _speed_btn_style(active, false, false)
	var h := _speed_btn_style(active, true, false)
	var p := _speed_btn_style(active, false, true)
	btn.add_theme_stylebox_override(&"normal", n)
	btn.add_theme_stylebox_override(&"hover", h)
	btn.add_theme_stylebox_override(&"pressed", p)
	btn.add_theme_stylebox_override(&"disabled", n)
	btn.add_theme_stylebox_override(&"focus", n)


func _flat_style(hover: bool, pressed: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = BG
	sb.border_color = BORDER
	sb.set_border_width_all(1)
	sb.set_content_margin_all(BTN_PAD)
	if hover and not pressed:
		sb.bg_color = Color(BG.r, BG.g, BG.b, minf(BG.a + 0.05, 1.0))
	elif pressed:
		sb.bg_color = Color(BG.r, BG.g, BG.b, minf(BG.a + 0.08, 1.0))
	return sb


func _speed_btn_style(active: bool, hover: bool, pressed: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.border_color = BORDER
	sb.set_border_width(SIDE_TOP, 0)
	sb.set_border_width(SIDE_LEFT, 0)
	sb.set_border_width(SIDE_RIGHT, 0)
	sb.set_border_width(SIDE_BOTTOM, 2 if active else 0)
	if active:
		sb.border_color = ACCENT
		sb.bg_color = Color(ACCENT.r, ACCENT.g, ACCENT.b, 0.1)
	else:
		sb.bg_color = Color(0, 0, 0, 0)
		sb.border_color = Color(0, 0, 0, 0)
	if not active and (hover or pressed):
		sb.bg_color = Color(ACCENT.r, ACCENT.g, ACCENT.b, 0.04)
	sb.set_content_margin_all(BTN_PAD)
	return sb


class _SpeedGlyph extends Control:
	enum Kind { PAUSE, PLAY, FAST, GEAR }

	const HOLE_BG := Color(0.039, 0.055, 0.078, 1.0)

	var kind: Kind = Kind.PAUSE
	var active: bool = false

	func _draw() -> void:
		var btn := get_parent().get_parent() as Button
		var s: float = minf(size.x, size.y) / 24.0
		var origin := size * 0.5 - Vector2(12.0 * s, 12.0 * s)

		if kind == Kind.GEAR:
			var gcol := DIM
			if btn != null and btn.is_hovered() and not btn.disabled:
				gcol = Color.WHITE
			_draw_gear(origin, s, gcol)
			return

		var use_accent := active
		if not use_accent and btn != null and btn.is_hovered() and not btn.disabled:
			use_accent = true
		var col := ACCENT if use_accent else DIM

		match kind:
			Kind.PAUSE:
				draw_rect(Rect2(origin + Vector2(6 * s, 4 * s), Vector2(4 * s, 16 * s)), col, true)
				draw_rect(Rect2(origin + Vector2(14 * s, 4 * s), Vector2(4 * s, 16 * s)), col, true)
			Kind.PLAY:
				var tri := PackedVector2Array([
					origin + Vector2(5 * s, 3 * s),
					origin + Vector2(19 * s, 12 * s),
					origin + Vector2(5 * s, 21 * s),
				])
				draw_colored_polygon(tri, col)
			Kind.FAST:
				var t1 := PackedVector2Array([
					origin + Vector2(13 * s, 5 * s),
					origin + Vector2(22 * s, 12 * s),
					origin + Vector2(13 * s, 19 * s),
				])
				var t2 := PackedVector2Array([
					origin + Vector2(2 * s, 5 * s),
					origin + Vector2(11 * s, 12 * s),
					origin + Vector2(2 * s, 19 * s),
				])
				draw_colored_polygon(t1, col)
				draw_colored_polygon(t2, col)


	func _draw_gear(origin: Vector2, s: float, col: Color) -> void:
		var c := origin + Vector2(12 * s, 12 * s)
		var r_outer := 7.5 * s
		var r_inner := 4.5 * s
		var r_hole := 2.5 * s
		var n := 8
		var pts := PackedVector2Array()
		for i in n:
			var a := (float(i) + 0.5) * TAU / float(n)
			pts.append(c + Vector2(cos(a), sin(a)) * r_outer)
			var a2 := float(i + 1) * TAU / float(n)
			pts.append(c + Vector2(cos(a2), sin(a2)) * r_inner)
		draw_colored_polygon(pts, col)
		draw_circle(c, r_hole, HOLE_BG)
