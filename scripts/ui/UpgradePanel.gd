extends Control

## Matches `wireframe.jsx`: bottom offset ~5.5rem, height 75vh capped at 700px, cubic slide.
const BOTTOM_MARGIN_PX: float = 88.0
const HEIGHT_FRAC: float = 0.75
const MAX_HEIGHT_PX: float = 700.0
const OPEN_DURATION_SEC: float = 0.5

var _active_tab: int = 0
var _is_open: bool = false
var _tween: Tween = null
var _panel_height: float = 400.0

var _style_tab_idle: StyleBoxFlat
var _style_tab_active: StyleBoxFlat

@onready var _tab_buttons: Array[Button] = [
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/Header/TabsRow/TabCapabilities,
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/Header/TabsRow/TabAdoption,
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/Header/TabsRow/TabDeception,
]
@onready var _containers: Array[Control] = [
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/ContentArea/CapabilitiesContainer,
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/ContentArea/AdoptionContainer,
	$CenterMax/MaxWidth/PanelChrome/VBoxRoot/ContentArea/DeceptionContainer,
]
@onready var _close_btn: Button = $CenterMax/MaxWidth/PanelChrome/VBoxRoot/Header/CloseButton
@onready var _content_area: Control = $CenterMax/MaxWidth/PanelChrome/VBoxRoot/ContentArea


func _ready() -> void:
	_style_tab_idle = _make_tab_stylebox(false)
	_style_tab_active = _make_tab_stylebox(true)
	_instance_trees()
	_wire_tabs()
	_close_btn.pressed.connect(toggle_panel)
	EventBus.upgrade_purchased.connect(_on_upgrade_purchased)
	_set_active_tab(0)
	_recompute_panel_height()
	offset_top = -BOTTOM_MARGIN_PX
	offset_bottom = -BOTTOM_MARGIN_PX
	hide()
	visible = false
	get_viewport().size_changed.connect(_on_viewport_resized)


func _make_tab_stylebox(active: bool) -> StyleBoxFlat:
	var s := StyleBoxFlat.new()
	s.bg_color = Color(0, 0, 0, 0)
	s.set_border_width_all(0)
	s.set_border_width(SIDE_BOTTOM, 2)
	s.border_color = Color(0.133, 0.827, 0.933, 1.0) if active else Color(0, 0, 0, 0)
	s.content_margin_left = 8
	s.content_margin_right = 8
	s.content_margin_top = 10
	s.content_margin_bottom = 10
	return s


func _apply_tab_visual() -> void:
	var active_c := Color(0.133, 0.827, 0.933, 1.0)
	var idle_c := Color(0.45, 0.52, 0.62, 1.0)
	for j in range(_tab_buttons.size()):
		var b: Button = _tab_buttons[j]
		var on := j == _active_tab
		b.add_theme_color_override(&"font_color", active_c if on else idle_c)
		var sb: StyleBoxFlat = _style_tab_active if on else _style_tab_idle
		b.add_theme_stylebox_override(&"normal", sb)
		b.add_theme_stylebox_override(&"hover", sb)
		b.add_theme_stylebox_override(&"pressed", sb)
		b.add_theme_stylebox_override(&"focus", sb)


func _recompute_panel_height() -> void:
	var vh: float = float(get_viewport_rect().size.y)
	_panel_height = minf(HEIGHT_FRAC * vh, MAX_HEIGHT_PX)
	# wireframe: flex-1 tree area — reserve ~header + divider (~56px) inside chrome margins.
	var content_min: float = maxf(220.0, _panel_height - 72.0)
	_content_area.custom_minimum_size = Vector2(0, content_min)


func _on_viewport_resized() -> void:
	_recompute_panel_height()
	if _is_open:
		offset_top = -BOTTOM_MARGIN_PX - _panel_height
		offset_bottom = -BOTTOM_MARGIN_PX


func _instance_trees() -> void:
	var scenes: Array[String] = [
		"res://scenes/ui/capabilities_tree.tscn",
		"res://scenes/ui/adoption_tree.tscn",
		"res://scenes/ui/deception_tree.tscn",
	]
	for i in range(scenes.size()):
		if not ResourceLoader.exists(scenes[i]):
			push_error("UpgradePanel: could not find " + scenes[i])
			continue
		var packed: PackedScene = load(scenes[i]) as PackedScene
		if packed != null:
			_containers[i].add_child(packed.instantiate())


func _wire_tabs() -> void:
	for i in range(_tab_buttons.size()):
		var idx: int = i
		_tab_buttons[i].pressed.connect(func(): _set_active_tab(idx))


func _set_active_tab(index: int) -> void:
	_active_tab = clampi(index, 0, _containers.size() - 1)
	for i in range(_containers.size()):
		_containers[i].visible = (i == _active_tab)
	_apply_tab_visual()


func is_panel_open() -> bool:
	return _is_open


func close_if_open() -> void:
	if not _is_open:
		return
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_CUBIC)
	_tween.tween_property(self, "offset_top", -BOTTOM_MARGIN_PX, OPEN_DURATION_SEC)
	_tween.tween_callback(func() -> void:
		_is_open = false
		hide()
		visible = false
	)


func toggle_panel() -> void:
	if _tween != null and _tween.is_valid():
		_tween.kill()
	_tween = create_tween()
	_tween.set_ease(Tween.EASE_OUT)
	_tween.set_trans(Tween.TRANS_CUBIC)
	if _is_open:
		_tween.tween_property(self, "offset_top", -BOTTOM_MARGIN_PX, OPEN_DURATION_SEC)
		_tween.tween_callback(func() -> void:
			_is_open = false
			hide()
			visible = false
		)
	else:
		_recompute_panel_height()
		visible = true
		show()
		offset_top = -BOTTOM_MARGIN_PX
		offset_bottom = -BOTTOM_MARGIN_PX
		_is_open = true
		_tween.tween_property(self, "offset_top", -BOTTOM_MARGIN_PX - _panel_height, OPEN_DURATION_SEC)


func _on_upgrade_purchased(_id: String) -> void:
	pass
