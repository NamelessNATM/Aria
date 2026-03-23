extends Node2D

@export var source_country_id: String
@export var source_sector_id: String
@export var target_country_id: String

const EXPIRY_SECONDS := 20.0
const PLANT_VALUE := 5.0

signal bubble_clicked(source_country_id, source_sector_id, target_country_id)
signal bubble_expired(source_country_id, source_sector_id, target_country_id)

@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var expiry_timer: Timer = $ExpiryTimer
@onready var click_area: Area2D = $ClickArea
@onready var sfx: AudioStreamPlayer = $SFX

func _ready() -> void:
	set_process_unhandled_input(true)
	expiry_timer.timeout.connect(_on_expired)
	click_area.input_event.connect(_on_input_event)
	expiry_timer.wait_time = EXPIRY_SECONDS
	expiry_timer.one_shot = true
	expiry_timer.start()
	_play_appear_animation()

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		var mouse_event := event as InputEventMouseButton
		if mouse_event.button_index == MOUSE_BUTTON_LEFT and mouse_event.pressed:
			var local_pos := to_local(get_viewport().get_mouse_position())
			if local_pos.length() <= 24.0:
				bubble_clicked.emit(source_country_id, source_sector_id, target_country_id)
				_confirm_seed()
				get_viewport().set_input_as_handled()

func _on_input_event(_viewport: Node, event: InputEvent, _shape_idx: int) -> void:
	pass

func _confirm_seed() -> void:
	GameState.set_sector_infiltration(target_country_id, source_sector_id, PLANT_VALUE)
	if GameState.has_method("set_country_seeded"):
		GameState.set_country_seeded(target_country_id, true)
	else:
		push_warning("GameState.set_country_seeded(target_country_id, true) is not implemented yet.")
	_play_sfx_stub()
	queue_free()

func _on_expired() -> void:
	bubble_expired.emit(source_country_id, source_sector_id, target_country_id)
	_play_sfx_stub()
	var tween := create_tween()
	tween.tween_property(self, "modulate:a", 0.0, 0.5)
	tween.finished.connect(queue_free)

func _play_appear_animation() -> void:
	if animation_player.has_animation("appear"):
		animation_player.play("appear")
	else:
		modulate.a = 1.0

func _play_sfx_stub() -> void:
	if sfx.stream != null:
		sfx.play()
