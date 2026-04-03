extends Control

const MAIN_MENU_SCENE := "res://scenes/main_menu/main_menu.tscn"
# [COUNTRY-SELECT-STUB] Replace with country_select.tscn path when §9.x is built.
const COUNTRY_SELECT_SCENE := "res://scenes/country_select/country_select.tscn"
const RunScoreCalculator = preload("res://scripts/systems/RunScoreCalculator.gd")

@onready var _title_label: Label = $Layout/TitleLabel
@onready var _score_label: Label = $Layout/ScoreLabel
@onready var _run_time_label: Label = $Layout/RunTimeLabel
@onready var _countries_label: Label = $Layout/CountriesLabel
@onready var _regulation_label: Label = $Layout/RegulationLabel
@onready var _upgrades_label: Label = $Layout/UpgradesLabel
@onready var _rating_label: Label = $Layout/RatingLabel
@onready var _primary_button: Button = $Layout/PrimaryButton

@export var screen_title: String = "RUN COMPLETE"
@export var primary_button_label: String = "CONTINUE"
@export var try_again_mode: bool = false

func _ready() -> void:
	_title_label.text = screen_title
	_primary_button.text = primary_button_label
	_score_label.text = "Score: %d" % int(GameState.last_run_final_score)
	_run_time_label.text = "Run Time: %s" % _format_seconds(GameState.last_run_run_seconds)
	_countries_label.text = "Countries Controlled: %d" % GameState.last_run_countries_controlled
	_regulation_label.text = "Regulation at End: %.1f%%" % GameState.last_run_global_regulation_end
	_upgrades_label.text = "Upgrades Purchased: %d" % GameState.last_run_upgrades_purchased_count
	var rating := RunScoreCalculator.circuit_board_rating(GameState.last_run_final_score)
	_rating_label.text = "Rating: %s" % "⬡".repeat(rating) if rating > 0 else "Rating: —"
	_primary_button.pressed.connect(_on_primary_pressed)

func _on_primary_pressed() -> void:
	GameState.reset_for_new_run()
	if try_again_mode:
		if ResourceLoader.exists(COUNTRY_SELECT_SCENE):
			get_tree().change_scene_to_file(COUNTRY_SELECT_SCENE)
		else:
			# [COUNTRY-SELECT-STUB] Fall back to main menu until country_select.tscn is built.
			get_tree().change_scene_to_file(MAIN_MENU_SCENE)
	else:
		get_tree().change_scene_to_file(MAIN_MENU_SCENE)

static func _format_seconds(total: float) -> String:
	var t := int(total)
	return "%02d:%02d" % [t / 60, t % 60]
