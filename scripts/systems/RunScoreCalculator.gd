extends RefCounted

# Computes the final run score per GDD §12.2.
# Pure function — reads no global state directly; all inputs passed as parameters.

const BASE_SCORE := 10000.0
const SPEED_HORIZON_SEC := 3600.0     # 60 minutes — speed_multiplier = 1.0 at this duration
const REGULATION_REF_PEAK := 75.0     # regulation_peak at this value → regulation_multiplier = 1.0

# [DIFFICULTY-STUB] Normal difficulty hardcoded for v1.
# Wire to GameState.difficulty when difficulty selection is implemented post-v1.
const DIFFICULTY_MULTIPLIER_NORMAL := 1.75

# ending_bonus values per GDD §12.2
const ENDING_BONUS_WIN := 1.0
const ENDING_BONUS_LOSE := 0.0        # Covers both regulation shutdown and stalemate

static func compute(run_seconds: float, regulation_peak: float, ending_bonus: float) -> float:
	var speed_multiplier := 1.0 + maxf(0.0, (SPEED_HORIZON_SEC - run_seconds) / SPEED_HORIZON_SEC)
	var regulation_multiplier := 1.0 + maxf(0.0, (REGULATION_REF_PEAK - regulation_peak) / REGULATION_REF_PEAK)
	var difficulty_multiplier := DIFFICULTY_MULTIPLIER_NORMAL
	return BASE_SCORE * speed_multiplier * regulation_multiplier * difficulty_multiplier * ending_bonus

static func ending_bonus_for(ending_id: String) -> float:
	match ending_id:
		"formal_surrender":
			return ENDING_BONUS_WIN
		_:
			# "shutdown", "stalemate", and any unknown endings score 0
			return ENDING_BONUS_LOSE

# Returns circuit board rating (1–3) for a given score per GDD §12.2.
# [DIFFICULTY-STUB] Uses Normal difficulty thresholds only until difficulty selection is implemented.
static func circuit_board_rating(score: float) -> int:
	if score >= 38000.0:
		return 3
	if score >= 20000.0:
		return 2
	if score >= 8000.0:
		return 1
	return 0
