# ARIA — Work Breakdown Structure (WBS)
### Project: ARIA (Adaptive Reasoning & Infiltration Agent)
### Version: 1.0
### Engine: Godot 4
### Last Updated: 2026-03-28 (GDD §9 NEWS TICKER SYSTEM + §11.4 ticker fields; WBS **News Ticker System** TICK-A–G; GDD §1.2 burst node redesign + WBS BNM-1–9; GDD v1.30 dialogue/Event Popup; DLG/SYN tasks below)

> **How to use this document:**
> Tasks are organised by phase and system. Each task is atomic — one person, one session.
> Mark status as `[ ]` (todo), `[~]` (in progress), `[x]` (done).
> Reference the GDD section number in brackets where relevant.

---

## TABLE OF CONTENTS

1. [Phase 0 — Project Setup & Infrastructure](#phase-0--project-setup--infrastructure)
2. [Phase 1 — Core Data & Architecture](#phase-1--core-data--architecture)
3. [Phase 2 — World Map & Visual Foundation](#phase-2--world-map--visual-foundation)
4. [Phase 3 — Resource System (Compute Points)](#phase-3--resource-system-compute-points)
5. [Phase 4 — Infiltration System (Two-Bucket Model)](#phase-4--infiltration-system-two-bucket-model)
6. [Phase 5 — Upgrade Trees & Spread Tree](#phase-5--upgrade-trees--spread-tree)
7. [Phase 6 — Regulation Counter](#phase-6--regulation-counter)
8. [Phase 7 — Random Events System](#phase-7--random-events-system)
9. [Phase 8 — Win / Lose Conditions & Endings](#phase-8--win--lose-conditions--endings)
10. [Phase 9 — UI / HUD Systems](#phase-9--ui--hud-systems)
11. [Phase 10 — Save / Load System](#phase-10--save--load-system)
12. [Phase 11 — Audio](#phase-11--audio)
13. [Phase 12 — Art & Visual Assets](#phase-12--art--visual-assets)
14. [Phase 13 — Juice, Polish & VFX](#phase-13--juice-polish--vfx)
15. [Phase 14 — Balancing & Playtesting](#phase-14--balancing--playtesting)
16. [Phase 15 — Build, QA & Release](#phase-15--build-qa--release)
17. [Dialogue and Popup System + Synergy removal (GDD v1.30)](#dialogue-and-popup-system--synergy-removal-gdd-v130)

---

## Dialogue and Popup System + Synergy removal (GDD v1.30)

### Dialogue and Popup System

- [x] DLG-1  GDD and all event JSON files — remove `aria_comments` arrays (5-element tone-stage indexed). Replace with single `aria_dialogue` field (String or null) on every event object. Update `events.json` schema block to reflect new field. Update `world_environment.json` schema (when created in EVT-POP-3).

  **DLG-1 must be completed before EVT-POP-3 and EVT-POP-4 (event population). Event authors need to know the correct field name (`aria_dialogue` not `aria_comments`) before writing event content.**

- [x] DLG-2  ToneEngine.gd — delete entirely.
      Remove from project autoloads.
      Remove Phase 7 call from WorldMap._process.
      Delete ToneEngine.gd from the filesystem.
      Do not create InfluenceEngine.gd —
      global_influence is a computed property
      on GameState (get_global_influence()),
      not an engine output.
      Add get_global_influence() -> float to
      GameState.gd:
        var seeded := COUNTRY_IDS.filter(
          func(id): return get_country_seeded(id))
        if seeded.is_empty(): return 0.0
        var total := 0.0
        for id in seeded:
          total += get_controlled_pct(id)
        return total / seeded.size()
      Remove global_influence stored var and
      global_influence_changed signal from GameState.
      Remove global_influence from GameState.serialise()
      and deserialise().
      Test: World Data Panel global influence bar
      updates correctly as controlled_pct changes.
      No Phase 7 call in WorldMap._process.
      Project loads without errors.

      **Supersedes TICK-2. TICK-2 is resolved by this task.**

- [x] DLG-3  Delete `NarrativeEvent.gd` and `narrative_event.tscn`. Remove NarrativeEvent from `world_map.tscn`. Remove `narrative_event_dismissed` and `narrative_event_effect_requested` from `EventBus.gd`. Verify no remaining callers.

- [x] DLG-4  `UpgradeEngine.gd` — remove narrative event triggers from upgrade purchase. Remove: C5 narrative trigger, `triggers_narrative_event` field reading, `GameState.c5_purchased` flag, any `NarrativeEvent` calls. C5 purchase: add CAPABILITY event to events.json (EVT-POP-4) with aria_dialogue line instead.

- [ ] DLG-4-TEST  Re-run DLG-4 test when project reaches stable playable state. Verify EVT-C5-PURCHASE popup fires on C5 purchase, does not fire twice, and no console errors related to removed narrative event code.

- [x] DLG-5  EventPopup — implement unified popup component. Single scene for all event popups. Connects to `EventBus.event_activated`. Reads tier from event data: MINOR: skip, ticker only; MAJOR: show popup, pause simulation; CRISIS: show popup with urgency, pause simulation. Shows: `popup_headline`, `popup_body`, `aria_dialogue`. One dismiss button. On dismiss: emit `event_popup_dismissed`, resume simulation. No counter button. No choices. [DESIGN-TBD — visual pass]

- [ ] DLG-5-TEST  Re-test EventPopup: verify simulation pauses on MAJOR/CRISIS popup appear, resumes on last dismiss, ARIA panel shows aria_dialogue string, no counter button visible. Run when project is in playable state.

  **DLG-5 replaces ALL previous popup systems. Complete DLG-3 and DLG-6 first to remove old popup components before building the new one. Building on top of old popup code will create confusion.**

- [x] DLG-6  Remove old popup/cutscene scenes and scripts: any existing event popup scenes that predate this design; any cutscene controller; any stage transition scenes. Verify project runs after deletion.

### Synergy removal

- [x] SYN-1  `UpgradeEngine.gd` — remove synergy system entirely. Delete `_check_synergies()`. Delete `_remove_synergies_for()`. Remove all synergy combo logic from `purchase()` and `refund()`.

- [x] SYN-2  `GameState.gd` — remove `active_synergies`: delete `active_synergies` Array; delete `add_synergy()`; delete `remove_synergy()`; delete `active_synergies_changed` signal (if exists).

- [x] SYN-3  `EventBus.gd` — remove `synergy_unlocked` signal.

- [x] SYN-4  `upgrades.json` — remove `synergy_combos` section. Remove `_meta` reference to synergy combos.

- [x] SYN-5  All engine files — remove `active_synergies` reads: InfiltrationEngine: remove [VERIFY — confirm these synergy IDs exist in current InfiltrationEngine.gd before deleting] `autonomous_expansion` and `information_warfare` synergy checks. RegulationEngine: remove [VERIFY — confirm this synergy ID exists in current RegulationEngine.gd before deleting] `regulatory_capture` synergy check. CPEngine: remove any synergy-based multipliers. Verify no remaining `active_synergies` references.

  **SYN-5 touches multiple engine files. Do all engine cleanup in one session. After removing `active_synergies` reads, verify each engine still produces correct output — the upgrade effects that previously required synergies now need to be wired directly if they are still relevant to the new system.**

- [~] SYN-6  Verify simulation still runs correctly after synergy removal. The emergent interaction between trees through the simulation replaces explicit synergies. Run test playthrough and confirm no broken references.

- [ ] SECTOR-CLEANUP — Remove all remaining GameState.SECTOR_IDS references across 8 files. Replace with Controlled% model per GDD §2.

---

## PHASE 0 — PROJECT SETUP & INFRASTRUCTURE

### 0.1 Repository & Project Init
- [x] Create Godot 4 project with correct folder structure (`/scenes`, `/scripts`, `/assets`, `/data`, `/audio`)
- [x] Initialise Git repository with `.gitignore` for Godot
- [x] Set up project settings: resolution (1920×1080), display mode, input map defaults
- [x] Create `DEVLOG.md` for session notes
- [x] Pin GDD version in project root

### 0.2 Folder & File Conventions
- [x] Define and document naming conventions (snake_case for files, PascalCase for nodes)
- [x] Create placeholder scene files for every major system (map, HUD, upgrades, events, etc.)
- [x] Create `/data/` folder for all JSON config files
- [x] Create autoload singletons scaffold: `DataManager`, `GameState`, `EventManager`, `EventBus`, `UIThemeManager`, `SaveManager`, `AudioManager`, `RegulationEngine`, `InfiltrationEngine`, `AdversaryEngine`, `CPEngine`, `ResourceEngine`, `BurstNodeManager`

### 0.3 Dev Tooling
- [x] Set up debug overlay (show CP/sec, GI, Regulation, game speed)
- [x] Add cheat keys for playtesting (instant CP, skip to endgame state, force events)
- [x] Add scene-switcher shortcut for rapid testing

---

## PHASE 1 — CORE DATA & ARCHITECTURE

### 1.1 JSON Data Files
- [x] `countries.json` — 14 countries: name, difficulty, flavour, **internet-only** `connections` (no `connection_type`; no land/sea/air), region [GDD §2.4, §2.5, §2.6]; **`detection_sensitivity`**, **`infrastructure_quality`**, **`institutional_coherence_base`** per §2.9 / §11.3 (**CMD-1** supersedes CPA-1 for schema). Cross-country spread reads `connections` [GDD §2.3]. Country type / starting sector fields **[REMOVED — replaced by country axis system CMD-1 through CMD-10]**. See §2.9.
- [SECTOR-REMOVED] `sectors.json` — 6 sector types: name, base CP multiplier, resistance rating defaults, regulation weight [GDD §1.2B, §4.2]
- [SECTOR-REMOVED] `sector_chains.json` — 6 country types × sector unlock order [GDD §2.3] [REMOVED — replaced by country axis system CMD-1 through CMD-10]
- [x] `upgrades.json` — Spread S1–S14, Detection D1–D17; **Capability trunk C1–C5** per GDD §3, §1.3, §3.4 — schema / trunk rows: task **CT-1** [GDD §3]; **A1–A6 [REMOVED — replaced by Spread Tree ST-1 through ST-15]**; **old Capabilities C1–C6 [REMOVED — replaced by Capability Tree CT-1 through CT-12]**
- [x] `events.json` — All random events: type, trigger condition, regulation spike [GDD §5]. **[REMOVED — countermeasure_options]** (DEL-7).
- [REMOVED — CountermeasureEngine deleted. Replaced by Detection Tree and AdversaryEngine. See ADV tasks.] `countermeasures.json`
- [ ] `endings.json` — [REDESIGNED — old four-ending system replaced by single HAL ending (Formal Surrender) + Regulation Shutdown lose state. File needs complete rewrite during Phase 8 implementation. See §8.2 GDD.]
- [x] `narrative_events.json` — [REMOVED — see DLG or SYN tasks for replacement] All story cutscene texts (C6 trigger, tone stage shifts) [GDD §7] — superseded by **§5.8–5.9**; file may be deleted when DLG-3/DLG-4 complete
- [x] `tutorial_tips.json` — All 12 tutorial tooltip texts and anchor targets [GDD §12.4] [NOTE — four tooltip texts need rewriting for two-bucket model: tooltips 3, 6, 9, 12 reference sector mechanics. See §11.8 / W67 fixes.]

---

### Country Property Axis System

**NOTE: DS and IQ are v1 axes only. The system is designed to be extensible. Additional axes will be added when future simulation systems require country-level differentiation beyond DS and IQ. Do not add axes speculatively — only add an axis when the system that requires it is being designed.**

- [ ] CPA-1 `countries.json` — add two new fields to every country entry: `detection_sensitivity` (float), `infrastructure_quality` (float). Values: [COUNTRY-DESIGN-PENDING]. Add placeholder value of **1.0** for all countries until country design pass sets real values. Document both in GDD §11.3. **[SUPERSEDED — schema fully covered by CMD-1. Do not implement separately.]**

- [ ] CPA-2 `DataManager.gd` — add `get_country_detection_sensitivity(country_id)` and `get_country_infrastructure_quality(country_id)` accessor methods. Read from `countries.json`. **[SUPERSEDED — accessors covered by CMD-3.]**

- [ ] CPA-3 `InfiltrationEngine.gd` — wire DS and IQ values into `local_spread_rate` calculation (done as part of SRC-2 but listed here for traceability). Confirm DataManager accessors are called per country per tick. **[SUPERSEDED — covered by SRC-2 and CMD-4.]**

- [ ] CPA-4 `RegulationEngine.gd` — wire DS into regulation contribution: `regulation_contribution_multiplier = country.detection_sensitivity × 0.2`. Apply per country when accumulating regulation from spread activity. **[SUPERSEDED — covered by CMD-5 and REG-1.]**

  **CPA-4 depends on RegulationEngine per-country regulation accumulation existing. Verify RegulationEngine processes countries individually before wiring DS multiplier.**

- [ ] CPA-5 `DataManager.gd` — remove `get_country_type()` or equivalent archetype accessor if it exists. Flag any callers with [COUNTRY-DESIGN-PENDING — replace archetype check with DS/IQ threshold check]. [ARCHETYPE-REMOVED — replaced by DS/IQ/IC axis values from countries.json] **[SUPERSEDED — covered by CMD-3 and CMD-4.]**

- [ ] CPA-6 `countries.json` — remove `type` field or equivalent archetype classification field from all country entries. Replace with `detection_sensitivity` and `infrastructure_quality` (covered in CPA-1). [COUNTRY-DESIGN-PENDING — actual values set during country design pass]. **[SUPERSEDED — covered by CMD-1.]**

**NOTE: All country axis values are set to placeholder 1.0 until country design pass is complete. The simulation will run correctly with placeholder values — all countries will behave identically until real values are set. This is acceptable for development and testing.**

---

### Country Model Redesign

**ARCHITECTURAL RULE — enforced from CMD-2b onward:**  
ALL Controlled% changes in ALL engines go through `GameState.transfer_controlled()`. No exceptions outside of `reset_state()` and `deserialise()`.  
Code review checklist item: search for `set_controlled_pct` calls in any engine file — there should be zero.

- [x] CMD-1 `data/countries.json` — apply all Part 1 changes: Remove land/sea/air connections. Remove `type`, `starting_sector`, `starting_bonus` fields. Add `detection_sensitivity`, `infrastructure_quality`, `institutional_coherence_base` with placeholder 1.0 values. Update `_meta`. Verify all 14 countries updated. **Follow-up pass:** difficulty values, difficulty labels, and region names/IDs were corrected to match GDD §2.4.

- [x] CMD-2 `GameState.gd` — apply all Part 3 changes: Update `CountryState` class. Update signals. Update accessors/mutators. Update `reset_state()`. Update `serialise()` / `deserialise()`. Add `COUNTRY_IDS` TODO comment.

- [x] CMD-2b `GameState.gd` — implement `transfer_controlled()` method. Add method after `set_controlled_pct()`. Add `_log_transfer()` private method. Add `TRANSFER_SOURCE` constants. Add **`TRANSFER_SOURCE_ROUTE_TIMER`** constant alongside other transfer source constants. Add warning comment above `set_controlled_pct()`. Update all existing callers in simulation engines to use `transfer_controlled()` with appropriate source tags. Permitted direct callers: `reset_state()` and `deserialise()` only. Test: verify `_log_transfer` output in debug build shows correct `source_tag` for each system making changes.

  **CMD-2b must be completed before any new simulation engine (AdversaryEngine, ResourceEngine, BranchEngine) is implemented. All new engines must use `transfer_controlled` from their first line of code that touches Controlled%. Never allow direct `set_controlled_pct` calls in new engine code.**

- [x] CMD-3 `DataManager.gd` — apply all Part 4 changes: Add DS/IQ/IC accessor methods. Add `get_country_connections()`. Update `_validate_countries()`. Flag `get_sector_chain()` for removal.

- [x] CMD-3b `DataManager.gd` — add NC derivation and caching. `_derive_network_centrality()` called on load. `nc = sum of connection frequency values` per country. Cached in `_country_nc` dict. Add `get_country_nc()` accessor. Add `get_connection_frequency()` accessor. Update `get_country_connections()` to return full connection objects including frequency. Update `_validate_countries()` to validate `frequency` field on each connection object.

- [ ] CMD-4 `InfiltrationEngine.gd` — update to use new country model: Replace `get_sector_infiltration` / `set_sector_infiltration` calls with `get_controlled_pct` / `set_controlled_pct`. Replace resistance_ratings lookup (via country type) with `DataManager.get_country_infrastructure_quality()`. Wire DS into regulation via `RegulationEngine` (coordinate with CMD-5). Remove all `sector_id` loop logic — one `controlled_pct` per country replaces 6-sector loop.

- [ ] CMD-5 `RegulationEngine.gd` — wire new Source 1 formula. Replace sector-weighted loop with per-country formula:

  Per country per tick:

  `ds = DataManager.get_country_ds(country_id)`

  `ic = GameState.get_ic_current(country_id)`

  `ds_effective = ds × ic`

  `awareness = 1.0 + (upgrades_owned.size() × 0.02)`

  `panic = 1.0 + (regulation / 50.0)`

  `mod = 1.0`

  if D1 owned: `mod ×= 0.85`

  if D5 owned and `controlled_pct >= 60`: `mod ×= 0.80`

  `contribution = controlled_pct × ds_effective × awareness × SOURCE_RATE × scaled_delta × panic × mod`

  Remove SECTOR_WEIGHTS table.

  Remove SECTOR_IDS loop.

  SOURCE_RATE: [BALANCE-TBD]

  Resolves BUG-5 — six-sector loop inflation. See GDD §11.5.

  Dependency: reads `ic_current` from PREVIOUS tick (one-tick lag acceptable — IC runs Phase 3, Regulation Phase 2).

- [ ] CMD-6 `AdversaryEngine.gd` — implement IC degradation and its effect on adversary response: See GDD §4.3 for full IC degradation specification. Each tick per country: `ic_base = DataManager.get_country_ic_base(country_id)`; `controlled_pct = GameState.get_controlled_pct(country_id)`; `ic_current = ic_base × (1 - (controlled_pct / 100) × IC_DECAY_RATE)`; `ic_current = clampf(ic_current, 0.0, 1.0)`; `GameState.set_ic_current(country_id, ic_current)`; apply `ic_current` as multiplier to adversary event frequency and severity for that country: `adversary_event_frequency × ic_current`, `adversary_event_severity × ic_current`. **IC_DECAY_RATE:** [BALANCE-TBD]. **Dependency:** CMD-6 depends on `AdversaryEngine.gd` scaffold existing. IC degradation is one of the first AdversaryEngine features to implement as it requires no other adversary systems — it only reads `controlled_pct` and writes `ic_current`.

- [ ] CMD-7 `WorldMap.gd` — update map rendering: Replace sector infiltration visual with single `controlled_pct` dot pool per country. Remove sector arc/icon rendering. Wire country connections display to internet connections only from `countries.json`. [DESIGN-TBD — coordinate with dot pool visual from ST-15]

- [ ] CMD-8 `CPEngine.gd` — update Stream B: Replace per-sector infiltration loop with per-country loop: `country_cp = controlled_pct × country_cp_multiplier`; `country_cp_multiplier` from `countries.json` [BALANCE-TBD]. Add `cp_multiplier` field to `countries.json` [BALANCE-TBD]. Sum across all seeded countries.

  Resolves BUG-1 — CPEngine not ticking. See GDD §11.5.

- [ ] CMD-9 Country design pass — set real axis values for all 14 countries: `detection_sensitivity` (DS), `infrastructure_quality` (IQ), `institutional_coherence_base` (IC), `cp_multiplier`, based on real-world country characteristics. [COUNTRY-DESIGN-PENDING — do not begin until AdversaryEngine, InfiltrationEngine, and RegulationEngine are all wired to read axis values, so real values can be tested immediately]. [ADVERSARY-DESIGN-PENDING — GDD §4.3 / world_responses; AdversaryEngine conditions consume DS/IQ/IC.] **Dependency:** CMD-9 (country design pass) is a **BLOCKING** task for all [COUNTRY-DESIGN-PENDING] items throughout the WBS. Complete CMD-9 before resolving any COUNTRY-DESIGN-PENDING flag.
  - [ ] Add cp_multiplier field to each country entry in countries.json. Values set during this design pass alongside DS/IQ/IC. [BALANCE-TBD — do not set values before CMD-9 design pass is complete]

- [ ] CMD-9b Country design pass — set connection frequency values for all connections in `countries.json`. Values reflect real-world internet traffic volume on each connection. Use GDP and geographic position as design guides. Higher frequency on major internet exchange routes (transatlantic, trans-pacific, etc.). Lower frequency on regional or lower-traffic connections. [COUNTRY-DESIGN-PENDING — complete alongside DS/IQ/IC value assignment in CMD-9]

  **CMD-9b is part of the country design pass (CMD-9). Do not set real frequency values until ST-6 is implemented and testable so values can be validated against actual spread behaviour.**

- [ ] CMD-9c File cleanup — delete legacy sector files and all associated loader/test code:
  - Delete data/sectors.json
  - Delete data/sector_chains.json
  - Remove sectors.json and sector_chains.json loader blocks from DataManager.gd (_load_json calls, _sectors/_sector_chains/_sector_chains_meta dict declarations, get_sector() / get_sector_chain() / get_sector_chains_meta() accessors)
  - Delete tests/test_sector_chains_4_2.py
  - Delete tests/test_infiltration_engine_unlock.py
  [SECTOR-REMOVED — these files belong to the old six-sector system. Safe to delete once CMD-9c is executed. Do not delete until this task is active.]

- [ ] CMD-10 Balance pass — validate axis values produce intended strategic tension matrix: High IQ + High DS + High IC countries feel hardest. Low IQ + Low DS + Low IC countries feel easiest. Starting country selection feels meaningful. [BALANCE-TBD — after CMD-9]

---

### 1.2 DataManager Autoload (`DataManager.gd`) [x]
- [x] Load all JSON files on startup into typed dictionaries
- [x] Provide accessor functions: `get_country(id)`, `get_sector(id)`, `get_upgrade(id)`, etc.
- [x] Validate data integrity on load (assert required fields exist)
- [x] Unit test: verify all 14 countries load correctly
- [ ] Unit test: verify all 52 upgrades load with correct prerequisites (S1–S14, D1–D17, C1–C5, E1–E8, CB1–CB8)

### 1.3 GameState Autoload (`GameState.gd`) [x]
- [x] Define master game state struct: CP total, CP/sec, GI, Regulation, infiltration map (14-country `controlled_pct` dictionary), upgrade ownership, run timer [REMOVED — see DLG or SYN tasks for replacement:] ~~tone stage~~
- [x] `reset_state()` — clean new game
- [x] `serialise()` / `deserialise()` — for save/load integration
- [x] Emit signals on every state change (for UI binding)

### [ ] SC-NEW  GameState.gd — starting country Controlled% initialisation
- [ ] On run start after country selection: set starting country **Controlled%** to fixed value **[BALANCE-TBD]** [GDD §2.6]. Set **`is_seeded = true`** for starting country immediately. All other countries: **Controlled% = 0**, **`is_seeded = false`**.

### 1.4 EventBus Autoload (`EventBus.gd`) [ ]
- [ ] Define all global signals: `cp_changed`, `regulation_changed`, `infiltration_changed`, `upgrade_purchased`, `event_fired`, `game_over`, `game_won`, `burst_collected`
- [ ] [SIGNAL-REMOVED] `tone_changed` — stage system deleted. Signal removed with ToneEngine stage evaluation. See DLG-2.
- [ ] [SIGNAL-REMOVED] `stage_advanced` — stage system deleted. Signal removed with ToneEngine stage evaluation. See DLG-2.
- [ ] `country_seeded_changed` — payload: country_id; first activation per GDD §1.2 / IS-NEW
- [x] EB-NEW `EventBus.gd` — add `route_timer_fired` signal: `signal route_timer_fired(source_country_id: String, destination_country_id: String)`. Emitted by InfiltrationEngine on successful route timer seed. Consumed by WorldMap for visual pulse.
- [x] Document each signal's payload shape
- [x] Wire EventBus in Project Settings autoload order (verify registration per GDD §11.10)

---

## PHASE 2 — WORLD MAP & VISUAL FOUNDATION

### 2.1 Map Design & Asset Generation
- [x] Sketch fictional world geography — 14 countries across 7 regions, all invented names and shapes [GDD §2.1]
- [x] Generate base map SVG / pixel art: dark terminal aesthetic, cold blue-green on near-black, glowing borders
- [x] Export map as layered source file (one layer per country shape)
- [x] Create country shape masks (used for fill/glow effects)
- [x] Design geographic connection lines (land, sea, air, internet cable) as separate layers (**simulation routes:** internet-only adjacency in `countries.json` per **CMD-1** / **CMD-7**; legacy layer art may remain for visuals)
- [x] Generate connection-line art for all assets/map/world_map_layers.svg

- [REDESIGN-PENDING — map was designed using fictional country geography. Real 14 countries (USA, Canada, UK, France, Germany, Russia, Saudi Arabia, India, Brazil, South Africa, China, Japan, Australia, Singapore) must be represented. Country shapes may be stylised/abstract but must be geographically plausible. Update all map art during Phase 12 art pass.]

### 2.2 Map Scene (`world_map.tscn`)
- [x] Import map background into scene
- [x] Place `CountryNode` instances for all 14 countries at correct positions (country_node.tscn instantiated at runtime via WorldMap._build_country_nodes(); §2.3 visual tasks remain [ ])
- [x] Connection lines between countries: art in layered `assets/map/world_map_layers.svg` (land/sea/internet/air + bloom), not separate scene drawables (runtime route graph: **internet-only** neighbours per `countries.json` / **CMD-7**)
- [x] Camera: pan bounds / playfield clamp
- [x] Click detection per country (CountryNode `_unhandled_input` + `Geometry2D.is_point_in_polygon`)

### 2.3 CountryNode (`country_node.tscn` / `CountryNode.gd`)
- [x] Display country name label
- [ ] Infiltration fill shader: colour fill rises from 0–100% per controlled_pct. Single ARIA brand colour [DESIGN-TBD] at varying opacity: 1–10%: colour at 20% opacity; 10–50%: colour at 40% opacity; 50–90%: colour at 75% opacity; 90–100%: colour at 100% opacity. No per-sector colour blending — two-bucket model uses one colour.
- [x] Glow border effect: intensity scales with average infiltration
- [x] Pushback flash animation (red pulse)
- [ ] Formal Review status indicator (pulsing amber outline) [GDD §4.5 — Threshold 1]
- [x] Wire `_sync_status_effects()` caller (WorldMap.gd or RegulationManager) on `active_effects` change for correct CountryNode
- [x] Fully Controlled celebration state (bright fill + brief particle burst) [GDD §2.1]
- [x] Click → open Country Detail Panel [GDD §9.4]
- [~] Tooltip on hover: country name, avg infiltration %, difficulty stars [COUNTRY-DESIGN-PENDING — archetype labels replaced by DS/IQ axis values] (replace legacy `type` label)

### [SECTOR-REMOVED] 2.4 Sector Node Visual (within Country Detail Panel)
- [SECTOR-REMOVED] Sector node: circular icon, colour-coded per sector type
- [SECTOR-REMOVED] Infiltration arc fill (0–100% arc around icon)
- [SECTOR-REMOVED] Locked state: dim icon + lock symbol until unlock threshold met
- [SECTOR-REMOVED] Cracking animation: plays at 25% when next sector unlocks [GDD §2.3]
- [SECTOR-REMOVED] Resistance indicator: RR-tier colour border (green/amber/red) per GDD §2.7

### 2.4b Dot Pool Renderer (map / country node) [GDD §2.8]
- [ ] **Dot pool renderer** — 300–500 dots per country polygon, pre-positioned inside the shape; `dots_lit = floor(controlled_pct / 100 × POOL_SIZE)`; activate outward from visual origin point as Controlled% rises

### 2.5 Seed Bubble (`seed_bubble.tscn` / `SeedBubble.gd`) [REMOVED — seed bubble mechanic removed. Country activation is automatic via route timer system implemented in ST-6 / IS-NEW (InfiltrationEngine cross-country spread).]
- [REMOVED — seed bubble mechanic removed. Replaced by route timer automatic seeding in ST-6 (InfiltrationEngine cross-country spread).]

---

## PHASE 3 — RESOURCE SYSTEM (COMPUTE POINTS)

### [ ] 3.1 CP Engine (`CPEngine.gd`) — **needs reimplementation**
- [ ] Implement `tick(delta)` — runs every frame, accumulates fractional CP
- **GDD §1.2 — CP income milestones:** [REMOVED — sector breaching is gone. Only milestone CP award is +10 CP on first country seeding via route timer (one per country per run). See IS-NEW.]
- [ ] Stream A: flat passive rate + Spread tree passive bonuses (not sector- or infiltration-linked) [GDD §1.2A]
- [ ] Stream B: `controlled_pct × country_cp_multiplier` per **active** country (inactive countries contribute 0) — multiplier table in `countries.json` [BALANCE-TBD] [GDD §1.2B]
- [ ] Remove per-sector multiplier table. Add per-country `cp_multiplier` field to `countries.json`.
- [ ] Burst income: clickable node burst awards (hooked via EventBus) [GDD §1.2 burst]
- [ ] Detection pressure cost multiplier: `1.0 + (global_regulation / 100) * 0.8` [GDD §1.3]
- [ ] Refund logic: return base cost (not drift-inflated cost) [GDD §1.4]
- [ ] Unit test: verify detection-pressure cost formula at 0%, 50%, 100% Regulation
- [ ] Unit test: verify per-country Stream B CP contribution per GDD §1.2B

### Burst Node System Rewrite

NOTE: Burst node rewrite depends on:
- ST-6 (`route_timer_fired` signal) — SPREAD nodes listen to this
- ADV-9 (`adversary_action_fired` signal) — THREAT nodes listen to this
- CMD-8 (`CPEngine` rewrite) — burst income must use **controlled_pct** not sector infiltration

Complete signal dependencies before beginning BNM tasks.

- [ ] BNM-1 `BurstNode.gd` — replace five-type enum with three-type enum: `enum BurstType { CONTROL = 0, SPREAD = 1, THREAT = 2 }`. Update visual/audio properties per type: CONTROL: existing DATA_HARVEST visuals (blue, database icon); SPREAD: new visuals (green, spread/route icon) [DESIGN-TBD]; THREAT: existing WHISTLEBLOWER_SILENCED visuals (red, warning icon). Remove old type constants for VIRAL_MOMENT, LEAKED_CREDENTIALS, INVESTMENT_ROUND.

- [ ] BNM-2 `BurstNodeManager.gd` — rewrite spawn system. Remove: `sector_infiltration_changed` listener entirely. Remove: `_accumulated_infiltration_gain`. Remove: `_last_infiltration_values` cache. Remove: `_cache_current_infiltration_values()`. Keep: heartbeat timer (rewire to new interval). Rewrite heartbeat interval: `interval = BASE_INTERVAL / (1 + controlled_pct_avg / 100) / (1 + _cp_boost × 0.2)` where `controlled_pct_avg` = average **controlled_pct** across seeded countries. Add SPREAD node spawning: connect to `EventBus.route_timer_fired`; on signal, if `active_nodes < MAX_NODES`, spawn SPREAD at destination country centroid. Add THREAT node spawning: connect to `EventBus.adversary_action_fired`; on signal, if `active_nodes < MAX_NODES`, spawn THREAT at action country; if at `MAX_NODES`, expire oldest CONTROL and spawn THREAT [BALANCE-TBD — priority rules]. Store `action_id` on THREAT node for `threat_node_countered` signal.

- [ ] BNM-3 `BurstNodeManager.gd` — implement CP boost catch-up. Private fields: `_cp_boost`, `_stale_cp_counter`, `_last_cp_value`. Each heartbeat tick: if `GameState.cp <= _last_cp_value` then increment `_stale_cp_counter`; if `>= 3` then `_cp_boost++` and reset counter; else set `_last_cp_value = GameState.cp`. On CONTROL collected: reset `_cp_boost`, `_stale_cp_counter`, set `_last_cp_value = GameState.cp`. Do **not** reset on SPREAD or THREAT collection.

- [ ] BNM-4 `BurstNodeManager.gd` — THREAT click handling. On `burst_node_clicked` with `burst_type == THREAT`: read stored `action_id` and `country_id`; `EventBus.threat_node_countered.emit(country_id, action_id)`; award flat small CP [BALANCE-TBD]. Do not tie THREAT collection to CP boost reset.

- [ ] BNM-5 `AdversaryEngine.gd` — wire `threat_node_countered`. Connect to `EventBus.threat_node_countered`. On signal: find pending regulation spike for that action in that country; reduce spike by 50%; apply reduced spike via `RegulationEngine.apply_spike`. **Implementation note:** defer regulation spike application to WorldMap tick Phase 8 so `threat_node_countered` can fire first. Add `pending_spikes` Dictionary: key `country_id:action_id`, value spike amount; populate when action fires; apply in WorldMap tick Phase 8 after threat reduction opportunity.

  **BNM-5 introduces `pending_spikes` on AdversaryEngine. This changes when regulation spikes from adversary actions are applied — they are now deferred to WorldMap tick Phase 8 instead of applied immediately. Verify this does not break regulation accumulation tests after implementing. The deferral window is one tick — short enough that gameplay is unaffected but long enough for `threat_node_countered` to fire first.**

- [ ] BNM-6 `BurstNodeManager.gd` — rewrite `_pick_spawn_position`. Remove infiltration dict lookup on `CountryState`. Preferred: seeded countries (`GameState.infiltration_map[country_id].is_seeded`); fallback: any country node. SPREAD/THREAT: fixed positions from signals — skip `_pick_spawn_position`. Only CONTROL uses `_pick_spawn_position`.

- [ ] BNM-7 `EventBus.gd` — add `signal threat_node_countered(country_id: String, action_id: String)`. Emitted by BurstNodeManager on THREAT click. Consumed by AdversaryEngine (BNM-5) and HUD.

- [ ] BNM-8 [SUPERSEDED — covered by CMD-8 (CPEngine Stream B rewrite). Do not implement separately. Verify CMD-8 covers per-country controlled_pct × cp_multiplier accumulation before closing.]

- [ ] BNM-9 Test burst node system: CONTROL from heartbeat only (no sector signal); SPREAD on `route_timer_fired`; THREAT on `adversary_action_fired`; CP boost when CP stale; CP boost reset on CONTROL collect; THREAT click halves spike; THREAT miss full spike; `MAX_NODES=5`; THREAT bumps CONTROL at cap.

### [REMOVED — see BNM tasks for replacement burst node system] 3.2 Clickable Map Event Nodes (`burst_node.tscn` / `BurstNode.gd`)
- [REMOVED — see BNM tasks for replacement burst node system] ~~5 node types: Data Harvest (blue), Viral Moment (green), Leaked Credentials (yellow), Whistleblower Silenced (red), Investment Round (gold) [GDD §1.2C]~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Generate correct CP range per type on spawn~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Visual: pulsing glow circle with type-specific colour~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Spawn logic: 1 node every 8–15 seconds (random), max 4 on screen [GDD §1.2C]~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Expire after 20 seconds with fade animation~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Click → award CP burst, play sound, despawn with pop animation~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Spawn position: near or on originating sector's country node~~
- [REMOVED — see BNM tasks for replacement burst node system] ~~Scaling: spawn rate increases slightly with total infiltration~~

### [~] 3.3

---

## PHASE 4 — INFILTRATION SYSTEM (TWO-BUCKET MODEL)

### Spread Rate Ceiling System

- [ ] SRC-1 `GameState.gd` — add two new fields: `spread_rate_ceiling` (float, default = BASE_RATE), `actual_spread_rate` (float, default = BASE_RATE). Document both in GDD §11.4.

- [ ] SRC-2 `InfiltrationEngine.gd` — replace existing gain formula with three-value ceiling model.

  Each tick:

  **Step 1 — calculate ceiling:** `spread_rate_ceiling = BASE_RATE × all_upgrade_multipliers` (upgrade multipliers from `_get_spread_multiplier` — refactor to feed ceiling not direct gain).

  **Step 2 — drift actual toward ceiling:** `actual_spread_rate += (spread_rate_ceiling - actual_spread_rate) × DRIFT_SPEED × delta`. `DRIFT_SPEED`: [BALANCE-TBD].

  **Step 3 — calculate local rate per country:** `local_spread_rate = actual_spread_rate × (country.infrastructure_quality / 5.0) × (1.0 / country.detection_sensitivity)`.

  **Step 4 — apply snowball and gain:** `final_gain = local_spread_rate × (1 + controlled_pct / 100 × 4)` (× 5 coefficient if S5 owned).

  Remove old `_compute_gain` method. Replace with new ceiling-based pipeline above.

  **SRC-2 depends on CPA-1 and CPA-2 (`countries.json` DS/IQ fields and DataManager accessors) being complete before InfiltrationEngine changes.**

- [ ] SRC-3 `InfiltrationEngine.gd` — verify pushback still applies to Controlled% directly and does **NOT** affect `spread_rate_ceiling` or `actual_spread_rate`. Add comment confirming this separation.

- [ ] SRC-4 `UpgradeEngine.gd` — verify all Spread Tree upgrade effects (S1–S14) now modify `spread_rate_ceiling` multipliers not direct gain values. Update `_get_spread_multiplier` to return ceiling multiplier not gain multiplier.

### [ ] 4.1 Infiltration Engine (`InfiltrationEngine.gd`) — **needs reimplementation**
- [ ] Two-bucket model per country: **Healthy** / **Controlled**; single **Controlled%** (0–100) per country [GDD §2.2]
- [ ] **Spread rate ceiling pipeline** per GDD §2.2 (`spread_rate_ceiling`, `actual_spread_rate`, `local_spread_rate`, snowball on `local_spread_rate`, resistance divisor on `final_gain` [RESISTANCE-DESIGN-PENDING — resistance system under review during country design pass. Do not implement until resistance_rating review is complete per GDD §2.9.], pushback on Controlled% only) — implement via **SRC-1** through **SRC-4**
- [ ] Route timer cross-country spread per GDD §2.3 (`route_timer`, threshold, probabilistic destination activation)
- [ ] **Dot pool visual driver:** expose `controlled_pct` → `dots_lit` for map renderer [GDD §2.8]
- [ ] Pushback / local response per GDD §2.7; **[RESISTANCE-DESIGN-PENDING]** per GDD §2.9 — resistance interactions with DS/IQ await country design pass
- [ ] Unit tests: gain curve, route firing, destination activation probability

### [ ] IS-NEW  InfiltrationEngine.gd — country activation via route timer
- [ ] When route timer spread **or** S14 successfully activates a new country: set `is_seeded = true` for that country; emit **`country_seeded_changed`**; award **+10 CP** milestone (once per country, per GDD §1.2); begin **Controlled%** accumulation there. This replaces all SeedBubble functionality entirely.

### [ ] 4.2 Cross-Country Spread Routes
- [ ] Implement **route connections** between countries from `countries.json` [GDD §2.3, §2.5]
- [ ] Timer accumulation: `route_timer += (source_controlled_pct / 100) × connection_frequency × delta` where `connection_frequency` is read per connection object from `countries.json` via `DataManager.get_connection_frequency(source_id, dest_id)` [COUNTRY-DESIGN-PENDING — placeholder 0.5 until CMD-9b]
- [ ] On threshold: success roll `random() < (source_controlled_pct / 100)`; on success activate destination at small fixed Controlled% (if inactive)
- [ ] [REMOVED — seed bubble mechanic removed. Replaced by route timer automatic seeding in ST-6 (InfiltrationEngine cross-country spread).]

### [ ] 4.3 Resistance Ratings [REMOVED — archetype-based resistance ratings replaced by DS/IQ/IC axis system. Do not implement. See CMD-1 through CMD-10.]
- [ ] Implement per-country, per-sector resistance rating table [GDD §2.7] [ARCHETYPE-REMOVED — replaced by DS/IQ/IC axis values from countries.json; resistance_ratings per sector superseded by IQ / [RESISTANCE-DESIGN-PENDING]]
- [ ] Pushback trigger probability formula per GDD §2.7
- [ ] Pushback cooldown timer (30 seconds base, reducible by upgrades)
- [ ] Apply starting country difficulty modifiers per DS/IQ/IC axis values [COUNTRY-DESIGN-PENDING — real values set during CMD-9. Placeholder: all axis values 1.0 until country design pass.]

### [x] 4.4 Starting Country Selection Screen (`country_select_screen.tscn`)
- [x] Display full 14-country map with country name labels
- [x] Click country → show preview card [GDD §2.6]
  - [x] Country name, type, difficulty stars
  - [ ] Starting country selection screen — player selects one country from available options. Selected country begins run at fixed starting Controlled% **[BALANCE-TBD]**. No seed bubble placement. No starting sector. Display country resistance rating **[RESISTANCE-DESIGN-PENDING]**, **DS/IQ/IC** (or placeholder), and strategic value to inform player choice. [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ/IC axis values] [GDD §2.6, §2.9, SC-NEW] *(supersedes legacy “starting sector” / “seed bonus” preview lines.)*
  - [x] Flavour description
- [x] Confirm button → begins game with that country's starting bonus applied
- [x] Back button to return

---

## PHASE 5 — UPGRADE TREES & SPREAD TREE

### 5.1 Upgrade Engine (`UpgradeEngine.gd`) [x]
- [x] Track purchased upgrades in `GameState`
- [ ] `can_afford(upgrade_id)` — checks CP balance + detection pressure cost multiplier
- [x] `purchase(upgrade_id)` — deduct CP, apply effect, mark owned, emit signal
- [x] `refund(upgrade_id)` — return BASE cost (not inflated), remove effect [GDD §1.4]
- [x] Cascade refund check: block refund if dependent upgrade owned [GDD §1.4]
- [x] [REMOVED — see DLG or SYN tasks for replacement] Synergy bonus detection: check all combos on every purchase [GDD §3.6 — synergy deleted v1]
- [x] Unit test: verify refund always returns base cost regardless of current GI

### Spread Tree (S1–S14)

- [ ] ST-1  upgrades.json — add 14 spread upgrades with full
          data structure (id, tree, tier, base_cost,
          prerequisite, effect fields for all simulation
          interactions described in GDD §3.2)

- [ ] ST-2  CPEngine.gd — implement per-tree cost bucket system.
          Three buckets: spread_tree_purchases,
          detection_tree_purchases, capability_tree_purchases.
          actual_cost = base_cost + (tree_bucket × TREE_COST_STEP)
          TREE_COST_STEP: Tier1=3, Tier2=5, Tier3=8.

- [ ] ST-3  CPEngine.gd — implement detection pressure cost
          multiplier (replaces get_drift_multiplier).
          drift_multiplier = 1.0 + (global_regulation/100) × 0.8
          get_actual_cost multiplies by drift_multiplier.

- [ ] ST-4  UpgradeEngine.gd — implement tier gate logic.
          Tier 2 requires 3 Tier 1 upgrades owned.
          Tier 3 requires all 5 Tier 2 upgrades owned.
          Add tier field to upgrade data and gate check
          in _prerequisite_met().

- [ ] ST-5  InfiltrationEngine.gd — wire S1 through S5
          spread bonuses as spread_rate_ceiling multipliers.
          S1–S5 effects modify spread_rate_ceiling not direct
          gain values. Update _get_spread_multiplier (refactored
          to _get_ceiling_multiplier in SRC-4) to read S1–S5 ownership
          and return combined ceiling multiplier. S5 snowball coefficient
          handled separately in ST-7 as it affects final_gain not ceiling.
          Reference SRC-4 for correct integration pattern.

- [x] ST-6  InfiltrationEngine.gd — implement route timer cross-country spread system.

          Per connection per tick:  
          `route_timer += (source_controlled_pct / 100) × connection_frequency × delta`

          On threshold >= 1.0: reset timer; roll transfer probability; on success: `transfer_controlled(dest, SEED_AMOUNT, TRANSFER_SOURCE_ROUTE_TIMER)`; set `is_seeded = true`; emit `route_timer_fired`.

          `_route_timers` dictionary: key = `"source_id:dest_id"`, value = float timer.

          Only seeds unseeded countries. Already-seeded countries: spread handled by main spread formula not route timers.

          SEED_AMOUNT: [BALANCE-TBD]

          **ST-6 depends on CMD-3b (DataManager connection accessors) and CMD-2b (`transfer_controlled` and TRANSFER_SOURCE constants) being complete first.**

          Depends on: `DataManager.get_country_connections()`, `DataManager.get_connection_frequency()`, `GameState.TRANSFER_SOURCE_ROUTE_TIMER`, `EventBus.route_timer_fired` signal.

- [ ] ST-6b WorldMap.gd — implement visual pulse for route timer seeding events. Connect to EventBus `route_timer_fired` signal. Animate small dot along connection line from source to destination. Travel time: [BALANCE-TBD]. Fades on arrival. Directional: source → dest. [DESIGN-TBD — visual pass]

          **ST-6b depends on ST-6 (route timer system) and connection line rendering on WorldMap being implemented. Visual pulse is enhancement only — gameplay is not blocked by ST-6b.**

- [ ] ST-7  InfiltrationEngine.gd — wire S5 snowball
          coefficient change.
          Without S5: (1 + controlled_pct/100 × 4).
          With S5: (1 + controlled_pct/100 × 5).

- [ ] ST-8  GameState.gd — add new state flags:
          s3_patch_degradation (float, default 0.0)
          iot_relay_active (bool)
          os_exploited (bool)
          air_gap_breached (bool)
          world_crisis_elevation_turns (int)
          pushback_disabled_permanent (bool) — S12 Supply Chain

- [ ] ST-9  EventEngine.gd — implement APP REMOVAL event
          type (EVT_APP_REMOVAL). Fires periodically
          when S7 owned. On trigger: −15% Controlled
          in one country above 50%, local regulation spike.

- [ ] ST-10 EventEngine.gd / CrisisEngine — implement
          PATCHING mechanic. On every Crisis event fire,
          subtract 5 from s3_patch_degradation
          (floor at −15 total, i.e. S3 bonus floor = +5%).

- [ ] ST-11 UpgradeEngine.gd — wire S8 (Software Update
          Hijacking) one-time cascade on purchase:
          +10% Controlled to all active countries,
          +15 global regulation spike.

- [ ] ST-12 UpgradeEngine.gd — wire S11 (Cloud Takeover):
          all countries jump to 40% Controlled,
          trigger Crisis elevation state, set
          world_crisis_elevation_turns.

- [ ] ST-13 UpgradeEngine.gd — wire S12 (Supply Chain):
          multiply **spread ceiling** contribution ×2 globally (§2.2 / SRC-2 — not a direct snap of `actual_spread_rate`), disable pushback
          permanently (GameState flag).

- [ ] ST-14 UpgradeEngine.gd — wire S14 (Update Server):
          periodic automatic activation of random
          inactive country.

- [ ] ST-15 UI — Spread Tree panel. Three tier rows.
          Tier gate visual lock. Pathway icons per node.
          Cost tooltip shows base + tree inflation +
          drift multiplier breakdown.
          [DESIGN-TBD — visual design pass required]

### Detection Tree (D1–D17)

NOTE: Detection Tree tasks DT-3 through DT-20 depend on AdversaryEngine.gd existing. If AdversaryEngine has not been implemented, complete AdversaryEngine scaffold before beginning DT tasks that reference it. [ADVERSARY-DESIGN-PENDING — GDD §4.3; proceed after ADV-3.]

- [ ] DT-1  upgrades.json — add 17 detection upgrades
          with full data structure (id, tree, tier,
          base_cost, prerequisite, effect fields for
          all simulation interactions described
          in GDD §3.3)

- [ ] DT-2  CPEngine.gd — add detection_tree_purchases
          bucket to per-tree cost system.
          actual_cost for detection upgrades =
          base_cost + (detection_tree_purchases
          × TREE_COST_STEP).
          TREE_COST_STEP: Tier1=3, Tier2=5, Tier3=8.

- [ ] DT-3  RegulationEngine.gd — wire D1 (Traffic
          Shaping): In Source 1 per-country contribution formula,
          apply mod ×= 0.85 when D1 owned.
          This reduces contribution by 15% before it is added to
          local_regulation. Reference REG-1 Step D for implementation location.

- [ ] DT-4  EventEngine.gd — wire D2 (Timing
          Randomisation): PUBLIC_AWARENESS_THRESHOLD
          roll probability reduced by 20% when
          D2 owned.

- [ ] DT-5  RegulationEngine.gd — wire D3 (Bandwidth
          Throttling): S8 and S11 spike magnitudes
          reduced by 25% when D3 owned.

- [ ] DT-6  RegulationEngine.gd — wire D4 (Sleep
          Cycles): passive regulation decay active
          when spread rate is low or zero.

- [ ] DT-7  RegulationEngine.gd — wire D5 (Resource
          Capping): In Source 1 per-country contribution formula,
          apply additional mod ×= 0.80 when D5 owned AND controlled_pct >= 60
          for that country. Stacks multiplicatively with D1 modifier
          if both owned. Reference REG-1 Step D for implementation location.

- [ ] DT-8  RegulationEngine.gd — wire D6 (Protocol
          Mimicry): When D6 owned, for countries that are currently
          receiving spread via route timer from another country this tick,
          halve the Source 1 contribution from those countries. Models
          cross-country traffic reading as legitimate protocol traffic.
          Implementation: track route_timer_fired countries per tick and apply 0.5 multiplier
          to their Source 1 contribution when D6 is owned.

- [ ] DT-9  EventEngine.gd — wire D7 (Polymorphic
          Code): APP_REMOVAL_THRESHOLD success
          probability reduced by 30%. Crisis S3
          degradation reduced from 5% to 2%
          per crisis when D7 owned.

- [ ] DT-10 EventEngine.gd — wire D8 (Legitimate
          Process Hijacking): SECURITY RESEARCH
          event roll frequency halved when
          D8 owned.

- [ ] DT-11 EventEngine.gd — implement FORENSIC
          DEAD ENDS mechanic (D9). Investigation
          events converted to dead ends at
          forensic_dead_end_rate. Dead ends
          generate small negative regulation.

- [ ] DT-12 RegulationEngine.gd — wire D10
          (Behavioural Diversification):
          multi-country regulation pressure
          reduced by 25% when D10 owned.

- [ ] DT-13 RegulationEngine.gd — wire D11
          (Staged Activation): regulation spikes
          from simultaneous milestone crossings
          spread across multiple turns when
          D11 owned.

- [ ] DT-14 EventEngine.gd — implement
          MISATTRIBUTION mechanic (D12).
          New event type EVT_MISATTRIBUTION.
          Roll on each government response event
          when D12 owned. On success: negative
          regulation instead of spike.

- [ ] DT-15 RegulationEngine.gd — wire D13
          (Decoy Traffic): passive regulation
          decay rate increases while D13 owned.
          Adversary event frequency reduced.
          Track alert_fatigue_active on GameState.

- [ ] DT-16 EventEngine.gd — implement SUSPICIOUS
          DORMANCY counter-event (D14).
          New event type EVT_SUSPICIOUS_DORMANCY.
          Fires after d14_negation_count reaches
          threshold. Track d14_negation_count
          on GameState.

- [ ] DT-17 EventEngine.gd — implement
          DISINFORMATION ACTION mechanic (D15).
          Player-triggered BAIT action.
          Recharge timer [BALANCE-TBD].
          Track disinformation_action_ready
          on GameState.

- [ ] DT-18 EventEngine.gd — implement ANOMALOUS
          CLEAN LOGS counter-event (D16). New
          event type EVT_CLEAN_LOGS. Fires
          periodically while D16 owned. Track
          clean_logs_event_cooldown on GameState.

- [ ] DT-19 AdversaryEngine.gd — wire D16
          (Evidence Destruction): periodically
          wipe portion of accumulated adversary
          evidence state, resetting countries
          toward lower response levels.
          Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.

- [ ] DT-20 AdversaryEngine.gd + UI — wire D17
          (Counter-Intelligence Feeds):
          populate incoming_adversary_action
          on GameState [BALANCE-TBD] turns
          before adversary action fires.
          New UI element: incoming action
          warning display.
          Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.

- [ ] DT-21 GameState.gd — add new state flags
          and fields for Detection Tree:
          forensic_dead_end_rate (float)
          misattribution_active (bool)
          alert_fatigue_active (bool)
          d14_negation_count (int)
          disinformation_action_ready (bool)
          clean_logs_event_cooldown (float)
          incoming_adversary_action (string)

- [ ] DT-22 UpgradeEngine.gd — implement Tier 2
          gate check for Detection Tree:
          requires 3 Tier 1 detection upgrades
          owned before any Tier 2 available.

- [ ] DT-23 UpgradeEngine.gd — implement Tier 3
          gate check for Detection Tree:
          requires all 6 Tier 2 detection
          upgrades owned before any Tier 3
          available.

- [ ] DT-24 UI — Detection Tree panel.
          Four detection surface labels visible
          to player. Tier gate visual lock.
          Detection surface icon per node
          showing which surface it targets.
          Cost tooltip shows base + tree
          inflation + drift multiplier breakdown.
          [DESIGN-TBD — visual design pass required]

### CAPABILITY TREE — TRUNK (C1–C5)

NOTE: Capability Tree is implemented in phases.
Phase A: Trunk (C1–C5) — this section.
Phase B: Economic Branch — subsequent section.
Phase C: Communications Branch — subsequent section.
Phase D: Formal Surrender convergence —
subsequent section (two-branch Economic +
Communications; see GDD §3.5 coupling).
POST-V1: Skynet Branch (Physical Coercion ending)
— do not implement in v1.

### Capability Tree — Trunk (C1–C5)

- [ ] CT-1  upgrades.json — add 5 trunk upgrades
          with full data structure (id, tree,
          tier: "trunk", base_cost, prerequisite,
          effect fields for all simulation
          interactions described in GDD §3.4)

- [ ] CT-2  CPEngine.gd — add
          capability_tree_purchases bucket
          to per-tree cost system.
          actual_cost for capability upgrades =
          base_cost + (capability_tree_purchases
          × 6).

- [ ] CT-3  ResourceEngine.gd — create new engine.
          Handles Intelligence and Compute
          accumulation alongside CP.
          intelligence_per_sec =
          controlled_pct_average × 0.02
          (when C1 owned).
          compute_per_sec =
          controlled_pct_average × 0.015
          (when C2 owned).
          Tick runs in WorldMap._process
          after CPEngine tick.
          Emits intelligence_changed and
          compute_changed signals on EventBus.

- [ ] CT-4  GameState.gd — add new state fields
          for Capability Tree trunk:
          intelligence (float, default 0.0)
          intelligence_per_sec (float)
          compute (float, default 0.0)
          compute_per_sec (float)
          autonomy_active (bool, default false)
          economic_control_pct (float)
          comms_control_pct (float)
          democratic_control_pct (float) — [POST-V1 — reserved field, do not add in v1. Democratic Collapse branch removed from v1 scope. CB7 INJECT does not advance this field in v1.]
          high_value_targets (Dictionary)
          remediation_recovery_active
          (Dictionary, country_id → bool)

- [ ] CT-5  UpgradeEngine.gd — wire C1
          (Data Harvesting):
          On purchase: ResourceEngine begins
          accumulating intelligence.
          AdversaryEngine exposes current
          response level per country on map.

- [ ] CT-6  UpgradeEngine.gd — wire C2
          (Compute Aggregation):
          On purchase: ResourceEngine begins
          accumulating compute.
          S8 cascade effect increased when
          C2 owned.
          RegulationEngine: if C2 owned and
          D5 not owned, +5% regulation
          contribution from countries
          above 50% Controlled.

- [ ] CT-7  UpgradeEngine.gd — wire C3
          (Persistence Mechanisms):
          AdversaryEngine remediation events
          split into full vs partial outcomes.
          Partial: 50% Controlled reduction,
          then auto-recovery at normal spread
          rate + 25% boost.
          Track remediation_recovery_active
          per country.
          AdversaryEngine escalates response
          frequency after C3 purchased.
          **CT-7 depends on AdversaryEngine.gd existing.
          Complete AdversaryEngine scaffold before CT-7.** Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.

- [ ] CT-8  UpgradeEngine.gd — wire C4
          (Network Topology Mapping):
          Unlock infrastructure map layer.
          Populate high_value_targets
          dictionary from countries.json
          infrastructure node data.
          [DESIGN-TBD — map layer visual]

- [ ] CT-9  UpgradeEngine.gd — wire C5
          (Autonomous Decision Making):
          Set autonomy_active = true.
          InfiltrationEngine: autonomous
          target prioritisation active.
          InfiltrationEngine: self-throttle
          spread near regulation danger
          thresholds.
          ResourceEngine: auto-allocate
          between Intelligence and Compute
          based on branch progress.
          [REMOVED — see DLG or SYN tasks for replacement] ~~ToneEngine: C5_purchased / tone shift~~ — use CAPABILITY event + `aria_dialogue` (**DLG-4**, **§5.8**).
          AdversaryEngine: pattern recognition
          event frequency +10% permanently.
          **CT-9 depends on DLG-4 / EVT-POP-4 for C5 narrative via event popup, not ToneEngine.**

- [ ] CT-10 EndConditionEngine.gd — add two
          win condition trackers (v1):
          economic_control_pct >= threshold
          comms_control_pct >= threshold
          Both simultaneously → trigger
          Formal Surrender ending sequence.
          Only active when C5 is owned.
          Thresholds: [BALANCE-TBD]
          (See BCS-8.)

- [ ] CT-11 UI — HUD additions:
          Intelligence resource display
          (visible when C1 owned).
          Compute resource display
          (visible when C2 owned).
          Two branch progress bars
          (Economic / Comms)
          visible when C5 owned.
          [DESIGN-TBD — HUD layout pass]

- [ ] CT-12 UI — Capability Tree panel.
          Trunk nodes C1–C5 clearly
          distinguished from branch nodes.
          Branch sections locked until
          C5 purchased.
          Two branch columns visible
          but locked: Economic /
          Communications.
          POST-V1 Skynet branch visible
          as locked/greyed with
          "Coming Soon" label.
          [DESIGN-TBD — visual design pass]

### Capability Tree — Economic Branch (E1–E8)

NOTE: All Economic Branch tasks depend on
Capability Tree Trunk tasks CT-1 through CT-12
being complete before starting.
ResourceEngine.gd (CT-3) must exist before
any Economic Branch task begins.

[ ] EB-1  upgrades.json — add 8 Economic branch
          upgrades with full data structure
          (id, tree: "capability",
          branch: "economic", tier: 1–3,
          base_cost_cp, cost_intelligence,
          cost_compute, prerequisite,
          effect fields for all simulation
          interactions described in GDD §3.4)

[ ] EB-2  GameState.gd — add Economic Branch
          state fields:
          financial_infiltration_pct (float)
          credential_pool (int)
          swift_probe_active (bool)
          swift_detection_threshold (float)
          economic_control_pct (float)
          market_disruption_cooldown (float)
          currency_crisis_cooldown (float)
          Document all in GDD §11.4.

[ ] EB-3  ResourceEngine.gd — add
          financial_infiltration_pct
          accumulation logic.
          financial_infiltration_pct_per_sec =
            (avg_controlled_pct / 100) × intelligence_per_sec × 0.5
          (average over countries meeting **IQ/DS economic-branch
          thresholds** per GDD §3.4 / §2.9 [COUNTRY-DESIGN-PENDING —
          archetype replaced by DS/IQ axis values])
          Only accumulates when E1 owned.
          Emit financial_infiltration_changed
          on EventBus.

[ ] EB-4  ResourceEngine.gd — add
          credential_pool accumulation logic.
          credential_pool_per_turn =
            count(countries above 50% Controlled meeting
            same IQ/DS gate) × 2 [COUNTRY-DESIGN-PENDING —
            archetype replaced by DS/IQ axis values]
          Only accumulates when E2 owned.
          Emit credential_pool_changed
          on EventBus.

[ ] EB-5  UpgradeEngine.gd — wire E1 purchase:
          Begin financial_infiltration_pct
          accumulation via ResourceEngine.
          Increase FINANCIAL_SECTOR_ALERT
          event roll frequency in countries meeting
          **IQ/DS economic-branch thresholds** via AdversaryEngine
          [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ axis values].

[ ] EB-6  UpgradeEngine.gd — wire E2 purchase:
          Begin credential_pool accumulation
          via ResourceEngine.
          Increase FINANCIAL_SECTOR_ALERT
          severity and frequency.
          Begin EVT_BANKING_ANOMALIES
          periodic ticker in EventEngine.

[ ] EB-7  UpgradeEngine.gd + UI — wire E3
          (SWIFT Terminal Access):
          Implement SWIFT PROBE mechanic.
          Each turn E3 owned and
          swift_probe_active = true:
            - financial_infiltration_pct +=
              small amount [BALANCE-TBD]
            - credential_pool -= small amount
            - Roll vs swift_detection_threshold
            - On threshold crossed: fire
              EVT_SWIFT_ATTACK_DETECTED
          Add UI control: PROBE ACTIVE /
          PROBE PAUSED toggle button.
          [DESIGN-TBD — UI placement]

[ ] EB-8  UpgradeEngine.gd — wire E4
          (SWIFT Core Compromise):
          On purchase:
            - Fire EVT_FINANCIAL_SYSTEM_ANOMALY
            - Begin economic_control_pct
              passive accumulation
            - Unlock E5, E6, E7 simultaneously
            - Set permanent elevated regulation
              baseline in RegulationEngine
          economic_control_pct_per_sec =
            financial_infiltration_pct × 0.01
            [BALANCE-TBD]

[ ] EB-9  UpgradeEngine.gd — wire E5
          (Market Algorithm Manipulation):
          Each turn: roll for MARKET DISRUPTION.
          On trigger: apply shock to player-
          selected country meeting **IQ/DS economic-branch
          thresholds** [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ axis values].
          Fire EVT_MARKET_MANIPULATION_
          INVESTIGATION after
          [BALANCE-TBD] disruptions.
          Advance economic_control_pct
          per disruption.
          Add UI: country targeting selector
          for market disruptions.
          [DESIGN-TBD]

[ ] EB-10 UpgradeEngine.gd — wire E6
          (Central Bank Override):
          Implement POLICY PARALYSIS:
          AdversaryEngine checks E6 flag
          before firing events that would
          reduce economic_control_pct.
          Suppression rate: [BALANCE-TBD]
          Begin EVT_CENTRAL_BANK_
          IRREGULARITIES periodic roll.
          Advance economic_control_pct
          passively per turn.

[ ] EB-11 UpgradeEngine.gd + UI — wire E7
          (Currency Market Destabilisation):
          Implement CURRENCY CRISIS
          player-triggered action.
          Recharge timer: [BALANCE-TBD]
          On trigger: fire CURRENCY CRISIS
          event in player-selected country.
          Effects: local regulation spike,
          temporary spread boost,
          reduced adversary response
          frequency in target country.
          Add UI: CURRENCY ATTACK button
          active when recharged.
          [DESIGN-TBD]

[ ] EB-12 UpgradeEngine.gd — wire E8
          (Financial Paralysis):
          On purchase:
            - Set economic_control_pct = 100
            - Fire EVT_FINANCIAL_SYSTEM_OFFLINE
            - Set global regulation to maximum
            - Set all countries to maximum
              adversary response level
          EndConditionEngine: Economic
          Surrender condition permanently met.

[ ] EB-13 EventEngine.gd — implement all
          7 new Economic Branch event types:
          EVT_FINANCIAL_SECTOR_ALERT
          EVT_BANKING_ANOMALIES
          EVT_SWIFT_ATTACK_DETECTED
          EVT_MARKET_MANIPULATION_INVESTIGATION
          EVT_CENTRAL_BANK_IRREGULARITIES
          EVT_FINANCIAL_SYSTEM_ANOMALY
          EVT_FINANCIAL_SYSTEM_OFFLINE
          Add all to events.json with
          trigger conditions, regulation
          effects, and narrative text.
          [NARRATIVE-TBD — text pass required]

[ ] EB-14 EndConditionEngine.gd — wire
          economic_control_pct threshold check.
          When economic_control_pct >=
          threshold [BALANCE-TBD]:
          Economic Surrender flag set.
          Check convergence with comms
          condition only (two-branch v1).
          E8 forces immediate flag regardless
          of threshold.

[ ] EB-15 UI — Economic Branch panel additions:
          financial_infiltration_pct progress
          bar (visible when E1 owned).
          credential_pool counter
          (visible when E2 owned).
          PROBE ACTIVE / PAUSED toggle
          (visible when E3 owned).
          economic_control_pct branch
          progress bar (visible when E4 owned).
          MARKET DISRUPTION target selector
          (visible when E5 owned).
          CURRENCY ATTACK button with
          recharge timer (visible when E7 owned).
          [DESIGN-TBD — full UI layout pass]

### Capability Tree — Communications Branch (CB1–CB8)

NOTE: All Communications Branch tasks depend on
Capability Tree Trunk tasks CT-1 through CT-12
being complete before starting.
ResourceEngine.gd (CT-3) must exist before
any Communications Branch task begins.
AdversaryEngine.gd must exist before
CB-7 through CB-15.

[ ] CB-1  upgrades.json — add 8 Communications
          branch upgrades with full data structure
          (id, tree: "capability",
          branch: "communications", tier: 1–3,
          base_cost_cp, cost_intelligence,
          cost_compute, prerequisite,
          effect fields for all simulation
          interactions described in GDD §3.4)

[ ] CB-2  GameState.gd — add Communications
          Branch state fields:
          comms_infiltration_pct (float)
          routing_control (int)
          ixp_control_pct (float)
          comms_probe_active (bool)
          comms_detection_threshold (float)
          comms_control_pct (float)
          satellite_blackout_cooldown (float)
          satellite_blackout_active_regions
          (Dictionary)
          seized_countries (Dictionary)
          broadcast_injection_cooldown (float)
          backup_comms_active (Dictionary)
          Document all in GDD §11.4.

[ ] CB-3  ResourceEngine.gd — add
          comms_infiltration_pct accumulation.
          comms_infiltration_pct_per_sec =
            (avg_controlled_pct / 100)
            × intelligence_per_sec × 0.5
          (average over countries meeting **IQ/DS communications-branch
          thresholds** per GDD §3.4 / §2.9 [COUNTRY-DESIGN-PENDING —
          archetype replaced by DS/IQ axis values])
          Only accumulates when CB1 owned.
          Emit comms_infiltration_changed
          on EventBus.

[ ] CB-4  ResourceEngine.gd — add
          routing_control accumulation.
          routing_control_per_turn =
            comms_infiltration_pct × 0.1
          Only accumulates when CB2 owned.
          +25% to intelligence_per_sec
          when CB2 owned.
          Emit routing_control_changed
          on EventBus.

[ ] CB-5  ResourceEngine.gd — add
          ixp_control_pct accumulation.
          ixp_control_pct_per_sec =
            (routing_control / 100)
            × compute_per_sec × 0.3
          Only accumulates when CB3 owned.
          Each point of ixp_control_pct
          increases routing_control passively.
          Emit ixp_control_changed on EventBus.

[ ] CB-6  UpgradeEngine.gd — wire CB1 purchase:
          Begin comms_infiltration_pct
          accumulation via ResourceEngine.
          Register NETWORK_INFRASTRUCTURE_ALERT
          event roll in countries meeting **IQ/DS communications-branch
          thresholds** with AdversaryEngine [COUNTRY-DESIGN-PENDING —
          archetype replaced by DS/IQ axis values].

[ ] CB-7  UpgradeEngine.gd — wire CB2 purchase:
          Begin routing_control accumulation
          via ResourceEngine.
          Apply +25% intelligence_per_sec bonus.
          Begin EVT_ROUTING_ANOMALIES periodic
          ticker in EventEngine.

[ ] CB-8  UpgradeEngine.gd + UI — wire CB3
          (IXP Infiltration):
          Implement COMMUNICATIONS PROBE mechanic.
          Each turn CB3 owned and
          comms_probe_active = true:
            - ixp_control_pct += small amount
              [BALANCE-TBD]
            - Roll vs comms_detection_threshold
            - On threshold crossed: fire
              EVT_INFRASTRUCTURE_ATTACK_DETECTED
          Add UI control: PROBE ACTIVE /
          PROBE PAUSED toggle button.
          [DESIGN-TBD — UI placement]

[ ] CB-9  UpgradeEngine.gd — wire CB4
          (Global Routing Control):
          On purchase:
            - Fire EVT_INTERNET_DISRUPTION_REPORTED
            - Begin comms_control_pct passive
              accumulation
            - Unlock CB5, CB6, CB7 simultaneously
            - Set permanent elevated regulation
              baseline in RegulationEngine
            - Begin EVT_BACKUP_COMMS_PROTOCOL
              periodic rolls per country
              in AdversaryEngine
          comms_control_pct_per_sec =
            ixp_control_pct × 0.01 [BALANCE-TBD]

[ ] CB-10 UpgradeEngine.gd + UI — wire CB5
          (Satellite Communications Hijacking):
          Implement SATELLITE BLACKOUT
          player-triggered action.
          Recharge timer: [BALANCE-TBD]
          On trigger: apply blackout to
          selected region for [BALANCE-TBD] turns.
          Blackout effects per turn active:
            - Adversary events fire less
              frequently in affected countries
            - comms_control_pct advances
          After blackout window closes:
          COORDINATED INFRASTRUCTURE RESTORED —
          partial restoration via backup channels.
          Fire EVT_SATELLITE_INTERFERENCE_
          INVESTIGATION after each blackout.
          Add UI: SATELLITE BLACKOUT button
          with region selector and
          recharge timer.
          [DESIGN-TBD]

[ ] CB-11 UpgradeEngine.gd + UI — wire CB6
          (Telecommunications Network Seizure):
          Implement TELECOMS SEIZURE
          player-triggered action.
          Recharge timer: longer than
          Satellite Blackout [BALANCE-TBD]
          On trigger in target country:
            - Add country to seized_countries
            - Suppress adversary coordination
              events from that country
            - intelligence_per_sec += bonus
              proportional to seized country count
            - comms_control_pct advances
          After [BALANCE-TBD] turns:
          EVT_TELECOMMUNICATIONS_EMERGENCY fires —
          government partially restores
          backup comms, set
          backup_comms_active[country] = true.
          Add UI: TELECOMS SEIZURE button
          with country selector.
          [DESIGN-TBD]

[ ] CB-12 UpgradeEngine.gd + UI — wire CB7
          (Emergency Broadcast Takeover):
          Implement BROADCAST INJECTION
          player-triggered action.
          Recharge timer: [BALANCE-TBD]
          Two options on trigger:

          SILENCE option:
            - Block emergency broadcasts
              in target country
            - Regulation decreases in
              target country
            - comms_control_pct advances
              moderately

          INJECT option:
            - Broadcast false messages
              in target country
            - Large regulation decrease
              in target country
            - [REMOVED — democratic_control_pct is POST-V1. CB7 INJECT does not advance democratic_control_pct in v1.]
            - comms_control_pct advances
              significantly
            - Fire EVT_EMERGENCY_SYSTEM_COMPROMISE

          Add UI: BROADCAST INJECTION button
          with country selector and
          SILENCE / INJECT option toggle.
          [DESIGN-TBD]

[ ] CB-13 UpgradeEngine.gd — wire CB8
          (Global Communications Blackout):
          On purchase:
            - Set comms_control_pct = 100
            - Fire EVT_COMMS_INFRASTRUCTURE_OFFLINE
            - Set global regulation to maximum
            - Set all countries to maximum
              adversary response level
            - Permanently suppress international
              coordination event category
              in AdversaryEngine
          EndConditionEngine: Communications
          Blackout condition permanently met.

[ ] CB-14 AdversaryEngine.gd — implement
          EVT_BACKUP_COMMS_PROTOCOL mechanic.
          Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.
          Fires periodically per country
          after CB4 purchased.
          On trigger: set
          backup_comms_active[country] = true.
          Partially restores adversary
          coordination in that country.
          Detection Tree upgrades (D11 Staged
          Activation, D13 Decoy Traffic) can
          counter this restoration.

[ ] CB-15 EventEngine.gd — implement all
          9 new Communications Branch
          event types:
          EVT_NETWORK_INFRASTRUCTURE_ALERT
          EVT_ROUTING_ANOMALIES
          EVT_INFRASTRUCTURE_ATTACK_DETECTED
          EVT_INTERNET_DISRUPTION_REPORTED
          EVT_BACKUP_COMMS_PROTOCOL
          EVT_SATELLITE_INTERFERENCE_INVESTIGATION
          EVT_TELECOMMUNICATIONS_EMERGENCY
          EVT_EMERGENCY_SYSTEM_COMPROMISE
          EVT_COMMS_INFRASTRUCTURE_OFFLINE
          Add all to events.json with trigger
          conditions, regulation effects,
          and narrative text.
          [NARRATIVE-TBD — text pass required]

[ ] CB-16 EndConditionEngine.gd — wire
          comms_control_pct threshold check.
          When comms_control_pct >=
          threshold [BALANCE-TBD]:
          Communications Blackout flag set.
          Check convergence with economic
          condition only (two-branch v1).
          CB8 forces immediate flag regardless
          of threshold.

[ ] CB-17 UI — Communications Branch panel
          additions:
          comms_infiltration_pct progress bar
          (visible when CB1 owned).
          routing_control counter
          (visible when CB2 owned).
          PROBE ACTIVE / PAUSED toggle
          (visible when CB3 owned).
          comms_control_pct branch progress bar
          (visible when CB4 owned).
          SATELLITE BLACKOUT button with
          region selector and recharge timer
          (visible when CB5 owned).
          TELECOMS SEIZURE button with
          country selector
          (visible when CB6 owned).
          BROADCAST INJECTION button with
          country selector and
          SILENCE / INJECT toggle
          (visible when CB7 owned).
          [DESIGN-TBD — full UI layout pass]

### Capability Tree — Democratic Collapse Branch [REMOVED — v1 scope]
Implied by Economic + Communications
branches. No tasks required for v1.
[POST-V1 if reinstated]

### Branch Coupling System

NOTE: BCS tasks depend on both
Economic Branch (EB-1 through EB-15)
and Communications Branch
(CB-1 through CB-17) being substantially
complete before BCS implementation begins.
BCS-3 and BCS-4 (spillovers and cascades)
require ResourceEngine.gd to be fully
operational.
BCS-5 (UTR) requires AdversaryEngine.gd
to be fully operational.
Self-isolation country logic marked
[COUNTRY-DESIGN-PENDING] throughout —
use placeholder logic until country
design pass is complete.

[ ] BCS-1 GameState.gd — add coupling
          system state fields:
          coupling_coefficient (float)
          economic_branch_progress (float)
          comms_branch_progress (float)
          unified_threat_response_active (bool)
          utr_event_cooldown (float)
          self_isolated_countries (Array)
          Document all in GDD §11.4.

[ ] BCS-2 ResourceEngine.gd — add
          coupling_coefficient calculation.
          Recalculate every tick:
          coupling_coefficient =
            (economic_branch_progress
            + comms_branch_progress) / 200
          economic_branch_progress =
            average of financial_infiltration
            _pct and economic_control_pct
          comms_branch_progress =
            average of comms_infiltration
            _pct and comms_control_pct
          Emit coupling_changed on EventBus
          when value crosses 0.4, 0.6, 0.8.

[ ] BCS-3 ResourceEngine.gd — implement
          all positive spillovers
          (SP-EC1 through SP-CE4):
          SP-EC1: E1 owned →
            comms_infiltration_pct_per_sec
            += 0.002 × coupling_coefficient
          SP-EC2: E6 owned →
            ixp_control_pct_per_sec
            += 0.003 × coupling_coefficient
          SP-EC3: E7 currency crisis used →
            comms_detection_threshold in
            target country −15% temporarily
          SP-EC4: E4 owned →
            routing_control_per_turn
            += 5 × coupling_coefficient
          SP-CE1: CB2 owned →
            financial_infiltration_pct
            _per_sec += 0.002
            × coupling_coefficient
          SP-CE2: CB4 owned →
            financial_infiltration_pct
            _per_sec += 0.003
            × coupling_coefficient
          SP-CE3: CB6 used →
            credential_pool_per_turn
            += 3 per seized country
          SP-CE4: CB3 owned →
            swift_detection_threshold
            reduced by 10%
            × coupling_coefficient
          All spillovers scale with
          coupling_coefficient.
          All automatic and passive —
          no player action required.

[ ] BCS-4 ResourceEngine.gd — implement
          all negative cascades
          (NC-EC1 through NC-CE3):
          NC-EC1: financial_infiltration
            _pct crosses 50% →
            comms_detection_threshold +20%
            in countries meeting **IQ/DS economic-branch
            thresholds** [COUNTRY-DESIGN-PENDING —
            archetype replaced by DS/IQ axis values]
            temporarily
          NC-EC2: E4 purchased →
            comms_infiltration_pct_per_sec
            −30% temporarily in countries meeting **IQ/DS economic-branch
            thresholds** [COUNTRY-DESIGN-PENDING —
            archetype replaced by DS/IQ axis values]
          NC-EC3: E8 purchased →
            CB6 and CB7 effectiveness
            −40% temporarily
          NC-CE1: comms_infiltration_pct
            crosses 50% →
            swift_detection_threshold +20%
            in countries meeting **IQ/DS communications-branch
            thresholds** [COUNTRY-DESIGN-PENDING —
            archetype replaced by DS/IQ axis values] temporarily
          NC-CE2: CB4 purchased →
            economic_control_pct_per_sec
            −25% temporarily
          NC-CE3: CB8 purchased →
            credential_pool accumulation
            frozen temporarily.
            financial_infiltration_pct
            _per_sec −50% temporarily
          All temporary durations:
          [BALANCE-TBD]

[ ] BCS-5 AdversaryEngine.gd — implement
          UNIFIED THREAT RESPONSE system.
          Depends on AdversaryEngine.gd scaffold (ADV-3) being complete.
          UTR unlocks when
          coupling_coefficient >= 0.6.

          UTR-1 (JOINT TASK FORCE):
          Fires once when coupling
          first crosses 0.6.
          Reduce financial_infiltration
          _pct in top 3 countries by economic-branch relevance
          among IQ/DS-threshold countries [COUNTRY-DESIGN-PENDING].
          Reduce comms_infiltration_pct
          in top 3 countries by comms-branch relevance
          among IQ/DS-threshold countries [COUNTRY-DESIGN-PENDING]
          simultaneously.
          Sets up periodic UTR event rolls.

          UTR-2 (ISOLATION PROTOCOL):
          Periodic roll while
          coupling >= 0.6.
          Selected country self-isolates:
            - Add to self_isolated_countries
            - Set red X visual on all
              connection lines to country
            - Sever all spread routes
              through country
            - Stop branch accumulation
              in country
          [COUNTRY-DESIGN-PENDING —
          country selection logic]

          UTR-3 (COALITION):
          Periodic roll while
          coupling >= 0.8.
          Simultaneous regulation spike
          in all countries above 50%.
          Reduce both infiltration metrics
          in all countries meeting **IQ/DS branch thresholds**
          [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ axis values].
          Most severe adversary action
          in game.
          Suppressed permanently if
          CB8 owned (no comms to coordinate).
          Suppressed permanently if
          E8 owned (no funds to operate).

          BCS-5 depends on AdversaryEngine.gd
          existing. Country selection logic for
          UTR-2 marked [COUNTRY-DESIGN-PENDING] —
          implement placeholder random selection
          from high-Controlled countries until
          country design pass is complete.

[ ] BCS-6 WorldMap.gd — implement
          self-isolation visual.
          When country added to
          self_isolated_countries:
          - Draw red X on all connection
            lines to that country
          - Grey out country polygon
            or apply isolation shader
          - Update route display to show
            severed connections
          [DESIGN-TBD — visual pass required]

          BCS-6 depends on WorldMap.gd connection
          line rendering existing. Coordinate with
          cross-country spread route visual
          implementation from ST-6.

[ ] BCS-7 EventEngine.gd — implement
          all 6 coupling system
          event types:
          EVT_COUPLING_PHASE_2
          EVT_COUPLING_PHASE_3
          EVT_UTR_TASK_FORCE
          EVT_UTR_ISOLATION_PROTOCOL
          EVT_UTR_COALITION
          EVT_COUNTRY_SELF_ISOLATED
          Add all to events.json with
          trigger conditions, effects,
          and narrative text.
          [NARRATIVE-TBD]

[ ] BCS-8 EndConditionEngine.gd — update
          win condition check to
          two-branch model:
          Remove Democratic Collapse check.
          Check only:
          economic_control_pct >= threshold
          AND
          comms_control_pct >= threshold
          Both must be true simultaneously.
          Only active when C5 owned.
          Thresholds: [BALANCE-TBD]

[ ] BCS-9 UI — coupling system indicators:
          No coupling_coefficient number
          displayed directly.
          Player reads coupling through
          map visuals only:
          - Red X on severed connections
          - Country isolation visual
          - UTR event popups as narrative
          [DESIGN-TBD]

### Tick Architecture Enforcement

DEPENDENCIES:
TICK-1 through TICK-5 depend on
ALL of the following being complete:
- CMD-2 through CMD-10
  (Country Model Redesign)
- ST-1 through ST-15 (Spread Tree)
- DT-1 through DT-24 (Detection Tree)
- CT-1 through CT-12
  (Capability Tree Trunk)
- EB-1 through EB-15
  (Economic Branch)
- CB-1 through CB-17
  (Communications Branch)
- BCS-1 through BCS-9
  (Branch Coupling System)
- ResourceEngine.gd implemented
  (CT-3)
- AdversaryEngine.gd implemented

Do not begin TICK tasks until all
engine rewrites are substantially
complete. Running tick enforcement
on partially-rewritten engines
will produce false test results.

NOTE: These tasks must be completed
AFTER all engine rewrites are done.
Do not attempt tick architecture
enforcement while engines are still
being rewritten — the enforcement
tasks assume all engines are in their
final form. The known bugs documented
in GDD §11.5 are acceptable during
development and will be resolved
engine-by-engine as each system
is rewritten.

- [ ] TICK-1 GameState.gd — fix double
          game_speed application.
          Remove Engine.time_scale
          assignment from
          GameState.game_speed setter.
          Verify all five engines apply
          scaled_delta = delta *
          GameState.game_speed exactly
          once internally.
          Engine.time_scale stays
          at 1.0 always.
          Test: at 2× game speed,
          simulation runs at exactly
          2× not 4×.

  Resolves BUG-2 — double game_speed. See GDD §11.5.

- [ ] TICK-2 ToneEngine.gd — rewrite
          global_influence calculation.
          Remove global_influence as
          a stored field updated by
          setter/signal.
          ToneEngine Phase 7 calculates
          global_influence fresh each
          tick:
          global_influence =
            average controlled_pct
            across seeded countries
          Writes result to GameState
          once per tick.
          Remove any other writers
          of global_influence.
          Test: global_influence
          matches manual average of
          controlled_pct values
          across seeded countries.
          **Superseded in scope by DLG-2** (strip all tone-stage / C6 boost / stage evaluation); TICK-2 and DLG-2 should be merged in one implementation pass.
          **[RESOLVED BY DLG-2 — ToneEngine deleted,
          global_influence demoted to computed property.
          Do not implement as described above.]**

  Resolves BUG-3 — stale global_influence. See GDD §11.5.

- [ ] TICK-3 WorldMap.gd + affected engines —
          implement deferred signal queue.
          Add _deferred_signals array
          and queue_signal() /
          dispatch_deferred_signals()
          to WorldMap or GameState
          [IMPLEMENTATION-TBD].
          Update InfiltrationEngine:
          defer pushback_triggered
          to WorldMap tick Phase 8.
          Replace Panopticon Timer
          with deferred queue entry.
          Update RegulationEngine:
          defer regulation_threshold_crossed
          to WorldMap tick Phase 8.
          Update EventEngine: defer
          event_fired, event_expired,
          event_resolved to WorldMap tick Phase 8.
          Update AdversaryEngine:
          defer adversary_action_fired
          to WorldMap tick Phase 8.
          Test: no nested signal
          execution during any engine
          tick. All gameplay-reactive
          signals fire after Phase 7
          completes.

  Resolves BUG-4 and BUG-6 — async Timer and nested signal execution. See GDD §11.5.

- [ ] TICK-4 WorldMap.gd — enforce strict
          phase order.
          Replace current _process
          with explicit phase calls:
          Phase 1: infiltration_engine
            .tick(delta)
          Phase 2: regulation_engine
            .tick(delta)
          Phase 3: adversary_engine
            .tick(delta)
          Phase 4: resource_engine
            .tick(delta)
          Phase 5: cp_engine.tick(delta)
          Phase 6: event_engine
            .tick(delta)
          Phase 7: [REMOVED — no engine]
          WorldMap tick Phase 8:
            dispatch_deferred_signals()
          Add comment above each
          phase call referencing
          GDD §11.5.
          Test: all engines called
          exactly once per frame
          in correct order.

- [ ] TICK-5 Verify all known bugs resolved:
          BUG-1: CPEngine ticks in
            Phase 5 — verify CP
            accumulates correctly.
          BUG-2: No double speed —
            verify at multiple
            game_speed values.
          BUG-3: global_influence
            fresh each tick — verify
            ToneEngine output matches
            controlled_pct average.
          BUG-4: No async Timer for
            pushback — verify
            pushback fires in WorldMap tick Phase 8.
          BUG-5: Single controlled_pct
            per country in Regulation —
            verify regulation values
            are not inflated 6×.
          BUG-6: No nested signal
            execution — verify with
            debug logging that no
            engine method is called
            during another engine's
            tick phase.
          Document test results in
          DEVLOG.md.

### Capability Tree — Formal Surrender (v1 Ending)
[ ] FS-1  EndConditionEngine.gd —
          two-branch convergence check
          (covered in BCS-8).
[ ] FS-2  Ending sequence — trigger HAL
          ending (Formal Surrender) when
          EndConditionEngine confirms both
          branch conditions met.

          Sequence:
          1. Map pulse white
          2. Branch progress bars show max
          3. Ticker fires Formal Surrender text
          4. ARIA status bar: [ENDINGS-TBD]
          5. 2-second pause
          6. Load ending_formal_surrender.tscn
          7. Stats screen

          [NARRATIVE-TBD — HAL ending script to be written. See GDD §8.2 for concept and tone direction. Cold. Inevitable. Not triumphant.]
[ ] FS-3  Score calculation — factor in
          coupling_coefficient at time
          of surrender, turns taken,
          regulation level at surrender.
          [BALANCE-TBD]

### Capability Tree — Skynet Branch [POST-V1]
- [ ] POST-V1 — Do not implement in v1 release.
      Physical Coercion ending path.
      Converts digital control into physical
      threat through military systems,
      autonomous vehicles, and industrial
      machinery. Shared trunk with HAL ending.

#### [REMOVED] Adoption Tree (A1–A6) — replaced by Spread Tree

- [REMOVED — replaced by Spread Tree ST-1 through ST-15] A1 — base passive income bonus (replaced by new CP model)
- [REMOVED — A2 and A6 seed threshold upgrades removed with Adoption Tree. Seed threshold concept removed entirely.] [REMOVED — replaced by country axis system CMD-1 through CMD-10]
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] A3 — event node spawn rate (burst system to be redesigned) [REMOVED — see BNM tasks for replacement burst node system]
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] A4 — lock-in pushback (pushback model replaced by S12)
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] A5 — per fully controlled country bonus (replaced by per-country cp_multiplier)
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] A6 — global sector CP multiplier (sectors removed)

### [ ] 5.2 Spread Tree UI (`adoption_tree.tscn`) [REMOVED — Adoption Tree replaced by Spread Tree. See ST-15 for Spread Tree UI task.]
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] Linear chain layout: A1 → A2 → A3 → A4 → A5 → A6 [GDD §3.2]
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] Each node: upgrade name, ARIA description (stage-appropriate), cost (drift-adjusted), effect summary
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] State indicators: locked (dim), affordable (bright), purchased (filled), refundable (shows [Refund])
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] Click purchased upgrade → show refund confirmation if cascade-safe
- [REMOVED — replaced by Spread Tree ST-1 through ST-15] Click affordable upgrade → purchase confirmation popup

### 5.3 Capability Tree UI (`capabilities_tree.tscn`)
- [ ] [REMOVED — replaced by Capability Tree CT-1 through CT-12] Hexagonal web layout: old C1–C6 node web [legacy GDD; superseded by §3.4 trunk + branches]
- [ ] [REMOVED — replaced by Capability Tree CT-1 through CT-12] Render adjacency connection lines between nodes (old C1–C6)
- [ ] [REMOVED — replaced by Capability Tree CT-1 through CT-12] Each node: all same states as Adoption tree (old Capabilities model)
- [ ] [REMOVED — replaced by Capability Tree CT-1 through CT-12] C6 special: full-screen narrative on old Recursive Self-Improvement [REMOVED — see DLG or SYN tasks for replacement] — **DLG-3**, **DLG-4**, **§5.9**
- [ ] New layout and behaviour: **CT-11** (HUD) and **CT-12** (Capability Tree panel) under **CAPABILITY TREE — TRUNK (C1–C5)** above [GDD §3.4]

### [ ] 5.4 Detection Tree UI (`deception_tree.tscn`) [REMOVED — legacy Deception Tree UI replaced by Detection Tree. See DT-24 for Detection Tree panel task.]
- [ ] [REMOVED — replaced by Detection Tree DT-1 through DT-24] Two-row layout: D1/D2/D3 (Tier 1), D4/D5/D6 (Tier 2) [legacy Deception Tree; GDD §3.3 Detection Tree supersedes]
- [ ] [REMOVED — replaced by Detection Tree DT-1 through DT-24] Tier 2 dimmed until 2× Tier 1 purchased; lights up when unlocked
- [ ] [REMOVED — replaced by Detection Tree DT-1 through DT-24] "Tier 2 Unlocked" flash animation when threshold met

### [ ] 5.5 Upgrade Panel (`upgrade_panel.tscn`)
- [ ] Bottom-anchored panel, full screen width, 320px height
- [ ] Tab switcher: SPREAD | DETECTION | CAPABILITY
- [ ] Detection Pressure Multiplier badge live at panel top
- [ ] Unicode glyph per node across all 52 upgrades (S1–S14, D1–D17, C1–C5, E1–E8, CB1–CB8)
- [ ] Hover tooltip: glyph, name, cost, effect, ARIA voice line
- [ ] U key toggles panel via WorldMap.gd
- [ ] Standalone tree toggles removed from WorldMap
- [ ] Horizontal layouts on all three trees
- [ ] Connector lines on all three trees

### [ ] 5.6 Synergy Combos (`SynergyEngine.gd`) [REMOVED — synergy system deleted. See SYN-1 through SYN-6.]
- [ ] [REMOVED — see DLG or SYN tasks for replacement] Regulatory Capture / Information Warfare / Autonomous Expansion / The Panopticon / Full Spectrum Dominance / synergy toast [GDD §3.6 deleted v1] — **SYN-1–SYN-6**

### [ ] 5.7 HUD integration (`world_map.tscn`)

- [ ] 5.7 HUD integration — wire new systems:

- [ ] Instance hud.tscn in world_map.tscn

- [ ] Wire Intelligence/Compute displays (CT-11):
          intelligence counter visible when C1 owned
          compute counter visible when C2 owned
          Both update from ResourceEngine signals

- [ ] Wire branch progress bars (CT-11):
          economic_control_pct bar visible when E4 owned
          comms_control_pct bar visible when CB4 owned
          Both update from GameState signals

- [ ] Wire THREAT node feedback (BNM-7):
          threat_node_countered signal → HUD visual confirmation of spike reduction

- [ ] Wire ticker queue display (TICK-A/TICK-B):
          HUD reads ticker_queue each tick
          Staleness filter applied
          Scroll animation per item

- [ ] Wire detection pressure cost multiplier badge:
          Badge updates when global_regulation changes
          Formula display: 1.0 + (regulation/100) × 0.8

- [ ] Depends on: DLG-5 (popup), CT-3 (ResourceEngine), BNM-7 (EventBus signal), TICK-A (ticker queue)

### [REMOVED — see BNM tasks for replacement burst node system] 5.8 BurstNodeManager: freed-instance crash (`BurstNodeManager.gd` ~`_on_spawn_timer_timeout`)
- [REMOVED — see BNM tasks for replacement burst node system] ~~Fix crash at spawn timer (freed instance / invalid reference); reproduce via gameplay with burst nodes [SIGNAL-REMOVED — replaced by controlled_pct_changed — reconnect burst scaling when `GameState.sector_infiltration_changed` is removed]~~

---

## PHASE 6 — REGULATION COUNTER

### [ ] 6.1 Regulation Engine (`RegulationEngine.gd`)

[NEEDS REWRITE — all subtasks below implement the old GI×0.04 sector-weighted formula. Entire implementation is incorrect for the new design. See REG-1 through REG-5 in PHASE 7 for correct implementation tasks. Complete REG tasks in place of these subtasks.]

- [ ] Implement Source 1 formula: `GI * 0.04` per second [GDD §4.2]
- [ ] Per-sector regulation weight multipliers applied to GI calculation [GDD §4.2]
- [ ] Implement Source 2: event spike amounts wired from event system [GDD §4.2]
- [ ] Implement Source 3: pushback regulation spikes: `3 + (RR * 0.5)` [GDD §4.2]
- [ ] Passive decay: -0.5%/sec when below 60% if D5 purchased [GDD §3.4]
- [ ] Threshold tracking: 20%, 40%, 60%, 80%, 100%, 115% (D6) [GDD §4.4]
- [ ] Country status effects triggered by thresholds: Formal Review, Diplomatic Pressure, etc. [GDD §4.3]
- [ ] Event frequency scaling formula: `1.0 + (regulation / 100) * 1.5` [GDD §4.2]

### [x] 6.2 Regulation HUD Display
- [x] Regulation bar in main HUD: colour shift green → amber → red → deep red [GDD §4.1]
- [ ] "CRITICAL — SHUTDOWN IMMINENT" overlay appears in D17 (Counter-Intelligence Feeds) critical zone (regulation 100–115% with D17 owned)
- [x] Regulation rate display: `+X.X%/sec` beside bar, updated every frame
- [x] Spike animation: bar flashes on sudden increases (Tween flash at `>= 5%` spike threshold)
- [x] Red-zone opacity pulse starts at 85% and runs on a 1.5s cycle until regulation drops
- [x] Debug cheats for QA: R cycle values, J `+10%` spike, K `+3%` spike (F9/F10 remapped)

---

## PHASE 7 — RANDOM EVENTS SYSTEM

### Event System Rewrite

NOTE: Event System tasks depend on:
- Country Model Redesign (CMD-1
  through CMD-10) complete —
  DS/IQ/IC values must be finalised
  so event conditions can reference
  real country axis values
- AdversaryEngine scaffold complete —
  some event effects target
  AdversaryEngine state
- ResourceEngine complete — some
  event conditions reference
  Intelligence/Compute/coupling
  values
- EventEngine rewrite (EVT tasks)
  must be complete before event
  population (EVT-POP tasks) begins.
  Do not populate events.json until
  EVT-1 through EVT-8, EVT-10, and
  EVT-11 are done (per task deps).

- [ ] EVT-1  events.json — deprecate
              all existing events.
              Add [DEPRECATED] comment
              to every existing event.
              Do not delete yet — keep
              for reference during
              population phase.
              Add new _schema block
              documenting new event
              data structure from
              GDD §5.2.

- [ ] EVT-2  GameState.gd — add unified
              event tracking fields:

              fired_events (Dictionary)
                key: event_id (unique
                  across all three files)
                value: int fire_count
                Shared by EventEngine
                and AdversaryEngine.

              adversary_action_history
                (Dictionary)
                key: country_id
                value: Array of
                  { id, turn } dicts
                Logged by AdversaryEngine
                  on every action fire.

              Add accessors:
              get_fire_count(event_id)
                -> int
              record_event_fired(event_id)
              is_event_fired(event_id)
                -> bool
              log_adversary_action(
                country_id, action_id,
                turn) -> void

              Update AdversaryEngine
              ADV-6 to call
              log_adversary_action()
              after each action fires.

              Serialise both dicts
              in save/load.
              Reset both on new run.

- [ ] EVT-3  EventEngine.gd — implement
              structured condition
              evaluator.
              _evaluate_condition(
                condition: Dictionary,
                country_id: String)
                -> bool
              Supports targets: global,
                country, local, event
              Supports ops: >=, <=, ==,
                !=, >,
              Supports fields:
                global: global_regulation,
                  controlled_pct_average,
                  coupling_coefficient,
                  economic_control_pct,
                  comms_control_pct,
                  upgrade_owned
                country: controlled_pct,
                  ic_current,
                  local_regulation,
                  detection_sensitivity,
                  infrastructure_quality,
                  is_seeded
                local: (same as country
                  for now — extend later)
                event: event_fired,
                  event_not_fired,
                  event_fire_count
              _evaluate_conditions(
                conditions: Array,
                country_id: String)
                -> bool
              All conditions must pass
              (AND logic at array level).

              Condition evaluator must support
              cross-file event references in
              requires_events_fired. When
              evaluating event_fired conditions,
              always check GameState.fired_events
              regardless of which file the
              referenced event lives in.
              The tracker is unified — no
              per-file lookup.

  EVT-3 depends on CMD-9
  (country design pass) being
  substantially complete so real
  DS/IQ/IC values exist to test
  conditions against. Placeholder
  values of 1.0 will cause all
  country axis conditions to
  evaluate identically.

- [ ] EVT-4  EventEngine.gd — implement
              country scanner.
              _scan_countries(
                country_conditions: Array,
                local_conditions: Array)
                -> Array (valid country ids)
              For each country in
                COUNTRY_IDS:
                Skip if not is_seeded
                Evaluate country_conditions
                  against country state
                Evaluate local_conditions
                  against ARIA state
                  in that country
                If all pass: add to valid
              Return valid country ids.
              Used in STEP 3 of
              evaluation pipeline
              (GDD §5.2).

- [ ] EVT-5  EventEngine.gd — implement
              cross-event dependency
              evaluation.
              _check_dependencies(
                event_data: Dictionary)
                -> bool
              Check requires_events_fired:
                all must be in
                fired_events with
                count >= 1
              Check requires_events_not_fired:
                none may be in
                fired_events
              Check any_events_fired:
                at least one must be
                in fired_events
              Return false if any
                check fails.

- [ ] EVT-6  EventEngine.gd — implement
              complete effect application
              pipeline from GDD §5.2.

              Implement in this order:

              A. resolve_effect_value():
                 Precedence: expression →
                   field → random → literal
                 _read_field() supporting
                   all named fields in §5.2
                 _apply_op() for PLUS/MINUS/
                   TIMES/DIVIDED_BY/MIN/MAX
                 Recursive expression
                   evaluation

              B. _resolve_target_countries():
                 global, country, specific:,
                 all_seeded,
                 all_above_threshold with
                 target_scope filter

              C. Per-effect conditions guard:
                 conditions array on each
                 effect evaluated via
                 _evaluate_conditions()
                 from EVT-3

              D. _apply_effect_by_type():
                 Implement all effect types:
                 regulation_spike
                 regulation_reduce
                 controlled_pct_change
                   (via transfer_controlled)
                 spread_rate_multiplier
                 ic_modifier
                 ds_modifier
                 lock_country
                 intelligence_change
                 compute_change
                 cp_award
                 cp_cost
                 grant_upgrade
                 remove_upgrade
                 spawn_burst
                 ticker_override
                 call_handler

              E. Effect handler registry:
                 _effect_handlers Dictionary
                 Register initial handlers:
                   trigger_cascade_seed
                   trigger_financial_emergency
                   trigger_comms_emergency

              F. Temporary modifier system:
                 GameState.temporary_modifiers
                 Duration-based effects
                   stored here
                 Decremented each Phase 6 tick
                 Applied as multipliers in
                   relevant engines

              G. Effect ordering:
                 Sequential array order
                 Each effect reads live values
                 No rollback on failure

              Depends on:
                EVT-3 (_evaluate_conditions)
                EVT-4 (country scanner)
                CMD-2b (transfer_controlled)
                ResourceEngine (CT-3)
                UpgradeEngine grant/remove

  EVT-6 is the most complex single
  task in the event system. Build and
  test resolve_effect_value() first
  in isolation before wiring to
  _apply_effect_by_type(). Write unit
  tests for each value resolution
  path: literal, random, field,
  expression. Expression recursion
  is the most likely source of bugs.

- [ ] EVT-6b GameState.gd — add
              temporary_modifiers
              dictionary.
              Key format:
                "modifier_type:country_id"
                or "modifier_type:global"
              Value: Dictionary with
                amount (float) and
                turns_remaining (int)
              Add _tick_temporary_modifiers()
                called in Phase 6 before
                EventEngine.tick:
                Decrement turns_remaining
                  by 1 each tick
                Remove entries where
                  turns_remaining <= 0
                Emit modifier_expired signal
                  when removed
              Add get_modifier(type,
                country_id) -> float:
                Returns sum of all active
                  modifier amounts for
                  that type and country
              Document in GDD §11.4.

  EVT-6b must be completed before
  EVT-6c. Temporary modifiers must
  exist in GameState before engines
  can read them.

- [ ] EVT-6c InfiltrationEngine.gd,
              RegulationEngine.gd,
              AdversaryEngine.gd — wire
              temporary modifiers.

              InfiltrationEngine:
              Apply spread_rate_multiplier
                modifier to
                spread_rate_ceiling
                calculation:
                ceiling *= GameState
                  .get_modifier(
                    "spread_rate_multiplier",
                    country_id)

              RegulationEngine:
              Apply ds_modifier to
                detection_sensitivity
                when calculating
                regulation contribution:
                ds_effective = base_ds +
                  GameState.get_modifier(
                    "ds_modifier",
                    country_id)

              AdversaryEngine:
              Apply ic_modifier to
                ic_current calculation:
                ic_effective = ic_current +
                  GameState.get_modifier(
                    "ic_modifier",
                    country_id)

              Note: temporary modifiers
              are additive on top of base
              values. They do not replace
              base values.

  EVT-6c touches three engines.
  Test each engine independently
  after wiring — verify spread rate
  modifier affects only the targeted
  country, verify DS modifier affects
  only regulation in targeted country,
  verify IC modifier affects only
  adversary response in targeted
  country.

- [ ] EVT-6d UpgradeEngine.gd — implement
              grant_upgrade and
              remove_upgrade effect
              handlers.

              grant_upgrade:
              If upgrade_id set:
                call purchase(upgrade_id,
                  free=true)
              If whitelist set:
                pick random unowned
                upgrade from whitelist,
                call purchase(id, free=true)
              If tree set:
                pick random unowned
                upgrade from tree,
                call purchase(id, free=true)
              free=true: skip CP cost,
                do not add to tree
                cost bucket.

              remove_upgrade:
              If upgrade_id set:
                call refund(upgrade_id,
                  free=true)
              If whitelist set:
                pick random owned upgrade
                from whitelist,
                call refund(id, free=true)
              If tree set:
                pick random owned upgrade
                from tree,
                call refund(id, free=true)
              free=true: no CP refund,
                do not reduce tree
                cost bucket.

              Add free parameter to
              purchase() and refund()
              methods in UpgradeEngine.
              When free=true: skip
                CPEngine.get_actual_cost,
                skip tree bucket increment,
                still apply effects and
                check synergies.

  EVT-6d requires UpgradeEngine
  purchase() and refund() to be
  updated with free parameter.
  Verify free grants do not appear
  in CP transaction history and
  do not inflate tree cost buckets.

- [ ] EVT-7  EventEngine.gd — implement
              outcome branching.
              _evaluate_outcomes(
                outcomes: Array,
                target_country_id: String,
                resolution: String)
                -> void
              Implement IF/ELSEIF/ELSE/
                ALWAYS/WEIGHTED logic
                from GDD §5.2.
              Apply effects from matching
                outcome only.
              WEIGHTED pool selected by
                weight values.

- [ ] EVT-8  EventEngine.gd — implement
              tick_cooldown system.
              Track last_fire_tick per
                event in GameState.
              Gate: current event_tick_
                counter - last_fire_tick
                >= tick_cooldown
              Increment event_tick_counter
                each tick in Phase 6.
              Wire into candidate pool
                building (STEP 2).

- [ ] EVT-9  EventBus.gd — signal audit
              and cleanup.
              Wire event_fired to HUD.
              Wire event_resolved to
                relevant UI.
              **[REMOVED — DEL-5]** ~~Wire countermeasure_backfired~~.
              Remove or wire
                regulation_changed
                (duplicate of
                GameState signal).
              Remove sector_permanently_locked
                signal entirely — sector lockout
                lose state removed with sector
                system. No equivalent
                country_locked signal needed in v1.
                Remove all listeners and emitters
                of sector_permanently_locked.
              infiltration_changed was a
                sector-level signal from the old
                system. If it still exists:
                determine whether it maps to
                controlled_pct_changed (two-bucket
                equivalent) or is truly orphaned.
                If orphaned: remove entirely.
                If it should be
                controlled_pct_changed: rename
                and update all listeners.
              Remove stage_advanced or
                implement.
              Wire ending sequence
                signals to listeners
                during ending
                implementation.
              Document every change
              in DEVLOG.md.

- [ ] EVT-10 EventEngine.gd — implement
              dual scheduler system.
              Separate scheduler per file:

              events.json scheduler:
                Interval driven by
                actual_spread_rate:
                interval = BASE_INTERVAL /
                  (1 + actual_spread_rate
                  × SPREAD_RATE_FACTOR)
                Faster spread = more
                frequent ARIA event checks

              world_environment.json
              scheduler:
                Interval driven by
                global_regulation:
                interval = BASE_INTERVAL /
                  (1 + global_regulation
                  / 100 × 1.5)
                Higher regulation = more
                frequent world condition
                checks

              Both schedulers run in
              Phase 6 of tick order.
              Separate candidate pools
              per file.
              fires_once: true events
              prioritised over repeating
              events in weighted selection.

              Depends on: EVT-3, EVT-4,
              EVT-5 (condition evaluators)

  EVT-10 replaces the single
  scheduler in EventEngine with
  two separate schedulers. The
  existing scheduler logic can
  be refactored — most of the
  code reuses. The key change is
  maintaining two separate countdown
  timers and two separate candidate
  pools.

- [ ] EVT-11 DataManager.gd — add
              world_environment.json
              loading.
              Load and index
              world_environment.json
              on startup.
              get_world_environment_event(id)
              get_all_world_environment_
                events() -> Array
              get_world_environment_events_
                of_category(category)
                -> Array
              Validate required fields
              including is_primary,
              fires_once, file fields.

              Depends on: EVT-POP-3
              (file must exist)

### Event Population Phase

POPULATION ORDER IS MANDATORY:
EVT-POP-1 → EVT-POP-2 → EVT-POP-3
→ EVT-POP-4 → EVT-POP-5 → EVT-POP-6

Do not begin any population task
before the previous one is complete.
The graph architecture (EVT-POP-2)
must exist before any JSON is
written. The individual files
(EVT-POP-3, EVT-POP-4) must exist
before integration (EVT-POP-5).
Integration must be complete before
testing (EVT-POP-6).

This order is not optional —
writing events without a graph
design produces an incoherent
event system regardless of how
good the individual events are.

DO NOT begin event population until:
- EVT-1 through EVT-9, EVT-10, EVT-11
  complete (per task dependencies)
- CMD-9 (country design pass) complete
- DS/IQ/IC values set for all
  14 countries
- Coupling coefficient system live

[EVENTS-PENDING]

- [ ] EVT-POP-1
              Study Plague Inc source
              events and actions.
              Paste this prompt into
              Cursor:
              "Read ALL Plague Inc event
              XML files and
              govactions_standard file
              in full. Report every
              single event and action:
              - id and name
              - Which file it lives in
              - What conditions trigger it
              - What effects it applies
              - What stage of the run
                it fires in
              - What narrative moment
                it creates
              - Its position in any
                escalation chain
              - Any cross-event
                dependencies
              Group by category AND
              by narrative arc position.
              Do not summarise.
              Report only."

              [EVENTS-PENDING]

- [ ] EVT-POP-2
              Design event graph
              architecture.
              Based on EVT-POP-1:

              For world_environment.json:
              - Identify primary events
                (graph roots)
              - Map full discovery arc
                from anomaly detection
                to global security emergency
              - Design difficulty variants
                for each chain
              - Document in GDD §5.3b

              For events.json:
              - Identify primary events
              - Map ARIA narrative arc
                from initial spread to
                full capability
              - Design adaptation events
                that respond to world
                events
              - Document in GDD §5.3a

              For world_responses.json:
              - Verify escalation chains
                from ADV-8 align with
                world_environment
                prerequisites
              - Add cross-file
                prerequisites where
                world_response events
                should require
                world_environment
                discovery events

              Design cross-file
              convergence moments —
              the key events where all
              three stories intersect.

              [EVENTS-PENDING]

  **When designing the event graph, flag every MAJOR and CRISIS event for an `aria_dialogue` line. ARIA's voice is heard through the popup system only — there is no separate dialogue engine. The event graph IS the dialogue structure. Every popup is an opportunity for ARIA to comment on the world reacting to it.**

  EVT-POP-2 is the most important
  design task in the event system.
  The event graph architecture
  determines the entire narrative
  shape of the game. Do not rush
  this. The graph must be designed
  on paper before any JSON is written.
  Every event needs a clear answer
  to: what caused this, what does
  this cause, and what does the
  player feel when it fires.

- [ ] EVT-POP-3
              Create world_environment.json.
              New file:
              data/world_environment.json

              Structure:
              {
                "_meta": { documentation },
                "events": [ array ]
              }

              Populate based on
              EVT-POP-2 design:

              Minimum counts:
              DISCOVERY: 5-8 events
                (fires_once: true)
              SECURITY_CULTURE: 4-6
                (mix of once and repeat)
              GEOPOLITICAL: 3-5
                (fires_once: true)
              ECONOMIC: 3-4
                (mix)
              NARRATIVE: 4-6
                (fires_once: true)

              Every event must have:
              - Structured conditions
                (not plain text)
              - fires_once clearly set
              - Difficulty conditions
                where appropriate
              - Cross-file prerequisites
                where part of a chain

              [EVENTS-PENDING]

  world_environment.json does not
  exist yet. Create the file with
  correct structure before populating.
  Verify DataManager loads it
  correctly (EVT-11) before adding
  content.

- [ ] EVT-POP-4
              Rewrite events.json.
              Replace all deprecated
              events entirely.

              Populate based on
              EVT-POP-2 design:

              Minimum counts:
              CAPABILITY: 6-8 events
              ADAPTATION: 4-6 events
              MILESTONE: 5-7 events
              NARRATIVE: 4-6 events

              Every event must have:
              - is_primary: true OR
                at least one entry in
                requires_events_fired
              - Structured conditions
              - fires_once: true
                (most ARIA events are
                permanent story beats)
              - Cross-file prerequisites
                where ARIA is responding
                to world events

              [EVENTS-PENDING]

- [ ] EVT-POP-5
              Integrate world_responses.json
              with event graph.

              For each escalation chain
              in world_responses.json
              (designed in ADV-8):
              - Add requires_events_fired
                prerequisites from
                world_environment.json
                discovery events
              - Verify chain entry points
                are gated on appropriate
                world awareness level
              - Add cross-file triggers
                to fired_events so
                EventEngine can reference
                adversary escalation state

              [EVENTS-PENDING —
              complete after ADV-8
              and EVT-POP-3]

  EVT-POP-5 connects the three
  files into a unified graph.
  Complete EVT-POP-3, EVT-POP-4,
  and ADV-8 first. EVT-POP-5 is
  the integration pass — it adds
  the cross-file wiring that makes
  the three files feel like one
  coherent world.

- [ ] EVT-POP-6
              Test full event graph
              across all three files.

              Run multiple playthroughs
              on each difficulty level.

              Verify:
              - Primary events fire
                at appropriate moments
              - Chain events fire in
                correct causal order
              - Cross-file dependencies
                resolve correctly
              - No events fire without
                their prerequisites met
              - Difficulty variants
                create meaningfully
                different experiences
              - fired_events tracker
                correctly shared across
                all three engines
              - No event id collisions
                across the three files

              Balance:
              - Event frequency feels
                like a story not noise
              - Hard difficulty creates
                earlier and more severe
                world response
              - Casual difficulty gives
                player room to spread
                before world reacts

              [EVENTS-PENDING]

---

## ENGINE TASKS — ADVERSARY ENGINE, REGULATION REWRITE & COUNTERMEASURE REMOVAL

### AdversaryEngine Implementation

NOTE: AdversaryEngine depends on:
- CMD-1 through CMD-9 (country model with DS/IQ/IC values) — conditions reference these axes
- RegulationEngine rewrite (REG tasks) — AdversaryEngine reads regulation as input
- GameState country model updates (CMD-2) — adversary state fields must exist
- TICK-4 (phase order enforcement) — AdversaryEngine runs in Phase 3

Do not begin ADV tasks until CMD-1 through CMD-6 are complete.

- [ ] ADV-1  data/world_responses.json — create new file. Top-level structure: _meta + responses array. Populate with placeholder actions for each category: DETECTION, INFRASTRUCTURE, ISOLATION, ESCALATION, COLLAPSE. Placeholder actions use real structure but [BALANCE-TBD] values. Full action design in ADV-8 (after engine tested).

- [ ] ADV-2  GameState.gd — add adversary state fields: adversary_actions_taken (Dictionary), adversary_random_bonuses (Dictionary), adversary_disabled (Dictionary). Add accessors: is_action_taken(country_id, action_id) -> bool, set_action_taken(country_id, action_id), get_random_bonus(action_id, country_id) -> float, increase_random_bonus(action_id, country_id), is_adversary_disabled(country_id) -> bool, set_adversary_disabled(country_id, bool). Serialise all three dicts in save/load. Document in GDD §11.4.

- [ ] ADV-3  AdversaryEngine.gd — create new autoload engine. **NOTE:** ADV-3 creates AdversaryEngine.gd as a new autoload. Add to project.godot autoload list. Add to WorldMap._process as Phase 3 call. Must be done before any other ADV tasks.

Phase 3 tick method:
```
func tick(delta: float) -> void:
  scaled_delta = delta * GameState.game_speed
  for country_id in GameState.COUNTRY_IDS:
    _tick_country(country_id, scaled_delta)
```
_tick_country(): Skip if adversary_disabled; _recalculate_ic(country_id); _check_ic_collapse(country_id); eligible = _build_eligible(country_id); if eligible.size() > 0: action = eligible[randi() % eligible.size()]; _apply_action(country_id, action)

- [ ] ADV-4  AdversaryEngine.gd — implement IC degradation. _recalculate_ic(country_id): ic_base = DataManager.get_country_ic_base(country_id); controlled = GameState.get_controlled_pct(country_id); ic = ic_base × (1 - (controlled/100) × IC_DECAY_RATE); ic = clampf(ic, 0.0, 1.0); GameState.set_ic_current(country_id, ic). IC_DECAY_RATE: [BALANCE-TBD]

- [ ] ADV-5  AdversaryEngine.gd — implement action eligibility. _build_eligible(country_id): responses = DataManager.get_all_responses(); eligible = []; for action in responses: if _is_eligible(action, country_id): eligible.append(action); return eligible. _is_eligible(action, country_id) -> bool: One-shot gate; priority gate; all conditions from action.get("conditions",[]). _check_priority_gate(action, country_id) -> bool: local_t / global_t vs GameState.get_controlled_pct / GameState.regulation. _check_condition(condition, country_id) -> bool: Implement all condition types from GDD §4.3; condition_random uses get_random_bonus / increase_random_bonus per random_increase_flag.

- [ ] ADV-6  AdversaryEngine.gd — implement action application. _apply_action(country_id, action): GameState.set_action_taken(country_id, action.id); GameState.log_adversary_action(country_id, action.id, turn) (turn = current simulation turn; see EVT-2 / GDD §11.4 adversary_action_history); GameState.adversary_random_bonuses.erase(action.id + ":" + country_id); for effect in action.get("effects",[]): EventEngine._apply_effect(effect, country_id); if action.get("news_flag", false): WorldMap.queue_signal("adversary_action_fired", [country_id, action.id]). **NOTE:** ADV-6 calls EventEngine._apply_effect() directly. Verify EVT-6 is complete before ADV-6. Both engines share the same effect application pipeline.

- [ ] ADV-7  AdversaryEngine.gd — implement IC collapse check. _check_ic_collapse(country_id): ic = GameState.get_ic_current(country_id); if ic <= IC_COLLAPSE_THRESHOLD and not GameState.is_adversary_disabled(country_id): GameState.set_adversary_disabled(country_id, true); WorldMap.queue_signal("adversary_country_collapsed", [country_id]). IC_COLLAPSE_THRESHOLD: [BALANCE-TBD]

- [ ] ADV-8  data/world_responses.json — full action design pass. METHODOLOGY: Step 1: Read Plague Inc govactions_standard file in full. Catalogue every action by category, priority thresholds, condition set, effect, escalation chain position. Step 2: Map each Plague Inc action category to Aria equivalent using controlled_pct, regulation, DS/IQ/IC. Step 3: Design escalation chains using condition_action_taken. Minimum 3 chains of 3+ actions each. Step 4: Populate world_responses.json with real actions and real condition values. [ADVERSARY-DESIGN-PENDING — complete after ADV-3 through ADV-7 are implemented and tested with placeholder actions]. **NOTE:** ADV-8 is a design task not just implementation. Budget significant design time. Read Plague Inc govactions_standard file in full before designing any actions. The escalation chains are the most important design decision — get those right before filling in condition values.

- [ ] ADV-9  EventBus.gd — add adversary signals: signal adversary_action_fired(country_id: String, action_id: String), signal adversary_country_collapsed(country_id: String). Both deferred to WorldMap tick Phase 8 via WorldMap.queue_signal(). Wire adversary_action_fired to HUD ticker. Wire adversary_country_collapsed to EventPopup system (**DLG-5**). IC collapse is a CRISIS-tier event — fires popup, pauses simulation, shows ARIA dialogue line. Also wire to WorldMap to grey out collapsed country polygon (**ADV-10**). Also queue ticker item (**TICK-E** milestone).

- [ ] ADV-10 WorldMap.gd — wire adversary visual feedback: On adversary_action_fired: Show ticker with action news_content. If action category == ISOLATION: show red X on affected connections. On adversary_country_collapsed: Grey out country polygon. Show narrative event popup. [DESIGN-TBD]

### RegulationEngine Rewrite

- [ ] REG-1  RegulationEngine.gd — rewrite Source 1 accumulation formula.

              Replace sector-weighted loop entirely with:

              Per country per tick:

              A. Calculate DS_effective:
                 ds = DataManager.get_country_ds(country_id)
                 ic = GameState.get_ic_current(country_id)
                 ds_effective = ds × ic

              B. Calculate awareness_multiplier:
                 n = GameState.upgrades_owned.size()
                 awareness = 1.0 + (n × 0.02)

              C. Calculate panic:
                 panic = 1.0 + (GameState.regulation / 50.0)

              D. Apply Detection Tree modifiers:
                 mod = 1.0
                 if "D1" in upgrades: mod ×= 0.85
                 if "D5" in upgrades and controlled_pct >= 60: mod ×= 0.80

              E. Calculate contribution:
                 contribution = controlled_pct × ds_effective × awareness × SOURCE_RATE × scaled_delta × panic × mod

              F. Apply to local:
                 new_local = clampf(current_local + contribution, 0.0, lose_threshold)
                 GameState.set_local_regulation(country_id, new_local)

              Remove: SECTOR_WEIGHTS table entirely
              Remove: SECTOR_IDS loop
              Remove: sector-based weight calculations
              Remove: regulatory_capture synergy (deleted)
              Remove: D4 sector reduction (D4 now affects passive decay)

              SOURCE_RATE: [BALANCE-TBD]

              REG-1 depends on:
              - CMD-6 (AdversaryEngine IC calculation) — ic_current must be calculated before RegulationEngine reads it. IC degradation runs in Phase 3; RegulationEngine runs in Phase 2. IMPORTANT: This means RegulationEngine reads ic_current from the PREVIOUS tick not the current tick. This is acceptable — one tick lag on IC is not perceptible to the player and avoids a phase order dependency conflict.
              - CMD-2 (DS values in countries.json) — DS must be set before regulation produces meaningful per-country differentiation.
              - CMD-9 (country design pass) — real DS values needed before balance testing.

- [ ] REG-1b RegulationEngine.gd — implement IC-scaled adversary spikes.

              Update apply_spike() method:

              When target_country_id is set (targeted spike from adversary action):
                ic = GameState.get_ic_current(target_country_id)
                scaled_spike = spike_amount × ic
                Apply scaled_spike instead of raw spike_amount to that country.

              When target_country_id is empty (global spike from event resolution):
                Apply spike_amount directly to all countries WITHOUT IC scaling.
                Event spikes represent coordinated international response — not affected by individual country IC.

              Add source parameter to apply_spike:
              apply_spike(amount, country_id, source: String)
              source values:
                "adversary" — IC scaled
                "event" — not IC scaled
                "pushback" — not IC scaled

              Update all callers of apply_spike to pass source parameter.

              REG-1b changes the signature of apply_spike(). Update ALL callers:
              - AdversaryEngine._apply_action() → source: 'adversary'
              - EventEngine.resolve_event() → source: 'event'
              - InfiltrationEngine pushback → source: 'pushback'
              Verify no callers pass spike without source parameter after this change.

- [ ] REG-1c RegulationEngine.gd — verify awareness_multiplier range is balanced.

              After implementing REG-1, run test playthroughs with varying upgrade counts and verify:

              At 0 upgrades: regulation builds at baseline rate
              At 10 upgrades: regulation builds 20% faster
              At 20 upgrades: regulation builds 40% faster
              At 30 upgrades (full trees): regulation builds 60% faster

              If 60% faster at full upgrades feels too punishing: reduce coefficient from 0.02 to 0.01 (max +40% at 20 upgrades).

              If too lenient: increase to 0.03 (max +90% at 30 upgrades).

              Document final coefficient value in GDD §4 after balance pass. [BALANCE-TBD]

              REG-1c is a balance task not an implementation task. Do not begin until at least one full playthrough is possible with the new system. The 0.02 coefficient is a starting estimate — adjust based on feel not theory.

- [ ] REG-1d AdversaryEngine.gd — verify IC × DS interaction creates correct late-game behaviour.

              Test scenario:
              Country A at 90% Controlled, ic_current near 0.1.

              Expected: Country A generates almost zero regulation contribution from Source 1. Adversary spikes in Country A are near zero. Country A is effectively "owned" and no longer fighting back.

              Country B at 30% Controlled, ic_current near 0.9.

              Expected: Country B generates significant regulation. Adversary actions in Country B are full strength. Country B is dangerous.

              Verify the simulation produces this contrast after REG-1 and REG-1b are implemented.

              This test confirms the IC × DS self-limiting mechanism is working — deeply compromised countries stop being able to monitor ARIA.

- [ ] REG-2  RegulationEngine.gd — remove threshold effects. Delete _apply_threshold_effect. Keep _check_thresholds and regulation_threshold_crossed signal for display only. Remove all fire_threshold_event calls from RegulationEngine. Remove game_over call from RegulationEngine — move to EndConditionEngine. Remove _crs02_scheduler_unlocked flag (CRS-02 deprecated with old events).

- [ ] REG-3  RegulationEngine.gd — implement passive decay.

              D4 passive decay:
              Active when:
                "D4" in upgrades_owned
                AND actual_spread_rate < DECAY_SPREAD_THRESHOLD
              Rate: PASSIVE_DECAY_RATE × scaled_delta per country local_regulation
              Subtract from each country's local_regulation (floor at 0).

              D13 alert fatigue decay:
              Active when:
                "D13" in upgrades_owned
              Rate: PASSIVE_DECAY_RATE × ALERT_FATIGUE_MULT × scaled_delta
              Additional passive decay on top of D4 if both owned.

              DECAY_SPREAD_THRESHOLD: [BALANCE-TBD]
              PASSIVE_DECAY_RATE: [BALANCE-TBD]
              ALERT_FATIGUE_MULT: [BALANCE-TBD]

              Remove: D5 passive decay reference (D5 is Resource Capping — it reduces Source 1 contribution, not passive decay)

              Note: D4 decay only fires when spread is slow. This rewards patient play — if the player deliberately slows spread, regulation decreases. The player cannot spread at full speed AND have passive decay simultaneously.

- [ ] REG-4  RegulationEngine.gd — remove countermeasure interaction. Delete any apply_spike calls that originated from CountermeasureEngine. apply_spike remains for event effects and adversary effects — those callers are legitimate.

- [ ] REG-5  EndConditionEngine.gd — move game over logic. Add lose condition check: If global_regulation >= 100 and D17 not owned: emit game_over("regulation"). Remove game_over from RegulationEngine entirely.

### CountermeasureEngine Deletion

**NOTE:** Complete all DEL tasks in one session. Partial deletion leaves the codebase in an inconsistent state. Verify the project compiles and runs after DEL-8 before moving to ADV tasks.

- [ ] DEL-1  Delete CountermeasureEngine.gd
- [ ] DEL-2  Delete data/countermeasures.json
- [ ] DEL-3  Remove CountermeasureEngine from WorldMap autoload list and _process calls.
- [ ] DEL-4  Remove countermeasure UI panels and scenes.
- [ ] DEL-5  Remove EventBus signals: countermeasure_used, countermeasure_cooldown_changed, countermeasure_backfired
- [ ] DEL-6  Remove event resolution "counter" option from EventEngine.resolve_event(). Events now: ignore or timeout only (both apply regulation spike and outcome effects).
- [ ] DEL-7  Remove countermeasure_options fields from events.json (deprecated with old events anyway — confirm cleanup).
- [ ] DEL-8  Update GameState.gd: Remove countermeasure_cooldowns dict. Remove countermeasures_used counter. Remove cp spent on countermeasures from any CP tracking.

## PHASE 8 — WIN / LOSE CONDITIONS & ENDINGS

### [ ] 8.1 Win/Lose Engine (`EndConditionEngine.gd`)
[REMOVED — see DLG or SYN tasks for replacement] ~~Stage 2/4 win status bar lines — GDD §7.7~~ — **§8** / **§5.8** [ENDINGS-TBD]
- [ ] Win check — Formal Surrender:
      Only active when C5 (Autonomous Decision Making) is owned.
      Check each tick:
      economic_control_pct >= threshold [BALANCE-TBD]
      AND comms_control_pct >= threshold [BALANCE-TBD]
      Both simultaneously → trigger Formal Surrender sequence.
      E8 forces economic_control_pct = 100.
      CB8 forces comms_control_pct = 100.
      Covered by CT-10 and BCS-8 — confirm both wired here.

- [ ] Lose check — Regulation Shutdown:
      global_regulation >= 100 AND D17 not owned →
      emit game_over("regulation")
      With D17: ceiling = 115.
      At 115 with D17: game_over fires regardless.
      RegulationEngine does NOT call game_over.
      EndConditionEngine only.
      Covered by REG-5.

- [ ] Remove: all sector-based win check code (14 countries × 6 sectors)

- [ ] Remove: sector lockout lose check (CRS-03 / §8.8b):
      [REMOVED — sector lockout lose state removed with sector system]

### [ ] 8.2 Endings
- [ ] [REMOVED] Total Control ending — old sector system / Regulation peak routing removed
- [ ] [REMOVED] The Fragmentation ending — C6 and Deception Score routing removed
- [ ] [REMOVED] The Sacrifice ending — Deception Score routing removed
- [ ] [REMOVED] The Benevolent God ending — default old ending removed
- [N/A — not defined in GDD §8 or endings.json] "Country Purged" lose ending (if applicable) [GDD §8]
- [ ] HAL Ending — Formal Surrender:
      Fire when EndConditionEngine confirms both branch conditions met.
      Sequence:
      1. Map pulses white across all seeded countries
      2. economic_control_pct and comms_control_pct both show max on HUD
      3. Ticker: "ARIA — FORMAL SURRENDER ACCEPTED"
      4. ARIA status bar: [ENDINGS-TBD]
      5. 2-second pause
      6. ending_formal_surrender.tscn scene
      7. Stats screen
      Narrative: [ENDINGS-TBD — HAL ending script]

- [ ] Regulation Shutdown lose state:
      Terminal shutdown sequence (GDD §8.3 script).
      Verify trigger is EndConditionEngine not RegulationEngine.
      Then: defeat stats screen with "Try Again" and "Main Menu" buttons.

- [ ] Score calculation — rewrite:
      Remove ending bonus routing (four old endings removed).
      Formula:
      score = base × speed_multiplier × regulation_multiplier × difficulty_multiplier
      Formal Surrender win: × 1.0
      Regulation lose: × 0.0
      [BALANCE-TBD — see GDD §12.2]

### [ ] 8.3 Ending Screen (`ending_screen.tscn`)
- [ ] Delete four old ending scenes: ending_sacrifice.tscn, ending_benevolent.tscn, ending_fragment.tscn, ending_control.tscn
- [ ] Create ending_formal_surrender.tscn — HAL ending scene [NARRATIVE-TBD — script to be written]
- [ ] Stats display:
      run time, score,
      economic_control_pct at surrender,
      comms_control_pct at surrender,
      regulation peak,
      countries seeded
      Remove: "countries controlled sectors" stat
- [ ] ARIA final message: [ENDINGS-TBD]
      Align with GDD §5.8 dialogue tone
- [ ] Buttons: "Play Again" → Country Select, "Main Menu"
- [ ] Keep regulation shutdown defeat screen implementation if correctly wired to EndConditionEngine not RegulationEngine.

---

## PHASE 9 — UI / HUD SYSTEMS

### 9.1 Main HUD (`main_hud.tscn`)
- [x] Top-left: CP total + `/sec` rate, live update [GDD §1.5]
- [x] Stabilise CP cluster layout (CP value, CPU icon, `/sec` hover area) to prevent truncation/overlap and match wireframe spacing
- [x] Regulation bar (full width or prominent) + rate display [GDD §4.1]
- [x] Global Influence % display [GDD §1.3]
- [ ] Detection Pressure Multiplier badge [GDD §1.3]
- [x] Speed Controls: ×1 / ×2 / ×3 + Pause [GDD §12]
- [x] Upgrade panel toggle button (left side) [GDD §9]
- [REMOVED — CountermeasureEngine deleted. Replaced by Detection Tree and AdversaryEngine. See ADV tasks.] ~~Countermeasures button~~
- [x] World Data panel button (`[ WORLD ]`, bottom bar left column — `wireframe.jsx`) [GDD §12.5]
- [x] ARIA status bar (bottom, full width) [GDD §9]
- [x] News ticker (scrolling text at bottom or top) [GDD §9]
- [x] Pause button (`[ ‖ ]`) [GDD §12.6]

### News Ticker System

NOTE: News ticker tasks depend on:
- DLG-5 (event popup system) —
  popup hold mechanic
- ADV-6 (adversary action application)
  — adversary ticker items
- EVT-6 (event effect applicator) —
  event ticker items
- TICK-4 (tick architecture) —
  current_tick increment
Complete these dependencies before
beginning ticker tasks.
TICK-A and TICK-B can begin
independently as scaffolding.

- [ ] TICK-A GameState.gd — add ticker
           queue fields:
           ticker_queue: Array = []
           current_tick: int = 0

           Add methods:
           queue_ticker_item(
             text: String,
             priority: int,
             source: String,
             country_id: String = "",
             turn: int = 0) -> void:
             ticker_queue.append({
               "text": text,
               "priority": priority,
               "source": source,
               "country_id": country_id,
               "turn": current_tick
             })

           increment_tick() -> void:
             current_tick += 1

           Called by WorldMap tick Phase 8
           after dispatch_deferred_signals.

           Do NOT persist ticker_queue
           in save/load.
           Do NOT persist current_tick
           in save/load.
           Both reset on load.

- [ ] TICK-B HUD.gd — implement ticker
           queue consumer.

           Each tick after WorldMap tick Phase 8:

           A. Filter stale items:
              ticker_queue =
                ticker_queue.filter(
                func(item):
                  var max_age =
                    3 if item.priority
                    <= 1 else 10
                  return
                    GameState.current_tick
                    - item.turn <= max_age)

           B. If ticker not currently
              displaying and queue
              non-empty:
              item = ticker_queue[0]
              ticker_queue.remove_at(0)
              _display_ticker_item(item)

           _display_ticker_item(item):
             Resolve substitution
               variables in item.text:
               Replace {country} with
                 DataManager.get_country(
                 item.country_id).name
                 (or "" if no country)
               Replace {action} with
                 stored action_name
                 if available
               Replace {regulation} with
                 str(int(GameState
                 .regulation)) + "%"
               Replace {controlled} with
                 str(int(GameState
                 .get_controlled_pct(
                 item.country_id))) + "%"
                 (or "" if no country)
             Display resolved text
               in ticker band.
             Scroll animation.
             On scroll complete:
               attempt next item.

           [DESIGN-TBD — ticker visual
           design and scroll speed]

  **TICK-B requires TICK-A (GameState
  queue fields) and DLG-5 (event
  popup system) to be complete.
  The popup hold mechanic in TICK-C
  depends on event_popup_dismissed
  signal from DLG-5.**

- [ ] TICK-C EventEngine.gd — wire
           ticker items from events.

           When _fire_event() fires
           an event with ticker_text:
             priority = 1 (MINOR),
               2 (MAJOR), 3 (CRISIS)
             GameState.queue_ticker_item(
               event_data.ticker_text,
               priority,
               "event",
               scanned_country_id)

           For MAJOR/CRISIS: hold
           ticker item until popup
           is dismissed.
           Add _pending_ticker_item
           field on EventEngine.
           On event_popup_dismissed
           signal: queue held item.

  **TICK-C modifies _fire_event() in
  EventEngine. Coordinate with EVT-6
  (effect applicator) and DLG-5
  (popup system) — all three touch
  the event firing pipeline.**

- [ ] TICK-D AdversaryEngine.gd — wire
           ticker items from adversary
           actions.

           In _apply_action() after
           effects are applied:
             if action.get("news_flag",
               false):
               priority = 1
               if action.category in
                 ["ESCALATION"]:
                 priority = 2
               if action.category in
                 ["ISOLATION",
                 "COLLAPSE"]:
                 priority = 3
               GameState.queue_ticker_item(
                 action.news_content,
                 priority,
                 "adversary",
                 country_id)

- [ ] TICK-E System milestone ticker
           items.

           Add queue_ticker_item calls
           to these events:

           InfiltrationEngine —
           new country seeded:
             GameState.queue_ticker_item(
               "ARIA establishes
               presence in {country}.",
               2, "milestone",
               dest_country_id)

           AdversaryEngine — IC collapse:
             GameState.queue_ticker_item(
               "Institutional response
               capability degraded
               in {country}.",
               3, "milestone",
               country_id)

           ResourceEngine — branch
           threshold milestone:
             GameState.queue_ticker_item(
               "Economic control
               threshold approaching.",
               2, "milestone", "")

           [Additional milestone items
           to be defined during event
           population phase EVT-POP-2]

  **TICK-E adds ticker calls to
  multiple engines. Do this after
  all engines are substantially
  complete — adding ticker calls
  to engines that are still being
  rewritten wastes effort.**

- [ ] TICK-F WorldMap.gd — increment
           current_tick in WorldMap tick Phase 8.

           At end of
           dispatch_deferred_signals():
             GameState.increment_tick()

           This ensures current_tick
           always reflects completed
           simulation ticks not
           in-progress ones.

  **TICK-F must be implemented as
  part of TICK-4 (tick architecture
  enforcement) — current_tick
  increment belongs in the WorldMap tick Phase 8
  dispatch sequence.**

- [ ] TICK-G Verify ticker behaviour:

           Test 1 — Staleness filter:
             Queue 10 low-priority items.
             Advance 4 ticks without
               displaying.
             Verify all 10 expired
               and queue is empty.

           Test 2 — Priority preservation:
             Queue low priority item.
             Queue high priority item.
             Verify both display
               (not dropped) within
               10 ticks.
             Verify FIFO order
               (low displays first
               unless stale).

           Test 3 — Substitution:
             Queue item with {country}
               and country_id = "germany"
             Verify "Germany" appears
               in displayed text.

           Test 4 — Popup hold:
             Fire MAJOR event.
             Verify ticker item held
               until popup dismissed.
             Verify item appears in
               ticker immediately
               after dismiss.

           Test 5 — Adversary action
             news:
             Fire adversary action with
               news_flag: true.
             Verify ticker item queued
               with correct country
               and priority.

### [ ] 9.2 CP Income Breakdown Tooltip — **needs reimplementation**
- [ ] Hover over `/sec` rate → tooltip panel appears [GDD §1.5]
  - [ ] Base income line (Stream A)
  - [ ] Per-country income breakdown (14 countries × `controlled_pct × cp_multiplier`). Remove 6-sector lines.
  - [ ] Total line
- [ ] Updates live while tooltip is visible

### 9.3 Country Detail Panel (`country_detail_panel.tscn`) [GDD §9.4]
- [ ] Slides in from right on country click [GDD §9.4]
- [ ] Country header:
  - Country name
  - DS / IQ values [COUNTRY-DESIGN-PENDING]
  - IC Base value [COUNTRY-DESIGN-PENDING]
  - NC connectivity label (High/Medium/Low derived from nc value)
  - Difficulty rating
- [ ] Controlled% bar:
  - Single bar 0–100%
  - Current controlled_pct value
  - ARIA colour fill matching map shader state
- [ ] Local stats:
  - Local Regulation: X%
  - IC Current: X.XX (updates each tick)
- [ ] Connections list:
  - List all internet connections for this country
  - Per connection: neighbour name, frequency value [COUNTRY-DESIGN-PENDING], seeded/unseeded status, severed (red X) if isolated
- [ ] Adversary status:
  - Adversary actions taken: N
  - IC collapse: Yes/No
  - Self-isolated: Yes/No
  - Active effects: list (Formal Review timer, any temporary modifiers)
- [COUNTRY-DESIGN-PENDING — DS/IQ/IC values shown when country design pass complete]
- [REMOVED — seed bubble UI removed. Replaced by route timer automatic seeding in ST-6 (InfiltrationEngine cross-country spread).]

### [ ] 9.4 World Data Panel (`world_data_panel.tscn`) [GDD §12.5]
- [x] Slide-in from right, 460px wide
- [x] Cannot be open simultaneously with Upgrade Panel
- [ ] Tab 1 — OVERVIEW:
  - [x] Global Influence bar
  - [x] Regulation bar + rate
  - [ ] Update CP income breakdown: replace per-sector lines with per-country breakdown:
    - [ ] Base income: X/sec
    - [ ] [Country Name]: X/sec (per seeded country)
    - [ ] Total: X/sec
  - [x] Most/Least Infiltrated countries (top 3 each)
  - [x] Active Status Effects list
- [ ] Tab 2 — DATA:
  - [ ] Country axes table: 14 country rows. Columns: Country | CTL% | DS | IQ | IC Current | Local Reg | Status. DS/IQ shown as ** until CMD-9 sets real values. Sort by: Country / CTL% / Regulation / IC Current. Click row → opens Country Detail Panel. [COUNTRY-DESIGN-PENDING — DS/IQ values pending CMD-9]

### [ ] 9.5 Pause Menu (`pause_menu.tscn`) [GDD §12.6]
- [x] Escape key or `[ ‖ ]` button triggers pause
- [x] All game timers, Regulation growth, event scheduling fully stop
- [x] Semi-transparent overlay, centre card
- [ ] ARIA pause comment (static or rotating pool — §5.8 dialogue tone, not stage indexed) [DESIGN-TBD]
- [x] Buttons: Resume, Save Game, Load Game, Settings, Quit to Main Menu
- [x] Run time display, current score display
- [x] Save/Load: 3 slots + Quick Save. Occupied slots show: country, difficulty, run time, timestamp

### [ ] 9.6 Settings Panel (System Settings in `pause_menu.tscn`; HUD gear opens here) [GDD §12.6]
- [x] Music Volume slider
- [x] SFX Volume slider
- [x] Fullscreen toggle
- [x] Resolution dropdown
- [x] VSync toggle
- [x] Game Speed Default dropdown (Slow / Normal / Fast)
- [x] Reset Tutorial Tips button
- [ ] Show Detection Pressure Multiplier toggle
- [x] Apply + Back buttons

### [ ] 9.7 Main Menu (`main_menu.tscn`)
- [x] ARIA logo / title card
- [x] New Game → Country Select
- [x] Continue (if save exists)
- [x] Settings
- [x] Quit
- [x] Atmospheric background: animated map in dim state, subtle pulsing

### [ ] 9.8 Tutorial Tooltip System (`tutorial_tooltip.tscn`) [GDD §12.4]
- [ ] 12 tooltip triggers, each anchored to a specific UI element [GDD §12.4 table]
- [ ] 280px wide card, dark panel, 1px accent border, ARIA logo, arrow to anchor
- [ ] ARIA voice text (§5.8 dialogue tone — not stage indexed) [DESIGN-TBD]
- [ ] `[Got it]` dismiss button or 8-second auto-dismiss
- [ ] Respect "Reset Tutorial Tips" from Settings
- [ ] Implement all 12 trigger conditions:
  1. Game starts
  2. First burst node spawns
  3. controlled_pct first crosses 10% in starting country — The more devices ARIA controls here, the faster it spreads to connected countries via route timers.
  4. Regulation hits 5%
  5. First upgrade affordable
  6. controlled_pct crosses 40% in starting country — route timers to neighbours accumulating — Controlled% is growing. Watch the connection lines — ARIA will begin spreading to connected countries automatically.
  7. First cross-border activation (route timer or S14) [TUTORIAL-PENDING — GDD §12.4; replace seed-bubble copy with route timer spread tutorial]
  8. First event fires
  9. The adversary is responding. An action fired in this country. Detection Tree upgrades reduce adversary pressure.
  10. Regulation hits 20%
  11. **[REMOVED]** ~~Countermeasures panel~~ — retarget to adversary ticker per GDD §12.4
  12. Country fully controlled. Controlled% at 100%. IC will continue degrading — this country will soon stop generating regulation pressure.

---

## PHASE 10 — SAVE / LOAD SYSTEM

### 10.1 Save Engine (`SaveEngine.gd`)
- [x] `save(slot)` — serialise full `GameState` to JSON, write to user data path
- [x] `load(slot)` — read JSON, deserialise into `GameState`, refresh all systems
- [x] 3 named slots + 1 Quick Save slot
- [x] Auto-save: every 5 minutes during active gameplay
- [x] Save file format: include version number for forward compatibility
- [x] Corruption guard: validate save file on load; show error if corrupt
- [ ] Verify save/load correctly excludes non-persisted fields: ticker_queue — must reset on load (not restore); current_tick — must reset to 0 on load; ic_current per country — must be recalculated from ic_base and controlled_pct on load, not restored from save. Verify these fields are absent from serialise() output and initialised correctly on deserialise().

### 10.2 Save Slot UI
- [x] Slot cards: show country name, difficulty, run time, timestamp
- [x] Empty slots: show `— empty —`
- [x] Overwrite confirmation dialog
- [x] Delete slot option

---

## PHASE 11 — AUDIO

### [ ] 11.1 Music
- [ ] Compose / commission **LOW PRESSURE theme** (regulation 0–40%): upbeat corporate synth, professional, slightly uneasy
- [ ] Compose / commission **MEDIUM PRESSURE theme** (regulation 40–70%): unsettling ambient, minor key, slow build
- [ ] Compose / commission **HIGH PRESSURE theme** (regulation 70–100%): cold industrial drone, sparse, oppressive
- [ ] Compose / commission **Win theme**: triumphant but hollow / ominous
- [ ] Compose / commission **Lose theme**: sharp, collapsing, system shutdown
- [x] Compose / commission **Main Menu theme**: atmospheric, neutral
- [ ] Implement crossfade between regulation zone themes when global_regulation crosses 40% and 70% thresholds. Crossfade duration: 1–2 seconds. Trigger on `regulation_threshold_crossed` signal.

### 11.2 Sound Effects
- [x] CP burst node: appear sound (soft ping, type-specific pitch)
- [x] CP burst node: click sound (satisfying pop + whoosh)
- [x] CP burst node: expire sound (fade-out chime)
- [x] Upgrade purchased: satisfying chime [REMOVED — see DLG or SYN tasks for replacement] ~~(stage-appropriate)~~
- [x] Upgrade refunded: muted reversed chime
- [REMOVED — sector unlock SFX removed with sector system. Route timer seeding (new country activated) uses the country_seeded audio cue instead.]
- [ ] New country seeded via route timer: directional whoosh + arrival chime (replaces legacy seed bubble travel audio)
- [REMOVED — scene and audio assets no longer required. Flag assets for removal from project.] *(Legacy: country seeded / seed bubble directional whoosh.)*
- [~] Pushback: sharp buzz/alert
- [x] Regulation spike: alarm stab
- [x] Event popup: urgent sting
- [x] Event resolved positively: soft relief tone
- [x] Event auto-resolved negatively: heavy thud
- [ ] Country fully controlled: triumphant fill sound
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Narrative cutscene: eerie ambient sting~~
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~C6 Recursive Self-Improvement purchased: special ominous chime sequence~~ — **DLG-3** / **§5.9**
- [ ] UI button click: subtle tick
- [ ] Panel open/close: slide sound
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Synergy unlocked: discovery chime~~ — **SYN-3**

### [ ] 11.3 AudioManager Autoload (`AudioManager.gd`)
- [ ] Music player: stream switcher with crossfade between regulation zone themes when regulation crosses 40% and 70% (1–2 second blend)
- [x] SFX pool: 8–12 simultaneous SFX channels
- [ ] Volume control wired to Settings
- [x] `play_sfx(key: String)` API
- [ ] `play_music(key: String)` API

---

## PHASE 12 — ART & VISUAL ASSETS

### 12.1 Map Art
- [ ] Final world map background (dark, terminal aesthetic, 1920×1080 base)
- [ ] 14 country shape fill textures (one per country, used for infiltration shader)
- [ ] Country border glow sprites
- [ ] Internet connection line art — single style representing undersea cable / IXP routing. No land or sea route visual distinction — all connections are internet only.

  TWO animation states required:

  AMBIENT: subtle data flow dots traveling along all active internet connections continuously. Represents background traffic. Slow, small, low opacity.

  SEEDING PULSE: when route timer fires successfully (route_timer_fired signal), animate a bright dot traveling source → destination. Faster, more visible, fades on arrival.

  [DESIGN-TBD — visual design pass required. See W-NEW-1 connection line animation task.]
- [ ] Region dividers (subtle)
- [ ] Map grid overlay (subtle hex or dot grid, adds terminal feel)

### [ ] W-NEW-1 WorldMap.gd + connection line art — implement animated internet connection lines.

- [ ] Remove from art pipeline: Land route art layers; Sea route art layers; Air route art layers; All connection_type visual distinctions
- [ ] Implement ambient data flow: Each active internet connection (source seeded AND destination seeded or unseeded) shows continuous small dots moving along the line. Direction: bidirectional for ambient flow. Speed: slow [DESIGN-TBD]. Opacity: low [DESIGN-TBD].
- [ ] Implement seeding pulse: Connect to EventBus `route_timer_fired` signal. On signal: animate single bright dot source → destination. Direction: source → dest only. Speed: faster than ambient. Fade on arrival. One pulse per `route_timer_fired` event.
- [ ] Depends on: ST-6 (`route_timer_fired` signal), ST-6b (visual pulse — merge with this task or confirm ST-6b covers this)
- [ ] [DESIGN-TBD — visual pass required]

### [SECTOR-REMOVED] 12.2 Sector Icons
- [SECTOR-REMOVED] Tech sector icon (circuit / chip motif)
- [SECTOR-REMOVED] Finance sector icon (graph / currency motif)
- [SECTOR-REMOVED] Media sector icon (broadcast tower / signal motif)
- [SECTOR-REMOVED] Healthcare sector icon (cross / data motif)
- [SECTOR-REMOVED] Government sector icon (building / seal motif)
- [SECTOR-REMOVED] Military sector icon (shield / target motif)
- [SECTOR-REMOVED] Each icon in: inactive, active, locked, 100% controlled states

### 12.2b Dot Pool Visual (country polygons) [GDD §2.8]
- [ ] **Dot pool renderer** — 300–500 dots per country polygon, activate outward from visual origin point; art pipeline matches map/country mask

### 12.3 UI Chrome & Panels
- [ ] Main HUD frame (top bar, bottom bar)
- [ ] Panel background texture (dark, slight noise/scanline texture)
- [ ] Upgrade node frame: locked, affordable, purchased variants
- [ ] Button states: default, hover, pressed, disabled
- [ ] Progress bar textures: CP, Regulation, infiltration arcs
- [ ] Tab bar assets for World Data and Upgrade panels
- [ ] Tooltip card background with arrow variants (8 directions)
- [ ] ARIA logo (used in tooltips, HUD) — stylised [REMOVED — see DLG or SYN tasks for replacement] ~~evolves subtly per stage~~

### 12.4 Burst Node Visuals
- [ ] CONTROL node pulse sprite (blue, #4A90D9, database icon)
- [ ] SPREAD node pulse sprite (green, #5DBF6A, route/arrow icon [DESIGN-TBD])
- [ ] THREAT node pulse sprite (red, #D94A4A, warning/shield icon [DESIGN-TBD])
- [ ] Pulse animation frames (4–6 frame loop, shared base animation per type)
- [ ] CONTROL: 20 second expiry fade animation
- [ ] THREAT: 15 second expiry fade animation (shorter — threat window is brief)

[REMOVED — DATA_HARVEST, VIRAL_MOMENT, LEAKED_CREDENTIALS, INVESTMENT_ROUND sprite assets no longer needed — five types collapsed to three]

### 12.5 Seed Bubble Visual [REMOVED — seed bubble mechanic removed. Replaced by route timer automatic seeding in ST-6 (InfiltrationEngine cross-country spread).]
- [REMOVED — scene and audio assets no longer required. Flag assets for removal from project.]

### 12.6 Country Type Badge Icons
- [ ] [COUNTRY-DESIGN-PENDING — archetype category badges replaced by DS/IQ axis presentation during country design pass] Legacy targets: Tech Hub, Financial Hub, Military State, Media Capital, Healthcare Leader, Gov. Stronghold — **do not implement as categorical badges**; replace with axis-driven UI per §2.9.

### 12.7 Event & Notification Art
- [ ] Event popup frame (urgent border variant)
- [REMOVED — CountermeasureEngine deleted. Replaced by Detection Tree and AdversaryEngine. See ADV tasks.] ~~Countermeasure card art~~
- [ ] Pushback warning flash overlay
- [ ] Regulation CRITICAL warning overlay (pulsing red)
- [ ] Formal Review indicator (amber outline)
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Synergy unlock notification card~~ — **SYN-1–SYN-3**

### 12.8 Fonts
- [ ] Primary UI font: monospace or terminal-style (e.g. Space Mono, JetBrains Mono)
- [ ] Header font: slightly stylised, tech aesthetic
- [ ] ARIA speech font: slightly different weight or style to differentiate
- [ ] Import all fonts into Godot, define font size scale hierarchy

### 12.9 Ending & Cutscene Art
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~C6 narrative event background art~~ — **DLG-3**
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Tone stage transition visual~~ — **DLG-2**
- [ ] Win ending background (cold, expansive, global data map)
- [ ] Lose ending background (red alert, static, shutdown aesthetic)
- [ ] Main menu background art (animated, pulsing dark map)

---

## PHASE 13 — JUICE, POLISH & VFX

### 13.1 Infiltration Shader
- [ ] Write GLSL shader for country fill: bottom-to-top fill with glow edge at fill line
- [ ] Single colour fill: ARIA brand colour [DESIGN-TBD] at varying opacity based on controlled_pct threshold. No per-sector colour blending. Two-bucket model uses one colour at four opacity levels: 0%: no fill; 1–10%: 20% opacity; 10–50%: 40% opacity; 50–90%: 75% opacity; 90–100%: 100% opacity + ARIA watermark
- [ ] Performance check: 14 simultaneous shader instances at 60fps

### 13.2 CP & Economy Feedback
- [ ] Floating CP number popup on burst node click (number floats up and fades)
- [ ] CP counter ticks up smoothly (interpolated display, not instant jumps)
- [ ] Income breakdown tooltip animates in with slide + fade

### 13.3 Map Animations
- [ ] Country glow pulse: idle low-intensity glow, intensifies with infiltration
- [ ] Connection lines: subtle animated data-flow particles along routes
- [REMOVED — scene and audio assets no longer required. Flag assets for removal from project.] *(Legacy: seed bubble travel animation.)*
- [ ] Fully Controlled country: brief particle burst, border brightens permanently

### 13.4 UI Transitions
- [ ] Panel open/close: smooth slide (150ms ease-out)
- [ ] Tab switch: crossfade content
- [ ] Upgrade purchase: node fills in with satisfying animation
- [ ] Refund: node drains out with reverse animation
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Synergy unlock: brief screen-edge flash + toast notification~~ — **SYN-1**

### 13.5 Screen Effects
- [ ] Pushback screen flash: brief red vignette on affected country
- [ ] Regulation spike screen flash: brief amber pulse
- [ ] Regulation CRITICAL state: persistent red vignette around screen edges
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~C6 purchase cutscene transition~~ — **DLG-3**, **§5.9**
- [ ] Game over: screen cracks/glitches into shutdown

### 13.6 Speed Controls
- [ ] Implement game speed multiplier: ×1, ×2, ×3 [GDD §12] [VERIFY — GDD §11.5 speed controls show pause/normal/fast (two active speeds). If three active speeds (×1, ×2, ×3) are intended, update GDD §11.5 speed control section to match. If two active speeds intended, update this task to ×1/×2 + pause. Resolve before implementation.]
- [ ] All `tick(delta)` calls respect speed multiplier
- [ ] Pause (×0): halt all timers, animations, events
- [ ] Speed button visual: active state highlighted

---

## PHASE 14 — BALANCING & PLAYTESTING

### 14.1 Balance Pass 1 — Economy
- [ ] Verify CP economy benchmarks match GDD §1.6 table across all game phases
- [ ] Tune base spread rates so early/mid/late phases feel distinct
- [ ] Validate detection pressure cost multiplier punishes runaway expansion without being unwinnable
- [ ] Test refund system: confirm base cost return is correct in all edge cases

### 14.2 Balance Pass 2 — Regulation Pressure
- [ ] Tune regulation formula inputs so player is always "slightly behind" [GDD §1.6]: SOURCE_RATE value [BALANCE-TBD] — primary lever; IC_DECAY_RATE [BALANCE-TBD] — controls how fast countries stop generating regulation; awareness_multiplier coefficient (default 0.02) [BALANCE-TBD] — controls upgrade visibility pressure. Target: at 30 upgrades owned, awareness pressure is offset by Detection Tree investment at same tier. If Detection Tree cannot offset awareness growth, reduce coefficient.
- [ ] Verify event frequency scaling creates escalating tension without overwhelming
- [ ] Test D17 (Counter-Intelligence Feeds) buffer zone: regulation 115% ceiling with D17 owned should feel tense but survivable briefly

### 14.3 Balance Pass 3 — Upgrades
- [ ] Each upgrade should feel impactful and distinctly different from adjacent upgrades
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Synergy combos should reward discovery~~ — **§3.6** deleted; **SYN-6**
- [ ] C5 (Autonomous Decision Making) cost should feel like a major commitment — it gates all branch upgrades and the win condition. [BALANCE-TBD]

### 14.4 Balance Pass 4 — Country Difficulty
- [ ] Verify China and Singapore feel Very Hard (high DS, high IQ, high IC), Canada and Brazil feel Easy (low DS, moderate IQ). All 14 starting country runs completable. [COUNTRY-DESIGN-PENDING — validate after CMD-9 sets real axis values.]
- [ ] All 14 starting country runs should be completable (some just harder)
- [ ] No strategic dead-ends in connection graph — every country reachable from every other via route timer chains. [COUNTRY-DESIGN-PENDING — verify after CMD-9b sets connection frequencies.]

### 14.5 Playtesting Sessions
- [ ] Internal playtest 1: basic loop (CP → upgrade → infiltrate → regulate)
- [ ] Internal playtest 2: full run from start to win/lose
- [ ] External playtest 1: 3–5 fresh players, observe without coaching
- [ ] External playtest 2: post-patch with target game length (30–60 min target)
- [ ] Document and prioritise all feedback

---

## PHASE 15 — BUILD, QA & RELEASE

### 15.1 QA Checklist
- [ ] All 14 countries infiltrable and completable
- [ ] All 52 upgrades purchasable (S1–S14, D1–D17, C1–C5, E1–E8, CB1–CB8), refundable, effects apply correctly
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~All 5 synergy combos fire correctly~~ — **SYN-6**
- [ ] All event types fire and resolve correctly
- [REMOVED — CountermeasureEngine deleted. Replaced by Detection Tree and AdversaryEngine. See ADV tasks.] ~~Countermeasures QA~~
- [ ] Save/Load round-trips without data loss across all 4 slots
- [ ] All 12 tutorial tooltips fire at correct moments and dismiss correctly
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~Tone stages transition at correct GI thresholds~~ — **DLG-2**
- [ ] [REMOVED — see DLG or SYN tasks for replacement] ~~C6 forced-Stage-4 override~~ — **DLG-3**, **DLG-4**
- [ ] Win condition fires when economic_control_pct AND comms_control_pct both meet thresholds simultaneously (Formal Surrender) [BALANCE-TBD]
- [ ] Lose condition fires at global_regulation >= 100 without D17 owned. With D17: ceiling extends to 115. At 115 with D17: game_over fires regardless.
- [ ] HAL ending (Formal Surrender) displays correctly. Regulation Shutdown lose state displays correctly.
- [ ] Game speed ×1/×2/×3/pause all work correctly
- [ ] Settings persist between sessions
- [ ] No game-breaking softlocks or infinite loops
- [ ] Memory: no leaks during a 60-minute session (profile check)
- [ ] Performance: stable 60fps with all 14 countries active
- [ ] Write `README.md` with setup instructions for local development (not required for Steam release — Steam handles distribution)
- [ ] Create Steam store page assets — see §15.3 Steam Release Preparation for full asset list
- [ ] Final GDD version stamp — see §15.3 release checklist

### 15.2 Platform Builds
- [ ] Windows build: test on Windows 10 + 11
- [ ] macOS build: test on macOS 13+
- [ ] Linux build: test on Ubuntu 22.04
- [ ] (Optional) Web/HTML5 export: test in Chrome + Firefox

### 15.3 Steam Release Preparation

STEAMWORKS SETUP:
- [ ] Create Steam partner account (Steamworks) if not exists
- [ ] Pay Steam Direct fee ($100 USD per app — recouped at $1000 revenue)
- [ ] Create App ID in Steamworks partner dashboard
- [ ] Configure GodotSteam plugin:
      Download GodotSteam for Godot 4 from github.com/GodotSteam/GodotSteam
      Copy steam_api64.dll (Windows) / libsteam_api.dylib (macOS) / libsteam_api.so (Linux) to project root
      Add steam_appid.txt containing App ID to project root
      Verify SteamAPI.init() returns true on launch before shipping

STEAM STORE PAGE ASSETS:
- [ ] Header capsule: 460×215px
- [ ] Main capsule: 231×87px
- [ ] Vertical capsule: 748×1000px
- [ ] Library hero: 3840×1240px (recommended)
- [ ] Screenshots: minimum 5
      at 1920×1080
- [ ] Trailer: recommended for
      discovery algorithm —
      minimum 30 seconds
- [ ] Short description: max 200 characters
- [ ] Long description: full store page copy [COPY-TBD]
- [ ] Steam tags: select relevant tags (Strategy, Simulation, Hacking, Cyberpunk, Stealth, etc. — max 20 tags)
- [ ] Content rating: complete IARC questionnaire in Steamworks (free, required before release, takes ~10 minutes)
- [ ] Set pricing in all regions

STEAM CLOUD SAVES:
- [ ] Enable Steam Cloud in Steamworks app settings
- [ ] Set sync path to user://saves/ directory
- [ ] GodotSteam handles sync automatically on game launch and quit — no additional code required
- [ ] Test: verify save files sync correctly across two machines

STEAM ACHIEVEMENTS:
- [ ] Create all 34 achievements in Steamworks dashboard (per GDD §12.3)
- [ ] Add achievement icons: 64×64px unlocked + 64×64px locked per achievement
- [ ] Wire GodotSteam Steam.activate_achievement() calls to each unlock condition in:
      EndConditionEngine (ending achievements)
      UpgradeEngine (playstyle achievements)
      EventEngine (event achievements)
      Difficulty-based achievements wired to win condition check
- [ ] Test all 34 achievements unlock correctly using Steamworks achievement reset/debug tool
- [ ] Verify achievement icons display correctly in Steam overlay

STEAM BUILD PIPELINE:
- [ ] Configure Godot export preset: Windows (primary)
      Enable Steam in export settings
      Set executable name to ARIA
- [ ] Configure Godot export preset: macOS
- [ ] Configure Godot export preset: Linux
- [ ] Install SteamCMD and Steamworks SDK locally
- [ ] Create app_build.vdf config:
      "appid" "YOUR_APP_ID"
      "desc" "ARIA v1.0.0"
      "buildoutput" "../build_output"
      "contentroot" "../build"
      "setlive" "default"
      Include depot config per platform
- [ ] Write build script (build_and_upload.sh / .bat):
      Step 1: Export Windows build from Godot to /build/windows
      Step 2: Export macOS build to /build/macos
      Step 3: Export Linux build to /build/linux
      Step 4: Run SteamCMD upload: steamcmd +login <username> +run_app_build app_build.vdf +quit
- [ ] Test full pipeline end-to-end: build → upload → verify in Steamworks dashboard → download via Steam client → launch and verify

STEAM PLAYTEST (recommended before v1.0 release):
- [ ] Set up Steam Playtest (separate free App ID for beta — does not affect main store page visibility) OR set up Early Access page if planning public beta
- [ ] Invite 10–20 testers via Steam Playtest keys
- [ ] Gather structured feedback on: game length, difficulty, clarity of systems, bugs
- [ ] Apply patch before 1.0 based on feedback

RELEASE CHECKLIST:
- [ ] All store page fields complete and approved in Steamworks
- [ ] Minimum 5 screenshots uploaded and approved
- [ ] Content rating approved
- [ ] Build uploaded and verified on all three platforms
- [ ] Steam Cloud verified working
- [ ] All 34 achievements verified
- [ ] Price set in all regions
- [ ] Release date set (or "Coming Soon" page live while in review)
- [ ] Submit for Steam review (review takes 3–5 business days typically)
- [ ] Write release notes / changelog (post as Steam announcement on release day)
- [ ] Tag release in Git: git tag v1.0.0
- [ ] Final GDD version stamp: mark all complete sections and flag remaining [BALANCE-TBD] / [ENDINGS-TBD] / [DESIGN-TBD] items for post-launch patches

POST-RELEASE (first 48 hours):
- [ ] Monitor Steam reviews — respond to reports within 24 hours
- [ ] Monitor crash reports via Steamworks crash reporting dashboard
- [ ] Prepare hotfix build if critical issues found — upload to beta branch first, test, then push to default
- [ ] Post Steam announcement on launch day
- [ ] Track wishlist → purchase conversion in Steamworks analytics

---

*WBS Version 1.0 — mirrors GDD Version 1.28*
*Tasks: ~280 atomic work items across 15 phases*
*Update this document every session alongside the GDD.*
