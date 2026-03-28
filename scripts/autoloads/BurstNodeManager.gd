extends Node

const MAX_NODES := 5
const BASE_INTERVAL := 12.0 ## [BALANCE-TBD] GDD §1.2 BURST NODE SYSTEM
const SPREAD_CP_REWARD := 8.0 ## [BALANCE-TBD]
const THREAT_CP_REWARD := 2.0 ## [BALANCE-TBD]

const BURST_NODE_SCENE := preload("res://scenes/map/burst_node.tscn")

var _active_nodes: Array = []
var _heartbeat_timer: Timer

var _cp_boost: int = 0
var _stale_cp_counter: int = 0
var _last_cp_value: float = 0.0


func _ready() -> void:
	_last_cp_value = GameState.cp
	_heartbeat_timer = Timer.new()
	_heartbeat_timer.one_shot = true
	add_child(_heartbeat_timer)
	_heartbeat_timer.timeout.connect(_on_heartbeat_timeout)
	_restart_heartbeat()

	if not EventBus.route_timer_fired.is_connected(_on_route_timer_fired):
		EventBus.route_timer_fired.connect(_on_route_timer_fired)
	if not EventBus.adversary_action_fired.is_connected(_on_adversary_action_fired):
		EventBus.adversary_action_fired.connect(_on_adversary_action_fired)
	if not GameState.state_reset.is_connected(_on_state_reset):
		GameState.state_reset.connect(_on_state_reset)


func _on_state_reset() -> void:
	_cp_boost = 0
	_stale_cp_counter = 0
	_last_cp_value = GameState.cp
	for node in _active_nodes:
		if is_instance_valid(node):
			node.queue_free()
	_active_nodes.clear()
	if _heartbeat_timer != null:
		_heartbeat_timer.stop()
	_restart_heartbeat()


func _restart_heartbeat() -> void:
	if _heartbeat_timer == null:
		return
	_heartbeat_timer.start(_get_effective_heartbeat_interval())


func _average_controlled_seeded() -> float:
	var sum := 0.0
	var n := 0
	for country_id in GameState.COUNTRY_IDS:
		if not GameState.infiltration_map.has(country_id):
			continue
		var cs: GameState.CountryState = GameState.infiltration_map[country_id]
		if cs.is_seeded:
			sum += cs.controlled_pct
			n += 1
	return sum / float(n) if n > 0 else 0.0


func _get_base_heartbeat_interval() -> float:
	var avg := _average_controlled_seeded()
	return BASE_INTERVAL / (1.0 + avg / 100.0)


func _get_effective_heartbeat_interval() -> float:
	var interval := _get_base_heartbeat_interval()
	return interval / (1.0 + float(_cp_boost) * 0.2)


func _on_heartbeat_timeout() -> void:
	if GameState.cp <= _last_cp_value:
		_stale_cp_counter += 1
		if _stale_cp_counter >= 3:
			_cp_boost += 1
			_stale_cp_counter = 0
	else:
		_last_cp_value = GameState.cp

	_spawn_control_burst_node()
	_restart_heartbeat()


func _prune_active_nodes() -> void:
	for i in range(_active_nodes.size() - 1, -1, -1):
		var node = _active_nodes[i]
		if not is_instance_valid(node):
			_active_nodes.remove_at(i)


func _on_route_timer_fired(_source_country_id: String, destination_country_id: String) -> void:
	_prune_active_nodes()
	_spawn_spread_at_country(destination_country_id)


func _on_adversary_action_fired(country_id: String, action_id: String) -> void:
	_prune_active_nodes()
	_spawn_threat_at_country(country_id, action_id)


func _spawn_control_burst_node() -> bool:
	return _spawn_burst_node_internal(BurstNode.BurstType.CONTROL, Vector2.ZERO, "", "")


func _spawn_spread_at_country(country_id: String) -> void:
	var pos := _centroid_for_country(country_id)
	if pos == Vector2.ZERO:
		return
	_spawn_burst_node_internal(BurstNode.BurstType.SPREAD, pos, country_id, "")


func _spawn_threat_at_country(country_id: String, action_id: String) -> void:
	_prune_active_nodes()
	if _active_nodes.size() >= MAX_NODES:
		if not _expire_oldest_control_node():
			return
	var pos := _centroid_for_country(country_id)
	if pos == Vector2.ZERO:
		return
	_spawn_burst_node_internal(BurstNode.BurstType.THREAT, pos, country_id, action_id)


func _spawn_burst_node_internal(burst_type: BurstNode.BurstType, global_pos: Vector2, country_id: String, action_id: String) -> bool:
	_prune_active_nodes()
	if _active_nodes.size() >= MAX_NODES:
		if burst_type == BurstNode.BurstType.THREAT:
			if not _expire_oldest_control_node():
				return false
		else:
			return false

	var spawn_position: Vector2
	if burst_type == BurstNode.BurstType.CONTROL:
		spawn_position = _pick_spawn_position()
		if spawn_position == Vector2.ZERO:
			return false
	else:
		spawn_position = global_pos
		if spawn_position == Vector2.ZERO:
			return false

	spawn_position += Vector2(randf_range(-60.0, 60.0), randf_range(-60.0, 60.0))

	var instance: BurstNode = BURST_NODE_SCENE.instantiate() as BurstNode
	if instance == null:
		return false
	instance.burst_type = burst_type
	instance.burst_country_id = country_id
	instance.burst_action_id = action_id
	instance.global_position = spawn_position

	var parent := _resolve_burst_parent()
	if not is_instance_valid(parent):
		instance.queue_free()
		return false
	parent.add_child(instance)

	instance.burst_node_clicked.connect(_on_burst_node_clicked.bind(instance))
	instance.burst_node_expired.connect(_on_burst_node_expired.bind(instance))
	_active_nodes.append(instance)
	return true


func spawn_forced_node(burst_type: int, country_id_hint: String = "", threat_action_id: String = "") -> void:
	_prune_active_nodes()
	if _active_nodes.size() >= MAX_NODES:
		if burst_type == BurstNode.BurstType.THREAT:
			if not _expire_oldest_control_node():
				return
		else:
			return

	var bt: BurstNode.BurstType = burst_type as BurstNode.BurstType
	var spawn_position := Vector2.ZERO
	var cid := country_id_hint
	var aid := threat_action_id
	if bt != BurstNode.BurstType.THREAT:
		aid = ""
	if bt == BurstNode.BurstType.THREAT and cid.is_empty():
		cid = _random_seeded_country_id()

	if not cid.is_empty():
		spawn_position = _centroid_for_country(cid)
	elif bt == BurstNode.BurstType.CONTROL:
		spawn_position = Vector2.ZERO
	else:
		spawn_position = _pick_spawn_position()
	if spawn_position == Vector2.ZERO and bt != BurstNode.BurstType.CONTROL:
		spawn_position = _pick_spawn_position()
	if spawn_position == Vector2.ZERO and bt != BurstNode.BurstType.CONTROL:
		return

	_spawn_burst_node_internal(bt, spawn_position, cid, aid)


func _random_seeded_country_id() -> String:
	var pool: Array[String] = []
	for country_id in GameState.COUNTRY_IDS:
		if not GameState.infiltration_map.has(country_id):
			continue
		if GameState.infiltration_map[country_id].is_seeded:
			pool.append(country_id)
	if pool.is_empty():
		return ""
	return pool[randi() % pool.size()]


func _centroid_for_country(country_id: String) -> Vector2:
	var scene := get_tree().current_scene
	if scene == null:
		return Vector2.ZERO
	var country_layer := scene.get_node_or_null("WorldMap/MapRoot/CountryLayer")
	if country_layer == null and scene.name == "WorldMap":
		country_layer = scene.get_node_or_null("MapRoot/CountryLayer")
	if country_layer == null:
		return Vector2.ZERO
	var cn := country_layer.get_node_or_null(country_id)
	if cn != null and cn is CountryNode:
		return (cn as CountryNode).get_centroid()
	return Vector2.ZERO


func _expire_oldest_control_node() -> bool:
	_prune_active_nodes()
	for i in range(_active_nodes.size()):
		var node = _active_nodes[i]
		if not is_instance_valid(node):
			continue
		if node is BurstNode and (node as BurstNode).burst_type == BurstNode.BurstType.CONTROL:
			_active_nodes.remove_at(i)
			node.queue_free()
			return true
	return false


func _pick_spawn_position() -> Vector2:
	var scene := get_tree().current_scene
	if scene == null:
		return Vector2.ZERO

	var country_layer := scene.get_node_or_null("WorldMap/MapRoot/CountryLayer")
	if country_layer == null and scene.name == "WorldMap":
		country_layer = scene.get_node_or_null("MapRoot/CountryLayer")
	if country_layer == null:
		return Vector2.ZERO

	var all_countries: Array = []
	var seeded: Array = []

	for child in country_layer.get_children():
		if not is_instance_valid(child) or not child is CountryNode:
			continue
		var country_node := child as CountryNode
		all_countries.append(country_node)
		if not GameState.infiltration_map.has(country_node.country_id):
			continue
		var cs: GameState.CountryState = GameState.infiltration_map[country_node.country_id]
		if cs.is_seeded:
			seeded.append(country_node)

	var pool: Array[CountryNode] = seeded if not seeded.is_empty() else all_countries
	if pool.is_empty():
		return Vector2.ZERO
	var source: CountryNode = pool[randi() % pool.size()]
	return source.get_centroid()


func _on_burst_node_clicked(_amount: float, _burst_type: int, instance: Node) -> void:
	if not is_instance_valid(instance) or not instance is BurstNode:
		return
	var bn := instance as BurstNode
	_active_nodes.erase(instance)

	match bn.burst_type:
		BurstNode.BurstType.THREAT:
			EventBus.threat_node_countered.emit(bn.burst_country_id, bn.burst_action_id)
			AdversaryEngine.schedule_apply_pending_spike(bn.burst_country_id, bn.burst_action_id)
			EventBus.burst_collected.emit(THREAT_CP_REWARD)
		BurstNode.BurstType.SPREAD:
			EventBus.burst_collected.emit(SPREAD_CP_REWARD)
		_:
			var reward: float = float(randi_range(1, 3) * (1 + get_highest_upgrade_tier()))
			_cp_boost = 0
			_stale_cp_counter = 0
			_last_cp_value = GameState.cp
			EventBus.burst_collected.emit(reward)


func get_highest_upgrade_tier() -> int:
	var highest_tier := 0
	for upgrade_id_v in GameState.upgrades_owned:
		var upgrade_id := str(upgrade_id_v)
		var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
		if upgrade.is_empty():
			continue
		var tier: int = int(upgrade.get("tier", 0))
		if tier > highest_tier:
			highest_tier = tier
	return highest_tier


func _on_burst_node_expired(instance: Node) -> void:
	if is_instance_valid(instance):
		_active_nodes.erase(instance)
		if instance is BurstNode:
			var bn := instance as BurstNode
			EventBus.burst_node_expired.emit(int(bn.burst_type))
			if bn.burst_type == BurstNode.BurstType.THREAT:
				AdversaryEngine.schedule_apply_pending_spike(bn.burst_country_id, bn.burst_action_id)


func _find_world_map_node() -> Node:
	var scene := get_tree().current_scene
	if scene == null:
		return null
	var direct := scene.get_node_or_null("WorldMap")
	if direct != null:
		return direct
	if scene.name == "WorldMap":
		return scene
	return null


func _resolve_burst_parent() -> Node:
	var world_map := _find_world_map_node()
	if world_map != null:
		var map_root := world_map.get_node_or_null("MapRoot")
		if map_root != null:
			return map_root
		return world_map
	var scene := get_tree().current_scene
	if scene != null:
		return scene
	return self
