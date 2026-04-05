extends Control
class_name BurstNodeManager
## GDD §1.2 burst nodes — pooled map clickables; tick from WorldMap Phase 6 (after CPEngine).

const VIEWBOX_SIZE := Vector2(2000.0, 857.0)
const _BURST_SCENE := preload("res://scenes/world_map/burst_node.tscn")

var _cfg: Dictionary = {}

var _pool_free: Array[BurstNode] = []
var _active: Array[BurstNode] = []
var _total_nodes_created: int = 0

var _cp_boost: int = 0
var _stale_cp_counter: int = 0
var _ticks_without_cp_increase: int = 0
var _prev_cp_for_stale: int = 0

var _control_heartbeat_acc_sec: float = 0.0
var _control_bubble_showing: bool = false
var _num_threat_bubbles: int = 0

var _streams: Dictionary = {}
var _polygon_cache: Dictionary = {}


func _ready() -> void:
	_cfg = DataManager.get_burst_nodes_config()
	_prev_cp_for_stale = GameState.cp
	_preload_sfx_streams()
	_prewarm_pool()
	EventBus.route_timer_fired.connect(_on_route_timer_fired)
	EventBus.adversary_action_fired.connect(_on_adversary_action_fired)
	EventBus.state_reset.connect(_on_state_reset)


func _exit_tree() -> void:
	if EventBus.route_timer_fired.is_connected(_on_route_timer_fired):
		EventBus.route_timer_fired.disconnect(_on_route_timer_fired)
	if EventBus.adversary_action_fired.is_connected(_on_adversary_action_fired):
		EventBus.adversary_action_fired.disconnect(_on_adversary_action_fired)
	if EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.disconnect(_on_state_reset)


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_reposition_all_active()


func tick(delta: float) -> void:
	var scaled_delta: float = _scaled_delta(delta)
	_step_cp_boost_catchup()
	_tick_lifetimes(scaled_delta)
	_tick_control_heartbeat(scaled_delta)
	_prev_cp_for_stale = GameState.cp


## Two-pass burst click detection:
## 1) Exact country-polygon match (fast, handles the common case).
## 2) Generous proximity fallback in layer space — covers cases where the
##    OS-level mouse offset pushes the resolved click outside the burst's
##    country polygon (edge spawns on small countries).
func try_handle_click(picked_country_id: String, layer_local_pos: Vector2) -> bool:
	if not picked_country_id.is_empty():
		var i: int = _active.size()
		while i > 0:
			i -= 1
			var node: BurstNode = _active[i]
			if not node.visible or node.mouse_filter == Control.MOUSE_FILTER_IGNORE:
				continue
			if node.country_id == picked_country_id:
				on_burst_node_clicked(node)
				return true
	var i: int = _active.size()
	while i > 0:
		i -= 1
		var node: BurstNode = _active[i]
		if not node.visible or node.mouse_filter == Control.MOUSE_FILTER_IGNORE:
			continue
		var centre: Vector2 = node.position + node.size * 0.5
		var rad: float = maxf(node.size.x, node.size.y) * 1.5
		if centre.distance_to(layer_local_pos) <= rad:
			on_burst_node_clicked(node)
			return true
	return false


func on_burst_node_clicked(node: BurstNode) -> void:
	if not _active.has(node):
		return
	var t: String = node.burst_type
	if t == _type_threat():
		EventBus.threat_node_countered.emit(node.country_id, node.action_id)
	elif t == _type_control():
		var mn: int = int(_cfg.get("control_reward_min", 1))
		var mx: int = int(_cfg.get("control_reward_max", 3))
		var roll: int = randi_range(mn, mx)
		var tier: int = GameState.get_highest_upgrade_tier()
		var reward: int = roll * (1 + tier)
		GameState.cp += reward
		EventBus.cp_changed.emit(GameState.cp)
		_cp_boost = 0
		_stale_cp_counter = 0
		_ticks_without_cp_increase = 0
	_release_burst_node(node)


func _scaled_delta(delta: float) -> float:
	return delta * GameState.game_speed


func _step_cp_boost_catchup() -> void:
	var stale_ticks: int = int(_cfg.get("cp_stale_ticks", 3))
	if GameState.cp > _prev_cp_for_stale:
		_ticks_without_cp_increase = 0
	else:
		_ticks_without_cp_increase += 1
		if _ticks_without_cp_increase >= stale_ticks:
			_stale_cp_counter += 1
			_ticks_without_cp_increase = 0
			if _stale_cp_counter >= 3:
				_cp_boost += 1
				_stale_cp_counter = 0


func _get_control_heartbeat_interval() -> float:
	var base_i: float = float(_cfg.get("base_interval_sec", 12.0))
	var gi: float = GameState.get_global_influence()
	var interval: float = (base_i / maxf(GameState.spread.actual_spread_rate, 0.01)) / (1.0 + gi / 100.0)
	interval /= 1.0 + float(_cp_boost) * 0.2
	return maxf(interval, 0.35)


func _tick_control_heartbeat(scaled_delta: float) -> void:
	if _control_bubble_showing:
		return
	_control_heartbeat_acc_sec += scaled_delta
	if _control_heartbeat_acc_sec < _get_control_heartbeat_interval():
		return
	_control_heartbeat_acc_sec = 0.0
	_try_spawn_control()


func _tick_lifetimes(scaled_delta: float) -> void:
	var to_expire: Array[BurstNode] = []
	for node: BurstNode in _active:
		node.advance_life(scaled_delta)
		if node.remaining_sec <= 0.0:
			to_expire.append(node)
	for node: BurstNode in to_expire:
		EventBus.burst_node_expired.emit(node.burst_type)
		_release_burst_node(node)


func _pick_random_seeded_country_id() -> String:
	var candidates: Array[String] = []
	for country_key in GameState.infiltration_map:
		var st: Dictionary = GameState.infiltration_map[country_key]
		if st.get("is_seeded", false):
			candidates.append(str(country_key))
	if candidates.is_empty():
		return ""
	return candidates[randi() % candidates.size()]


func _jitter_data_vec() -> Vector2:
	var j: float = float(_cfg.get("jitter_data_units", 40.0))
	return Vector2(randf_range(-j, j), randf_range(-j, j))


func _data_to_layer_offset(d: Vector2) -> Vector2:
	return Vector2(d.x / VIEWBOX_SIZE.x * size.x, d.y / VIEWBOX_SIZE.y * size.y)


func _layer_pos_for_country(country_id: String, jitter_data: Vector2) -> Vector2:
	var anchor: Array = DataManager.get_country_anchor(country_id)
	if anchor.size() < 2:
		return size * 0.5
	var p := Vector2(float(anchor[0]), float(anchor[1]))
	var base := Vector2(p.x / VIEWBOX_SIZE.x * size.x, p.y / VIEWBOX_SIZE.y * size.y)
	return base + _data_to_layer_offset(jitter_data)


func _layer_to_data(layer_pos: Vector2) -> Vector2:
	if size.x < 0.001 or size.y < 0.001:
		return Vector2.ZERO
	return Vector2(layer_pos.x / size.x * VIEWBOX_SIZE.x, layer_pos.y / size.y * VIEWBOX_SIZE.y)


func _get_polygon_packed(country_id: String) -> PackedVector2Array:
	if _polygon_cache.has(country_id):
		return _polygon_cache[country_id] as PackedVector2Array
	var poly: Dictionary = DataManager.get_country_polygon(country_id)
	var pts_raw: Variant = poly.get("points", [])
	var packed := WorldMapMapCanvas.polygon_points_to_data_packed(pts_raw as Array)
	_polygon_cache[country_id] = packed
	return packed


func _is_data_point_in_country(country_id: String, data_pt: Vector2) -> bool:
	var packed: PackedVector2Array = _get_polygon_packed(country_id)
	if packed.size() < 3:
		return true
	return Geometry2D.is_point_in_polygon(data_pt, packed)


func _constrained_jitter(country_id: String) -> Vector2:
	var anchor: Array = DataManager.get_country_anchor(country_id)
	if anchor.size() < 2:
		return Vector2.ZERO
	var anchor_pt := Vector2(float(anchor[0]), float(anchor[1]))
	for attempt: int in 6:
		var jitter: Vector2 = _jitter_data_vec()
		if _is_data_point_in_country(country_id, anchor_pt + jitter):
			return jitter
	return Vector2.ZERO


func _apply_stack_offset(layer_centre: Vector2, country_id: String) -> Vector2:
	var out := layer_centre
	var step_data: float = float(_cfg.get("stack_offset_data_units", 80.0))
	var step_layer: Vector2 = _data_to_layer_offset(Vector2(step_data, 0.0))
	var guard: int = 0
	while _overlaps_active_centre(out) and guard < 12:
		var candidate: Vector2 = out + step_layer.rotated(TAU * 0.125 * float(guard))
		if _is_data_point_in_country(country_id, _layer_to_data(candidate)):
			out = candidate
		guard += 1
	return out


func _overlaps_active_centre(candidate: Vector2) -> bool:
	var half: float = float(_cfg.get("node_size_px", 56)) * 0.5
	var min_d: float = half * 2.2
	for node: BurstNode in _active:
		var c: Vector2 = node.position + node.size * 0.5
		if c.distance_to(candidate) < min_d:
			return true
	return false


func _try_spawn_control() -> void:
	var cid := _pick_random_seeded_country_id()
	if cid.is_empty():
		return
	var jitter := _constrained_jitter(cid)
	var centre := _apply_stack_offset(_layer_pos_for_country(cid, jitter), cid)
	_spawn_burst(_type_control(), cid, "", 0.0, jitter, centre)


func _on_route_timer_fired(_source_country_id: String, destination_country_id: String) -> void:
	pass # [REMOVED IN V1] SPREAD burst nodes removed — CONTROL nodes handle CP income


func _on_adversary_action_fired(country_id: String, action_id: String) -> void:
	if _num_threat_bubbles >= 5:
		return
	var jitter := _constrained_jitter(country_id)
	var centre := _apply_stack_offset(_layer_pos_for_country(country_id, jitter), country_id)
	_spawn_burst(_type_threat(), country_id, action_id, 0.0, jitter, centre)


func _spawn_burst(
	p_type: String,
	p_country: String,
	p_action: String,
	p_reward_placeholder: float,
	jitter_data: Vector2,
	layer_centre: Vector2
) -> void:
	if p_type == _type_control() and _control_bubble_showing:
		return
	var node := _acquire_burst_node()
	if node == null:
		return
	var life: float = float(_cfg.get("burst_lifetime_sec", 5.0))
	var ns: float = float(_cfg.get("node_size_px", 56))
	var sfx: AudioStream = _streams.get(p_type) as AudioStream
	node.activate(self, p_type, p_country, p_action, p_reward_placeholder, life, sfx)
	node.jitter_data = jitter_data
	node.position = layer_centre - Vector2(ns * 0.5, ns * 0.5)
	node.size = Vector2(ns, ns)
	_active.append(node)
	if p_type == _type_control():
		_control_bubble_showing = true
	elif p_type == _type_threat():
		_num_threat_bubbles += 1


func _acquire_burst_node() -> BurstNode:
	if not _pool_free.is_empty():
		return _pool_free.pop_back() as BurstNode
	var cap: int = int(_cfg.get("pool_hard_cap", 16))
	if _total_nodes_created >= cap:
		return null
	var inst: Node = _BURST_SCENE.instantiate()
	var bn: BurstNode = inst as BurstNode
	add_child(bn)
	_total_nodes_created += 1
	return bn


func _release_burst_node(node: BurstNode) -> void:
	if not _active.has(node):
		return
	_active.erase(node)
	if node.burst_type == _type_control():
		_control_bubble_showing = false
	elif node.burst_type == _type_threat():
		_num_threat_bubbles = maxi(0, _num_threat_bubbles - 1)
	node.deactivate()
	_pool_free.append(node)


func _reposition_all_active() -> void:
	var ns: float = float(_cfg.get("node_size_px", 56))
	for node: BurstNode in _active:
		var centre := _layer_pos_for_country(node.country_id, node.jitter_data)
		node.position = centre - Vector2(ns * 0.5, ns * 0.5)


func _prewarm_pool() -> void:
	var want: int = int(_cfg.get("pool_prewarm", 10))
	var cap: int = int(_cfg.get("pool_hard_cap", 16))
	want = mini(want, cap)
	while _total_nodes_created < want:
		var inst: Node = _BURST_SCENE.instantiate()
		var bn: BurstNode = inst as BurstNode
		add_child(bn)
		bn.deactivate()
		_pool_free.append(bn)
		_total_nodes_created += 1


func _preload_sfx_streams() -> void:
	_try_load_stream(str(_cfg.get("appear_sfx_control", "")), str(_cfg.get("type_control", "CONTROL")))
	_try_load_stream(str(_cfg.get("appear_sfx_spread", "")), str(_cfg.get("type_spread", "SPREAD")))
	_try_load_stream(str(_cfg.get("appear_sfx_threat", "")), str(_cfg.get("type_threat", "THREAT")))


func _try_load_stream(path: String, burst_type_key: String) -> void:
	if path.is_empty() or not ResourceLoader.exists(path):
		return
	var res: Resource = load(path)
	if res is AudioStream:
		_streams[burst_type_key] = res


func _on_state_reset() -> void:
	_cp_boost = 0
	_stale_cp_counter = 0
	_ticks_without_cp_increase = 0
	_prev_cp_for_stale = GameState.cp
	_control_heartbeat_acc_sec = 0.0
	_control_bubble_showing = false
	_num_threat_bubbles = 0
	var copy: Array[BurstNode] = _active.duplicate()
	for node: BurstNode in copy:
		_release_burst_node(node)


func _type_control() -> String:
	return str(_cfg.get("type_control", "CONTROL"))


func _type_spread() -> String:
	return str(_cfg.get("type_spread", "SPREAD"))


func _type_threat() -> String:
	return str(_cfg.get("type_threat", "THREAT"))
