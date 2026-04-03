extends Control

# ── Preloads ──────────────────────────────────────────────────────────────────
const UpgradePolygonPoints := preload("res://scenes/world_map/hud/UpgradePolygonPoints.gd")

# ── Colours ───────────────────────────────────────────────────────────────────
const COLOR_LOCKED       := Color(0.165, 0.208, 0.271)   # #2A3545
const COLOR_BG           := Color(0.039, 0.055, 0.078)   # #0A0E14
const CAPABILITY_ACCENT  := Color(0.0, 1.0, 0.8)        # #00FFCC
## Capability hex outer — upgrades_wireframe.html .state-owned / .state-purchasable / .state-locked
const CAP_HEX_OWNED      := Color(0.0, 0.667, 0.533)    # #00AA88
const CAP_HEX_PURCHASABLE := Color(0.290, 0.565, 0.851) # #4A90D9
const FONT_BOLD          := preload("res://assets/fonts/jetbrains_mono/JetBrainsMono-Bold.ttf")
## upgrades_wireframe: 40×40 SVG in w-12 h-12 (48px) box
const CAP_SYMBOL_PX_MAX := 48.0
const CAP_SYMBOL_PX_TARGET := 40.0

# ── Signals ───────────────────────────────────────────────────────────────────
signal node_hovered(upgrade_id: String)
signal node_unhovered(upgrade_id: String)
signal node_clicked(upgrade_id: String)

# ── Properties ─────────────────────────────────────────────────────────────────
var upgrade_id: String = ""
var tree_type:  String = "spread"
var is_owned:       bool = false
var is_purchasable: bool = false
var is_selected:    bool = false
var _accent: Color = Color.WHITE
var _icon_tex: Texture2D

const BASE_NODE := 96.0

# ── Setup ─────────────────────────────────────────────────────────────────────
func setup(
	uid: String,
	tree: String,
	owned: bool,
	purchasable: bool,
	accent: Color,
	icon_texture: Texture2D
) -> void:
	upgrade_id     = uid
	tree_type      = tree
	is_owned       = owned
	is_purchasable = purchasable
	_accent        = accent
	_icon_tex      = icon_texture
	custom_minimum_size = Vector2(BASE_NODE, BASE_NODE + 16)
	mouse_filter = Control.MOUSE_FILTER_STOP
	tooltip_text = ""
	queue_redraw()

func set_selected(sel: bool) -> void:
	is_selected = sel
	queue_redraw()

func _polygon_radii() -> Vector2:
	var m: float = minf(size.x, size.y)
	## Match proportions used for 96px nodes (46 / 40).
	return Vector2(m * 0.479, m * 0.417)

# ── Draw ──────────────────────────────────────────────────────────────────────
func _draw() -> void:
	var center := Vector2(size.x * 0.5, size.y * 0.5 - 4.0)
	var radii: Vector2 = _polygon_radii()
	var outer_r: float = radii.x
	var inner_r: float = radii.y

	var outer_color: Color
	var inner_fill: Color
	var icon_ink: Color
	var label_color: Color

	if tree_type == "capability":
		if is_owned:
			outer_color = CAP_HEX_OWNED
			inner_fill = Color(CAP_HEX_OWNED.r, CAP_HEX_OWNED.g, CAP_HEX_OWNED.b, 0.15)
		elif is_purchasable:
			outer_color = CAP_HEX_PURCHASABLE
			inner_fill = Color(CAP_HEX_PURCHASABLE.r, CAP_HEX_PURCHASABLE.g, CAP_HEX_PURCHASABLE.b, 0.15)
		else:
			outer_color = COLOR_LOCKED
			inner_fill = COLOR_BG
		icon_ink = CAPABILITY_ACCENT
		label_color = Color.WHITE
	else:
		if is_owned or is_purchasable:
			outer_color = _accent
			inner_fill = Color(_accent.r, _accent.g, _accent.b, 0.12)
			icon_ink = _accent
			label_color = _accent
		else:
			outer_color = COLOR_LOCKED
			inner_fill = COLOR_BG
			icon_ink = Color(0.45, 0.45, 0.45)
			label_color = Color(0.45, 0.45, 0.45)

	if is_selected:
		outer_color = Color.WHITE
		inner_fill = Color(1, 1, 1, 0.15)

	var outer_pts := UpgradePolygonPoints.for_tree(tree_type, center, outer_r)
	var inner_pts := UpgradePolygonPoints.for_tree(tree_type, center, inner_r)

	if is_selected:
		for i in 3:
			var glow_w: float = 4.0 + float(i) * 2.5
			var a: float = 0.28 - float(i) * 0.07
			draw_polyline(outer_pts + PackedVector2Array([outer_pts[0]]), Color(1, 1, 1, a), glow_w, true)

	draw_colored_polygon(outer_pts, outer_color)
	draw_colored_polygon(inner_pts, inner_fill)

	if tree_type == "capability":
		var cap_sym_px: float = _capability_symbol_pixel_size()
		var id_sz := 14
		var font: Font = FONT_BOLD
		var id_sz_vec := font.get_string_size(upgrade_id, HORIZONTAL_ALIGNMENT_CENTER, -1, id_sz)
		var id_top: float = 20.0
		var id_baseline_y: float = id_top + id_sz_vec.y * 0.8
		draw_string(
			font,
			Vector2(center.x - id_sz_vec.x * 0.5, id_baseline_y),
			upgrade_id,
			HORIZONTAL_ALIGNMENT_CENTER,
			-1,
			id_sz,
			label_color
		)
		var gap_below_id: float = 10.0
		var icon_c := Vector2(center.x, id_baseline_y + gap_below_id + cap_sym_px * 0.5)
		_draw_capability_symbol(icon_c, icon_ink, cap_sym_px)
	else:
		if _icon_tex != null:
			var iw: float = minf(32.0, size.x * 0.33)
			var rect := Rect2(center.x - iw * 0.5, center.y - iw * 0.5 - 6.0, iw, iw)
			## Preserve authored SVG stroke colours (e.g. red accents); dim when locked.
			var mod: Color = Color.WHITE if (is_owned or is_purchasable) else Color(0.45, 0.45, 0.45)
			draw_texture_rect(_icon_tex, rect, false, mod)
		else:
			_draw_fallback_icon(center - Vector2(0, 6.0), icon_ink)

		var font2: Font = FONT_BOLD
		var font_size := 10
		var text_size := font2.get_string_size(upgrade_id, HORIZONTAL_ALIGNMENT_CENTER, -1, font_size)
		var text_pos := Vector2(center.x - text_size.x * 0.5, center.y + 22.0)
		draw_string(font2, text_pos, upgrade_id, HORIZONTAL_ALIGNMENT_CENTER, -1, font_size, label_color)

	if not is_owned and not is_purchasable:
		draw_colored_polygon(outer_pts, Color(0, 0, 0, 0.55))


func _capability_symbol_pixel_size() -> float:
	var m: float = minf(size.x, size.y)
	return minf(CAP_SYMBOL_PX_MAX, minf(CAP_SYMBOL_PX_TARGET, m * 0.32))


## Wireframe getCapabilitySymbol — viewBox 0..32, stroke 1.5; centre maps to (16,16).
func _draw_capability_symbol(c: Vector2, ink: Color, target_px: float) -> void:
	var u: float = target_px / 32.0
	var sw: float = maxf(1.0, 1.5 * u)
	var vb := func(vx: float, vy: float) -> Vector2:
		return c + Vector2(vx - 16.0, vy - 16.0) * u
	draw_rect(Rect2(vb.call(8, 8), Vector2(16, 16) * u), Color.TRANSPARENT, false, sw, true)
	var segs: Array = [
		[12.0, 4.0, 12.0, 8.0], [16.0, 4.0, 16.0, 8.0], [20.0, 4.0, 20.0, 8.0],
		[12.0, 24.0, 12.0, 28.0], [16.0, 24.0, 16.0, 28.0], [20.0, 24.0, 20.0, 28.0],
		[4.0, 12.0, 8.0, 12.0], [4.0, 16.0, 8.0, 16.0], [4.0, 20.0, 8.0, 20.0],
		[24.0, 12.0, 28.0, 12.0], [24.0, 16.0, 28.0, 16.0], [24.0, 20.0, 28.0, 20.0],
	]
	for s in segs:
		var a: Array = s
		draw_line(vb.call(a[0], a[1]), vb.call(a[2], a[3]), ink, sw, true)
	draw_rect(Rect2(vb.call(12, 12), Vector2(8, 8) * u), ink, true)


func _draw_fallback_icon(c: Vector2, ink: Color) -> void:
	var s := 14.0
	if tree_type == "spread":
		draw_arc(c, s, 0, TAU, 32, ink, 2.0, true)
	elif tree_type == "detection":
		var pts := PackedVector2Array([
			c + Vector2(0, -s), c + Vector2(s, 0), c + Vector2(0, s), c + Vector2(-s, 0)
		])
		draw_polyline(pts + PackedVector2Array([pts[0]]), ink, 2.0, true)
	else:
		var h := s * 0.9
		draw_rect(Rect2(c.x - h, c.y - h, h * 2, h * 2), Color.TRANSPARENT, false, 1.5, true)
		draw_line(c + Vector2(-s, 0), c + Vector2(s, 0), ink, 1.5)
		draw_line(c + Vector2(0, -s), c + Vector2(0, s), ink, 1.5)

# ── Input ─────────────────────────────────────────────────────────────────────
func _gui_input(event: InputEvent) -> void:
	if event is InputEventMouseButton:
		if event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
			node_clicked.emit(upgrade_id)

func _notification(what: int) -> void:
	match what:
		NOTIFICATION_MOUSE_ENTER:
			node_hovered.emit(upgrade_id)
		NOTIFICATION_MOUSE_EXIT:
			node_unhovered.emit(upgrade_id)
