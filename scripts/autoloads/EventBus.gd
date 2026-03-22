extends Node

signal cp_changed(new_value: float)
signal regulation_changed(new_value: float)
signal infiltration_changed(country_id: String, sector_id: String, new_value: float)
signal upgrade_purchased(upgrade_id: String)
signal burst_collected(amount: float)
signal event_fired(event_id: String)
signal tone_changed(new_stage: int)
signal stage_advanced(new_stage: int)
signal game_over(reason: String)
signal game_won(ending_id: String)
