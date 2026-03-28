extends Node

const MAX_BUBBLES := 6
const BASE_THRESHOLD := 40.0
const BUBBLE_SCENE := preload("res://scenes/map/seed_bubble.tscn")

const COUNTRY_POLYGONS_PATH := "res://data/country_polygons.json"
const VIEWPORT_WIDTH := 1920.0
const VIEWPORT_HEIGHT := 1080.0

var _active_bubbles: Array = []
# each entry: { source_country_id, source_sector_id, target_country_id, node }

var _threshold_source_country_id: String = ""
var _threshold_target_country_id: String = ""

var _country_positions_cache: Dictionary = {}
var _country_positions_ready: bool = false

## Emitted when a bubble is spawned, removed, or pruned (UI can refresh "Ready to seed …" copy).
signal active_seed_bubbles_changed()


func _ready() -> void:
	if not GameState.controlled_pct_changed.is_connected(_on_controlled_pct_changed):
		GameState.controlled_pct_changed.connect(_on_controlled_pct_changed)


func get_spawn_threshold() -> float:
	var active_upgrades: Array[String] = GameState.upgrades_owned
	if active_upgrades.has("A6"):
		return 25.0
	if active_upgrades.has("A2"):
		return 35.0
	if _is_nexus_bonus_threshold_active(_threshold_source_country_id, _threshold_target_country_id):
		return 30.0
	return BASE_THRESHOLD


## Unique target country ids that have an active seed bubble originating from `country_id` (map orb).
func get_seed_targets_for_source(country_id: String) -> Array[String]:
	_prune_inactive_bubbles()
	var out: Array[String] = []
	var seen: Dictionary = {}
	for bubble_v in _active_bubbles:
		var bubble: Dictionary = bubble_v
		if str(bubble.get("source_country_id", "")) != country_id:
			continue
		var t := str(bubble.get("target_country_id", ""))
		if t.is_empty() or seen.has(t):
			continue
		var node: Node = bubble.get("node", null)
		if not is_instance_valid(node):
			continue
		seen[t] = true
		out.append(t)
	return out


func _on_controlled_pct_changed(country_id: String, value: float) -> void:
	_prune_inactive_bubbles()

	_threshold_source_country_id = country_id
	var threshold := get_spawn_threshold()
	if value < threshold:
		return

	# Single controlled_pct per country; sector id unused for bubble identity.
	var sector_id := ""
	var adjacent_country_ids := _get_adjacent_country_ids(country_id)
	for target_country_id in adjacent_country_ids:
		if _is_country_seeded(target_country_id):
			continue
		if _has_active_bubble(country_id, sector_id, target_country_id):
			continue
		if _active_bubbles.size() >= MAX_BUBBLES:
			return
		_threshold_target_country_id = target_country_id
		threshold = get_spawn_threshold()
		if value < threshold:
			continue
		_spawn_bubble(country_id, sector_id, target_country_id)


func _spawn_bubble(source_country_id: String, source_sector_id: String, target_country_id: String) -> void:
	var instance: Node2D = BUBBLE_SCENE.instantiate()
	instance.source_country_id = source_country_id
	instance.source_sector_id = source_sector_id
	instance.target_country_id = target_country_id
	instance.position = _get_spawn_midpoint(source_country_id, target_country_id)
	instance.bubble_clicked.connect(_on_bubble_clicked)
	instance.bubble_expired.connect(_on_bubble_expired)

	var bubble_parent := _resolve_bubble_parent()
	bubble_parent.add_child(instance)

	_active_bubbles.append({
		"source_country_id": source_country_id,
		"source_sector_id": source_sector_id,
		"target_country_id": target_country_id,
		"node": instance,
	})
	active_seed_bubbles_changed.emit()


func _on_bubble_clicked(source_country_id: String, source_sector_id: String, target_country_id: String) -> void:
	_remove_active_bubble(source_country_id, source_sector_id, target_country_id)


func _on_bubble_expired(source_country_id: String, source_sector_id: String, target_country_id: String) -> void:
	_remove_active_bubble(source_country_id, source_sector_id, target_country_id)


func _remove_active_bubble(source_country_id: String, source_sector_id: String, target_country_id: String) -> void:
	for i in range(_active_bubbles.size() - 1, -1, -1):
		var bubble: Dictionary = _active_bubbles[i]
		if bubble.get("source_country_id", "") == source_country_id \
		and bubble.get("source_sector_id", "") == source_sector_id \
		and bubble.get("target_country_id", "") == target_country_id:
			_active_bubbles.remove_at(i)
			active_seed_bubbles_changed.emit()
			return


func _has_active_bubble(source_country_id: String, source_sector_id: String, target_country_id: String) -> bool:
	for bubble_v in _active_bubbles:
		var bubble: Dictionary = bubble_v
		if bubble.get("source_country_id", "") == source_country_id \
		and bubble.get("source_sector_id", "") == source_sector_id \
		and bubble.get("target_country_id", "") == target_country_id:
			var node: Node = bubble.get("node", null)
			if is_instance_valid(node):
				return true
	return false


func _prune_inactive_bubbles() -> void:
	var before := _active_bubbles.size()
	for i in range(_active_bubbles.size() - 1, -1, -1):
		var bubble: Dictionary = _active_bubbles[i]
		var node: Node = bubble.get("node", null)
		if not is_instance_valid(node):
			_active_bubbles.remove_at(i)
	if _active_bubbles.size() != before:
		active_seed_bubbles_changed.emit()


func _get_adjacent_country_ids(country_id: String) -> Array[String]:
	var adjacent: Array[String] = []
	var country: Dictionary = DataManager.get_country(country_id)
	if country.is_empty():
		return adjacent
	var seen: Dictionary = {}
	for conn_v in country.get("connections", []):
		if conn_v is not Dictionary:
			continue
		var conn: Dictionary = conn_v
		var target_id := str(conn.get("country_id", ""))
		if target_id.is_empty():
			continue
		if seen.has(target_id):
			continue
		seen[target_id] = true
		adjacent.append(target_id)
	return adjacent


func _is_country_seeded(country_id: String) -> bool:
	if GameState.has_method("is_seeded"):
		return bool(GameState.is_seeded(country_id))
	if GameState.infiltration_map.has(country_id):
		var state = GameState.infiltration_map[country_id]
		return bool(state.is_seeded)
	return false


func _is_nexus_bonus_threshold_active(source_country_id: String, target_country_id: String) -> bool:
	if source_country_id.is_empty() and target_country_id.is_empty():
		return false
	if not _has_nexus_bonus_active():
		return false

	var source_id := source_country_id.to_lower()
	var target_id := target_country_id.to_lower()
	var source_country: Dictionary = DataManager.get_country(source_country_id)
	var source_name := str(source_country.get("name", "")).to_lower()

	if source_id == "vaultenberg" or source_id == "aethon":
		return true
	if source_name == "vaultenberg" or source_name == "aethon":
		return true
	# Current data IDs for these GDD countries in this repo are "saudi_arabia" and "china".
	if (source_id == "saudi_arabia" or source_id == "china") \
	and (target_id == "saudi_arabia" or target_id == "china"):
		return true
	return false


func _has_nexus_bonus_active() -> bool:
	for synergy_id in GameState.active_synergies:
		var id := str(synergy_id).to_lower()
		if id.contains("nexus"):
			return true
		if id == "far_east_threshold_reduction":
			return true
	return false


func _get_spawn_midpoint(source_country_id: String, target_country_id: String) -> Vector2:
	var source_pos := _get_country_screen_position(source_country_id)
	var target_pos := _get_country_screen_position(target_country_id)
	return source_pos.lerp(target_pos, 0.75)


func _get_country_screen_position(country_id: String) -> Vector2:
	# If WorldMap later exposes a direct position API, prefer it.
	var world_map := _find_world_map_node()
	if world_map != null and world_map.has_method("get_country_screen_position"):
		return world_map.get_country_screen_position(country_id)
	_ensure_country_positions_cache()
	return _country_positions_cache.get(country_id, Vector2(VIEWPORT_WIDTH * 0.5, VIEWPORT_HEIGHT * 0.5))


func _ensure_country_positions_cache() -> void:
	if _country_positions_ready:
		return
	_country_positions_ready = true
	_country_positions_cache.clear()

	var file := FileAccess.open(COUNTRY_POLYGONS_PATH, FileAccess.READ)
	if file == null:
		push_warning("SeedBubbleManager: could not open %s" % COUNTRY_POLYGONS_PATH)
		return
	var parsed: Variant = JSON.parse_string(file.get_as_text())
	if parsed == null or parsed is not Dictionary:
		push_warning("SeedBubbleManager: invalid JSON in %s" % COUNTRY_POLYGONS_PATH)
		return
	var data: Dictionary = parsed
	var meta: Dictionary = data.get("_meta", {})
	var countries: Dictionary = data.get("countries", {})
	if countries.is_empty():
		return

	var viewbox_width := float(meta.get("viewbox_width", 1.0))
	var viewbox_height := float(meta.get("viewbox_height", 1.0))
	if viewbox_width <= 0.0 or viewbox_height <= 0.0:
		return
	var scale_x := VIEWPORT_WIDTH / viewbox_width
	var scale_y := VIEWPORT_HEIGHT / viewbox_height

	for country_id in countries.keys():
		var country_entry_v: Variant = countries[country_id]
		if country_entry_v is not Dictionary:
			continue
		var country_entry: Dictionary = country_entry_v
		var points: Array = country_entry.get("points", [])
		if points.is_empty():
			continue
		var centroid := Vector2.ZERO
		var count := 0
		for point_v in points:
			if point_v is not Array:
				continue
			var point: Array = point_v
			if point.size() < 2:
				continue
			centroid += Vector2(float(point[0]) * scale_x, float(point[1]) * scale_y)
			count += 1
		if count > 0:
			_country_positions_cache[str(country_id)] = centroid / float(count)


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


func _resolve_bubble_parent() -> Node:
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
