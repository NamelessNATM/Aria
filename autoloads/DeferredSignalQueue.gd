extends Node

class DeferredBusEntry:
	var signal_name: StringName
	var args: Array

const _PHASE_8_ORDER: Array[StringName] = [
	&"country_seeded_changed",
	&"pushback_triggered",
	&"regulation_threshold_crossed",
	&"adversary_action_fired",
	&"adversary_country_collapsed",
	&"event_fired",
	&"event_resolved",
]

var _queue: Array[DeferredBusEntry] = []


func queue_signal(signal_name: StringName, args: Array = []) -> void:
	var entry := DeferredBusEntry.new()
	entry.signal_name = signal_name
	entry.args = args
	_queue.append(entry)


func dispatch_deferred_signals() -> void:
	# GDD §11.5 Phase 8 — dispatch order (steps 1–7); FIFO within each signal name (per-type FIFO).
	for sig: StringName in _PHASE_8_ORDER:
		var next_queue: Array[DeferredBusEntry] = []
		for entry: DeferredBusEntry in _queue:
			if entry.signal_name == sig:
				EventBus.callv("emit_signal", [entry.signal_name] + entry.args)
			else:
				next_queue.append(entry)
		_queue = next_queue
	_queue.clear()
