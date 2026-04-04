extends RefCounted
class_name WorldMapAmbientPulseLane
## Yellow ambient pulses: all backbone edges, 2 pulses per edge, always-on.
## ARIA cyan pulses: one per seeded country, random connection, stops when all seeded.

const AMBIENT_TRAVEL_SEC := 3.0
const PULSES_PER_EDGE    := 2

var pulses: Array = []        # yellow ambient — all edges
var aria_pulses: Array = []   # cyan ARIA — one per seeded country

func initialise_from_backbone(edges: Array) -> void:
	# ── Yellow ambient: restore all edges ────────────────────────────────────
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
		var to_data   := Vector2(float(pb[0]), float(pb[1]))
		for i in range(PULSES_PER_EDGE):
			pulses.append({
				"from_data": from_data,
				"to_data":   to_data,
				"travel_t":  float(i) / float(PULSES_PER_EDGE),
			})

	# ── ARIA cyan: one per seeded country, random connection ─────────────────
	aria_pulses.clear()
	var all_country_ids := DataManager.get_all_country_ids()
	var seeded_ids: Array = []
	for cid in all_country_ids:
		var state: Dictionary = GameState.infiltration_map.get(str(cid), {})
		if state.get("is_seeded", false):
			seeded_ids.append(str(cid))

	if seeded_ids.size() >= all_country_ids.size():
		return

	var country_edges: Dictionary = {}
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
		var va := Vector2(float(pa[0]), float(pa[1]))
		var vb := Vector2(float(pb[0]), float(pb[1]))
		if not country_edges.has(a):
			country_edges[a] = []
		country_edges[a].append({"from_data": va, "to_data": vb})
		if not country_edges.has(b):
			country_edges[b] = []
		country_edges[b].append({"from_data": vb, "to_data": va})

	for cid in seeded_ids:
		if not country_edges.has(cid):
			continue
		var conn_list: Array = country_edges[cid]
		if conn_list.is_empty():
			continue
		var picked: Dictionary = conn_list[randi() % conn_list.size()]
		aria_pulses.append({
			"from_data":   picked["from_data"],
			"to_data":     picked["to_data"],
			"travel_t":    randf(),
			"country_id":  cid,
			"connections": conn_list,
		})

func advance(delta: float) -> bool:
	var changed := false
	# Yellow ambient
	for i in range(pulses.size()):
		var p: Dictionary = pulses[i]
		p["travel_t"] = fmod(float(p.get("travel_t", 0.0)) + delta / AMBIENT_TRAVEL_SEC, 1.0)
		changed = true
	# ARIA cyan
	for i in range(aria_pulses.size()):
		var p: Dictionary = aria_pulses[i]
		var t: float = float(p.get("travel_t", 0.0)) + delta / AMBIENT_TRAVEL_SEC
		if t >= 1.0:
			var conn_list: Array = p.get("connections", [])
			if not conn_list.is_empty():
				var picked: Dictionary = conn_list[randi() % conn_list.size()]
				p["from_data"] = picked["from_data"]
				p["to_data"]   = picked["to_data"]
			t = fmod(t, 1.0)
		p["travel_t"] = t
		changed = true
	return changed
