extends CanvasLayer

const UPDATE_INTERVAL: float = 0.1

var _timer: float = 0.0
var _label: Label
var _bg: ColorRect

func _ready() -> void:
    layer = 100
    _build_ui()
    _refresh()

func _build_ui() -> void:
    _bg = ColorRect.new()
    _bg.color = Color(0.0, 0.0, 0.0, 0.55)
    _bg.size = Vector2(180, 88)
    _bg.position = Vector2(8, 8)
    add_child(_bg)

    _label = Label.new()
    _label.position = Vector2(16, 12)
    _label.add_theme_font_size_override("font_size", 13)
    _label.add_theme_color_override("font_color", Color(0.85, 1.0, 0.85))
    add_child(_label)

func _process(delta: float) -> void:
    if Input.is_action_just_pressed("debug_toggle"):
        visible = not visible

    if not visible:
        return

    _timer += delta
    if _timer >= UPDATE_INTERVAL:
        _timer = 0.0
        _refresh()

func _refresh() -> void:
    var speed_str: String = "×" + str(int(GameState.game_speed)) \
        if GameState.game_speed == int(GameState.game_speed) \
        else "×" + str(GameState.game_speed)

    _label.text = (
        "[DEBUG]\n"
        + "CP/sec:     " + ("%.2f" % GameState.cp_per_sec) + "\n"
        + "GI:         " + ("%.1f" % GameState.global_influence) + "%\n"
        + "Regulation: " + ("%.1f" % GameState.regulation) + "%\n"
        + "Speed:      " + speed_str
    )
