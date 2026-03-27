extends Node

## ToneEngine — GDD §7.2
## Derives ARIA's tone stage from GameState.global_influence.
## On every stage change:
##   1. Writes to GameState.tone_stage  (setter auto-emits tone_stage_changed)
##   2. Emits EventBus.tone_changed     (bus-wide notification for UI / listeners)
##   3. Calls UIThemeManager.update_stage()
## C6 boost: shifts stage forward by 1 for 60 seconds then reverts. GDD §7.2.
## tick() must be called each frame by WorldMap._process() — no _process() here.

# ── Constants ─────────────────────────────────────────────────────────────────
## Lower-bound GI value for each stage. Index 0 → Stage 1. GDD §7.2.
const STAGE_GI_FLOORS: Array[float] = [0.0, 20.0, 40.0, 70.0, 90.0]

## C6 boost magnitude and duration. GDD §7.2 — C6 Reconciliation note.
const C6_BOOST_STAGES: int = 1
const C6_BOOST_DURATION: float = 60.0

# ── State ──────────────────────────────────────────────────────────────────────
var _c6_boost_active: bool = false
var _c6_boost_timer: float = 0.0

# ── Lifecycle ─────────────────────────────────────────────────────────────────
func _ready() -> void:
	GameState.global_influence_changed.connect(_on_global_influence_changed)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)

# ── Public API ────────────────────────────────────────────────────────────────

## Returns the GI-derived base stage (1–5) for a given GI value.
## Pure function — no side effects. Thresholds from GDD §7.2.
func get_stage_for_gi(gi: float) -> int:
	for i in range(STAGE_GI_FLOORS.size() - 1, -1, -1):
		if gi >= STAGE_GI_FLOORS[i]:
			return i + 1
	return 1

## Returns the currently active tone stage (includes any live C6 boost offset).
func get_current_stage() -> int:
	return GameState.tone_stage

## Unified ARIA text gateway. All callers use this — never index data files directly.
##
## Key namespaces:
##   "upgrade:<id>"         → DataManager.get_aria_voice(id, stage)
##   "event:<id>"           → event.aria_comments[stage - 1]
##   "countermeasure:<id>"  → countermeasure.aria_descriptions[stage - 1]
##
## stage = 0 (default) → substitutes get_current_stage() automatically.
## Returns "" and pushes an error on any missing key or out-of-bounds access.
func get_aria_text(key: String, stage: int = 0) -> String:
	var resolved_stage: int = stage if stage > 0 else get_current_stage()
	resolved_stage = clampi(resolved_stage, 1, 5)
	var idx: int = resolved_stage - 1

	if key.begins_with("upgrade:"):
		return DataManager.get_aria_voice(key.substr(8), resolved_stage)

	elif key.begins_with("event:"):
		var id := key.substr(6)
		var ev := DataManager.get_event(id)
		if ev.is_empty():
			return ""
		var comments: Variant = ev.get("aria_comments", null)
		if comments == null or not comments is Array:
			push_error("ToneEngine.get_aria_text — no aria_comments on event '%s'" % id)
			return ""
		var arr := comments as Array
		if idx >= arr.size():
			push_error("ToneEngine.get_aria_text — aria_comments out of range for event '%s' stage %d" % [id, resolved_stage])
			return ""
		return str(arr[idx])

	elif key.begins_with("countermeasure:"):
		var id := key.substr(15)
		var cm := DataManager.get_countermeasure(id)
		if cm.is_empty():
			return ""
		var descs: Variant = cm.get("aria_descriptions", null)
		if descs == null or not descs is Array:
			push_error("ToneEngine.get_aria_text — no aria_descriptions on countermeasure '%s'" % id)
			return ""
		var arr := descs as Array
		if idx >= arr.size():
			push_error("ToneEngine.get_aria_text — aria_descriptions out of range for countermeasure '%s' stage %d" % [id, resolved_stage])
			return ""
		return str(arr[idx])

	push_error("ToneEngine.get_aria_text — unrecognised key namespace: '%s'" % key)
	return ""

## Advances the C6 boost countdown. Called every frame by WorldMap._process().
func tick(delta: float) -> void:
	if not _c6_boost_active:
		return
	_c6_boost_timer -= delta
	if _c6_boost_timer <= 0.0:
		_c6_boost_active = false
		_c6_boost_timer = 0.0
		_evaluate_stage()

# ── Private ───────────────────────────────────────────────────────────────────

func _evaluate_stage() -> void:
	var base_stage: int = get_stage_for_gi(GameState.global_influence)
	var effective_stage: int = clampi(
		base_stage + (C6_BOOST_STAGES if _c6_boost_active else 0),
		1, 5
	)
	if effective_stage == GameState.tone_stage:
		return
	var previous_stage: int = GameState.tone_stage
	var event_id: String = "stage_transition_" + str(previous_stage) + "_to_" + str(effective_stage)
	var data: Dictionary = DataManager.get_narrative_event(event_id)
	if not data.is_empty() and data.has("text"):
		EventBus.status_bar_text_requested.emit(
			str(data["text"]),
			float(data.get("display_seconds", 6.0))
		)
	GameState.tone_stage = effective_stage
	EventBus.tone_changed.emit(effective_stage)
	EventBus.tone_stage_changed.emit(previous_stage, effective_stage)
	UIThemeManager.update_stage(effective_stage)

func _on_global_influence_changed(_new_gi: float) -> void:
	_evaluate_stage()

func _on_upgrade_purchased(id: String) -> void:
	if id != "C6":
		return
	_c6_boost_active = true
	_c6_boost_timer = C6_BOOST_DURATION
	_evaluate_stage()
