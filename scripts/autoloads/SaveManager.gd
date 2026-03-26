extends Node

## Autoload may parse before `class_name` is registered; preload guarantees resolution.
const SaveEngine := preload("res://scripts/autoloads/SaveEngine.gd")

signal save_completed(slot_label: String, success: bool)
signal load_completed(slot_label: String, success: bool)


func _ready() -> void:
	var timer := Timer.new()
	timer.name = "AutosaveTimer"
	timer.wait_time = SaveEngine.AUTOSAVE_INTERVAL_SEC
	timer.one_shot = false
	timer.autostart = false
	timer.timeout.connect(_on_autosave_tick)
	add_child(timer)


func save_game(slot: int) -> void:
	var success := SaveEngine.save(slot)
	save_completed.emit("Slot %d" % (slot + 1), success)


func load_game(slot: int) -> void:
	var success := SaveEngine.load(slot)
	load_completed.emit("Slot %d" % (slot + 1), success)


func quick_save() -> void:
	var success := SaveEngine.quick_save()
	save_completed.emit("Quick Save", success)


func quick_load() -> void:
	var success := SaveEngine.quick_load()
	load_completed.emit("Quick Load", success)


func save_exists(slot: int) -> bool:
	return SaveEngine.save_exists(slot)


func delete_save(slot_id: String) -> bool:
	return SaveEngine.delete_save(slot_id)


func has_continue_available() -> bool:
	return SaveEngine.any_save_exists()


## Restore last run into GameState. Returns false if nothing to load (caller may start a fresh run).
func try_continue_run() -> bool:
	var best: int = SaveEngine.get_most_recent_slot()
	if best == -2:
		return false
	if best == -1:
		return SaveEngine.quick_load()
	return SaveEngine.load(best)


func get_continue_timestamp() -> String:
	var best: int = SaveEngine.get_most_recent_slot()
	if best == -2:
		return ""
	var meta: Dictionary
	if best == -1:
		meta = SaveEngine._meta_from_path(SaveEngine.QUICKSAVE_PATH)
	else:
		meta = SaveEngine.get_save_meta(best)
	if meta.is_empty() or not meta.has("timestamp"):
		return ""
	return Time.get_datetime_string_from_unix_time(int(meta["timestamp"]))


func start_autosave() -> void:
	$AutosaveTimer.start()


func stop_autosave() -> void:
	$AutosaveTimer.stop()


func _on_autosave_tick() -> void:
	SaveEngine.quick_save()
