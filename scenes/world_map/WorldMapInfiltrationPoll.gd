extends RefCounted
class_name WorldMapInfiltrationPoll
## Dot counts + tier/dot-colour cache for §2.3 (mutates caller-owned dictionaries).
## Two-layer system: spread_pct → dots_spread_lit (cyan), controlled_pct → dots_controlled_lit (purple).
## Pushback/red applies to controlled layer only (peak_controlled_pct overshoot).

const _CountryMapVisualState := preload("res://scenes/world_map/CountryMapVisualState.gd")
const _CelebrationPushback := preload("res://scenes/world_map/WorldMapCelebrationPushback.gd")

func poll_lit_and_celebration(
	dot_pools: Dictionary,
	dots_spread_lit: Dictionary,
	dots_controlled_lit: Dictionary,
	dots_pushback: Dictionary,
	canvas_size: Vector2,
	celeb: _CelebrationPushback
) -> bool:
	var next_spread: Dictionary = {}
	var next_controlled: Dictionary = {}
	for country_id: Variant in dot_pools:
		var cid: String = str(country_id)
		var state: Dictionary = GameState.infiltration_map.get(cid, {})
		var pool_size: int = (dot_pools[cid] as Dictionary)["pool"].size()

		# Spread layer
		var spread_pct: float = float(state.get("spread_pct", 0.0))
		var spread_lit: int = clampi(
			int(floor(spread_pct / 100.0 * float(pool_size))),
			0, pool_size
		)
		next_spread[cid] = spread_lit

		# Controlled layer
		var controlled_pct: float = float(state.get("controlled_pct", 0.0))
		var controlled_lit: int = clampi(
			int(floor(controlled_pct / 100.0 * float(pool_size))),
			0, pool_size
		)
		next_controlled[cid] = controlled_lit

		# Peak / pushback on controlled layer
		var peak_c: float = float(state.get("peak_controlled_pct", 0.0))
		if controlled_pct > peak_c:
			peak_c = controlled_pct
			GameState.infiltration_map[cid]["peak_controlled_pct"] = peak_c
		var peak_c_lit: int = clampi(
			int(floor(peak_c / 100.0 * float(pool_size))),
			0, pool_size
		)
		var red_c: int = clampi(peak_c_lit - controlled_lit, 0, pool_size - controlled_lit)

		# Peak / pushback on spread layer
		var peak_s: float = float(state.get("peak_spread_pct", 0.0))
		if spread_pct > peak_s:
			peak_s = spread_pct
			GameState.infiltration_map[cid]["peak_spread_pct"] = peak_s
		var peak_s_lit: int = clampi(
			int(floor(peak_s / 100.0 * float(pool_size))),
			0, pool_size
		)
		var red_s: int = clampi(peak_s_lit - spread_lit, 0, pool_size - spread_lit)

		# Combined pushback: controlled red takes priority, otherwise spread red
		dots_pushback[cid] = red_c if red_c > 0 else red_s

	var any_changed := false
	for country_id: Variant in next_spread:
		var cid: String = str(country_id)
		var new_spread: int = int(next_spread[cid])
		var new_controlled: int = int(next_controlled[cid])
		if new_spread != int(dots_spread_lit.get(cid, -1)):
			any_changed = true
		if new_controlled != int(dots_controlled_lit.get(cid, -1)):
			any_changed = true
		dots_spread_lit[cid] = new_spread
		dots_controlled_lit[cid] = new_controlled

		var state2: Dictionary = GameState.infiltration_map.get(cid, {})
		var pct_now: float = float(state2.get("controlled_pct", 0.0))
		if celeb.after_poll_country(cid, pct_now, canvas_size):
			any_changed = true

	return any_changed

func refresh_tiers_and_dot_colours(
	dot_pools: Dictionary,
	country_tiers: Dictionary,
	dots_lit_colours: Dictionary,
	dots_pushback: Dictionary,
	any_tier_pulses: bool
) -> Dictionary:
	if dot_pools.is_empty():
		return {"changed": false, "pulse_any": any_tier_pulses}
	var changed := false
	var pulse_any := false
	for country_id: Variant in dot_pools:
		var cid: String = str(country_id)
		var state: Dictionary = GameState.infiltration_map.get(cid, {})
		var tier: int = int(_CountryMapVisualState.tier_from_infiltration_state(state))
		if int(country_tiers.get(cid, -1)) != tier:
			country_tiers[cid] = tier
			changed = true
		var period: float = _CountryMapVisualState.pulse_period_seconds(tier)
		if period > 0.0001:
			pulse_any = true
		var push_active: bool = int(dots_pushback.get(cid, 0)) > 0
		var dot_col: Color = (
			_CountryMapVisualState.COLOUR_DOT_PUSHBACK
			if push_active
			else _CountryMapVisualState.COLOUR_DOT_ARIA
		)
		if dots_lit_colours.get(cid, Color.TRANSPARENT) != dot_col:
			dots_lit_colours[cid] = dot_col
			changed = true
	if any_tier_pulses != pulse_any:
		changed = true
	return {"changed": changed, "pulse_any": pulse_any}
