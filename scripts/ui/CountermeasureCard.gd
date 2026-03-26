extends PanelContainer

signal deploy_requested(countermeasure_id: String)
signal tooltip_requested(text: String, global_pos: Vector2)
signal tooltip_dismissed()

## Wireframe (`wireframe.jsx`) footer CTA: `bg-cyan-900 text-cyan-200`, `text-xs font-black tracking-widest`, optional cyan glow.

const COLOR_DEPLOY_BG := Color(0.08, 0.31, 0.39, 1)
const COLOR_DEPLOY_BG_HOVER := Color(0.1, 0.38, 0.48, 1)
const COLOR_DEPLOY_BG_DISABLED := Color(0.06, 0.12, 0.16, 1)

var _data: Dictionary = {}
var _countermeasure_id: String = ""
var _cooldown_total: float = 0.0
var _is_locked: bool = false
var _hovered: bool = false

var _sb_deploy_normal: StyleBoxFlat
var _sb_deploy_hover: StyleBoxFlat
var _sb_deploy_pressed: StyleBoxFlat
var _sb_deploy_disabled: StyleBoxFlat

@onready var _name_label: Label = $CardMargins/MainColumn/HeaderRow/CountermeasureName
@onready var _cost_label: Label = $CardMargins/MainColumn/HeaderRow/CostLabel
@onready var _effect_label: Label = $CardMargins/MainColumn/EffectLabel
@onready var _aria_label: Label = $CardMargins/MainColumn/AriaLabel
@onready var _cooldown_bar: ProgressBar = $CardMargins/MainColumn/CooldownBar
@onready var _cooldown_label: Label = $CardMargins/MainColumn/CooldownLabel
@onready var _deploy_button: Button = $CardMargins/MainColumn/DeployButton

func _ready() -> void:
	_build_deploy_styleboxes()
	_apply_deploy_styleboxes()
	_deploy_button.pressed.connect(_on_deploy_pressed)
	_deploy_button.mouse_entered.connect(_on_button_hover_enter)
	_deploy_button.mouse_exited.connect(_on_button_hover_exit)

func _build_deploy_styleboxes() -> void:
	_sb_deploy_normal = _make_deploy_stylebox(COLOR_DEPLOY_BG, 0.3)
	_sb_deploy_hover = _make_deploy_stylebox(COLOR_DEPLOY_BG_HOVER, 0.35)
	_sb_deploy_pressed = _make_deploy_stylebox(COLOR_DEPLOY_BG_HOVER, 0.25)
	_sb_deploy_disabled = _make_deploy_stylebox(COLOR_DEPLOY_BG_DISABLED, 0.0)


func _make_deploy_stylebox(bg: Color, shadow_a: float) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = bg
	sb.set_border_width_all(0)
	sb.set_corner_radius_all(6)
	sb.shadow_color = Color(0.024, 0.714, 0.831, shadow_a)
	sb.shadow_size = 12 if shadow_a > 0.0 else 0
	sb.content_margin_left = 12
	sb.content_margin_right = 12
	sb.content_margin_top = 10
	sb.content_margin_bottom = 10
	return sb

func _apply_deploy_styleboxes() -> void:
	_deploy_button.add_theme_stylebox_override(&"normal", _sb_deploy_normal)
	_deploy_button.add_theme_stylebox_override(&"hover", _sb_deploy_hover)
	_deploy_button.add_theme_stylebox_override(&"pressed", _sb_deploy_pressed)
	_deploy_button.add_theme_stylebox_override(&"disabled", _sb_deploy_disabled)

func setup(data: Dictionary) -> void:
	_data = data
	_countermeasure_id = String(_data.get("id", ""))
	_cooldown_total = maxf(float(_data.get("cooldown", 0.0)), 0.0)

	_name_label.text = String(_data.get("name", "UNKNOWN COUNTERMEASURE"))
	_cost_label.text = "CP: %d" % _get_effective_cost()
	_effect_label.text = String(_data.get("effect", {}).get("description", ""))
	_aria_label.text = _pick_aria_line()
	_aria_label.add_theme_font_size_override("font_size", 11)
	_cooldown_bar.max_value = _cooldown_total
	_deploy_button.text = "DEPLOY"
	_deploy_button.icon = null
	_effect_label.visible = false
	_aria_label.visible = false

	refresh_state()

func refresh_state() -> void:
	_update_cost_display()
	_update_cooldown_display()
	_update_deploy_button_state()
	_aria_label.text = _pick_aria_line()

func set_cooldown(remaining: float) -> void:
	var safe_remaining: float = maxf(remaining, 0.0)
	_cooldown_bar.value = safe_remaining
	if safe_remaining > 0.0:
		_cooldown_label.text = "COOLDOWN: %ds" % ceili(safe_remaining)
		_cooldown_bar.visible = true
		_update_deploy_button_state()
		_aria_label.text = _pick_aria_line()
	else:
		_update_cooldown_display()
		_update_deploy_button_state()
		_aria_label.text = _pick_aria_line()

func get_countermeasure_id() -> String:
	return _countermeasure_id

func set_locked(locked: bool) -> void:
	_is_locked = locked
	if _is_locked:
		_deploy_button.disabled = true
		_deploy_button.modulate = Color(0.55, 0.58, 0.62, 0.85)
	else:
		_deploy_button.modulate = Color(1, 1, 1)
		_update_deploy_button_state()

func _get_effective_cost() -> int:
	var base_cost: float = float(_data.get("cost", 0.0))
	var influence_drift: float = float(GameState.get("influence_drift") if GameState.get("influence_drift") != null else GameState.global_influence)
	var drift_mult: float = 1.0 + (influence_drift / 100.0) * 1.5
	var cost: float = base_cost * drift_mult
	var regulation_pct: float = _resolve_regulation_pct()

	# GDD §4.3 thresholds: >= 100 and <= 115 doubles cost, else >= 60 increases by 25%.
	if regulation_pct >= 100.0 and regulation_pct <= 115.0:
		cost *= 2.0
	elif regulation_pct >= 60.0:
		cost *= 1.25

	var special_rules: Array = _data.get("special_rules", [])
	for rule_var in special_rules:
		if not (rule_var is Dictionary):
			continue
		var rule: Dictionary = rule_var
		var condition: String = String(rule.get("condition", ""))
		if condition == "regulation_pct >= 60" and regulation_pct >= 60.0:
			cost *= float(rule.get("value", 1.0))

	return ceili(cost)

func _pick_aria_line() -> String:
	var aria_lines: Array = _data.get("aria_descriptions", [])
	if aria_lines.is_empty():
		return ""
	if CountermeasureEngine.is_on_cooldown(_countermeasure_id):
		return String(aria_lines[min(1, aria_lines.size() - 1)])
	if GameState.cp < _get_effective_cost():
		return String(aria_lines[min(2, aria_lines.size() - 1)])
	return String(aria_lines[0])

func _update_cost_display() -> void:
	var cost: int = _get_effective_cost()
	_cost_label.text = "CP: %d" % cost
	if GameState.cp < cost:
		_cost_label.modulate = Color(1, 0.4, 0.4)
	else:
		_cost_label.modulate = Color(1, 1, 1)

func _update_cooldown_display() -> void:
	var remaining: float = float(GameState.countermeasure_cooldowns.get(_countermeasure_id, 0.0))
	if remaining > 0.0:
		_cooldown_label.text = "COOLDOWN: %ds" % ceili(remaining)
		_cooldown_bar.value = remaining
		_cooldown_bar.visible = true
	else:
		_cooldown_label.text = "READY"
		_cooldown_bar.value = 0.0
		_cooldown_bar.visible = false

func _update_deploy_button_state() -> void:
	if _is_locked:
		_deploy_button.disabled = true
		_deploy_button.modulate = Color(0.55, 0.58, 0.62, 0.85)
		return
	var disabled: bool = CountermeasureEngine.is_on_cooldown(_countermeasure_id) or GameState.cp < _get_effective_cost()
	_deploy_button.disabled = disabled
	if disabled:
		_deploy_button.modulate = Color(0.65, 0.68, 0.72, 0.9)
	else:
		_deploy_button.modulate = Color(1, 1, 1)

func _on_deploy_pressed() -> void:
	if _countermeasure_id.is_empty():
		return
	deploy_requested.emit(_countermeasure_id)

func _on_button_hover_enter() -> void:
	if _hovered:
		return
	_hovered = true
	var tooltip_text: String = _name_label.text + "\n" + _effect_label.text + "\n" + _aria_label.text
	emit_signal("tooltip_requested", tooltip_text, _deploy_button.global_position)

func _on_button_hover_exit() -> void:
	_hovered = false
	emit_signal("tooltip_dismissed")

func _resolve_regulation_pct() -> float:
	var regulation_pct: Variant = GameState.get("regulation_pct")
	if regulation_pct != null:
		return float(regulation_pct)
	return float(GameState.regulation)
