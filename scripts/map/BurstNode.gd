class_name BurstNode
extends Node2D

enum BurstType { CONTROL = 0, SPREAD = 1, THREAT = 2 }

const EXPIRY_CONTROL_SPREAD_SEC := 20.0
const EXPIRY_THREAT_SEC := 15.0

const TYPE_CONTROL := {
	"label": "Harvest Data",
	"colour": Color("#4A90D9"),
}
const TYPE_SPREAD := {
	"label": "Spread Pulse",
	"colour": Color("#5DBF6A"),
}
const TYPE_THREAT := {
	"label": "Threat Response",
	"colour": Color("#D94A4A"),
}

const TYPE_DATA_MAP := {
	BurstType.CONTROL: TYPE_CONTROL,
	BurstType.SPREAD: TYPE_SPREAD,
	BurstType.THREAT: TYPE_THREAT,
}

signal burst_node_clicked(amount: float, burst_type: BurstType)
signal burst_node_expired()

var burst_type: BurstType = BurstType.CONTROL
## THREAT / signal routing: country where the adversary action fired (or spread destination).
var burst_country_id: String = ""
## THREAT only: adversary action id for threat_node_countered.
var burst_action_id: String = ""

var _cp_amount: float = 0.0
var _expired := false

var _pulse_tween: Tween
var _icon_sprite: Sprite2D

@onready var _glow_circle: Node2D = $GlowCircle
@onready var _pulse_ring: Node2D = $GlowCircle/PulseRing
@onready var _click_area: Area2D = $ClickArea
@onready var _label: Label = $Label
@onready var _animation_player: AnimationPlayer = $AnimationPlayer
@onready var _expiry_timer: Timer = $ExpiryTimer


func _ready() -> void:
	var entry: Dictionary = TYPE_DATA_MAP.get(burst_type, TYPE_CONTROL)
	_label.text = str(entry.get("label", "Burst"))
	var type_colour: Color = entry.get("colour", Color.WHITE)
	var icon_texture := load(_get_icon_path()) as Texture2D

	_pulse_ring.hide()

	if icon_texture != null:
		_icon_sprite = Sprite2D.new()
		_icon_sprite.texture = icon_texture
		_icon_sprite.scale = Vector2(1.0, 1.0)

		var mat := ShaderMaterial.new()
		var shader := Shader.new()
		shader.code = """
			shader_type canvas_item;
			uniform vec4 icon_color : source_color = vec4(1.0);
			void fragment() {
				vec4 tex = texture(TEXTURE, UV);
				COLOR = vec4(icon_color.rgb, tex.a * COLOR.a);
			}
		"""
		mat.shader = shader
		mat.set_shader_parameter("icon_color", type_colour)
		_icon_sprite.material = mat

		_glow_circle.add_child(_icon_sprite)
	if _pulse_ring.has_method("set_ring_color"):
		_pulse_ring.call("set_ring_color", type_colour)

	_expiry_timer.wait_time = EXPIRY_THREAT_SEC if burst_type == BurstType.THREAT else EXPIRY_CONTROL_SPREAD_SEC
	_expiry_timer.one_shot = true
	if not _expiry_timer.timeout.is_connected(_on_expired):
		_expiry_timer.timeout.connect(_on_expired)
	_expiry_timer.start()

	_start_pulse_tween()
	var _appear_sound := AudioStreamPlayer.new()
	add_child(_appear_sound)
	var stream := load("res://assets/audio/sfx/burst_appear.wav")
	if stream != null:
		_appear_sound.stream = stream
		_appear_sound.pitch_scale = _get_appear_pitch()
		_appear_sound.play()
	_glow_circle.queue_redraw()
	_pulse_ring.queue_redraw()


func _get_appear_pitch() -> float:
	match burst_type:
		BurstType.CONTROL:
			return 1.40
		BurstType.SPREAD:
			return 1.15
		BurstType.THREAT:
			return 0.75
		_:
			return 1.00


func _get_icon_path() -> String:
	match burst_type:
		BurstType.CONTROL:
			return "res://assets/icons/database.svg"
		BurstType.SPREAD:
			return "res://assets/icons/share-2.svg"
		BurstType.THREAT:
			return "res://assets/icons/mic-off.svg"
		_:
			return "res://assets/icons/database.svg"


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
	if not event is InputEventMouseButton:
		return
	var mouse_event := event as InputEventMouseButton
	if mouse_event.button_index != MOUSE_BUTTON_LEFT or not mouse_event.pressed:
		return

	var local_event := make_input_local(mouse_event) as InputEventMouseButton
	if local_event.position.length() > 28.0:
		return

	get_viewport().set_input_as_handled()
	_expired = true
	_expiry_timer.stop()
	if is_instance_valid(_pulse_tween):
		_pulse_tween.kill()
	burst_node_clicked.emit(_cp_amount, burst_type)
	_play_pop_animation()


func _play_pop_animation() -> void:
	if _animation_player != null and _animation_player.has_animation("pop"):
		_animation_player.play("pop")
		await _animation_player.animation_finished
		queue_free()
		return

	var tween := create_tween()
	tween.set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	tween.tween_property(self, "scale", Vector2(1.4, 1.4), 0.075)
	tween.tween_property(self, "scale", Vector2.ZERO, 0.075)
	tween.finished.connect(queue_free)


func _on_expired() -> void:
	if _expired:
		return
	_expired = true
	if is_instance_valid(_pulse_tween):
		_pulse_tween.kill()
	burst_node_expired.emit()
	var tween := create_tween()
	tween.set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	tween.tween_property(self, "modulate:a", 0.0, 0.4).from(1.0)
	tween.finished.connect(queue_free)
