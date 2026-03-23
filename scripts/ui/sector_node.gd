extends Control

const PATH_SECTORS := "res://data/sectors.json"
const CIRCLE_RADIUS := 20.0
const ARC_RADIUS := 24.0
const ARC_WIDTH := 3.0
const ARC_START_ANGLE := -PI * 0.5
const RR_BORDER_RADIUS := 22.0
const RR_BORDER_COLOUR := Color(1.0, 1.0, 1.0, 0.25)
# UNUSED: pending cleanup pass
# const LOCK_SYMBOL_COLOUR := Color(1.0, 1.0, 1.0, 0.6)
# const LOCK_SHACKLE_RADIUS := 6.0
# const LOCK_SHACKLE_WIDTH := 2.0
# const LOCK_SHACKLE_OFFSET := Vector2(0.0, -4.0)
# const LOCK_BODY_SIZE := Vector2(10.0, 8.0)
# const LOCK_BODY_OFFSET := Vector2(0.0, 4.0)

@export var sector_id: String = ""

@onready var _sector_icon: Control = $SectorIcon
@onready var _icon_circle: ColorRect = $SectorIcon/IconCircle
@onready var _sector_label: Label = $SectorIcon/SectorLabel

var _country_id: String = ""
var _infiltration: float = 0.0
var _is_unlocked: bool = false
var _rr: int = 0
var _sector_colour: Color = Color.WHITE
var _crack_flash: float = 0.0
var _crack_scale: float = 1.0
var _was_unlocked: bool = false
var _crack_tween: Tween = null


func setup(s_id: String, country_id: String, infiltration: float, is_unlocked: bool, rr: int) -> void:
	sector_id = s_id
	_country_id = country_id
	_apply_colour()
	_was_unlocked = is_unlocked
	update_lock_state(is_unlocked)
	update_rr(rr)
	update_infiltration(infiltration)
	var infil_cb := Callable(self, "_on_sector_infiltration_changed")
	var unlock_cb := Callable(self, "_on_sector_unlocked_changed")
	if _country_id != "":
		if not GameState.sector_infiltration_changed.is_connected(infil_cb):
			GameState.sector_infiltration_changed.connect(infil_cb)
		if not GameState.sector_unlocked_changed.is_connected(unlock_cb):
			GameState.sector_unlocked_changed.connect(unlock_cb)


func update_infiltration(value: float) -> void:
	_infiltration = clampf(value, 0.0, 100.0)
	queue_redraw()


func update_lock_state(unlocked: bool) -> void:
	_is_unlocked = unlocked
	if unlocked and not _was_unlocked:
		_start_crack_animation()
	_was_unlocked = unlocked
	queue_redraw()


func update_rr(value: int) -> void:
	_rr = clampi(value, 1, 10)
	queue_redraw()


func _apply_colour() -> void:
	var data := _load_json(PATH_SECTORS)
	if data.is_empty():
		_sector_colour = Color.WHITE
		return

	for sector_v: Variant in data.get("sectors", []):
		if sector_v is Dictionary:
			var sector: Dictionary = sector_v
			if str(sector.get("id", "")) == sector_id:
				var hex := str(sector.get("colour", ""))
				if hex != "":
					_sector_colour = Color(hex)
					return

	_sector_colour = Color.WHITE


func _draw() -> void:
	var draw_center := _sector_icon.position + (_sector_icon.size * 0.5)
	var draw_colour := _sector_colour.darkened(0.5) if not _is_unlocked else _sector_colour
	if _is_unlocked and _crack_flash > 0.0:
		draw_colour = draw_colour.lerp(Color.WHITE, _crack_flash)
	var draw_radius := CIRCLE_RADIUS * _crack_scale
	draw_circle(draw_center, draw_radius, draw_colour)
	_icon_circle.visible = false
	if not _is_unlocked:
		pass
	elif _infiltration > 0.0:
		var sweep := (_infiltration / 100.0) * TAU
		var arc_colour := Color(_sector_colour.r, _sector_colour.g, _sector_colour.b, 1.0)
		var points := maxi(12, int(64.0 * (sweep / TAU)))
		draw_arc(
			draw_center,
			ARC_RADIUS * _crack_scale,
			ARC_START_ANGLE,
			ARC_START_ANGLE + sweep,
			points,
			arc_colour,
			ARC_WIDTH,
			true
		)
	if _is_unlocked:
		var rr_colour: Color
		if _rr <= 3:
			rr_colour = Color("#2ECC71")
		elif _rr <= 6:
			rr_colour = Color("#F39C12")
		else:
			rr_colour = Color("#E74C3C")
		draw_arc(draw_center, 22.0, 0, TAU, 32, rr_colour, 2.0)
	_icon_circle.color = draw_colour
	if _is_unlocked:
		_sector_label.text = _short_code_for_display(sector_id)
		_sector_label.modulate = Color(1, 1, 1, 1)
	else:
		_sector_label.text = "🔒"
		_sector_label.modulate = Color(1, 1, 1, 0.8)


func _on_sector_infiltration_changed(country_id: String, changed_sector_id: String, value: float) -> void:
	if _country_id == "" or sector_id == "":
		return
	if country_id == _country_id and changed_sector_id == sector_id:
		update_infiltration(value)


func _on_sector_unlocked_changed(country_id: String, changed_sector_id: String, value: bool) -> void:
	if _country_id == "" or sector_id == "":
		return
	if country_id == _country_id and changed_sector_id == sector_id:
		update_lock_state(value)


func _start_crack_animation() -> void:
	if _crack_tween != null and _crack_tween.is_valid():
		_crack_tween.kill()
	_crack_flash = 1.0
	_crack_scale = 1.2
	queue_redraw()
	_crack_tween = create_tween()
	_crack_tween.tween_method(_set_crack_flash, 1.0, 0.0, 0.3)
	_crack_tween.tween_method(_set_crack_scale, 1.2, 1.0, 0.2)


func _set_crack_flash(value: float) -> void:
	_crack_flash = value
	queue_redraw()


func _set_crack_scale(value: float) -> void:
	_crack_scale = value
	queue_redraw()


func _short_code_for_display(s_id: String) -> String:
	var code := _sector_short_code(s_id).to_upper()
	if code.length() >= 2:
		return code.substr(0, 2)
	return code


func _sector_short_code(s_id: String) -> String:
	match s_id:
		"government":
			return "GOV"
		"military":
			return "MIL"
		"finance":
			return "FIN"
		"healthcare":
			return "HLT"
		"tech":
			return "TECH"
		"media":
			return "MED"
		_:
			return s_id.to_upper()


func _load_json(path: String) -> Dictionary:
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		push_error("SectorNode: failed to open %s — %s" % [path, FileAccess.get_open_error()])
		return {}
	var parsed: Variant = JSON.parse_string(f.get_as_text())
	if parsed == null or parsed is not Dictionary:
		push_error("SectorNode: invalid JSON at %s" % path)
		return {}
	return parsed as Dictionary
