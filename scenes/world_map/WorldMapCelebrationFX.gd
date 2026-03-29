extends RefCounted
class_name WorldMapCelebrationFX
## GDD §2.8 celebration particles; centroid from DataManager only (do not touch InfiltrationDotLatticeLayout).

const VIEWBOX_SIZE := Vector2(2000.0, 857.0)
const PARTICLE_COUNT := 18
const PARTICLE_DURATION := 0.8
const FADE_LAST_SEC := 0.3
const PARTICLE_COLOUR := Color(1.0, 1.0, 1.0, 0.85)
const PARTICLE_HALF_SIZE_PX := 1.5 ## 3×3 px total

## Spawn 0–8 px from centroid; travel 40–80 px (screen space), converted to data space.
static func build_particle_states(
	centroid_data: Vector2, canvas_size: Vector2, country_id: String
) -> Array:
	var out: Array = []
	if canvas_size.x < 1.0 or canvas_size.y < 1.0:
		return out
	var sx: float = VIEWBOX_SIZE.x / canvas_size.x
	var sy: float = VIEWBOX_SIZE.y / canvas_size.y
	var rng := RandomNumberGenerator.new()
	rng.seed = hash(country_id) ^ 0x5F3759DF
	for _idx: int in PARTICLE_COUNT:
		var ang: float = rng.randf() * TAU
		var spawn_off_px: float = rng.randf_range(0.0, 8.0)
		var start: Vector2 = centroid_data + Vector2(cos(ang), sin(ang)) * spawn_off_px * sx
		var travel_px: float = rng.randf_range(40.0, 80.0)
		var dir_ang: float = rng.randf() * TAU
		var dir: Vector2 = Vector2(cos(dir_ang), sin(dir_ang))
		var dist_data: float = travel_px * sx
		out.append({
			"age": 0.0,
			"start_data": start,
			"dir_data": dir,
			"dist_data": dist_data,
		})
	return out


static func step_particles(particles: Array, delta: float) -> bool:
	var changed := false
	for p_variant: Variant in particles:
		if typeof(p_variant) != TYPE_DICTIONARY:
			continue
		var p: Dictionary = p_variant
		var age: float = float(p.get("age", 0.0)) + delta
		p["age"] = age
		changed = true
	return changed


static func particle_alpha(age: float) -> float:
	if age >= PARTICLE_DURATION:
		return 0.0
	if age <= PARTICLE_DURATION - FADE_LAST_SEC:
		return PARTICLE_COLOUR.a
	var u: float = (age - (PARTICLE_DURATION - FADE_LAST_SEC)) / FADE_LAST_SEC
	return PARTICLE_COLOUR.a * (1.0 - clampf(u, 0.0, 1.0))


static func particle_position_data(particle: Dictionary) -> Vector2:
	var age: float = clampf(float(particle.get("age", 0.0)), 0.0, PARTICLE_DURATION)
	var t: float = age / PARTICLE_DURATION
	var start: Vector2 = particle.get("start_data", Vector2.ZERO) as Vector2
	var dir: Vector2 = particle.get("dir_data", Vector2.RIGHT) as Vector2
	var dist: float = float(particle.get("dist_data", 0.0))
	return start + dir * (dist * t)


## Vertex average in data space — duplicate of lattice layout math (§2.2 file must not change).
static func polygon_centroid_data_space(country_id: String) -> Vector2:
	var poly: Dictionary = DataManager.get_country_polygon(country_id)
	if poly.is_empty():
		return Vector2.ZERO
	var pts_raw: Variant = poly.get("points", [])
	if typeof(pts_raw) != TYPE_ARRAY:
		return Vector2.ZERO
	var sum := Vector2.ZERO
	var n: int = 0
	for v: Variant in pts_raw as Array:
		if typeof(v) != TYPE_ARRAY:
			continue
		var arr: Array = v as Array
		if arr.size() < 2:
			continue
		var x: Variant = arr[0]
		var y: Variant = arr[1]
		if typeof(x) != TYPE_FLOAT and typeof(x) != TYPE_INT:
			continue
		if typeof(y) != TYPE_FLOAT and typeof(y) != TYPE_INT:
			continue
		sum += Vector2(float(x), float(y))
		n += 1
	if n < 1:
		return Vector2.ZERO
	return sum / float(n)
