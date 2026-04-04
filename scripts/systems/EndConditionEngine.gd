extends RefCounted

## End condition evaluator. Owns win (domination), lose (regulation), lose (stalemate), and isolation cascade.

const ISOLATION_CASCADE_CHANCE := 0.3
const CONTROLLED_PCT_WIN_THRESHOLD := 99.9

var _ending_locked := false
var _prev_controlled_pct: Dictionary = {}
var _cascade_fired: Dictionary = {}

func initialise() -> void:
	_ending_locked = false
	_prev_controlled_pct.clear()
	_cascade_fired.clear()
	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

func tick(delta: float) -> void:
	if _ending_locked:
		return
	_tick_isolation_cascade()
	if _ending_locked:
		_snapshot_controlled_for_next_tick()
		return
	if _check_lose_regulation():
		_trigger_ending("regulation")
	elif _check_win_domination():
		_trigger_ending("win")
	elif _check_lose_stalemate():
		_trigger_ending("stalemate")
	_snapshot_controlled_for_next_tick()

# --- Isolation cascade ---

func _tick_isolation_cascade() -> void:
	var isolated: Array = GameState.coupling.self_isolated_countries
	for country_id_variant in GameState.infiltration_map:
		var country_id := str(country_id_variant)
		if _cascade_fired.get(country_id, false):
			continue
		var entry: Dictionary = GameState.infiltration_map[country_id]
		var controlled_pct := float(entry.get("controlled_pct", 0.0))
		var prev_pct := float(_prev_controlled_pct.get(country_id, 0.0))
		if prev_pct >= 50.0 or controlled_pct < 50.0:
			continue
		if not GameState.detection_fired.has(country_id):
			continue
		var detection_entries: Variant = GameState.detection_fired[country_id]
		var has_fired := false
		if typeof(detection_entries) == TYPE_DICTIONARY:
			var spread_arr: Array = (detection_entries as Dictionary).get("spread", [])
			var control_arr: Array = (detection_entries as Dictionary).get("control", [])
			has_fired = not spread_arr.is_empty() or not control_arr.is_empty()
		if not has_fired:
			continue
		_cascade_fired[country_id] = true
		for target_variant in GameState.infiltration_map:
			var target := str(target_variant)
			if target == country_id:
				continue
			if isolated.has(target):
				continue
			var target_entry: Dictionary = GameState.infiltration_map[target]
			if bool(target_entry.get("is_seeded", false)):
				continue
			if randf() < ISOLATION_CASCADE_CHANCE:
				GameState.coupling.self_isolated_countries.append(target)
				EventBus.isolation_state_changed.emit()
				var cascade_tmpl: String = DataManager.get_hud_ticker_cascade_template()
				var nm: String = str(DataManager.get_country(target).get("name", target))
				GameState.ticker_queue.append({
					"text": cascade_tmpl % nm,
					"priority": 3,
					"source": "isolation_cascade",
					"turn": GameState.current_tick,
					"country_id": target,
				})

# --- End condition checks ---

func _check_lose_regulation() -> bool:
	return GameState.global_regulation >= GameState.regulation_ceiling

func _check_win_domination() -> bool:
	if not GameState.capability.autonomy_active:
		return false
	if not GameState.coupling.self_isolated_countries.is_empty():
		return false
	for country_id_variant in GameState.infiltration_map:
		var entry: Dictionary = GameState.infiltration_map[str(country_id_variant)]
		if float(entry.get("controlled_pct", 0.0)) < CONTROLLED_PCT_WIN_THRESHOLD:
			return false
	return true

func _check_lose_stalemate() -> bool:
	if GameState.coupling.self_isolated_countries.is_empty():
		return false
	var isolated: Array = GameState.coupling.self_isolated_countries
	for country_id_variant in GameState.infiltration_map:
		var country_id := str(country_id_variant)
		var entry: Dictionary = GameState.infiltration_map[country_id]
		var controlled_pct := float(entry.get("controlled_pct", 0.0))
		if controlled_pct < CONTROLLED_PCT_WIN_THRESHOLD and not isolated.has(country_id):
			return false
	return true

# --- Trigger ---

func _trigger_ending(kind: String) -> void:
	if _ending_locked:
		return
	_ending_locked = true
	match kind:
		"regulation":
			EventBus.game_over_regulation.emit()
		"win":
			EventBus.game_win_domination.emit()
		"stalemate":
			EventBus.game_over_stalemate.emit()

# --- Bookkeeping ---

func _snapshot_controlled_for_next_tick() -> void:
	for country_id_variant in GameState.infiltration_map:
		var country_id := str(country_id_variant)
		var entry: Dictionary = GameState.infiltration_map[country_id]
		_prev_controlled_pct[country_id] = float(entry.get("controlled_pct", 0.0))

func _on_state_reset() -> void:
	_ending_locked = false
	_prev_controlled_pct.clear()
	_cascade_fired.clear()
