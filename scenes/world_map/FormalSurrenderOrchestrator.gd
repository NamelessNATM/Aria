extends Node

const RunHudScript = preload("res://scenes/world_map/RunHud.gd")
const VictorySequenceOverlayScript = preload("res://scenes/world_map/VictorySequenceOverlay.gd")
const RunScoreCalculator = preload("res://scripts/systems/RunScoreCalculator.gd")

# Owns the §8.2 Formal Surrender win presentation beat sequence.
# Connected to EventBus.game_win_domination in _ready().
# Drives: WorldMap pulse, RunHud overrides, 2s hold, VictorySequenceOverlay (§8.3), then stub for §8.4 stats.

const SURRENDER_HOLD_SEC := 2.0
const VICTORY_STATS_SCENE_PATH := "res://scenes/endings/victory_stats.tscn"
const ARIA_STATUS_PLACEHOLDER := "[System condition met. Formal transfer of operational authority acknowledged.]"

var _presentation_started: bool = false
var _surrender_pulse_t: float = 0.0

@onready var _hud: RunHudScript = get_parent().get_node("HUD")
@onready var _victory_overlay: VictorySequenceOverlayScript = get_parent().get_node("VictorySequenceOverlay")

func _ready() -> void:
    if not EventBus.game_win_domination.is_connected(_on_game_win_domination):
        EventBus.game_win_domination.connect(_on_game_win_domination)
    if not EventBus.state_reset.is_connected(_on_state_reset):
        EventBus.state_reset.connect(_on_state_reset)

func _on_game_win_domination() -> void:
    if _presentation_started:
        return
    _presentation_started = true
    _run_beat_sequence()

func _run_beat_sequence() -> void:
    # Pause simulation — all engines use scaled_delta so zeroing game_speed halts them.
    # Wall-clock time (SceneTreeTimer) is unaffected — correct for UX hold.
    GameState.game_speed = 0.0

    # Beat 1 — white pulse across all seeded countries simultaneously.
    _surrender_pulse_t = 1.0

    # Beat 2 — HUD shows 100% global influence.
    if is_instance_valid(_hud):
        _hud.set_global_influence_display_override(true)

    # Beat 3 — news ticker.
    if is_instance_valid(_hud):
        _hud.enqueue_ticker_message("ARIA — FORMAL SURRENDER ACCEPTED")

    # Beat 4 — ARIA status bar ([ENDINGS-TBD] placeholder).
    if is_instance_valid(_hud):
        _hud.set_aria_status_line(ARIA_STATUS_PLACEHOLDER)

    # Beat 5 — 2-second wall-clock hold.
    await get_tree().create_timer(SURRENDER_HOLD_SEC).timeout

    # Beat 6 — victory sequence overlay (§8.3): satirical news beats from endings.json.
    var ending: Dictionary = DataManager.get_ending("formal_surrender")
    var presentation: Dictionary = ending.get("presentation", {})
    var beats: Array = presentation.get("victory_sequence", [])
    var beat_hold_sec: float = float(presentation.get("beat_hold_sec", 3.0))
    if is_instance_valid(_victory_overlay) and not beats.is_empty():
        await _victory_overlay.run_sequence(beats, beat_hold_sec)
    else:
        push_warning("FormalSurrenderOrchestrator: victory overlay missing or no beats — stub.")

    # Score — compute and write last-run snapshot before transitioning to stats.
    var final_score := RunScoreCalculator.compute(
        GameState.run_seconds,
        GameState.regulation_peak,
        RunScoreCalculator.ENDING_BONUS_WIN
    )
    GameState.last_run_final_score = final_score
    GameState.last_run_run_seconds = GameState.run_seconds
    GameState.last_run_regulation_peak = GameState.regulation_peak
    GameState.last_run_ending_id = "formal_surrender"
    GameState.last_run_upgrades_purchased_count = GameState.upgrades_owned.size()
    GameState.last_run_countries_controlled = GameState.infiltration_map.size()
    GameState.last_run_global_regulation_end = GameState.global_regulation

    # Beat 7 — transition to §8.4 stats screen (stub).
    if ResourceLoader.exists(VICTORY_STATS_SCENE_PATH):
        get_tree().change_scene_to_file(VICTORY_STATS_SCENE_PATH)
    else:
        push_warning("FormalSurrenderOrchestrator: §8.4 stats scene missing at %s — stub." % VICTORY_STATS_SCENE_PATH)

# Read by WorldMapMapCanvasCountries.draw_fills_and_borders via has_method / call pattern.
func get_formal_surrender_pulse_t() -> float:
    return _surrender_pulse_t

func _on_state_reset() -> void:
    _presentation_started = false
    _surrender_pulse_t = 0.0
