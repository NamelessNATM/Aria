extends Control
## §2.1 map shell: layout, EventBus route pulses (wall-clock delta), MapCanvas draw order.

const VIEWBOX_SIZE := Vector2(2000.0, 857.0)

const COLOUR_BACKDROP := Color(0.0392157, 0.054902, 0.0784314, 1.0)
const COLOUR_OCEAN := Color(0.0509804, 0.0823529, 0.12549, 1.0)

## Travel + fade use raw `delta` (visual time), not `GameState.game_speed` — WBS §2.1.
const ROUTE_PULSE_TRAVEL_SEC := 0.5
const ROUTE_PULSE_FADE_SEC := 0.28

@onready var _backdrop: ColorRect = $Backdrop as ColorRect
@onready var _ocean: ColorRect = $Ocean as ColorRect
@onready var _map_canvas: WorldMapMapCanvas = $MapCanvas as WorldMapMapCanvas
@onready var _hud: Control = $HUD as Control ## Placeholder for later HUD chrome (§2.7+).

## Pulse endpoints in country_polygons.json viewbox space; reprojected each frame on MapCanvas.
var _route_pulses: Array = []
var _dot_pools: Dictionary = {}
var _dots_lit: Dictionary = {}


func _ready() -> void:
	_backdrop.color = COLOUR_BACKDROP
	_ocean.color = COLOUR_OCEAN
	_hud.mouse_filter = Control.MOUSE_FILTER_IGNORE
	EventBus.route_timer_fired.connect(_on_route_timer_fired)
	_layout_map_area()
	_dot_pools = InfiltrationDotLatticeLayout.build_country_pools(
		DataManager.get_all_country_ids()
	)
	set_process(true)


func _exit_tree() -> void:
	if EventBus.route_timer_fired.is_connected(_on_route_timer_fired):
		EventBus.route_timer_fired.disconnect(_on_route_timer_fired)


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_layout_map_area()
	elif what == NOTIFICATION_VISIBILITY_CHANGED:
		set_process(is_visible_in_tree())


func get_map_rect() -> Rect2:
	return _compute_map_rect()


func get_route_pulses() -> Array:
	return _route_pulses


func get_dot_pools() -> Dictionary:
	return _dot_pools


func get_dots_lit() -> Dictionary:
	return _dots_lit


func _layout_map_area() -> void:
	# Resize notifications can run before @onready child refs exist.
	if not is_node_ready():
		return
	var r := _compute_map_rect()
	_ocean.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_ocean.position = r.position
	_ocean.size = r.size
	_map_canvas.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_map_canvas.position = r.position
	_map_canvas.size = r.size
	_map_canvas.queue_redraw()


func _compute_map_rect() -> Rect2:
	var avail := size
	if avail.x < 1.0 or avail.y < 1.0:
		return Rect2(Vector2.ZERO, Vector2.ZERO)
	var sx: float = avail.x / VIEWBOX_SIZE.x
	var sy: float = avail.y / VIEWBOX_SIZE.y
	var scale: float = minf(sx, sy)
	var w: float = VIEWBOX_SIZE.x * scale
	var h: float = VIEWBOX_SIZE.y * scale
	var x: float = (avail.x - w) * 0.5
	var y: float = (avail.y - h) * 0.5
	return Rect2(x, y, w, h)


func _process(delta: float) -> void:
	var needs_redraw := false
	if _advance_route_pulses(delta):
		needs_redraw = true
	if _poll_infiltration_dots():
		needs_redraw = true
	if needs_redraw:
		_map_canvas.queue_redraw()


func _poll_infiltration_dots() -> bool:
	var next_lit: Dictionary = {}
	for country_id: Variant in _dot_pools:
		var state: Dictionary = GameState.infiltration_map.get(country_id, {})
		var controlled_pct: float = float(state.get("controlled_pct", 0.0))
		var pool_size: int = (_dot_pools[country_id] as Dictionary)["pool"].size()
		var lit: int = clampi(
			int(floor(controlled_pct / 100.0 * float(pool_size))),
			0, pool_size
		)
		next_lit[country_id] = lit
	var any_changed := false
	for country_id: Variant in next_lit:
		var new_lit: int = int(next_lit[country_id])
		var prev: int = _dots_lit.get(country_id, -1)
		if new_lit != prev:
			any_changed = true
		_dots_lit[country_id] = new_lit
	return any_changed


func _on_route_timer_fired(source_country_id: String, destination_country_id: String) -> void:
	_spawn_route_pulse(source_country_id, destination_country_id)


func _spawn_route_pulse(source_id: String, dest_id: String) -> void:
	var fa: Array = DataManager.get_country_anchor(source_id)
	var ta: Array = DataManager.get_country_anchor(dest_id)
	if fa.size() < 2 or ta.size() < 2:
		return
	var pulse: Dictionary = {
		"from_data": Vector2(float(fa[0]), float(fa[1])),
		"to_data": Vector2(float(ta[0]), float(ta[1])),
		"travel_t": 0.0,
		"phase": 0,
		"fade_t": 0.0,
	}
	_route_pulses.append(pulse)
	set_process(true)
	_map_canvas.queue_redraw()


func _advance_route_pulses(delta: float) -> bool:
	var changed := false
	var i := 0
	while i < _route_pulses.size():
		var p: Dictionary = _route_pulses[i]
		var phase: int = int(p.get("phase", 0))
		if phase == 0:
			var nt: float = float(p.get("travel_t", 0.0)) + delta / ROUTE_PULSE_TRAVEL_SEC
			if nt >= 1.0:
				p["travel_t"] = 1.0
				p["phase"] = 1
				p["fade_t"] = 0.0
			else:
				p["travel_t"] = nt
			changed = true
		else:
			var nf: float = float(p.get("fade_t", 0.0)) + delta / ROUTE_PULSE_FADE_SEC
			if nf >= 1.0:
				_route_pulses.remove_at(i)
				changed = true
				continue
			p["fade_t"] = nf
			changed = true
		i += 1
	return changed
