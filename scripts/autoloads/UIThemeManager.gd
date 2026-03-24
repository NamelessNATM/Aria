extends Node

## UIThemeManager — GDD §9.6
## Lerps all UI colour values across tone stage transitions over 30 seconds.
## update_stage(new_stage) begins a lerp toward the new target theme.
## tick(delta) must be called each frame by ToneEngine (already wired).
## Consumers read interpolated colours via get_current_colour(key).
## Colour keys: "panel_bg", "panel_border", "primary_text", "accent", "status_bar_bg"

const LERP_DURATION := 30.0  # GDD §9.6

var current_theme: Dictionary = {}
var target_theme: Dictionary = {}
var lerp_progress: float = 0.0

var _lerp_active: bool = false
var _current_stage: int = 1

func _ready() -> void:
	# Boot: snap to current tone stage immediately — no lerp on first load
	var boot_stage: int = GameState.tone_stage if GameState.tone_stage > 0 else 1
	_current_stage = boot_stage
	var boot_data: Dictionary = DataManager.get_theme(boot_stage)
	current_theme = _theme_to_colour_dict(boot_data)
	target_theme = current_theme.duplicate()
	lerp_progress = 1.0
	_lerp_active = false
	EventBus.tone_changed.connect(update_stage)

func update_stage(new_stage: int) -> void:
	if new_stage == _current_stage:
		return
	_current_stage = new_stage
	var raw: Dictionary = DataManager.get_theme(new_stage)
	if raw.is_empty():
		return
	target_theme = _theme_to_colour_dict(raw)
	lerp_progress = 0.0
	_lerp_active = true

func tick(delta: float) -> void:
	if not _lerp_active:
		return
	lerp_progress = minf(lerp_progress + delta / LERP_DURATION, 1.0)
	for key in target_theme:
		if current_theme.has(key):
			current_theme[key] = current_theme[key].lerp(target_theme[key], lerp_progress)
		else:
			current_theme[key] = target_theme[key]
	if lerp_progress >= 1.0:
		_lerp_active = false

func get_current_colour(key: String) -> Color:
	if current_theme.has(key):
		return current_theme[key]
	push_warning("UIThemeManager: get_current_colour() — unknown key: %s" % key)
	return Color.BLACK

func get_current_font(_key: String) -> Font:
	# TODO Phase 14.8 — return Inter-Regular.ttf for stages 1–2,
	# JetBrainsMono-Regular.ttf for stages 3–5 once font assets exist.
	return null

# ── Internal ──────────────────────────────────────────────────────────────────

func _theme_to_colour_dict(raw: Dictionary) -> Dictionary:
	# Extracts only the colour keys from a raw DataManager theme dict.
	# Non-colour keys (corner_radius, scanline_opacity, panel_bg_opacity)
	# are intentionally excluded — consumers read those direct from DataManager.get_theme().
	var colour_keys := ["panel_bg", "panel_border", "primary_text", "accent", "status_bar_bg"]
	var out: Dictionary = {}
	for k in colour_keys:
		if raw.has(k):
			out[k] = Color(raw[k])
	return out
