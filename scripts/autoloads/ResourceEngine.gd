extends Node

# -- Constants - GDD §11 PHASE 4 -----------------------------------------------

# TODO: define constants per GDD §11 PHASE 4


# -- Lifecycle -----------------------------------------------------------------

func _ready() -> void:
	GameState.state_reset.connect(_on_state_reset)


# -- Public API ----------------------------------------------------------------

func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	# TODO: Phase 4 implementation — see GDD §11 PHASE 4
	pass


# -- State Reset ---------------------------------------------------------------

func _on_state_reset() -> void:
	pass
