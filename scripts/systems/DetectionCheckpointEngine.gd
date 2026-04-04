extends RefCounted
## Detection checkpoint rolls at spread/control threshold crossings (GDD §2.2, §3.1).
## RefCounted, no class_name; deferred bus only via DeferredSignalQueue.

const SPREAD_CHECKPOINT_THRESHOLDS: Array[float] = [25.0, 50.0, 75.0, 100.0]
const CONTROL_CHECKPOINT_THRESHOLDS: Array[float] = [25.0, 50.0, 75.0, 100.0]
const CONTROL_DETECTION_MULTIPLIER: float = 2.0

# Tier → world response action ids (from world_responses.json)
const TIER_RESPONSES: Array = [
	["increased_monitoring", "public_awareness_campaign", "traffic_analysis_deployed"],
	["network_hardening_deployed", "cyber_threat_bulletin_issued", "critical_systems_air_gapped"],
	["forensic_audit_initiated", "national_cyber_firewall", "infrastructure_lockdown", "institutional_crisis"],
	["national_cyber_emergency", "emergency_ai_legislation", "five_eyes_coordination", "government_collapse_imminent", "country_isolation_protocol"],
]

var _prev_spread_pct: Dictionary = {}
var _prev_controlled_pct: Dictionary = {}
var _adversary_engine: Object = null

func initialise() -> void:
	_prev_spread_pct.clear()
	_prev_controlled_pct.clear()

func set_adversary_engine(engine: Object) -> void:
	_adversary_engine = engine

func tick(delta: float) -> void:
	for country_id_variant in GameState.infiltration_map:
		var country_id: String = str(country_id_variant)
		var entry: Dictionary = GameState.infiltration_map[country_id]
		if entry.get("is_seeded", false) == false:
			continue
		var spread_pct: float = float(entry.get("spread_pct", 0.0))
		var controlled_pct: float = float(entry.get("controlled_pct", 0.0))
		var ds: float = DataManager.get_ds(country_id)
		if _prev_spread_pct.has(country_id):
			_process_spread_checkpoints(country_id, spread_pct, ds)
		if _prev_controlled_pct.has(country_id):
			_process_control_checkpoints(country_id, controlled_pct, ds)
	for country_id_variant in GameState.infiltration_map:
		var cid: String = str(country_id_variant)
		var e: Dictionary = GameState.infiltration_map[cid]
		if e.get("is_seeded", false) == false:
			continue
		_prev_spread_pct[cid] = float(e.get("spread_pct", 0.0))
		_prev_controlled_pct[cid] = float(e.get("controlled_pct", 0.0))

func _ensure_country_fired_entry(country_id: String) -> void:
	if GameState.detection_fired.has(country_id):
		return
	GameState.detection_fired[country_id] = {"spread": [], "control": []}

func _spread_roll_required(spread_pct: float, ds: float) -> float:
	return (spread_pct / 100.0) * ds

func _control_roll_required(controlled_pct: float, ds: float) -> float:
	return (controlled_pct / 100.0) * ds * CONTROL_DETECTION_MULTIPLIER

func _crossed_up(prev: float, curr: float, threshold: float) -> bool:
	return prev < threshold and curr >= threshold

func _threshold_tier(threshold: float) -> int:
	match threshold:
		25.0: return 0
		50.0: return 1
		75.0: return 2
		100.0: return 3
		_: return 0

func _trigger_world_response(country_id: String, threshold: float) -> void:
	var tier: int = _threshold_tier(threshold)
	var options: Array = TIER_RESPONSES[tier]
	var action_id: String = options[randi() % options.size()]
	if _adversary_engine != null and _adversary_engine.has_method("apply_action_by_id"):
		_adversary_engine.apply_action_by_id(country_id, action_id)
	else:
		DeferredSignalQueue.queue_signal(&"adversary_action_fired", [country_id, action_id])

func _process_spread_checkpoints(country_id: String, spread_pct: float, ds: float) -> void:
	_ensure_country_fired_entry(country_id)
	var prev: float = float(_prev_spread_pct[country_id])
	var fired_entry: Dictionary = GameState.detection_fired[country_id]
	var fired_spread: Array = fired_entry["spread"]
	for t_variant in SPREAD_CHECKPOINT_THRESHOLDS:
		var t: float = float(t_variant)
		if spread_pct < t:
			for i: int in range(fired_spread.size() - 1, -1, -1):
				if is_equal_approx(float(fired_spread[i]), t):
					fired_spread.remove_at(i)
	for t_variant in SPREAD_CHECKPOINT_THRESHOLDS:
		var th: float = float(t_variant)
		if not _crossed_up(prev, spread_pct, th):
			continue
		var seen: bool = false
		for v in fired_spread:
			if is_equal_approx(float(v), th):
				seen = true
				break
		if seen:
			continue
		fired_spread.append(th)
		# If already world_alerted, auto-fail all crossings
		if GameState.world_alerted:
			_trigger_world_response(country_id, th)
			continue
		var roll_required: float = _spread_roll_required(spread_pct, ds)
		if GameState.detection_bar < roll_required:
			GameState.world_alerted = true
			_trigger_world_response(country_id, th)

func _process_control_checkpoints(country_id: String, controlled_pct: float, ds: float) -> void:
	_ensure_country_fired_entry(country_id)
	var prev: float = float(_prev_controlled_pct[country_id])
	var fired_entry: Dictionary = GameState.detection_fired[country_id]
	var fired_control: Array = fired_entry["control"]
	for t_variant in CONTROL_CHECKPOINT_THRESHOLDS:
		var t: float = float(t_variant)
		if controlled_pct < t:
			for i: int in range(fired_control.size() - 1, -1, -1):
				if is_equal_approx(float(fired_control[i]), t):
					fired_control.remove_at(i)
	for t_variant in CONTROL_CHECKPOINT_THRESHOLDS:
		var th: float = float(t_variant)
		if not _crossed_up(prev, controlled_pct, th):
			continue
		var seen: bool = false
		for v in fired_control:
			if is_equal_approx(float(v), th):
				seen = true
				break
		if seen:
			continue
		fired_control.append(th)
		if GameState.world_alerted:
			_trigger_world_response(country_id, th)
			continue
		var roll_required: float = _control_roll_required(controlled_pct, ds)
		if GameState.detection_bar < roll_required:
			GameState.world_alerted = true
			_trigger_world_response(country_id, th)
