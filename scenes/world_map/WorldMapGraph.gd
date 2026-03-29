extends RefCounted
class_name WorldMapGraph
## Deduped undirected backbone edges from DataManager (mirrored adjacency → one segment each).


static func build_deduped_country_pairs() -> Array:
	var seen: Dictionary = {}
	var out: Array = []
	for country_id: String in DataManager.get_all_country_ids():
		var conns: Array = DataManager.get_country_connections(country_id)
		for conn_variant in conns:
			if typeof(conn_variant) != TYPE_DICTIONARY:
				continue
			var conn: Dictionary = conn_variant
			var dest_id := str(conn.get("country_id", ""))
			if dest_id.is_empty():
				continue
			var a: String = country_id
			var b: String = dest_id
			if a > b:
				var tmp := a
				a = b
				b = tmp
			var key := "%s|%s" % [a, b]
			if seen.has(key):
				continue
			seen[key] = true
			out.append({"a": a, "b": b})
	return out
