extends Control
class_name BurstNode
## Pooled clickable burst UI — GDD §1.2 / §9.5.1. Appear SFX plays on activate, before animation.

const _Visuals := preload("res://scenes/world_map/BurstNodeVisuals.gd")

var manager: BurstNodeManager
var burst_type: String = ""
var country_id: String = ""
var action_id: String = ""
var reward_cp: int = 0
var remaining_sec: float = 5.0
## Data-space jitter (VIEWBOX) — reapplied on resize.
var jitter_data: Vector2 = Vector2.ZERO

var _anim_t: float = 0.0

@onready var _sfx: AudioStreamPlayer = $AppearSfx


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	visible = false
	set_process(false)


func _process(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	_anim_t += scaled_delta
	queue_redraw()


func _draw() -> void:
	var cfg: Dictionary = DataManager.get_burst_nodes_config()
	var lifetime: float = float(cfg.get("burst_lifetime_sec", 5.0))
	var fade_t: float = clampf(remaining_sec / lifetime, 0.0, 1.0)
	_Visuals.draw_burst(self, burst_type, _anim_t, fade_t)


func _gui_input(event: InputEvent) -> void:
	if manager == null:
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
			manager.on_burst_node_clicked(self)
			accept_event()


func activate(
	p_manager: BurstNodeManager,
	p_type: String,
	p_country: String,
	p_action: String,
	p_reward: float,
	p_lifetime: float,
	sfx_stream: AudioStream
) -> void:
	manager = p_manager
	burst_type = p_type
	country_id = p_country
	action_id = p_action
	reward_cp = int(round(p_reward))
	remaining_sec = p_lifetime
	_anim_t = 0.0
	mouse_filter = Control.MOUSE_FILTER_STOP
	visible = true
	if sfx_stream != null:
		_sfx.stream = sfx_stream
		_sfx.play()
	set_process(true)
	queue_redraw()


func advance_life(scaled_delta: float) -> void:
	remaining_sec -= scaled_delta


func deactivate() -> void:
	visible = false
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	manager = null
	burst_type = ""
	country_id = ""
	action_id = ""
	reward_cp = 0
	jitter_data = Vector2.ZERO
	set_process(false)
