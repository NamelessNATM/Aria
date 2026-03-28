extends Node

const BASE_CP_PER_SEC: float = 0.0

var adoption_passive_bonus: float = 0.0
var _cp_accumulator: float = 0.0

func _ready() -> void:
	EventBus.burst_collected.connect(_on_burst_collected)
	GameState.country_seeded_changed.connect(_on_country_seeded_changed)


func _stream_b_rate_for_country(country_id: String) -> float:
	if not GameState.infiltration_map.has(country_id):
		return 0.0
	var cs: GameState.CountryState = GameState.infiltration_map[country_id]
	if not cs.is_seeded:
		return 0.0
	return GameState.get_controlled_pct(country_id) * DataManager.get_country_cp_multiplier(country_id)


func tick(delta: float) -> void:
	var stream_a: float = BASE_CP_PER_SEC + adoption_passive_bonus

	var stream_b: float = 0.0
	for country_id in GameState.COUNTRY_IDS:
		stream_b += _stream_b_rate_for_country(country_id)

	var total_rate: float = stream_a + stream_b
	GameState.cp_per_sec = total_rate

	_cp_accumulator += total_rate * delta

	if _cp_accumulator >= 1.0:
		var whole_cp: float = floor(_cp_accumulator)
		_cp_accumulator -= whole_cp
		GameState.cp += whole_cp
		EventBus.cp_changed.emit(GameState.cp)


## Stream B CP/sec for one country (GDD §1.2B — controlled_pct × country_cp_multiplier). Sector id ignored (legacy API).
func get_sector_stream_b_rate_for_country(country_id: String, _sector_id: String) -> float:
	return _stream_b_rate_for_country(country_id)


func get_income_breakdown() -> Dictionary:
	var base_rate: float = BASE_CP_PER_SEC + adoption_passive_bonus
	var countries: Array[Dictionary] = []
	for country_id in GameState.COUNTRY_IDS:
		var rate: float = _stream_b_rate_for_country(country_id)
		if rate <= 0.001:
			continue
		var c: Dictionary = DataManager.get_country(country_id)
		var name_str: String = str(c.get("name", country_id))
		countries.append({"id": country_id, "name": name_str, "rate": rate, "nodes": 1})
	countries.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		return float(a["rate"]) > float(b["rate"])
	)
	return {"base": base_rate, "countries": countries, "sectors": countries}


func get_drift_multiplier() -> float:
	return 1.0


func get_actual_cost(base_cost: float) -> float:
	var total_upgrades_purchased: int = GameState.upgrades_owned.size()
	return base_cost + float(total_upgrades_purchased * 2)


func get_refund_amount(base_cost: float) -> float:
	return base_cost


func award_burst(amount: float) -> void:
	GameState.cp += amount
	EventBus.cp_changed.emit(GameState.cp)


func award_milestone_cp(type: String) -> void:
	if GameState.starting_country.is_empty():
		return
	var reward: float = 0.0
	match type:
		"sector":
			reward = 5.0
		"country":
			reward = 10.0
		_:
			return
	GameState.cp += reward
	EventBus.cp_changed.emit(GameState.cp)


func _on_burst_collected(amount: float) -> void:
	award_burst(amount)


func _on_country_seeded_changed(country_id: String, is_seeded: bool) -> void:
	if is_seeded:
		award_milestone_cp("country")
