extends MarginContainer

# ── Constants ───────────────────────────────────────────────────────────────
const ACCENT       := Color(0.0, 1.0, 0.851)   # #00FFD9
const BG           := Color(0.039, 0.055, 0.078) # #0A0E14
const BORDER       := Color(0.165, 0.208, 0.271) # #2A3545
const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD    := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

# ── Stack bar animation ──────────────────────────────────────────────────────
const BAR_PHASES := [0.0, 0.4, 0.8]   # seconds offset per bar
const BAR_CYCLE  := 1.2               # seconds per full pulse

# ── Node references ──────────────────────────────────────────────────────────
var _cp_label:        Label
var _rate_label:      Label
var _tooltip_panel:   PanelContainer
var _tooltip_rows:    VBoxContainer
var _stack_bars:      Array[ColorRect] = []
var _bar_timers:      Array[float]     = [0.0, 0.0, 0.0]

# ── State ────────────────────────────────────────────────────────────────────

# ────────────────────────────────────────────────────────────────────────────
func _ready() -> void:
	custom_minimum_size = Vector2(220, 0)
	_build_tree()
	get_parent().add_child(_tooltip_panel)
	_refresh_cp(GameState.cp)
	_refresh_rate()
	EventBus.cp_changed.connect(_on_cp_changed)
	EventBus.simulation_tick_completed.connect(_on_tick)
	EventBus.state_reset.connect(_on_state_reset)

# ── Build internal node tree ─────────────────────────────────────────────────
func _build_tree() -> void:
	# Outer panel
	var panel := PanelContainer.new()
	var style := StyleBoxFlat.new()
	style.bg_color = BG
	style.border_color = BORDER
	style.set_border_width_all(1)
	style.set_content_margin_all(12)
	panel.add_theme_stylebox_override("panel", style)
	add_child(panel)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 4)
	panel.add_child(vbox)

	# Header row: COMPUTE + pulse dot
	var header := HBoxContainer.new()
	header.add_theme_constant_override("separation", 0)
	vbox.add_child(header)

	var compute_label := Label.new()
	compute_label.text = "COMPUTE"
	compute_label.add_theme_font_override("font", FONT_BOLD)
	compute_label.add_theme_font_size_override("font_size", 10)
	compute_label.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	compute_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header.add_child(compute_label)

	var dot := Label.new()
	dot.text = "●"
	dot.add_theme_font_override("font", FONT_REGULAR)
	dot.add_theme_font_size_override("font_size", 10)
	dot.add_theme_color_override("font_color", ACCENT)
	header.add_child(dot)

	# CP number row: stack bars + number
	var cp_row := HBoxContainer.new()
	cp_row.add_theme_constant_override("separation", 8)
	cp_row.alignment = BoxContainer.ALIGNMENT_CENTER
	vbox.add_child(cp_row)

	var bars_col := VBoxContainer.new()
	bars_col.add_theme_constant_override("separation", 3)
	bars_col.alignment = BoxContainer.ALIGNMENT_CENTER
	cp_row.add_child(bars_col)

	for i in 3:
		var bar := ColorRect.new()
		bar.color = ACCENT
		bar.custom_minimum_size = Vector2(14, 3)
		bars_col.add_child(bar)
		_stack_bars.append(bar)

	_cp_label = Label.new()
	_cp_label.add_theme_font_override("font", FONT_BOLD)
	_cp_label.add_theme_font_size_override("font_size", 32)
	_cp_label.add_theme_color_override("font_color", Color.WHITE)
	_cp_label.text = "0"
	cp_row.add_child(_cp_label)

	# Rate row: +X/sec + [?] button
	var rate_row := HBoxContainer.new()
	rate_row.add_theme_constant_override("separation", 4)
	vbox.add_child(rate_row)

	_rate_label = Label.new()
	_rate_label.add_theme_font_override("font", FONT_BOLD)
	_rate_label.add_theme_font_size_override("font_size", 13)
	_rate_label.add_theme_color_override("font_color", ACCENT)
	_rate_label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_rate_label.text = "+0.0 / sec"
	rate_row.add_child(_rate_label)

	var tooltip_btn := Button.new()
	tooltip_btn.text = "[?]"
	tooltip_btn.add_theme_font_override("font", FONT_REGULAR)
	tooltip_btn.add_theme_font_size_override("font_size", 11)
	tooltip_btn.mouse_entered.connect(_show_tooltip)
	tooltip_btn.mouse_exited.connect(_hide_tooltip)
	tooltip_btn.focus_mode = Control.FOCUS_NONE
	rate_row.add_child(tooltip_btn)

	# Tooltip panel (hidden by default)
	_tooltip_panel = PanelContainer.new()
	var tip_style := StyleBoxFlat.new()
	tip_style.bg_color = BG
	tip_style.border_color = BORDER
	tip_style.set_border_width_all(1)
	tip_style.set_content_margin_all(10)
	_tooltip_panel.add_theme_stylebox_override("panel", tip_style)
	_tooltip_panel.visible = false
	_tooltip_panel.position = Vector2(0, size.y + 4)
	_tooltip_panel.z_index = 50

	_tooltip_rows = VBoxContainer.new()
	_tooltip_rows.add_theme_constant_override("separation", 2)
	_tooltip_panel.add_child(_tooltip_rows)

# ── Animation ────────────────────────────────────────────────────────────────
func _process(delta: float) -> void:
	for i in 3:
		_bar_timers[i] = fmod(_bar_timers[i] + delta, BAR_CYCLE)
		var phase := fmod(_bar_timers[i] + BAR_PHASES[i], BAR_CYCLE) / BAR_CYCLE
		var alpha: float = 0.3 + 0.7 * abs(sin(phase * PI))
		_stack_bars[i].color = Color(ACCENT.r, ACCENT.g, ACCENT.b, alpha)

# ── Refresh helpers ──────────────────────────────────────────────────────────
func _refresh_cp(new_cp: int) -> void:
	_cp_label.text = str(new_cp)

func _refresh_rate() -> void:
	var rate := GameState.cp_per_sec
	_rate_label.text = "+%.1f / sec" % rate

func _refresh_tooltip() -> void:
	for child in _tooltip_rows.get_children():
		child.queue_free()

	var header := Label.new()
	header.text = "INCOME BREAKDOWN"
	header.add_theme_font_override("font", FONT_BOLD)
	header.add_theme_font_size_override("font_size", 10)
	header.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	_tooltip_rows.add_child(header)

	# Per-country stream B rows
	for country_id in GameState.infiltration_map:
		var entry: Dictionary = GameState.infiltration_map[country_id]
		var spread: float = entry.get("spread_pct", 0.0)
		if spread <= 0.0:
			continue
		var data := DataManager.get_country(country_id)
		if data.is_empty():
			continue
		var multiplier: float = data.get("cp_multiplier", 1.0)
		var contrib: float = (spread / 100.0) * multiplier
		var row := _make_tooltip_row(data.get("name", country_id), contrib)
		_tooltip_rows.add_child(row)

	# Total row
	var divider := HSeparator.new()
	_tooltip_rows.add_child(divider)
	var total_row := _make_tooltip_row("TOTAL / SEC", GameState.cp_per_sec)
	_tooltip_rows.add_child(total_row)

func _make_tooltip_row(label_text: String, value: float) -> HBoxContainer:
	var row := HBoxContainer.new()
	var lbl := Label.new()
	lbl.text = label_text
	lbl.add_theme_font_override("font", FONT_REGULAR)
	lbl.add_theme_font_size_override("font_size", 11)
	lbl.add_theme_color_override("font_color", Color(0.8, 0.8, 0.8))
	lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	row.add_child(lbl)
	var val := Label.new()
	val.text = "+%.1f" % value
	val.add_theme_font_override("font", FONT_REGULAR)
	val.add_theme_font_size_override("font_size", 11)
	val.add_theme_color_override("font_color", ACCENT)
	row.add_child(val)
	return row

# ── Tooltip visibility ───────────────────────────────────────────────────────
func _show_tooltip() -> void:
	_refresh_tooltip()
	_tooltip_panel.global_position = global_position + Vector2(0, size.y + 4)
	_tooltip_panel.visible = true

func _hide_tooltip() -> void:
	_tooltip_panel.visible = false

# ── Signal handlers ──────────────────────────────────────────────────────────
func _on_cp_changed(new_cp: int) -> void:
	_refresh_cp(new_cp)

func _on_tick() -> void:
	_refresh_rate()
	if _tooltip_panel.visible:
		_refresh_tooltip()

func _on_state_reset() -> void:
	_refresh_cp(GameState.cp)
	_refresh_rate()
	_hide_tooltip()
