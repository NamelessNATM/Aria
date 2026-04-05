extends RefCounted
## Stream A + Stream B passive CP integration (GDD §2.2 / §5.10). Mutates GameState CP fields.

static func _calculate_stream_b_rate() -> float:
	var total: float = 0.0
	var seeded_count: int = 0
	var capped_count: int = 0
	for country_id in GameState.infiltration_map:
		var state: Dictionary = GameState.infiltration_map.get(country_id, {})
		if not state.get("is_seeded", false):
			continue
		seeded_count += 1
		var spread_pct: float = state.get("spread_pct", 0.0)
		if spread_pct >= 100.0:
			capped_count += 1
		var country_cp_multiplier: float = float(
			DataManager.get_country(String(country_id)).get("country_cp_multiplier", 1.0)
		)
		total += (spread_pct / 100.0) * country_cp_multiplier
	if seeded_count > 0 and capped_count == seeded_count:
		return 0.0
	return total


static func refresh_cp_per_sec() -> void:
	# Stream B (infiltration) is the sole passive CP source.
	GameState.stream_b_rate = _calculate_stream_b_rate()
	GameState.cp_per_sec = GameState.stream_b_rate


static func _step_cp_accumulator(scaled_delta: float) -> void:
	# cp_per_sec used as integrand — Stream A + Stream B combined (see refresh_cp_per_sec).
	GameState.cp_accumulator += GameState.cp_per_sec * scaled_delta


static func _flush_cp_accumulator_to_balance() -> int:
	var delta_cp: int = 0
	while GameState.cp_accumulator >= 1.0:
		var whole: int = int(GameState.cp_accumulator)
		GameState.cp += whole
		delta_cp += whole
		GameState.cp_accumulator = fmod(GameState.cp_accumulator, 1.0)
	return delta_cp


static func tick_passive_cp(scaled_delta: float) -> int:
	refresh_cp_per_sec()
	_step_cp_accumulator(scaled_delta)
	return _flush_cp_accumulator_to_balance()
