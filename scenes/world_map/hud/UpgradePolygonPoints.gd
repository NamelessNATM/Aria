extends RefCounted
class_name UpgradePolygonPoints

## Pure geometry helper — generates polygon points for upgrade node shapes.
## No state, no signals, no GameState reads.

# Returns a PackedVector2Array for a regular polygon centred at `center`.
# sides=5 → pentagon (Spread), sides=8 → octagon (Detection), sides=6 → hexagon (Capability)
# rotation_offset_deg rotates the whole polygon (e.g. -90 to point pentagon upward)
static func regular_polygon(
	center: Vector2,
	radius: float,
	sides: int,
	rotation_offset_deg: float = 0.0
) -> PackedVector2Array:
	var pts := PackedVector2Array()
	var step: float = TAU / float(sides)
	var offset_rad: float = deg_to_rad(rotation_offset_deg)
	for i in sides:
		var angle: float = step * i + offset_rad
		pts.append(center + Vector2(cos(angle), sin(angle)) * radius)
	return pts

# Convenience wrappers per tree
static func pentagon(center: Vector2, radius: float) -> PackedVector2Array:
	return regular_polygon(center, radius, 5, -90.0)

static func octagon(center: Vector2, radius: float) -> PackedVector2Array:
	return regular_polygon(center, radius, 8, -22.5)

static func hexagon(center: Vector2, radius: float) -> PackedVector2Array:
	return regular_polygon(center, radius, 6, -90.0)

# Returns the correct polygon for a given tree string
static func for_tree(tree: String, center: Vector2, radius: float) -> PackedVector2Array:
	match tree:
		"spread":    return pentagon(center, radius)
		"detection": return octagon(center, radius)
		"capability": return hexagon(center, radius)
		_:            return hexagon(center, radius)
