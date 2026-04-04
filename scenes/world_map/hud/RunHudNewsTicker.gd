extends Control
## GDD §9.3 news ticker — wireframe layout: 28px strip, mono 12px, ◆ separators, continuous RTL scroll.

const TICKER_HEIGHT := 28
const SCROLL_CYCLE_SEC := 25.0
const MAX_HEADLINES := 12
const HEADLINE_SEP := " ◆ "
const LOOP_GAP_PX := 32.0

const BG_COLOUR := Color(0.0, 0.0, 0.0, 0.8)
const BORDER_COLOUR := Color(0.0, 170.0 / 255.0, 136.0 / 255.0, 0.5)
const TEXT_COLOUR := Color(0.827451, 0.835294, 0.862745, 1.0)

const FONT_REGULAR := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Regular.ttf")

var _bg: ColorRect
var _border: ColorRect
var _clip: Control
var _row: Control
var _label_a: Label
var _label_b: Label

var _seed_lines: PackedStringArray = PackedStringArray()
var _buffer: Array[String] = []

var _scroll_offset: float = 0.0
var _segment_width: float = 1.0
var _clip_width: float = 1.0


func _ready() -> void:
	custom_minimum_size = Vector2(0, TICKER_HEIGHT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_tree()
	set_process(true)


func _build_tree() -> void:
	_bg = ColorRect.new()
	_bg.color = BG_COLOUR
	_bg.set_anchors_preset(Control.PRESET_FULL_RECT)
	_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_bg)

	_border = ColorRect.new()
	_border.color = BORDER_COLOUR
	_border.anchor_left = 0.0
	_border.anchor_right = 1.0
	_border.anchor_top = 1.0
	_border.anchor_bottom = 1.0
	_border.offset_top = -1.0
	_border.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_border)

	_clip = Control.new()
	_clip.clip_contents = true
	_clip.anchor_left = 0.0
	_clip.anchor_right = 1.0
	_clip.anchor_top = 0.0
	_clip.anchor_bottom = 1.0
	_clip.offset_bottom = -1.0
	_clip.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_clip)

	_row = Control.new()
	_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_clip.add_child(_row)

	_label_a = _make_marquee_label()
	_label_b = _make_marquee_label()
	_row.add_child(_label_a)
	_row.add_child(_label_b)


func _make_marquee_label() -> Label:
	var lb := Label.new()
	lb.add_theme_font_override("font", FONT_REGULAR)
	lb.add_theme_font_size_override("font_size", 12)
	lb.add_theme_color_override("font_color", TEXT_COLOUR)
	lb.add_theme_constant_override("letter_spacing", 1)
	lb.autowrap_mode = TextServer.AUTOWRAP_OFF
	lb.clip_text = false
	lb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	return lb


func set_seed_headlines(lines: PackedStringArray) -> void:
	_seed_lines = lines
	if _buffer.is_empty():
		_rebuild_strip()


func push_headline(text: String) -> void:
	var t := text.strip_edges()
	if t.is_empty():
		return
	_buffer.append(t)
	while _buffer.size() > MAX_HEADLINES:
		_buffer.pop_front()
	_rebuild_strip()


func clear_on_reset() -> void:
	_buffer.clear()
	_rebuild_strip()


func _rebuild_strip() -> void:
	var parts: Array[String] = []
	for s: String in _buffer:
		var u := s.strip_edges()
		if not u.is_empty():
			parts.append(u)
	if parts.is_empty():
		for idx in range(_seed_lines.size()):
			var line: String = str(_seed_lines[idx]).strip_edges()
			if not line.is_empty():
				parts.append(line)
	var combined: String = HEADLINE_SEP.join(parts)
	if combined.is_empty():
		combined = " "
	_label_a.text = combined
	_label_b.text = combined
	_label_a.reset_size()
	_label_b.reset_size()
	_label_b.position.x = _label_a.size.x + LOOP_GAP_PX
	_segment_width = _label_a.size.x + LOOP_GAP_PX
	if _segment_width < 1.0:
		_segment_width = 1.0
	_clip_width = maxf(_clip.size.x, size.x)
	_scroll_offset = _clip_width
	_centre_labels_vertically()


func _centre_labels_vertically() -> void:
	var ch: float = _clip.size.y
	if ch <= 0.0:
		ch = float(TICKER_HEIGHT - 1)
	var ya: float = (ch - _label_a.size.y) * 0.5
	var yb: float = (ch - _label_b.size.y) * 0.5
	_label_a.position.y = ya
	_label_b.position.y = yb


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		# Resize can fire before _ready/_build_tree; _clip is only valid after that.
		if not is_instance_valid(_clip):
			return
		_clip_width = maxf(_clip.size.x, size.x)
		if is_instance_valid(_label_a):
			_centre_labels_vertically()


func _process(delta: float) -> void:
	if not is_visible_in_tree():
		return
	_clip_width = _clip.size.x
	if _clip_width < 1.0:
		return
	if _segment_width < 1.0:
		return
	const PIXELS_PER_SEC := 80.0
	_scroll_offset -= PIXELS_PER_SEC * delta
	while _scroll_offset <= -_segment_width:
		_scroll_offset += _segment_width
	_row.position.x = _scroll_offset
