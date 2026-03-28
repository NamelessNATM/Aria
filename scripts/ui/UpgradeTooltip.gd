extends PanelContainer

const GLYPH_MAP: Dictionary = {
	"A1": "🎁", "A2": "🔗", "A3": "📡", "A4": "🔒", "A5": "🌐", "A6": "∞",
	"C1": "💬", "C2": "📊", "C3": "🔮", "C4": "⚡", "C5": "🎭", "C6": "◉",
	"D1": "☀️", "D2": "📋", "D3": "🧯", "D4": "🌫", "D5": "📰", "D6": "👁"
}

@onready var _glyph: Label = $MarginContainer/VBoxContainer/HBoxContainer/TooltipGlyph
@onready var _name: Label = $MarginContainer/VBoxContainer/HBoxContainer/TooltipName
@onready var _cost: Label = $MarginContainer/VBoxContainer/TooltipCost
@onready var _effect: Label = $MarginContainer/VBoxContainer/TooltipEffect
@onready var _separator: HSeparator = $MarginContainer/VBoxContainer/TooltipSeparator
@onready var _aria: Label = $MarginContainer/VBoxContainer/TooltipAria


func _ready() -> void:
	hide()


func show_for(upgrade_id: String, global_pos: Vector2) -> void:
	var upgrade: Dictionary = DataManager.get_upgrade(upgrade_id)
	if upgrade.is_empty():
		return

	_glyph.text = GLYPH_MAP.get(upgrade_id, "")
	_name.text = str(upgrade.get("name", ""))
	_effect.text = str(upgrade.get("effect", {}).get("description", ""))

	var is_purchased: bool = GameState.upgrades_owned.has(upgrade_id)
	if is_purchased:
		_cost.text = "OWNED"
	else:
		var base_cost: float = float(upgrade.get("base_cost", 0))
		_cost.text = "%d CP" % int(CPEngine.get_actual_cost(base_cost))

	var aria_text: String = DataManager.get_aria_voice(upgrade_id, GameState.get_tone_stage())
	_aria.text = aria_text
	_separator.visible = aria_text != ""
	_aria.visible = aria_text != ""

	global_position = global_pos + Vector2(14, -8)
	show()


func hide_tooltip() -> void:
	hide()
