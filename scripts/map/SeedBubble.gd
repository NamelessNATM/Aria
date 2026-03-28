extends Node2D

@export var source_country_id: String
@export var source_sector_id: String
@export var target_country_id: String

const EXPIRY_SECONDS := 20.0
const PLANT_VALUE := 5.0
const SEED_COLOR := Color("#4AD9D9") # Distinct cyan to contrast with burst nodes

signal bubble_clicked(source_country_id, source_sector_id, target_country_id)
signal bubble_expired(source_country_id, source_sector_id, target_country_id)

@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var expiry_timer: Timer = $ExpiryTimer
@onready var click_area: Area2D = $ClickArea
@onready var glow_sprite: Sprite2D = $Glow

var _pulse_tween: Tween
var _icon_sprite: Sprite2D
var _expired := false

func _ready() -> void:
	set_process_unhandled_input(true)
	expiry_timer.timeout.connect(_on_expired)
	click_area.input_event.connect(_on_input_event)
	expiry_timer.wait_time = EXPIRY_SECONDS
	expiry_timer.one_shot = true
	
	_setup_visuals()
	
	expiry_timer.start()
	_play_appear_animation()

func _setup_visuals() -> void:
	# Hide the old placeholder glow
	if glow_sprite != null:
		glow_sprite.hide()
		
	var icon_texture := load("res://assets/icons/share-2.svg") as Texture2D
	
	if icon_texture != null:
		_icon_sprite = Sprite2D.new()
		_icon_sprite.texture = icon_texture
		_icon_sprite.scale = Vector2(1.0, 1.0)
		
		# Inline shader to force color onto black SVGs while respecting alpha tweens
		var mat := ShaderMaterial.new()
		var shader := Shader.new()
		shader.code = """
			shader_type canvas_item;
			uniform vec4 icon_color : source_color = vec4(1.0);
			void fragment() {
				vec4 tex = texture(TEXTURE, UV);
				// Apply target RGB, keep texture's shape (tex.a), and multiply by node's modulate alpha (COLOR.a)
				COLOR = vec4(icon_color.rgb, tex.a * COLOR.a);
			}
		"""
		mat.shader = shader
		mat.set_shader_parameter("icon_color", SEED_COLOR)
		_icon_sprite.material = mat
		
		add_child(_icon_sprite)
		_start_pulse_tween()

func _start_pulse_tween() -> void:
	if is_instance_valid(_pulse_tween):
		_pulse_tween.kill()
		
	if _icon_sprite == null:
		return
		
	_pulse_tween = create_tween().set_loops()
	_pulse_tween.set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	_pulse_tween.tween_property(_icon_sprite, "scale", Vector2(1.2, 1.2), 0.6).from(Vector2(1.0, 1.0))
	_pulse_tween.parallel().tween_property(_icon_sprite, "modulate:a", 1.0, 0.6).from(0.6)
	_pulse_tween.tween_property(_icon_sprite, "scale", Vector2(1.0, 1.0), 0.6)
	_pulse_tween.parallel().tween_property(_icon_sprite, "modulate:a", 0.6, 0.6)

func _unhandled_input(event: InputEvent) -> void:
	if _expired:
		return
		
	if event is InputEventMouseButton:
		var mouse_event := event as InputEventMouseButton
		if mouse_event.button_index == MOUSE_BUTTON_LEFT and mouse_event.pressed:
			# Use local position to accurately measure distance regardless of camera zoom
			var local_event := make_input_local(mouse_event) as InputEventMouseButton
			if local_event.position.length() <= 24.0:
				_expired = true
				if is_instance_valid(_pulse_tween):
					_pulse_tween.kill()
				bubble_clicked.emit(source_country_id, source_sector_id, target_country_id)
				_confirm_seed()
				get_viewport().set_input_as_handled()

func _on_input_event(_viewport: Node, event: InputEvent, _shape_idx: int) -> void:
	pass

func _confirm_seed() -> void:
	GameState.set_sector_unlocked(target_country_id, source_sector_id, true)
	GameState.transfer_controlled(
		target_country_id,
		PLANT_VALUE - GameState.get_controlled_pct(target_country_id),
		GameState.TRANSFER_SOURCE_INFILTRATION
	)
	if GameState.has_method("set_country_seeded"):
		GameState.set_country_seeded(target_country_id, true)
	else:
		push_warning("GameState.set_country_seeded(target_country_id, true) is not implemented yet.")
	_play_sfx()
	queue_free()

func _on_expired() -> void:
	if _expired:
		return
	_expired = true
	if is_instance_valid(_pulse_tween):
		_pulse_tween.kill()
		
	bubble_expired.emit(source_country_id, source_sector_id, target_country_id)
	_play_sfx()
	
	var tween := create_tween()
	tween.set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	tween.tween_property(self, "modulate:a", 0.0, 0.5).from(1.0)
	tween.finished.connect(queue_free)

func _play_appear_animation() -> void:
	if animation_player != null and animation_player.has_animation("appear"):
		animation_player.play("appear")
	else:
		modulate.a = 1.0

func _play_sfx() -> void:
	var stream := load("res://assets/audio/sfx/seed_spread.wav") as AudioStream
	if stream == null:
		push_warning("Seed SFX not found at res://assets/audio/sfx/seed_spread.wav")
		return
		
	var audio := AudioStreamPlayer2D.new()
	audio.stream = stream
	audio.global_position = global_position
	
	# Attach to the main scene tree so the sound doesn't cut off when the bubble is freed
	var current_scene := get_tree().current_scene
	if current_scene != null:
		current_scene.add_child(audio)
		audio.play()
		audio.finished.connect(audio.queue_free)
