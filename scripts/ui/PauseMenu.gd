extends CanvasLayer

const MAIN_SCENE := "res://scenes/main.tscn"

@onready var _aria_label: Label = $Card/CardMargin/CardVBox/AriaLabel
@onready var _resume_btn: Button = $Card/CardMargin/CardVBox/ResumeButton
@onready var _quit_btn: Button = $Card/CardMargin/CardVBox/QuitButton

func _ready() -> void:
	visible = false
	process_mode = Node.PROCESS_MODE_ALWAYS
	_resume_btn.pressed.connect(_on_resume_pressed)
	_quit_btn.pressed.connect(_on_quit_pressed)

func _unhandled_input(event: InputEvent) -> void:
	if not visible:
		return
	if event is InputEventKey and event.pressed and \
			event.keycode == KEY_ESCAPE and not event.echo:
		close_pause()
		get_viewport().set_input_as_handled()

func open_pause() -> void:
	var stage := ToneEngine.get_current_stage()
	_aria_label.text = DataManager.get_pause_comment(stage)
	visible = true
	get_tree().paused = true
	# Tell StatusBar to show pause comment
	var hud := get_tree().get_first_node_in_group("hud")
	if hud and hud.has_method("show_aria_pause"):
		hud.show_aria_pause(stage)

func close_pause() -> void:
	visible = false
	get_tree().paused = false
	# Ensure world time scale matches the chosen simulation speed after unpausing.
	Engine.time_scale = GameState.game_speed
	var hud := get_tree().get_first_node_in_group("hud")
	if hud and hud.has_method("clear_aria_pause"):
		hud.clear_aria_pause()

func _on_resume_pressed() -> void:
	close_pause()

func _on_quit_pressed() -> void:
	get_tree().paused = false
	get_tree().change_scene_to_file(MAIN_SCENE)
