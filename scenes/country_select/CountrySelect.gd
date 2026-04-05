extends Control

# ── Constants ────────────────────────────────────────────────────────────────
const WORLD_MAP_SCENE    := "res://scenes/world_map/world_map.tscn"
const MAIN_MENU_SCENE    := "res://scenes/main_menu/main_menu.tscn"
const ACCENT             := Color(0.0, 1.0, 0.851)         # #00FFD9
const ACCENT_DIM         := Color(0.0, 0.667, 0.533)       # #00AA88
const BG                 := Color(0.039, 0.055, 0.078)      # #0A0E14
const BORDER             := Color(0.165, 0.208, 0.271)      # #2A3545
const FONT_REGULAR       := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")
const FONT_BOLD          := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")

# ── Node references (assigned in _build_tree) ────────────────────────────────
var _map_canvas:        Control
var _pointer_sfx:       AudioStreamPlayer
var _commence_sfx_stream: AudioStream
var _preview_card:      PanelContainer
var _await_label:       Label
var _card_name:         Label
var _card_diff:         Label
var _card_ds:           Label
var _card_iq:           Label
var _card_flavour:      Label
var _confirm_btn:       Button

# ── State ────────────────────────────────────────────────────────────────────
var _selected_id: String = ""

# ────────────────────────────────────────────────────────────────────────────
func _ready() -> void:
	anchor_right  = 1.0
	anchor_bottom = 1.0
	_build_tree()
	_setup_audio_from_copy()
	call_deferred("_reposition_chrome")

func _build_tree() -> void:
	# Backdrop
	var backdrop := ColorRect.new()
	backdrop.set_anchors_preset(Control.PRESET_FULL_RECT)
	backdrop.color = BG
	add_child(backdrop)

	# Map canvas
	_map_canvas = load("res://scenes/country_select/CountrySelectMapCanvas.gd").new()
	_map_canvas.set_anchors_preset(Control.PRESET_FULL_RECT)
	_map_canvas.mouse_filter = Control.MOUSE_FILTER_STOP
	add_child(_map_canvas)
	_map_canvas.country_selected.connect(_on_country_selected)
	_map_canvas.selection_cleared.connect(_on_selection_cleared)
	_pointer_sfx = AudioStreamPlayer.new()
	_pointer_sfx.bus = &"SFX"
	add_child(_pointer_sfx)
	_map_canvas.country_pointer_entered.connect(_on_country_pointer_entered)

	# Header bar
	_build_header()

	# Chrome layer (pointer-events passthrough except interactive children)
	var chrome := Control.new()
	chrome.set_anchors_preset(Control.PRESET_FULL_RECT)
	chrome.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(chrome)

	# Await label (unselected state)
	_await_label = Label.new()
	_await_label.text = ">  AWAITING ENTRY NODE SELECTION_"
	_await_label.add_theme_font_override("font", FONT_REGULAR)
	_await_label.add_theme_font_size_override("font_size", 13)
	_await_label.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	_await_label.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
	_await_label.position = Vector2(32, -80)
	chrome.add_child(_await_label)

	# Preview card
	_build_preview_card(self)

func _build_header() -> void:
	var header := PanelContainer.new()
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0, 0, 0, 0.6)
	style.border_color = BORDER
	style.set_border_width_all(0)
	style.border_width_bottom = 1
	style.set_content_margin_all(0)
	header.add_theme_stylebox_override("panel", style)
	header.set_anchors_preset(Control.PRESET_TOP_WIDE)
	header.custom_minimum_size = Vector2(0, 40)
	add_child(header)

	var hbox := HBoxContainer.new()
	hbox.add_theme_constant_override("separation", 0)
	hbox.set_anchors_preset(Control.PRESET_FULL_RECT)
	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 24)
	margin.add_theme_constant_override("margin_right", 24)
	margin.add_theme_constant_override("margin_top", 0)
	margin.add_theme_constant_override("margin_bottom", 0)
	margin.set_anchors_preset(Control.PRESET_FULL_RECT)
	header.add_child(margin)
	margin.add_child(hbox)

	var title := Label.new()
	title.text = "SYS.OP // ENTRY NODE SELECTION"
	title.add_theme_font_override("font", FONT_BOLD)
	title.add_theme_font_size_override("font_size", 13)
	title.add_theme_color_override("font_color", ACCENT_DIM)
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hbox.add_child(title)

	var esc_label := Label.new()
	esc_label.text = "[ESC] CANCEL"
	esc_label.add_theme_font_override("font", FONT_REGULAR)
	esc_label.add_theme_font_size_override("font_size", 11)
	esc_label.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	hbox.add_child(esc_label)

func _build_preview_card(parent: Control) -> void:
	_preview_card = PanelContainer.new()
	_preview_card.custom_minimum_size = Vector2(420, 0)
	var style := StyleBoxFlat.new()
	style.bg_color = Color(BG.r, BG.g, BG.b, 0.95)
	style.border_color = ACCENT_DIM
	style.set_border_width_all(1)
	style.set_content_margin_all(24)
	_preview_card.add_theme_stylebox_override("panel", style)
	_preview_card.layout_mode = 0
	_preview_card.visible = false
	_preview_card.mouse_filter = Control.MOUSE_FILTER_STOP
	parent.add_child(_preview_card)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 12)
	_preview_card.add_child(vbox)

	# Target acquired header
	var target_lbl := Label.new()
	target_lbl.text = "TARGET ACQUIRED"
	target_lbl.add_theme_font_override("font", FONT_BOLD)
	target_lbl.add_theme_font_size_override("font_size", 10)
	target_lbl.add_theme_color_override("font_color", ACCENT_DIM)
	vbox.add_child(target_lbl)

	# Country name
	_card_name = Label.new()
	_card_name.add_theme_font_override("font", FONT_BOLD)
	_card_name.add_theme_font_size_override("font_size", 28)
	_card_name.add_theme_color_override("font_color", Color.WHITE)
	_card_name.text = ""
	vbox.add_child(_card_name)

	# Difficulty
	_card_diff = Label.new()
	_card_diff.add_theme_font_override("font", FONT_REGULAR)
	_card_diff.add_theme_font_size_override("font_size", 12)
	_card_diff.add_theme_color_override("font_color", Color(0.6, 0.6, 0.6))
	vbox.add_child(_card_diff)

	# DS / IQ grid
	var grid := HBoxContainer.new()
	grid.add_theme_constant_override("separation", 16)
	vbox.add_child(grid)

	var ds_col := _make_stat_col("Detection (DS)")
	_card_ds = ds_col[1]
	grid.add_child(ds_col[0])

	var iq_col := _make_stat_col("Infrastructure (IQ)")
	_card_iq = iq_col[1]
	grid.add_child(iq_col[0])

	# Flavour text
	_card_flavour = Label.new()
	_card_flavour.add_theme_font_override("font", FONT_REGULAR)
	_card_flavour.add_theme_font_size_override("font_size", 12)
	_card_flavour.add_theme_color_override("font_color", Color(0.8, 0.8, 0.8))
	_card_flavour.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_card_flavour.custom_minimum_size = Vector2(372, 0)
	vbox.add_child(_card_flavour)

	# Starting state note
	var note := Label.new()
	note.text = "STARTING STATE: spread_pct and controlled_pct begin at 0.0."
	note.add_theme_font_override("font", FONT_REGULAR)
	note.add_theme_font_size_override("font_size", 11)
	note.add_theme_color_override("font_color", Color(0.4, 0.4, 0.4))
	note.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	note.custom_minimum_size = Vector2(372, 0)
	vbox.add_child(note)

	_confirm_btn = Button.new()
	_confirm_btn.text = "COMMENCE INFILTRATION"
	_confirm_btn.add_theme_font_override("font", FONT_BOLD)
	_confirm_btn.add_theme_font_size_override("font_size", 13)
	_confirm_btn.custom_minimum_size = Vector2(372, 48)
	_confirm_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_confirm_btn.disabled = true
	_confirm_btn.mouse_filter = Control.MOUSE_FILTER_STOP
	_confirm_btn.pressed.connect(_on_confirm_pressed)
	var btn_normal := StyleBoxFlat.new()
	btn_normal.bg_color = Color(0, 0, 0, 0)
	btn_normal.border_color = ACCENT_DIM
	btn_normal.set_border_width_all(1)
	btn_normal.set_content_margin_all(12)
	var btn_hover := StyleBoxFlat.new()
	btn_hover.bg_color = ACCENT_DIM
	btn_hover.border_color = ACCENT_DIM
	btn_hover.set_border_width_all(1)
	btn_hover.set_content_margin_all(12)
	var btn_disabled := StyleBoxFlat.new()
	btn_disabled.bg_color = Color(0, 0, 0, 0)
	btn_disabled.border_color = Color(0.3, 0.3, 0.3)
	btn_disabled.set_border_width_all(1)
	btn_disabled.set_content_margin_all(12)
	_confirm_btn.add_theme_stylebox_override("normal", btn_normal)
	_confirm_btn.add_theme_stylebox_override("hover", btn_hover)
	_confirm_btn.add_theme_stylebox_override("pressed", btn_hover)
	_confirm_btn.add_theme_stylebox_override("disabled", btn_disabled)
	_confirm_btn.add_theme_color_override("font_color", ACCENT_DIM)
	_confirm_btn.add_theme_color_override("font_hover_color", BG)
	_confirm_btn.add_theme_color_override("font_disabled_color", Color(0.3, 0.3, 0.3))
	vbox.add_child(_confirm_btn)

func _make_stat_col(label_text: String) -> Array:
	var col := VBoxContainer.new()
	var lbl := Label.new()
	lbl.text = label_text
	lbl.add_theme_font_override("font", FONT_REGULAR)
	lbl.add_theme_font_size_override("font_size", 10)
	lbl.add_theme_color_override("font_color", Color(0.5, 0.5, 0.5))
	col.add_child(lbl)
	var val := Label.new()
	val.add_theme_font_override("font", FONT_BOLD)
	val.add_theme_font_size_override("font_size", 16)
	val.add_theme_color_override("font_color", ACCENT)
	val.text = "—"
	col.add_child(val)
	return [col, val]

func _reposition_chrome() -> void:
	if _preview_card == null:
		return
	await get_tree().process_frame
	await get_tree().process_frame
	var card_h: float = _preview_card.size.y if _preview_card.size.y > 48.0 else 380.0
	var target_y: float = size.y - card_h - 64.0
	_preview_card.position = Vector2(32.0, target_y)

func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_reposition_chrome()


func _setup_audio_from_copy() -> void:
	var copy: Dictionary = DataManager.get_country_select_copy()
	if copy.is_empty():
		return
	var audio_v: Variant = copy.get("audio", {})
	if typeof(audio_v) != TYPE_DICTIONARY:
		return
	var audio: Dictionary = audio_v
	var ptr_v: Variant = audio.get("pointer_sfx", "")
	if typeof(ptr_v) == TYPE_STRING:
		var ptr_path: String = ptr_v
		if not ptr_path.is_empty():
			if not FileAccess.file_exists(ptr_path):
				push_warning("Country select: pointer SFX file missing: %s" % ptr_path)
			else:
				var ptr_res: Resource = load(ptr_path)
				if ptr_res == null or not (ptr_res is AudioStream):
					push_warning("Country select: could not load pointer SFX: %s" % ptr_path)
				else:
					_pointer_sfx.stream = ptr_res as AudioStream
	var commence_v: Variant = audio.get("commence_sfx", "")
	if typeof(commence_v) != TYPE_STRING:
		return
	var commence_path: String = commence_v
	if commence_path.is_empty():
		return
	if not FileAccess.file_exists(commence_path):
		push_warning("Country select: commence SFX file missing: %s" % commence_path)
		return
	var commence_res: Resource = load(commence_path)
	if commence_res == null or not (commence_res is AudioStream):
		push_warning("Country select: could not load commence SFX: %s" % commence_path)
		return
	_commence_sfx_stream = commence_res as AudioStream


func _play_commence_sfx_one_shot() -> void:
	if _commence_sfx_stream == null:
		return
	var player := AudioStreamPlayer.new()
	player.stream = _commence_sfx_stream
	player.bus = &"SFX"
	get_tree().root.add_child(player)
	player.finished.connect(player.queue_free)
	player.play()


func _play_country_pointer_sfx() -> void:
	if _pointer_sfx != null and _pointer_sfx.stream != null:
		_pointer_sfx.play()


func _on_country_pointer_entered(_country_id: String) -> void:
	_play_country_pointer_sfx()

# ── Refresh preview ───────────────────────────────────────────────────────────
func _refresh_preview(country_id: String) -> void:
	var data := DataManager.get_country(country_id)
	if data.is_empty():
		return
	_card_name.text    = data.get("name", country_id).to_upper()
	_card_diff.text    = _difficulty_label(data.get("difficulty", ""))
	_card_ds.text      = "%.2f" % data.get("detection_sensitivity", 0.0)
	_card_iq.text      = "%.2f" % data.get("infrastructure_quality", 0.0)
	_card_flavour.text = data.get("flavour_text", "")
	_preview_card.visible = true
	_confirm_btn.disabled = false

func _difficulty_label(diff: String) -> String:
	match diff:
		"easy":      return "★ Easy"
		"medium":    return "★★ Medium"
		"hard":      return "★★★ Hard"
		"very_hard": return "★★★★ Very Hard"
		_:           return diff.capitalize()

# ── Signal handlers ───────────────────────────────────────────────────────────
func _on_country_selected(country_id: String) -> void:
	_play_country_pointer_sfx()
	_selected_id = country_id
	_refresh_preview(country_id)

func _on_confirm_pressed() -> void:
	if _selected_id == "":
		return
	_play_commence_sfx_one_shot()
	GameState.starting_country_id = _selected_id
	get_tree().change_scene_to_file(WORLD_MAP_SCENE)

# ── Input: ESC → main menu ───────────────────────────────────────────────────
func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		if _preview_card.visible:
			_on_selection_cleared()
			_map_canvas.clear_selection()
		else:
			get_tree().change_scene_to_file(MAIN_MENU_SCENE)

func _on_selection_cleared() -> void:
	_selected_id = ""
	_preview_card.visible = false
