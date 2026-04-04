extends Node
## Persisted audio/video preferences (user://settings.cfg). Applied at boot and from pause menu.

const CONFIG_PATH := "user://settings.cfg"
const CFG_VERSION := 1

const SECTION := "settings"
const KEY_VERSION := "version"
const KEY_MUSIC_PCT := "music_pct"
const KEY_SFX_PCT := "sfx_pct"
const KEY_FULLSCREEN := "fullscreen"
const KEY_BORDERLESS := "borderless"
const KEY_WIN_W := "window_w"
const KEY_WIN_H := "window_h"

const BUS_MUSIC := &"Music"
const BUS_SFX := &"SFX"

## Candidate resolutions (16:9); filtered by screen size when building the menu.
const RESOLUTION_CANDIDATES: Array[Vector2i] = [
	Vector2i(3840, 2160),
	Vector2i(2560, 1440),
	Vector2i(1920, 1080),
	Vector2i(1600, 900),
	Vector2i(1366, 768),
	Vector2i(1280, 720),
]

var music_volume_pct: float = 80.0
var sfx_volume_pct: float = 100.0
var fullscreen: bool = false
var borderless: bool = false
var window_width: int = 1920
var window_height: int = 1080


func _ready() -> void:
	load_from_disk()
	call_deferred(&"_apply_all_deferred")


func _apply_all_deferred() -> void:
	apply_audio_buses()
	apply_video()


func load_from_disk() -> void:
	var c := ConfigFile.new()
	if c.load(CONFIG_PATH) != OK:
		_load_project_defaults()
		return
	if int(c.get_value(SECTION, KEY_VERSION, 0)) != CFG_VERSION:
		_load_project_defaults()
		return
	music_volume_pct = float(c.get_value(SECTION, KEY_MUSIC_PCT, 80.0))
	sfx_volume_pct = float(c.get_value(SECTION, KEY_SFX_PCT, 100.0))
	fullscreen = bool(c.get_value(SECTION, KEY_FULLSCREEN, false))
	borderless = bool(c.get_value(SECTION, KEY_BORDERLESS, false))
	window_width = int(c.get_value(SECTION, KEY_WIN_W, 1920))
	window_height = int(c.get_value(SECTION, KEY_WIN_H, 1080))
	_clamp_window_size_to_screen()


func _load_project_defaults() -> void:
	music_volume_pct = 80.0
	sfx_volume_pct = 100.0
	fullscreen = false
	borderless = false
	window_width = int(ProjectSettings.get_setting("display/window/size/viewport_width", 1920))
	window_height = int(ProjectSettings.get_setting("display/window/size/viewport_height", 1080))
	_clamp_window_size_to_screen()


func save_to_disk() -> void:
	var c := ConfigFile.new()
	c.set_value(SECTION, KEY_VERSION, CFG_VERSION)
	c.set_value(SECTION, KEY_MUSIC_PCT, music_volume_pct)
	c.set_value(SECTION, KEY_SFX_PCT, sfx_volume_pct)
	c.set_value(SECTION, KEY_FULLSCREEN, fullscreen)
	c.set_value(SECTION, KEY_BORDERLESS, borderless)
	c.set_value(SECTION, KEY_WIN_W, window_width)
	c.set_value(SECTION, KEY_WIN_H, window_height)
	c.save(CONFIG_PATH)


func apply_audio_buses() -> void:
	_set_bus_linear_percent(BUS_MUSIC, music_volume_pct)
	_set_bus_linear_percent(BUS_SFX, sfx_volume_pct)


func apply_video() -> void:
	var w: Window = _game_window()
	if w == null:
		return
	_clamp_window_size_to_screen()
	if fullscreen:
		w.borderless = false
		w.mode = Window.MODE_FULLSCREEN
	else:
		w.mode = Window.MODE_WINDOWED
		w.borderless = borderless
		w.size = Vector2i(window_width, window_height)
		_centre_window(w)


func set_music_volume_percent(pct: float) -> void:
	music_volume_pct = clampf(pct, 0.0, 100.0)
	_set_bus_linear_percent(BUS_MUSIC, music_volume_pct)
	save_to_disk()


func set_sfx_volume_percent(pct: float) -> void:
	sfx_volume_pct = clampf(pct, 0.0, 100.0)
	_set_bus_linear_percent(BUS_SFX, sfx_volume_pct)
	save_to_disk()


func set_fullscreen_enabled(on: bool) -> void:
	fullscreen = on
	if fullscreen:
		borderless = false
	apply_video()
	save_to_disk()


func set_borderless_enabled(on: bool) -> void:
	borderless = on and not fullscreen
	apply_video()
	save_to_disk()


func set_resolution_pixels(w: int, h: int) -> void:
	window_width = maxi(w, 640)
	window_height = maxi(h, 360)
	_clamp_window_size_to_screen()
	if not fullscreen:
		apply_video()
	save_to_disk()


func get_resolution_choices_for_screen() -> Array[Vector2i]:
	var w: Window = _game_window()
	var screen_sz := DisplayServer.screen_get_size(0 if w == null else w.current_screen)
	var out: Array[Vector2i] = []
	var seen := {}
	for cand: Vector2i in RESOLUTION_CANDIDATES:
		if cand.x <= screen_sz.x and cand.y <= screen_sz.y:
			var key := "%d,%d" % [cand.x, cand.y]
			if not seen.has(key):
				seen[key] = true
				out.append(cand)
	var cur := Vector2i(window_width, window_height)
	var cur_key := "%d,%d" % [cur.x, cur.y]
	if not seen.has(cur_key) and cur.x <= screen_sz.x and cur.y <= screen_sz.y:
		out.append(cur)
	out.sort_custom(func(a: Vector2i, b: Vector2i) -> bool: return a.x > b.x)
	return out


func _set_bus_linear_percent(bus_name: StringName, pct: float) -> void:
	var idx: int = AudioServer.get_bus_index(bus_name)
	if idx < 0:
		return
	var lin := clampf(pct / 100.0, 0.0, 1.0)
	if lin <= 0.0001:
		AudioServer.set_bus_volume_db(idx, -80.0)
	else:
		AudioServer.set_bus_volume_db(idx, linear_to_db(lin))


func _game_window() -> Window:
	var st: SceneTree = get_tree()
	if st == null or st.root == null:
		return null
	return st.root.get_window()


func _centre_window(w: Window) -> void:
	var scr: Vector2i = DisplayServer.screen_get_size(w.current_screen)
	w.position = (scr - w.size) / 2


func _clamp_window_size_to_screen() -> void:
	var w: Window = _game_window()
	var scr: Vector2i = DisplayServer.screen_get_size(0 if w == null else w.current_screen)
	window_width = clampi(window_width, 640, maxi(scr.x, 640))
	window_height = clampi(window_height, 360, maxi(scr.y, 360))
