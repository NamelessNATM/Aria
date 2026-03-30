class_name CPEngine
extends RefCounted
## GDD §5.10 — Phase 5 passive CP: applies `GameState.tick_passive_cp` and emits display contract.

func tick(delta: float) -> void:
	var scaled_delta: float = delta * GameState.game_speed
	GameState.tick_passive_cp(scaled_delta)
	EventBus.cp_changed.emit(GameState.cp)
