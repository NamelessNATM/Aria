extends RefCounted
class_name WorldMapInfiltrationPoll
## Dot counts + tier/dot-colour cache for §2.3 (mutates caller-owned dictionaries).

const _CountryMapVisualState := preload("res://scenes/world_map/CountryMapVisualState.gd")
const _CelebrationPushback := preload("res://scenes/world_map/WorldMapCelebrationPushback.gd")


func poll_lit_and_celebration(
	dot_pools: Dictionary,
	dots_lit: Dictionary,
	dots_pushback: Dictionary,
	canvas_size: Vector2,
	celeb: _CelebrationPushback
) -> bool:
	var next_lit: Dictionary = {}
	for country_id: Variant in dot_pools:
		var cid: String = str(country_id)
		var state: Dictionary = GameState.infiltration_map.get(cid, {})
		var controlled_pct: float = float(state.get("controlled_pct", 0.0))
		var pool_size: int = (dot_pools[cid] as Dictionary)["pool"].size()
		var lit: int = clampi(
			int(floor(controlled_pct / 100.0 * float(pool_size))),
			0, pool_size
		)
		next_lit[cid] = lit
		var peak: float = float(state.get("peak_controlled_pct", 0.0))
		if controlled_pct > peak:
			peak = controlled_pct
			GameState.infiltration_map[cid]["peak_controlled_pct"] = peak
		var peak_lit: int = clampi(
			int(floor(peak / 100.0 * float(pool_size))),
			0, pool_size
		)
		var red: int = clampi(peak_lit - lit, 0, pool_size - lit)
		dots_pushback[cid] = red
	var any_changed := false
	for country_id: Variant in next_lit:
		var cid: String = str(country_id)
		var new_lit: int = int(next_lit[cid])
		var prev_lit: int = int(dots_lit.get(cid, -1))
		if new_lit != prev_lit:
			any_changed = true
		dots_lit[cid] = new_lit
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
