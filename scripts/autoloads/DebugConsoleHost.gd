extends Node
## Instantiates the debug console scene only in debug builds; forwards global toggle when overlay is hidden.

const CONSOLE_SCENE_PATH := "res://scenes/debug/debug_console.tscn"

var _overlay: Node


func _ready() -> void:
	if not OS.is_debug_build():
		return
	var packed: PackedScene = load(CONSOLE_SCENE_PATH) as PackedScene
	if packed == null:
		push_error("DebugConsoleHost: failed to load %s" % CONSOLE_SCENE_PATH)
		return
	var root: Node = packed.instantiate()
	if not root.has_method("open_console") or not root.has_method("is_open"):
		push_error("DebugConsoleHost: scene root must expose open_console() and is_open()")
		root.queue_free()
		return
	_overlay = root
	add_child(_overlay)


func _unhandled_input(event: InputEvent) -> void:
	if not OS.is_debug_build():
		return
	if _overlay == null:
		return
	if bool(_overlay.call("is_open")):
		return
	if not _is_toggle_key(event):
		return
	_overlay.call("open_console")
	get_viewport().set_input_as_handled()


static func _is_toggle_key(event: InputEvent) -> bool:
	if not (event is InputEventKey):
		return false
	var key_event := event as InputEventKey
	return (
		key_event.pressed
		and not key_event.echo
		and key_event.keycode == KEY_QUOTELEFT
		and not key_event.is_command_or_control_pressed()
	)
