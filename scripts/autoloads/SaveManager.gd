extends Node

const SAVE_VERSION: String = "1.0"
const _SAVE_DIR: String = "user://saves/"
const SLOT_COUNT: int = 5  # slots 0–4 (0=quicksave, 1–3=manual, 4=autosave)

var _autosave_timer: Timer = null

func _ready() -> void:
	_ensure_save_dir()
	_autosave_timer = Timer.new()
	_autosave_timer.wait_time = 60.0
	_autosave_timer.one_shot = false
	_autosave_timer.autostart = false
	_autosave_timer.timeout.connect(_on_autosave_timeout)
	add_child(_autosave_timer)
	EventBus.state_reset.connect(_on_state_reset)

# ── Public API ────────────────────────────────────────────────────────────────

func save_game(slot: int) -> void:
	assert(slot >= 0 and slot < SLOT_COUNT, "SaveManager: invalid slot %d" % slot)
	var save_data: Dictionary = {
		"version": SAVE_VERSION,
		"timestamp": Time.get_unix_time_from_system(),
		"game_state": GameState.serialise(),
	}
	var json_text: String = JSON.stringify(save_data)
	_atomic_write(_get_save_path(slot), json_text)
	if OS.is_debug_build():
		print("[SaveManager] saved slot %d (%d bytes)" % [slot, json_text.length()])

func load_game(slot: int) -> bool:
	assert(slot >= 0 and slot < SLOT_COUNT, "SaveManager: invalid slot %d" % slot)
	var path: String = _get_save_path(slot)
	if not FileAccess.file_exists(path):
		push_error("[SaveManager] no save file at %s" % path)
		EventBus.ui_toast_requested.emit("No save file found in that slot.")
		return false
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		push_error("[SaveManager] failed to open %s (error %d)" % [path, FileAccess.get_open_error()])
		EventBus.ui_toast_requested.emit("Save file could not be read.")
		return false
	var raw: String = file.get_as_text()
	file.close()
	var parsed = JSON.parse_string(raw)
	if parsed == null or not parsed is Dictionary:
		push_error("[SaveManager] corrupt save at %s" % path)
		EventBus.ui_toast_requested.emit("Save file is corrupt.")
		return false
	var save_data: Dictionary = parsed
	var from_version: String = str(save_data.get("version", ""))
	var game_state_dict = save_data.get("game_state", null)
	if game_state_dict == null or not game_state_dict is Dictionary:
		push_error("[SaveManager] missing game_state in save at %s" % path)
		EventBus.ui_toast_requested.emit("Save file is corrupt.")
		return false
	if from_version != SAVE_VERSION:
		game_state_dict = migrate_save_data(game_state_dict, from_version)
	GameState.deserialise(game_state_dict)
	_autosave_timer.start()
	if OS.is_debug_build():
		print("[SaveManager] loaded slot %d (version %s)" % [slot, from_version])
	return true

func quick_save() -> void:
	save_game(0)

func quick_load() -> void:
	load_game(0)

func save_exists(slot: int) -> bool:
	return FileAccess.file_exists(_get_save_path(slot))

func get_slot_info(slot: int) -> Dictionary:
	var path := _get_save_path(slot)
	if not FileAccess.file_exists(path):
		return { "exists": false, "timestamp": "" }
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		return { "exists": false, "timestamp": "" }
	var raw := file.get_as_text()
	file.close()
	var parsed = JSON.parse_string(raw)
	if parsed == null or not parsed is Dictionary:
		return { "exists": false, "timestamp": "" }
	var unix: float = float(parsed.get("timestamp", 0.0))
	return { "exists": true, "timestamp": unix }

func migrate_save_data(d: Dictionary, from_version: String) -> Dictionary:
	# v1 stub — only one schema version at launch; extend per hop as versions increase
	push_warning("[SaveManager] unknown save version '%s' — loading as-is" % from_version)
	return d

# ── Autosave ──────────────────────────────────────────────────────────────────

func _on_state_reset() -> void:
	_autosave_timer.start()
	if OS.is_debug_build():
		print("[SaveManager] autosave timer started")

func _on_autosave_timeout() -> void:
	save_game(4)
	if OS.is_debug_build():
		print("[SaveManager] autosaved to slot 4")

# ── Internal helpers ──────────────────────────────────────────────────────────

func _get_save_path(slot: int) -> String:
	return _SAVE_DIR + "slot_%d.sav" % slot

func _ensure_save_dir() -> void:
	if not DirAccess.dir_exists_absolute(_SAVE_DIR):
		DirAccess.make_dir_recursive_absolute(_SAVE_DIR)

func _atomic_write(path: String, text: String) -> void:
	var tmp_path: String = path + ".tmp"
	var file := FileAccess.open(tmp_path, FileAccess.WRITE)
	if file == null:
		push_error("[SaveManager] failed to open tmp file %s (error %d)" % [tmp_path, FileAccess.get_open_error()])
		EventBus.ui_toast_requested.emit("Save failed — disk error.")
		return
	file.store_string(text)
	file.close()
	var dir := DirAccess.open(_SAVE_DIR)
	if dir == null:
		push_error("[SaveManager] failed to open save dir for rename")
		EventBus.ui_toast_requested.emit("Save failed — disk error.")
		return
	dir.rename(tmp_path, path)
