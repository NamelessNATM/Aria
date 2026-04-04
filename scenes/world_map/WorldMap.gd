extends Control
## §2.1 map shell; §2.3 country tiers, pushback stub, 100% celebration (GDD §2.8 / §9.5).
##
## Precedence: when pushback visual is active for a country, border and lit-dot colours use
## pushback red (#E74C3C) and tier pulse is skipped for that border (GDD §9.5).
## Celebration: one-shot per country per scene instance; flags cleared in _ready(). Save/load
## mid-run is out of scope for this implementation.

const _RouteLane := preload("res://scenes/world_map/WorldMapRoutePulseLane.gd")
const _AmbientLane := preload("res://scenes/world_map/WorldMapAmbientPulseLane.gd")
const _CelebrationPushback := preload("res://scenes/world_map/WorldMapCelebrationPushback.gd")
const _InfiltrationPoll := preload("res://scenes/world_map/WorldMapInfiltrationPoll.gd")
const _CPEngine := preload("res://scripts/systems/CPEngine.gd")
const _InfiltrationEngine := preload("res://scripts/systems/InfiltrationEngine.gd")
const _ControlEngine := preload("res://scripts/systems/ControlEngine.gd")
const _UpgradeEngine := preload("res://scripts/systems/UpgradeEngine.gd")
const _DetectionCheckpointEngine := preload("res://scripts/systems/DetectionCheckpointEngine.gd")
const _RegulationEngine := preload("res://scripts/systems/RegulationEngine.gd")
const _ResourceEngine := preload("res://scripts/systems/ResourceEngine.gd")
const _AdversaryEngine := preload("res://scripts/systems/AdversaryEngine.gd")
const _EventEngine := preload("res://scripts/systems/EventEngine.gd")
const _EndConditionEngine := preload("res://scripts/systems/EndConditionEngine.gd")
const VIEWBOX_SIZE := Vector2(2000.0, 857.0)

const COLOUR_BACKDROP := Color(0.0392157, 0.054902, 0.0784314, 1.0)
const COLOUR_OCEAN := Color(0.0509804, 0.0823529, 0.12549, 1.0)

@onready var _backdrop: ColorRect = $Backdrop as ColorRect
@onready var _ocean: ColorRect = $Ocean as ColorRect
@onready var _map_canvas: WorldMapMapCanvas = $MapCanvas as WorldMapMapCanvas
@onready var _burst_node_manager: BurstNodeManager = $BurstNodes as BurstNodeManager
@onready var _hud: Control = $HUD as Control ## Placeholder for later HUD chrome (§2.7+).
@onready var _formal_surrender_orchestrator: Node = $FormalSurrenderOrchestrator

var _route_lane: _RouteLane = _RouteLane.new()
var _ambient_lane: _AmbientLane = _AmbientLane.new()
var _celebration_pushback: _CelebrationPushback = _CelebrationPushback.new()
var _infiltration_poll: _InfiltrationPoll = _InfiltrationPoll.new()
var _cp_engine: _CPEngine = _CPEngine.new()
var _infiltration_engine: _InfiltrationEngine = _InfiltrationEngine.new()
var _control_engine: _ControlEngine = _ControlEngine.new()
var _upgrade_engine: _UpgradeEngine = _UpgradeEngine.new()
var _detection_checkpoint_engine: _DetectionCheckpointEngine = _DetectionCheckpointEngine.new()
var _regulation_engine: _RegulationEngine = _RegulationEngine.new()
var _resource_engine: _ResourceEngine = _ResourceEngine.new()
var _adversary_engine: _AdversaryEngine = _AdversaryEngine.new()
var _event_engine: _EventEngine = _EventEngine.new()
var _end_condition_engine: _EndConditionEngine = _EndConditionEngine.new()
var _upgrade_panel: Control

var _dot_pools: Dictionary = {}
var _dots_spread_lit: Dictionary = {}
var _dots_controlled_lit: Dictionary = {}
var _dots_pushback: Dictionary = {}

var _country_tiers: Dictionary = {}
var _border_pulse_acc_sec: Dictionary = {}
var _dots_lit_colours: Dictionary = {}

var _any_tier_pulses: bool = false
var _formal_review_pulse_acc_sec: float = 0.0

## Country detail slide-in (hud_wireframe parity); drives map outline when non-empty.
var _country_detail_selected_id: String = ""


func _ready() -> void:
	# Run shell entry: infiltration_map must match DataManager ids before any _draw() (map canvas reads it).
	if not GameState.consume_world_map_preserve_state():
		GameState.reset_for_new_run()
	_celebration_pushback.reset_session()
	_backdrop.color = COLOUR_BACKDROP
	_ocean.color = COLOUR_OCEAN
	# PASS: children must receive mouse input; IGNORE on an ancestor blocks all descendants (speed HUD buttons).
	_hud.mouse_filter = Control.MOUSE_FILTER_PASS
	if _hud.has_signal(&"upgrade_panel_requested"):
		_hud.upgrade_panel_requested.connect(_on_upgrade_panel_requested)
	var upgrade_panel_scene := load("res://scenes/world_map/hud/upgrade_panel_overlay.tscn")
	_upgrade_panel = upgrade_panel_scene.instantiate()
	add_child(_upgrade_panel)
	_upgrade_panel.setup(_upgrade_engine)
	EventBus.route_timer_fired.connect(_on_route_timer_fired)
	EventBus.adversary_action_fired.connect(_on_adversary_action_fired)
	_ambient_lane.initialise_from_backbone(WorldMapGraph.build_deduped_country_pairs())
	EventBus.country_seeded_changed.connect(_on_country_seeded_changed)
	_layout_map_area()
	_dot_pools = InfiltrationDotLatticeLayout.build_country_pools(
		DataManager.get_all_country_ids()
	)
	for country_id: Variant in _dot_pools:
		var cid: String = str(country_id)
		if not _border_pulse_acc_sec.has(cid):
			_border_pulse_acc_sec[cid] = 0.0
	_refresh_country_visuals_from_game_state()
	_infiltration_engine.initialise()
	_control_engine.initialise()
	_detection_checkpoint_engine.initialise()
	_detection_checkpoint_engine.set_adversary_engine(_adversary_engine)
	_regulation_engine.initialise()
	_adversary_engine.initialise(_regulation_engine)
	_event_engine.initialise(_regulation_engine)
	_end_condition_engine.initialise()
	set_process(true)
	call_deferred(&"_deferred_bind_country_detail_hud")


func _deferred_bind_country_detail_hud() -> void:
	if is_instance_valid(_hud) and _hud.has_method(&"bind_country_detail_world_map"):
		_hud.bind_country_detail_world_map(self)


func _exit_tree() -> void:
	if EventBus.route_timer_fired.is_connected(_on_route_timer_fired):
		EventBus.route_timer_fired.disconnect(_on_route_timer_fired)
	if EventBus.adversary_action_fired.is_connected(_on_adversary_action_fired):
		EventBus.adversary_action_fired.disconnect(_on_adversary_action_fired)
	if EventBus.country_seeded_changed.is_connected(_on_country_seeded_changed):
		EventBus.country_seeded_changed.disconnect(_on_country_seeded_changed)


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED:
		_layout_map_area()
	elif what == NOTIFICATION_VISIBILITY_CHANGED:
		set_process(is_visible_in_tree())


func get_map_rect() -> Rect2:
	return _compute_map_rect()

func get_route_pulses() -> Array:
	return _route_lane.pulses

func get_ambient_pulses() -> Array:
	return _ambient_lane.pulses

func get_aria_pulses() -> Array:
	return _ambient_lane.aria_pulses

func get_dot_pools() -> Dictionary:
	return _dot_pools

func get_dots_spread_lit() -> Dictionary:
	return _dots_spread_lit

func get_dots_controlled_lit() -> Dictionary:
	return _dots_controlled_lit

func get_dots_lit_colours() -> Dictionary:
	return _dots_lit_colours

func get_dots_pushback() -> Dictionary:
	return _dots_pushback

func get_country_tiers() -> Dictionary:
	return _country_tiers

func get_border_pulse_accum_sec() -> Dictionary:
	return _border_pulse_acc_sec

func get_formal_review_pulse_accum_sec() -> float:
	return _formal_review_pulse_acc_sec

func get_formal_surrender_pulse_t() -> float:
	if is_instance_valid(_formal_surrender_orchestrator):
		return _formal_surrender_orchestrator.get_formal_surrender_pulse_t()
	return 0.0

func get_pushback_active() -> Dictionary:
	return _dots_pushback

func get_celebration_fill_t() -> Dictionary:
	return _celebration_pushback.get_celebration_fill_t()

func get_celebration_particles_by_country() -> Dictionary:
	return _celebration_pushback.get_celebration_particles_by_country()


func get_country_detail_selected_id() -> String:
	return _country_detail_selected_id


## Forward map picks from the full-screen HUD layer (siblings do not receive unhandled gui_input).
func pick_country_at_world_local(world_map_local: Vector2) -> String:
	if not is_instance_valid(_map_canvas):
		return ""
	var local_on_canvas: Vector2 = world_map_local - _map_canvas.position
	return _map_canvas.pick_country_at_local(local_on_canvas)


## True when a burst was hit and collected (HUD forwards before country pick).
## Two-pass: exact country match, then generous proximity fallback to handle
## OS-level mouse offset (Linux/Wayland decoration, HiDPI rounding).
func try_consume_burst(picked_country_id: String, world_map_local: Vector2) -> bool:
	if not is_instance_valid(_burst_node_manager):
		return false
	var layer_local: Vector2 = world_map_local - _burst_node_manager.position
	return _burst_node_manager.try_handle_click(picked_country_id, layer_local)


func is_upgrade_panel_open() -> bool:
	return is_instance_valid(_upgrade_panel) and _upgrade_panel.visible


func close_upgrade_panel() -> void:
	if is_instance_valid(_upgrade_panel):
		_upgrade_panel.close()


func clear_country_detail_selection() -> void:
	_country_detail_selected_id = ""
	if is_instance_valid(_map_canvas):
		_map_canvas.queue_redraw()


func notify_country_detail_letterbox_click() -> void:
	if is_upgrade_panel_open():
		return
	if is_instance_valid(_hud) and _hud.has_method(&"country_detail_hide"):
		_hud.country_detail_hide()


func on_map_canvas_country_pick(picked_id: String) -> void:
	if picked_id.is_empty():
		if is_instance_valid(_hud) and _hud.has_method(&"country_detail_is_visible"):
			if bool(_hud.call(&"country_detail_is_visible")):
				if _hud.has_method(&"country_detail_hide"):
					_hud.country_detail_hide()
		return
	if picked_id == _country_detail_selected_id:
		if is_instance_valid(_hud) and _hud.has_method(&"country_detail_is_visible"):
			if bool(_hud.call(&"country_detail_is_visible")):
				if _hud.has_method(&"country_detail_hide"):
					_hud.country_detail_hide()
				return
	_country_detail_selected_id = picked_id
	if is_instance_valid(_map_canvas):
		_map_canvas.queue_redraw()
	if is_instance_valid(_hud) and _hud.has_method(&"country_detail_show"):
		_hud.country_detail_show(picked_id)


func _layout_map_area() -> void:
	if not is_node_ready():
		return
	var r := _compute_map_rect()
	_ocean.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_ocean.position = r.position
	_ocean.size = r.size
	_map_canvas.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_map_canvas.position = r.position
	_map_canvas.size = r.size
	_map_canvas.queue_redraw()
	_burst_node_manager.set_anchors_preset(Control.PRESET_TOP_LEFT)
	_burst_node_manager.position = r.position
	_burst_node_manager.size = r.size


func _compute_map_rect() -> Rect2:
	var avail := size
	if avail.x < 1.0 or avail.y < 1.0:
		return Rect2(Vector2.ZERO, Vector2.ZERO)
	var sx: float = avail.x / VIEWBOX_SIZE.x
	var sy: float = avail.y / VIEWBOX_SIZE.y
	var scale: float = minf(sx, sy)
	var w: float = VIEWBOX_SIZE.x * scale
	var h: float = VIEWBOX_SIZE.y * scale
	var x: float = (avail.x - w) * 0.5
	var y: float = (avail.y - h) * 0.5
	return Rect2(x, y, w, h)


func _run_simulation_tick(delta: float) -> void:
	# Phase 0 — Run clock (raw wall-clock delta; gated so presentation hold does not accrue time)
	if GameState.game_speed > 0.0:
		GameState.run_seconds += delta
	# Phase 1 — InfiltrationEngine (spread drift, route timers, transfer_spread)
	_infiltration_engine.tick(delta)
	# Phase 2 — ControlEngine (controlled_pct toward spread_pct via transfer_controlled)
	_control_engine.tick(delta)
	# Phase 3 — DetectionCheckpointEngine
	_detection_checkpoint_engine.tick(delta)
	# Phase 3.5 — AdversaryEngine IC pass (writes ic_current before RegulationEngine reads it)
	_adversary_engine.tick_ic(delta)
	# Phase 4 — RegulationEngine (local/global regulation accumulation; reads ic_current)
	_regulation_engine.tick(delta)
	# Phase 5 — AdversaryEngine action pass (reads up-to-date regulation state)
	_adversary_engine.tick_actions(delta)
	# Phase 6 — ResourceEngine (intelligence/compute rates, coupling, spread rates)
	_resource_engine.tick(delta)
	# Phase 7 — CPEngine (CP income, accumulator)
	_cp_engine.tick(delta)
	# Phase 8 — BurstNodeManager (GDD §1.2 — heartbeat, lifetimes, CP boost catch-up)
	_burst_node_manager.tick(delta)
	# Phase 9 — EventEngine (event evaluation)
	_event_engine.tick(delta)
	# Phase 10 — intentionally empty (get_global_influence() is on-demand, not tick-written)
	# Phase 11 — flush all deferred gameplay signals in _PHASE_8_ORDER
	DeferredSignalQueue.dispatch_deferred_signals()
	# Phase 12 — EndConditionEngine (checks lose/win after deferred signals are emitted)
	_end_condition_engine.tick(delta)
	GameState.current_tick += 1
	EventBus.simulation_tick_completed.emit()


func _process(delta: float) -> void:
	var visual_delta: float = delta * GameState.game_speed
	if GameState.game_speed > 0.0:
		_run_simulation_tick(delta)
	var needs_redraw := false
	if _route_lane.advance(visual_delta):
		needs_redraw = true
	if _ambient_lane.advance(visual_delta):
		needs_redraw = true
	if _celebration_pushback.step_celebrations(visual_delta):
		needs_redraw = true
	if _advance_border_pulse_accum(visual_delta):
		needs_redraw = true
	if _advance_formal_review_pulse_accum(visual_delta):
		needs_redraw = true
	if _poll_infiltration_dots():
		needs_redraw = true
	if _refresh_country_visuals_from_game_state():
		needs_redraw = true
	if needs_redraw or _ambient_visuals_need_frame():
		_map_canvas.queue_redraw()


func _ambient_visuals_need_frame() -> bool:
	return (
		_any_tier_pulses
		or _any_formal_review_visual_active()
		or _any_pushback_visual_active()
		or not _celebration_pushback.celebration_states.is_empty()
		or not _route_lane.pulses.is_empty()
		or not _ambient_lane.pulses.is_empty()
	)


func _advance_border_pulse_accum(delta: float) -> bool:
	if _dot_pools.is_empty():
		return false
	for country_id: Variant in _dot_pools:
		var cid: String = str(country_id)
		var acc: float = float(_border_pulse_acc_sec.get(cid, 0.0)) + delta
		_border_pulse_acc_sec[cid] = acc
	return _any_tier_pulses


func _advance_formal_review_pulse_accum(delta: float) -> bool:
	if GameState.coupling.formal_review_countries.is_empty():
		return false
	_formal_review_pulse_acc_sec += delta
	return true


func _any_formal_review_visual_active() -> bool:
	return not GameState.coupling.formal_review_countries.is_empty()


func _poll_infiltration_dots() -> bool:
	return _infiltration_poll.poll_lit_and_celebration(
		_dot_pools, _dots_spread_lit, _dots_controlled_lit, _dots_pushback, _map_canvas.size, _celebration_pushback
	)


func _refresh_country_visuals_from_game_state() -> bool:
	var r: Dictionary = _infiltration_poll.refresh_tiers_and_dot_colours(
		_dot_pools,
		_country_tiers,
		_dots_lit_colours,
		_dots_pushback,
		_any_tier_pulses
	)
	var pulse_any: bool = bool(r.get("pulse_any", false))
	_any_tier_pulses = pulse_any
	return bool(r.get("changed", false))


func _on_route_timer_fired(source_country_id: String, destination_country_id: String) -> void:
	_route_lane.spawn_between_anchors(source_country_id, destination_country_id)
	set_process(true)
	_map_canvas.queue_redraw()


func _any_pushback_visual_active() -> bool:
	for v: Variant in _dots_pushback.values():
		if int(v) > 0:
			return true
	return false


func _on_adversary_action_fired(country_id: String, action_id: String) -> void:
	if action_id != "detection_checkpoint_control":
		return
	if not GameState.capability.air_gap_breached:
		return
	_adversary_engine.on_air_gap_detected(country_id)


func _on_upgrade_panel_requested() -> void:
	if _upgrade_panel:
		_upgrade_panel.open()


func _on_country_seeded_changed(_country_id: String) -> void:
	_ambient_lane.initialise_from_backbone(WorldMapGraph.build_deduped_country_pairs())
