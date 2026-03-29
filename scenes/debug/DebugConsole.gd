extends CanvasLayer
class_name DebugConsole
## Debug-only command overlay; toggled with physical backtick/tilde (KEY_QUOTELEFT).

const _DEBUG_COMMAND_REGISTRY := preload("res://scripts/debug/DebugCommandRegistry.gd")
const _DEBUG_COMMAND_PARSER := preload("res://scripts/debug/DebugCommandLineParser.gd")

@onready var _root: Control = $RootControl
@onready var _output: RichTextLabel = %OutputLog
@onready var _line: LineEdit = %CommandLine

var _registry: Dictionary = {}


func _ready() -> void:
	if not OS.is_debug_build():
		return
	# Preloads above ensure global class_names exist; references satisfy the analyser.
	_registry = _DEBUG_COMMAND_REGISTRY.get_registry()
	visible = false
	process_mode = Node.PROCESS_MODE_DISABLED
	_root.mouse_filter = Control.MOUSE_FILTER_STOP
	_line.text_submitted.connect(_on_line_submitted)


func is_open() -> bool:
	return visible


func open_console() -> void:
	if not OS.is_debug_build():
		return
	visible = true
	process_mode = Node.PROCESS_MODE_INHERIT
	_line.grab_focus()


func close_console() -> void:
	_line.release_focus()
	visible = false
	process_mode = Node.PROCESS_MODE_DISABLED


func _input(event: InputEvent) -> void:
	if not OS.is_debug_build():
		return
	if not visible:
		return
	if not _is_toggle_key(event):
		return
	close_console()
	get_viewport().set_input_as_handled()


func _on_line_submitted(text: String) -> void:
	var trimmed: String = text.strip_edges()
	if trimmed.is_empty():
		_line.clear()
		return
	_append_line("> %s" % trimmed)
	_dispatch(trimmed)
	_line.clear()


func _dispatch(line: String) -> void:
	var tokens: PackedStringArray = _DEBUG_COMMAND_PARSER.tokenise(line)
	if tokens.is_empty():
		return
	var cmd_name: String = String(tokens[0]).to_lower()
	var args: PackedStringArray = tokens.slice(1)
	if not _registry.has(cmd_name):
		_append_line("Unknown command: %s" % cmd_name)
		return
	var spec: Variant = _registry[cmd_name]
	if typeof(spec) != TYPE_DICTIONARY:
		_append_line("Internal error: bad command entry.")
		return
	var entry: Dictionary = spec
	if not entry.has_all(["usage", "arg_count", "handler"]):
		_append_line("Internal error: bad command entry.")
		return
	var need_args: int = int(entry["arg_count"])
	if args.size() != need_args:
		_append_line("Usage: %s" % String(entry["usage"]))
		return
	var handler: Callable = entry["handler"] as Callable
	var result: Variant = handler.call(args)
	if typeof(result) == TYPE_STRING and String(result) != "":
		_append_line(String(result))


func _append_line(s: String) -> void:
	_output.append_text(s + "\n")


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
