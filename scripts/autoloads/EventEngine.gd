extends Node

const BASE_INTERVAL := 45.0 # GDD §4.2 — base event frequency, 1 event per ~45s
const INTERVAL_JITTER := 5.0 # GDD §4.2 — ±5s randomisation, prevents metronome feel
const MAX_ACTIVE_EVENTS := 2 # GDD §5 — no more than 2 simultaneous active events
const MAJOR_TIMEOUT := 60.0 # GDD §5 — MAJOR events auto-resolve after 60s
const CRISIS_TIMEOUT := 90.0 # GDD §5 — CRISIS events auto-resolve after 90s
const CRS01_ESCALATION_WINDOW := 90.0
# GDD §4.4 Threshold 4 — seconds between CRS-05 and CRS-01 if Regulation stays above 70%
const CRS01_SUPPRESSION_THRESHOLD := 70.0
# GDD §4.4 Threshold 4 — if Regulation drops below this during the window, CRS-01 is suppressed

var _scheduler_countdown: float = BASE_INTERVAL
var _active_events: Dictionary = {} # event_id -> { data, elapsed }
var _cooldown_tracker: Dictionary = {} # event_id -> time_since_last_fire (float)
var _fire_count: Dictionary = {} # event_id -> int
var _crs02_scheduler_unlocked: bool = false
# GDD §4.4 Threshold 2 — CRS-02 becomes eligible for RANDOM scheduler above 40% Regulation
var _crs05_escalation_timer: float = -1.0
# GDD §4.4 Threshold 4 — counts down 90s after CRS-05 fires before CRS-01 auto-fires
# -1.0 means inactive

func _ready() -> void:
	EventBus.regulation_threshold_crossed.connect(_on_regulation_threshold_crossed)
	GameState.state_reset.connect(_on_state_reset)

func tick(delta: float) -> void:
	var scaled := delta * GameState.game_speed
	_advance_scheduler(scaled)
	_advance_active_event_timers(scaled)
	_advance_cooldown_timers(scaled)
	_advance_crs05_escalation_timer(scaled)

func _advance_scheduler(scaled_delta: float) -> void:
	_scheduler_countdown -= scaled_delta
	if _scheduler_countdown <= 0.0:
		_try_fire_event()
		var multiplier := RegulationEngine.get_event_frequency_multiplier()
		_scheduler_countdown = (BASE_INTERVAL / multiplier) + randf_range(-INTERVAL_JITTER, INTERVAL_JITTER)

func _try_fire_event() -> void:
	# Queue cap applies only to MAJOR/CRISIS — MINORs do not consume a slot
	# Build RANDOM-only candidate pool:
	var candidates: Array = []
	var all_events: Array = DataManager.get_all_events()

	for event_data in all_events:
		var id: String = event_data.get("id", "")
		if id == "":
			continue
		var trigger: String = event_data.get("trigger", "")
		var event_id: String = event_data.get("id", "")
		var is_random: bool = trigger == "RANDOM"
		var is_scheduler_unlocked: bool = (event_id == "CRS-02" and _crs02_scheduler_unlocked)
		if not is_random and not is_scheduler_unlocked:
			continue
		if not _cooldown_elapsed(id, event_data.get("cooldown", 60)):
			continue
		if not _under_fire_limit(id, event_data.get("max_fires", -1)):
			continue
		candidates.append(event_data)

	if candidates.is_empty():
		return

	var chosen: Dictionary = _weighted_random(candidates)
	_fire_event(chosen)

func _random_seeded_country_id() -> String:
	var ids: Array[String] = []
	for country_id in GameState.COUNTRY_IDS:
		if not GameState.infiltration_map.has(country_id):
			continue
		var cs: GameState.CountryState = GameState.infiltration_map[country_id]
		if cs.is_seeded:
			ids.append(country_id)
	if ids.is_empty():
		return ""
	return ids[randi() % ids.size()]


func _weighted_random(candidates: Array) -> Dictionary:
	var total_weight: float = 0.0
	for c in candidates:
		total_weight += c.get("weight", 1.0)

	var roll := randf() * total_weight
	var running := 0.0
	for c in candidates:
		running += c.get("weight", 1.0)
		if roll <= running:
			return c

	return candidates[-1]

func _apply_mechanical_effect(effect_str: String) -> void:
	var lower := effect_str.to_lower()
	if "green burst" in lower:
		BurstNodeManager.spawn_forced_node(BurstNode.BurstType.SPREAD, "", "")
	elif "gold burst" in lower:
		BurstNodeManager.spawn_forced_node(BurstNode.BurstType.CONTROL, "", "")

	# NOTE: red burst is NOT triggered by mechanical_effect text.
	# It is triggered exclusively by player counter-resolution (see resolve_event).
	# CP burst effects ("+5 CP burst", "+10 CP burst") are out of scope for 7.3 —
	# they are handled in a later pass. This method silently ignores them.

func _fire_event(event_data: Dictionary) -> void:
	var id: String = event_data.get("id", "")
	var tier: String = event_data.get("tier", "MINOR")

	# Record fire
	_fire_count[id] = _fire_count.get(id, 0) + 1
	_cooldown_tracker[id] = 0.0 # reset elapsed-since-fire timer

	match tier:
		"MINOR":
			EventBus.minor_event_fired.emit(id)
			EventBus.event_fired.emit(id) # keep legacy signal
			if CountermeasureEngine.consume_event_suppression():
				return # suppressed — event does not fire
			var effect: String = str(event_data.get("mechanical_effect", "")) if event_data is Dictionary and event_data.get("mechanical_effect") != null else ""
			if effect != null and effect != "":
				_apply_mechanical_effect(effect)
		"MAJOR", "CRISIS":
			if _active_events.size() >= MAX_ACTIVE_EVENTS:
				return # queue full — silently drop
			var entry: Dictionary = {"data": event_data, "elapsed": 0.0}

			# CRS-03: select and store target country + sector at fire time - GDD §5.5
			if id == "CRS-03":
				var target: Dictionary = _select_crs03_target()
				if target.is_empty():
					# No valid target — cannot fire CRS-03, abort silently
					return
				entry["crs03_country"] = target["country_id"]
				entry["crs03_sector"] = target["sector_id"]

			_active_events[id] = entry
			EventBus.event_activated.emit(id, event_data)
			EventBus.event_fired.emit(id)

## Selects a random valid target for CRS-03 — a sector that is infiltrated
## (> 0%), unlocked, and not already permanently locked out. GDD §5.5 / §8.8b
## Returns {"country_id": String, "sector_id": String} or empty dict if none found.
func _select_crs03_target() -> Dictionary:
	var candidates: Array = []

	for country_id in GameState.COUNTRY_IDS:
		for sector_id in GameState.SECTOR_IDS:
			if not GameState.is_sector_unlocked(country_id, sector_id):
				continue
			if GameState.get_sector_infiltration(country_id, sector_id) <= 0.0:
				continue
			if GameState.is_sector_locked_out(country_id, sector_id):
				continue
			candidates.append({"country_id": country_id, "sector_id": sector_id})

	if candidates.is_empty():
		return {}

	return candidates[randi() % candidates.size()]

func fire_threshold_event(event_id: String) -> void:
	var event_data: Dictionary = DataManager.get_event(event_id)
	if event_data.is_empty():
		push_error("EventEngine: fire_threshold_event() — unknown id: %s" % event_id)
		return
	_fire_event(event_data)

func fire_conditional_event(event_id: String) -> void:
	fire_threshold_event(event_id) # same mechanic, different semantic caller

func resolve_event(event_id: String, player_choice: String) -> void:
	if not _active_events.has(event_id):
		return

	var event_data: Dictionary = _active_events[event_id].get("data", {})
	var spike: float = event_data.get("regulation_spike", 0.0)

	match player_choice:
		"ignore":
			RegulationEngine.apply_spike(spike)
		"counter":
			# Countermeasure cost deduction is CountermeasureEngine's responsibility (Phase 8)
			# EventEngine only decides: spike applies or not
			# For now: no spike on counter. Phase 8 will hook in here if partial reduction needed.
			# Surviving a threat triggers a Whistleblower Silenced red burst node — GDD §1.2C
			var cid := _random_seeded_country_id()
			BurstNodeManager.spawn_forced_node(BurstNode.BurstType.THREAT, cid, "event_counter_resolve")

	# CRS-03 permanent lockout on failure - GDD §5.5 / §8.8b
	# "ignore" covers both manual dismiss and timeout auto-resolution.
	# "pay" = player paid 100 CP in time — no lockout, spike already reduced.
	if event_id == "CRS-03":
		if player_choice == "ignore":
			var stored_country: String = _active_events[event_id].get("crs03_country", "")
			var stored_sector: String = _active_events[event_id].get("crs03_sector", "")
			if stored_country != "" and stored_sector != "":
				GameState.lock_sector(stored_country, stored_sector)
		# "pay": no lockout. CountermeasuresEngine (Phase 8) handles CP deduction.

	_active_events.erase(event_id)
	EventBus.event_resolved.emit(event_id, player_choice)

func _advance_active_event_timers(scaled_delta: float) -> void:
	for event_id in _active_events.keys():
		_active_events[event_id]["elapsed"] += scaled_delta
		var event_data: Dictionary = _active_events[event_id].get("data", {})
		var tier: String = event_data.get("tier", "MAJOR")
		var timeout: float = CRISIS_TIMEOUT if tier == "CRISIS" else MAJOR_TIMEOUT
		if _active_events[event_id]["elapsed"] >= timeout:
			EventBus.event_expired.emit(event_id)
			resolve_event(event_id, "ignore")

func _advance_cooldown_timers(scaled_delta: float) -> void:
	for id in _cooldown_tracker.keys():
		_cooldown_tracker[id] += scaled_delta

func _advance_crs05_escalation_timer(scaled_delta: float) -> void:
	if _crs05_escalation_timer < 0.0:
		return # not active
	_crs05_escalation_timer -= scaled_delta
	if _crs05_escalation_timer <= 0.0:
		_crs05_escalation_timer = -1.0
		# GDD §4.4 Threshold 4 Step 2: only fire CRS-01 if Regulation is still above suppression threshold
		if GameState.regulation >= CRS01_SUPPRESSION_THRESHOLD:
			fire_threshold_event("CRS-01")
		# if below threshold: CRS-01 suppressed this cycle — player responded in time

func _cooldown_elapsed(event_id: String, cooldown_secs: int) -> bool:
	if cooldown_secs == -1:
		return true # threshold-managed — no time cooldown (e.g. CRS-01)
	if not _cooldown_tracker.has(event_id):
		return true # never fired — eligible
	return _cooldown_tracker[event_id] >= float(cooldown_secs)

func _under_fire_limit(event_id: String, max_fires: int) -> bool:
	if max_fires == -1:
		return true # unlimited
	return _fire_count.get(event_id, 0) < max_fires

func _on_regulation_threshold_crossed(threshold_pct: float) -> void:
	match threshold_pct:
		20.0:
			# GDD §4.4 Threshold 1 — Formal Review Order: auto-fire EVT-08
			fire_threshold_event("EVT-08")
		40.0:
			# GDD §4.4 Threshold 2 — CRS-02 becomes eligible for RANDOM scheduler (not auto-fire)
			_crs02_scheduler_unlocked = true
		60.0:
			# GDD §4.4 Threshold 3 — Treaty Ratification Cascade: auto-fire CRS-04
			fire_threshold_event("CRS-04")
		80.0:
			# GDD §4.4 Threshold 4 Step 1 — Emergency Powers: auto-fire CRS-05
			# Step 2 (CRS-01) will fire after CRS01_ESCALATION_WINDOW seconds if Regulation stays high
			fire_threshold_event("CRS-05")
			_crs05_escalation_timer = CRS01_ESCALATION_WINDOW

func _on_state_reset() -> void:
	_active_events.clear()
	_cooldown_tracker.clear()
	_fire_count.clear()
	_scheduler_countdown = BASE_INTERVAL
	_crs02_scheduler_unlocked = false
	_crs05_escalation_timer = -1.0
