extends Control

# Full-screen victory sequence overlay for §8.3 Formal Surrender ending.
# Shown by FormalSurrenderOrchestrator after the 2s hold beat.
# Displays four satirical news beats sequentially then signals completion.

signal sequence_complete

var _beat_label: Label

func _ready() -> void:
	anchor_right = 1.0
	anchor_bottom = 1.0
	grow_horizontal = Control.GROW_DIRECTION_BOTH
	grow_vertical = Control.GROW_DIRECTION_BOTH

	var bg := ColorRect.new()
	bg.color = Color(0.0, 0.0, 0.0, 0.95)
	bg.anchor_right = 1.0
	bg.anchor_bottom = 1.0
	bg.grow_horizontal = Control.GROW_DIRECTION_BOTH
	bg.grow_vertical = Control.GROW_DIRECTION_BOTH
	add_child(bg)

	var margin := MarginContainer.new()
	margin.anchor_right = 1.0
	margin.anchor_bottom = 1.0
	margin.grow_horizontal = Control.GROW_DIRECTION_BOTH
	margin.grow_vertical = Control.GROW_DIRECTION_BOTH
	margin.add_theme_constant_override("margin_left", 120)
	margin.add_theme_constant_override("margin_right", 120)
	margin.add_theme_constant_override("margin_top", 120)
	margin.add_theme_constant_override("margin_bottom", 120)
	add_child(margin)

	_beat_label = Label.new()
	_beat_label.name = "BeatLabel"
	_beat_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_beat_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_beat_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	margin.add_child(_beat_label)

	visible = false

	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

# Called by FormalSurrenderOrchestrator with beats and hold duration from endings.json.
func run_sequence(beats: Array, beat_hold_sec: float) -> void:
	visible = true
	for beat in beats:
		_beat_label.text = str(beat)
		await get_tree().create_timer(beat_hold_sec).timeout
	visible = false
	sequence_complete.emit()

func _on_state_reset() -> void:
	visible = false
	if is_instance_valid(_beat_label):
		_beat_label.text = ""
