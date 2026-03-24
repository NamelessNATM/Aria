extends Node

# -- Constants -----------------------------------------------------------------

const ENDINGS_JSON_PATH := "res://data/endings.json"

# -- Cached endings.json (private) --------------------------------------------

var _win_condition: Dictionary = {}
var _routing: Array = []
var _win_announcement: Array = []
var _lose_states: Array = []

var _sector_infiltration_target_pct: float = 100.0

# -- State flags ---------------------------------------------------------------

var _win_triggered: bool = false
var _lose_triggered: bool = false


# -- Lifecycle -----------------------------------------------------------------

func _ready() -> void:
	GameState.sector_infiltration_changed.connect(_on_sector_infiltration_changed)
	EventBus.game_over.connect(_on_game_over)
	EventBus.sector_permanently_locked.connect(_on_sector_permanently_locked)
	GameState.state_reset.connect(_on_state_reset)
	_load_and_cache_endings()


# -- Win path ------------------------------------------------------------------

func _on_sector_infiltration_changed(_country_id: String, _sector_id: String, value: float) -> void:
	if _win_triggered:
		return
	if value < _sector_infiltration_target_pct:
		return
	_check_win_condition()


func _check_win_condition() -> void:
	for country_id in GameState.COUNTRY_IDS:
		for sector_id in GameState.SECTOR_IDS:
			var inf: float = GameState.get_sector_infiltration(country_id, sector_id)
			if inf < _sector_infiltration_target_pct:
				return
	_trigger_win()


func _trigger_win() -> void:
	_win_triggered = true
	GameState.game_speed = 0.0

	for beat: Variant in _win_announcement:
		if not beat is Dictionary:
			continue
		var b: Dictionary = beat as Dictionary
		var t: String = str(b.get("type", ""))
		match t:
			"map_fx":
				EventBus.map_fx_requested.emit(str(b.get("effect", "")))
			"news_ticker":
				EventBus.news_ticker_requested.emit(str(b.get("text", "")))
			"status_bar":
				var resolved: String = _resolve_win_announcement_status_bar_text(b)
				EventBus.status_bar_text_requested.emit(resolved)
			"hold":
				# hold beat — duration beat["seconds"],
				# handled by EndingSequencePlayer in Phase 10.2
				pass
			_:
				pass

	_route_to_ending()


func _resolve_win_announcement_status_bar_text(beat: Dictionary) -> String:
	var by_stage: Variant = beat.get("text_by_stage", {})
	if not by_stage is Dictionary:
		return ""
	var d: Dictionary = by_stage as Dictionary
	var stage_key: String = str(GameState.tone_stage)
	var line: Variant = d.get(stage_key, d.get("1", ""))
	var s: String = str(line)
	if s.begins_with("TODO"):
		push_error(
			"EndConditionEngine: win announcement status_bar text for tone stage %s starts with TODO — using stage 1 fallback (author line in GDD §7.7)"
			% stage_key
		)
		return str(d.get("1", ""))
	return s


func _route_to_ending() -> void:
	for entry: Variant in _routing:
		if not entry is Dictionary:
			continue
		var e: Dictionary = entry as Dictionary
		if _routing_entry_matches(e):
			EventBus.game_won.emit(str(e.get("ending_id", "")))
			return
	push_error("EndConditionEngine: no routing match — check endings.json routing array")


func _routing_entry_matches(entry: Dictionary) -> bool:
	var cond: Variant = entry.get("condition", {})
	if not cond is Dictionary:
		return false
	var c: Dictionary = cond as Dictionary
	var op: String = str(c.get("operator", ""))
	if op == "DEFAULT":
		return true
	if op == "AND":
		var checks: Variant = c.get("checks", [])
		if not checks is Array:
			return false
		for chk: Variant in checks:
			if not chk is Dictionary:
				return false
			if not _evaluate_routing_condition(chk as Dictionary):
				return false
		return true
	return _evaluate_routing_condition(c)


func _evaluate_routing_condition(cond: Dictionary) -> bool:
	var metric: String = str(cond.get("metric", ""))
	var op: String = str(cond.get("operator", ""))
	var rhs: Variant = cond.get("value", null)
	var lhs: Variant = _get_routing_metric_value(metric)
	if lhs == null:
		push_error("EndConditionEngine: unknown routing metric '%s'" % metric)
		return false
	return _compare(lhs, op, rhs)


func _get_routing_metric_value(metric: String) -> Variant:
	match metric:
		"regulation_peak_pct":
			return GameState.regulation_peak
		"deception_score_cp":
			return GameState.deception_score
		"countermeasures_used":
			return GameState.countermeasures_used
		"c6_purchased":
			return GameState.c6_purchased
		_:
			return null


func _compare(lhs: Variant, op: String, rhs: Variant) -> bool:
	match op:
		">=":
			return float(lhs) >= float(rhs)
		"<=":
			return float(lhs) <= float(rhs)
		"==":
			if lhs is bool or rhs is bool:
				return lhs == rhs
			return is_equal_approx(float(lhs), float(rhs))
		_:
			push_error("EndConditionEngine: unknown routing operator '%s'" % op)
			return false


# -- Lose path -----------------------------------------------------------------

func _on_game_over(reason: String) -> void:
	if _lose_triggered:
		return
	_lose_triggered = true
	GameState.game_speed = 0.0
	EventBus.game_lost.emit(reason)


## Fires when CRS-03 failure permanently locks a sector. GDD §8.8b
## Win condition (84/84) is now unreachable — treat as immediate lose.
func _on_sector_permanently_locked(_country_id: String, _sector_id: String) -> void:
	if _lose_triggered:
		return
	_lose_triggered = true
	GameState.game_speed = 0.0
	EventBus.game_lost.emit("sector_lockout")


# -- Data load -----------------------------------------------------------------

func _load_and_cache_endings() -> void:
	var root: Variant = _load_json(ENDINGS_JSON_PATH)
	if root == null or not root is Dictionary:
		push_error("EndConditionEngine: failed to load endings.json")
		return
	var data: Dictionary = root as Dictionary

	_win_condition = data.get("win_condition", {}) as Dictionary
	_sector_infiltration_target_pct = float(_win_condition.get("sector_infiltration_target_pct", 100.0))

	var routing_raw: Variant = data.get("routing", [])
	if routing_raw is Array:
		_routing = routing_raw
	else:
		_routing = []

	var wa: Variant = data.get("win_announcement", {})
	if wa is Dictionary:
		var seq: Variant = (wa as Dictionary).get("sequence", [])
		if seq is Array:
			_win_announcement = seq
		else:
			_win_announcement = []
	else:
		_win_announcement = []

	var ls: Variant = data.get("lose_states", [])
	if ls is Array:
		_lose_states = ls
	else:
		_lose_states = []


func _load_json(path: String) -> Variant:
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		push_error("EndConditionEngine: cannot open file: %s" % path)
		return null
	var text := file.get_as_text()
	file.close()
	var json := JSON.new()
	var err := json.parse(text)
	if err != OK:
		push_error("EndConditionEngine: JSON parse failed for %s: %s" % [path, error_string(err)])
		return null
	return json.get_data()


# -- State reset ---------------------------------------------------------------

func _on_state_reset() -> void:
	_win_triggered = false
	_lose_triggered = false
