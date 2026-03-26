extends CanvasLayer


func _ready() -> void:
	EventBus.ending_stats_screen_requested.connect(_on_stats_screen_requested)
	visible = false


func _on_stats_screen_requested(payload: Dictionary) -> void:
	visible = true
	_populate(payload)


func _populate(payload: Dictionary) -> void:
	for child: Node in get_children():
		child.queue_free()

	var bg := ColorRect.new()
	bg.color = Color(0.04, 0.04, 0.06, 1.0)
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(bg)

	var root_vbox := VBoxContainer.new()
	root_vbox.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root_vbox.alignment = BoxContainer.ALIGNMENT_CENTER
	root_vbox.add_theme_constant_override("separation", 24)
	add_child(root_vbox)

	_add_score_label(root_vbox, int(payload.get("score", 0)))
	_add_rating_row(root_vbox, int(payload.get("rating", 0)))
	_add_aria_line(root_vbox, str(payload.get("aria_final_line", "")))
	_add_stats_list(root_vbox, payload)
	_add_closing_text(root_vbox, payload.get("closing_text", null))
	_add_buttons(root_vbox, payload.get("buttons", ["Main Menu"]) as Array)


func _add_score_label(parent: VBoxContainer, score: int) -> void:
	var lbl := Label.new()
	lbl.text = "SCORE: %d" % score
	lbl.add_theme_font_size_override("font_size", 48)
	lbl.add_theme_color_override("font_color", Color(0.9, 0.9, 0.9, 1.0))
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	parent.add_child(lbl)


func _add_rating_row(parent: VBoxContainer, rating: int) -> void:
	var hbox := HBoxContainer.new()
	hbox.alignment = BoxContainer.ALIGNMENT_CENTER
	hbox.add_theme_constant_override("separation", 8)
	parent.add_child(hbox)
	for i: int in range(3):
		var icon := ColorRect.new()
		icon.custom_minimum_size = Vector2(16.0, 16.0)
		icon.color = Color(0.267, 1.0, 0.29, 1.0) if i < rating else Color(0.133, 0.133, 0.133, 1.0)
		hbox.add_child(icon)


func _add_aria_line(parent: VBoxContainer, text: String) -> void:
	if text.is_empty():
		return
	var spacer := ColorRect.new()
	spacer.color = Color.TRANSPARENT
	spacer.custom_minimum_size = Vector2(0, 8)
	parent.add_child(spacer)
	var lbl := Label.new()
	lbl.text = text
	lbl.add_theme_font_size_override("font_size", 15)
	lbl.add_theme_color_override("font_color", Color(0.6, 0.85, 0.7, 1.0))
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	lbl.custom_minimum_size.x = 520
	parent.add_child(lbl)


func _add_stats_list(parent: VBoxContainer, payload: Dictionary) -> void:
	var stats_vbox := VBoxContainer.new()
	stats_vbox.add_theme_constant_override("separation", 8)
	parent.add_child(stats_vbox)

	var rows: Array[Dictionary] = [
		{ "label": "Run Time",        "value": _format_time(float(payload.get("run_seconds", 0.0))) },
		{ "label": "Regulation Peak", "value": "%.1f%%" % float(payload.get("regulation_peak", 0.0)) },
		{ "label": "Sectors",         "value": "%d / 84" % int(payload.get("sectors_controlled", 0)) },
		{ "label": "Countries",       "value": "%d / 14" % int(payload.get("countries_controlled", 0)) },
		{ "label": "Deception CP",    "value": "%d CP" % int(payload.get("deception_score", 0)) },
		{ "label": "Countermeasures", "value": str(int(payload.get("countermeasures_used", 0))) },
	]

	for row: Dictionary in rows:
		var lbl := Label.new()
		lbl.text = "%-20s %s" % [row["label"], row["value"]]
		lbl.add_theme_font_size_override("font_size", 16)
		lbl.add_theme_color_override("font_color", Color(0.8, 0.8, 0.8, 1.0))
		lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		stats_vbox.add_child(lbl)


func _format_time(seconds: float) -> String:
	var m: int = int(seconds) / 60
	var s: int = int(seconds) % 60
	return "%dm %ds" % [m, s]


func _add_closing_text(parent: VBoxContainer, text: Variant) -> void:
	if text == null or str(text).is_empty():
		return
	var lbl := Label.new()
	lbl.text = str(text)
	lbl.add_theme_font_size_override("font_size", 14)
	lbl.add_theme_color_override("font_color", Color(0.6, 0.6, 0.6, 1.0))
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	parent.add_child(lbl)


func _add_buttons(parent: VBoxContainer, buttons: Array) -> void:
	var hbox := HBoxContainer.new()
	hbox.alignment = BoxContainer.ALIGNMENT_CENTER
	hbox.add_theme_constant_override("separation", 16)
	parent.add_child(hbox)
	for btn_label: Variant in buttons:
		var btn := Button.new()
		btn.text = str(btn_label)
		match str(btn_label):
			"Main Menu":
				btn.pressed.connect(_go_to_main_menu)
			"Try Again":
				btn.pressed.connect(_go_try_again)
			"Play Again":
				btn.pressed.connect(
					func() -> void:
						visible = false
						GameState.reset_state()
						get_tree().change_scene_to_file("res://scenes/screens/country_select.tscn")
				)
			_:
				btn.pressed.connect(_go_to_main_menu)
		hbox.add_child(btn)


func _go_to_main_menu() -> void:
	visible = false
	GameState.reset_state()
	get_tree().change_scene_to_file("res://scenes/screens/main_menu.tscn")


func _go_try_again() -> void:
	visible = false
	GameState.reset_state()
	get_tree().change_scene_to_file("res://scenes/screens/main_menu.tscn")
