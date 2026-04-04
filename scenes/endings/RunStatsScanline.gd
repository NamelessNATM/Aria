extends Control

## Full-rect overlay: animated horizontal band (wireframe scanline).

@export var cycle_seconds: float = 6.0
@export var band_height_px: float = 100.0
@export var tint: Color = Color(0.0, 1.0, 0.8, 0.05)

var _band: TextureRect
var _phase: float = 0.0


func _ready() -> void:
	clip_contents = true
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	set_process(true)
	_band = TextureRect.new()
	_band.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_band.stretch_mode = TextureRect.STRETCH_SCALE
	var grad := Gradient.new()
	grad.colors = PackedColorArray([
		Color(tint.r, tint.g, tint.b, 0.0),
		Color(tint.r, tint.g, tint.b, tint.a),
		Color(tint.r, tint.g, tint.b, 0.0),
	])
	grad.offsets = PackedFloat32Array([0.0, 0.5, 1.0])
	var gt := GradientTexture2D.new()
	gt.gradient = grad
	gt.width = 4
	gt.height = 64
	gt.fill_from = Vector2(0.5, 0.0)
	gt.fill_to = Vector2(0.5, 1.0)
	_band.texture = gt
	add_child(_band)
	_resize_band()


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_resize_band()


func _resize_band() -> void:
	if not is_instance_valid(_band):
		return
	_band.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_band.offset_right = size.x
	_band.custom_minimum_size.y = band_height_px
	_band.size = Vector2(size.x, band_height_px)


func _process(delta: float) -> void:
	if cycle_seconds <= 0.0 or not is_instance_valid(_band):
		return
	_phase += delta / cycle_seconds
	while _phase >= 1.0:
		_phase -= 1.0
	var y := -band_height_px + _phase * (size.y + band_height_px * 2.0)
	_band.position = Vector2(0.0, y)
