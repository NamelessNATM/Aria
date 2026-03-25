extends CanvasLayer


func _ready() -> void:
	EventBus.ending_defeat_screen_requested.connect(_on_defeat_screen_requested)
	visible = false


func _on_defeat_screen_requested(beat_data: Dictionary) -> void:
	## Clear previous runtime children only (skip internal CanvasLayer nodes)
	for child in get_children():
		child.queue_free()

	var bg := ColorRect.new()
	bg.color = Color(0.0, 0.0, 0.0, 1.0)
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(bg)

	var vbox := VBoxContainer.new()
	vbox.set_anchors_and_offsets_preset(Control.PRESET_CENTER)
	vbox.alignment = BoxContainer.ALIGNMENT_CENTER
	add_child(vbox)

	var lines: Array = beat_data.get("lines", [])
	for line_text: Variant in lines:
		var lbl := Label.new()
		var s: String = str(line_text)
		if s.is_empty():
			lbl.custom_minimum_size = Vector2(0.0, 12.0)
		else:
			lbl.text = s
			lbl.add_theme_color_override("font_color", Color(1.0, 0.2, 0.2, 1.0))
			lbl.add_theme_font_size_override("font_size", 18)
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		vbox.add_child(lbl)

	visible = true

	var hold: float = float(beat_data.get("hold_seconds", 4.0))
	await get_tree().create_timer(hold).timeout

	visible = false
	EventBus.ending_beat_acknowledged.emit()
