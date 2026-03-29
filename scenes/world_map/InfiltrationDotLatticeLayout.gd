extends RefCounted
class_name InfiltrationDotLatticeLayout
## Stateless geometry: rejection-sampled dot pools per country in data (viewbox) space.

const MIN_DOT_RADIUS: float = 2.5
const MAX_REJECTION_SAMPLES: int = 10


static func build_country_pools(country_ids: Array) -> Dictionary:
	var result: Dictionary = {}
	for cid_raw: Variant in country_ids:
		var country_id: String = str(cid_raw)
		var poly_dict: Dictionary = DataManager.get_country_polygon(country_id)
		if poly_dict.is_empty():
			continue
		var pts_raw: Variant = poly_dict.get("points", [])
		if typeof(pts_raw) != TYPE_ARRAY:
			continue
		var points: PackedVector2Array = PackedVector2Array()
		for v: Variant in pts_raw as Array:
			if typeof(v) != TYPE_ARRAY:
				continue
			var arr: Array = v
			if arr.size() < 2:
				continue
			var x: Variant = arr[0]
			var y: Variant = arr[1]
			if typeof(x) != TYPE_FLOAT and typeof(x) != TYPE_INT:
				continue
			if typeof(y) != TYPE_FLOAT and typeof(y) != TYPE_INT:
				continue
			points.append(Vector2(float(x), float(y)))
		if points.size() < 3:
			continue
		var centroid: Vector2 = _polygon_centroid(points)
		var area: float = _polygon_area(points)
		var dot_radius: float = MIN_DOT_RADIUS
		var pool_size: int = maxi(roundi(area / (PI * dot_radius * dot_radius)), 1)
		var rng := RandomNumberGenerator.new()
		rng.seed = country_id.hash()
		var pool: PackedVector2Array = _sample_points_in_polygon(points, rng, pool_size)
		var order: Array[Vector2] = []
		for i: int in range(pool.size()):
			order.append(pool[i])
		order.sort_custom(func(a: Vector2, b: Vector2) -> bool:
			return a.distance_squared_to(centroid) < b.distance_squared_to(centroid)
		)
		var sorted_pool: PackedVector2Array = PackedVector2Array()
		for pt: Vector2 in order:
			sorted_pool.append(pt)
		result[country_id] = {
			"pool": sorted_pool,
			"radius": dot_radius
		}
	return result


static func _polygon_centroid(points: PackedVector2Array) -> Vector2:
	var sum := Vector2.ZERO
	var n: int = points.size()
	for i: int in range(n):
		sum += points[i]
	return sum / float(n)


static func _polygon_area(points: PackedVector2Array) -> float:
	var sum: float = 0.0
	var n: int = points.size()
	for i: int in range(n):
		var next: int = (i + 1) % n
		sum += points[i].x * points[next].y - points[next].x * points[i].y
	return absf(sum) / 2.0


static func _point_in_polygon(p: Vector2, poly: PackedVector2Array) -> bool:
	var n: int = poly.size()
	var inside: bool = false
	var j: int = n - 1
	for i: int in range(n):
		var pi: Vector2 = poly[i]
		var pj: Vector2 = poly[j]
		if (pi.y > p.y) != (pj.y > p.y):
			var dy: float = pj.y - pi.y
			if absf(dy) > 1e-9:
				var x_int: float = (pj.x - pi.x) * (p.y - pi.y) / dy + pi.x
				if p.x < x_int:
					inside = not inside
		j = i
	return inside


static func _sample_points_in_polygon(
		poly: PackedVector2Array,
		rng: RandomNumberGenerator,
		count: int
	) -> PackedVector2Array:
	var n: int = poly.size()
	var out: PackedVector2Array = PackedVector2Array()
	if n < 3:
		return out
	var min_x: float = poly[0].x
	var max_x: float = poly[0].x
	var min_y: float = poly[0].y
	var max_y: float = poly[0].y
	for i: int in range(1, n):
		var q: Vector2 = poly[i]
		min_x = minf(min_x, q.x)
		max_x = maxf(max_x, q.x)
		min_y = minf(min_y, q.y)
		max_y = maxf(max_y, q.y)
	var wx: float = max_x - min_x
	var wy: float = max_y - min_y
	if wx <= 0.0 or wy <= 0.0:
		return out
	for _dot: int in range(count):
		for _attempt: int in range(MAX_REJECTION_SAMPLES):
			var cand: Vector2 = Vector2(
					min_x + rng.randf() * wx,
					min_y + rng.randf() * wy)
			if _point_in_polygon(cand, poly):
				out.append(cand)
				break
	return out
