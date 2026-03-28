extends RefCounted
class_name SaveEngine
## Plain save I/O utility (not an autoload). Called by SaveManager. GDD §11.3, §11.3.1, §11.7.

const SAVE_DIR := "user://saves/"
const SLOT_PATH := "user://saves/slot_%d.sav"
const QUICKSAVE_PATH := "user://saves/quicksave.sav"
const SAVE_VERSION := "1.0"
const AUTOSAVE_INTERVAL_SEC := 300.0


static func ensure_save_dir() -> void:
	var abs_path := ProjectSettings.globalize_path(SAVE_DIR)
	if not DirAccess.dir_exists_absolute(abs_path):
		DirAccess.make_dir_recursive_absolute(abs_path)


static func save(slot: int) -> bool:
	ensure_save_dir()
	var save_data := {
		"version": SAVE_VERSION,
		"timestamp": Time.get_unix_time_from_system(),
		"game_state": GameState.serialise(),
	}
	var json_text := JSON.stringify(save_data)
	var path := SLOT_PATH % slot
	var f := FileAccess.open(path, FileAccess.WRITE)
	if f == null:
		return false
	f.store_string(json_text)
	return true


static func load(slot: int) -> bool:
	var path := SLOT_PATH % slot
	if not FileAccess.file_exists(path):
		return false
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		return false
	var raw: String = f.get_as_text()
	var result: Variant = JSON.parse_string(raw)
	if result == null:
		push_error("SaveEngine: corrupt save (parse failed), slot %d" % slot)
		return false
	if typeof(result) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save: slot %d" % slot)
		return false
	var d: Dictionary = result
	if not d.has("version"):
		push_error("SaveEngine: corrupt save: slot %d" % slot)
		return false
	if not d.has("game_state") or typeof(d["game_state"]) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save: slot %d" % slot)
		return false
	GameState.deserialise(d["game_state"])
	return true


static func quick_save() -> bool:
	ensure_save_dir()
	var save_data := {
		"version": SAVE_VERSION,
		"timestamp": Time.get_unix_time_from_system(),
		"game_state": GameState.serialise(),
	}
	var json_text := JSON.stringify(save_data)
	var f := FileAccess.open(QUICKSAVE_PATH, FileAccess.WRITE)
	if f == null:
		return false
	f.store_string(json_text)
	return true


static func quick_load() -> bool:
	if not FileAccess.file_exists(QUICKSAVE_PATH):
		return false
	var f := FileAccess.open(QUICKSAVE_PATH, FileAccess.READ)
	if f == null:
		return false
	var raw: String = f.get_as_text()
	var result: Variant = JSON.parse_string(raw)
	if result == null:
		push_error("SaveEngine: corrupt save (parse failed), quicksave")
		return false
	if typeof(result) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save: quicksave")
		return false
	var d: Dictionary = result
	if not d.has("version"):
		push_error("SaveEngine: corrupt save: quicksave")
		return false
	if not d.has("game_state") or typeof(d["game_state"]) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save: quicksave")
		return false
	GameState.deserialise(d["game_state"])
	return true


static func save_exists(slot: int) -> bool:
	return FileAccess.file_exists(SLOT_PATH % slot)


static func quicksave_exists() -> bool:
	return FileAccess.file_exists(QUICKSAVE_PATH)


static func any_save_exists() -> bool:
	return save_exists(0) or save_exists(1) or save_exists(2) or quicksave_exists()


static func get_save_meta(slot: int) -> Dictionary:
	return _meta_from_path(SLOT_PATH % slot)


static func get_most_recent_slot() -> int:
	var best_ts: float = -INF
	var best_slot: int = -2
	for s: int in range(3):
		if not save_exists(s):
			continue
		var meta := get_save_meta(s)
		if meta.is_empty():
			continue
		var ts: float = float(meta.get("timestamp", -INF))
		if ts > best_ts:
			best_ts = ts
			best_slot = s
	if quicksave_exists():
		var qmeta := _meta_from_path(QUICKSAVE_PATH)
		if not qmeta.is_empty():
			var qts: float = float(qmeta.get("timestamp", -INF))
			if qts > best_ts:
				best_ts = qts
				best_slot = -1
	if best_slot == -2:
		return -2
	return best_slot


static func _meta_from_path(path: String) -> Dictionary:
	if not FileAccess.file_exists(path):
		return {}
	var f := FileAccess.open(path, FileAccess.READ)
	if f == null:
		return {}
	var raw: String = f.get_as_text()
	var result: Variant = JSON.parse_string(raw)
	if result == null:
		push_error("SaveEngine: corrupt save (parse failed), path: %s" % path)
		return {}
	if typeof(result) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save (invalid root), path: %s" % path)
		return {}
	var d: Dictionary = result
	if not d.has("version"):
		push_error("SaveEngine: corrupt save (missing version), path: %s" % path)
		return {}
	if not d.has("game_state") or typeof(d["game_state"]) != TYPE_DICTIONARY:
		push_error("SaveEngine: corrupt save (missing game_state), path: %s" % path)
		return {}
	if not d.has("timestamp"):
		push_error("SaveEngine: corrupt save (missing timestamp), path: %s" % path)
		return {}
	var gs: Variant = d.get("game_state", {})
	var country_id: String = ""
	var difficulty: int = 0
	var run_time: float = 0.0
	if typeof(gs) == TYPE_DICTIONARY:
		var gsd: Dictionary = gs
		country_id = str(gsd.get("starting_country", ""))
		difficulty = int(gsd.get("difficulty", 0))
		run_time = float(gsd.get("run_time", 0.0))
	return {
		"version": d["version"],
		"timestamp": d["timestamp"],
		"country": country_id,
		"difficulty": difficulty,
		"run_time": run_time,
	}


static func delete_save(slot_id: String) -> bool:
	ensure_save_dir()
	var fname: String
	match slot_id:
		"quick":
			fname = "quicksave.sav"
		"1":
			fname = "slot_0.sav"
		"2":
			fname = "slot_1.sav"
		"3":
			fname = "slot_2.sav"
		_:
			return false
	var full_path := SAVE_DIR + fname
	if not FileAccess.file_exists(full_path):
		return false
	var dir := DirAccess.open("user://saves")
	if dir == null:
		return false
	return dir.remove(fname) == OK
