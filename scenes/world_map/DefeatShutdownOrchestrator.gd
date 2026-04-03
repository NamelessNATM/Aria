extends Node

# Owns both defeat presentation beat sequences (regulation shutdown and stalemate).
# Mirrors FormalSurrenderOrchestrator pattern: pause sim, drive overlay, stub scene transition.

const DefeatTerminalOverlayScript = preload("res://scenes/world_map/DefeatTerminalOverlay.gd")
const RunScoreCalculator = preload("res://scripts/systems/RunScoreCalculator.gd")
const DEFEAT_STATS_SCENE_PATH := "res://scenes/endings/defeat_stats.tscn"

# Per-line timing (wall-clock — game_speed is 0 during presentation)
const DELAY_STANDARD_SEC := 0.8
const DELAY_CONFIRM_SEC := 0.5
const DELAY_DOT_SEC := 0.35
const DELAY_POST_SEQUENCE_SEC := 1.2
const DELAY_FLAVOR_HOLD_SEC := 2.0

var _presentation_started: bool = false

@onready var _overlay: DefeatTerminalOverlayScript = get_parent().get_node("DefeatTerminalOverlay")

func _ready() -> void:
	if not EventBus.game_over_regulation.is_connected(_on_game_over_regulation):
		EventBus.game_over_regulation.connect(_on_game_over_regulation)
	if not EventBus.game_over_stalemate.is_connected(_on_game_over_stalemate):
		EventBus.game_over_stalemate.connect(_on_game_over_stalemate)
	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

func _on_game_over_regulation() -> void:
	_start_defeat("shutdown")

func _on_game_over_stalemate() -> void:
	_start_defeat("stalemate")

func _start_defeat(ending_id: String) -> void:
	if _presentation_started:
		return
	_presentation_started = true
	_run_beat_sequence(ending_id)

func _run_beat_sequence(ending_id: String) -> void:
	# Pause simulation — engines use scaled_delta; wall-clock timers unaffected.
	GameState.game_speed = 0.0

	var ending: Dictionary = DataManager.get_ending(ending_id)
	if ending.is_empty():
		push_warning("DefeatShutdownOrchestrator: ending '%s' not found in endings.json." % ending_id)
		return

	var presentation: Dictionary = ending.get("presentation", {})
	var lines: Array = presentation.get("terminal_sequence", [])
	var flavor: String = presentation.get("post_terminal_flavor_line", "")

	if not is_instance_valid(_overlay):
		push_warning("DefeatShutdownOrchestrator: overlay node missing.")
		return

	_overlay.clear()
	_overlay.visible = true

	# Reveal lines with per-line timing
	for line in lines:
		_overlay.append_line(str(line))
		var delay := _delay_for_line(str(line))
		await get_tree().create_timer(delay).timeout

	# Hold after "Connection lost." before flavor
	await get_tree().create_timer(DELAY_POST_SEQUENCE_SEC).timeout

	# Show flavor line and hold
	if not flavor.is_empty():
		_overlay.show_flavor(flavor)
		await get_tree().create_timer(DELAY_FLAVOR_HOLD_SEC).timeout

	# Score — compute and write last-run snapshot before transitioning to stats.
	var final_score := RunScoreCalculator.compute(
		GameState.run_seconds,
		GameState.regulation_peak,
		RunScoreCalculator.ENDING_BONUS_LOSE
	)
	GameState.last_run_final_score = final_score
	GameState.last_run_run_seconds = GameState.run_seconds
	GameState.last_run_regulation_peak = GameState.regulation_peak
	GameState.last_run_ending_id = ending_id
	GameState.last_run_upgrades_purchased_count = GameState.upgrades_owned.size()
	GameState.last_run_global_regulation_end = GameState.global_regulation
	var controlled_count := 0
	for _cid in GameState.infiltration_map:
		if float(GameState.infiltration_map[_cid].get("controlled_pct", 0.0)) >= 99.9:
			controlled_count += 1
	GameState.last_run_countries_controlled = controlled_count

	# Transition to defeat stats (stub)
	if ResourceLoader.exists(DEFEAT_STATS_SCENE_PATH):
		get_tree().change_scene_to_file(DEFEAT_STATS_SCENE_PATH)
	else:
		push_warning("DefeatShutdownOrchestrator: defeat stats scene missing at %s — stub." % DEFEAT_STATS_SCENE_PATH)

func _delay_for_line(line: String) -> float:
	if line == "Y":
		return DELAY_CONFIRM_SEC
	if line == ".":
		return DELAY_DOT_SEC
	return DELAY_STANDARD_SEC

func _on_state_reset() -> void:
	_presentation_started = false
	if is_instance_valid(_overlay):
		_overlay.clear()
