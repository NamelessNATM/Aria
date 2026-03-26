extends Node

func save_game(slot: int) -> void:
	pass

func load_game(slot: int) -> void:
	pass

func quick_save() -> void:
	pass

func quick_load() -> void:
	pass

func save_exists(slot: int) -> bool:
	return false


## True when the UI should offer **Continue** (wireframe default: visible). Persistence still stubbed.
func has_continue_available() -> bool:
	return true


## Restore last run into GameState. Returns false if nothing to load (caller may start a fresh run).
func try_continue_run() -> bool:
	return false
