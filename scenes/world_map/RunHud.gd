extends MarginContainer

# ── Preload widgets ──────────────────────────────────────────────────────────

# ── FormalSurrenderOrchestrator compat (direct-call bridge — [SURRENDER-BUS-CLEANUP]) ──
var _gi_label:           Label
var _ticker_label:       Label
var _status_label:       Label
var _gi_override_active: bool = false

signal upgrade_panel_requested

# ────────────────────────────────────────────────────────────────────────────
func _ready() -> void:
	# Full-rect layout canvas — widgets anchor inside this
	var canvas := Control.new()
	canvas.set_anchors_preset(Control.PRESET_FULL_RECT)
	canvas.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(canvas)

	# CP block — top-left, 16px margin per GDD §9.3
	var cp_block: MarginContainer = load("res://scenes/world_map/hud/RunHudCPBlock.gd").new()
	cp_block.set_anchor_and_offset(SIDE_LEFT,   0, 16)
	cp_block.set_anchor_and_offset(SIDE_TOP,    0, 16)
	cp_block.set_anchor_and_offset(SIDE_RIGHT,  0, 16)
	cp_block.set_anchor_and_offset(SIDE_BOTTOM, 0, 16)
	canvas.add_child(cp_block)

	# Upgrades button — bottom-left, 16px margin per GDD §9.3
	var upgrades_btn: MarginContainer = load("res://scenes/world_map/hud/RunHudUpgradesButton.gd").new()
	upgrades_btn.layout_mode = 0
	upgrades_btn.position = Vector2(16, 0)
	canvas.add_child(upgrades_btn)
	upgrades_btn.upgrade_panel_requested.connect(func(): upgrade_panel_requested.emit())
	# Position from bottom after layout resolves
	upgrades_btn.set_deferred("position", Vector2(16, 0))
	await get_tree().process_frame
	await get_tree().process_frame
	upgrades_btn.position = Vector2(16, canvas.size.y - upgrades_btn.size.y - 16)

	# Compat labels for FormalSurrenderOrchestrator (hidden until called)
	_gi_label = Label.new()
	_gi_label.visible = false
	canvas.add_child(_gi_label)

	_ticker_label = Label.new()
	_ticker_label.visible = false
	canvas.add_child(_ticker_label)

	_status_label = Label.new()
	_status_label.visible = false
	canvas.add_child(_status_label)

	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

# ── FormalSurrenderOrchestrator bridge ──────────────────────────────────────
func set_global_influence_display_override(show_as_full: bool) -> void:
	_gi_override_active = show_as_full
	_gi_label.visible = show_as_full
	if show_as_full:
		_gi_label.text = "Global Influence: 100%"

func enqueue_ticker_message(text: String) -> void:
	_ticker_label.text = text
	_ticker_label.visible = true

func set_aria_status_line(text: String) -> void:
	_status_label.text = text
	_status_label.visible = true

# ── State reset ──────────────────────────────────────────────────────────────
func _on_state_reset() -> void:
	_gi_override_active = false
	_gi_label.visible   = false
	_gi_label.text      = ""
	_ticker_label.visible = false
	_ticker_label.text    = ""
	_status_label.visible = false
	_status_label.text    = ""
