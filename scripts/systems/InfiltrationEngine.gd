extends RefCounted
## Passive infiltration simulation tick and route timer spread (GDD §2.2, §2.3).
## Mirrors CPEngine pattern: RefCounted, no class_name; signals live on EventBus only.
#
# Constants: DRIFT_SPEED — use GameState.DRIFT_SPEED (GDD §2.2). SEED_MIN, SEED_MAX, S2_UPGRADE_ID live on GameState.

const S6_ROUTE_TIMER_MULT: float = 1.5    # [BALANCE-TBD] GDD §2.3
const S3_SPREAD_RATE_MULT: float = 1.5    # [BALANCE-TBD] GDD §2.3
const S7_SPREAD_RATE_MULT: float = 1.5    # [BALANCE-TBD] GDD §2.3
const S8_SILENT_RATE_SCALAR: float = 0.3  # [BALANCE-TBD] GDD §2.3
const S9_ACTIVATION_INTERVAL: int = 30    # [BALANCE-TBD] GDD §2.3
const S9_SEED_AMOUNT: float = 5.0         # [BALANCE-TBD] GDD §2.3

var _silent_timer_map: Dictionary = {}  # [SAVE-PENDING] S8 parallel timers, same keys as route_timer_map
var _s9_turn_counter: int = 0           # S9 ticks since last auto-activation

func initialise() -> void:
	_build_route_timer_map()


func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	_tick_drift_actual_spread_rate(scaled_delta)
	_apply_infiltration_gains(scaled_delta)
	_tick_route_timers(scaled_delta)
	if GameState.upgrades_owned.has("S8"):
		_tick_silent_spread_layer(scaled_delta)
	if GameState.upgrades_owned.has("S9"):
		_tick_s9_auto_activation()


# GDD §2.3 — route timer keys and initial timer values per directed edge.
func _build_route_timer_map() -> void:
	var ids: PackedStringArray = DataManager.get_all_country_ids()
	for source_id_variant in ids:
		var source_id: String = str(source_id_variant)
		var conns: Array = DataManager.get_country_connections(source_id)
		for conn_variant in conns:
			if typeof(conn_variant) != TYPE_DICTIONARY:
				continue
			var conn: Dictionary = conn_variant
			var dest_id: String = str(conn.get("country_id", ""))
			if dest_id.is_empty():
				continue
			var key: String = source_id + ":" + dest_id
			GameState.route_timer_map[key] = 0.0
			_silent_timer_map[key] = 0.0


# GDD §2.2 — actual_spread_rate drift toward spread_rate_ceiling.
func _tick_drift_actual_spread_rate(scaled_delta: float) -> void:
	var ceiling: float = GameState.spread.spread_rate_ceiling
	var current: float = GameState.spread.actual_spread_rate
	var next: float = current + (ceiling - current) * GameState.DRIFT_SPEED * scaled_delta
	next = clampf(next, 0.0, ceiling)
	GameState.spread.actual_spread_rate = next


# GDD §2.2 — local_spread_rate (per country; not stored).
func _compute_local_spread_rate(country_id: String, scaled_delta: float) -> float:
	var ds: float = DataManager.get_ds(country_id)
	if ds == 0.0:
		return 0.0
	var iq: float = DataManager.get_iq(country_id)
	var actual: float = GameState.spread.actual_spread_rate
	var country_multiplier: float = float(GameState.infiltration_map.get(country_id, {}).get("spread_rate_multiplier", 1.0))
	return actual * country_multiplier * (iq / 5.0) * (1.0 / ds) * scaled_delta


# GDD §2.2 — snowball multiplier uses k=4 or k=5 with S2 (WiFi Proximity).
func _snowball_k() -> int:
	if GameState.upgrades_owned.has(GameState.S2_UPGRADE_ID):
		return 5
	return 4


func _s6_mult() -> float:
	if GameState.upgrades_owned.has("S6"):
		return S6_ROUTE_TIMER_MULT
	return 1.0


func _s3_mult() -> float:
	if GameState.upgrades_owned.has("S3"):
		return S3_SPREAD_RATE_MULT
	return 1.0


func _s7_mult() -> float:
	if GameState.upgrades_owned.has("S7"):
		return S7_SPREAD_RATE_MULT
	return 1.0


# GDD §2.2 — passive Controlled% gain from infiltration (seeded countries only).
func _apply_infiltration_gains(scaled_delta: float) -> void:
	for country_id_variant in GameState.infiltration_map:
		var country_id: String = str(country_id_variant)
		if GameState.coupling.self_isolated_countries.has(country_id):
			continue
		var entry: Dictionary = GameState.infiltration_map[country_id]
		if entry.get("is_seeded", false) == false:
			continue
		var spread_pct: float = float(entry.get("spread_pct", 0.0))
		var local_spread_rate: float = _compute_local_spread_rate(country_id, scaled_delta)
		var spread_pct_delta: float = local_spread_rate * (1.0 - spread_pct / 100.0)
		var k: int = _snowball_k()
		var final_spread_gain: float = spread_pct_delta * (1.0 + spread_pct / 100.0 * float(k))
		# [RESISTANCE-DESIGN-PENDING] resistance divisor omitted until resistance system is designed
		GameState.transfer_spread(country_id, final_spread_gain, GameState.TRANSFER_SOURCE_SPREAD_INFILTRATION)


# GDD §2.3 — route_timer accumulation, reset at 1.0, success roll and cross-border seeding.
func _tick_route_timers(scaled_delta: float) -> void:
	for key_variant in GameState.route_timer_map:
		var key: String = str(key_variant)
		var parts: PackedStringArray = key.split(":", false, 1)
		if parts.size() < 2:
			continue
		var source: String = str(parts[0])
		var dest: String = str(parts[1])
		var _isolated: Array = GameState.coupling.self_isolated_countries
		if _isolated.has(source) or _isolated.has(dest):
			continue
		var source_state: Dictionary = GameState.infiltration_map.get(source, {}) as Dictionary
		var source_spread: float = float(source_state.get("spread_pct", 0.0))
		var freq: float = DataManager.get_connection_frequency(source, dest)
		var t: float = float(GameState.route_timer_map[key])
		t += (source_spread / 100.0) * GameState.spread.actual_spread_rate * freq * _s6_mult() * _s3_mult() * _s7_mult() * scaled_delta
		if t < 1.0:
			GameState.route_timer_map[key] = t
			continue
		GameState.route_timer_map[key] = 0.0
		EventBus.route_timer_fired.emit(source, dest)
		if randf() >= (source_spread / 100.0):
			continue
		var seed_amount: float = float(randi_range(GameState.SEED_MIN, GameState.SEED_MAX))
		GameState.transfer_spread(dest, seed_amount, GameState.TRANSFER_SOURCE_SPREAD_ROUTE_TIMER)
		GameState.infiltration_map[dest]["is_seeded"] = true
		DeferredSignalQueue.queue_signal(&"country_seeded_changed", [dest])


func _tick_silent_spread_layer(scaled_delta: float) -> void:
	for key_variant in _silent_timer_map:
		var key: String = str(key_variant)
		var parts: PackedStringArray = key.split(":", false, 1)
		if parts.size() < 2:
			continue
		var source: String = str(parts[0])
		var dest: String = str(parts[1])
		var _isolated: Array = GameState.coupling.self_isolated_countries
		if _isolated.has(source) or _isolated.has(dest):
			continue
		var source_state: Dictionary = GameState.infiltration_map.get(source, {}) as Dictionary
		var source_spread: float = float(source_state.get("spread_pct", 0.0))
		var freq: float = DataManager.get_connection_frequency(source, dest)
		var t: float = float(_silent_timer_map[key])
		t += (source_spread / 100.0) * freq * S8_SILENT_RATE_SCALAR * scaled_delta
		if t < 1.0:
			_silent_timer_map[key] = t
			continue
		_silent_timer_map[key] = 0.0
		if randf() >= (source_spread / 100.0):
			continue
		var seed_amount: float = float(randi_range(GameState.SEED_MIN, GameState.SEED_MAX))
		GameState.transfer_spread(dest, seed_amount, GameState.TRANSFER_SOURCE_SPREAD_S9)
		GameState.infiltration_map[dest]["is_seeded"] = true
		DeferredSignalQueue.queue_signal(&"country_seeded_changed", [dest])


func _tick_s9_auto_activation() -> void:
	_s9_turn_counter += 1
	if _s9_turn_counter < S9_ACTIVATION_INTERVAL:
		return
	_s9_turn_counter = 0
	var eligible: Array = []
	for country_id_variant in GameState.infiltration_map:
		var country_id: String = str(country_id_variant)
		var entry: Dictionary = GameState.infiltration_map[country_id]
		if entry.get("is_seeded", false) == false:
			eligible.append(country_id)
	if eligible.is_empty():
		return
	var target: String = eligible[randi() % eligible.size()]
	if GameState.coupling.self_isolated_countries.has(target):
		return
	GameState.transfer_spread(target, S9_SEED_AMOUNT, GameState.TRANSFER_SOURCE_SPREAD_S9)
	GameState.infiltration_map[target]["is_seeded"] = true
	DeferredSignalQueue.queue_signal(&"country_seeded_changed", [target])
