extends Control

# Full-screen terminal overlay for defeat presentation.
# Shown by DefeatShutdownOrchestrator. Hidden and cleared on state_reset.

var _lines_label: Label
var _flavor_label: Label

func _ready() -> void:
	# Full-screen coverage
	anchor_right = 1.0
	anchor_bottom = 1.0
	grow_horizontal = Control.GROW_DIRECTION_BOTH
	grow_vertical = Control.GROW_DIRECTION_BOTH

	# Dark background — terminal aesthetic
	var bg := ColorRect.new()
	bg.color = Color(0.0, 0.0, 0.0, 0.92)
	bg.anchor_right = 1.0
	bg.anchor_bottom = 1.0
	bg.grow_horizontal = Control.GROW_DIRECTION_BOTH
	bg.grow_vertical = Control.GROW_DIRECTION_BOTH
	add_child(bg)

	var margin := MarginContainer.new()
	margin.anchor_right = 1.0
	margin.anchor_bottom = 1.0
	margin.grow_horizontal = Control.GROW_DIRECTION_BOTH
	margin.grow_vertical = Control.GROW_DIRECTION_BOTH
	margin.add_theme_constant_override("margin_left", 80)
	margin.add_theme_constant_override("margin_top", 80)
	add_child(margin)

	var vbox := VBoxContainer.new()
	margin.add_child(vbox)

	_lines_label = Label.new()
	_lines_label.name = "LinesLabel"
	_lines_label.autowrap_mode = TextServer.AUTOWRAP_OFF
	vbox.add_child(_lines_label)

	_flavor_label = Label.new()
	_flavor_label.name = "FlavorLabel"
	_flavor_label.visible = false
	_flavor_label.modulate = Color(0.7, 0.7, 0.7, 1.0)
	vbox.add_child(_flavor_label)

	visible = false

	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

# Appends one line to the terminal display.
func append_line(text: String) -> void:
	if _lines_label.text.is_empty():
		_lines_label.text = text
	else:
		_lines_label.text += "\n" + text

# Shows the post-terminal flavor line.
func show_flavor(text: String) -> void:
	_flavor_label.text = text
	_flavor_label.visible = true

func clear() -> void:
	_lines_label.text = ""
	_flavor_label.text = ""
	_flavor_label.visible = false
	visible = false

func _on_state_reset() -> void:
	clear()
