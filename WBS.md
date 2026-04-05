# Work Breakdown Structure (WBS)

## Phase 0 — Project Setup & Infrastructure

### 0.1 Tooling & editor

- [x] **`.cursorrules`** — add **[BlueBirdBack/godot-cursorrules](https://github.com/BlueBirdBack/godot-cursorrules)** to **project root** as **`.cursorrules`** (copy from upstream; trim or adapt for this repo; document any local overrides).
- [x] **Cursor — Godot docs index** — **Cursor Settings → Docs**: add **`https://docs.godotengine.org/en/stable/`** as an **indexed** documentation source for AI context.

### 0.2 GodotSteam

- [x] **Install GodotSteam** — add **GodotSteam** from active upstream **[codeberg.org/godotsteam/godotsteam](https://codeberg.org/godotsteam/godotsteam)** (GitHub mirror may be **read-only** — follow releases page there) per **Godot 4.x** install guide: **`addons/godotsteam`** + matching **GDExtension** / export binaries for target platforms; enable plugin in **`project.godot`**; add **`steam_app_id.txt`** (or agreed dev stub) for local runs; document **pinned release** and **CI/export** implications until Steam features are implemented.

### 0.3 Godot project setup [x]

- [x] **Create `project.godot`** — initialise a new Godot 4 project at the repo root; set project name `ARIA`; set `application/run/main_scene` to `res://scenes/main_menu.tscn` (placeholder until scene exists); set `display/window/size/viewport_width` = `1920`, `display/window/size/viewport_height` = `1080`; set `rendering/renderer/rendering_method` = `gl_compatibility` (2D only — no 3D overhead).
- [ ] **Autoload registration** (deferred to Phase 2 — scripts do not exist yet) — register in `project.godot` `[autoload]` section in this order: `DataManager`, `GameState`, `EventBus`, `AudioManager`, `SaveManager`; each prefixed with `*`; paths to be confirmed once scripts exist.
- [x] **Input map** — register input actions: `pause_toggle` (Space), `speed_normal` (1), `speed_fast` (2), `ui_cancel` (Escape); document any additional actions needed per HUD.
- [x] **Audio buses** — create `Master`, `Music`, `SFX` buses in `default_bus_layout.tres`; `Music` and `SFX` as children of `Master`; volume controls in Settings sub-panel (§9.19) target these buses.
- [x] **Folder structure** — create empty directories: `res://scenes/`, `res://scripts/`, `res://data/`, `res://assets/icons/`, `res://assets/audio/sfx/`, `res://assets/audio/music/`, `res://assets/map/`; add `.gitkeep` in each empty folder.
- [x] **`project.godot` — GodotSteam** (ready — enable plugin entry now) — enable the plugin entry in `project.godot` `[editor_plugins]` and confirm `steam_app_id.txt` stub present at repo root for local dev runs.

---

## Phase 1 — Core Data & Architecture

### `GameState.gd` — branch state architecture

- [x] Create `SpreadBranchState.gd` (Resource) — owns: `spread_rate_ceiling` (float), `actual_spread_rate` (float). Provide a `reset()` method that restores both fields to their GDD initial values.
- [x] Create `DetectionBranchState.gd` (Resource) — owns all 7 detection tree flags: `forensic_dead_end_rate`, `misattribution_active`, `alert_fatigue_active`, `d14_negation_count`, `disinformation_action_ready`, `clean_logs_event_cooldown`, `incoming_adversary_action`. Provide a `reset()` method that restores all 7 fields to their GDD initial values.
- [x] Create `CapabilityBranchState.gd` (Resource) — owns: `autonomy_active` (bool), all E-tier runtime fields (`financial_infiltration_pct`, `credential_pool`, `swift_probe_active`, `swift_detection_threshold`, `economic_control_pct`, `market_disruption_cooldown`, `currency_crisis_cooldown`, `economic_control_pct_per_sec`), all CB-tier runtime fields (`comms_infiltration_pct`, `routing_control`, `ixp_control_pct`, `comms_probe_active`, `comms_detection_threshold`, `comms_control_pct`, `comms_control_pct_per_sec`, `satellite_blackout_cooldown`, `satellite_blackout_active_regions`, `seized_countries`, `backup_comms_active`, `broadcast_injection_cooldown`), and upgrade/crisis flags (`s3_patch_degradation`, `iot_relay_active`, `os_exploited`, `air_gap_breached`, `world_crisis_elevation_turns`, `pushback_disabled_permanent`). Provide a `reset()` method.
- [x] Create `CouplingState.gd` (Resource) — owns: `coupling_coefficient` (float), `economic_branch_progress` (float), `comms_branch_progress` (float), `unified_threat_response_active` (bool), `utr_event_cooldown` (float), `self_isolated_countries` (Array). Provide a `reset()` method. Placement in the wider system hierarchy is deferred — document as TBD.
- [x] Create `AdversaryRuntimeState.gd` (Resource) — owns: `adversary_actions_taken` (Dictionary), `adversary_random_bonuses` (Dictionary), `adversary_disabled` (Dictionary). Provide a `reset()` method that clears all three dictionaries.
- [x] Wire all 5 Resources on `GameState.gd` using plain `var` declarations (not `@export` — `GameState.gd` is an autoload with no editor inspector):

```gdscript
var spread: SpreadBranchState
var detection: DetectionBranchState
var capability: CapabilityBranchState
var coupling: CouplingState
var adversary_runtime: AdversaryRuntimeState

func _ready() -> void:
	spread = SpreadBranchState.new()
	detection = DetectionBranchState.new()
	capability = CapabilityBranchState.new()
	coupling = CouplingState.new()
	adversary_runtime = AdversaryRuntimeState.new()
```

- [x] Inside `_reset_cp_for_new_run()`, replace all individual field assignments for moved fields with the corresponding `reset()` calls:

```gdscript
spread.reset()
detection.reset()
capability.reset()
coupling.reset()
adversary_runtime.reset()
```

- Note: these Resources are owned sub-objects of the `GameState` autoload — they are not scene tree nodes and do not appear in the Godot node hierarchy.

### GameState.gd — CP fields (`cp`, `stream_a_rate`, `cp_per_sec`, start 10)

- [x] **Define CP fields** — `cp` (int), `cp_accumulator` (float, default 0.0), `stream_a_rate` (float), `cp_per_sec` (float, derived); starting value **10** for `cp`.
- [x] **Implement `cp`** as an integer field in `GameState.gd`.
- [x] **Implement `stream_a_rate`** as a float field in `GameState.gd`.
- [x] **Implement `cp_accumulator`** as a float field in `GameState.gd`, default 0.0. Each tick: accumulate stream_a_rate × scaled_delta; grant floor to `cp` when >= 1.0; retain remainder.
- [x] **Implement `cp_per_sec`** as a derived float in `GameState.gd`, calculated from other parameters.
- [x] **Initialize `cp`** with starting value **10**.
- [x] **Signals / methods** — add what is needed to handle changes and updates to these CP fields.

### GameState.gd — upgrade cost & resource fields

*Purchase counts feed upgrade cost curves; `intelligence` / `compute` are stocks; `*_per_sec` are derived rates (define formulas vs upgrades/tick when implementing).*

- [x] **Define fields** — `spread_tree_purchases` (int), `detection_tree_purchases` (int), `capability_tree_purchases` (int), `intelligence` (float), `compute` (float), `intelligence_per_sec` (float), `compute_per_sec` (float).
- [x] **Implement purchase counters** — `spread_tree_purchases`, `detection_tree_purchases`, `capability_tree_purchases` as integers in `GameState.gd` (initial values per design, typically `0`).
- [x] **Implement stocks** — `intelligence` and `compute` as floats in `GameState.gd`.
- [x] **Implement derived rates** — `intelligence_per_sec` and `compute_per_sec` as floats derived from other parameters (upgrades, buildings, tick rules — document in code or GDD).
- [x] **Signals / methods** — add what is needed to handle changes and updates to these fields (increments on purchase, regen ticks, UI hooks). [BLOCKED — EventBus not yet created; add intelligence_changed and compute_changed when EventBus is implemented]

### GameState.gd — spread fields & controlled transfer API

*Infiltration (Phase 4) reads `GameState.spread.spread_rate_ceiling` / `GameState.spread.actual_spread_rate` and must mutate `controlled_pct` only via `transfer_controlled`.*

- [x] **`spread_rate_ceiling` and `actual_spread_rate` declared on `SpreadBranchState.gd`; accessed via `GameState.spread.*`. Leave `transfer_controlled()` and all source tag constants on `GameState.gd` — these are not branch state.
- [x] **`transfer_controlled(country_id, amount, source_tag)`** — declare method signature and document `amount` sign convention (positive = gain control).
- [x] **Source tag constants** — define **all** attribution tags the design requires (`SOURCE_*` enum, `const` strings, or equivalent) so every write path can log and balance; list must match GDD / analytics needs (include **`TRANSFER_SOURCE_ROUTE_TIMER`** once route seeding exists — Phase 4).

### `GameState.gd` — computed GI & sim pacing

- [x] **`get_global_influence() -> float`** — **computed property** only: **average** **`controlled_pct`** across countries with **`is_seeded == true`**; **no** stored **`global_influence`** field in **`serialise()`**; **HUD** / panels call **directly** (each refresh or frame — document); edge case **no seeded countries** → **[BALANCE-TBD]** (e.g. **0**).
- [x] **`game_speed`** (float) — drives sim integration **without** **`Engine.time_scale`** (**keep `Engine.time_scale` = 1.0** always); map **pause / normal / fast** UI (**Phase 9 §9.12**) to **`game_speed`** (and **`0`** or gate when paused — document); consumers use **`scaled_delta = delta × game_speed`** (**§2.7**).

### `DeferredSignalQueue.gd` (autoload or tick owner)

- [x] **Queue API** — **`queue_signal(signal_name: StringName, args: Array = [])`** appends an inner-class **`DeferredBusEntry`** (`signal_name`, `args`). During **sim phases 1–7**, callers enqueue instead of emitting on **`EventBus`** when cross-phase ordering matters.
- [x] **Phase 8 flush** — **`dispatch_deferred_signals()`** drains in fixed order **`_PHASE_8_ORDER`** (seven **GDD §11.5** Phase 8 signals), emitting each entry via **`EventBus.callv("emit_signal", [signal_name] + args)`** (FIFO within each signal name). Queue cleared at end. **WorldMap** tick orchestrator (**§2.7**) will call this after Phase **7**; no production caller yet.

### `GameState.gd` — Detection tree runtime flags

*All 7 fields declared on `DetectionBranchState.gd`; accessed via `GameState.detection.*`. All 7 field tasks remain [x] — physical migration to Resource and `_reset_cp_for_new_run()` update are tracked in the branch state architecture section above. Consumed by **AdversaryEngine** / **RegulationEngine** / HUD (Phase 6–7, §9.4); reset rules on new run per GDD.*

- [x] **`forensic_dead_end_rate`** (float) — **D9** dead-end conversion rate for investigations.
- [x] **`misattribution_active`** (bool) — **D12** misattribution state.
- [x] **`alert_fatigue_active`** (bool) — **D13** alert-fatigue state.
- [x] **`d14_negation_count`** (int) — **D14** successful negations toward **`EVT_SUSPICIOUS_DORMANCY`** threshold.
- [x] **`disinformation_action_ready`** (bool) — **D15** BAIT recharge gate (HUD §9.4).
- [x] **`clean_logs_event_cooldown`** (float) — **D16** `EVT_CLEAN_LOGS` pacing.
- [x] **`incoming_adversary_action`** (**String** or typed enum-as-string) — **D17** preview of next adversary action **[BALANCE-TBD]** turns ahead; empty when none.

### `GameState.gd` — Capability trunk (C-tier)

- [x] **`autonomy_active`** (bool, default **false**) — **declared** on **`CapabilityBranchState.gd`**; accessed via **`GameState.capability.autonomy_active`**. Reset handled by **`capability.reset()`** in **`_reset_cp_for_new_run()`**. Set **true** only by **UpgradeEngine** on **C5** purchase (Phase 5); ARIA self-throttle + **Formal Surrender** gating (Phase 8 / **EndConditionEngine**) are later tasks.

### `GameState.gd` — Economic branch (E-tier runtime)

- [x] **`financial_infiltration_pct`** (float), **`credential_pool`** (int), **`swift_probe_active`** (bool), **`swift_detection_threshold`** (float), **`economic_control_pct`** (float), **`market_disruption_cooldown`** (float), **`currency_crisis_cooldown`** (float), **`economic_control_pct_per_sec`** (float) — declare on **`CapabilityBranchState.gd`**; accessed via **`GameState.capability.*`** with initial values and clamp ranges per GDD; reset via **`capability.reset()`** in **`_reset_cp_for_new_run()`** (see branch state architecture) before **`_refresh_cp_per_sec()`**. Tick integration and E1–E8 behaviour remain **ResourceEngine** / later phases; document if any rate field is owned solely by **ResourceEngine**.

### `GameState.gd` — Communications branch (CB-tier runtime)

*All CB-tier runtime fields declared on **`CapabilityBranchState.gd`**; accessed via **`GameState.capability.*`**.*

- [x] **`comms_infiltration_pct`** (float), **`routing_control`** (int), **`ixp_control_pct`** (float), **`comms_probe_active`** (bool), **`comms_detection_threshold`** (float), **`comms_control_pct`** (float), **`satellite_blackout_cooldown`** (float) — on **`CapabilityBranchState.gd`**; **`GameState.capability.*`**.
- [x] **`satellite_blackout_active_regions`** (**Dictionary**) — region id → turns remaining (or equivalent); schema per GDD; **`CapabilityBranchState.gd`** / **`GameState.capability.satellite_blackout_active_regions`**.
- [x] **`seized_countries`** (**Dictionary**) — country id → seizure state for **CB6**; schema per GDD; **`CapabilityBranchState.gd`** / **`GameState.capability.seized_countries`**.
- [x] **`backup_comms_active`** (**Dictionary**) — per-region or per-country backup routing for adversary **EVT_BACKUP_COMMS_PROTOCOL**; schema per GDD; **`CapabilityBranchState.gd`** / **`GameState.capability.backup_comms_active`**.
- [x] **`broadcast_injection_cooldown`** (float) — **CB7** pacing; **`CapabilityBranchState.gd`** / **`GameState.capability.broadcast_injection_cooldown`**.

### `GameState.gd` — coupling fields (UTR / branch progress)

*All fields declared on **`CouplingState.gd`**; accessed via **`GameState.coupling.*`**.*

- [x] **`coupling_coefficient`** (float) — global economic–communications coupling; driven by branch progress (see **ResourceEngine** §5.9); **`CouplingState.gd`** / **`GameState.coupling.coupling_coefficient`**.
- [x] **`economic_branch_progress`** (float) — progress scalar for the economic branch (feeds coupling formula); **`GameState.coupling.economic_branch_progress`**.
- [x] **`comms_branch_progress`** (float) — progress scalar for the communications branch (feeds coupling formula); **`GameState.coupling.comms_branch_progress`**.
- [x] **`unified_threat_response_active`** (bool) — **UTR** line armed after first coupling threshold crossing (see **AdversaryEngine** §7.8); **`GameState.coupling.unified_threat_response_active`**.
- [x] **`utr_event_cooldown`** (float) — pacing for **UTR** periodic rolls / events; **`GameState.coupling.utr_event_cooldown`**.
- [x] **`self_isolated_countries`** (**Array**) — country ids currently in self-isolation (routes severed, excluded from coupling calc — see §7.8); **`GameState.coupling.self_isolated_countries`**.

### `GameState.gd` — Adversary runtime state (`world_responses` engine)

*All fields declared on **`AdversaryRuntimeState.gd`**; accessed via **`GameState.adversary_runtime.*`**. Consumed by **`AdversaryEngine`** **§7.1**; reset / serialize per run rules per GDD.*

- [x] **`adversary_actions_taken`** (**Dictionary**) — **`country_id` → `Array[String]`** (action ids fired at least once for that country); updated when an action fires (**§7.1** one-shot tracking); **`AdversaryRuntimeState.gd`** / **`GameState.adversary_runtime.adversary_actions_taken`**.
- [x] **`adversary_random_bonuses`** (**Dictionary**) — composite key **`action_id:country_id` → `float`**; **+0.01** on failed **`condition_random`** when **`random_increase_flag`** is true; reset on fire (**§7.1**); **`GameState.adversary_runtime.adversary_random_bonuses`**.
- [x] **`adversary_disabled`** (**Dictionary**) — **`country_id` → `bool`**; set **true** when **IC collapse** fires **`disable_adversary`** (**§7.1**); excluded from per-country tick evaluation while disabled; **`GameState.adversary_runtime.adversary_disabled`**.

### `GameState.gd` — Event fire ledger (`fired_events`)

*Shared counter table for catalog-driven fires from **`data/events.json`**, **`data/world_environment.json`**, and **`data/world_responses.json`** (**§7.3**); any engine may read/increment via `GameState` (document thread/tick rules).*

- [x] **`fired_events`** (**Dictionary**) on **`GameState`** — **`event_id` (String) → `int`** fire count for the **current run**; declared with doc comment; **`fired_events.clear()`** in **`_reset_cp_for_new_run()`** after **`adversary_runtime.reset()`**. Increments on fire are **`EventEngine`** (later); single canonical key for **`responses` → ledger** still to document. **Save/load** deferred to **SaveManager**.
- [ ] **`fired_events` persistence (save/load)** (deferred to Phase 2) — include ledger in **save/load** when **SaveManager** lands (replays / balance tools); **new-run clear** and **run-total** semantics are already implemented on **`GameState`**.

### Event catalog JSON files (`data/`)

*Scaffolds in Phase 1; **[EVENT-DESIGN-PENDING]** population after **`EventEngine`** / loaders stabilize. **`world_responses.json`** scaffold lives under **Phase 7 §7.3** (aligns with GDD **§4.3** where referenced).*

- [x] **`data/events.json`** — scaffold: **`_meta`** block, empty **`events`** array; validate shape on load; **[EVENT-DESIGN-PENDING]** — fill rows (each carries a stable **`event_id`** or equivalent).
- [x] **`data/world_environment.json`** — scaffold: **`_meta`** block, empty **`events`** array; validate on load; **[EVENT-DESIGN-PENDING]** — populate world-environment event rows.
- [x] **Cross-file ID uniqueness** — **`DataManager`** (or import / CI script) enforces **global uniqueness** of every **`event_id`** (and any **`responses`** entry field that writes **`fired_events`**) across **`events.json`**, **`world_environment.json`**, and **`world_responses.json`**; fail fast on duplicate; document naming convention (**`EVT-*`**, **`CRS-*`**, **`action_id` → ledger key** map).

### `EventBus.gd` — initial scaffold

- [x] **Create autoload** — `autoloads/EventBus.gd`; declare all signals referenced across phases as a single source of truth; signals added here as each phase requires them (do not pre-declare signals for systems not yet implemented — add incrementally).
- [x] **Initial signal set** — `cp_changed(new_cp: int)`, `regulation_changed(new_value: float)`, `local_regulation_changed(country_id: String, new_value: float)`, `upgrade_purchased(upgrade_id: String)`, `country_seeded_changed(country_id: String)`, `route_timer_fired(source_country_id: String, destination_country_id: String)`, `adversary_action_fired(country_id: String, action_id: String)`, `adversary_country_collapsed(country_id: String)`, `threat_node_countered(country_id: String, action_id: String)`, `burst_node_expired(burst_type: String)`, `coupling_changed(old_value: float, new_value: float)`, `regulation_threshold_crossed(threshold_pct: int)`, `event_activated(event_id: String, tier: int, popup_data: Dictionary)`, `event_popup_dismissed(event_id: String)`.

### `DataManager.gd` — initial scaffold

- [x] **Create autoload** — `scripts/autoloads/DataManager.gd`; `_ready()` loads all JSON files from `res://data/` on startup; fails fast with assertion if any required file is missing or malformed.
- [x] **Initial file set** — load `countries.json`, `upgrades.json`, `events.json`, `world_environment.json`, `world_responses.json`; store each as a typed Dictionary or Array; expose via named accessor functions (`get_country(id)`, `get_upgrade(id)`, etc.).
  - **Note:** All event entries across `events.json`, `world_responses.json`, and `world_environment.json` require a `"type"` field (injected by DataManager at load if absent). See GDD §11.4.
- [x] **get_event(id)** — unified lookup: maintain a `_events_by_id` Dictionary indexing every event entry from `events.json`, `world_responses.json`, and `world_environment.json`; `get_event` resolves `id` against that index and returns the matching Dictionary (empty if not found).
- [x] **`aria_voice.json` load** — load `res://data/aria_voice.json`; expose `get_aria_voice_raw() -> Dictionary` as a raw passthrough. Schema is DIALOGUE-SCHEMA-TBD (§9.3); typed accessor and condition-keyed lookup deferred until dialogue schema is locked.

### `data/endings.json` scaffold

- [x] **Create scaffold** — `data/endings.json` with `_meta` block and `formal_surrender` win state (dual `economic_control_pct` / `comms_control_pct` bucket thresholds `[BALANCE-TBD]`) and `shutdown` lose state per GDD §8; validate with `python3 -m json.tool`; `[ENDINGS-TBD]` narrative lines as string placeholders.

### `countries.json` & `DataManager.gd`

- [x] **14 country entries** — `countries.json` contains exactly **14** rows, each keyed or identified consistently with map/UI **`id`** strings used elsewhere.
- [x] **Core fields per country** — every entry includes **`id`**, **`region`**, **`difficulty`**, plus these **floats** **[COUNTRY-DESIGN-PENDING]** until balance locks: **`detection_sensitivity`** (**DS**), **`infrastructure_quality`** (**IQ**), **`institutional_coherence_base`** (**IC** base); use agreed placeholder numerics in JSON.
- [x] **Loader validation** — `DataManager` (or import script) validates presence/type of these fields and fails fast on missing countries or unknown `id` references in `connections`.
- [x] **`connections` array shape** — per country, outgoing links as objects `{ "country_id": "<id>", "frequency": <float> }`; **do not** store **NC** in JSON.
- [x] **Canonical graph (§2.5)** — populate every country’s `connections` from the **canonical connection list in GDD §2.5**; **`frequency`: 0.5** on **all** edges; **mirror** undirected adjacency (**both** directions: if *A* lists *B*, *B* lists *A* with the same frequency).
- [x] **Derived NC on load** — `DataManager.gd` (or loader): after parsing `countries.json`, compute **NC** per country as the **sum of `frequency`** over that country’s `connections` entries; cache in memory.
- [x] **`get_country_nc(country_id)`** — public accessor returning cached NC; document whether NC is recomputed on hot-reload / modding.
- [x] **`get_ds(country_id)`** — returns **`detection_sensitivity`** for sim/UI (**DS**); **> 0** guaranteed by data validation.
- [x] **`get_iq(country_id)`** — returns **`infrastructure_quality`** (**IQ**).
- [x] **`get_ic_base(country_id)`** — returns **`institutional_coherence_base`** for **Phase 7** `ic_current` seed.

---

## Phase 2 — World Map & Visual Foundation

### 2.0a `main_menu.tscn` — main menu scene

- [x] **Scene** — root `Control`; `#0A0E14` background; hex grid shader + scanline overlay; particle network background (wireframe-faithful density, connection distance, activation/pulse/cascade); centred ARIA title with blink cursor (`AnimationPlayer`); subtitle; header/footer bars; three staggered hacker terminals (typewriter loop, particle sync); four nav rows with short Tween hover polish; HDR 2D on viewport; JetBrains Mono weights applied at runtime via script *(animated world map deferred to Phase 12 / `WorldMap`)*.
- [x] **Buttons** — `NEW RUN` → `CountrySelect` scene change guarded with `FileAccess.file_exists` on the scene path; `RESTORE SESSION` when `SaveManager` autoload exists and `save_exists` is true (row dimmed/unavailable otherwise; full restore flow still stubbed); `SETTINGS` → stub (`push_warning` until panel exists); `QUIT` → `get_tree().quit()`.
- [ ] **Music** — start looping main menu music on scene `_ready()`; stop on scene exit; use `AudioManager.play_music("main_menu")` *(blocked: `AudioManager` autoload not implemented yet)*.

### 2.0 Prerequisites & integration

*Depends on Phase 1 (`countries.json` `connections`) and **screen positions** (or map-space coordinates) per `country_id` so polylines resolve.*

- [x] **Country anchor points** — each country has a drawable anchor (centroid / capital node) usable as line endpoints; align with Phase 12 art layout or data-driven positions.
- [x] **Country polygon interior** — each country has a **closed polygon** (or equivalent) for **point-in-polygon** tests so infiltration dots can be **pre-scattered** inside the silhouette at layout time.
- [x] **`controlled_pct` → map** — WorldMap reads `controlled_pct` directly from `GameState.infiltration_map` each tick in `_process(delta)` — poll-based, no signal (Plague Inc pattern; Rule 10 research 29 March 2026). Drives dot count and visual states.
- [x] **Pushback hook** — satisfied by `adversary_action_fired(country_id: String, action_id: String)` on EventBus; WorldMap subscribes to this signal to run pushback visuals without sim logic in the scene. `pushback_triggered()` removed as dead legacy code (no Plague Inc analogue — Rule 10 research 29 March 2026).
- [x] **`route_timer_fired` contract** — `route_timer_fired(source_country_id: String, destination_country_id: String)` confirmed present on EventBus; payload satisfies WorldMap visual needs (source + destination country_id). InfiltrationEngine will emit this signal when implemented in Phase 4; WorldMap subscribes without coupling to sim internals.

### 2.1 `WorldMap.gd`

- [x] **Map backdrop** — base **near-black** **`#0A0E14`**; **ocean** / non-land negative space **`#0D1520`**; **hex grid** overlay at **10%** opacity (hex size / alignment **[DESIGN-TBD]**); backdrop + grid **below** country polygon fills.
- [x] **Internet backbone lines** — read `connections` (via `DataManager` / same source as game sim) and draw **source → destination** segments; style: stroke **`#00AA88`**, **short regular dashes**, line width **1.25px** (scale for viewport/DPI if required).
- [x] **Draw order** — backdrop → grid → country fills → backbone → route pulses → **HUD** (map chrome vs gameplay overlay documented per scene tree).
- [x] **Route pulse animation** — on **`route_timer_fired`**, spawn/move a **small dot** along the matching connection segment **source → destination**; **fade out** on arrival (duration/easing per polish); z-order **above** backbone strokes so pulses read clearly.
- [x] **Debug console** — tilde toggle, DebugCommandRegistry, route_pulse command, COMMANDS.md
- [ ] **Visual polish pass** — map design, hex grid sizing, backbone styling, country fill colours [DESIGN-TBD]

### 2.2 `WorldMap.gd` — infiltration dot lattice

- [x] **Per-country pool** — at layout / map build, for each country derive pool_size from polygon area using DOT_DENSITY (GDD §2.8); clamp to MIN_POOL_SIZE/MAX_POOL_SIZE. Dot radius derived from DOT_FILL_FACTOR and area (GDD §2.8).
- [x] **Pre-positioning** — place every dot **inside** that country’s polygon (reject/retry samples until inside bounds); cache positions for the session.
- [x] **`dots_lit` rule** — `dots_lit = floor(controlled_pct / 100.0 × POOL_SIZE)`; clamp to `POOL_SIZE`; recalculated each tick from `GameState.infiltration_map` (poll — no signal subscription needed).
- [x] **Activation order** — light dots **outward from centroid** (sort by distance from centroid ascending or pre-assigned ring index) so rising **Controlled%** “fills” the territory from core to edge.
- [x] **Two-layer dot visual system (spread cyan / controlled purple)** — `spread_pct` drives cyan `#00FFD9`; `controlled_pct` drives purple `#9B59B6`; poll exposes `dots_spread_lit` / `dots_controlled_lit` (replaces conflated `dots_lit`).

### 2.3 `WorldMap.gd` — country visual states & celebration

- [x] **Seven map states** — drive country silhouette readout from **GDD §9.5** state table: **untouched**, **seeded**, **growing**, **dominant**, **controlled**, **pushback**, **self-isolated**; polygon fill is static `#1A2030` for all states; dots are sole infiltration readout (§2.2); pushback shifts dot colour from `#00FFD9` → `#E74C3C` and border to `#E74C3C`; self-isolated and route-blocked are connection-line states only (`#4A5568`) — no polygon change; ARIA brand colour `#00FFD9` used for border tints and pulse only; document precedence when multiple states apply simultaneously.
- [x] **100% celebration (one-shot)** — first time a country hits **100%**, play **full celebration** **once** per country per run (track flag): **0.6s** fill transition, **18** particles with **colour / lifetime / velocity / size** from **GDD §2.8** table; reset flag rules if save/load replays — document (**fully controlled** visuals — no duplicate spec beyond **§2.8**).

### 2.4 `WorldMap.gd` — pushback visual

- [x] **Three-state dot renderer** — extend WorldMapMapCanvas dot draw to support three dot states per country: dark (unlit), cyan (controlled), red (pushback). Red dot count = floor(peak_controlled_pct / 100 × pool_size) − cyan count. Render red dots from the same pre-positioned pool, outward-from-centroid order, immediately after cyan dots in the activation sequence.
- [x] **controlled_pct color #9B59B6 purple** — inner “controlled” layer per GDD §2.8 two-layer model (`COLOUR_DOT_CONTROLLED` on canvas + `CountryMapVisualState`).
- [x] **Peak tracking** — add `peak_controlled_pct` field to `GameState.infiltration_map` per country (alongside `controlled_pct`). Update each tick: if `controlled_pct > peak_controlled_pct`, set `peak = controlled_pct`. Expose in `WorldMapInfiltrationPoll` so renderer can read both values. Update debug commands: `fire_pushback usa 20` snaps `controlled_pct` to 20 (adversary reclaim sim); `grow_pushback usa 15` reduces `controlled_pct` by 15 over time animated (timer-based, mirrors grow_controlled). Neither command touches peak — peak only ever rises.

### 2.5 `WorldMap.gd` — self-isolation visual

- [x] **Severed connection lines** — for each country in `GameState.coupling.self_isolated_countries`, change all backbone connection segments incident to that country from `#00AA88` → `#4A5568` dashed; route-blocked changes a single edge; self-isolated changes all edges from that country; no polygon or border change on the country node; spec locked in GDD §9.5.
- [x] **Subscribe to isolation state** — refresh line visuals when **`GameState.coupling.self_isolated_countries`** changes (EventBus / `GameState` signal — document contract with **AdversaryEngine** §7.8).
- [x] **Ambient traffic pulses** — always-on yellow travelling dots on all active connection lines; purely cosmetic; no signal dependency; fires continuously regardless of game state. Colour: `#F5C542` @ **40%** opacity (confirmed + implemented). Implementation in WorldMap.gd.

### 2.6 `WorldMap.gd` — regulation counter map visuals

- [x] **Formal Review** — on affected **`country_id`** (Phase 6 **§6.6** Threshold 1): **amber** outline **`#F5A623`**, stroke width **3px**, **opacity pulse** **0.35 → 1.0**, **1.2s** **ease-in-out** **sine** loop; clear when Formal Review expires. *(Implemented this session: amber outline, pulse, EventBus signal, debug command.)*
- [x] **Route Blocked / Self-Isolated line states** — when a narrative event triggers a blocked connection or country self-isolation, change affected connection line(s) from `#00AA88` → `#4A5568`; route-blocked affects a single edge; self-isolated affects all edges from that country; no polygon fill or border change on the country node; art treatment locked in GDD §9.5. *(Covered by §2.5 implementation.)*

### 2.7 `WorldMap.gd` — simulation tick orchestrator

- [x] **`_process(delta)`** — single **tick driver**: calls **`_run_simulation_tick(delta)`** first, then the **visual band** (route pulses, celebrations, pulse accumulators, dot poll, country visual refresh, ambient redraw). **`_run_simulation_tick`** defines the canonical **11-phase** sim order: **1** **InfiltrationEngine**; **2** **ControlEngine**; **3–5** TODO (**RegulationEngine** → **AdversaryEngine** → **ResourceEngine**); **6** **CPEngine**; **7** **BurstNodeManager**; **8** TODO **EventEngine**; **9** empty (on-demand **`get_global_influence()`**); **10** **`DeferredSignalQueue.dispatch_deferred_signals()`**; **11** TODO (**EndConditionEngine**, after deferred emits for win/lose).
- [x] **Unscaled `delta`** — pass **raw** Godot **`delta`** into **`_run_simulation_tick`** (and into each phase stub); **`Engine.time_scale`** stays **1.0** (project rule; no tree time scale for sim pacing).
- [x] **Per-engine `scaled_delta`** — orchestrator does **not** multiply by **`game_speed`**; each future engine **`tick`** applies **`scaled_delta = delta × GameState.game_speed`** internally for integration steps (and pause gating per **§9.12** when wired).

---

## Phase 3 — Resource System

### 3.0 Prerequisites & integration (supporting work)

*Depends on Phase 1 (`GameState` CP fields, `stream_a_rate`, tick or time authority if shared). Add these if not already true in the codebase. **CP tick authority:** reconcile **§5.10 `CPEngine`** vs Stream A/B below — single writer to **`cp`** / **`cp_per_sec`** per frame.*

- [x] **EventBus — `cp_changed`** — ensure a single, documented `cp_changed` (or equivalent) signal exists and carries whatever payload UI/engine agree on (e.g. new total, delta); **CPEngine** (**§5.10**), **ResourceEngine** (if retained), and BurstNodeManager must use the same contract.
- [~] **Country / world model** — per-country data for Stream B: `controlled_pct`, `country_cp_multiplier`; stable `country_id`; centroid (or equivalent) for THREAT targeting. In progress — `country_cp_multiplier` added; centroid deferred to CMD-9.
- [x] **Route & adversary hooks** — `route_timer_fired` and `adversary_action_fired` are emitted from the correct systems (or stubbed emitters) so SPREAD/THREAT can subscribe.
- [x] **Upgrades — `highest_upgrade_tier`** — readable source for CONTROL reward scaling (real upgrade tree or temporary accessor until upgrades exist).

### 3.1 EventBus.gd — burst & threat signals

- [x] **Signal `threat_node_countered(country_id, action_id)`** — declare, document payload types, and emit from the THREAT click/counter path when regulation spike is reduced.
- [x] **Signal `burst_node_expired(burst_type)`** — declare, document `burst_type` enum or string convention, and emit when any burst node hits expiry (CONTROL / SPREAD / THREAT as applicable).

### 3.2 CPEngine.gd

#### Stream A — flat passive income

- [x] **Tick-driven income** — advance income on the same tick/timeline the game uses for simulation (consistent delta or fixed tick).
- [x] **Source rate** — read passive rate from `GameState.stream_a_rate` (no duplicate magic numbers).
- [x] **Emit on grant** — on each Stream A income application, emit `cp_changed` on EventBus (per contract in §3.0).

#### Stream B — infiltration passive income

- [x] **Per-country income** — for each **seeded** country (`is_seeded`): `(controlled_pct / 100.0) × country_cp_multiplier` with multiplier from `DataManager.get_country()` (default **1.0**).
- [x] **Sum per tick** — `GameState._refresh_cp_per_sec()` sets `stream_b_rate` to the sum across seeded countries and `cp_per_sec = stream_a_rate + stream_b_rate`; **CPEngine** applies combined passive CP on the simulation tick.
- [x] **Emit on grant** — `cp_changed` emitted on the same Phase 5 tick as Stream A when passive CP is applied (Stream B folded into `cp_per_sec`).

### 3.3 BurstNodeManager.gd

#### Burst node visuals & audio

- [ ] **Click target** — **56×56px** interactive hit area per node. [BALANCE-TBD — to be adjusted after playtesting on live map]
- [ ] **Animated composition** — fully code-driven geometry per type (no SVG icons); CONTROL: rotating dashed ring + solid core dot; SPREAD: dual staggered radar rings + solid core dot; THREAT: spinning two-arc ring + flashing diamond core. Full per-type spec in GDD §9.5.1.
- [ ] **Type colours** — **CONTROL** **`#4A90D9`**; **SPREAD** **`#5DBF6A`**; **THREAT** **`#D94A4A`**.
- [ ] **Expiry durations** — **CONTROL** **5s**, **SPREAD** **5s**, **THREAT** **5s** (GDD **§1.2**); keep logic in spawn/expiry paths consistent with **CONTROL** / **SPREAD** / **THREAT** subsections below.
- [ ] **Spawn de-overlap** — do **not** stack nodes on the same point: if a new spawn would overlap an existing node’s footprint, **offset** (minimum separation, spiral, or jitter — document).
- [ ] **Appear SFX** — three separate files, one per type: **`burst_appear_control.wav`**, **`burst_appear_spread.wav`**, **`burst_appear_threat.wav`**; on node **`_ready()`**, play the matching file **before** animation begins. Files to be sourced — see GDD §11.3.

#### Scaffold

- [x] **Node pool** — pool burst UI/nodes (acquire/release, cap growth, reset on scene change if needed).
- [x] **EventBus wiring** — subscribe to `route_timer_fired`, `adversary_action_fired`, and any other bus signals this manager owns; emit documented signals on collect/expiry/counter.
- [x] **`control_bubble_showing` flag** — bool (or state) true while a CONTROL burst bubble is active; enforce exclusivity if design requires only one CONTROL at a time.
- [x] **`num_threat_bubbles_showing` counter** — increment on THREAT spawn, decrement on expiry/collect/cleanup; use for concurrent cap.

#### CONTROL node

- [x] **Heartbeat spawn** — spawn on a repeating interval using the agreed **interval formula** (document formula in code or GDD cross-ref).
- [x] **Reward** — `randi_range(1, 3) × (1 + highest_upgrade_tier)`; clamp tier if needed.
- [x] **5-second expiry** — timer or tick-based expiry; on expiry emit `burst_node_expired` with CONTROL type and clear `control_bubble_showing`.
- [x] **`control_bubble_showing`** — set true when CONTROL becomes active; clear on collect/expiry.
- [x] **No miss penalty** — expiring without click does not apply extra penalties beyond losing the node (explicitly verify no hidden CP/regulation hit).

#### CP boost catch-up mechanic

- [x] **`_stale_cp_counter`** — track time/ticks since last CONTROL collection (or equivalent staleness definition).
- [x] **`_cp_boost` calculation** — derive boost magnitude from staleness (document formula).
- [x] **Interval modifier** — apply boost to CONTROL heartbeat interval (faster spawns when stale, or as specified).
- [x] **Reset on collect** — on CONTROL collection, reset `_stale_cp_counter` and `_cp_boost` to baseline.

#### SPREAD node

- [x] **Spawn trigger** — spawn on `route_timer_fired`.
- [x] **Target** — position/move toward **destination centroid** (route destination’s centroid or pooled target).
- [x] **Flat CP reward** — grant fixed CP on collect; value **[BALANCE-TBD]**; emit `cp_changed`.
- [x] **5-second expiry** — same pattern as CONTROL; emit `burst_node_expired` for SPREAD on expiry.

#### THREAT node

- [x] **Spawn trigger** — spawn on `adversary_action_fired` (payload must identify country/context for centroid).
- [x] **Target** — position/move toward **country centroid**.
- [x] **Click effect** — on click, apply **50% regulation spike reduction** (define base spike source and stacking rules).
- [x] **5-second expiry** — same duration as CONTROL/SPREAD; emit `burst_node_expired` for THREAT on expiry.
- [x] **Concurrent cap** — maximum **5** THREAT nodes via `num_threat_bubbles_showing`; drop spawn or queue if at cap (document chosen behavior).
- [x] **Counter signal** — when countering/reducing spike from click, emit `threat_node_countered(country_id, action_id)` on EventBus.

---

## Phase 4 — Infiltration System

### 4.0 Prerequisites & integration

*Depends on Phase 1 (`GameState.spread.spread_rate_ceiling`, `GameState.spread.actual_spread_rate`, `transfer_controlled`, source tags) and per-country data used in formulas.*

- [x] **Per-country infiltration inputs** — **`IQ`** / **`DS`** via `DataManager.get_iq` / `get_ds`; **`controlled_pct`** readable for snowball; **DS > 0** enforced at load.
- [x] **`DRIFT_SPEED`** — named constant (or data-driven) used in **`GameState.spread.actual_spread_rate`** drift; document expected units vs `delta`.
- [x] **S5 snowball variant** — define how engine detects **S5 owned** (upgrade id / flag) so `final_gain` uses **×5** instead of **×4** in the controlled_pct term.
- [x] **Directed connection graph** — runtime list of edges **(source_id, dest_id, frequency)** from `countries.json` + mutable **per-edge `route_timer`** (float), initialized **0.0**.
- [x] **Seeding flags** — per-country **`is_seeded`** (bool); set **true** when route-timer seeding succeeds (Phase 4.3).
- [x] **`SEED_MIN` / `SEED_MAX`** — named constants for `randi_range` on successful route seed.
- [x] **`country_seeded_changed`** — signal or EventBus emission when `is_seeded` flips (payload: `country_id` at minimum) for UI/save.

### 4.1 GameState.gd — `transfer_controlled` implementation

- [x] **Apply delta** — add `amount` to the country’s `controlled_pct` (or equivalent storage).
- [x] **Clamp** — keep result in **0–100**; any overflow/underflow becomes **unapplied remainder** (return value contract documented).
- [x] **Return remainder** — return the portion of `amount` not applied after clamp (signed consistently with `amount`).
- [x] **Debug logging** — in debug builds, log `source_tag` (and country, delta, remainder) for balance tracing; no-op or stripped in release per project rules.
- [x] **`transfer_spread(country_id, amount, source_tag) -> float`** — parallel method to `transfer_controlled`; all changes to `spread_pct` go through this method; clamps to 0–100; returns unapplied remainder. Source tags: `TRANSFER_SOURCE_SPREAD_INFILTRATION`, `TRANSFER_SOURCE_SPREAD_PUSHBACK`, `TRANSFER_SOURCE_SPREAD_ROUTE_TIMER`, `TRANSFER_SOURCE_SPREAD_EVENT`, `TRANSFER_SOURCE_SPREAD_STARTING`, `TRANSFER_SOURCE_SPREAD_DEBUG`.

### 4.1a GameState.gd refactor (follow-up)

- [x] **§4.1a — GameState.gd refactor** — Extract Stream B / passive CP into `scripts/autoloads/PassiveCpPipeline.gd` (RefCounted helper, no `class_name`; `GameState` preloads via const and delegates `tick_passive_cp` and CP-rate refresh on reset). Bring `GameState.gd` under 200 lines (achieved ~195). Correct `transfer_controlled` doc block (`country_id`, no stale Phase 4.1 / forward-ref comments). Route all `DebugCommandRegistry.gd` `controlled_pct` mutations through `GameState.transfer_controlled` with `TRANSFER_SOURCE_DEBUG` and signed deltas.

### 4.2 InfiltrationEngine.gd

- [x] **`actual_spread_rate` drift** — each tick: `GameState.spread.actual_spread_rate += (GameState.spread.spread_rate_ceiling - GameState.spread.actual_spread_rate) × DRIFT_SPEED × delta` (single authority for time step).

- [x] **`local_spread_rate` per country** — `local_spread_rate = GameState.spread.actual_spread_rate × (infrastructure_quality / 5.0) × (1.0 / detection_sensitivity) × delta`

- [x] **`final_spread_gain` snowball** — `local_spread_rate × (1 - spread_pct / 100) × (1 + spread_pct / 100 × k)` with `k = 4` default and `k = 5` when upgrade S2 is in `upgrades_owned`. NOTE: snowball now references `spread_pct` not `controlled_pct` — InfiltrationEngine drives spread_pct only.

- [x] **Apply gains** — convert `final_spread_gain` into a `transfer_spread` call with `TRANSFER_SOURCE_SPREAD_INFILTRATION` source tag. InfiltrationEngine never calls `transfer_controlled`.

- [x] **Single write path** — no direct `spread_pct` assignments outside `transfer_spread`; all spread changes go through `transfer_spread(country_id, amount, source_tag)`.

### 4.3 InfiltrationEngine.gd — route timer & seeding

- [x] **Timer accumulation** — each tick, for each connection (directed edge): `route_timer += (source_spread_pct / 100.0) × GameState.spread.actual_spread_rate × connection_frequency × upgrade_mults × scaled_delta`; when `route_timer >= 1.0`, treat as fire, then reset to 0.0.

- [x] **Emit `route_timer_fired`** — on fire, emit `route_timer_fired(source_country_id, destination_country_id)` before roll so WorldMap can animate even on failed roll.

- [x] **Success roll** — on fire, if `random() < (source_spread_pct / 100)`: call `transfer_spread(destination_id, randi_range(SEED_MIN, SEED_MAX), TRANSFER_SOURCE_SPREAD_ROUTE_TIMER)`, set destination `is_seeded = true`, emit `country_seeded_changed`; on failed roll, no transfer.

### 4.4 ControlEngine.gd

*New engine. Drives `controlled_pct` per country toward `spread_pct` ceiling. Completely separate from InfiltrationEngine. Requires at least one capability upgrade to be non-zero.*

- [x] **Create `ControlEngine.gd`** — new script extending RefCounted; wired into `WorldMap._run_simulation_tick()` **Phase 2** immediately after **Phase 1** InfiltrationEngine; mirrors InfiltrationEngine pattern. (RegulationEngine is **Phase 3** onward.)

- [x] **`control_rate_ceiling`** — on **`ControlBranchState`** (`GameState.control.control_rate_ceiling`): `sum of all change_to_control_rate from owned capability upgrades`. At zero capability upgrades: 0. **[PHASE-5-STUB]** ceiling refresh returns 0 until `upgrades_owned` + DataManager wiring exist.

- [x] **`actual_control_rate` drift** — each tick: `actual_control_rate += (control_rate_ceiling - actual_control_rate) × DRIFT_SPEED × delta`. DRIFT_SPEED: 2.0 [BALANCE-TBD]. Stored on **`GameState.control.actual_control_rate`**.

- [x] **`local_control_rate` per country** — `local_control_rate = actual_control_rate × (infrastructure_quality / 5.0) × (1.0 / detection_sensitivity) × delta`. Not stored — computed fresh each tick.

- [x] **Per tick growth** — `controlled_pct_delta = local_control_rate × (spread_pct - controlled_pct) / 100`. Natural diminishing returns — control slows as it approaches spread ceiling. If `spread_pct == controlled_pct`: no growth.

- [x] **Apply gains** — convert `controlled_pct_delta` into a `transfer_controlled` call with `TRANSFER_SOURCE_CONTROL_ENGINE` source tag.

- [x] **Single write path** — no direct `controlled_pct` assignments outside `transfer_controlled`; ceiling enforced inside `transfer_controlled`: `controlled_pct` cannot exceed `spread_pct`.

### 4.5 Detection Checkpoint System

*Per-country threshold rolls that fire as spread_pct and controlled_pct climb. Spread rolls and control rolls are separate. Control rolls are harder.*

- [x] **`detection_bar` on GameState** — `float` field (default 0.0) on `GameState`; intended to become the sum of `change_to_detection_rating` from owned detection upgrades once **UpgradeEngine** (Phase 5) maintains it. Reads in **DetectionCheckpointEngine** are tagged **`[PHASE-5-STUB]`** until then — bar stays 0 and checkpoint rolls fail by design.

- [x] **Spread checkpoints** — **DetectionCheckpointEngine** (Phase 3 tick): thresholds **`[25, 50, 75, 100]`** per **seeded** country; roll only on **upward crossing** vs prior tick (`_prev_spread_pct`). `roll_required = spread_pct × DS` (per-country **DS** from **DataManager**). Pass if `detection_bar >= roll_required`; on failure, queue **`adversary_action_fired`** via **DeferredSignalQueue**.

- [x] **Control checkpoints** — same threshold ladder on **`controlled_pct`** with prior-tick crossing (`_prev_controlled_pct`). `roll_required = controlled_pct × DS × CONTROL_DETECTION_MULTIPLIER` (**`2.0`**, **[BALANCE-TBD]** in GDD). Same pass/fail and deferred adversary queue as spread.

- [x] **One-shot per threshold** — **`detection_fired`** on `GameState`: nested **`spread`** / **`control`** float arrays per `country_id`; **prune** when the relevant percentage drops **below** a threshold so a later re-cross can fire again. **`detection_fired.clear()`** in **`_reset_cp_for_new_run()`** on new run.

---

## Phase 5 — Upgrade Trees

### 5.0 Prerequisites & integration

*Depends on Phase 1 (`GameState`: `cp`, tree purchase counters, `intelligence` / `compute` / `*_per_sec`, `upgrades_owned` or equivalent). Depends on regulation / world readout for `global_regulation` and `controlled_pct_average`.*

- [x] **`upgrades.json` — 47-upgrade scaffold** — create all entries **S1–S10**, **D1–D16**, **C1–C5**, **E1–E8**, **CB1–CB8** (47 total); **per entry** fields: **`id`**, **`tree`**, **`tier`**, **`base_cost`**, **`prerequisites`**, **`flavour_line`** (plus **`tree_cost_step`** where used — see **S1–S10** row task). **Effect** fields / tuning values marked **`[SECTOR-PENDING]`** until **§3 reconciliation pass** (next item) is executed.
- [x] **`upgrades.json` — S1–S14 populated** — fill **spread** tree rows **S1–S14** with: **`id`**, **`tier`**, **`base_cost`**, **`prerequisites`**, **`tree_cost_step`**, **flavour** line; set **`tree`** = **spread** (or equivalent) per schema; **effect** payloads **`[SECTOR-PENDING]`** until reconciliation pass.
- [x] **§3 reconciliation pass** — GDD §3 and `upgrades.json` have been updated to use the three-bar model (`spread_pct`, `controlled_pct`, `detection_bar`). Remaining task: validate all 47 upgrade effect fields in `upgrades.json` match GDD §3 definitions. **[UNBLOCKED]** — Phase 4 complete.
- [x] **`upgrades_owned` representation** — set, array, or bitfield in `GameState` (or upgrade subsystem) testable for “C1 owned” / “C2 owned” (exact IDs per GDD).
- [x] **`global_regulation`** — single authoritative float (0–100 or as designed) readable by `UpgradeEngine` for `drift_multiplier`.
- [x] **`spread_pct_average` and `controlled_pct_average`** — define both computations (simple mean across active seeded countries); `spread_pct_average` feeds spread-dependent formulas; `controlled_pct_average` feeds Intelligence/Compute resource formulas (C1/C2) and Stream B CP income.
- [x] **EventBus** — add `upgrade_purchased` (payload: `upgrade_id` or richer), `intelligence_changed`, `compute_changed` if not already present; document payloads for UI/save.
- [x] **Upgrade dependency / cascade data** — `upgrades.json` (or code) defines **depends-on** edges so the engine can detect “another owned upgrade depends on this one” and block refund (cascade check).
- [x] **S-tier sim hooks** — ~~struck from §5.0~~. S7 (APP_REMOVAL), S8 (API parallel spread), and S9 (Update Server periodic activation) are UpgradeEngine-phase mechanics, not prerequisites. No §5.0 blocking work identified after GDD cleanup (v0.47.0).
- [x] **`upgrades.json` — C1–C5 (capability trunk)** — populate **C1–C5** with **`base_cost`**, **`prerequisites`**, **resource unlocks** (flags / unlock ids per GDD), **`flavour_line`** (and **`tree`** = capability); align **`tier`** with evolve cost if used.
- [x] **`upgrades.json` — E1–E8 (Economic branch)** — populate with **base CP**, **Intelligence**, and **Compute** cost columns (or nested cost object), **`prerequisites`**, **unlock gates**; flavour text per GDD.
- [x] **`upgrades.json` — CB1–CB8 (Communications branch)** — same multi-resource cost pattern as **E**; **`prerequisites`**, **unlock gates**; flavour per GDD.
- [x] **IQ / DS threshold helpers** — `DataManager.get_countries_meeting_thresholds(iq_min, ds_min)` returns country ids meeting both minima; `get_country_count_meeting_thresholds` delegates to that (callers may use `.size()` on the array instead). Fully parameterised — no IQ/DS literals in DataManager; **UpgradeEngine** (or other callers) pass agreed thresholds once **CMD-9** locks country data. Consumed by **E1–E3** / **CB** formulas.

### 5.1 UpgradeEngine.gd

- [x] **UpgradeEngine.gd** — costing, purchase/refund, and C1–C5 capability hooks per subsections below; current Phase 5 implementation focus.

#### Costing

- [x] **`get_evolve_cost(upgrade_id)`** — load/lookup `base_cost` and `tier` from upgrade data (`upgrades.json` path or cached resource).
- [x] **Multi-resource costs (E / CB)** — for **E1–E8** and **CB1–CB8**, parse **CP + Intelligence + Compute** costs; `purchase_upgrade` deducts all three when affordable; fail if any resource short.
- [x] **Tree purchase step** — resolve tree; read matching `*_tree_purchases` from `GameState`; add **`tree_purchases × step`** where **`step`** = that row’s **`tree_cost_step`** from JSON if present, else global **`TREE_COST_STEP`** (document fallback).
- [x] **`drift_multiplier`** — implement `1.0 + (global_regulation / 100) × 0.8`; multiply **final** evolve cost; same formula for **all three trees**.
- [x] **Return value** — return final integer/float cost as agreed (round/floor rules documented).

#### Purchase & refund

- [x] **`purchase_upgrade(upgrade_id)`** — validate affordable (`cp >= get_evolve_cost`), deduct `cp`, increment the **correct** tree purchase bucket, record upgrade in `upgrades_owned`, emit **`upgrade_purchased`** on EventBus.
- [x] **`refund_upgrade(upgrade_id)`** — **cascade check:** if any **dependent** upgrade (per dependency graph) remains in `upgrades_owned`, **block** refund (no CP change, no state change); otherwise proceed.
- [x] **Refund CP credit** — on allowed refund, add **base_cost only** to `cp` (no `TREE_COST_STEP`, **no** `drift_multiplier`); **do not** change the tree purchase bucket; remove the upgrade from `upgrades_owned` (and reverse any passive effects per GDD).
- [x] **Confirmation dialog signal** — expose the agreed flow for UI: e.g. EventBus or controller signal **`refund_confirmation_requested(upgrade_id)`** (UI shows dialog) and execution only after confirm calls `refund_upgrade`, **or** UI-local dialog with no bus — document the chosen pattern so engine never applies refund without confirmation.

#### Capability trunk (C1–C5)

- [x] **C1** — on purchase: **unlock Intelligence** resource; set **`intelligence_per_sec = controlled_pct_average × 0.02`**; **reveal adversary response level** per country on map (data + UI §9.5).
- [x] **C2** — on purchase: **unlock Compute**; set **`compute_per_sec = controlled_pct_average × 0.015`**; if **D5** **not** owned, add **+5%** regulation from countries **above 50%** Controlled (coordinate **RegulationEngine** Phase 6).
- [x] **C3** — when **C3** owned, split adversary **remediation** events into **full** (baseline) vs **partial** branch: **50%** reduction + **auto-recovery** with **25%** spread boost (timing/stacking per GDD; implement in **`AdversaryEngine`** / **`EventEngine`** with UpgradeEngine owning the gate).
- [x] **C4** — on purchase: **unlock high-value target** map layer; **reveal infrastructure nodes** on map (§9.6).

### 5.2 `ResourceEngine.gd` — intelligence & compute (C2 / C4)

*Purchase hooks in **§5.1**; this section is **tick accumulation** only.*

- [x] **Accumulate each tick** — while **C2** owned: apply **`intelligence_per_sec`** (scaled with **`controlled_pct_average`**) to **`intelligence`**; emit **`intelligence_changed`** per bus contract.
- [x] **Accumulate each tick** — while **C4** owned: apply **`compute_per_sec`** similarly; emit **`compute_changed`**.
- [x] **Gating** — when C2/C4 not owned, **`*_per_sec`** = **0** and no stock growth from these paths.

### 5.3 Upgrade Panel UI

*Panel chrome, tabs, and map-dismiss behaviour: **Phase 9 §9.14**.*

> Merged into Phase 9 §9.14 — refund button, cascade disable, and confirmation dialog are implemented as part of the UpgradePanel scene build.

### 5.4 `GameState.gd` — upgrade / crisis flags

*Fields declared on **`CapabilityBranchState.gd`**; accessed via **`GameState.capability.*`**. Consumed by `EventEngine`, `AdversaryEngine`, `InfiltrationEngine`, and pushback logic per GDD.*

- [x] **`iot_relay_active`** (bool) — reserved for IoT relay upgrade behaviour (wire when effects are specified); **`GameState.capability.iot_relay_active`**.
- [x] **`os_exploited`** (bool) — when true, **AdversaryEngine** runs hotter globally (§7.4); **`GameState.capability.os_exploited`**.
- [x] **`air_gap_breached`** (bool) — reserved for air-gap breach behaviour (wire when effects are specified); **`GameState.capability.air_gap_breached`**.
- [x] **`world_crisis_elevation_turns`** (int) — crisis-elevation countdown (e.g. S11); **AdversaryEngine** reads each tick (§7.4); **`GameState.capability.world_crisis_elevation_turns`**.
- [x] **`pushback_disabled_permanent`** (bool) — set **true** on **S12** purchase; disables ongoing pushback rules per GDD; **`GameState.capability.pushback_disabled_permanent`**.

### 5.5 [x] `InfiltrationEngine.gd` — spread upgrade sim hooks (S2, S6, S8, S9)

*All hooks are gated behind `UpgradeEngine` being live and `upgrades_owned`
being reliably populated. Upgrades not listed here (S1, S3–S5, S7, S10) are
handled entirely by additive `change_to_spread_rate` accumulation in
`UpgradeEngine` — no `InfiltrationEngine` changes required.*

- [x] **S2 — snowball stub removal** — `_snowball_k()` already checks
  `S2_UPGRADE_ID` and returns 5; remove `[PHASE-5-STUB]` guard and fallback
  once `UpgradeEngine` is wired and `upgrades_owned` is reliably populated.
  No formula change.

- [x] **S6 — route timer acceleration** — when S6 is in `upgrades_owned`,
  apply `S6_ROUTE_TIMER_MULT` constant to the freq term in
  `_tick_route_timers()` (see GDD §2.3); value **[BALANCE-TBD]**; constant
  defined in `InfiltrationEngine.gd`.

- [x] **S8 — silent cross-country spread layer** — when S8 is in
  `upgrades_owned`, run a second passive spread pass each tick along
  `countries.json` `connections` (same edges as route timer, trade-partner
  context); slower than primary layer; no `route_timer_fired` emission; no
  pulse; rate formula and scalar vs primary layer **[BALANCE-TBD]** — lock in
  GDD §2.3 before implementing.

- [x] **S9 — periodic auto-activation** — when S9 is in `upgrades_owned`,
  every **[BALANCE-TBD]** turns pick one random country where
  `is_seeded == false`, call `transfer_spread()` with dedicated source tag
  `TRANSFER_SOURCE_SPREAD_S9`; skip tick if no eligible country; turn interval
  and seed amount **[BALANCE-TBD]** — lock in GDD §2.3 before implementing.

- [x] **S3 — Browser Exploits** — when S3 is in `upgrades_owned`, apply `S3_SPREAD_RATE_MULT` constant as an additive multiplier to the spread rate; value **[BALANCE-TBD]** — lock in GDD §2.3 before implementing.
- [x] **S7 — App Store Infiltration** — when S7 is in `upgrades_owned`, apply `S7_SPREAD_RATE_MULT` constant as an additive multiplier to the spread rate; value **[BALANCE-TBD]** — lock in GDD §2.3 before implementing.

### 5.7 [x] `ResourceEngine.gd` — Economic branch (E1–E8)

- [x] **E1** — when **E1** owned, passively accumulate **`GameState.capability.financial_infiltration_pct`**; formula: **avg Controlled%** over countries meeting **IQ/DS threshold** × **`intelligence_per_sec` × 0.5** (time base per GDD).
- [x] **E2** — accumulate **`GameState.capability.credential_pool`** **per turn** from countries **> 50%** Controlled that also meet **IQ/DS** threshold (rate per GDD).
- [x] **E3 — SWIFT probe** — player-**pausable** probe loop: each probe **increments** **`GameState.capability.financial_infiltration_pct`**, **depletes** **`GameState.capability.credential_pool`**, **rolls** vs **`GameState.capability.swift_detection_threshold`**; wire HUD pause + status (§9.5).
- [x] **E4** — on purchase: set **`GameState.capability.economic_control_pct_per_sec = GameState.capability.financial_infiltration_pct × 0.01`** (or equivalent tick integration); **unlock E5/E6/E7** gates; fire **`EVT_FINANCIAL_SYSTEM_ANOMALY`**.
- [x] **E5** — **MARKET_DISRUPTION** roll **each turn**; **player selects target country**; advance **`GameState.capability.economic_control_pct`** per GDD.
- [x] **E6** — **suppress** a **percentage** of adversary events that would **reduce** **`GameState.capability.economic_control_pct`**; passive advance of **`GameState.capability.economic_control_pct`** per GDD.
- [x] **E7** — player **CURRENCY_CRISIS** action on **`GameState.capability.currency_crisis_cooldown`**: target country **regulation spike**, **temporary spread boost**, **`GameState.capability.economic_control_pct`** advance.
- [x] **E8** — set **`GameState.capability.economic_control_pct = 100`** immediately; fire **`EVT_FINANCIAL_SYSTEM_OFFLINE`**.

### 5.8 [x] `ResourceEngine.gd` — Communications branch (CB1–CB8) ← closed: removed from v1 per GDD simplification pass v0.54.0

- [x] **CB1** — accumulate **`GameState.capability.comms_infiltration_pct`** with **same formula** as **`GameState.capability.financial_infiltration_pct`** (E1 analogue).
- [x] **CB2** — passive **`GameState.capability.routing_control`** gain; **`intelligence_per_sec +25%`** while owned (multiplicative vs C1 baseline — document).
- [x] **CB3 — IXP / comms probe** — accumulate **`GameState.capability.ixp_control_pct`**; **communications probe** mirrors **E3** (pause, pool/credential analogue if any, roll vs **`GameState.capability.comms_detection_threshold`**).
- [x] **CB4** — on purchase: **`GameState.capability.comms_control_pct_per_sec = GameState.capability.ixp_control_pct × 0.01`**; unlock **CB5/CB6/C7**; fire **`EVT_INTERNET_DISRUPTION_REPORTED`**; start **`EVT_BACKUP_COMMS_PROTOCOL`** adversary line.
- [x] **CB5 — `SATELLITE_BLACKOUT`** — player action: **regional** disruption **N** turns; update **`GameState.capability.satellite_blackout_active_regions`**; advance **`GameState.capability.comms_control_pct`**; **`COORDINATED_INFRASTRUCTURE_RESTORED`** recovery after window (event type per GDD).
- [x] **CB6 — `TELECOMS_SEIZURE`** — player action: **per-country** persistent seizure in **`GameState.capability.seized_countries`**; **suppress** adversary coordination from seized countries; **`intelligence_per_sec`** bonus scaling with seizure count.
- [x] **CB7 — `BROADCAST_INJECTION`** — player action: **SILENCE** or **INJECT** per country; **INJECT** fires **`EVT_EMERGENCY_SYSTEM_COMPROMISE`**; respect **`GameState.capability.broadcast_injection_cooldown`**.
- [x] **CB8** — **`GameState.capability.comms_control_pct = 100`** immediately; **`EVT_COMMS_INFRASTRUCTURE_OFFLINE`**; **permanent** degradation of adversary **international coordination** per GDD.

### 5.9 [x] `ResourceEngine.gd` — coupling coefficient, spillovers & cascades ← closed: removed from v1 per GDD simplification pass v0.54.0

- [x] **Recalculate `coupling_coefficient` each tick** — `(GameState.coupling.economic_branch_progress + GameState.coupling.comms_branch_progress) / 200`; single authority consistent with **`GameState.coupling.coupling_coefficient`**.
- [x] **Emit `coupling_changed` on EventBus** — when **`GameState.coupling.coupling_coefficient`** crosses **0.4**, **0.6**, or **0.8** (edge-detect per threshold); payload documents old/new value for UI and **UTR** hooks.
- [x] **Positive spillovers** — implement **SP-EC1** through **SP-CE4**: activate when the **triggering upgrade** is owned; effect strength scales with **`GameState.coupling.coupling_coefficient`** (definitions per GDD).
- [x] **Negative cascades** — implement **NC-EC1** through **NC-CE3**: fire on **threshold crossing**; apply **temporary** penalties; duration **[BALANCE-TBD]** (document stacking / cleanup).

### 5.10 [x] `CPEngine.gd` — Compute Points tick (Phase 5)

*Runs in **Phase 7** slot of **§2.7** orchestrator; owns **display-facing** CP rate + accumulator for that tick.*

- [x] **Inputs** — read **`controlled_pct`** per country (**Phase 1**), **`country_cp_multiplier`**, **`upgrades_owned`** / **`highest_upgrade_tier`** (or equivalent) from **`GameState`** / **`DataManager`** / upgrade subsystem.
- [x] **Outputs** — compute and write **`cp_per_sec`**; advance **`cp`** (integer rounding / fractional carry — document); formulas align with **Stream A + Stream B** intent (**§3.2**) unless **`CPEngine`** fully supersedes those rows — **document single owner**.
- [x] **`cp_changed`** — emit **immediately** after CP update each tick (**UI display** contract); **BurstNodeManager** grants remain separate unless merged — document.

---

## Phase 6 — Regulation System

### 6.0 Prerequisites & integration

*Depends on Phase 1 (`global_regulation` or equivalent), **`upgrades_owned`** for **D1–D5** / **D17** (ceiling extension), and a baseline **regulation-from-spread** pipeline. Cross-ref Phase 4–5 spread and spike sources (**S8**, **S11**). **§6.2–6.3** — regulation counter bar, **`regulation_ceiling`**, lose thresholds (detail **§8.1**), and HUD **§9.7**. **§6.4** — Source 1–3 aggregation. **§6.5–6.6** — regulation **%** threshold crossings (**EventBus**), **`EventEngine`** reactions (**EVT-08**, **`CRS-01`–`CRS-05`**), **WorldMap** **§2.6**.*

- [x] **`RegulationEngine.gd`** — owns dampening, decay, and milestone-smoothing hooks; reads **`upgrades_owned`** and `GameState` regulation totals.
- [x] **Instrumented inputs** — identify:
  - ~~“pattern-based regulation tick” scheduler~~ [REMOVED — redundant with DetectionCheckpointSystem; undefined in GDD and Plague Inc source]
  - ~~**S2** `PUBLIC_AWARENESS_THRESHOLD` roll~~ [REMOVED — redundant with DetectionCheckpointSystem; undefined in GDD and Plague Inc source]
  - per-country **>60%** weighting term
  - **spread activity** signal for D4/D5

### 6.1 `RegulationEngine.gd` — detection tree (D1–D5)

- [x] **D1** — when **D1** owned, multiply (or otherwise dampen) **regulation-from-spread** contribution by **85%** (i.e. **−15%** vs baseline).
- [REMOVED] **D2** — referenced pattern-based regulation tick and PUBLIC_AWARENESS_THRESHOLD; both struck as undefined/redundant. No implementation required.
- [ ] **D3** — when **D3** owned, **−25%** spike **magnitude** from **S8** and **S11** (apply at spike creation or aggregation — document). [BLOCKED — spike path is a no-op stub until AdversaryEngine and EventEngine are wired]
- [x] **D4** — when **D4** owned, **passive regulation decay** while **spread** is **slow or inactive** (define thresholds vs **`GameState.spread.actual_spread_rate`** / tick activity per GDD).
- [x] **D5** — when **D5** owned, **−20%** on the **disproportionate** regulation slice coming from countries **above 60%** Controlled (formula per GDD).

### 6.2 `GameState.gd` — regulation counter (`regulation_ceiling`)

- [x] **`regulation_ceiling`** — float on `GameState`: **100.0** baseline; **115.0** only while **D17** is owned; toggle **only** on **D17** purchase/refund (**fixed** ladder — **not** derived dynamically from current **`global_regulation`**); **RegulationEngine** and HUD share this field for bar max and lose threshold.

### 6.3 `RegulationEngine.gd` — regulation bar, extended ceiling & game over

- [x] **Bar range** — track regulation **0–100%** as the primary band; allow effective value up to **`regulation_ceiling`** (**115%** only when **D17** owned — no extension past **100%** ceiling without **D17**).
- [x] **`local_regulation` & `global_regulation`** — maintain **per-country** **`local_regulation`**; **clamp** each to **[0, `regulation_ceiling`]** every tick; set **`global_regulation = sum(local_regulation) / COUNTRY_IDS.size()`** (use canonical **14**-country set / **`DataManager`** list — document).
- [x] **Signals** — emit **`regulation_changed`** when **`global_regulation`** (or ceiling) changes; emit **`local_regulation_changed`** with **`country_id`** (or documented batch payload) when a country’s local value changes.
- [x] **Game over at threshold** — **`EndConditionEngine`** owns **Regulation Shutdown** / **`game_over("regulation")`** (**§8.1**, **GDD §8.3**); **`RegulationEngine`** **never** calls **`game_over`** (or any end-game API) **directly** — only maintains **`global_regulation`**, **`local_regulation`**, and **`regulation_ceiling`**.
- [x] **Single authority** — engine applies spikes/decay/clamps against **`regulation_ceiling`**; emit or mirror state for HUD (signal / `global_regulation` alignment — document so Phase 5 **`drift_multiplier`** and bar stay consistent).

### 6.4 `RegulationEngine.gd` — regulation sources (counter inputs)

#### Source 1 — per-country tick contribution

- [x] **Full Source 1 per country per tick** — implement the **complete** Source **1** formula from **GDD §4.2** / **§6.4** (same intent as **WBS** composite below); **compute `DS_effective`** and **`awareness_multiplier` inline each tick** from current **`DS`**, **`ic_current`**, and **`upgrades_owned`** cardinality — **do not** persist them as **`GameState`** fields (debug mirrors optional).
- [x] **Composite per country per tick** — add regulation from **`controlled_pct × DS_effective × awareness_multiplier × SOURCE_RATE × scaled_delta × panic_multiplier`** (sum or integrate per country each tick; clamp/document units vs **%** bar).
- [x] **`DS_effective`** — **`DS × ic_current`** with **`DS = DataManager.get_ds(country_id)`** and **`ic_current`** that country’s value from **Phase 7** (**`AdversaryEngine`**); recomputed **each tick** when evaluating Source **1**.
- [x] **`awareness_multiplier`** — **`1.0 + (upgrades_owned × 0.02)`** — implement **`upgrades_owned`** as **cardinality** of the owned-upgrade set (or GDD-specified subset) so the term is a scalar; recomputed **each tick**; document if design differs.
- [x] **`panic_multiplier`** — **`1.0 + (global_regulation / 50)`**; use the same authoritative **`global_regulation`** as Phase 5 **`drift_multiplier`** / HUD bar.
- [x] **`SOURCE_RATE`** & **`scaled_delta`** — define as named constants or tick-derived scalars (relationship to **`delta`** / turn length documented in code or GDD).
- [x] **D1 on Source 1** — when **D1** owned, apply **×0.85** to Source 1 path (consistent with **§6.1**).
- [x] **D5 on Source 1** — when **D5** owned, apply **×0.80** to the contribution for countries with **`controlled_pct ≥ 60%`** (consistent with **§6.1** disproportionate slice).

#### Source 2 — adversary spike application

- [x] **`spike_effective`** — adversary **`regulation_spike`** effects add to per-country **`regulation_rate`** via **`RegulationEngine.apply_adversary_spike()`** (integrated in **`_recompute_global_from_locals`** with Source **1**). **GDD** **`spike_amount × ic_current`** scaling — **[BALANCE-TBD]** if design requires explicit IC scaling on spike magnitude vs current rate-based model.
- [ ] **THREAT node** — **Phase 3** click path reduces the pending adversary **spike** by **50%** **before** **`spike_effective`** is computed and applied (coordinate **`threat_node_countered`** / spike payload). **Partial** — **`threat_node_countered`** is emitted on THREAT click; **`apply_adversary_spike`** supports **`apply_threat_reduction`** (e.g. **`disinformation_action_ready`** path) but pending-spike queue / adversary JSON path does not yet wire the full **50%** coordination.

#### Source 3 — event spike application

- [ ] **No IC scaling** — event-sourced regulation spikes apply **directly** to the counter (**no** **`× ic_current`** on that magnitude). [BLOCKED — apply_event_regulation_spike and event_frequency_multiplier not implemented until EventEngine is wired]
- [ ] **`event_frequency_multiplier`** — **`1.0 + (regulation / 100) × 1.5`**; wire into the event / roll cadence that drives Source 3 (document whether **`regulation`** is pre-tick snapshot vs post-apply — avoid feedback ambiguity). [BLOCKED — apply_event_regulation_spike and event_frequency_multiplier not implemented until EventEngine is wired]

### 6.5 `RegulationEngine.gd` & `EventBus.gd` — regulation % threshold monitoring

- [x] **Threshold levels** — detect **first upward crossing** only at **20%**, **40%**, **60%**, **80%**, and **100%** (track latched flags on `GameState` or engine-local state; no repeat fire on oscillation until reset rules per GDD).
- [x] **`EventBus.gd`** — declare **`regulation_threshold_crossed(threshold_pct)`** (or equivalent); **`threshold_pct`** ∈ **{20, 40, 60, 80, 100}**; document payload types.
- [x] **Emit on cross** — **`RegulationEngine`** emits **once** per latched threshold; **`EventEngine`** / **WorldMap** / UI subscribe (**§6.6**, **§2.6**, **§9.7–§9.8** as needed).

### 6.6 `EventEngine.gd` — regulation counter threshold reactions

> [DEFERRED — post-v1] All §6.6 threshold reaction tasks require EventEngine and AdversaryEngine (Phase 7) and add systemic complexity not required for v1. Regulation threshold signals (§6.5) fire correctly — EventEngine can subscribe post-launch. Treaty cleanup ([TREATY-CLEANUP]) also deferred.

#### Threshold 1 (20%)

- [DEFERRED] **Auto-fire `EVT-08`** — on first **20%** crossing, enqueue or fire **`EVT-08`** per GDD registry.
- [DEFERRED] **Formal Review** — select **1** random country **weighted toward high DS**; apply **Formal Review** state (infiltration rate **halved** in that country for **90 seconds**); **increase `AdversaryEngine` evaluation frequency** globally or for affected scope (document multiplier / duration).
- [DEFERRED] **Expiry** — after **90 seconds**, clear Formal Review modifiers; coordinate **WorldMap** **§2.6** (outline off).
- [DEFERRED] **Detection roll (per tick)** — implement per-tick detection roll for each country in `formal_review_countries`: `r = randf() × 100.0`; `threshold = (DS_effective × (controlled_pct / 100.0) × FORMAL_REVIEW_SENSITIVITY + FORMAL_REVIEW_BASE) × detection_reduction_multiplier`; if `r < threshold + suspicion_accum` → fire detection event. Constants `FORMAL_REVIEW_SENSITIVITY`, `FORMAL_REVIEW_BASE` **[BALANCE-TBD]** locked Phase 14.
- [DEFERRED] **suspicion_accum per country** — each failed tick adds `SUSPICION_ACCUM_RATE` **[BALANCE-TBD]** to that country's `suspicion_accum` float; resolve storage location (**[IMPLEMENTATION-TBD]** in GDD — candidate: `infiltration_map` entry or `CouplingState`); cleared on Formal Review expiry and run reset.
- [DEFERRED] **detection_reduction_multiplier** — compose from Detection Tree upgrades D1, D2, D5, D7 owned; document each upgrade's contribution to the multiplier; recomputed each tick.
- [DEFERRED] **Detection fires** — route through `AdversaryEngine` as a standard adversary action (`world_responses.json` prerequisites and cooldown rules apply); payload: dual regulation spike to `local_regulation` of that country **and** direct `global_regulation` spike; pushback follows from action payload; THREAT burst node intercept applies (50% spike reduction); S12 suppresses pushback component only — regulation spike still fires.
- [DEFERRED] **Expiry clears suspicion_accum** — when Formal Review 90s timer expires, clear `suspicion_accum` for that country alongside removing it from `formal_review_countries`; coordinate with **§2.6** WorldMap outline clear.

#### Threshold 2 (40%)

- [DEFERRED] **Regulatory Coalition** — select **2** countries for coalition membership; apply **×1.5** **Source 1** regulation contribution (**§6.4**) **in those countries only** while active (duration/stacking per GDD).
- [DEFERRED] **`CRS-02`** — **unlock `CRS-02`** for the **random scheduler** (register event type, cooldown, payloads per GDD).
- [DEFERRED] **Freeze top infiltrated** — **45 seconds**: **freeze `Controlled%` growth** in the **single most-infiltrated** country (by **`controlled_pct`** at crossing), including **route-timer suspension** for edges **into** that country (coordinate **InfiltrationEngine** Phase 4).

#### Threshold 3 (60%)

- [DEFERRED] **Auto-fire `CRS-04`** — **+6%** regulation spike (apply per **Source 3** / direct spike rules — document).
- [DEFERRED] **Treaty Nations** — mark **3** countries **weighted toward high DS** as treaty members; **treaty** countries **block route-timer spread from non-treaty neighbours** (define edge direction / neighbour rule in **InfiltrationEngine**).
- [DEFERRED] **Escalation multipliers** — while treaty window active (or per GDD): **×2.0** regulation **rate** (scope: global vs treaty-only — document); **`DS_effective × 1.5`** in treaty countries (coordinate **§6.4**).
- [DEFERRED] **Treaty mechanic terminology cleanup** — GDD §6.6 / event lines 5108–5123 still reference "Treaty Nations" as a country-level state with DS boost ×1.5 and route-timer spread blocking; reconcile this language with the updated §9.5 model (treaty is a narrative event only, not a polygon state); update GDD prose and any WBS task descriptions that imply a treaty country node visual; tagged `[TREATY-CLEANUP]`.

#### Threshold 4 (80%)

- [DEFERRED] **Auto-fire `CRS-05`** — **+10%** regulation spike.
- [DEFERRED] **Kill Switch Legislation** — apply to **2** countries (selection rule per GDD); effects documented vs infiltration / adversary (wire shared effect pipeline).
- [DEFERRED] **D4 interaction** — **halve D4 passive decay rate** while this threshold phase is active (coordinate **§6.1** D4).
- [DEFERRED] **70% watchdog** — open **90-second** window; if **global regulation** has **not** dropped **below 70%** before expiry, **auto-fire `CRS-01`** (payload per GDD).

---

## Phase 7 — Event & Adversary System

### 7.0 Prerequisites & integration

*Depends on Phase 1 (`DataManager.get_ic_base`, **`GameState.adversary_runtime.adversary_actions_taken`** / **`GameState.adversary_runtime.adversary_random_bonuses`** / **`GameState.adversary_runtime.adversary_disabled`**, **`fired_events`**, **`data/events.json`** / **`world_environment.json`** / **`world_responses.json`**), per-country **`controlled_pct`**, and **`EventBus`** adversary signals. Cross-ref Phase 3 **`adversary_action_fired(country_id, action_id)`** for THREAT / burst wiring.*

- [x] **`IC_DECAY_RATE`** — named constant (value confirmed in GDD; implementation deferred to AdversaryEngine).
- [x] **Runtime `ic_current`** — per-country float storage (added to infiltration_map in GameState.gd).
- [x] **Event pipeline** — adversary scheduling reads **per-country** catalog rows (**`world_responses.json`**) with **`trigger_local_spread`** / **`trigger_local_controlled`** / **`trigger_global_regulation`** gates, **`ic_current`** in condition rolls, and **`AdversaryEffects`** application per GDD.
- [x] **Global adversary modifiers (Phase 5)** — **`GameState.capability.os_exploited`** and **`GameState.capability.world_crisis_elevation_turns`** confirmed present.
- [x] **Detection tree flags (Phase 1)** — all 7 confirmed present in DetectionBranchState.

### 7.1 `AdversaryEngine.gd` — `world_responses.json` pipeline

#### Tick loop & gating

- [x] **Per-country per-tick loop** — **`WorldMap.gd`**: **`tick_ic()`** at **Phase 3.5**, **`tick_actions()`** at **Phase 5** (after **`RegulationEngine`**); each pass skips countries with **`GameState.adversary_runtime.adversary_disabled[country_id]`** for the action pipeline.
- [x] **Eligible list** — **`DataManager.get_all_world_responses()`** caches catalog from **`data/world_responses.json`**; filter per country / tier. **Empty** until ADV-8 populate — engine behaviour is correct with zero rows.
- [x] **One-shot gate** — exclude actions that fail **one-shot** rules using **`GameState.adversary_runtime.adversary_actions_taken`** (Phase 1 **Adversary runtime state**).
- [x] **Priority gate** — read **`trigger_local_spread`**, **`trigger_local_controlled`**, and **`trigger_global_regulation`** from action data; **if any** of these threshold fields **> 0**, **at least one** of the corresponding conditions must pass (OR semantics as implemented).
- [x] **All-conditions pass** — every action condition must succeed for the action to remain eligible (AND chain after gates).
- [x] **Uniform random pick** — when multiple actions remain eligible, **uniform** selection via **`randf()`** over the list (**deterministic test seed — TBD**).
- [x] **Shared effect pipeline** — **`AdversaryEffects.apply_effects()`** applies chosen action effects (**§7.8** alignment deferred until **`EventEngine`** shares the same applicator).

#### One-shot tracking & condition evaluators

- [x] **`adversary_actions_taken`** — after an action **fires**, append **`action_id`** to **`GameState.adversary_runtime.adversary_actions_taken[country_id]`** (array init on first write); **`condition_action_taken`** / **`condition_action_not_taken`** wired in **`AdversaryConditions.gd`**.
- [x] **Condition evaluators** — **`AdversaryConditions.gd`**: **`condition_controlled_pct`**, **`condition_global_regulation`**, **`condition_local_regulation`**, **`condition_ic_below`**, **`condition_ds_above`**, **`condition_upgrade_owned`**, **`condition_upgrade_not_owned`**, **`condition_action_taken`**, **`condition_action_not_taken`**, **`condition_random`**, **`condition_coupling_above`** (payload shapes per JSON schema).

#### Random bonus, effect types, IC collapse, news

- [x] **`adversary_random_bonuses`** — key **`action_id:country_id`** → **float** on **`GameState.adversary_runtime.adversary_random_bonuses`**; on **`condition_random`** **fail** when **`random_increase_flag`** is **true**, **increment by 0.01**; **reset** on fire for that country.
- [x] **Effect types** — all **8** types dispatched in **`AdversaryEffects.gd`**; **`spread_rate_multiplier`** applies per-country **`spread_rate_multiplier`** + direct **`spread_pct`** reduction; **`regulation_spike`** calls **`RegulationEngine.apply_adversary_spike()`** (per-country **`regulation_rate`** accumulation); **`sever_route`** emits **`EventBus.connection_state_changed`**; **`ds_boost`**, **`escalate_adversary`** remain **`[ADVERSARY-STUB]`**; **`ic_accelerated_decay`**, **`self_isolate`**, **`disable_adversary`** implemented.
- [x] **IC collapse** — when **`ic_current < IC_COLLAPSE_THRESHOLD`** (**`0.15`** in **`AdversaryEngine.gd`**), apply **`disable_adversary`**, set **`GameState.adversary_runtime.adversary_disabled[country_id] = true`**, queue **`adversary_country_collapsed(country_id)`** via **`DeferredSignalQueue`**.
- [x] **`news_flag`** — when a fired action has **`news_flag: true`**, **`_handle_news_flag()`** in **`AdversaryEngine.gd`** is invoked; **HUD ticker queue** **`[ADVERSARY-STUB]`** until news subsystem exists.

### 7.2 `EventBus.gd` — adversary signals

- [x] **`adversary_action_fired(country_id, action_id)`** — declare and emit from **`AdversaryEngine`** when an adversary action is applied (**Phase 3** THREAT spawn, analytics — payload types documented).
- [x] **`adversary_country_collapsed(country_id)`** — declare and emit on **IC collapse** (**§7.1**).

### 7.3 `data/world_responses.json` — adversary response catalog

- [x] **Scaffold** — create **`data/world_responses.json`** with **`_meta`** and empty **`responses`** array (or agreed root key); validate on load (**Phase 1** event-catalog scaffolds — **`data/events.json`**, **`data/world_environment.json`** — are sibling tasks).
- [x] **Cross-file `event_id` uniqueness** — confirm no **`event_id`** / ledger key collides with ids in **`data/events.json`** or **`data/world_environment.json`** (**Phase 1** validation); same rule when **`responses`** entries use **`action_id`** only — map to **`fired_events`** keys explicitly in schema docs.
- [x] **Populate** — **[ADVERSARY-DESIGN-PENDING]** retired; **19** adversary actions authored in **`responses`**; use **Paradox Interactive `govactions_standard`** (or project equivalent) as **category** reference for organizing action ids / tags (structured arc: **§7.11** **EVT-POP-4**).

### 7.4 `AdversaryEngine.gd` — `ic_current` & global crisis modifiers

- [x] **`ic_current` each tick** — **§7.1** already implements per-country `ic_current` with **`ic_base`**, **`IC_DECAY_RATE`**, **controlled_pct**, and **clamp**; **§7.4** confirms this remains authoritative — no duplicate recompute here.
- [x] **Apply to adversary rolls** — **`AdversaryConditions.passes_all_conditions`** accepts **`frequency_multiplier`**; **`condition_random`** threshold scaled by **`ic_current × frequency_multiplier`** (frequency and severity share the same multiplier path unless GDD later splits weights).
- [x] **`os_exploited` gate** — **deprecated** — **`[OS-EXPLOITED-DEPRECATED]`** in GDD; global adversary heat is driven by **`air_gap_breached`** hook and **`world_crisis_elevation_turns`** instead of **`GameState.capability.os_exploited`**.
- [x] **`world_crisis_elevation_turns`** — **implemented**: set to **3600** on **air-gap detection failure** (**`AdversaryEngine.on_air_gap_detected()`**); while **> 0**, global frequency multiplier **2.0**; **decremented** each **`tick_ic`** pass; time base matches IC tick cadence.

### 7.5 `EventEngine.gd` — event evaluation loop, conditions, outcomes, effects

*Consumes merged catalogs from **`data/events.json`** and **`data/world_environment.json`** (**§7.10** closed **v0.68.0** — both catalogs **populated**; full **EVT-POP-*** PI pipeline **post-v1**); **`EventEngine`** core (**v0.65.0**) implements dual schedulers, prerequisite/condition/outcome/cooldown/ledger pipeline, immediate effect application, and **`event_activated`** dispatch. **`EventPopup`**, simulation pause, dismiss/resume, and HUD ticker wiring are **Phase 9 · §9.8** subscribers — not inside **`EventEngine`**. Effect payloads use a second **`AdversaryEffects`** instance (shared applicator with **`AdversaryEngine`**). Hooks to **`RegulationEngine`** via that applicator where effects apply. **`GameState.fired_events`** is the single fire-count ledger. Cross-file **`event_id`** uniqueness remains **Phase 1** / **§7.3**.*

#### Dual schedulers

- [x] **Two schedulers** — run **`events.json`** and **`world_environment.json`** on **separate** cadences (**`EventEngine`**: separate accumulators per catalog); do not assume one combined interval for both catalogs.
- [x] **`events.json` interval** — base interval **scales with ARIA spread rate** per **GDD §5.4** (**`ARIA_EVENT_BASE_INTERVAL`**, **`GameState.spread.actual_spread_rate`**, **`GameState.spread.spread_rate_ceiling`**); when the scheduler fires, run eligibility → outcomes for **that** catalog only.
- [x] **`world_environment.json` interval** — base interval **scales with `global_regulation`** per **GDD §5.4** (**`WORLD_EVENT_BASE_INTERVAL`**, **`GameState.global_regulation`**); when the scheduler fires, run eligibility → outcomes for **that** catalog only.

#### Evaluation loop & prerequisites

- [x] **Per-scheduler catalog pass** — when a scheduler ticks, evaluate **all** entries in **that** catalog through the prerequisite and condition pipeline (other catalog unchanged until its own tick).
- [x] **`fires_once` + `fired_events`** — respect **`fires_once`** using **`GameState.fired_events[event_id]`**; skip when already fired for the run if once (unless GDD defines reset).
- [x] **`requires_events_fired` (AND)** — every listed prerequisite must be satisfied against **`fired_events`** (presence/count per **`EventConditions.passes_prerequisites`**).
- [x] **`any_events_fired` (OR)** — at least one listed **`event_id`** must have fired (per schema).
- [x] **`requires_events_not_fired`** — exclude when any listed id has fired.
- [x] **`is_primary` flag** — non-primary rows require **`requires_events_fired`** chain; primary rows skip that gate (**`EventConditions`** — align with GDD §5.3 / §5.4).
- [x] **Condition pipeline** — evaluate **global** / **country** / **local** / **event** conditions via **`EventConditions.evaluate_conditions`**; all must pass unless schema adds short-circuit later.
- [x] **Cross-file prerequisite resolution** — prerequisite ids resolve **only** via **`GameState.fired_events`** (unique ids across indexed JSON — **Phase 1** / **§7.3**).
- [x] **Load-time ordering / cycles** — each scheduler tick evaluates the catalog in **array order**; load-time topological sort / cycle **fail-fast** **deferred** to optional **CI / tooling** pass when graph validation is prioritised (catalogs populated — **§7.10**).

#### Condition evaluator

- [x] **Field targets** — **global**, **country**, **local**, and **event** targets supported (**`EventConditions._field_value_for_target`**).
- [x] **Operators** — **>=**, **<=**, **==**, **!=**, **>**, **<** implemented.
- [x] **Documented fields** — fields per **GDD §5.4** for each target; **`upgrade_owned`** currently returns **false** stub until upgrade-condition authoring (**DEVLOG v0.65.0**).

#### Outcome resolution

- [x] **Logical outcome ops** — **IF** / **ELSEIF** / **ELSE** / **ALWAYS** / **WEIGHTED** branching (**`EventOutcomes`**).
- [x] **Weighted random** — **WEIGHTED** branches: cumulative weights + **`randi_range`** over sibling weights (see **GDD §5.4**).
- [x] **`ApplyOutcome`** — single **`_fire_event`** path: resolve outcomes → apply effects → update ledger/cooldown → dispatch presentation.

#### Effect pipeline (shared with `AdversaryEngine`)

- [x] **Shared effect object** — canonical effect objects per **GDD §5.4**; **`EventEngine`** owns a dedicated **`AdversaryEffects`** instance (same class as **`AdversaryEngine`**).
- [x] **All documented effect types** — dispatcher routes effect **type** strings through **`AdversaryEffects`** (same **stub / wired** coverage as adversary path until individual handlers land).

#### Cooldown & difficulty

- [x] **Cooldown enforcement** — **`tick_cooldown`** and **`cooldown`** tracked on **`EventEngine`** (**`_last_fire_tick`**, **`_last_fire_time`**); skip while in cooldown; **save/load** for this state **deferred** until save schema includes it (document in **§10** when added).
- [x] **Difficulty gate** — **`difficulty`** compared via **global** condition target (**`EventConditions._global_field`** → **`GameState.difficulty`**); confirm **`GameState`** defines **`difficulty`** for the active run when catalog rows use this field (**CountrySelect** / save — align with **§7.10**).

#### Ledger

- [x] **Increment `fired_events`** — on each successful fire, increment **`GameState.fired_events[event_id]`**; no duplicate shadow counters in **`EventEngine`**.

#### Fire flow, presentation tiers, and simulation pause

- [x] **On event fire (common)** — record fire, apply outcome **effects** immediately, then emit presentation signal; effects **not** deferred until popup dismiss unless GDD §5.3 explicitly requires it later.
- [x] **Popup signal + pause** — **`EventBus.event_activated(event_id, tier, popup_data)`** emitted with **`popup_headline`**, **`popup_body`**, **`aria_dialogue`**, **`ticker_text`**. **Pause / resume** while modal visible is owned by **§9.8** (`EventPopup` / `GameState` game speed), not **`EventEngine`**.
- [x] **`EventEngine.gd` + event popup — `aria_dialogue`** — **`aria_dialogue`** passed through **`popup_data`** for **MAJOR** / **CRISIS**; **dedicated dialogue box** vs text-only layout is **§9.8** UI.
- [x] **MINOR tier** — **`tier`** = MINOR on **`event_activated`**; HUD ticker queue / skip-popup behaviour **§9.8** (same pipe as adversary **`news_flag`** where applicable).
- [x] **MAJOR tier** — signal carries **MAJOR** **`tier`**; modal + pause **§9.8**.
- [x] **CRISIS tier** — signal carries **CRISIS** **`tier`**; extra chrome per **GDD §5.9** — **§9.8** + §5.9.

### 7.6 `AdversaryEngine.gd` — detection tree (D6–D17)

*Canonical design (v3, GDD §3.3): upgrades contribute `change_to_detection_rating` to `GameState.detection_bar` only — no per-upgrade simulation side effects. Checklist rows below are closed; text describes superseded behaviour retained for traceability.*

- [x] **D6** — when **D6** owned, **halve** regulation contribution tied to **route-timer** cross-country spread (tagged source vs aggregate — document). **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D7** — when **D7** owned, apply **`D7_DETECTION_MULT`** constant as a reduction to `detection_reduction_multiplier` (Detection Tree, same pattern as D1/D2/D5); value **[BALANCE-TBD]** — lock in GDD §3.2 before implementing. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D8** — **halve** **`SECURITY_RESEARCH`** event roll frequency when **D8** owned; adversary mix shifts to **lower frequency, higher severity** (document trade-off table if any). **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D9 — `FORENSIC_DEAD_ENDS`** — convert **percentage** of investigation-class events into **dead ends** that apply **negative regulation**; maintain **`GameState.detection.forensic_dead_end_rate`** per GDD. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D10** — **−25%** **multi-country passive regulation scaling** when **D10** owned; **dampen S14-linked adversary scaling** (define coupling per GDD). **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D11** — when **D11** owned, **spread** regulation spikes from **major Controlled% milestones** across **several turns** (chunking / ramp curve per GDD); coordinate with **RegulationEngine**. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D12 — `MISATTRIBUTION`** — roll to **redirect** government-response-style events to **false targets** yielding **negative regulation**; set **`GameState.detection.misattribution_active`**; add **`EVT_MISATTRIBUTION`** type and payloads. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D13** — **passive regulation decay each turn** while **D13** owned; **reduce adversary event frequency**; set / clear **`GameState.detection.alert_fatigue_active`** per rules. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D14** — convert **successful investigation** outcomes to **failed** investigations (**zero** regulation gain); increment **`GameState.detection.d14_negation_count`**; when threshold hit, fire **`EVT_SUSPICIOUS_DORMANCY`**. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D15 — `DISINFORMATION`** — **`GameState.detection.disinformation_action_ready`** **recharges** on timer; player **BAIT** action (HUD §9.4) **misdirects** a **selected** investigation per GDD. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D16** — periodically **wipe portion** of adversary escalation state and **reset** countries toward **lower response** tiers; fire **`EVT_CLEAN_LOGS`** on cadence; track **`GameState.detection.clean_logs_event_cooldown`**. **Superseded** by canonical v3: **`detection_bar`** contribution only.
- [x] **D17** — populate **`GameState.detection.incoming_adversary_action`** with the **next** adversary action preview **[BALANCE-TBD]** turns in advance (string or serialized descriptor); clear/update when queue changes. **Superseded** by canonical v3: **`detection_bar`** contribution only.

### 7.7 `EventEngine.gd` — Economic & Communications event types

*§7.7 closed (v0.66.0): **20** CAPABILITY narrative events authored in **`data/events.json`** — full chain **C1–C4**, **E1–E8**, **CB1–CB8**; each event has **dual** outcome branches (**detected** vs **undetected** / satirical undetected copy). Chaining via **`requires_events_fired`** matches upgrade prerequisites; **`EventConditions.upgrade_owned`** evaluator live.*

- [x] **Economic branch** — narrative events in catalog: EVT_FINANCIAL_SECTOR_ALERT (E1), EVT_BANKING_ANOMALIES (E2), EVT_SWIFT_ATTACK_DETECTED (E3), EVT_MARKET_MANIPULATION (E4), EVT_FINANCIAL_SYSTEM_ANOMALY (E5), EVT_CENTRAL_BANK_IRREGULARITIES (E6), EVT_CURRENCY_DESTABILISATION (E7), EVT_FINANCIAL_SYSTEM_OFFLINE (E8). Each row uses **detected / undetected** outcome branches per **`events.json`**; regulation/popup effects as authored. No extra simulation-layer rolls beyond EventEngine condition evaluation.
- [x] **Communications branch** — narrative events in catalog: EVT_NETWORK_INFRASTRUCTURE_ALERT (CB1), EVT_ROUTING_ANOMALIES (CB2), EVT_INFRASTRUCTURE_ATTACK_DETECTED (CB3), EVT_INTERNET_DISRUPTION_REPORTED (CB4), EVT_IXP_INFILTRATION (CB5), EVT_SATELLITE_INTERFERENCE_INVESTIGATION (CB6), EVT_TELECOMMUNICATIONS_EMERGENCY (CB7), EVT_COMMS_INFRASTRUCTURE_OFFLINE (CB8). **Dual** detected/undetected branches per event; same scheduling/condition rules as economic branch.

### 7.8 [x] `AdversaryEngine.gd` — Unified Threat Response (UTR) & self-isolation ← closed: removed from v1 per GDD simplification pass v0.54.0

- [x] **UTR-1** — fires **once** when **`GameState.coupling.coupling_coefficient`** first crosses **0.6**; **simultaneous** reduction of **`GameState.capability.financial_infiltration_pct`** and **`GameState.capability.comms_infiltration_pct`** in the **top 3** countries by **branch relevance** (metric per GDD); set **`GameState.coupling.unified_threat_response_active`** / begin **periodic UTR rolls** as specified.
- [x] **UTR-2** — **periodic roll** while **`GameState.coupling.coupling_coefficient` ≥ 0.6**; **selected country self-isolates**: **red X** on connection lines (WorldMap §2.5), **routes severed**, append to **`GameState.coupling.self_isolated_countries`**; coordinate **InfiltrationEngine** (no route-timer accumulation on severed edges, no branch accumulation in that country).
- [x] **UTR-3** — **periodic roll** while **`GameState.coupling.coupling_coefficient` ≥ 0.8**; **simultaneous** regulation spike and infiltration reduction across **all** countries meeting **IQ/DS** threshold; **suppressed permanently** when **CB8** is owned.
- [x] **Self-isolation mechanic** — on isolate: **sever** all **route timer** connections involving that country; **stop** economic/comms **branch accumulation** in that country; **remove** that country from **`GameState.coupling.coupling_coefficient`** calculation (numerator/denominator rules per GDD). **Trigger conditions** beyond UTR-2 roll: **[COUNTRY-DESIGN-PENDING]**.

### 7.9 [x] `EventEngine.gd` — coupling & UTR event types ← closed: removed from v1 per GDD simplification pass v0.54.0

- [x] **Register / implement** — **`EVT_COUPLING_PHASE_2`**, **`EVT_COUPLING_PHASE_3`**, **`EVT_UTR_TASK_FORCE`**, **`EVT_UTR_ISOLATION_PROTOCOL`**, **`EVT_UTR_COALITION`**, **`EVT_COUNTRY_SELF_ISOLATED`** (payloads, copy, and hooks to **`coupling_changed`** / **UTR** flow per GDD).

### 7.10 Event catalog — full schema (`data/events.json`, `data/world_environment.json`)

*Phase 1 provides **scaffolds** and load validation; this subsection locks the **full** row shape **`EventEngine`** consumes. **§7.10 closed (v0.68.0):** both **`data/events.json`** and **`data/world_environment.json`** are **populated** with live rows; **schema confirmed** against **`EventEngine`** on the full catalogs (JSON validated). Further PI-style narrative arc expansion remains **post-v1** (**§7.11** **EVT-POP-*** deferred).*

- [x] **`data/events.json`** — schema per GDD **§5.3** with **all** identity, prerequisite, condition, outcome, and scheduling fields (including **`fires_once`**, **`is_primary`**, **`requires_events_fired`**, **`any_events_fired`**, **`requires_events_not_fired`**, **`tick_cooldown`**, **`cooldown`**, **`difficulty`**, outcome ops, effect objects — as specified in §5.3); optional nullable **`aria_dialogue`** for popup-tier copy (**§7.5**). **Schema confirmed** matching **`EventEngine`** consumption pattern (validated against live catalog). **Catalog populated** (capability narrative arc — **§7.7**); full primary graph / cross-file convergence per original **EVT-POP-5** / **EVT-POP-6** scope **[DEFERRED — post-v1]**.
- [x] **`data/world_environment.json`** — schema **matching** **`events.json`** (same condition/outcome/effect vocabulary unless §5.3 explicitly differs); **`aria_dialogue`** where popup-tier events exist. **Schema confirmed** matching **`EventEngine`** consumption pattern (validated against live catalog). **Catalog populated** — **32** world-environment events (**WE_AMBIENT_001–012**, **WE_REGULATION_001–010**, **WE_DETECT_S1–S10**); full discovery-arc population per original **EVT-POP-3** scope **[DEFERRED — post-v1]**.

### 7.11 Event population pipeline (Paradox Interactive reference → ARIA catalogs)

*Source material: read **all** PI event XML packs — **`standard_normal`**, **`standard_necroa`**, **`standard_simian`**, **`standard_vampire`**, **`standard_neurax`**, **`standard_tutorial`**, plus **`govactions_standard`** — in full. Deliverables feed **`data/events.json`**, **`data/world_environment.json`**, and **`data/world_responses.json`** after **§7.10** schema lock and **`EventEngine`** / **`AdversaryEngine`** stability (**§7.5**, **§7.1**). **EVT-POP-0** rules are **locked** and enforced on current catalogs; **EVT-POP-1** through **EVT-POP-6** and **EVT-POP-DIALOGUE** (full PI read-through, primary graph design, cross-file convergence, and dialogue pass) are **[DEFERRED — post-v1]** — v1 ships with authored subsets (**§7.7**, **§7.10**) rather than the full pipeline below.*

- [x] **EVT-POP-0** — **Before writing a single catalog row**, establish the **primary event set** for **all three** files (**`data/events.json`**, **`data/world_environment.json`**, **`data/world_responses.json`**). **Primary events** (**`is_primary: true`**) are the **only** events that may fire **purely** from **simulation state** (spread thresholds, **`controlled_pct`** levels, **`global_regulation`** crossings, **`country_seeded`**, branch-progress milestones, and other **direct sim** gates — document the allowed predicate set). **Every other event** — news ticker lines, **ARIA** dialogue reactions, world-environment beats, adversary escalations, etc. — **must** list **at least one** prerequisite in **`requires_events_fired`** pointing to a **prior** event (or agreed equivalent chain field — document). **Hard rule:** no event may fire from simulation state alone unless **`is_primary: true`**. **Simulation** triggers **primaries**; **primaries** unlock **everything** else. **Enforce** during **EVT-POP-2** through **EVT-POP-6** and **reject** in design review any event that bypasses this structure.
- [DEFERRED — post-v1] **EVT-POP-1** — Read all PI event XML files (**`standard_normal`**, **`standard_necroa`**, **`standard_simian`**, **`standard_vampire`**, **`standard_neurax`**, **`standard_tutorial`**) and **`govactions_standard`** in full; catalogue **every** event and action by **category**, **conditions**, **effects**, and **narrative moment**; map each to an **ARIA** target file and design **layer**; **[EVENTS-PENDING — complete after EVT-POP-0, before EVT-POP-2]**.
- [DEFERRED — post-v1] **EVT-POP-2** — Design **primary** events for all three files (**`is_primary: true`** graph roots) **per EVT-POP-0**; **[EVENTS-PENDING — complete after EVT-POP-0 and EVT-POP-1]**.
- [DEFERRED — post-v1] **EVT-POP-3** — Populate **`data/world_environment.json`** — discovery arc through global security emergency; **`fires_once`** chains linked by **`requires_events_fired`**; **difficulty** variants; **[EVENTS-PENDING — complete after EVT-POP-2]**.
- [DEFERRED — post-v1] **EVT-POP-4** — Populate **`data/world_responses.json`** — institutional response arc; **each** chain requires **at least one** **`world_environment`** prerequisite; escalation chains use **`condition_action_taken`**; **[EVENTS-PENDING — complete after EVT-POP-3]**.
- [DEFERRED — post-v1] **EVT-POP-5** — Populate **`data/events.json`** — ARIA narrative arc from initial spread through capability milestones through adaptation; **cross-file** dependencies that create a **feedback loop**; **[EVENTS-PENDING — complete after EVT-POP-3]**.
- [DEFERRED — post-v1] **EVT-POP-6** — Design **cross-file convergence** events — moments where **all three** stories intersect; **[EVENTS-PENDING — complete after EVT-POP-4 and EVT-POP-5]**.
- [DEFERRED — post-v1] **EVT-POP-DIALOGUE** — Write **`aria_dialogue`** lines for **all** popup-tier events during **EVT-POP-2** through **EVT-POP-6**; **every** **MAJOR** / **CRISIS** event must have a **non-null** **`aria_dialogue`**; **MINOR** ticker events may omit or leave **null**; **[DIALOGUE-PENDING — complete alongside event population]**.

---

## Phase 8 — Win / Lose Conditions & Endings

### 8.0 Prerequisites & integration

*Depends on **C5** (`GameState.capability.autonomy_active`), **`GameState.capability.economic_control_pct`**, **`GameState.capability.comms_control_pct`**, **`global_regulation`**, **`regulation_ceiling`**, **`upgrades_owned`** (**D17**), and GDD **threshold** values (replace **[BALANCE-TBD]**).*

### 8.1 `EndConditionEngine.gd` — checks & regulation defeat

- [x] **Formal Surrender check** — each tick while GameState.capability.autonomy_active: if get_global_influence() >= 100, trigger Formal Surrender end state (once); hand off to §8.2 win presentation.
- [x] **Regulation Shutdown** — **`EndConditionEngine`** owns **`game_over("regulation")`** exclusively (**GDD §8.3**): **each tick** (with **once-per-run** guard / latch — document), if **`global_regulation` ≥ 100** and **D17** is **not** in **`upgrades_owned`**, call **`game_over("regulation")`**; if **D17** **is** owned, **do not** lose at 100 — keep **`regulation_ceiling` = 115** (**§6.2**) and when **`global_regulation` ≥ 115**, call **`game_over("regulation")`**. **`RegulationEngine`** **never** calls **`game_over`** (or any end-game API) **directly** — it only maintains authoritative **`global_regulation`** and ceiling (**GDD §11.5**, **§6.3**).
- [x] **Handoff to defeat UI** — regulation lose triggers **§8.5** / **§9.9** flow (terminal sequence, defeat stats, Try Again).

### 8.2 Formal Surrender — win presentation (`EndConditionEngine` + WorldMap / HUD)

*Single orchestration path from **§8.1** trigger through **§8.3**–**§8.4**.*

- [x] **EndConditionEngine.gd — on Formal Surrender trigger** — pause simulation; fire win sequence beats in order: WorldMap — white pulse across all seeded countries simultaneously; HUD — display get_global_influence() as 100% for duration of beat; news ticker — enqueue ARIA — FORMAL SURRENDER ACCEPTED; ARIA status bar — [ENDINGS-TBD] final string; hold 2 seconds; then transition to §8.3 ending sequence, then §8.4 stats screen.

### 8.3 Ending sequence scene — victory (HAL)

- [x] **Scene** — dedicated ending sequence after **Formal Surrender** (before or handoff to stats per flow chart); narrative script **[ENDINGS-TBD]**; tone **cold and analytical**, **not** triumphant — **no** explosion, **no** villain monologue; visual/audio treatment matches terminal / machine-voice restraint per GDD.

### 8.4 Stats screen — post–Formal Surrender (win)

- [x] **Post-win stats** — after victory flow (**§8.2**–**§8.3**): show **run time**, **countries controlled** (definition: count where **`controlled_pct`** meets win/agreed threshold — document), **`global_regulation`** at win, **upgrades purchased** (count or list per GDD); **[SECTOR-PENDING — remove** any legacy **sector-controlled** stat **if still present]**; primary actions (Continue / main menu) per GDD.

### 8.5 Defeat — regulation shutdown presentation & stats

*Lose path for **`game_over("regulation")`**; copy source is **GDD §8.3** (not **WBS §8.3**, which is the HAL **win** sequence).*

- [x] **Terminal shutdown sequence** — after **`EndConditionEngine`** fires **`game_over("regulation")`**: play **terminal shutdown** beats and copy per **GDD §8.3** (e.g. RIA shutdown / authorization / systems offline / connection lost — final script may evolve with **[ENDINGS-TBD]**); scene implementation **§9.9**.
- [x] **Defeat stats screen** — following the shutdown sequence: **run stats** summary + primary **Try Again** (return to **CountrySelect** or main menu per flow chart); **[SECTOR-PENDING — remove** legacy **sector-controlled** stat **if still present]**.

### 8.6 `EndConditionEngine.gd` — score on run end & persistence

- [x] **Score formula** — on run end (win or lose per agreed hooks): **final score** = **base** (**10000**) × **`speed_multiplier`** × **`regulation_multiplier`** × **`difficulty_multiplier`** × **`ending_bonus`**; document each multiplier’s source and clamp/range in code; ensure **Formal Surrender** vs **regulation defeat** (and any other endings) apply the correct **`ending_bonus`**.
- [DEFERRED — post-v1] **Per-country per-difficulty records** — persist best (or latest — document) **final score** keyed by **`country_id`** × **difficulty**; **`SaveManager`** / profile schema must survive **load** and **Steam Cloud** (**§10.4**) as needed; surface read API for **Country Select** and **end screen** (**§8.7**).

### 8.7 End screen — circuit board rating & Country Select

- [x] **Circuit board rating** — map **final score** to **1–3** circuit boards using **GDD §12.2** threshold table; show on **post-run** end/stats flow (win and/or defeat — document which screens).
- [DEFERRED — post-v1] **Country Select — permanent display** — **Country Select** reads persisted per-country per-difficulty records and shows **circuit board completion** (align with **§9.21** UI spec); refresh when returning from a run that updates ratings.

---

## Phase 9 — UI / HUD Systems

### 9.0 Prerequisites & integration

*Depends on Phase 1 (`GameState.cp`, `cp_per_sec` or equivalent) and Phase 3 **`cp_changed`** on EventBus. Tooltip needs the same numbers ResourceEngine uses for Stream A + Stream B.*

- [x] **HUD shell** — top-level HUD canvas/layer with **top-left** anchor for CP block; theme/fonts consistent with project.
- [x] **Income breakdown API** — expose a query or cached snapshot the UI can read: **base** passive line (Stream A / `stream_a_rate` or derived), **per active country** Stream B line (`controlled_pct × country_cp_multiplier` or current formula), and **total /sec** matching HUD rate (avoid drift between HUD and simulation). *`stream_b_rate` per-country tooltip implemented in `RunHudCPBlock.gd`.*
- [x] **Starting country selection** — `CountrySelect` (or flow) writes chosen **`country_id`** into `GameState` (or run config) **before** infiltration / HUD run; persists for save/new run rules per GDD.
- [x] **Detection HUD bindings** — **`disinformation_action_ready`** and **`incoming_adversary_action`** on **`GameState.detection`** — fields confirmed present; HUD wiring deferred to **§9.4**.
- [x] **Capability & branch HUD** — **intelligence** and **compute** on **GameState** — fields confirmed present; §9.5 display scope unchanged (no economic_control_pct, comms_control_pct, probe flags, or cooldown fields — all removed from v1).
- [x] **Regulation aggregate rate** — authoritative **net `global_regulation` change per second** (signed) for **§9.7** label; same source as sim (**RegulationEngine** or `GameState` mirror — document).

### 9.1 HUD — CP display

- [x] **Running total** — show current `cp` (formatted per GDD).
- [x] **/sec rate** — show combined passive CP/sec next to or under total (source: `GameState.cp_per_sec` or authoritative engine value — same as §9.0).
- [x] **CP total refresh cadence** — update the **CP total** label on a **~0.1s** timer or throttled tick (smooth readout without fighting every `cp_changed` if emission rate is high — document chosen approach).
- [x] **Real-time updates** — subscribe to **`cp_changed`** on EventBus (or equivalent); ensure displayed total converges to authoritative `cp` (same as §9.0).
- [x] **Layout** — **CP panel** **top-left** with **16px** outer margin; panel width **~220px**; safe margins vs notch/ultrawide if applicable.

### 9.2 HUD — /sec income tooltip

- [x] **Hover target** — **`[?]`** control (or equivalent affordance) on the **CP panel**; tooltip shows **income breakdown** per **active** country; sensible delay/show-hide behaviour.
- [x] **Content — base line** — first row: **base income** (Stream A / flat passive as implemented).
- [x] **Content — per-country** — list **each active country** with its current Stream B contribution; hide zero rows or show all per GDD.
- [x] **Content — total** — final row: **total /sec** aligned with HUD rate display.
- [x] **Live refresh** — while tooltip is open, re-query breakdown (or listen to ticks / `cp_changed` / country updates) so lines **update live** without closing the tooltip.

### 9.3 Country select & run bootstrap

#### `CountrySelect` scene

- [x] **14-country map** — interactive map matching game `country_id`s; **click** a country to select **starting** country.
- [x] **Preview card** — on selection, show: **country name**, **detection_sensitivity** / **infrastructure_quality** (DS / IQ labels) **[COUNTRY-DESIGN-PENDING]** until final copy, **difficulty** rating, **flavour** description, **starting bonus** note (per GDD).

#### `GameState.gd` — run start

- [x] **Starting country spread_pct = 1.0 on run start** — `_reset_cp_for_new_run()` calls **`transfer_spread`** with source tag **`run_start_seed`** for the starting country.
- [x] **Apply starting country** — **`controlled_pct`** = **0.0** by design — capability upgrades only; **`is_seeded`** = **true** via seeding block.
- [x] **Reset all others** — done by **`infiltration_map`** rebuild in **`_reset_cp_for_new_run`**.
- [x] **Single write path** — not applicable at bootstrap; **`controlled_pct`** starts at **0.0**, no **`transfer_controlled`** call needed.

### 9.4 HUD — detection upgrades (D15, D17)

- [x] **D15 — BAIT** — **BAIT** control **visible** and **enabled** only when **`GameState.detection.disinformation_action_ready == true`**; click wires to **D15** misdirect flow (target selection per GDD).
- [x] **D17 — incoming adversary** — warning/readout element shows **`GameState.detection.incoming_adversary_action`** preview; updates when **`GameState.detection`** field changes; empty/hidden state when no forecast.

### 9.5 HUD — capability & Economic / Communications actions

- [x] **C1 / C2 resources** — show **Intelligence** (stock + /sec) when **C1** owned; show **Compute** when **C2** owned; live updates via **`intelligence_changed`** / **`compute_changed`**.
- [x] **E3 / CB3 probes** — **pause** button for probe loop; **status** indicator (active / paused, last roll outcome if per GDD).
- [x] **E5 — Market disruption** — **country target** selector each turn when roll applies.
- [x] **E7 — Currency crisis** — action button + **`GameState.capability.currency_crisis_cooldown`** countdown / disabled state.
- [x] **CB5 — Satellite blackout** — **region** selector + **`GameState.capability.satellite_blackout_cooldown`** display.
- [x] **CB6 — Telecoms seizure** — **country** selector + cooldown if GDD requires pacing.
- [x] **CB7 — Broadcast injection** — **country** selector + **SILENCE** / **INJECT** choice; **INJECT** confirms **`EVT_EMERGENCY_SYSTEM_COMPROMISE`**.

### 9.6 Map — C4 infrastructure & high-value layer

- [x] **C4 unlock** — when **C4** owned, show **infrastructure nodes** and **high-value targets** as distinct from country polygons (layout / glyphs **[DESIGN-TBD]**); click-through and labels per GDD.

### 9.7 HUD — regulation bar (counter display)

- [x] **Layout** — regulation block **top-right**, width **~260px** (mirror **§9.1** safe margins / notch handling); **CP** remains **top-left**; no overlap with map chrome (document z-order).
- [x] **Bar readout** — bind to authoritative regulation value and **`regulation_ceiling`** from `GameState` / **RegulationEngine**; fill maps **0–100%** span with **100–115%** as extended segment only when ceiling is **115** (**D17**).
- [x] **Fill colour transition** — bar fill uses **green → amber → red** gradient / segment colours tied to **GDD §4.1** zone thresholds (single source of truth for % bands; if §4.1 differs from legacy **0–40 / 40–70 / 70–100**, follow §4.1 and update cross-refs in **Phase 6** tasks).
- [x] **Aggregate rate label** — below the bar, show current **net** regulation change **+X%/sec** or **−X%/sec** (signed, formatted per GDD; source: **§9.0** regulation aggregate rate API).
- [x] **Threshold ghost lines** — draw subtle **vertical markers** on the bar track at **20%**, **40%**, **60%**, **80%**, **100%** (align with **Phase 6** **`regulation_threshold_crossed`** ladder — **§6.5**).
- [x] **Spike flash** — on **single-tick** increase **≥ 5%**: **0.2s** **white** flash, then **tween** back to the active zone colour.
- [x] **Red-zone pulse (bar)** — in the **high** regulation band per **§4.1** / bar styling: **1.5s** **ease-in-out** **sine** loop on the bar treatment (continuous while in band — document exact % range vs **§4.1**).
- [x] **HUD border stress (≥ 80%)** — while **`global_regulation ≥ 80%`**, **red pulsing glow** on the **entire HUD** root border (**full-screen** chrome); **~1 second** pulse cycle; **off** below **80%**.
- [x] **Critical readout (≥ 100%)** — while regulation is in **100–115%** (extended band): **large red** **“CRITICAL”** (or GDD-final copy) **behind** the bar, **flashing** / pulsing for legibility; align wording with **§8.1** lose threshold messaging.

### 9.8 Event popup & news ticker (GDD §5.9)

*Single presentation path for catalog events and selected adversary moments; aligns with **Phase 7 §7.5** (`aria_dialogue`, tiers, pause-on-modal).*

#### `GameState.gd` — ticker queue & `current_tick`

- [x] **`ticker_queue`** — **Array** of **ticker item** dictionaries (schema: template text, priority, source turn, substitution keys — document); authoritative queue for **`HUD.gd`** consumption; **not** duplicated ad hoc on HUD.
- [ ] **`current_tick`** — **int**, increments **once per Phase 8** tick (or agreed sim tick boundary — document); used for staleness and ordering; **do not** persist in **save/load** (reset or derive on load per run rules).

#### `HUD.gd` — news ticker

- [x] **Chrome & typography** — strip **28px** tall, **full width** along the **top** edge; **80%** opacity **black** background; **1px** bottom border in **accent** colour; body text **monospace 12px** (project font or fallback — document).
- [x] **Motion & tape layout** — **right-to-left** **continuous** marquee scroll; concatenate queued segments with **◆** dividers **between** items on the tape; **do not** preempt or interrupt an in-flight dequeue / tape update for **higher-priority** arrivals without a documented rule (prefer append or post-scroll inject — document).
- [x] **Queue integration** — read **`GameState.ticker_queue`**; **batch ingest** from **EventEngine**, **AdversaryEngine**, and **milestone** checks at the **Phase 8** signal dispatch (single agreed ordering step — document); **`SetNextNews`** (or equivalent) applies **staleness**: discard if **`current_tick - item.turn >`** **3** when **`priority <= 1`**, else discard if **`> 10`**.
- [x] **Substitution at display time** — resolve placeholders when rendering, **not** when enqueueing: **`{country}`** → **`countries.json`** display name; **`{action}`** → **`action_name`**; **`{regulation}`** → integer **%**; **`{controlled}`** → integer **%**; store **unresolved** templates in queue items.
- [ ] **Priority routing** — **EventEngine**: **MINOR** → priority **1**, **MAJOR** → **2**, **CRISIS** → **3**; **AdversaryEngine**: **ESCALATION** category → **2**; **ISOLATION** / **COLLAPSE** category → **3**; **system milestones** → **2–3** per design (document mapping).
- [ ] **Popup / ticker coordination** — **MAJOR** and **CRISIS** **ticker** lines are **queued and held** until the matching **event popup** is **dismissed**; after dismiss, show those ticker items when the **player returns to the map** (same session rules as **§7.5** pause — document handoff).

#### `EventBus.gd` — event presentation signals

- [x] **`event_activated(event_id, tier, popup_data)`** — declare and document; **`tier`** ∈ **MINOR** / **MAJOR** / **CRISIS** (typed enum or agreed string constants); **`popup_data`** carries **`popup_headline`**, **`popup_body`**, optional nullable **`aria_dialogue`**, **`ticker_text`** (and any further keys **`EventEngine`** / JSON agree on). If migrating from **`event_activated(event_id, event_data: Dictionary)`** only, fold **`tier`** and copy fields into the new contract and update **all** listeners (**HUD** ticker, **`EventPopupManager`**, panels).
- [x] **`event_popup_dismissed(event_id)`** — declare; **`EventPopup`** (dismiss button) emits on close so sim resume / stacking logic can run; matches **§7.5** pause-resume contract.

#### `EventPopup.tscn` / `EventPopup.gd` — single popup card (with manager)

- [x] **Subscribe to `event_activated`** — popup system (**`EventPopup.tscn`** instanced by **`EventPopupManager`** or equivalent — document) connects to **`EventBus.event_activated`**; reads **`tier`** from the signal (or authoritative field inside **`popup_data`** — pick one source of truth).
- [x] **MINOR** — **no** modal; **skip** popup; push **`ticker_text`** to **news ticker** only (HUD queue per GDD **§5.9**).
- [x] **MAJOR** — show **`popup_headline`**, **`popup_body`**, and **`aria_dialogue`** in a **dialogue sub-panel** only when **`aria_dialogue`** is non-null; otherwise **event copy only** with **no** dialogue box; **one** dismiss button; **pause** simulation while visible; on dismiss emit **`event_popup_dismissed(event_id)`**, then **resume** simulation.
- [x] **CRISIS** — same behaviour as **MAJOR**, plus **HUD flash** (full-screen or chrome pulse per **§5.9**) and a **crisis ticker** entry (distinct from standard MINOR/MAJOR ticker line — document styling/queue).

#### `EventPopup` / manager — adversary action routing

- [ ] **Ticker-first adversary** — **most** adversary actions: **ticker only** (no modal), using the same **`event_activated`** path with **`tier`** = **MINOR** or ticker-only payload as documented.
- [ ] **Severe adversary actions** — actions such as **isolation** and **IC collapse** (and any other ids flagged in **`world_responses.json`** / GDD): **MAJOR**-style modal (headline, body, dismiss, pause, **`event_popup_dismissed`**), not ticker-only.

#### Legacy UI cleanup

- [ ] **Delete or confirm already deleted** — **`NarrativeEvent.gd`**, **`narrative_event.tscn`**, **`c6_event.tscn`** (if ever present); any **legacy multi-popup** components superseded by **`EventPopup`** + manager; **upgrade purchase cutscene** scenes; **stage transition** popup scenes; repo grep + export presets confirm **no** remaining references; note outcome in **devlog** if anything is intentionally retained.

### 9.9 Ending screen — regulation shutdown (defeat)

- [x] **Trigger** — on **`game_over("regulation")`** from **`EndConditionEngine`** (**§8.1**); transition from run scene to defeat flow once (spec **§8.5**).
- [x] **Terminal shutdown sequence** — implement presentation per **GDD §8.3** and **§8.5** (typing / CRT optional — match project tone); **do not** conflate with **WBS §8.3** (victory HAL sequence).
- [x] **Defeat stats + Try Again** — **run stats** per **§8.5** / GDD; primary **Try Again**; **[SECTOR-PENDING — remove** legacy **sector-controlled** stat **if still present]**.

### 9.10 HUD — ARIA status bar

- [x] **Placement & size** — **36px** tall, **full width** directly **below** the **map** (above bottom HUD row if stacked — document z-order).
- [x] **Content** — **ARIA** logo / mark **left**; rotating **status** message (GDD **§9** status bar + **§5.8** / **§6** stub sources — document final copy pipeline); **right** side: **`GLOBAL INFLUENCE: X%`** from **`GameState.get_global_influence()`** (computed GI — single source of truth).
- [x] **Rotation** — cycle status line **every 30 seconds** (timer independent of sim pause rules — document).
- [x] **Legibility** — contrast, font size, and truncation rules so bar is **always readable** at target resolutions.

### 9.11 HUD — upgrade panel affordance

- [x] **Button** — **bottom-left** **`[ UPGRADES ]`** (or styled equivalent); opens **Upgrade Panel** scene (**§9.14**).
- [x] **Affordability badge** — show count of upgrades **currently affordable** (CP ≥ cost, prerequisites met — same rules as purchase path); refresh on **`cp_changed`**, purchase, refund, or tree unlock.

### 9.12 HUD — speed controls

- [x] **Placement** — **bottom-right** cluster: **pause**, **normal**, **fast** (three buttons; labels/icons per project theme).
- [x] **Shortcuts** — **Space** → pause / unpause (or cycle — document); **1** → normal speed; **2** → fast speed; avoid conflicts with text-input focus (document when shortcuts are armed).

### 9.13 HUD — country status strip

- [ ] **Placement** — **bottom-centre** strip (layout vs **§9.11** / **§9.12** — no overlap; document anchor).
- [ ] **Top five** — show **five** countries with highest **`controlled_pct`**; **abbreviated** names + **small** horizontal **progress** bars proportional to **controlled_pct** (or 0–100% bar — document).
- [ ] **Country Detail Panel** — **click** a strip entry opens **Country Detail Panel** for that **`country_id`** (**§9.15**; GDD **§9.4** slide-in **Panel B**).

### 9.14 `UpgradePanel` scene (slide-in)

*Cross-ref **Phase 5** **`UpgradeEngine`** costing (**`drift_multiplier`**, **`get_evolve_cost`**) and **§5.3** refund confirmation wiring.*

- [x] **Motion & chrome** — slides in from **left** over **150ms** **ease-out**; **max width** **420px**; overlays **map** without resizing it (GDD **§9.4**).
- [x] **Tabs** — three tabs: **SPREAD**, **DETECTION**, **CAPABILITY**; switch tree content without losing panel open state (document default tab on open).
- [x] **Detection Pressure Multiplier** — readout at **panel top** on **all** tabs (authoritative **`drift_multiplier`** or agreed label from **`UpgradeEngine`** / `GameState` — same value as evolve costing).
- [x] **Per-upgrade node** — **name**; **cost** = **`get_evolve_cost(upgrade_id)`** (multiplier applied — not raw **`base_cost`** alone); **status** ∈ **PURCHASE** / **OWNED** / **LOCKED** (derive LOCKED from prerequisites / tree gates per **§5.1**); **REFUND** control on **OWNED** nodes only (cascade disable: button disabled when UpgradeEngine._refund_blocked_by_dependent returns true; confirmation dialog: UI-local, no EventBus; on accept call refund_upgrade(upgrade_id); on cancel no engine call); **one** **ARIA** description line per node (e.g. **`flavour_line`** or GDD copy source — document).
- [x] **Dismiss** — **`[×]`** closes panel; **click** on **visible map** area (not obscured by panel) **dismisses** panel (slide out — same duration/easing or document).

### 9.15 `CountryDetailPanel` scene (slide-in)

*Opens from **map country pick**, **§9.13** strip, or equivalent; single instance or stack policy — document.*

- [x] **Open trigger** — **country click** on **WorldMap** (and **§9.13** entries) sets focused **`country_id`** and opens panel.
- [x] **Motion & chrome** — slides in from **left** over **150ms** **ease-out**; **max width** **420px**; map does not resize (GDD **§9.4**).
- [x] **Header** — **display name** for **`country_id`** (`countries.json` / `DataManager`).
- [x] **Country axes** — **DS**, **IQ**, **IC** (base or live **IC** as specified — **[COUNTRY-DESIGN-PENDING]** numerics until data locks).
- [x] **NC connectivity band** — label **High** / **Medium** / **Low** derived from **`get_country_nc(country_id)`** (document thresholds vs raw **NC**).
- [x] **Controlled%** — bar (or gauge) bound to **`controlled_pct`**.
- [x] **Local regulation** — per-country regulation readout if distinct from global (single field name per **RegulationEngine** / GDD — document).
- [x] **`ic_current`** — show live institutional coherence for that country (**AdversaryEngine** / `GameState` contract — **Phase 7**).
- [x] **Connections list** — each neighbor: **destination** id/name, **frequency**, **`is_seeded`** (or equivalent seeding flag) for that link’s endpoints as required by design.
- [x] **Adversary** — **actions taken** count for this country (from **`GameState.adversary_runtime.adversary_actions_taken`** or agreed API).
- [x] **IC collapse** — show **collapsed** / **disabled adversary** / relevant flags per **`world_responses`** + **§7.1** (document exact boolean(s)).
- [x] **Self-isolation** — show whether **`country_id`** ∈ **`GameState.coupling.self_isolated_countries`** (or equivalent).
- [x] **Active effects** — list timed / lingering effects affecting this country (**regulation modifiers**, **blackout regions**, **seizure**, etc.) with **remaining turns** or **timers** (schema per sim — document data source).
- [x] **Dismiss** — **`[×]`** closes; **click** on **visible map** dismisses panel.

### 9.16 Tutorial — contextual tooltips (**GDD §12.4**)

- [ ] **Trigger list** — implement **12** contextual tooltips per **GDD §12.4** trigger list; each fires **once per save profile** until reset.
- [ ] **Card chrome** — **280px** wide card: **ARIA** logo, **accent** border, **arrow** pointing to anchor element; dismiss via **8-second** auto-dismiss **or** **`[Got it]`** click.
- [ ] **Settings — Reset Tutorial Tips** — **Settings** sub-panel (**§9.19**) includes **Reset Tutorial Tips**; clears “shown once” flags so all **12** can fire again on next triggers.

### 9.17 `WorldDataPanel` — **[ WORLD ]** slide-in

- [ ] **Button** — **`[ WORLD ]`** **bottom-right**, beside **§9.12** speed controls; opens panel; **mutual exclusion** with **Upgrade Panel** (**§9.14**) — opening one **closes** the other (or blocks open — document).
- [ ] **Motion & size** — **460px** wide (max); slides in from **right**; map does not resize; dismiss via **`[×]`** and/or **visible map** click per **§9.14** pattern.
- [ ] **Tab 1 — OVERVIEW** — **GI** bar (**`get_global_influence()`**); **Regulation** bar + **aggregate rate**; **CP income** breakdown per **active** country; **most / least infiltrated** top **3**; **active status effects** summary (source: `GameState` / engines — document).
- [ ] **Tab 2 — DATA** — **14-country** sortable table; columns per **GDD §12.5**; **click row** opens **Country Detail Panel** (**§9.15**) for that **`country_id`**.

### 9.18 Pause menu

- [x] **Open** — **Escape** and/or **`[ ‖ ]`** HUD control; **full simulation pause** (`game_speed` / tick gate — document); **semi-transparent** overlay over map.
- [x] **Actions** — **Resume**, **Save**, **Load**, **Settings**, **Quit** (labels/routing per main-menu flow).
- [x] **Run context** — show **run time** and **current score** (live formula or preview of end score — document).
- [x] **Save / Load UI** — **3** manual slots + **quicksave**; occupied slots show **country**, **difficulty**, **run time**, **timestamp**; **overwrite** confirmation dialog when saving to occupied slot.

### 9.19 Settings sub-panel

- [x] **Audio** — **music** and **SFX** volume sliders (0–100% or linear — document); apply via audio buses.
- [x] **Video** — **fullscreen** toggle; **resolution** dropdown; **VSync** toggle.
- [x] **Gameplay** — **default game speed** dropdown (applies to new runs or session default — document); **show detection pressure multiplier** toggle (readout visibility); **Reset Tutorial Tips** (**§9.16**).
- [x] **Chrome** — **Apply** and **Back** (or **OK** / **Cancel** — document); **Apply** commits pending changes without leaving pause flow if nested.

### 9.20 HUD — difficulty badge

- [ ] **Placement** — persistent small badge **top-left** HUD for the **entire run** (stack layout vs **§9.1** CP panel — document); shows **`[CASUAL]`** / **`[NORMAL]`** / **`[HARD]`** per selected difficulty.

### 9.21 Country select — circuit board completion

- [ ] **Per-country per-difficulty** — for each **country** row/card and each **difficulty** tier: **3** **outline** icons; **filled** = **circuit board** threshold achieved for that slot (**GDD §12.2** table + **§8.6** persistence); empty outline = not yet achieved.
- [ ] **Data source** — read persisted scores/ratings from **§8.6**; refresh when returning from a finished run.

---

## Phase 10 — Save / Load System

*Depends on **`GameState.serialise()` / `deserialise()`** (or equivalent) covering all persisted run fields (**Phase 1**); exclude explicitly non-persisted values (e.g. **`current_tick`**, computed **GI**).*

### 10.1 `SaveManager.gd` — slot files & `save_game`

- [x] **Slot map** — **slots 1–3** = **manual** saves; **slot 0** = **quicksave**; **slot 4** = **autosave**; document UI labels vs integer **`slot`** argument.
- [x] **`save_game(slot)`** — **`serialise()`** `GameState` to a **Dictionary** → **JSON** text; embed **`version`** string (build / schema id) and **`timestamp`** (ISO or Unix — document); ensure **`user://saves/`** exists; write **`user://saves/slot_N.sav`** where **`N`** matches **`slot`** (**0–4**).
- [x] **Atomic write** — write to a temp file then rename, or equivalent, to avoid truncated saves on crash (document approach).

### 10.2 `SaveManager.gd` — `load_game` & migration

- [x] **`load_game(slot)`** — read **`user://saves/slot_N.sav`**; parse JSON; read **`save_data["version"]`** (or agreed root key).
- [x] **Version gate** — if **`version`** ≠ current game **SAVE_VERSION**, run **`migrate_save_data(dict, from_version) -> dict`** (chain per hop — document); **then** **`deserialise()`** into **`GameState`** (reset run scene / engines as needed — document).
- [x] **Corrupt / missing** — fail with clear error / UI toast; do not partially apply state.

### 10.3 `SaveManager.gd` — autosave cadence

- [x] **Timer** — while a **run is active** (in-map sim, not main-menu — document), **`Timer`** or **`accumulator`** triggers **`save_game(4)`** every **60** seconds; pause timer when sim paused if saves while paused are undesirable — document product rule.

### 10.4 Steam Cloud (dashboard + GodotSteam)

- [~] **Steamworks** — enable **Steam Cloud** in the partner dashboard; set remote path(s) to align with **`user://saves/`** layout so **`slot_*.sav`** files sync; per-file quota within Steam limits.
- [~] **Client** — with **GodotSteam** (**Phase 0 §0.2**) configured, **no separate sync code** in **`SaveManager`** unless QA proves otherwise — document verification step after first Cloud-enabled build.

---

## Phase 11 — Audio

### 11.1 `AudioManager.gd` — autoload

- [ ] **Create autoload** — `scripts/autoloads/AudioManager.gd`; `play_music(key: String)` starts looping music by key; `stop_music()` stops current music; `play_sfx(key: String)` plays a one-shot SFX by key; all keys map to file paths in `res://assets/audio/`; volume routed through `Music` and `SFX` buses (§0.3).
- [ ] **Volume control** — `set_music_volume(linear: float)` and `set_sfx_volume(linear: float)` adjust bus volume; called by Settings sub-panel (§9.19).

### 11.2 Music assets

- [x] **Main menu theme** — `assets/audio/music/main_menu_theme.ogg`; looping; registered in `AudioManager` under key `"main_menu"`; plays on main menu scene load, stops on exit.
- [ ] **In-game music** — `[AUDIO-PENDING — source or commission looping in-game track; register under key "gameplay"]`.

### 11.3 SFX assets

- [x] **Main menu nav focus SFX** — path from `data/main_menu.json` `audio.nav_focus_sfx`; `NavFocusSfxPlayer` on SFX bus in `main_menu.tscn`; plays on keyboard/mouse nav index change.
- [ ] **Burst node appear SFX** — load and play per-type appear file (`burst_appear_control.wav` / `burst_appear_spread.wav` / `burst_appear_threat.wav`) on node `_ready()` in `BurstNodeManager` (§3.3).
- [ ] **Regulation spike** — `assets/audio/sfx/regulation_spike.wav`; plays on Source 2 / Source 3 spike application; `[AUDIO-PENDING — source file]`.
- [ ] **Event major** — `assets/audio/sfx/event_major.wav`; plays when MAJOR tier event popup opens; `[AUDIO-PENDING]`.
- [ ] **Event crisis** — `assets/audio/sfx/event_crisis.wav`; plays when CRISIS tier popup opens; `[AUDIO-PENDING]`.
- [ ] **Seed spread** — `assets/audio/sfx/seed_spread.wav`; plays on successful route timer seeding (`country_seeded_changed`); `[AUDIO-PENDING]`.

---

## Phase 12 — Art & Visual Assets

### 12.1 Map art — world silhouettes & palette

- [ ] **14 country silhouettes** — produce **symbolic** land-mass shapes (stylized polygons); **not** trace-from-real-maps / licensed cartography; readable at game scale.
- [ ] **Terminal palette** — **dark terminal** look: **cold blue–green** (cyan/teal family) on **near-black** background; consistent stroke/fill rules for all 14.
- [ ] **Export / pipeline** — source files + engine-ready assets (SVG/PNG or Godot-friendly format per project); naming matches country IDs used in code/data.

### 12.2 Map art — cardinal layout

*Compose the 14 shapes into a single strategic map read; relative positions are symbolic, not geographic accuracy.*

- [ ] **West cluster** — group anchored **left**.
- [ ] **Europe** — **centre-left**.
- [ ] **Northern Bloc** — **upper-centre**.
- [ ] **Far East** — **right**.
- [ ] **Island States** — **offshore lower-right** (separated from main landmasses enough to read as archipelago).
- [ ] **Austral** — silhouette + placement for **Austral** (per GDD): southern / rim position that does not crowd **Island States**; e.g. **lower-centre** or **lower-left** of frame — **lock final position in GDD** next to the other clusters.
- [ ] **Centroids vs art** — exported layout / metadata keeps **country centroids** consistent with burst-node targeting (Phase 3) once positions are final.

### 12.3 Typography

- [ ] **Font import** — add **Inter** (sans-serif) and **JetBrains Mono** *or* **Share Tech Mono** (monospace) to the Godot project (**`.ttf` / `.otf`** in `res://`, **DynamicFont** / **FontVariation** or **Godot 4** `FontFile` — document pipeline); confirm **licence** / attribution if required.
- [ ] **Apply per UI role** — wire **theme** defaults and/or per-control overrides using **GDD §9.9** size table once **monospace family** choice is locked **[DESIGN-TBD]**; keep **HUD**, **panels**, and **ticker** (Phase 9) on the agreed pairing (sans vs mono per element).

---

## Phase 13 — Juice, Polish & VFX

*Depends on all simulation and UI phases being functionally complete. This phase adds feel, not function. Do not start until a complete playable build exists.*

### 13.1 Map polish

- [ ] **Country pulse animations** — tune ease curves, timing, and opacity ranges for all eight map states (§2.3) against the running simulation; ensure pulses do not feel distracting at fast game speed.
- [ ] **Route pulse dot** — tune travel duration, size, and fade curve for the backbone dot animation (§2.1); verify legibility at all zoom levels.
- [ ] **IC collapse visual** — country goes dark on `adversary_country_collapsed`; design and implement greyed-out or de-energised visual treatment `[DESIGN-TBD]`.

### 13.2 HUD polish

- [ ] **CP counter** — confirm smooth 0.1s update cadence feels responsive; add subtle number-roll animation if warranted `[DESIGN-TBD]`.
- [ ] **Regulation bar spike flash** — verify 0.2s white flash (§9.7) reads clearly without being jarring; tune with playtest feedback.
- [ ] **Event popup entrance** — add slide-in or fade animation to popup card (§9.8); duration and easing `[DESIGN-TBD]`.

### 13.3 General

- [ ] **Screen transitions** — fade-to-black or equivalent between main menu → country select → gameplay → end screen; duration `[DESIGN-TBD]`.
- [ ] **`[DESIGN-TBD]` audit** — scan all `[DESIGN-TBD]` flags in GDD and WBS; resolve or explicitly defer each to post-v1 before content lock.

---

## Phase 14 — Balancing & Playtesting

### 14.0 Country design pass (CMD-9)

*Blocker for all `[COUNTRY-DESIGN-PENDING]` flags. Do not set DS/IQ/IC/frequency values before this pass. Do not start until Phase 4 (InfiltrationEngine) is implemented and testable so values can be validated against actual spread behaviour.*

- [~] **CMD-9 — DS/IQ/IC value assignment** — **CMD-9 balance pass (partial):** v0.93.1 — capability-tree `change_to_control_rate` tier values ×5 in GDD §3 / `upgrades.json`; spread-tree `change_to_spread_rate` and detection-tree numerics still pending — do not mark this row `[x]` until those and the country pass below are done. **Country track (still open):** using GDP level and political system as offline design tools per GDD §2.9 methodology, assign `detection_sensitivity`, `infrastructure_quality`, and `institutional_coherence_base` for all 14 countries in `countries.json`; document reasoning per country; update GDD with final values; unlock all `[COUNTRY-DESIGN-PENDING]` flags.
- [ ] **CMD-9b — connection frequency assignment** — assign `frequency` values for all connections in `countries.json` replacing placeholder `0.5`; values reflect real-world internet traffic volume per GDD §2.3 methodology; validate against spread behaviour in running build.
- [ ] **CMD-9c — difficulty value tuning** — apply small DS multipliers per difficulty to `countries.json` `difficulty` field per GDD §4.3; validate adversary action eligibility against target feel on each difficulty tier.
- [ ] **CMD-10 — balance validation** — confirm DS/IQ/IC axis values produce intended strategic tension matrix from GDD §2.9 (high IQ + high DS + high IC countries feel hardest; low across all three feel easiest; starting country selection feels meaningful).

### 14.1 Difficulty & pacing validation

- [ ] **Difficulty balance pass** — validate **×1.0 / ×1.4 / ×1.8** **regulation growth** multipliers, **×1.0 / ×1.35 / ×1.7** **event frequency**, **×1.0 / ×1.25 / ×1.5** **adversary frequency** against target **8–12 minute** run length on **Normal**; document findings and parameter tweaks in **devlog** or GDD balance appendix.

### 14.2 Score formula & circuit board thresholds

- [ ] **Score spread** — validate **speed** / **regulation** / **difficulty** multiplier ranges produce a **meaningful score spread** across runs; adjust curves with **§8.6** implementation.
- [ ] **GDD §12.2 table** — lock **circuit board** tier thresholds in **GDD §12.2** (and code constants) so **1–3** boards map cleanly to intended player skill bands.

---

## Phase 15 — Build, QA & Release

### 15.1 Steam Achievements (GodotSteam)

- [ ] **Implement all 34 achievements** — register in **Steamworks** partner dashboard; unlock via **GodotSteam** APIs (**Phase 0 §0.2**).
- [ ] **Wire unlock conditions** — connect each achievement to **relevant engine signals** (`EventBus`, **`EndConditionEngine`**, milestone ticks, etc. — document mapping table **achievement id → condition**); verify in **Steam** test app + offline stub behaviour.
