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
const COLOR_FULLY_CONTROLLED := Color("#FFFFFF")
const FULLY_CONTROLLED_FILL_TRANSITION := 0.6
const FULLY_CONTROLLED_BORDER_INTENSITY := 0.0   # GDD §2.8 — fill IS the reward; exterior halo removed at full control
const CELEBRATION_PARTICLE_COUNT := 18
const CELEBRATION_PARTICLE_TRAVEL_MIN := 40.0
const CELEBRATION_PARTICLE_TRAVEL_MAX := 80.0
const CELEBRATION_PARTICLE_DURATION := 0.8
const CELEBRATION_PARTICLE_FADE_START := 0.5
const CELEBRATION_PARTICLE_SIZE := 3.0
const CELEBRATION_PARTICLE_ALPHA := 0.85
const ARIA_WATERMARK_OPACITY := 0.18
const ARIA_WATERMARK_SIZE := 48.0
var _flash_overlay: Polygon2D = null
var _flash_tween: Tween = null
var _formal_review_overlay: Polygon2D = null
var _formal_review_outline: Line2D = null
var _formal_review_tween: Tween = null
var _formal_review_active: bool = false
var _fully_controlled: bool = false
var _celebration_tween: Tween = null
var _watermark_node: Node2D = null
var _tooltip_root: PanelContainer = null
var _tt_name_label: Label = null
var _tt_type_label: Label = null
var _tt_infil_label: Label = null
var _tt_stars_label: Label = null
var _mouse_inside: bool = false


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
		_shader_mat.set_shader_parameter("border_glow_colour", Color("#00FFFF"))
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
	_build_tooltip_ui()

	set_process_unhandled_input(true)


func get_centroid() -> Vector2:
	var centroid := Vector2.ZERO
	for pt: Vector2 in _polygon:
		centroid += pt
	if _polygon.size() > 0:
		centroid /= float(_polygon.size())
	return centroid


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
	_shader_mat.set_shader_parameter("border_glow_colour", blended)
	# Trigger celebration once when all sectors reach 100%
	if avg_pct >= 100.0 and not _fully_controlled:
		trigger_fully_controlled()


func trigger_fully_controlled() -> void:
	# Guard: fires once only, never repeats
	if _fully_controlled or _shader_mat == null:
		return
	_fully_controlled = true
	# 1. Transition fill to white over FULLY_CONTROLLED_FILL_TRANSITION seconds
	if _celebration_tween != null and _celebration_tween.is_valid():
		_celebration_tween.kill()
	_celebration_tween = create_tween()
	_celebration_tween.set_trans(Tween.TRANS_SINE)
	_celebration_tween.set_ease(Tween.EASE_IN_OUT)
	_celebration_tween.tween_method(
		_set_fill_colour_toward_white,
		0.0,
		1.0,
		FULLY_CONTROLLED_FILL_TRANSITION
	)
	_celebration_tween.parallel().tween_method(
		_set_border_colour_toward_white,
		0.0,
		1.0,
		FULLY_CONTROLLED_FILL_TRANSITION
	)
	# 2. Fade border glow intensity out in lockstep with celebration transition
	_celebration_tween.parallel().tween_method(
		_set_border_intensity_to_zero,
		_shader_mat.get_shader_parameter("border_glow_intensity"),
		0.0,
		FULLY_CONTROLLED_FILL_TRANSITION
	)
	# 3. Spawn particle burst
	_spawn_celebration_particles()
	# 4. Place ARIA watermark placeholder (art pending Phase 14)
	_place_watermark_placeholder()


func _set_fill_colour_toward_white(t: float) -> void:
	if _shader_mat == null:
		return
	var current: Color = _shader_mat.get_shader_parameter("fill_colour")
	var white := COLOR_FULLY_CONTROLLED
	_shader_mat.set_shader_parameter("fill_colour", current.lerp(white, t))


func _set_border_colour_toward_white(t: float) -> void:
	if _shader_mat == null:
		return
	var current: Color = _shader_mat.get_shader_parameter("border_glow_colour")
	_shader_mat.set_shader_parameter("border_glow_colour", current.lerp(COLOR_FULLY_CONTROLLED, t))


func _set_border_intensity_to_zero(t: float) -> void:
	if _shader_mat == null:
		return
	_shader_mat.set_shader_parameter("border_glow_intensity", t)


func _spawn_celebration_particles() -> void:
	# Compute country centroid as spawn origin
	var centroid := Vector2.ZERO
	for v in _polygon:
		centroid += v
	if _polygon.size() > 0:
		centroid /= float(_polygon.size())
	for i in range(CELEBRATION_PARTICLE_COUNT):
		var p := _ParticleSprite.new()
		p.position = centroid + Vector2(
			randf_range(-8.0, 8.0),
			randf_range(-8.0, 8.0)
		)
		var angle := randf() * TAU
		var dist := randf_range(CELEBRATION_PARTICLE_TRAVEL_MIN, CELEBRATION_PARTICLE_TRAVEL_MAX)
		p.target = centroid + Vector2(cos(angle), sin(angle)) * dist
		p.lifetime = CELEBRATION_PARTICLE_DURATION
		p.fade_start = CELEBRATION_PARTICLE_FADE_START
		p.particle_alpha = CELEBRATION_PARTICLE_ALPHA
		p.particle_size = CELEBRATION_PARTICLE_SIZE
		add_child(p)


func _place_watermark_placeholder() -> void:
	# Phase 14 art not yet imported — create a sized placeholder node so the
	# wiring point exists. Replace Node2D with Sprite2D and assign texture in Phase 14.
	if _watermark_node != null:
		return
	var centroid := Vector2.ZERO
	for v in _polygon:
		centroid += v
	if _polygon.size() > 0:
		centroid /= float(_polygon.size())
	_watermark_node = Node2D.new()
	_watermark_node.name = "ARIAWatermark"
	_watermark_node.position = centroid
	_watermark_node.modulate.a = ARIA_WATERMARK_OPACITY
	add_child(_watermark_node)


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


func _build_tooltip_ui() -> void:
	if _tooltip_root != null:
		return
	_tooltip_root = PanelContainer.new()
	_tooltip_root.name = "TooltipRoot"
	_tooltip_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_tooltip_root.visible = false
	_tooltip_root.z_index = 10
	_tooltip_root.position = Vector2(16.0, -80.0)
	add_child(_tooltip_root)

	var box := VBoxContainer.new()
	box.name = "TooltipVBox"
	box.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_tooltip_root.add_child(box)

	_tt_name_label = Label.new()
	_tt_name_label.name = "TooltipNameLabel"
	_tt_name_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_tt_name_label.add_theme_font_size_override("font_size", 12)
	box.add_child(_tt_name_label)

	_tt_type_label = Label.new()
	_tt_type_label.name = "TooltipTypeLabel"
	_tt_type_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	box.add_child(_tt_type_label)

	_tt_infil_label = Label.new()
	_tt_infil_label.name = "TooltipInfiltrationLabel"
	_tt_infil_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	box.add_child(_tt_infil_label)

	_tt_stars_label = Label.new()
	_tt_stars_label.name = "TooltipStarsLabel"
	_tt_stars_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	box.add_child(_tt_stars_label)


func _on_mouse_entered() -> void:
	if _tooltip_root == null:
		return
	var cdata: Dictionary = DataManager.get_country(country_id)
	_tt_name_label.text = _display_name
	_tt_type_label.text = str(cdata.get("type", ""))
	_tt_infil_label.text = "Avg: " + _get_avg_infiltration_str()
	_tt_stars_label.text = _get_star_string(int(cdata.get("difficulty_value", 1)))
	_tooltip_root.visible = true


func _on_mouse_exited() -> void:
	if _tooltip_root == null:
		return
	_tooltip_root.visible = false


func _get_avg_infiltration_str() -> String:
	if _sector_infiltration.is_empty():
		return "0.0%"
	var total := 0.0
	var count := 0
	for pct in _sector_infiltration.values():
		total += float(pct)
		count += 1
	if count == 0:
		return "0.0%"
	var avg := snappedf(total / float(count), 0.1)
	return "%.1f%%" % avg


func _get_star_string(difficulty_value: int) -> String:
	var clamped := clampi(difficulty_value, 1, 4)
	return "★".repeat(clamped) + "☆".repeat(4 - clamped)


func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseMotion:
		var local_motion_pos := to_local(get_global_mouse_position())
		var is_inside := Geometry2D.is_point_in_polygon(local_motion_pos, _polygon)
		if is_inside and not _mouse_inside:
			_mouse_inside = true
			_on_mouse_entered()
		elif not is_inside and _mouse_inside:
			_mouse_inside = false
			_on_mouse_exited()
		return
	if event is not InputEventMouseButton:
		return
	var mb := event as InputEventMouseButton
	if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
		return
	var local_pos := to_local(get_global_mouse_position())
	if Geometry2D.is_point_in_polygon(local_pos, _polygon):
		country_clicked.emit(country_id)
		get_viewport().set_input_as_handled()


# Lightweight particle that travels outward and fades — no GPUParticles2D dependency.
class _ParticleSprite extends Node2D:
	var target: Vector2 = Vector2.ZERO
	var lifetime: float = 0.8
	var fade_start: float = 0.5
	var particle_alpha: float = 0.85
	var particle_size: float = 3.0
	var _elapsed: float = 0.0
	var _origin: Vector2 = Vector2.ZERO
	var _rect: ColorRect

	func _ready() -> void:
		_origin = position
		_rect = ColorRect.new()
		_rect.size = Vector2(particle_size, particle_size)
		_rect.pivot_offset = _rect.size * 0.5
		_rect.position = -_rect.pivot_offset
		_rect.color = Color(1.0, 1.0, 1.0, particle_alpha)
		add_child(_rect)

	func _process(delta: float) -> void:
		_elapsed += delta
		var t := clampf(_elapsed / lifetime, 0.0, 1.0)
		position = _origin.lerp(target, t)
		if _elapsed >= fade_start:
			var fade_t := clampf((_elapsed - fade_start) / (lifetime - fade_start), 0.0, 1.0)
			_rect.color.a = lerpf(particle_alpha, 0.0, fade_t)
		if _elapsed >= lifetime:
			queue_free()
