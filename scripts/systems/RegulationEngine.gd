# RegulationEngine.gd
# Accumulates per-country local_regulation (Source 1 — continuous spread-driven),
# derives global_regulation as the unweighted mean of all locals, detects threshold
# crossings, and emits EventBus signals. GDD §4 / §11.5.
# Source 2 (adversary spikes) and Source 3 (event spikes) are public stubs.

# [BALANCE-TBD] Tune SOURCE_RATE once infiltration numbers are validated.
const SOURCE_RATE: float = 0.001
const WORLD_ALERT_RATE: float = 0.0005  # [BALANCE-TBD] per-country base rate when world_alerted
const LOW_SPREAD_THRESHOLD: float = 0.1  # [BALANCE-TBD]
const D4_DECAY_RATE: float = 0.05        # [BALANCE-TBD]

# Thresholds that fire once per run on first upward crossing. GDD §4.5.
const _THRESHOLDS: Array[int] = [20, 40, 60, 80, 100]

# Per-run latch: { threshold_pct (int): true } — prevents re-firing on oscillation.
var _fired_thresholds: Dictionary = {}

# ---------------------------------------------------------------------------
# Lifecycle
# ---------------------------------------------------------------------------

func initialise() -> void:
	EventBus.state_reset.connect(_on_state_reset)

func _on_state_reset() -> void:
	_fired_thresholds.clear()

# ---------------------------------------------------------------------------
# Tick
# ---------------------------------------------------------------------------

func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	var old_global: float = GameState.global_regulation
	# Snapshot panic multiplier at tick start — avoids same-tick feedback loop.
	var panic_snap: float = _panic_multiplier(old_global)
	_accumulate_source1(scaled_delta, panic_snap)
	if GameState.world_alerted:
		_accumulate_world_alert(scaled_delta, panic_snap)
	_apply_passive_decay(scaled_delta)
	_recompute_global_from_locals(scaled_delta)
	_check_threshold_crossings(old_global, GameState.global_regulation)
	_emit_regulation_signals(old_global)

# ---------------------------------------------------------------------------
# Source 1 — continuous (spread-activity driven, per country)
# ---------------------------------------------------------------------------

func _accumulate_source1(scaled_delta: float, panic_snap: float) -> void:
	for country_id: String in GameState.infiltration_map:
		var contribution: float = _compute_source1_contribution(country_id, scaled_delta, panic_snap)
		if contribution == 0.0:
			continue
		GameState.transfer_local_regulation(country_id, contribution, "source1_continuous")
		var new_local: float = GameState.infiltration_map[country_id].get("local_regulation", 0.0)
		EventBus.local_regulation_changed.emit(country_id, new_local)

func _compute_source1_contribution(country_id: String, scaled_delta: float, panic_snap: float) -> float:
	var entry: Dictionary = GameState.infiltration_map[country_id]
	var controlled_pct: float = entry.get("controlled_pct", 0.0)
	if controlled_pct <= 0.0:
		return 0.0
	if bool(entry.get("is_stronghold", false)):
		return 0.0
	if GameState.coupling.self_isolated_countries.has(country_id):
		return 0.0
	var ds: float = DataManager.get_ds(country_id)
	var ic: float = float(entry.get("ic_current", 1.0))
	var ds_effective: float = ds * ic
	var awareness: float = _awareness_multiplier()
	return controlled_pct * ds_effective * awareness * SOURCE_RATE * scaled_delta * panic_snap

func _accumulate_world_alert(scaled_delta: float, panic_snap: float) -> void:
	for country_id: String in GameState.infiltration_map:
		var entry: Dictionary = GameState.infiltration_map[country_id]
		if not entry.get("is_seeded", false):
			continue
		if GameState.coupling.self_isolated_countries.has(country_id):
			continue
		var spread_pct: float = entry.get("spread_pct", 0.0)
		if spread_pct <= 0.0:
			continue
		var ds: float = DataManager.get_ds(country_id)
		var base_rate: float = spread_pct * ds * WORLD_ALERT_RATE
		var spike_rate: float = entry.get("regulation_rate", 0.0)
		var total_rate: float = (base_rate + spike_rate) * scaled_delta * panic_snap
		if total_rate <= 0.0:
			continue
		GameState.transfer_local_regulation(country_id, total_rate, "world_alert_continuous")
		var new_local: float = entry.get("local_regulation", 0.0)
		EventBus.local_regulation_changed.emit(country_id, new_local)

# ---------------------------------------------------------------------------
# Passive decay — D4 / D13 paths (stub until DetectionEngine is wired)
# ---------------------------------------------------------------------------

func _apply_passive_decay(scaled_delta: float) -> void:
	if not GameState.upgrades_owned.has("D4"):
		return
	if GameState.spread.actual_spread_rate >= LOW_SPREAD_THRESHOLD:
		return
	for country_id: String in GameState.infiltration_map:
		var current: float = GameState.infiltration_map[country_id].get("local_regulation", 0.0)
		if current <= 0.0:
			continue
		var decay: float = D4_DECAY_RATE * scaled_delta
		GameState.transfer_local_regulation(country_id, -decay, "d4_passive_decay")
		var new_local: float = GameState.infiltration_map[country_id].get("local_regulation", 0.0)
		EventBus.local_regulation_changed.emit(country_id, new_local)

# ---------------------------------------------------------------------------
# Global derivation
# ---------------------------------------------------------------------------

func _recompute_global_from_locals(scaled_delta: float) -> void:
	# Denominator is infiltration_map.keys() — equivalent to the canonical 14-country set
	# because infiltration_map is populated from DataManager.get_all_country_ids() on run start.
	var keys: Array = GameState.infiltration_map.keys()
	if keys.is_empty():
		return
	var total: float = 0.0
	for country_id: String in keys:
		total += GameState.infiltration_map[country_id].get("local_regulation", 0.0)
	var _prev: float = GameState.global_regulation
	GameState.global_regulation = total / float(keys.size())
	GameState.regulation_delta_per_sec = (GameState.global_regulation - _prev) / scaled_delta if scaled_delta > 0.0 else 0.0
	GameState.regulation_peak = maxf(GameState.regulation_peak, GameState.global_regulation)

# ---------------------------------------------------------------------------
# Threshold crossings
# ---------------------------------------------------------------------------

func _check_threshold_crossings(old_val: float, new_val: float) -> void:
	for threshold: int in _THRESHOLDS:
		if _fired_thresholds.has(threshold):
			continue
		if old_val < float(threshold) and new_val >= float(threshold):
			_fired_thresholds[threshold] = true
			DeferredSignalQueue.queue_signal(&"regulation_threshold_crossed", [threshold])

# ---------------------------------------------------------------------------
# Signal emission
# ---------------------------------------------------------------------------

func _emit_regulation_signals(old_global: float) -> void:
	if absf(GameState.global_regulation - old_global) >= 1e-4:
		EventBus.regulation_changed.emit(GameState.global_regulation)

# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------

func _get_ic_current_stub(country_id: String) -> float:
	# [ADVERSARY-STUB] Returns ic_base until AdversaryEngine computes ic_current.
	return DataManager.get_ic_base(country_id)

func _awareness_multiplier() -> float:
	# GDD §4.2 — 1.0 + (upgrades_owned × 0.02). Coefficient is [BALANCE-TBD] (range 0.01–0.03).
	return 1.0 + (float(GameState.upgrades_owned.size()) * 0.02)

func _panic_multiplier(regulation: float) -> float:
	# GDD §4.2 — 1.0 + (global_regulation / 50).
	return 1.0 + (regulation / 50.0)

# ---------------------------------------------------------------------------
# Public spike API — stubs for AdversaryEngine and EventEngine
# ---------------------------------------------------------------------------

func apply_adversary_spike(country_id: String, spike_amount: float, apply_threat_reduction: bool) -> void:
	if spike_amount <= 0.0:
		return
	if not GameState.infiltration_map.has(country_id):
		return
	var amount: float = spike_amount
	if apply_threat_reduction and GameState.detection.disinformation_action_ready:
		amount *= 0.5
	var current_rate: float = GameState.infiltration_map[country_id].get("regulation_rate", 0.0)
	GameState.infiltration_map[country_id]["regulation_rate"] = current_rate + amount

func apply_event_regulation_spike(amount: float) -> void:
	# [EVENT-ENGINE-STUB] Wire when EventEngine is implemented.
	pass
