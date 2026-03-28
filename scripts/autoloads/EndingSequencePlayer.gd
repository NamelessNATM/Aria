extends Node

# -- Constants -----------------------------------------------------------------

const ENDINGS_JSON_PATH := "res://data/endings.json"

# -- Cached endings.json (private) --------------------------------------------

var _endings: Array = []
var _lose_states: Array = []
var _score_bonuses: Dictionary = {}
var _current_ending_id: String = ""
var _pending_aria_line: String = ""

# -- Lifecycle -----------------------------------------------------------------

func _ready() -> void:
	_load_and_cache_endings()
	EventBus.game_won.connect(_on_game_won)
	EventBus.game_lost.connect(_on_game_lost)
	GameState.state_reset.connect(_on_state_reset)


func _load_and_cache_endings() -> void:
	var root: Variant = _load_json(ENDINGS_JSON_PATH)
	if root == null or not root is Dictionary:
		push_error("EndingSequencePlayer: failed to load endings.json")
		return
	var data: Dictionary = root as Dictionary

	var endings_raw: Variant = data.get("endings", [])
	if endings_raw is Array:
		_endings = endings_raw as Array
	else:
		_endings = []

	var lose_raw: Variant = data.get("lose_states", [])
	if lose_raw is Array:
		_lose_states = lose_raw as Array
	else:
		_lose_states = []

	var sbr: Variant = data.get("score_bonuses_reference", {})
	if sbr is Dictionary:
		_score_bonuses = sbr as Dictionary
	else:
		_score_bonuses = {}


# -- Score & rating (GDD §12.2) ------------------------------------------------

func _calculate_score(ending_id: String) -> int:
	var base: float = 10000.0
	var speed_multiplier: float = 1.0 + max(0.0, (3600.0 - GameState.run_time) / 3600.0)
	var regulation_multiplier: float = 1.0 + max(0.0, (75.0 - GameState.regulation_peak) / 75.0)
	var difficulty_multiplier: float
	match GameState.difficulty:
		0:
			difficulty_multiplier = 1.0
		1:
			difficulty_multiplier = 1.75
		2:
			difficulty_multiplier = 2.75
		_:
			difficulty_multiplier = 1.0
	var ending_bonus: float = float(_score_bonuses.get(ending_id, 0.0))
	return int(round(
		base * speed_multiplier * regulation_multiplier * difficulty_multiplier * ending_bonus
	))


func _calculate_rating(score: int, difficulty: int) -> int:
	match difficulty:
		0:
			if score >= 22000:
				return 3
			if score >= 12000:
				return 2
			if score >= 5000:
				return 1
			return 0
		1:
			if score >= 38000:
				return 3
			if score >= 20000:
				return 2
			if score >= 8000:
				return 1
			return 0
		2:
			if score >= 55000:
				return 3
			if score >= 30000:
				return 2
			if score >= 12000:
				return 1
			return 0
		_:
			return 0


# -- Sequence playback ---------------------------------------------------------

func _play_sequence(sequence: Array) -> void:
	_pending_aria_line = ""
	for beat_raw: Variant in sequence:
		if not beat_raw is Dictionary:
			continue
		var beat: Dictionary = beat_raw as Dictionary
		var beat_type: String = str(beat.get("type", ""))
		match beat_type:
			"map_fx":
				EventBus.map_fx_requested.emit(str(beat.get("effect", "")))
			"hold":
				await get_tree().create_timer(float(beat.get("seconds", 1.0))).timeout
			"status_bar":
				var text_sb: String = _resolve_stage_text(beat)
				if not text_sb.is_empty():
					EventBus.status_bar_text_requested.emit(text_sb)
			"news_ticker":
				EventBus.news_ticker_requested.emit(str(beat.get("text", "")))
			"status_bar_pre_stats":
				var text_pre: String = _resolve_stage_text(beat)
				if not text_pre.is_empty():
					EventBus.status_bar_text_requested.emit(text_pre)
				_pending_aria_line = text_pre
			"defeat_screen":
				EventBus.ending_defeat_screen_requested.emit(beat)
				await EventBus.ending_beat_acknowledged
			"stats_screen":
				var score: int = _calculate_score(_current_ending_id)
				var rating: int = _calculate_rating(score, GameState.difficulty)
				var payload: Dictionary = _build_stats_payload(score, rating, beat)
				EventBus.ending_stats_screen_requested.emit(payload)
			"title_card":
				EventBus.ending_title_card_requested.emit(beat)
				push_warning(
					"EndingSequencePlayer: title_card beat emitted — visual not yet implemented (Phase 11+)"
				)
			"terminal":
				EventBus.ending_terminal_requested.emit(beat)
				push_warning(
					"EndingSequencePlayer: terminal beat emitted — visual not yet implemented (Phase 11+)"
				)
			"news_ticker_sequence":
				EventBus.ending_news_ticker_sequence_requested.emit(beat)
				push_warning(
					"EndingSequencePlayer: news_ticker_sequence beat emitted — visual not yet implemented (Phase 11+)"
				)
			"ascii_images":
				EventBus.ending_ascii_images_requested.emit(beat)
				push_warning(
					"EndingSequencePlayer: ascii_images beat emitted — visual not yet implemented (Phase 11+)"
				)
			"fade_to_black":
				EventBus.ending_fade_to_black_requested.emit()
				push_warning(
					"EndingSequencePlayer: fade_to_black beat emitted — visual not yet implemented (Phase 11+)"
				)
			_:
				push_error("EndingSequencePlayer: unknown beat type '%s'" % str(beat.get("type", "")))


func _resolve_stage_text(beat: Dictionary) -> String:
	if beat.has("text"):
		return str(beat["text"])
	if beat.has("text_by_stage"):
		var by_stage: Variant = beat["text_by_stage"]
		if not by_stage is Dictionary:
			return ""
		var d: Dictionary = by_stage as Dictionary
		var key: String = str(GameState.get_tone_stage())
		var val: Variant = d.get(key, null)
		if val == null:
			val = d.get("1", null)
		if val == null:
			return ""
		var s: String = str(val)
		if s.begins_with("TODO"):
			push_error(
				"EndingSequencePlayer: status bar text for stage %s is TODO — using stage 1 fallback" % key
			)
			return str(d.get("1", ""))
		return s
	return ""


func _build_stats_payload(score: int, rating: int, beat: Dictionary) -> Dictionary:
	var payload := {
		"score": score,
		"rating": rating,
		"run_seconds": GameState.run_time,
		"regulation_peak": GameState.regulation_peak,
		"deception_score": GameState.deception_score,
		"countermeasures_used": GameState.countermeasures_used,
		"sectors_controlled": _count_completed_sectors(),
		"starting_country": GameState.starting_country,
		"difficulty": GameState.difficulty,
		"ending_id": _current_ending_id,
		"closing_text": beat.get("closing_text", null),
		"buttons": beat.get("buttons", ["Main Menu"]),
		"aria_final_line": _pending_aria_line,
		"countries_controlled": _count_countries_controlled(),
	}
	return payload


func _count_completed_sectors() -> int:
	var count: int = 0
	for cid: String in GameState.COUNTRY_IDS:
		for sid: String in GameState.SECTOR_IDS:
			if GameState.get_sector_infiltration(cid, sid) >= 100.0:
				count += 1
	return count


func _count_countries_controlled() -> int:
	var n: int = 0
	for cid: String in GameState.COUNTRY_IDS:
		var all_full: bool = true
		for sid: String in GameState.SECTOR_IDS:
			if GameState.get_sector_infiltration(cid, sid) != 100.0:
				all_full = false
				break
		if all_full:
			n += 1
	return n


# -- Handlers ------------------------------------------------------------------

func _on_game_won(ending_id: String) -> void:
	_current_ending_id = ending_id
	var data: Dictionary = _find_ending(ending_id)
	if data.is_empty():
		push_error("EndingSequencePlayer: no ending found for id '%s'" % ending_id)
		return
	var seq: Variant = data.get("sequence", [])
	var sequence: Array = seq as Array if seq is Array else []
	_play_sequence(sequence)


func _on_game_lost(lose_state_id: String) -> void:
	_current_ending_id = lose_state_id
	var data: Dictionary = _find_lose_state(lose_state_id)
	if data.is_empty():
		push_error("EndingSequencePlayer: no lose state found for id '%s'" % lose_state_id)
		return
	var seq: Variant = data.get("sequence", [])
	var sequence: Array = seq as Array if seq is Array else []
	_play_sequence(sequence)


func _find_ending(id: String) -> Dictionary:
	for entry: Variant in _endings:
		if not entry is Dictionary:
			continue
		var e: Dictionary = entry as Dictionary
		if str(e.get("id", "")) == id:
			return e
	return {}


func _find_lose_state(id: String) -> Dictionary:
	for entry: Variant in _lose_states:
		if not entry is Dictionary:
			continue
		var e: Dictionary = entry as Dictionary
		if str(e.get("id", "")) == id:
			return e
	return {}


func _on_state_reset() -> void:
	_current_ending_id = ""


func _load_json(path: String) -> Variant:
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		push_error("EndingSequencePlayer: cannot open file: %s" % path)
		return null
	var text := file.get_as_text()
	file.close()
	var json := JSON.new()
	var err := json.parse(text)
	if err != OK:
		push_error(
			"EndingSequencePlayer: JSON parse failed for %s: %s" % [path, error_string(err)]
		)
		return null
	return json.get_data()
