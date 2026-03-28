extends Node

## Pending regulation spikes from adversary actions (key -> local spike amount). Halved by threat_node_countered before apply.
var _pending_spikes: Dictionary = {} # "country_id:action_id" -> float
## Keys to flush at Phase 8 (THREAT collected or expired).
var _spike_apply_queue: Array = []


func _ready() -> void:
	EventBus.threat_node_countered.connect(_on_threat_node_countered)
	GameState.state_reset.connect(_on_state_reset)


func _on_state_reset() -> void:
	_pending_spikes.clear()
	_spike_apply_queue.clear()


func _spike_key(country_id: String, action_id: String) -> String:
	return "%s:%s" % [country_id, action_id]


## Call when an adversary action fires. Spike applies when the THREAT node is clicked or expires.
func notify_adversary_action(country_id: String, action_id: String, regulation_spike: float) -> void:
	var key := _spike_key(country_id, action_id)
	_pending_spikes[key] = regulation_spike
	EventBus.adversary_action_fired.emit(country_id, action_id)


func _on_threat_node_countered(country_id: String, action_id: String) -> void:
	var key := _spike_key(country_id, action_id)
	if not _pending_spikes.has(key):
		return
	_pending_spikes[key] = float(_pending_spikes[key]) * 0.5


## BurstNodeManager: queue applying the current pending amount (after any halving) at next Phase 8.
func schedule_apply_pending_spike(country_id: String, action_id: String) -> void:
	var key := _spike_key(country_id, action_id)
	if not _pending_spikes.has(key):
		return
	if key in _spike_apply_queue:
		return
	_spike_apply_queue.append(key)


## WorldMap Phase 8 — after threat_node_countered can halve pending amounts in the same frame.
func apply_pending_spikes_phase() -> void:
	if _spike_apply_queue.is_empty():
		return
	var keys: Array = _spike_apply_queue.duplicate()
	_spike_apply_queue.clear()
	for key in keys:
		if not _pending_spikes.has(key):
			continue
		var amount: float = float(_pending_spikes[key])
		_pending_spikes.erase(key)
		var country_id: String = ""
		if key is String:
			var s: String = key
			var sep := s.find(":")
			if sep >= 0:
				country_id = s.substr(0, sep)
		if country_id.is_empty():
			continue
		RegulationEngine.apply_spike(amount, country_id)
