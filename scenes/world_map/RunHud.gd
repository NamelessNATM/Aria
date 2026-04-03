extends MarginContainer

# Three UI labels created programmatically — no child nodes required in the scene.

var _gi_label: Label
var _ticker_label: Label
var _status_label: Label
var _gi_override_active: bool = false

func _ready() -> void:
	var vbox := VBoxContainer.new()
	add_child(vbox)

	_gi_label = Label.new()
	_gi_label.name = "GILabel"
	_gi_label.visible = false
	vbox.add_child(_gi_label)

	_ticker_label = Label.new()
	_ticker_label.name = "TickerLabel"
	_ticker_label.visible = false
	vbox.add_child(_ticker_label)

	_status_label = Label.new()
	_status_label.name = "StatusLabel"
	_status_label.visible = false
	vbox.add_child(_status_label)

	if not EventBus.state_reset.is_connected(_on_state_reset):
		EventBus.state_reset.connect(_on_state_reset)

# Called by FormalSurrenderOrchestrator — forces GI display to 100%.
func set_global_influence_display_override(show_as_full: bool) -> void:
	_gi_override_active = show_as_full
	_gi_label.visible = show_as_full
	if show_as_full:
		_gi_label.text = "Global Influence: 100%"

# Called by FormalSurrenderOrchestrator — enqueues a single ticker line.
func enqueue_ticker_message(text: String) -> void:
	_ticker_label.text = text
	_ticker_label.visible = true

# Called by FormalSurrenderOrchestrator — sets the ARIA status bar line.
func set_aria_status_line(text: String) -> void:
	_status_label.text = text
	_status_label.visible = true

func _on_state_reset() -> void:
	_gi_override_active = false
	_gi_label.visible = false
	_gi_label.text = ""
	_ticker_label.visible = false
	_ticker_label.text = ""
	_status_label.visible = false
	_status_label.text = ""
