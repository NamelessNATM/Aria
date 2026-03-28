extends Node

func _ready() -> void:
	set_process_unhandled_input(true)

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo:
		if event.keycode == KEY_U:
			GameState.transfer_controlled(
				"usa",
				41.0 - GameState.get_controlled_pct("usa"),
				GameState.TRANSFER_SOURCE_DEBUG
			)
