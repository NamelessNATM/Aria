extends Node

# -- Constants - GDD §4.2 ----------------------------------------------------

# Source 1 rate: regulation_from_infiltration_per_sec = weighted_gi * SOURCE_1_RATE
const SOURCE_1_RATE := 0.04 # GDD §4.2

# Per-sector regulation weight multipliers - GDD §4.2
const SECTOR_WEIGHTS: Dictionary = {
	"tech": 0.7,
	"finance": 0.9,
	"media": 1.1,
	"healthcare": 1.0,
	"government": 1.3,
	"military": 1.5,
}

# D5 Narrative Control - GDD §3.4
const PASSIVE_DECAY_RATE := 0.5 # %/sec - GDD §3.4 D5
const PASSIVE_DECAY_THRESHOLD := 60.0 # only active below this % - GDD §3.4 D5

# D1 rate reduction - GDD §3.4
const D1_RATE_REDUCTION := 0.15 # 15% reduction to Source 1 - GDD §3.4 D1

# D4 sector reduction - GDD §3.4
const D4_SECTOR_REDUCTION := 0.50 # 50% reduction on gov+military - GDD §3.4 D4
const D4_AFFECTED_SECTORS: Array[String] = ["government", "military"]

# Tracked thresholds - GDD §4.4
# NOTE: WBS 6.1 lists 70% but GDD §4.4 Threshold 3 is 60% and HUD ghost lines
# confirm 20/40/60/80/100. Using GDD as source of truth.
const REGULATION_THRESHOLDS: Array[float] = [20.0, 40.0, 60.0, 80.0, 100.0]

# Lose threshold - GDD §4.4
const LOSE_THRESHOLD_BASE := 100.0 # GDD §4.4 Threshold 5
const LOSE_THRESHOLD_D6 := 115.0 # GDD §3.4 D6

# -- Private state -------------------------------------------------------------

var _thresholds_crossed: Array[float] = [] # tracks which thresholds fired this run


# -- Lifecycle -----------------------------------------------------------------

func _ready() -> void:
	EventBus.pushback_triggered.connect(_on_pushback_triggered)
	GameState.state_reset.connect(_on_state_reset)


# -- Public API ----------------------------------------------------------------

## Called every frame by the main game loop (same caller as InfiltrationEngine.tick).
## scaled_delta should already incorporate GameState.game_speed at the call site.
func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	_apply_source_1(scaled_delta)
	_apply_passive_decay(scaled_delta)
	_check_thresholds()


## Called by EventEngine (Phase 7) when an event resolves with a regulation spike.
## Also called by CountermeasuresEngine when a countermeasure reduces regulation.
## Positive amount = increase regulation. Negative amount = decrease regulation.
func apply_spike(amount: float) -> void:
	var lose_threshold: float = _get_lose_threshold()
	GameState.regulation = clampf(GameState.regulation + amount, 0.0, lose_threshold)
	_check_thresholds()


## Returns the current event frequency multiplier - GDD §4.2
## EventEngine reads this to scale event scheduling.
func get_event_frequency_multiplier() -> float:
	return 1.0 + (GameState.regulation / 100.0) * 1.5


# -- Source 1 - Infiltration Pressure -----------------------------------------

func _apply_source_1(scaled_delta: float) -> void:
	var weighted_gi: float = _compute_weighted_gi()
	var rate: float = weighted_gi * SOURCE_1_RATE

	# D1 - Obfuscation Layer: reduce Source 1 by 20% - GDD §3.4
	if "D1" in GameState.upgrades_owned:
		rate *= (1.0 - D1_RATE_REDUCTION)

	var gain: float = rate * scaled_delta
	var lose_threshold: float = _get_lose_threshold()
	GameState.regulation = clampf(GameState.regulation + gain, 0.0, lose_threshold)


## Computes regulation-weighted GI across all 14 x 6 sector slots - GDD §4.2
## This is NOT the same as GameState.global_influence (which is an unweighted average).
## Regulation weighting means high-visibility sectors (gov, military) raise regulation faster.
func _compute_weighted_gi() -> float:
	var weighted_sum: float = 0.0
	var total_slots: int = 0

	for country_id in GameState.COUNTRY_IDS:
		for sector_id in GameState.SECTOR_IDS:
			var inf: float = GameState.get_sector_infiltration(country_id, sector_id)
			var weight: float = SECTOR_WEIGHTS.get(sector_id, 1.0)

			# Regulatory Capture synergy - GDD §3.5: D4+A4 -> Government generates 0 Regulation
			if "regulatory_capture" in GameState.active_synergies and sector_id == "government":
				weight = 0.0

			# D4 - Strategic Ambiguity: gov + military regulation generation -50% - GDD §3.4
			elif "D4" in GameState.upgrades_owned and sector_id in D4_AFFECTED_SECTORS:
				weight *= (1.0 - D4_SECTOR_REDUCTION)

			weighted_sum += inf * weight
			total_slots += 1

	if total_slots == 0:
		return 0.0

	# Result is a weighted average infiltration (0.0-100.0 range)
	return weighted_sum / float(total_slots)


# -- Passive Decay - D5 Narrative Control -------------------------------------

func _apply_passive_decay(scaled_delta: float) -> void:
	if not "D5" in GameState.upgrades_owned:
		return
	if GameState.regulation >= PASSIVE_DECAY_THRESHOLD:
		return

	var decay: float = PASSIVE_DECAY_RATE * scaled_delta
	GameState.regulation = maxf(GameState.regulation - decay, 0.0)


# -- Source 3 - Pushback Spikes ------------------------------------------------

## Receives the spike already computed by InfiltrationEngine._check_pushback().
## InfiltrationEngine owns the spike formula (randf_range 3-8); RegulationEngine applies it.
## Regulatory Capture guard for government sector is enforced inside InfiltrationEngine
## before emission - by the time this receives the signal, the spike is already appropriate.
func _on_pushback_triggered(_country_id: String, _sector_id: String, _reduce_amount: float, reg_spike: float) -> void:
	apply_spike(reg_spike)


# -- Threshold Tracking ---------------------------------------------------------

func _check_thresholds() -> void:
	for threshold in REGULATION_THRESHOLDS:
		if threshold in _thresholds_crossed:
			continue
		if GameState.regulation >= threshold:
			_thresholds_crossed.append(threshold)
			EventBus.regulation_threshold_crossed.emit(threshold)
			_apply_threshold_effect(threshold)


func _apply_threshold_effect(threshold_pct: float) -> void:
	match threshold_pct:
		20.0:
			# Formal Review: 1 random high-difficulty country - GDD §4.4 Threshold 1
			# Full country selection logic deferred to EventEngine (Phase 7).
			# RegulationEngine signals the threshold; effect application is listener responsibility.
			pass
		40.0:
			# Regulatory Coalition: 2 countries, x1.5 regulation gen - GDD §4.4 Threshold 2
			# Deferred to EventEngine (Phase 7).
			pass
		60.0:
			# Treaty Nations: 3 countries, x2.0 regulation gen, RR+2 - GDD §4.4 Threshold 3
			# Countermeasure cost x1.25 globally - deferred to CountermeasuresEngine (Phase 8).
			pass
		80.0:
			# Emergency Powers: Kill Switch Legislation, D5 halved - GDD §4.4 Threshold 4
			# Deferred to EventEngine (Phase 7).
			pass
		100.0:
			# Shutdown Initiated - GDD §4.4 Threshold 5
			if "D6" in GameState.upgrades_owned:
				# D6: Critical Zone continues up to 115% - GDD §3.4
				# Do not game-over yet; cap will be enforced by _get_lose_threshold()
				pass
			else:
				EventBus.game_over.emit("shutdown")


## Returns the active lose threshold - 100.0 normally, 115.0 with D6 - GDD §3.4 / §4.4
func _get_lose_threshold() -> float:
	if "D6" in GameState.upgrades_owned:
		return LOSE_THRESHOLD_D6
	return LOSE_THRESHOLD_BASE


# -- State Reset ---------------------------------------------------------------

func _on_state_reset() -> void:
	_thresholds_crossed.clear()
