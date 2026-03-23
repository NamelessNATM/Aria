class_name CountryNode
extends Node2D

signal country_clicked(country_id: String)

var country_id: String = ""
var _display_name: String = ""
var _polygon: PackedVector2Array = PackedVector2Array()
var _poly_node: Polygon2D
var _fill_sprite: Sprite2D = null
var _shader_mat: ShaderMaterial = null
var _sector_colours: Dictionary = {}
var _sector_infiltration: Dictionary = {}
const COLOR_PUSHBACK_FLASH := Color("#E74C3C")
const FLASH_PULSE_DURATION := 0.18
const FLASH_PULSE_COUNT := 3
const COLOR_FORMAL_REVIEW_OUTLINE := Color("#F5A623")
const FORMAL_REVIEW_PULSE_DURATION := 1.2
const FORMAL_REVIEW_OUTLINE_OPACITY_MIN := 0.35
const FORMAL_REVIEW_OUTLINE_OPACITY_MAX := 1.0
var _flash_overlay: Polygon2D = null
var _flash_tween: Tween = null
var _formal_review_overlay: Polygon2D = null
var _formal_review_outline: Line2D = null
var _formal_review_tween: Tween = null
var _formal_review_active: bool = false


func initialise(id: String, packed: PackedVector2Array, display_name: String) -> void:
	country_id = id
	_polygon = packed
	_poly_node = Polygon2D.new()
	_poly_node.polygon = packed
	# GDD §9.5 — untouched state fill colour; hex matches WorldMap.gd `COLOR_UNTOUCHED_FILL`
	_poly_node.color = Color("#1A2030")
	add_child(_poly_node)
	_flash_overlay = Polygon2D.new()
	_flash_overlay.polygon = packed
	_flash_overlay.color = Color(
		COLOR_PUSHBACK_FLASH.r,
		COLOR_PUSHBACK_FLASH.g,
		COLOR_PUSHBACK_FLASH.b,
		0.0
	)
	_flash_overlay.z_index = 1
	add_child(_flash_overlay)
	_formal_review_overlay = Polygon2D.new()
	_formal_review_overlay.name = "FormalReviewOverlay"
	_formal_review_overlay.polygon = packed
	_formal_review_overlay.color = Color(
		COLOR_FORMAL_REVIEW_OUTLINE.r,
		COLOR_FORMAL_REVIEW_OUTLINE.g,
		COLOR_FORMAL_REVIEW_OUTLINE.b,
		0.0
	)
	_formal_review_overlay.z_index = _flash_overlay.z_index + 1
	_formal_review_overlay.modulate = Color(1.0, 1.0, 1.0, 0.0)
	add_child(_formal_review_overlay)
	_formal_review_outline = Line2D.new()
	_formal_review_outline.name = "FormalReviewOutline"
	_formal_review_outline.default_color = COLOR_FORMAL_REVIEW_OUTLINE
	_formal_review_outline.width = 3.0
	_formal_review_outline.closed = true
	_formal_review_outline.antialiased = true
	_formal_review_outline.points = packed
	_formal_review_overlay.add_child(_formal_review_outline)
	_display_name = display_name

	# Compute polygon centroid — arithmetic mean of all vertex positions (1920×1080 map space)
	var centroid := Vector2.ZERO
	for pt: Vector2 in packed:
		centroid += pt
	if packed.size() > 0:
		centroid /= float(packed.size())
	var y_min := INF
	var y_max := -INF
	for pt: Vector2 in packed:
		if pt.y < y_min:
			y_min = pt.y
		if pt.y > y_max:
			y_max = pt.y
	# Convert viewport Y coords (0–1080) to UV space (0.0–1.0)
	# Viewport height = 1080.0 — matches VIEWPORT_HEIGHT in WorldMap.gd
	const VIEWPORT_H := 1080.0
	var uv_y_min := y_min / VIEWPORT_H
	var uv_y_max := y_max / VIEWPORT_H

	var mask_tex: Texture2D = load("res://assets/map/masks/" + id + "_mask.png") as Texture2D
	if mask_tex != null:
		var shader_res: Shader = load("res://assets/shaders/map_fill.gdshader") as Shader
		_shader_mat = ShaderMaterial.new()
		_shader_mat.shader = shader_res
		_shader_mat.set_shader_parameter("mask_texture", mask_tex)
		# GDD §9.5 — untouched state fill #1A2030
		_shader_mat.set_shader_parameter("base_colour", Color("#1A2030"))
		_shader_mat.set_shader_parameter("fill_amount", 0.0)
		_shader_mat.set_shader_parameter("country_uv_y_min", uv_y_min)
		_shader_mat.set_shader_parameter("country_uv_y_max", uv_y_max)
		_shader_mat.set_shader_parameter("border_glow_intensity", 0.0)
		_fill_sprite = Sprite2D.new()
		_fill_sprite.name = "FillSprite"
		_fill_sprite.texture = mask_tex
		_fill_sprite.centered = false # top-left origin — pixel (0,0) of texture = scene (0,0)
		# Scale mask from 2000×857 canvas to 1920×1080 viewport — matches WorldMap scale_x/scale_y
		_fill_sprite.scale = Vector2(1920.0 / 2000.0, 1080.0 / 857.0)
		_fill_sprite.position = Vector2.ZERO # align mask pixel-space with map polygon space
		_fill_sprite.texture_filter = CanvasItem.TEXTURE_FILTER_LINEAR
		_fill_sprite.material = _shader_mat
		add_child(_fill_sprite)
		# Label is added after this — it stays on top automatically

	# GDD §9.5 — Stage 1 primary text colour
	const COLOR_LABEL := Color("#8FBAAA")
	# GDD §9.5 / Phase 14.8 — font size 11px; font resource wired in Phase 14.8
	const LABEL_FONT_SIZE := 11

	var label := Label.new()
	label.name = "NameLabel"
	label.text = display_name
	label.add_theme_color_override("font_color", COLOR_LABEL)
	label.add_theme_font_size_override("font_size", LABEL_FONT_SIZE)
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	# Size the label generously so text is not clipped; pivot at centre so position = centroid
	label.custom_minimum_size = Vector2(120.0, 24.0)
	label.size = Vector2(120.0, 24.0)
	label.pivot_offset = label.size * 0.5
	label.position = centroid - label.pivot_offset
	# TODO Phase 14.8 — wire Inter-Regular.ttf once font assets are imported
	add_child(label)

	set_process_unhandled_input(true)


func set_sector_colours(colours: Dictionary) -> void:
	_sector_colours = colours


func update_infiltration(sector_data: Dictionary) -> void:
	if _shader_mat == null:
		return
	_sector_infiltration.merge(sector_data, true)

	var total := 0.0
	var count := 0
	for pct in _sector_infiltration.values():
		total += pct
		count += 1
	var avg_pct := (total / count) if count > 0 else 0.0

	var blended := Color(0, 0, 0, 0)
	var weight_sum := 0.0
	for sector_id in _sector_infiltration:
		var w: float = float(_sector_infiltration[sector_id])
		if _sector_colours.has(sector_id) and w > 0.0:
			blended.r += _sector_colours[sector_id].r * w
			blended.g += _sector_colours[sector_id].g * w
			blended.b += _sector_colours[sector_id].b * w
			weight_sum += w
	if weight_sum > 0.0:
		blended /= weight_sum
		blended.a = 1.0
	else:
		blended = Color("#00FFFF")  # GDD §2.8 — tech colour as default

	_shader_mat.set_shader_parameter("fill_amount", avg_pct / 100.0)
	_shader_mat.set_shader_parameter("fill_colour", blended)
	_shader_mat.set_shader_parameter("border_glow_intensity", avg_pct / 100.0)


func trigger_pushback_flash() -> void:
	if _flash_overlay == null:
		return
	if _flash_tween != null and _flash_tween.is_valid():
		_flash_tween.kill()
	_flash_overlay.color = Color(
		COLOR_PUSHBACK_FLASH.r,
		COLOR_PUSHBACK_FLASH.g,
		COLOR_PUSHBACK_FLASH.b,
		0.0
	)
	_flash_tween = create_tween()
	for i in range(FLASH_PULSE_COUNT):
		_flash_tween.tween_method(
			_set_flash_alpha,
			0.0, 0.55,
			FLASH_PULSE_DURATION
		)
		_flash_tween.tween_method(
			_set_flash_alpha,
			0.55, 0.0,
			FLASH_PULSE_DURATION
		)
	_flash_tween.tween_callback(func(): _set_flash_alpha(0.0))


func _set_flash_alpha(alpha: float) -> void:
	if _flash_overlay == null:
		return
	_flash_overlay.color = Color(
		COLOR_PUSHBACK_FLASH.r,
		COLOR_PUSHBACK_FLASH.g,
		COLOR_PUSHBACK_FLASH.b,
		alpha
	)


func trigger_formal_review() -> void:
	if _formal_review_overlay == null:
		return
	_formal_review_active = true
	if _formal_review_tween != null and _formal_review_tween.is_valid():
		_formal_review_tween.kill()
	_formal_review_overlay.modulate = Color(1.0, 1.0, 1.0, FORMAL_REVIEW_OUTLINE_OPACITY_MIN)
	_formal_review_tween = create_tween()
	_formal_review_tween.set_loops(0)
	_formal_review_tween.tween_property(
		_formal_review_overlay,
		"modulate:a",
		FORMAL_REVIEW_OUTLINE_OPACITY_MAX,
		FORMAL_REVIEW_PULSE_DURATION * 0.5
	).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	_formal_review_tween.tween_property(
		_formal_review_overlay,
		"modulate:a",
		FORMAL_REVIEW_OUTLINE_OPACITY_MIN,
		FORMAL_REVIEW_PULSE_DURATION * 0.5
	).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)


func clear_formal_review() -> void:
	_formal_review_active = false
	if _formal_review_overlay == null:
		return
	if _formal_review_tween != null and _formal_review_tween.is_valid():
		_formal_review_tween.kill()
	_formal_review_tween = create_tween()
	_formal_review_tween.tween_property(
		_formal_review_overlay,
		"modulate:a",
		0.0,
		0.3
	).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)


func _sync_status_effects(effects: Array) -> void:
	if effects.has("formal_review"):
		if not _formal_review_active:
			trigger_formal_review()
		return
	if _formal_review_active or (_formal_review_overlay != null and _formal_review_overlay.modulate.a > 0.0):
		clear_formal_review()


func _unhandled_input(event: InputEvent) -> void:
	if event is not InputEventMouseButton:
		return
	var mb := event as InputEventMouseButton
	if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
		return
	var local_pos := to_local(get_global_mouse_position())
	if Geometry2D.is_point_in_polygon(local_pos, _polygon):
		country_clicked.emit(country_id)
		get_viewport().set_input_as_handled()


