extends RefCounted
class_name WorldMapAmbientPulseLane
## Ambient backbone pulse travel; wall-clock delta only.

const AMBIENT_TRAVEL_SEC := 3.0
const PULSES_PER_EDGE := 2

var pulses: Array = []


func initialise_from_backbone(edges: Array) -> void:
	pulses.clear()
	for edge_variant in edges:
		if typeof(edge_variant) != TYPE_DICTIONARY:
			continue
		var edge: Dictionary = edge_variant
		var a := str(edge.get("a", ""))
		var b := str(edge.get("b", ""))
		if a.is_empty() or b.is_empty():
			continue
		var pa: Array = DataManager.get_country_anchor(a)
		var pb: Array = DataManager.get_country_anchor(b)
		if pa.size() < 2 or pb.size() < 2:
			continue
		var from_data := Vector2(float(pa[0]), float(pa[1]))
		var to_data := Vector2(float(pb[0]), float(pb[1]))
		for i in range(PULSES_PER_EDGE):
			pulses.append({
				"from_data": from_data,
				"to_data": to_data,
				"travel_t": float(i) / float(PULSES_PER_EDGE),
			})


func advance(delta: float) -> bool:
	if pulses.is_empty():
		return false
	for i in range(pulses.size()):
		var p: Dictionary = pulses[i]
		p["travel_t"] = fmod(float(p.get("travel_t", 0.0)) + delta / AMBIENT_TRAVEL_SEC, 1.0)
	return true
