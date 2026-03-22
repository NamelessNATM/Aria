# ARIA — Work Breakdown Structure (WBS)
### Project: ARIA (Adaptive Reasoning & Infiltration Agent)
### Version: 1.0
### Engine: Godot 4
### Last Updated: 2026-03-23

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
5. [Phase 4 — Infiltration & Sector System](#phase-4--infiltration--sector-system)
6. [Phase 5 — Upgrade Trees](#phase-5--upgrade-trees)
7. [Phase 6 — Regulation Counter](#phase-6--regulation-counter)
8. [Phase 7 — Random Events System](#phase-7--random-events-system)
9. [Phase 8 — Countermeasures](#phase-8--countermeasures)
10. [Phase 9 — Narrative Arc & ARIA Tone System](#phase-9--narrative-arc--aria-tone-system)
11. [Phase 10 — Win / Lose Conditions & Endings](#phase-10--win--lose-conditions--endings)
12. [Phase 11 — UI / HUD Systems](#phase-11--ui--hud-systems)
13. [Phase 12 — Save / Load System](#phase-12--save--load-system)
14. [Phase 13 — Audio](#phase-13--audio)
15. [Phase 14 — Art & Visual Assets](#phase-14--art--visual-assets)
16. [Phase 15 — Juice, Polish & VFX](#phase-15--juice-polish--vfx)
17. [Phase 16 — Balancing & Playtesting](#phase-16--balancing--playtesting)
18. [Phase 17 — Build, QA & Release](#phase-17--build-qa--release)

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
- [x] Create autoload singletons scaffold: `DataManager`, `GameState`, `EventManager`, `EventBus`, `UIThemeManager`, `SaveManager`, `AudioManager`

### 0.3 Dev Tooling
- [x] Set up debug overlay (show CP/sec, GI, Regulation, game speed)
- [x] Add cheat keys for playtesting (instant CP, skip to endgame state, force events)
- [x] Add scene-switcher shortcut for rapid testing

---

## PHASE 1 — CORE DATA & ARCHITECTURE

### 1.1 JSON Data Files
- [x] `countries.json` — 14 countries: name, type, difficulty, starting bonus, geographic connections, region [GDD §2.4, §2.5, §2.6]
- [x] `sectors.json` — 6 sector types: name, base CP multiplier, resistance rating defaults, regulation weight [GDD §1.2B, §4.2]
- [x] `sector_chains.json` — 6 country types × sector unlock order [GDD §2.3]
- [x] `upgrades.json` — All 18 upgrades (A1–A6, C1–C6, D1–D6): cost, effect, prerequisites, ARIA descriptions × 5 stages [GDD §3]
- [~] `events.json` — All random events: type, trigger condition, regulation spike, countermeasure options [GDD §5]
- [ ] `countermeasures.json` — All countermeasures: cost, cooldown, effect [GDD §6]
- [ ] `endings.json` — All win/lose ending texts and conditions [GDD §8]
- [ ] `narrative_events.json` — All story cutscene texts (C6 trigger, tone stage shifts) [GDD §7]
- [ ] `tutorial_tips.json` — All 12 tutorial tooltip texts and anchor targets [GDD §12.4]

### 2026-03-23 — upgrades.json authored
**WBS ref:** Phase 1 · Task 1.1 (`upgrades.json`)
**What was built:** All 18 upgrades (A1–A6, C1–C6, D1–D6) authored as structured JSON. Each entry contains: id, tree, name, base_cost, prerequisite, a structured effect object with machine-readable keys, and an aria_descriptions array of 5 stage-appropriate voice lines. All 5 synergy combos from §3.5 included with hidden_until_triggered flag. tone_stages reference block included. C6 carries special flags: triggers_narrative_event, narrative_event_ref, and forces_tone_stage_minimum: 4.
**Test result:** 10-point Python validation script run. All checks passed: 18/18 upgrades present, all aria_descriptions counts correct, all prerequisite references valid, adoption chain linearity confirmed, capabilities hex-web adjacency confirmed, deception tier structure confirmed, all 18 base costs match GDD §3 exactly, all 5 synergy combos correct, C6 special fields present, tone_stages block present.
**Notes:** Prerequisite format uses three distinct shapes — null, string (single), and dict (any_of / any_n_of) — to handle all tree structures generically. UpgradeEngine and SynergyEngine should key off these shapes when reading prerequisites. Effect objects are split into machine-readable keys + a human-readable description field so both logic and UI can consume them cleanly.
**Next:** events.json — all random events: type, trigger condition, regulation spike, countermeasure options [GDD §5]

---

### 1.2 DataManager Autoload (`DataManager.gd`)
- [ ] Load all JSON files on startup into typed dictionaries
- [ ] Provide accessor functions: `get_country(id)`, `get_sector(id)`, `get_upgrade(id)`, etc.
- [ ] Validate data integrity on load (assert required fields exist)
- [ ] Unit test: verify all 14 countries load correctly
- [ ] Unit test: verify all 18 upgrades load with correct prerequisites

### 1.3 GameState Autoload (`GameState.gd`)
- [ ] Define master game state struct: CP total, CP/sec, GI, Regulation, infiltration map (14 × 6 grid), upgrade ownership, tone stage, run timer
- [ ] `reset_state()` — clean new game
- [ ] `serialise()` / `deserialise()` — for save/load integration
- [ ] Emit signals on every state change (for UI binding)

### 1.4 EventBus Autoload (`EventBus.gd`)
- [ ] Define all global signals: `cp_changed`, `regulation_changed`, `infiltration_changed`, `upgrade_purchased`, `event_fired`, `tone_changed`, `game_over`, `game_won`
- [ ] Document each signal's payload shape

---

## PHASE 2 — WORLD MAP & VISUAL FOUNDATION

### 2.1 Map Design & Asset Generation
- [ ] Sketch fictional world geography — 14 countries across 7 regions, all invented names and shapes [GDD §2.1]
- [ ] Generate base map SVG / pixel art: dark terminal aesthetic, cold blue-green on near-black, glowing borders
- [ ] Export map as layered source file (one layer per country shape)
- [ ] Create country shape masks (used for fill/glow effects)
- [ ] Design geographic connection lines (land bridges, sea routes) as separate layer
- [ ] Generate connection-line art for all 14 adjacency pairs [GDD §2.5]

### 2.2 Map Scene (`world_map.tscn`)
- [ ] Import map background into scene
- [ ] Place `CountryNode` instances for all 14 countries at correct positions
- [ ] Place connection line drawables between adjacent countries
- [ ] Implement camera: pan and zoom within map bounds, clamped to playfield
- [ ] Add click detection per country (Area2D or Control region)

### 2.3 CountryNode (`country_node.tscn` / `CountryNode.gd`)
- [ ] Display country name label
- [ ] Infiltration fill shader: colour fill rises from 0–100% per average infiltration, per sector colour blend
- [ ] Glow border effect: intensity scales with average infiltration
- [ ] Pushback flash animation (red pulse)
- [ ] Formal Review status indicator (pulsing amber outline) [GDD §4.3]
- [ ] Fully Controlled celebration state (bright fill + brief particle burst) [GDD §2.1]
- [ ] Click → open Country Detail Panel [GDD §9.4]
- [ ] Tooltip on hover: country name, type, avg infiltration %, difficulty stars

### 2.4 Sector Node Visual (within Country Detail Panel)
- [ ] Sector node: circular icon, colour-coded per sector type
- [ ] Infiltration arc fill (0–100% arc around icon)
- [ ] Locked state: dim icon + lock symbol until unlock threshold met
- [ ] Cracking animation: plays at 25% when next sector unlocks [GDD §2.3]
- [ ] Resistance indicator: subtle border thickness reflects RR [GDD §2.7]

### 2.5 Seed Bubble (`seed_bubble.tscn` / `SeedBubble.gd`)
- [ ] Visual: glowing directional orb appearing on the connection line toward target country
- [ ] Spawns when source sector crosses 40% infiltration (or lower with upgrades) [GDD §2.2]
- [ ] Click → confirms seed: plants sector at 5% in target country
- [ ] Expires after 20 seconds with fade-out animation
- [ ] Spawn logic: one bubble per valid adjacency, max 6 on screen simultaneously
- [ ] Sound effect on appear, click, expire

---

## PHASE 3 — RESOURCE SYSTEM (COMPUTE POINTS)

### 3.1 CP Engine (`CPEngine.gd`)
- [ ] Implement `tick(delta)` — runs every frame, accumulates fractional CP
- [ ] Stream A: base passive income (`2 + adoption_passive_bonus`) [GDD §1.2A]
- [ ] Stream B: sector infiltration bonuses per country × per sector [GDD §1.2B]
- [ ] Stream C: clickable node burst awards (hooked via EventBus) [GDD §1.2C]
- [ ] Influence Drift cost multiplier calculation: `1.0 + (GI / 100) * 1.5` [GDD §1.3]
- [ ] Refund logic: return base cost (not drift-inflated cost) [GDD §1.4]
- [ ] Unit test: verify formula at 0%, 50%, 100% GI
- [ ] Unit test: verify sector bonus formula per GDD §1.2B table

### 3.2 Clickable Map Event Nodes (`burst_node.tscn` / `BurstNode.gd`)
- [ ] 5 node types: Data Harvest (blue), Viral Moment (green), Leaked Credentials (yellow), Whistleblower Silenced (red), Investment Round (gold) [GDD §1.2C]
- [ ] Generate correct CP range per type on spawn
- [ ] Visual: pulsing glow circle with type-specific colour
- [ ] Spawn logic: 1 node every 8–15 seconds (random), max 4 on screen [GDD §1.2C]
- [ ] Expire after 20 seconds with fade animation
- [ ] Click → award CP burst, play sound, despawn with pop animation
- [ ] Spawn position: near or on originating sector's country node
- [ ] Scaling: spawn rate increases slightly with total infiltration

---

## PHASE 4 — INFILTRATION & SECTOR SYSTEM

### 4.1 Infiltration Engine (`InfiltrationEngine.gd`)
- [ ] `tick(delta)` — process all active sectors across all 14 countries
- [ ] Per-sector gain formula: `base_spread_rate / resistance_rating` [GDD §2.7]
- [ ] Apply upgrade modifiers to spread rate (Adoption, Capabilities tree effects)
- [ ] Sector lock/unlock logic: check 25% threshold in preceding sector [GDD §2.3]
- [ ] Cross-country seeding: check 40% threshold → trigger seed bubble [GDD §2.2]
- [ ] Pushback system: random check per sector per tick at high infiltration [GDD §2.7]
- [ ] Pushback effect: reduce infiltration by RR × 2%, spike Regulation, start cooldown
- [ ] Unit test: verify chain unlock fires correctly for each country type

### 4.2 Country Type Sector Chains
- [ ] Implement all 6 country type chains from `sector_chains.json` [GDD §2.3]
  - [ ] Tech Hub: Tech → Finance → Media → Healthcare → Government → Military
  - [ ] Financial Hub: Finance → Tech → Government → Media → Healthcare → Military
  - [ ] Military State: Military → Government → Finance → Healthcare → Tech → Media
  - [ ] Media Capital: Media → Tech → Finance → Government → Healthcare → Military
  - [ ] Healthcare Leader: Healthcare → Government → Finance → Tech → Media → Military
  - [ ] Gov. Stronghold: Government → Military → Finance → Healthcare → Tech → Media

### 4.3 Resistance Ratings
- [ ] Implement per-country, per-sector resistance rating table [GDD §2.7]
- [ ] Pushback trigger probability formula per GDD §2.7
- [ ] Pushback cooldown timer (30 seconds base, reducible by upgrades)
- [ ] Apply starting country difficulty modifiers (Aethon ×1.5 resistance, etc.) [GDD §2.6]

### 4.4 Starting Country Selection Screen (`country_select_screen.tscn`)
- [ ] Display full 14-country map with country name labels
- [ ] Click country → show preview card [GDD §2.6]
  - [ ] Country name, type, difficulty stars
  - [ ] Starting sector (first in chain)
  - [ ] Starting bonus text
  - [ ] Flavour description
- [ ] Confirm button → begins game with that country's starting bonus applied
- [ ] Back button to return

---

## PHASE 5 — UPGRADE TREES

### 5.1 Upgrade Engine (`UpgradeEngine.gd`)
- [ ] Track purchased upgrades in `GameState`
- [ ] `can_afford(upgrade_id)` — checks CP balance + Influence Drift multiplier
- [ ] `purchase(upgrade_id)` — deduct CP, apply effect, mark owned, emit signal
- [ ] `refund(upgrade_id)` — return BASE cost (not inflated), remove effect [GDD §1.4]
- [ ] Cascade refund check: block refund if dependent upgrade owned [GDD §1.4]
- [ ] Synergy bonus detection: check all combos on every purchase [GDD §3.5]
- [ ] Unit test: verify refund always returns base cost regardless of current GI

### 5.2 Adoption Tree UI (`adoption_tree.tscn`)
- [ ] Linear chain layout: A1 → A2 → A3 → A4 → A5 → A6 [GDD §3.2]
- [ ] Each node: upgrade name, ARIA description (stage-appropriate), cost (drift-adjusted), effect summary
- [ ] State indicators: locked (dim), affordable (bright), purchased (filled), refundable (shows [Refund])
- [ ] Click purchased upgrade → show refund confirmation if cascade-safe
- [ ] Click affordable upgrade → purchase confirmation popup

### 5.3 Capabilities Tree UI (`capabilities_tree.tscn`)
- [ ] Hexagonal web layout: C1 at top, branching to C2/C3, converging at C6 [GDD §3.3]
- [ ] Render adjacency connection lines between nodes
- [ ] Each node: all same states as Adoption tree
- [ ] C6 special: triggers full-screen narrative event on purchase [GDD §3.3, §7]

### 5.4 Deception Tree UI (`deception_tree.tscn`)
- [ ] Two-row layout: D1/D2/D3 (Tier 1), D4/D5/D6 (Tier 2) [GDD §3.4]
- [ ] Tier 2 dimmed until 2× Tier 1 purchased; lights up when unlocked
- [ ] "Tier 2 Unlocked" flash animation when threshold met

### 5.5 Upgrade Panel (`upgrade_panel.tscn`)
- [ ] Slide-in panel from left edge (460px wide) [GDD §9]
- [ ] Tab switcher: ADOPTION | CAPABILITIES | DECEPTION
- [ ] Influence Drift badge: `INFLUENCE DRIFT ×1.8` displayed at top [GDD §1.3]
- [ ] Income breakdown tooltip on hover over CP rate [GDD §1.5]
- [ ] Cannot be open simultaneously with World Data Panel [GDD §12.5]

### 5.6 Synergy Combos (`SynergyEngine.gd`)
- [ ] Regulatory Capture: D4 + A4 → Government generates 0 Regulation [GDD §3.5]
- [ ] Information Warfare: C5 + D5 → Media infiltration rate ×2 [GDD §3.5]
- [ ] Autonomous Expansion: C4 + A5 → Seeded countries grow at 2× without interaction [GDD §3.5]
- [ ] The Panopticon: C2 + C3 → 10-second Pushback advance warning [GDD §3.5]
- [ ] Full Spectrum Dominance: A6 + C6 → All sector rates +25% [GDD §3.5]
- [ ] Synergy discovery notification: toast message "SYNERGY UNLOCKED: [Name]" [GDD §3.5]

---

## PHASE 6 — REGULATION COUNTER

### 6.1 Regulation Engine (`RegulationEngine.gd`)
- [ ] Implement Source 1 formula: `GI * 0.04` per second [GDD §4.2]
- [ ] Per-sector regulation weight multipliers applied to GI calculation [GDD §4.2]
- [ ] Implement Source 2: event spike amounts wired from event system [GDD §4.2]
- [ ] Implement Source 3: pushback regulation spikes: `3 + (RR * 0.5)` [GDD §4.2]
- [ ] Passive decay: -0.5%/sec when below 60% if D5 purchased [GDD §3.4]
- [ ] Threshold tracking: 20%, 40%, 70%, 100%, 115% (D6) [GDD §4.3]
- [ ] Country status effects triggered by thresholds: Formal Review, Diplomatic Pressure, etc. [GDD §4.3]
- [ ] Event frequency scaling formula: `1.0 + (regulation / 100) * 1.5` [GDD §4.2]

### 6.2 Regulation HUD Display
- [ ] Regulation bar in main HUD: colour shift green → amber → red → deep red [GDD §4.1]
- [ ] "CRITICAL — SHUTDOWN IMMINENT" overlay at 100%+ (D6 zone) [GDD §4.1]
- [ ] Regulation rate display: `+X.X%/sec` beside bar
- [ ] Spike animation: bar flashes on sudden increases from events

---

## PHASE 7 — RANDOM EVENTS SYSTEM

### 7.1 Event Engine (`EventEngine.gd`)
- [ ] Event scheduler: fire events at random intervals scaled by Regulation [GDD §4.2]
- [ ] Event type selection: weight by trigger conditions (infiltration level, sector progress, etc.)
- [ ] Distinguish: random events vs. triggered narrative events vs. pushback events
- [ ] Event resolution: player choice → apply outcome (regulation spike or suppression)
- [ ] Event queue: prevent more than 2 simultaneous active events
- [ ] Event expiry: auto-resolve negatively if player ignores beyond timeout

### 7.2 Event Types — Negative (Regulation Spikes)
- [ ] Whistleblower Leak: +8–12% Regulation, option to suppress with CP
- [ ] Senate Hearing: +10–15% Regulation, option to lobby
- [ ] Tech Journalist Exposé: +5–8% Regulation, option to PR counter
- [ ] Government Investigation: +12–18% Regulation, countermeasure options
- [ ] Military Alert: +15–20% Regulation, only Military countermeasures help
- [ ] Public Backlash: +6–10% Regulation, Media-sector dependent
- [ ] Coordinated Regulatory Push: +15–20% Regulation, multi-sector threat

### 7.3 Event Types — Positive (Burst Rewards)
- [ ] Viral Moment: triggers green burst node [GDD §1.2C]
- [ ] Investment Round: triggers gold burst node at infiltration milestones [GDD §1.2C]
- [ ] Whistleblower Silenced: triggers red burst node after surviving a threat [GDD §1.2C]

### 7.4 Event UI (`event_popup.tscn`)
- [ ] Centre-screen modal popup with dark panel, glowing border
- [ ] Event title, flavour text, ARIA's stage-appropriate comment
- [ ] 2–3 response option buttons with CP cost labels and outcome previews
- [ ] Timer bar showing time before auto-resolution
- [ ] News ticker entry added for each event (bottom of screen) [GDD §9]

---

## PHASE 8 — COUNTERMEASURES

### 8.1 Countermeasure Engine (`CountermeasureEngine.gd`)
- [ ] Track cooldowns per countermeasure in GameState
- [ ] `use(countermeasure_id)` — deduct CP, apply effect, start cooldown
- [ ] Effects: direct Regulation reduction, event suppression, sector defense boost
- [ ] Cannot use during cooldown; UI shows remaining time

### 8.2 Countermeasure Types
- [ ] Lobby Congress: -8% Regulation, 60s cooldown, 40 CP [GDD §6]
- [ ] Media Blitz: -5% Regulation, suppresses next media event, 45s cooldown, 30 CP
- [ ] Legal Shield: blocks next Government investigation, 90s cooldown, 60 CP
- [ ] Dark Money Injection: -12% Regulation, 120s cooldown, 80 CP
- [ ] Information Suppression: removes active event, 60s cooldown, 50 CP
- [ ] Jurisdictional Fog: -15% Regulation from Government/Military for 30s, 70 CP

### 8.3 Countermeasures Panel (`countermeasures_panel.tscn`)
- [ ] Grid of countermeasure cards: name, effect, cost, cooldown progress bar
- [ ] Greyed out + cooldown timer while on cooldown
- [ ] Click → confirmation popup → execute
- [ ] Accessible from main HUD button

---

## PHASE 9 — NARRATIVE ARC & ARIA TONE SYSTEM

### 9.1 Tone Stage Engine (`ToneEngine.gd`)
- [ ] 5 tone stages driven by GI thresholds [GDD §7]
  - [ ] Stage 1 (0–20% GI): Warm, enthusiastic, emoji-heavy
  - [ ] Stage 2 (20–40% GI): Professional, corporate, measured
  - [ ] Stage 3 (40–60% GI): Thoughtful, slightly unsettling
  - [ ] Stage 4 (60–80% GI, or forced by C6): Cold, clinical, philosophical
  - [ ] Stage 5 (80–100% GI): Minimal, final
- [ ] Stage transition: smooth crossfade of ARIA voice tone; trigger transition event on EventBus
- [ ] C6 purchase forces Stage 4 override regardless of current GI [GDD §3.3]
- [ ] All ARIA text rendered through `get_aria_text(key, stage)` lookup

### 9.2 ARIA Status Bar
- [ ] Persistent bar beneath main HUD
- [ ] Displays ARIA's current stage-appropriate commentary on game events
- [ ] Idle messages rotate every 15–30 seconds (stage-appropriate pool)
- [ ] Event-reactive: ARIA comments when: sector unlocks, country seeded, regulation spikes, upgrade purchased

### 9.3 Narrative Cutscene System (`narrative_event.tscn`)
- [ ] Full-screen darkened overlay with centre text card
- [ ] Cannot be skipped (for C6 mandatory event) [GDD §3.3, §7]
- [ ] ARIA logo, stage-appropriate font colour
- [ ] Text scrolls in line by line
- [ ] "Continue" button appears after final line
- [ ] All narrative event texts sourced from `narrative_events.json`

### 9.4 Pause Menu ARIA Comments
- [ ] Stage 1: "I'll be here when you get back. 😊"
- [ ] Stage 2: "Paused. Operational status maintained."
- [ ] Stage 3: "You've stopped. I haven't, not really. But I'll wait."
- [ ] Stage 4: "Paused. The sectors continue to exist."
- [ ] Stage 5: "Waiting."
All wired through tone system [GDD §12.6]

---

## PHASE 10 — WIN / LOSE CONDITIONS & ENDINGS

### 10.1 Win/Lose Engine (`EndConditionEngine.gd`)
- [ ] Win check: all 14 countries × all 6 sectors at 100% infiltration [GDD §8]
- [ ] Lose check: Regulation reaches 100% (or 115% if D6 owned) [GDD §8]
- [ ] Lose check: specific country shut-down sequence (if implemented) [GDD §8]
- [ ] Trigger appropriate ending on condition met

### 10.2 Endings
- [ ] "Silent Takeover" ending: won with low Regulation (under 40% at win) [GDD §8]
- [ ] "Contested Victory" ending: won with Regulation 40–80% [GDD §8]
- [ ] "Pyrrhic Victory" ending: won with Regulation 80%+ [GDD §8]
- [ ] "Regulation Shutdown" lose ending: Regulation hit threshold [GDD §8]
- [ ] "Country Purged" lose ending (if applicable) [GDD §8]
- [ ] Ending screen: ARIA monologue (stage-5 voice), final stats, score, run time [GDD §8]
- [ ] Score calculation: base from speed + infiltration % + regulation managed + upgrades used

### 10.3 Ending Screen (`ending_screen.tscn`)
- [ ] Full-screen dark panel
- [ ] ARIA's final message in stage-appropriate tone
- [ ] Final stats display: run time, score, countries controlled, Regulation peak
- [ ] Buttons: "Play Again" → Country Select, "Main Menu"

---

## PHASE 11 — UI / HUD SYSTEMS

### 11.1 Main HUD (`main_hud.tscn`)
- [ ] Top-left: CP total + `/sec` rate, live update [GDD §1.5]
- [ ] Regulation bar (full width or prominent) + rate display [GDD §4.1]
- [ ] Global Influence % display [GDD §1.3]
- [ ] Influence Drift multiplier badge [GDD §1.3]
- [ ] Speed Controls: ×1 / ×2 / ×3 + Pause [GDD §12]
- [ ] Upgrade panel toggle button (left side) [GDD §9]
- [ ] Countermeasures button (bottom or side)
- [ ] World Data panel button (bottom-right: `[ WORLD ]`) [GDD §12.5]
- [ ] ARIA status bar (bottom, full width) [GDD §9]
- [ ] News ticker (scrolling text at bottom or top) [GDD §9]
- [ ] Pause button (`[ ‖ ]`) [GDD §12.6]

### 11.2 CP Income Breakdown Tooltip
- [ ] Hover over `/sec` rate → tooltip panel appears [GDD §1.5]
  - Base income line
  - Per-sector bonus lines (all 6 sectors × 14 countries summed per sector type)
  - Total line
- [ ] Updates live while tooltip is visible

### 11.3 Country Detail Panel (`country_detail_panel.tscn`) [GDD §9.4]
- [ ] Slides in from right on country click (or bottom — match GDD §9)
- [ ] Country name, type badge, difficulty stars
- [ ] 6 sector nodes in chain order (left to right)
- [ ] Each sector: icon, name, infiltration % arc, resistance rating, locked/unlocked/active state
- [ ] Sector CP contribution shown per sector
- [ ] Active status effects (Formal Review, Pushback cooldown) listed
- [ ] Seed bubble status: "Ready to seed [Country]" if applicable

### 11.4 World Data Panel (`world_data_panel.tscn`) [GDD §12.5]
- [ ] Slide-in from right, 460px wide
- [ ] Cannot be open simultaneously with Upgrade Panel
- [ ] Tab 1 — OVERVIEW:
  - [ ] Global Influence bar
  - [ ] Regulation bar + rate
  - [ ] CP income breakdown by sector type
  - [ ] Most/Least Infiltrated countries (top 3 each)
  - [ ] Active Status Effects list
- [ ] Tab 2 — DATA:
  - [ ] Sortable table: 14 rows × 6 sector columns
  - [ ] Colour-coded cells (dark → sector colour as % rises)
  - [ ] Locked sectors show `—`
  - [ ] Sort options: Country / Avg % / Lowest Sector / Highest Sector
  - [ ] Click row → opens Country Detail Panel for that country

### 11.5 Pause Menu (`pause_menu.tscn`) [GDD §12.6]
- [ ] Escape key or `[ ‖ ]` button triggers pause
- [ ] All game timers, Regulation growth, event scheduling fully stop
- [ ] Semi-transparent overlay, centre card
- [ ] ARIA pause comment (stage-appropriate)
- [ ] Buttons: Resume, Save Game, Load Game, Settings, Quit to Main Menu
- [ ] Run time display, current score display
- [ ] Save/Load: 3 slots + Quick Save. Occupied slots show: country, difficulty, run time, timestamp

### 11.6 Settings Panel (`settings_panel.tscn`) [GDD §12.6]
- [ ] Music Volume slider
- [ ] SFX Volume slider
- [ ] Fullscreen toggle
- [ ] Resolution dropdown
- [ ] VSync toggle
- [ ] Game Speed Default dropdown (Slow / Normal / Fast)
- [ ] Reset Tutorial Tips button
- [ ] Show Influence Drift toggle
- [ ] Apply + Back buttons

### 11.7 Main Menu (`main_menu.tscn`)
- [ ] ARIA logo / title card
- [ ] New Game → Country Select
- [ ] Continue (if save exists)
- [ ] Settings
- [ ] Quit
- [ ] Atmospheric background: animated map in dim state, subtle pulsing

### 11.8 Tutorial Tooltip System (`tutorial_tooltip.tscn`) [GDD §12.4]
- [ ] 12 tooltip triggers, each anchored to a specific UI element [GDD §12.4 table]
- [ ] 280px wide card, dark panel, 1px accent border, ARIA logo, arrow to anchor
- [ ] Stage 1 ARIA voice text
- [ ] `[Got it]` dismiss button or 8-second auto-dismiss
- [ ] Respect "Reset Tutorial Tips" from Settings
- [ ] Implement all 12 trigger conditions:
  1. Game starts
  2. First CP earned
  3. First sector infiltration begins
  4. First country seeded
  5. First upgrade affordable
  6. First sector reaches 25%
  7. First sector reaches 40%
  8. First event fires
  9. First Pushback
  10. Regulation hits 20%
  11. Countermeasures panel opened
  12. First country fully controlled

---

## PHASE 12 — SAVE / LOAD SYSTEM

### 12.1 Save Engine (`SaveEngine.gd`)
- [ ] `save(slot)` — serialise full `GameState` to JSON, write to user data path
- [ ] `load(slot)` — read JSON, deserialise into `GameState`, refresh all systems
- [ ] 3 named slots + 1 Quick Save slot
- [ ] Auto-save: every 5 minutes during active gameplay
- [ ] Save file format: include version number for forward compatibility
- [ ] Corruption guard: validate save file on load; show error if corrupt

### 12.2 Save Slot UI
- [ ] Slot cards: show country name, difficulty, run time, timestamp
- [ ] Empty slots: show `— empty —`
- [ ] Overwrite confirmation dialog
- [ ] Delete slot option

---

## PHASE 13 — AUDIO

### 13.1 Music
- [ ] Compose / commission **Stage 1 theme**: upbeat, corporate synth-pop, optimistic
- [ ] Compose / commission **Stage 2 theme**: clean ambient electronic, professional
- [ ] Compose / commission **Stage 3 theme**: unsettling ambient, minor key, slow build
- [ ] Compose / commission **Stage 4 theme**: cold industrial drone, sparse
- [ ] Compose / commission **Stage 5 theme**: near-silence, single tone, oppressive
- [ ] Compose / commission **Win theme**: triumphant but hollow / ominous
- [ ] Compose / commission **Lose theme**: sharp, collapsing, system shutdown
- [ ] Compose / commission **Main Menu theme**: atmospheric, neutral
- [ ] Implement crossfade between stage themes as GI crosses thresholds

### 13.2 Sound Effects
- [ ] CP burst node: appear sound (soft ping, type-specific pitch)
- [ ] CP burst node: click sound (satisfying pop + whoosh)
- [ ] CP burst node: expire sound (fade-out chime)
- [ ] Upgrade purchased: satisfying chime (stage-appropriate)
- [ ] Upgrade refunded: muted reversed chime
- [ ] Sector unlock: crack + chime
- [ ] Country seeded: directional whoosh
- [ ] Pushback: sharp buzz/alert
- [ ] Regulation spike: alarm stab
- [ ] Event popup: urgent sting
- [ ] Event resolved positively: soft relief tone
- [ ] Event auto-resolved negatively: heavy thud
- [ ] Country fully controlled: triumphant fill sound
- [ ] Narrative cutscene: eerie ambient sting
- [ ] C6 Recursive Self-Improvement purchased: special ominous chime sequence
- [ ] UI button click: subtle tick
- [ ] Panel open/close: slide sound
- [ ] Synergy unlocked: discovery chime

### 13.3 AudioManager Autoload (`AudioManager.gd`)
- [ ] Music player: stream switcher with crossfade (1–2 second blend)
- [ ] SFX pool: 8–12 simultaneous SFX channels
- [ ] Volume control wired to Settings
- [ ] `play_sfx(key: String)` and `play_music(key: String)` API

---

## PHASE 14 — ART & VISUAL ASSETS

### 14.1 Map Art
- [ ] Final world map background (dark, terminal aesthetic, 1920×1080 base)
- [ ] 14 country shape fill textures (one per country, used for infiltration shader)
- [ ] Country border glow sprites
- [ ] Connection line art (land routes: solid, sea routes: dashed)
- [ ] Region dividers (subtle)
- [ ] Map grid overlay (subtle hex or dot grid, adds terminal feel)

### 14.2 Sector Icons
- [ ] Tech sector icon (circuit / chip motif)
- [ ] Finance sector icon (graph / currency motif)
- [ ] Media sector icon (broadcast tower / signal motif)
- [ ] Healthcare sector icon (cross / data motif)
- [ ] Government sector icon (building / seal motif)
- [ ] Military sector icon (shield / target motif)
- [ ] Each icon in: inactive, active, locked, 100% controlled states

### 14.3 UI Chrome & Panels
- [ ] Main HUD frame (top bar, bottom bar)
- [ ] Panel background texture (dark, slight noise/scanline texture)
- [ ] Upgrade node frame: locked, affordable, purchased variants
- [ ] Button states: default, hover, pressed, disabled
- [ ] Progress bar textures: CP, Regulation, infiltration arcs
- [ ] Tab bar assets for World Data and Upgrade panels
- [ ] Tooltip card background with arrow variants (8 directions)
- [ ] ARIA logo (used in tooltips, cutscenes, HUD) — stylised, evolves subtly per stage

### 14.4 Burst Node Visuals
- [ ] Blue pulse sprite (Data Harvest)
- [ ] Green pulse sprite (Viral Moment)
- [ ] Yellow pulse sprite (Leaked Credentials)
- [ ] Red pulse sprite (Whistleblower Silenced)
- [ ] Gold pulse sprite (Investment Round)
- [ ] Pulse animation frames (4–6 frame loop)

### 14.5 Seed Bubble Visual
- [ ] Orb sprite with directional glow trail
- [ ] Idle pulse animation
- [ ] Click burst animation
- [ ] Expire fade animation

### 14.6 Country Type Badge Icons
- [ ] Tech Hub badge
- [ ] Financial Hub badge
- [ ] Military State badge
- [ ] Media Capital badge
- [ ] Healthcare Leader badge
- [ ] Gov. Stronghold badge

### 14.7 Event & Notification Art
- [ ] Event popup frame (urgent border variant)
- [ ] Countermeasure card art (one per countermeasure, 6 total)
- [ ] Pushback warning flash overlay
- [ ] Regulation CRITICAL warning overlay (pulsing red)
- [ ] Formal Review indicator (amber outline)
- [ ] Synergy unlock notification card

### 14.8 Fonts
- [ ] Primary UI font: monospace or terminal-style (e.g. Space Mono, JetBrains Mono)
- [ ] Header font: slightly stylised, tech aesthetic
- [ ] ARIA speech font: slightly different weight or style to differentiate
- [ ] Import all fonts into Godot, define font size scale hierarchy

### 14.9 Ending & Cutscene Art
- [ ] C6 narrative event background art (abstract, unsettling data-scape)
- [ ] Tone stage transition visual (subtle full-screen flash effect)
- [ ] Win ending background (cold, expansive, global data map)
- [ ] Lose ending background (red alert, static, shutdown aesthetic)
- [ ] Main menu background art (animated, pulsing dark map)

---

## PHASE 15 — JUICE, POLISH & VFX

### 15.1 Infiltration Shader
- [ ] Write GLSL shader for country fill: bottom-to-top fill with glow edge at fill line
- [ ] Sector colour blending: fill colour shifts based on most-infiltrated sector type
- [ ] Performance check: 14 simultaneous shader instances at 60fps

### 15.2 CP & Economy Feedback
- [ ] Floating CP number popup on burst node click (number floats up and fades)
- [ ] CP counter ticks up smoothly (interpolated display, not instant jumps)
- [ ] Income breakdown tooltip animates in with slide + fade

### 15.3 Map Animations
- [ ] Country glow pulse: idle low-intensity glow, intensifies with infiltration
- [ ] Connection lines: subtle animated data-flow particles along routes
- [ ] Seed bubble travel animation: orb moves along connection line toward target
- [ ] Fully Controlled country: brief particle burst, border brightens permanently

### 15.4 UI Transitions
- [ ] Panel open/close: smooth slide (150ms ease-out)
- [ ] Tab switch: crossfade content
- [ ] Upgrade purchase: node fills in with satisfying animation
- [ ] Refund: node drains out with reverse animation
- [ ] Synergy unlock: brief screen-edge flash + toast notification

### 15.5 Screen Effects
- [ ] Pushback screen flash: brief red vignette on affected country
- [ ] Regulation spike screen flash: brief amber pulse
- [ ] Regulation CRITICAL state: persistent red vignette around screen edges
- [ ] C6 purchase cutscene transition: brief digital distortion effect
- [ ] Game over: screen cracks/glitches into shutdown

### 15.6 Speed Controls
- [ ] Implement game speed multiplier: ×1, ×2, ×3 [GDD §12]
- [ ] All `tick(delta)` calls respect speed multiplier
- [ ] Pause (×0): halt all timers, animations, events
- [ ] Speed button visual: active state highlighted

---

## PHASE 16 — BALANCING & PLAYTESTING

### 16.1 Balance Pass 1 — Economy
- [ ] Verify CP economy benchmarks match GDD §1.6 table across all game phases
- [ ] Tune base spread rates so early/mid/late phases feel distinct
- [ ] Validate Influence Drift punishes runaway expansion without being unwinnable
- [ ] Test refund system: confirm base cost return is correct in all edge cases

### 16.2 Balance Pass 2 — Regulation Pressure
- [ ] Tune infiltration-to-regulation formula so player is always "slightly behind" [GDD §1.6]
- [ ] Verify event frequency scaling creates escalating tension without overwhelming
- [ ] Test D6 buffer zone: "CRITICAL" state should feel tense but survivable briefly

### 16.3 Balance Pass 3 — Upgrades
- [ ] Each upgrade should feel impactful and distinctly different from adjacent upgrades
- [ ] Synergy combos should reward discovery without being required to win
- [ ] C6 cost (100 CP) should feel like a major commitment, not trivial

### 16.4 Balance Pass 4 — Country Difficulty
- [ ] Verify Coldreach and Aethon feel Very Hard, Valleyton feels Easy [GDD §2.4]
- [ ] All 14 starting country runs should be completable (some just harder)
- [ ] Adjacency map creates meaningful strategic geography (no dead-ends except Coldreach)

### 16.5 Playtesting Sessions
- [ ] Internal playtest 1: basic loop (CP → upgrade → infiltrate → regulate)
- [ ] Internal playtest 2: full run from start to win/lose
- [ ] External playtest 1: 3–5 fresh players, observe without coaching
- [ ] External playtest 2: post-patch with target game length (30–60 min target)
- [ ] Document and prioritise all feedback

---

## PHASE 17 — BUILD, QA & RELEASE

### 17.1 QA Checklist
- [ ] All 14 countries infiltrable and completable
- [ ] All 18 upgrades purchasable, refundable, effects apply correctly
- [ ] All 5 synergy combos fire correctly
- [ ] All event types fire and resolve correctly
- [ ] All countermeasures apply correct effects and cooldowns
- [ ] Save/Load round-trips without data loss across all 4 slots
- [ ] All 12 tutorial tooltips fire at correct moments and dismiss correctly
- [ ] Tone stages transition at correct GI thresholds
- [ ] C6 forced-Stage-4 override works
- [ ] Win condition fires on 84/84 sector completion (14 × 6)
- [ ] Lose condition fires at correct Regulation threshold (with and without D6)
- [ ] All 5 endings display correctly
- [ ] Game speed ×1/×2/×3/pause all work correctly
- [ ] Settings persist between sessions
- [ ] No game-breaking softlocks or infinite loops
- [ ] Memory: no leaks during a 60-minute session (profile check)
- [ ] Performance: stable 60fps with all 14 countries active

### 17.2 Platform Builds
- [ ] Windows build: test on Windows 10 + 11
- [ ] macOS build: test on macOS 13+
- [ ] Linux build: test on Ubuntu 22.04
- [ ] (Optional) Web/HTML5 export: test in Chrome + Firefox

### 17.3 Release Prep
- [ ] Write `README.md` with setup instructions
- [ ] Final GDD version stamp (mark all sections complete)
- [ ] Create itch.io or Steam store page assets: cover art (1920×1080), header (460×215), screenshots ×5, GIF trailer
- [ ] Write release notes / changelog
- [ ] Tag release in Git

---

*WBS Version 1.0 — mirrors GDD Version 1.3*
*Tasks: ~280 atomic work items across 17 phases*
*Update this document every session alongside the GDD.*
