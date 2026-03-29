extends RefCounted
class_name WorldMapCelebrationPushback
## §2.3 pushback timer stub + 100% celebration stepping (GDD §2.8).

const _CountryMapVisualState := preload("res://scenes/world_map/CountryMapVisualState.gd")
const _WorldMapCelebrationFX := preload("res://scenes/world_map/WorldMapCelebrationFX.gd")

const PUSHBACK_VISUAL_DURATION_SEC := 5.0

var pushback_remaining_sec: Dictionary = {}
var celebration_done: Dictionary = {}
## country_id -> { "fill_t": float, "particles": Array }
var celebration_states: Dictionary = {}
var prev_controlled_pct: Dictionary = {}


## Cleared when WorldMap enters the tree (new scene instance). Not tied to GameState reset (out of file scope).
func reset_session() -> void:
	celebration_done.clear()
	celebration_states.clear()
	pushback_remaining_sec.clear()
	prev_controlled_pct.clear()


func on_adversary_action_fired(country_id: String, _action_id: String) -> void:
	# TODO: replace with canonical action_id allowlist from world_responses.json
	pushback_remaining_sec[country_id] = PUSHBACK_VISUAL_DURATION_SEC


func step_pushback(delta: float) -> bool:
	if pushback_remaining_sec.is_empty():
		return false
	var changed := false
	var keys: Array = pushback_remaining_sec.keys()
	for k: Variant in keys:
		var cid: String = str(k)
		var t: float = float(pushback_remaining_sec[cid]) - delta
		if t <= 0.0:
			pushback_remaining_sec.erase(cid)
		else:
			pushback_remaining_sec[cid] = t
		changed = true
	return changed


func step_celebrations(delta: float) -> bool:
	if celebration_states.is_empty():
		return false
	var changed := false
	var keys: Array = celebration_states.keys()
	for k: Variant in keys:
		var cid: String = str(k)
		var st: Dictionary = celebration_states[cid] as Dictionary
		var fill_t: float = float(st.get("fill_t", 0.0))
		if fill_t < 1.0:
			st["fill_t"] = minf(1.0, fill_t + delta / _CountryMapVisualState.CELEBRATION_FILL_SEC)
			changed = true
		var particles: Array = st.get("particles", []) as Array
		if not particles.is_empty():
			_WorldMapCelebrationFX.step_particles(particles, delta)
			var kept: Array = []
			for p_variant: Variant in particles:
				if typeof(p_variant) != TYPE_DICTIONARY:
					continue
				var p: Dictionary = p_variant
				if float(p.get("age", 0.0)) < _WorldMapCelebrationFX.PARTICLE_DURATION:
					kept.append(p)
			st["particles"] = kept
			changed = true
		if float(st.get("fill_t", 0.0)) >= 1.0 and (st.get("particles", []) as Array).is_empty():
			celebration_states.erase(cid)
			changed = true
	return changed


func after_poll_country(
	country_id: String, pct_now: float, canvas_size: Vector2
) -> bool:
	var prev_pct: float = float(prev_controlled_pct.get(country_id, -1.0))
	var eff_prev: float = prev_pct if prev_pct >= 0.0 else 0.0
	var triggered := false
	if pct_now >= 100.0 and not bool(celebration_done.get(country_id, false)) and eff_prev < 100.0:
		celebration_done[country_id] = true
		var centroid: Vector2 = _WorldMapCelebrationFX.polygon_centroid_data_space(country_id)
		var parts: Array = _WorldMapCelebrationFX.build_particle_states(
			centroid, canvas_size, country_id
		)
		celebration_states[country_id] = {"fill_t": 0.0, "particles": parts}
		triggered = true
	prev_controlled_pct[country_id] = pct_now
	return triggered


func get_celebration_fill_t() -> Dictionary:
	var out: Dictionary = {}
	for k: Variant in celebration_states:
		var cid: String = str(k)
		var st: Dictionary = celebration_states[cid] as Dictionary
		out[cid] = float(st.get("fill_t", 0.0))
	return out


func get_celebration_particles_by_country() -> Dictionary:
	var out: Dictionary = {}
	for k: Variant in celebration_states:
		var cid: String = str(k)
		var st: Dictionary = celebration_states[cid] as Dictionary
		out[cid] = st.get("particles", [])
	return out
