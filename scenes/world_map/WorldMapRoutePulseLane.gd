extends RefCounted
class_name WorldMapRoutePulseLane
## Route pulse travel/fade (WBS §2.1); wall-clock delta only.

const ROUTE_PULSE_TRAVEL_SEC := 0.5
const ROUTE_PULSE_FADE_SEC := 0.28

var pulses: Array = []


func spawn_between_anchors(source_id: String, dest_id: String) -> void:
	var fa: Array = DataManager.get_country_anchor(source_id)
	var ta: Array = DataManager.get_country_anchor(dest_id)
	if fa.size() < 2 or ta.size() < 2:
		return
	pulses.append({
		"from_data": Vector2(float(fa[0]), float(fa[1])),
		"to_data": Vector2(float(ta[0]), float(ta[1])),
		"travel_t": 0.0,
		"phase": 0,
		"fade_t": 0.0,
	})


func advance(delta: float) -> bool:
	var changed := false
	var i := 0
	while i < pulses.size():
		var p: Dictionary = pulses[i]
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
				pulses.remove_at(i)
				changed = true
				continue
			p["fade_t"] = nf
			changed = true
		i += 1
	return changed
