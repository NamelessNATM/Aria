extends CanvasLayer

func _ready() -> void:
	EventBus.synergy_unlocked.connect(_on_synergy_unlocked)

func _on_synergy_unlocked(_synergy_id: String, synergy_name: String) -> void:
	_show_synergy_toast(synergy_name)

func _show_synergy_toast(synergy_name: String) -> void:
	var label := Label.new()
	label.text = "SYNERGY UNLOCKED: " + synergy_name
	label.anchor_left   = 0.5
	label.anchor_right  = 0.5
	label.anchor_top    = 0.05
	label.anchor_bottom = 0.05
	label.offset_left   = -200.0
	label.offset_right  =  200.0
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	add_child(label)

	var t := Timer.new()
	t.one_shot  = true
	t.wait_time = 3.0
	label.add_child(t)
	t.timeout.connect(func(): label.queue_free())
	t.start()
