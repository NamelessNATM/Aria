extends Node

const BASE_CP_PER_SEC: float = 2.0
const DRIFT_BASE: float = 1.0
const DRIFT_GI_COEFFICIENT: float = 1.5

const SECTOR_CP_MULTIPLIERS: Dictionary = {
	"tech": 0.05,
	"finance": 0.08,
	"media": 0.04,
	"healthcare": 0.06,
	"government": 0.10,
	"military": 0.12
}

var adoption_passive_bonus: float = 0.0
var _cp_accumulator: float = 0.0

func _ready() -> void:
	EventBus.burst_collected.connect(_on_burst_collected)

func tick(delta: float) -> void:
	var stream_a: float = BASE_CP_PER_SEC + adoption_passive_bonus

	var stream_b: float = 0.0
	for country_id in GameState.infiltration_map:
		for sector_id in SECTOR_CP_MULTIPLIERS:
			var pct: float = GameState.get_sector_infiltration(country_id, sector_id)
			stream_b += pct * SECTOR_CP_MULTIPLIERS[sector_id]

	var total_rate: float = stream_a + stream_b
	GameState.cp_per_sec = total_rate

	_cp_accumulator += total_rate * delta

	if _cp_accumulator >= 1.0:
		var whole_cp: float = floor(_cp_accumulator)
		_cp_accumulator -= whole_cp
		GameState.cp += whole_cp
		EventBus.cp_changed.emit(GameState.cp)


## Snapshot for HUD CP generation tooltip (wireframe.jsx parity).
## Returns: { "base": float, "sectors": Array[Dictionary] }
## Each sector entry: { "id", "name", "rate", "nodes" } — nodes = countries with infiltration > 0 in that sector.
## Stream B CP/sec from this country’s sector only (GDD §1.2B: infiltration% × sector multiplier).
func get_sector_stream_b_rate_for_country(country_id: String, sector_id: String) -> float:
	var pct: float = GameState.get_sector_infiltration(country_id, sector_id)
	var m: float = float(SECTOR_CP_MULTIPLIERS.get(sector_id, 0.0))
	return pct * m


func get_income_breakdown() -> Dictionary:
	var base_rate: float = BASE_CP_PER_SEC + adoption_passive_bonus
	var sectors: Array[Dictionary] = []
	for sector_id in SECTOR_CP_MULTIPLIERS:
		var rate: float = 0.0
		var nodes: int = 0
		for country_id in GameState.infiltration_map:
			var pct: float = GameState.get_sector_infiltration(country_id, sector_id)
			rate += pct * SECTOR_CP_MULTIPLIERS[sector_id]
			if pct > 0.001:
				nodes += 1
		var name_str: String = sector_id
		var sd: Dictionary = DataManager.get_sector(sector_id)
		if not sd.is_empty():
			name_str = str(sd.get("name", sector_id))
		sectors.append({"id": sector_id, "name": name_str, "rate": rate, "nodes": nodes})
	sectors.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		return float(a["rate"]) > float(b["rate"])
	)
	return {"base": base_rate, "sectors": sectors}

func get_drift_multiplier() -> float:
	return DRIFT_BASE + (GameState.global_influence / 100.0) * DRIFT_GI_COEFFICIENT

func get_actual_cost(base_cost: float) -> float:
	return base_cost * get_drift_multiplier()

func get_refund_amount(base_cost: float) -> float:
	return base_cost

func award_burst(amount: float) -> void:
	GameState.cp += amount
	EventBus.cp_changed.emit(GameState.cp)

func _on_burst_collected(amount: float) -> void:
	award_burst(amount)
