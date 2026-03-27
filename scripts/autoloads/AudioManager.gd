extends Node

const SFX_POOL_SIZE := 8

var _sfx_players: Array[AudioStreamPlayer] = []
var _sfx_index := 0
var _sfx_streams: Dictionary = {}

func _ready() -> void:
	_sfx_streams["sector_unlock"] = preload("res://assets/audio/sfx/sector_unlock.wav")
	_sfx_streams["regulation_spike"] = preload("res://assets/audio/sfx/regulation_spike.wav")
	_sfx_streams["event_major"] = preload("res://assets/audio/sfx/event_major.wav")
	_sfx_streams["event_crisis"] = preload("res://assets/audio/sfx/event_crisis.wav")

	for i in range(SFX_POOL_SIZE):
		var player := AudioStreamPlayer.new()
		player.bus = "SFX"
		add_child(player)
		_sfx_players.append(player)

	if GameState.has_signal("sector_unlocked_changed"):
		GameState.sector_unlocked_changed.connect(_on_sector_unlocked_changed)

func play_sfx(key: String) -> void:
	if not _sfx_streams.has(key):
		push_warning("Unknown SFX key: %s" % key)
		return

	var player = _sfx_players[_sfx_index]
	player.stream = _sfx_streams[key]
	player.play()
	_sfx_index = (_sfx_index + 1) % SFX_POOL_SIZE

func play_music(key: String) -> void:
	pass

func _on_sector_unlocked_changed(country_id: String, sector_id: String, is_unlocked: bool) -> void:
	if is_unlocked:
		play_sfx("sector_unlock")
