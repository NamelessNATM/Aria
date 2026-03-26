extends Node

## Persisted player preferences (pause menu **System Settings** / wireframe parity).
const CFG_PATH := "user://aria_settings.cfg"

const RESOLUTIONS: Array[Vector2i] = [
	Vector2i(1280, 720),
	Vector2i(1920, 1080),
	Vector2i(2560, 1440),
	Vector2i(3840, 2160),
]

## 0 = Slow, 1 = Normal, 2 = Fast (matches OptionButton order in pause menu).
const DEFAULT_SPEED_LINEAR: Array[float] = [0.5, 1.0, 2.0]

## Overall output gain (Master bus). Music/SFX buses send into Master.
var master_volume: int = 100
var music_volume: int = 75
var sfx_volume: int = 90
var fullscreen: bool = false
var resolution_index: int = 1
var vsync: bool = true
var default_speed_index: int = 1
var show_influence_drift: bool = true


func _ready() -> void:
	load_from_disk()
	apply_audio()
	apply_video()
	apply_gameplay_speed()
	EventBus.show_influence_drift_changed.emit(show_influence_drift)


func load_from_disk() -> void:
	var c := ConfigFile.new()
	if c.load(CFG_PATH) != OK:
		return
	master_volume = clampi(int(c.get_value("settings", "master_volume", master_volume)), 0, 100)
	music_volume = clampi(int(c.get_value("settings", "music_volume", music_volume)), 0, 100)
	sfx_volume = clampi(int(c.get_value("settings", "sfx_volume", sfx_volume)), 0, 100)
	fullscreen = bool(c.get_value("settings", "fullscreen", fullscreen))
	resolution_index = clampi(int(c.get_value("settings", "resolution_index", resolution_index)), 0, RESOLUTIONS.size() - 1)
	vsync = bool(c.get_value("settings", "vsync", vsync))
	default_speed_index = clampi(int(c.get_value("settings", "default_speed_index", default_speed_index)), 0, DEFAULT_SPEED_LINEAR.size() - 1)
	show_influence_drift = bool(c.get_value("settings", "show_influence_drift", show_influence_drift))


func save_to_disk() -> void:
	var c := ConfigFile.new()
	c.set_value("settings", "master_volume", master_volume)
	c.set_value("settings", "music_volume", music_volume)
	c.set_value("settings", "sfx_volume", sfx_volume)
	c.set_value("settings", "fullscreen", fullscreen)
	c.set_value("settings", "resolution_index", resolution_index)
	c.set_value("settings", "vsync", vsync)
	c.set_value("settings", "default_speed_index", default_speed_index)
	c.set_value("settings", "show_influence_drift", show_influence_drift)
	c.save(CFG_PATH)


func apply_audio() -> void:
	_set_bus_volume_percent(&"Master", master_volume)
	_set_bus_volume_percent(&"Music", music_volume)
	_set_bus_volume_percent(&"SFX", sfx_volume)


func apply_video() -> void:
	DisplayServer.window_set_vsync_mode(
		DisplayServer.VSYNC_ENABLED if vsync else DisplayServer.VSYNC_DISABLED
	)
	var win := get_tree().root.get_window()
	if win == null:
		return
	var idx: int = clampi(resolution_index, 0, RESOLUTIONS.size() - 1)
	var sz: Vector2i = RESOLUTIONS[idx]
	if fullscreen:
		DisplayServer.window_set_mode(DisplayServer.WINDOW_MODE_FULLSCREEN)
	else:
		DisplayServer.window_set_mode(DisplayServer.WINDOW_MODE_WINDOWED)
	win.size = sz
	var screen: Vector2i = DisplayServer.screen_get_size(win.current_screen)
	win.position = (screen - sz) / 2


func apply_gameplay_speed() -> void:
	var spd: float = DEFAULT_SPEED_LINEAR[default_speed_index]
	GameState.game_speed = spd
	if not get_tree().paused:
		Engine.time_scale = spd


func _set_bus_volume_percent(bus_name: StringName, percent: int) -> void:
	var idx: int = AudioServer.get_bus_index(bus_name)
	if idx < 0:
		idx = AudioServer.get_bus_index(&"Master")
	if idx < 0:
		return
	var lin: float = clampf(float(percent) / 100.0, 0.0, 1.0)
	var db: float = -80.0 if percent <= 0 else linear_to_db(lin)
	AudioServer.set_bus_volume_db(idx, db)


func resolution_label_at(index: int) -> String:
	var sz: Vector2i = RESOLUTIONS[clampi(index, 0, RESOLUTIONS.size() - 1)]
	return "%d×%d" % [sz.x, sz.y]
