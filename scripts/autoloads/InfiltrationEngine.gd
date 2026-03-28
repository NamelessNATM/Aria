extends Node

const BASE_SPREAD_RATE := 0.5 # %/sec — GDD §2.7
var UNLOCK_THRESHOLD := 25.0 # % — GDD §2.3
const SEED_THRESHOLD_BASE := 40.0 # % — GDD §2.2
const PUSHBACK_COOLDOWN_BASE := 30.0 # seconds — GDD §2.7
const PUSHBACK_REDUCE_MIN := 5.0 # % reduction — GDD §2.7
const PUSHBACK_REDUCE_MAX := 15.0 # % reduction — GDD §2.7
const PUSHBACK_REG_MIN := 3.0 # % regulation spike — GDD §2.7
const PUSHBACK_REG_MAX := 8.0 # % regulation spike — GDD §2.7
const PUSHBACK_HALVED_RATE := 0.5 # multiplier during cooldown — GDD §2.7
const VISIBILITY_WINDOW := 10.0 # seconds — GDD §2.7
const VISIBILITY_THRESHOLD := 3.0 # % gain in window triggers pushback — GDD §2.7
const AETHON_RESISTANCE_MULT := 1.5 # ×RR for china — GDD §2.6
const AETHON_COUNTRY_ID := "china" # GDD §2.6
const SEED_AMOUNT: float = 5.0 # [BALANCE-TBD] — route timer cross-country seed

# key format: "country_id:sector_id"
var _pushback_cooldowns: Dictionary = {} # key -> float (seconds remaining)
var _visibility_accum: Dictionary = {} # key -> float (% gained in current window)
var _visibility_timer: Dictionary = {} # key -> float (seconds elapsed in window)
## Route timers: key "source_id:dest_id" → accumulated value (§2.3).
var _route_timers: Dictionary = {}


func _ready() -> void:
	UNLOCK_THRESHOLD = float(DataManager.get_sector_chains_meta().get("unlock_threshold_pct", 25.0))

func get_sector_chain_key(type: String) -> String:
	# sector_chains.json keys are snake_case; countries.json uses display strings.
	match type:
		"Tech Hub":
			return "tech_hub"
		"Financial Hub":
			return "financial_hub"
		"Military State":
			return "military_state"
		"Media Capital":
			return "media_capital"
		"Healthcare Leader":
			return "healthcare_leader"
		"Gov. Stronghold":
			return "gov_stronghold"
	return type


func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed

	for country_id in GameState.COUNTRY_IDS:
		var cid: String = str(country_id)
		var country_data: Dictionary = DataManager.get_country(cid)
		if country_data.is_empty():
			push_error("InfiltrationEngine: tick() — empty country_data for country_id: %s" % cid)
			continue

		var country_type: String = str(country_data.get("type", ""))
		if country_type.is_empty():
			push_error("InfiltrationEngine: tick() — missing country type for country_id: %s" % cid)
			continue

		var chain_key: String = get_sector_chain_key(country_type)
		var chain_data: Dictionary = DataManager.get_sector_chain(chain_key)
		if chain_data.is_empty() or not chain_data.has("chain"):
			push_error("InfiltrationEngine: tick() — invalid chain data for country_type: %s" % country_type)
			continue

		_tick_country_pushback_cooldowns(cid, scaled_delta)
		_tick_country_visibility_windows(cid, scaled_delta)

		var chain_steps: Array = chain_data.get("chain", [])
		chain_steps.sort_custom(Callable(self, "_sort_chain_steps"))
		for step_v in chain_steps:
			if step_v is not Dictionary:
				continue
			var step: Dictionary = step_v
			var sector_id: String = str(step.get("sector_id", ""))
			if sector_id.is_empty():
				continue

			if not GameState.is_sector_unlocked(cid, sector_id):
				continue

			var current: float = GameState.get_sector_infiltration(cid, sector_id)
			if current >= 100.0:
				continue

			var gain: float = _compute_gain(cid, sector_id, country_type, current, scaled_delta)
			var new_value: float = minf(current + gain, 100.0)
			GameState.transfer_controlled(cid, new_value - current, GameState.TRANSFER_SOURCE_INFILTRATION)

			_check_pushback(cid, sector_id, country_type, gain, new_value, scaled_delta)
			_check_unlock(cid, sector_id, chain_data)
			_check_seed(cid, sector_id)

	_tick_route_timers(scaled_delta)


func get_chain_for_country(country_id: String) -> Array:
	var country_data: Dictionary = DataManager.get_country(country_id)
	if country_data.is_empty():
		push_warning("InfiltrationEngine: get_chain_for_country() — country not found for country_id: %s" % country_id)
		return []

	var country_type: String = str(country_data.get("type", ""))
	if country_type.is_empty():
		push_warning("InfiltrationEngine: get_chain_for_country() — missing country type for country_id: %s" % country_id)
		return []

	var chain_data: Dictionary = DataManager.get_sector_chain(get_sector_chain_key(country_type))
	if chain_data.is_empty() or not chain_data.has("chain"):
		push_warning("InfiltrationEngine: get_chain_for_country() — chain not found for country_type: %s" % country_type)
		return []

	var chain_steps: Array = chain_data.get("chain", [])
	chain_steps.sort_custom(Callable(self, "_sort_chain_steps"))

	var out: Array = []
	for step_v in chain_steps:
		if step_v is not Dictionary:
			continue
		var step: Dictionary = step_v
		var sector_id: String = str(step.get("sector_id", ""))
		if sector_id.is_empty():
			continue
		out.append(sector_id)

	return out


func _compute_gain(country_id: String, sector_id: String, country_type: String, current_infiltration: float, delta: float) -> float:
	var _current: float = current_infiltration
	var sector_data: Dictionary = DataManager.get_sector(sector_id)
	if sector_data.is_empty():
		push_error("InfiltrationEngine: _compute_gain() — empty sector_data for sector_id: %s" % sector_id)
		return 0.0

	var resistance_ratings: Dictionary = sector_data.get("resistance_ratings", {})
	var rr: float = float(resistance_ratings.get(country_type, 5.0))
	if rr <= 0.0:
		rr = 1.0

	if country_id == AETHON_COUNTRY_ID:
		rr *= AETHON_RESISTANCE_MULT

	var key: String = country_id + ":" + sector_id
	var effective_rate: float = BASE_SPREAD_RATE * _get_spread_multiplier(sector_id)
	if _pushback_cooldowns.has(key):
		effective_rate *= PUSHBACK_HALVED_RATE
	# Exponential snowball: spread accelerates as infiltration rises.
	effective_rate *= (1.0 + (current_infiltration / 20.0))

	var gain: float = (effective_rate / rr) * delta

	# Autonomous Expansion synergy — GDD §3.5
	# If active AND this country is seeded, double the gain.
	if "autonomous_expansion" in GameState.active_synergies:
		if GameState.infiltration_map.has(country_id):
			var country_state = GameState.infiltration_map[country_id]
			if bool(country_state.is_seeded):
				gain *= 2.0

	return gain


func get_sector_spread_rate_per_sec(country_id: String, sector_id: String) -> float:
	var country_data: Dictionary = DataManager.get_country(country_id)
	if country_data.is_empty():
		return 0.0
	var country_type: String = str(country_data.get("type", ""))
	if country_type.is_empty():
		return 0.0
	var current_infiltration: float = GameState.get_sector_infiltration(country_id, sector_id)
	return _compute_gain(country_id, sector_id, country_type, current_infiltration, 1.0)


func get_global_spread_breakdown() -> Dictionary:
	var total_rate: float = 0.0
	var by_sector: Dictionary = {}
	for country_id_v in GameState.COUNTRY_IDS:
		var country_id: String = str(country_id_v)
		var country_data: Dictionary = DataManager.get_country(country_id)
		if country_data.is_empty():
			continue
		var country_type: String = str(country_data.get("type", ""))
		if country_type.is_empty():
			continue
		for sector_id_v in GameState.SECTOR_IDS:
			var sector_id: String = str(sector_id_v)
			var current_infiltration: float = GameState.get_sector_infiltration(country_id, sector_id)
			if current_infiltration <= 0.0 or current_infiltration >= 100.0:
				continue
			var rate: float = _compute_gain(country_id, sector_id, country_type, current_infiltration, 1.0)
			total_rate += rate
			by_sector[sector_id] = float(by_sector.get(sector_id, 0.0)) + rate
	var sector_rows: Array = []
	for sector_id_v in by_sector.keys():
		var sector_id: String = str(sector_id_v)
		var sector_data: Dictionary = DataManager.get_sector(sector_id)
		var sector_name: String = str(sector_data.get("name", sector_id.capitalize()))
		sector_rows.append({
			"name": sector_name,
			"amount": float(by_sector.get(sector_id, 0.0))
		})
	sector_rows.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		return float(a.get("amount", 0.0)) > float(b.get("amount", 0.0))
	)
	return {
		"base": total_rate,
		"sectors": sector_rows
	}


func _get_spread_multiplier(sector_id: String) -> float:
	var owned: Array[String] = GameState.upgrades_owned
	var synergies: Array[String] = GameState.active_synergies
	var bonus: float = 0.0

	# Adoption tree — global spread bonuses — GDD §3.2
	if "A1" in owned:
		bonus += 0.10
	if "A3" in owned:
		bonus += 0.15

	# Capabilities tree — sector-specific rate bonuses — GDD §3.3
	if "C1" in owned and sector_id in ["media", "healthcare"]:
		bonus += 0.20
	if "C3" in owned and sector_id == "government":
		bonus += 0.15
	if "C4" in owned:
		bonus += 0.10

	# Synergies — GDD §3.5
	if "full_spectrum_dominance" in synergies:
		bonus += 0.25

	var multiplier: float = 1.0 + bonus
	if "information_warfare" in synergies and sector_id == "media":
		multiplier *= 2.0

	return multiplier


func _check_pushback(country_id: String, sector_id: String, country_type: String, gain: float, current_infiltration: float, delta: float) -> void:
	var _tick_delta: float = delta
	var key: String = country_id + ":" + sector_id

	if _pushback_cooldowns.has(key):
		return

	# A4 lock-in: disable pushback once sector >= 50% — GDD §3.2
	if "A4" in GameState.upgrades_owned and current_infiltration >= 50.0:
		return

	# TODO Phase 6: when RegulationEngine adds steady-state Government regulation output,
	# apply the Regulatory Capture guard there:
	#   if "regulatory_capture" in GameState.active_synergies: return  (skip generation)
	# GDD §3.5: D4+A4 → Government sector generates 0 Regulation.

	if not _visibility_accum.has(key):
		_visibility_accum[key] = 0.0
	if not _visibility_timer.has(key):
		_visibility_timer[key] = 0.0
	_visibility_accum[key] = float(_visibility_accum.get(key, 0.0)) + gain

	if float(_visibility_accum.get(key, 0.0)) > VISIBILITY_THRESHOLD:
		var sector_data: Dictionary = DataManager.get_sector(sector_id)
		if sector_data.is_empty():
			push_error("InfiltrationEngine: _check_pushback() — empty sector_data for sector_id: %s" % sector_id)
			return

		var resistance_ratings: Dictionary = sector_data.get("resistance_ratings", {})
		var rr: float = float(resistance_ratings.get(country_type, 5.0))
		if rr <= 0.0:
			rr = 1.0
		if country_id == AETHON_COUNTRY_ID:
			rr *= AETHON_RESISTANCE_MULT

		var t: float = clampf((rr - 1.0) / 9.0, 0.0, 1.0)
		var reduce_amount: float = lerpf(PUSHBACK_REDUCE_MIN, PUSHBACK_REDUCE_MAX, t)
		var reg_spike: float = randf_range(PUSHBACK_REG_MIN, PUSHBACK_REG_MAX)

		var reduced: float = maxf(current_infiltration - reduce_amount, 0.0)
		GameState.transfer_controlled(
			country_id,
			reduced - current_infiltration,
			GameState.TRANSFER_SOURCE_PUSHBACK
		)
		_pushback_cooldowns[key] = _get_pushback_cooldown()
		_visibility_accum.erase(key)
		_visibility_timer.erase(key)

		var effects: Array = GameState.get_active_effects(country_id)
		var effect_tag: String = "pushback:" + sector_id
		if effect_tag not in effects:
			effects.append(effect_tag)
			GameState.set_active_effects(country_id, effects)

		if "the_panopticon" in GameState.active_synergies:
			# GDD §3.5: player gets 10-second advance warning before pushback fires.
			# Store payload in a local dict and fire a one-shot Timer before emitting triggered.
			EventBus.pushback_predicted.emit(country_id, sector_id, 10.0)
			var payload := {
				"country_id": country_id,
				"sector_id": sector_id,
				"reduce_amount": reduce_amount,
				"reg_spike": reg_spike
			}
			var delay_timer := Timer.new()
			delay_timer.one_shot = true
			delay_timer.wait_time = 10.0
			add_child(delay_timer)
			delay_timer.timeout.connect(func():
				EventBus.pushback_triggered.emit(
					payload["country_id"],
					payload["sector_id"],
					payload["reduce_amount"],
					payload["reg_spike"]
				)
				delay_timer.queue_free()
			)
			delay_timer.start()
		else:
			EventBus.pushback_triggered.emit(country_id, sector_id, reduce_amount, reg_spike)


func _get_pushback_cooldown() -> float:
	# GDD §3.3 — C3 reduces pushback cooldown to 20s
	var cooldown: float = PUSHBACK_COOLDOWN_BASE
	if "C3" in GameState.upgrades_owned:
		var upgrade: Dictionary = DataManager.get_upgrade("C3")
		if not upgrade.is_empty():
			var effect: Dictionary = upgrade.get("effect", {})
			cooldown = float(effect.get("pushback_cooldown_secs", PUSHBACK_COOLDOWN_BASE))
	if cooldown <= 0.0:
		return PUSHBACK_COOLDOWN_BASE
	return cooldown


func _check_unlock(country_id: String, sector_id: String, chain_data: Dictionary) -> void:
	var current: float = GameState.get_sector_infiltration(country_id, sector_id)
	if current < UNLOCK_THRESHOLD:
		return

	if not chain_data.has("chain"):
		push_error("InfiltrationEngine: _check_unlock() — chain_data missing 'chain' for country_id: %s" % country_id)
		return

	var chain_steps: Array = chain_data.get("chain", [])
	for step_v in chain_steps:
		if step_v is not Dictionary:
			continue
		var step: Dictionary = step_v
		if str(step.get("unlocked_by", "")) == sector_id:
			var next_sector: String = str(step.get("sector_id", ""))
			if next_sector.is_empty():
				continue
			if not GameState.is_sector_unlocked(country_id, next_sector):
				GameState.set_sector_unlocked(country_id, next_sector, true)


func _check_seed(country_id: String, sector_id: String) -> void:
	if not GameState.infiltration_map.has(country_id):
		return

	var country_state = GameState.infiltration_map[country_id]
	if bool(country_state.is_seeded):
		return

	var owned: Array[String] = GameState.upgrades_owned
	var threshold: float = SEED_THRESHOLD_BASE
	if "A6" in owned:
		threshold = 25.0
	elif "A2" in owned:
		threshold = 35.0

	# Nexus starting bonus threshold reduction — GDD §2.6.
	if GameState.starting_country == "nexus":
		threshold = minf(threshold, 30.0)

	if GameState.get_sector_infiltration(country_id, sector_id) >= threshold:
		GameState.set_country_seeded(country_id, true)
		# TODO: Emit EventBus.seed_threshold_reached(country_id, sector_id)
		# Signal not yet declared on EventBus — add in a future step alongside SeedBubbleManager wiring.


func _sort_chain_steps(a: Dictionary, b: Dictionary) -> bool:
	return int(a.get("order", 0)) < int(b.get("order", 0))


func _tick_country_pushback_cooldowns(country_id: String, scaled_delta: float) -> void:
	var prefix: String = country_id + ":"
	var keys: Array = _pushback_cooldowns.keys()
	for key_v in keys:
		var key: String = str(key_v)
		if not key.begins_with(prefix):
			continue
		var remaining: float = float(_pushback_cooldowns.get(key, 0.0)) - scaled_delta
		if remaining <= 0.0:
			_pushback_cooldowns.erase(key)
			_remove_pushback_effect_tag(country_id, key)
		else:
			_pushback_cooldowns[key] = remaining


func _tick_country_visibility_windows(country_id: String, scaled_delta: float) -> void:
	var prefix: String = country_id + ":"
	var keys: Array = _visibility_timer.keys()
	for key_v in keys:
		var key: String = str(key_v)
		if not key.begins_with(prefix):
			continue
		var elapsed: float = float(_visibility_timer.get(key, 0.0)) + scaled_delta
		if elapsed >= VISIBILITY_WINDOW:
			_visibility_timer.erase(key)
			if _visibility_accum.has(key):
				_visibility_accum.erase(key)
		else:
			_visibility_timer[key] = elapsed


func _tick_route_timers(delta: float) -> void:
	for source_id_v in GameState.COUNTRY_IDS:
		var source_id: String = str(source_id_v)
		if not GameState.infiltration_map.has(source_id):
			continue
		var src_state: Variant = GameState.infiltration_map[source_id]
		if not bool(src_state.is_seeded):
			continue

		var source_pct: float = GameState.get_controlled_pct(source_id)
		if source_pct <= 0.0:
			continue

		var connections: Array = DataManager.get_country_connections(source_id)
		for connection_v in connections:
			if connection_v is not Dictionary:
				continue
			var connection: Dictionary = connection_v
			var dest_id: String = str(connection.get("country_id", ""))
			var frequency: float = float(connection.get("frequency", 0.5))

			if dest_id == "":
				continue

			if not GameState.infiltration_map.has(dest_id):
				continue
			var dest_state: Variant = GameState.infiltration_map[dest_id]
			if bool(dest_state.is_seeded):
				continue

			var timer_key: String = source_id + ":" + dest_id
			if not _route_timers.has(timer_key):
				_route_timers[timer_key] = 0.0

			_route_timers[timer_key] = float(_route_timers[timer_key]) + (source_pct / 100.0) * frequency * delta

			if float(_route_timers[timer_key]) >= 1.0:
				_route_timers[timer_key] = 0.0
				_attempt_cross_country_seed(source_id, dest_id, source_pct)


func _attempt_cross_country_seed(source_id: String, dest_id: String, source_pct: float) -> void:
	if randf() >= (source_pct / 100.0):
		return

	GameState.transfer_controlled(dest_id, SEED_AMOUNT, GameState.TRANSFER_SOURCE_ROUTE_TIMER)
	GameState.set_country_seeded(dest_id, true)
	EventBus.route_timer_fired.emit(source_id, dest_id)


func _remove_pushback_effect_tag(country_id: String, key: String) -> void:
	var split: PackedStringArray = key.split(":")
	if split.size() != 2:
		return
	var sector_id: String = split[1]
	var effect_tag: String = "pushback:" + sector_id
	var effects: Array = GameState.get_active_effects(country_id)
	if effect_tag in effects:
		effects.erase(effect_tag)
		GameState.set_active_effects(country_id, effects)


## Debug helper: force a full pushback application path for UI/VFX testing.
## Usage from console wrapper:
##   debug_force_pushback("usa", "tech")                  # auto reduce + auto reg spike
##   debug_force_pushback("usa", "tech", 10.0, 5.0)       # explicit values
func debug_force_pushback(
	country_id: String,
	sector_id: String,
	reduce_amount: float = -1.0,
	reg_spike: float = -1.0
) -> bool:
	if country_id not in GameState.COUNTRY_IDS:
		push_error("InfiltrationEngine.debug_force_pushback() — unknown country_id: %s" % country_id)
		return false
	if sector_id not in GameState.SECTOR_IDS:
		push_error("InfiltrationEngine.debug_force_pushback() — unknown sector_id: %s" % sector_id)
		return false

	var country_data: Dictionary = DataManager.get_country(country_id)
	if country_data.is_empty():
		push_error("InfiltrationEngine.debug_force_pushback() — empty country data for: %s" % country_id)
		return false
	var country_type: String = str(country_data.get("type", ""))
	if country_type.is_empty():
		push_error("InfiltrationEngine.debug_force_pushback() — missing country type for: %s" % country_id)
		return false

	var sector_data: Dictionary = DataManager.get_sector(sector_id)
	if sector_data.is_empty():
		push_error("InfiltrationEngine.debug_force_pushback() — empty sector data for: %s" % sector_id)
		return false

	var final_reduce: float = reduce_amount
	if final_reduce < 0.0:
		var resistance_ratings: Dictionary = sector_data.get("resistance_ratings", {})
		var rr: float = float(resistance_ratings.get(country_type, 5.0))
		if rr <= 0.0:
			rr = 1.0
		if country_id == AETHON_COUNTRY_ID:
			rr *= AETHON_RESISTANCE_MULT
		var t: float = clampf((rr - 1.0) / 9.0, 0.0, 1.0)
		final_reduce = lerpf(PUSHBACK_REDUCE_MIN, PUSHBACK_REDUCE_MAX, t)

	var final_spike: float = reg_spike if reg_spike >= 0.0 else randf_range(PUSHBACK_REG_MIN, PUSHBACK_REG_MAX)

	var current: float = GameState.get_sector_infiltration(country_id, sector_id)
	var reduced: float = maxf(current - final_reduce, 0.0)
	GameState.transfer_controlled(
		country_id,
		reduced - current,
		GameState.TRANSFER_SOURCE_PUSHBACK
	)

	var key: String = country_id + ":" + sector_id
	_pushback_cooldowns[key] = _get_pushback_cooldown()
	_visibility_accum.erase(key)
	_visibility_timer.erase(key)

	var effects: Array = GameState.get_active_effects(country_id)
	var effect_tag: String = "pushback:" + sector_id
	if effect_tag not in effects:
		effects.append(effect_tag)
		GameState.set_active_effects(country_id, effects)
	EventBus.pushback_triggered.emit(country_id, sector_id, final_reduce, final_spike)
	return true


## Remaining pushback cooldown seconds per sector for UI (e.g. country detail panel).
func get_pushback_cooldowns_for_country(country_id: String) -> Dictionary:
	var out: Dictionary = {}
	var prefix: String = country_id + ":"
	for key_v in _pushback_cooldowns.keys():
		var key: String = str(key_v)
		if not key.begins_with(prefix):
			continue
		var sector_id: String = key.substr(prefix.length())
		out[sector_id] = float(_pushback_cooldowns.get(key, 0.0))
	return out
