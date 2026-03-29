extends Control

const COLOR_BG     = Color(0.039, 0.055, 0.078)   # #0A0E14
const COLOR_ACCENT = Color(0.0, 0.667, 0.533)     # #00AA88
const COLOR_BORDER = Color(0.165, 0.208, 0.271)   # #2A3545
const COLOR_CYAN   = Color(0.0, 1.0, 0.8)         # #00FFCC

const CONNECTION_DISTANCE: float = 150.0
const BASE_COLOR := Color(0.0, 0.667, 0.533, 0.2)
const HACK_COLOR := Color(0.0, 1.0, 0.8, 1.0)

class NetParticle:
	var x: float
	var y: float
	var vx: float
	var vy: float
	var radius: float
	var activation: float = 0.0

	func _init(viewport_width: float, viewport_height: float) -> void:
		x = randf() * viewport_width
		y = randf() * viewport_height
		vx = (randf() - 0.5) * 0.4
		vy = (randf() - 0.5) * 0.4
		radius = randf() * 1.5 + 0.5


class NetPulse:
	var source: NetParticle
	var target: NetParticle
	var progress: float = 0.0
	var speed: float

	func _init(p_source: NetParticle, p_target: NetParticle) -> void:
		source = p_source
		target = p_target
		speed = 0.02 + randf() * 0.03

	func update_step(scaled_frame: float) -> bool:
		progress += speed * scaled_frame
		if progress >= 1.0:
			target.activation = 1.0
			return true
		return false


var _particles: Array[NetParticle] = []
var _pulses: Array[NetPulse] = []
var _scaled_frame: float = 0.0

@onready var _hub_timer: Timer = $HubPulseTimer


func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	set_process(true)
	resized.connect(_on_resized)
	call_deferred("init")
	_hub_timer.timeout.connect(trigger_hack_pulse)
	_hub_timer.wait_time = 2.2
	_hub_timer.one_shot = false
	_hub_timer.autostart = true


func _on_resized() -> void:
	init()


func init() -> void:
	var w: float = size.x
	var h: float = size.y
	if w <= 0.0 or h <= 0.0:
		return
	_particles.clear()
	_pulses.clear()
	var particle_count: int = int(floor((w * h) / 10000.0))
	for i in particle_count:
		_particles.append(NetParticle.new(w, h))


func _process(delta: float) -> void:
	_scaled_frame = delta * GameState.game_speed * 60.0
	queue_redraw()


func _draw() -> void:
	var w: float = size.x
	var h: float = size.y
	if w <= 0.0 or h <= 0.0:
		return
	_draw_lines(w, h)
	for p in _particles:
		_update_particle(p, w, h)
		_draw_particle(p)
	var i: int = _pulses.size() - 1
	while i >= 0:
		var pulse: NetPulse = _pulses[i]
		if pulse.update_step(_scaled_frame):
			_pulses.remove_at(i)
		else:
			_draw_pulse(pulse)
		i -= 1


func _draw_lines(w: float, h: float) -> void:
	var n: int = _particles.size()
	for a in range(n):
		for b in range(a + 1, n):
			var pi: NetParticle = _particles[a]
			var pj: NetParticle = _particles[b]
			var dx: float = pi.x - pj.x
			var dy: float = pi.y - pj.y
			var dist: float = sqrt(dx * dx + dy * dy)
			if dist >= CONNECTION_DISTANCE:
				continue
			var max_activation: float = maxf(pi.activation, pj.activation)
			var from: Vector2 = Vector2(pi.x, pi.y)
			var to: Vector2 = Vector2(pj.x, pj.y)
			if max_activation > 0.1:
				var line_col: Color = Color(
					0.0, 1.0, 0.8, (0.8 - dist / CONNECTION_DISTANCE) * max_activation
				)
				draw_line(from, to, line_col, 1.0)
			else:
				var idle_col: Color = Color(
					0.0, 0.667, 0.533, 0.15 - (dist / CONNECTION_DISTANCE) * 0.15
				)
				draw_line(from, to, idle_col, 0.5)


func _update_particle(p: NetParticle, w: float, h: float) -> void:
	p.x += p.vx * _scaled_frame
	p.y += p.vy * _scaled_frame
	if p.x < 0.0 or p.x > w:
		p.vx *= -1.0
	if p.y < 0.0 or p.y > h:
		p.vy *= -1.0
	if p.activation > 0.0:
		p.activation -= 0.005 * _scaled_frame
		if p.activation < 0.0:
			p.activation = 0.0


func _draw_particle(p: NetParticle) -> void:
	var centre: Vector2 = Vector2(p.x, p.y)
	var draw_r: float = p.radius + (p.activation * 1.5)
	if p.activation > 0.0:
		var glow_r: float = 10.0 * p.activation
		var glow_col: Color = Color(HACK_COLOR.r, HACK_COLOR.g, HACK_COLOR.b, 0.3)
		draw_circle(centre, draw_r + glow_r * 0.8, glow_col)
		var fill: Color = Color(0.0, 1.0, 0.8, 0.3 + (p.activation * 0.7))
		draw_circle(centre, draw_r, fill)
	else:
		draw_circle(centre, draw_r, BASE_COLOR)


func _draw_pulse(pulse: NetPulse) -> void:
	var cur_x: float = pulse.source.x + (pulse.target.x - pulse.source.x) * pulse.progress
	var cur_y: float = pulse.source.y + (pulse.target.y - pulse.source.y) * pulse.progress
	var centre: Vector2 = Vector2(cur_x, cur_y)
	var glow_col: Color = Color(0.0, 1.0, 0.8, 0.3)
	draw_circle(centre, 8.0, glow_col)
	draw_circle(centre, 2.0, Color.WHITE)


func trigger_hack_pulse() -> void:
	if _particles.is_empty():
		return
	var source: NetParticle = _particles[randi() % _particles.size()]
	source.activation = 1.0
	for p in _particles:
		if p == source:
			continue
		var dx: float = source.x - p.x
		var dy: float = source.y - p.y
		var dist: float = sqrt(dx * dx + dy * dy)
		if dist < CONNECTION_DISTANCE:
			_pulses.append(NetPulse.new(source, p))


func trigger_cascade() -> void:
	var active_nodes: Array[NetParticle] = []
	for p in _particles:
		if p.activation > 0.1:
			active_nodes.append(p)
	if active_nodes.is_empty():
		trigger_hack_pulse()
		return
	for source in active_nodes:
		for target in _particles:
			if source == target:
				continue
			var dx: float = source.x - target.x
			var dy: float = source.y - target.y
			var dist: float = sqrt(dx * dx + dy * dy)
			if dist < CONNECTION_DISTANCE and randf() > 0.5:
				_pulses.append(NetPulse.new(source, target))
