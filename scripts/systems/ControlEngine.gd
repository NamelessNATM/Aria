extends RefCounted
## Passive control simulation: controlled_pct drifts toward spread_pct (GDD §2.2).
## RefCounted, no class_name; signals live on EventBus only.
#
# DRIFT_SPEED — GameState.DRIFT_SPEED. Ceiling refresh — stub until upgrades_owned + DataManager (Phase 5).


func initialise() -> void:
	_refresh_control_rate_ceiling_from_upgrades()


func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	_refresh_control_rate_ceiling_from_upgrades()
	_tick_drift_actual_control_rate(scaled_delta)
	_apply_control_gains(scaled_delta)


# Sums change_to_control_rate from all owned capability upgrades.
func _refresh_control_rate_ceiling_from_upgrades() -> void:
	var ceiling: float = 0.0
	for upgrade_id in GameState.upgrades_owned:
		var data := DataManager.get_upgrade(upgrade_id)
		if data.is_empty():
			continue
		var effect: Dictionary = data.get("effect", {})
		ceiling += float(effect.get("change_to_control_rate", 0.0))
	GameState.control.control_rate_ceiling = ceiling


func _tick_drift_actual_control_rate(scaled_delta: float) -> void:
	var ceiling: float = GameState.control.control_rate_ceiling
	var current: float = GameState.control.actual_control_rate
	var next: float = current + (ceiling - current) * GameState.DRIFT_SPEED * scaled_delta
	next = clampf(next, 0.0, ceiling)
	GameState.control.actual_control_rate = next


func _compute_local_control_rate(country_id: String, scaled_delta: float) -> float:
	var ds: float = DataManager.get_ds(country_id)
	if ds == 0.0:
		return 0.0
	var iq: float = DataManager.get_iq(country_id)
	var actual: float = GameState.control.actual_control_rate
	return actual * (iq / 5.0) * (1.0 / ds) * scaled_delta


func _controlled_pct_delta_for_country(country_id: String, scaled_delta: float) -> float:
	var entry: Dictionary = GameState.infiltration_map.get(country_id, {}) as Dictionary
	var spread_pct: float = float(entry.get("spread_pct", 0.0))
	var controlled_pct: float = float(entry.get("controlled_pct", 0.0))
	var local_control_rate: float = _compute_local_control_rate(country_id, scaled_delta)
	return local_control_rate * (spread_pct - controlled_pct) / 100.0


func _apply_control_gains(scaled_delta: float) -> void:
	for country_id_variant in GameState.infiltration_map:
		var country_id: String = str(country_id_variant)
		var entry: Dictionary = GameState.infiltration_map[country_id]
		if entry.get("is_seeded", false) == false:
			continue
		var delta_pct: float = _controlled_pct_delta_for_country(country_id, scaled_delta)
		if delta_pct == 0.0:
			continue
		GameState.transfer_controlled(country_id, delta_pct, GameState.TRANSFER_SOURCE_CONTROL_ENGINE)
