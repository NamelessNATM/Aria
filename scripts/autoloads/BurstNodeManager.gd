extends Node

const MIN_INTERVAL := 5.0
const MAX_INTERVAL := 15.0
const MAX_NODES := 4
const BURST_NODE_SCENE := preload("res://scenes/map/burst_node.tscn")

var _active_nodes: Array = []
var _spawn_timer: Timer


func _ready() -> void:
	_spawn_timer = Timer.new()
	_spawn_timer.one_shot = true
	if not _spawn_timer.timeout.is_connected(_on_spawn_timer_timeout):
		_spawn_timer.timeout.connect(_on_spawn_timer_timeout)
	add_child(_spawn_timer)
	_schedule_next_spawn()


func _schedule_next_spawn() -> void:
	var total_infiltration := 0.0
	var sector_count := 0

	for country_id in GameState.infiltration_map.keys():
		var country_state = GameState.infiltration_map[country_id]
		var infiltration: Dictionary = country_state.infiltration
		for value_v in infiltration.values():
			total_infiltration += float(value_v)
			sector_count += 1

	var max_possible_sum := float(sector_count) * 100.0
	var total_infiltration_ratio := 0.0
	if max_possible_sum > 0.0:
		total_infiltration_ratio = clampf(total_infiltration / max_possible_sum, 0.0, 1.0)

	var base_interval := randf_range(8.0, 15.0)
	var interval := clampf(
		base_interval * (1.0 - total_infiltration_ratio * 0.4),
		MIN_INTERVAL,
		MAX_INTERVAL
	)
	_spawn_timer.wait_time = interval
	_spawn_timer.start()


func _prune_active_nodes() -> void:
	for i in range(_active_nodes.size() - 1, -1, -1):
		var node = _active_nodes[i]
		if not is_instance_valid(node):
			_active_nodes.remove_at(i)


func _on_spawn_timer_timeout() -> void:
	_prune_active_nodes()

	if _active_nodes.size() >= MAX_NODES:
		_schedule_next_spawn()
		return

	if not _spawn_burst_node():
		return
	_schedule_next_spawn()


func _spawn_burst_node() -> bool:
	var chosen_type := randi() % 5
	var spawn_position := _pick_spawn_position()
	if spawn_position == Vector2.ZERO:
		_schedule_next_spawn()
		return false
	var instance: Node2D = BURST_NODE_SCENE.instantiate()
	instance.burst_type = chosen_type
	instance.global_position = spawn_position

	var parent := _resolve_burst_parent()
	if not is_instance_valid(parent):
		instance.queue_free()
		_schedule_next_spawn()
		return false
	parent.add_child(instance)

	instance.burst_node_clicked.connect(_on_burst_node_clicked.bind(instance))
	instance.burst_node_expired.connect(_on_burst_node_expired.bind(instance))
	_active_nodes.append(instance)
	return true


func spawn_forced_node(burst_type: int, sector_hint: String = "") -> void:
	_prune_active_nodes()
	if _active_nodes.size() >= MAX_NODES:
		return

	var spawn_position := Vector2.ZERO

	if sector_hint != "":
		var scene := get_tree().current_scene
		if scene != null:
			var country_layer := scene.get_node_or_null("WorldMap/MapRoot/CountryLayer")
			if country_layer == null and scene.name == "WorldMap":
				country_layer = scene.get_node_or_null("MapRoot/CountryLayer")
			if country_layer != null:
				var candidates: Array = []
				for child in country_layer.get_children():
					if not is_instance_valid(child):
						continue
					if not child is CountryNode:
						continue
					var cn := child as CountryNode
					if not GameState.infiltration_map.has(cn.country_id):
						continue
					var country_state = GameState.infiltration_map[cn.country_id]
					var infiltration: Dictionary = country_state.infiltration
					if infiltration.has(sector_hint) and float(infiltration[sector_hint]) > 0.0:
						candidates.append(cn)
				if not candidates.is_empty():
					var picked := candidates[randi() % candidates.size()] as CountryNode
					spawn_position = picked.get_centroid() + Vector2(
						randf_range(-60.0, 60.0),
						randf_range(-60.0, 60.0)
					)

	if spawn_position == Vector2.ZERO:
		spawn_position = _pick_spawn_position()
	if spawn_position == Vector2.ZERO:
		return

	var instance: Node2D = BURST_NODE_SCENE.instantiate()
	instance.burst_type = burst_type
	instance.global_position = spawn_position

	var parent := _resolve_burst_parent()
	if not is_instance_valid(parent):
		instance.queue_free()
		return

	parent.add_child(instance)
	instance.burst_node_clicked.connect(_on_burst_node_clicked.bind(instance))
	instance.burst_node_expired.connect(_on_burst_node_expired.bind(instance))
	_active_nodes.append(instance)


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
	var infiltrated_countries: Array = []

	for child in country_layer.get_children():
		if not is_instance_valid(child) or child is not CountryNode:
			continue
		var country_node := child as CountryNode
		all_countries.append(country_node)

		if not GameState.infiltration_map.has(country_node.country_id):
			continue
		var country_state = GameState.infiltration_map[country_node.country_id]
		var infiltration: Dictionary = country_state.infiltration
		for value_v in infiltration.values():
			if float(value_v) > 0.0:
				infiltrated_countries.append(country_node)
				break

	var source: CountryNode = null
	if not infiltrated_countries.is_empty():
		source = infiltrated_countries[randi() % infiltrated_countries.size()]
	elif not all_countries.is_empty():
		source = all_countries[randi() % all_countries.size()]

	if source == null or not is_instance_valid(source):
		return Vector2.ZERO
	var spawn_position := source.get_centroid() + Vector2(
		randf_range(-60.0, 60.0),
		randf_range(-60.0, 60.0)
	)
	return spawn_position


func _on_burst_node_clicked(amount: float, burst_type: int, instance: Node) -> void:
	if is_instance_valid(instance):
		_active_nodes.erase(instance)
	# CP reward is emitted by BurstNode through EventBus.burst_collected.


func _on_burst_node_expired(instance: Node) -> void:
	if is_instance_valid(instance):
		_active_nodes.erase(instance)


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
