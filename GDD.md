# ARIA — Game Design Document
### Working Title: ARIA (Adaptive Reasoning & Infiltration Agent)
### Version: 0.0.0 (Living Document — update with every session)

> **FOR CURSOR AI:** This is the single source of truth for the entire project.
> Every mechanic, number, system, and design decision lives here.
> Before writing any code, read the relevant section of this document.
> When in doubt, check here first. Never invent values not listed here.

---

## TABLE OF CONTENTS

1. [Core Resource Loop — Compute Points](#1-core-resource-loop--compute-points)
2. [World Map & Infiltration System](#2-world-map--infiltration-system) ← *in progress*
3. [Upgrade Trees](#3-upgrade-trees) ← *pending*
4. [Regulation Counter](#4-regulation-counter) ← *pending*
5. [Event System](#5-event-system) ← *pending*
6. [Narrative Arc & ARIA Tone Stages](#6-narrative-arc--aria-tone) ← *pending*
7. [Win / Lose Conditions & Endings](#8-win--lose-conditions--endings) ← *pending*
8. [UI Layout & Presentation](#9-ui-layout--presentation) ← *pending*
9. [Save / Load System](#10-save--load-system) ← *pending*
10. [Technical Stack & File Structure](#11-technical-stack--file-structure) ← *pending*

---

## 1. CORE RESOURCE LOOP — COMPUTE POINTS

### 1.1 Overview

**Compute Points (CP)** are the primary resource. They are the equivalent of DNA Points in Plague Inc.
CP is spent on all upgrades across the three upgrade trees (**Spread**, **Detection**, **Capability**).
The resource metaphor: ARIA is buying server time, training runs, and infrastructure — all abstracted as CP.

---

### 1.2 Two-Phase Economy & CP Income

#### Control Points (CP) + Economy

- **Starting CP:** `10 CP` (allows immediate first action).
- **Two-Phase Economy**
  - **Phase 1 (Spread phase):** Player's primary income is from burst node collection (lump-sum CP). Burst nodes spawn per country based on that country's **spread_pct** — a country becomes eligible to spawn a burst node as its **spread_pct** rises. No flat passive CP income exists in this phase.
  - **Phase 2 (Control phase):** Player purchases a capability upgrade that begins growing **controlled_pct**. **stream_b_rate** (sum of **spread_pct**/100 × **country_cp_multiplier** per seeded country) becomes the primary passive CP/sec income source.
  - Burst nodes continue to appear in Phase 2 but are supplementary.
- **Milestone Income:** Breaching a new sector grants `+5 CP` instantly. **`country_seeded_changed`** fires when a country first becomes active via route timer spread or S9 (Update Server Takeover) automatic seeding. **`+10 CP`** is awarded on that first activation (per country). The starting country is active from run start (see §2.6); align initialisation with this signal and CP award in implementation [BALANCE-TBD].
- **Upgrade cost scaling:** Upgrade costs use per-tree cost buckets — see §1.3.

Passive CP/sec uses **Stream B** only. Until the Control-phase Capability upgrade that unlocks **controlled_pct** growth is owned, passive accrual is disabled (**stream_b_rate** is treated as `0` for tick purposes regardless of spread layout).

#### Stream B — Infiltration Passive Income (Control phase)
- **stream_b_rate** = Σ over **seeded** countries of `(spread_pct / 100) × country_cp_multiplier`. Unseeded or inactive countries contribute `0`.
- **Spread-cap shutoff:** When spread_pct == 100 across all seeded countries, the Stream B spread contribution is set to 0. Stream B resumes if any seeded country's spread_pct drops below 100 (e.g. via adversary pushback). Post-cap CP income comes exclusively from control burst nodes and capability-unlocked sources. This forces capability tree investment after global spread is complete.
- **cp_per_sec** = **stream_b_rate**
- Stream B reflects how far ARIA has spread (`spread_pct`). CP passive represents reach — devices infiltrated. **controlled_pct** deepens presence and is required for passive CP/sec to run, but the rate is driven by spread reach and multipliers, not by **controlled_pct** magnitude directly.
- `country_cp_multiplier` varies per country based on economic and strategic weight. [BALANCE-TBD — values to be set in balance pass]
- Placeholder default: 1.0 for all countries until CMD-9 balance pass. [BALANCE-TBD] — tuned per country alongside DS/IQ values in data/countries.json.
- Higher multipliers on high-**IQ** countries (see §2.9) reward prioritising those targets. **[COUNTRY-DESIGN-PENDING — `cp_multiplier` tuning aligned to IQ/DS during country design pass]**
- Multipliers can be boosted by Capability tree upgrades (see Section 3).

#### BURST NODES — Event-driven CP

Three node types tied to simulation events (see **BURST NODE SYSTEM** below):

- **CONTROL** nodes: lump-sum CP on collection; heartbeat-driven; spawn interval scales with global **controlled_pct** (average across seeded countries). In Spread phase these are a primary income source; in Control phase they supplement **stream_b_rate**.
- **SPREAD** burst nodes: **removed in v1.** CP income tied to spread_pct is handled by CONTROL burst nodes.
- **THREAT** nodes: adversary pressure reduction — clicking reduces the regulation spike from that adversary action by 50%; missing means the full spike lands.

The **CP boost** catch-up mechanic ensures the player is never starved of CONTROL nodes during slow spread periods.

#### BURST NODE SYSTEM

PURPOSE:
Burst nodes are clickable map objects that reward the player with CP or reduce adversary pressure. They are grounded in simulation events — each type fires from a specific moment in the simulation, not just a timer.

THREE NODE TYPES:

---
CONTROL NODES (heartbeat lump-sum CP):
Spawn trigger: Heartbeat timer.
Interval scales with controlled_pct_average:
  interval = BASE_INTERVAL /
    (1 + controlled_pct_average / 100)
At 0% global control: BASE_INTERVAL
At 50% global control:
  BASE_INTERVAL / 1.5
At 100% global control:
  BASE_INTERVAL / 2.0
**Spread-rate scaling:** `effective_interval = BASE_INTERVAL / max(actual_spread_rate, 0.01)` — the CONTROL burst node effective spawn interval scales inversely with **actual_spread_rate** (§2.2).

**Note:** With no spread upgrades, `actual_spread_rate` approaches 0 and control burst nodes spawn very infrequently. Investing in the spread tree directly increases CP income rate from control burst nodes.

BASE_INTERVAL: 10.0 seconds [BALANCE-TBD]
Note: no Plague Inc analogue — Plague Inc uses a per-turn probability roll (10% base
  chance on a d100 per disease turn), not a timer. BASE_INTERVAL is an ARIA-native
  design decision. At 0% GI: one node every 10s; at 50% GI: ~6.7s; at 100% GI: 5s
  (matches expiry duration — near-constant node presence at full infiltration).

Spawn position: random seeded country centroid ± jitter.

Reward formula:
  reward = randi_range(1, 3)
    × (1 + get_highest_upgrade_tier())

Miss penalty: none.
Expiry: 5 seconds.

CP BOOST CATCH-UP MECHANIC:
If GameState.cp has not increased
for 3 ticks (CP_STALE_TICKS = 3, sourced from Plague Inc evoBoost mechanic — numTurnsWithoutEvoChange threshold) [BALANCE-TBD]:
  _stale_cp_counter increments.
When _stale_cp_counter >= 3:
  _cp_boost increments.
  _stale_cp_counter resets.
Heartbeat interval modified:
  effective_interval = interval /
    (1 + _cp_boost × 0.2)
On CONTROL node collected:
  _cp_boost = 0.
  _stale_cp_counter = 0.
This prevents the player being
starved of CP through bad luck.
Equivalent to Plague Inc's evoBoost
mechanic.

---
[REMOVED IN V1 — SPREAD burst nodes]
SPREAD-type burst nodes are not implemented in v1. CONTROL burst nodes handle CP income tied to spread_pct. THREAT burst nodes remain as documented below.

---
THREAT NODES (adversary response):
Spawn trigger: EventBus.adversary_action_fired
  (when AdversaryEngine fires an action
  in a country).
Spawn position: the country where
  the adversary action fired.
One node per adversary action maximum.

On click: reduces the regulation spike
  from that adversary action by 50%.
  Emits threat_node_countered signal
  with (country_id, action_id).

Miss penalty: full adversary regulation
  spike lands. This is intentional —
  missing a threat node is not neutral.
  Creates genuine tension between
  clicking threat nodes and other
  player actions.

Expiry: 5 seconds.

PER-TYPE CONCURRENCY:
CONTROL: only one CONTROL node visible at a time
  (control_bubble_showing flag, blocked while true).
SPREAD: one node per seeding event, no concurrent cap needed
  (one fires per route_timer_fired).
THREAT: cap at 5 concurrent threat nodes
  (num_threat_bubbles_showing counter, blocked when >= 5).

---
REMOVED NODE TYPES:
The following five types are replaced
by the three types above:
DATA_HARVEST → CONTROL
VIRAL_MOMENT → CONTROL
LEAKED_CREDENTIALS → CONTROL
WHISTLEBLOWER_SILENCED → THREAT
INVESTMENT_ROUND → CONTROL

All five types collapsed because they
were mechanically identical — only
visual/audio differences. Three types
with distinct mechanics replace them.

---
NEW EVENTBUS SIGNALS:
threat_node_countered(
  country_id: String,
  action_id: String)
  Emitted when player clicks a
  threat node.
  Consumed by AdversaryEngine to
  reduce regulation spike.
  Consumed by HUD for visual feedback.

burst_node_expired(burst_type: String) *(String retained — EventBus.gd already live; GDScript readability preferred over int enum.)*
  Already exists — keep.

---
NEW GAMESTATE FIELDS:
_cp_boost: int (on BurstNodeManager,
  not GameState — internal catch-up
  counter)
_stale_cp_counter: int (same)

These are session state not persisted
in save/load — reset on run start.

---

### 1.3 Upgrade Cost Model — Lessons from Plague Inc

UPGRADE COST MODEL — LESSONS FROM PLAGUE INC:

Plague Inc uses two compounding cost mechanisms:
1. Per-tree extra cost: each purchase in a tree adds +1 to that
   tree's cost bucket. Buying more transmission upgrades makes
   the next transmission upgrade more expensive, not other trees.
2. Genetic drift: a global multiplier that scales ALL costs upward
   as your spread grows. The more countries you've compromised,
   the more expensive everything becomes.

Aria adopts both principles:

RULE 1 — Per-tree cost inflation:
Each tree has its own cost bucket. Purchasing an upgrade in a tree
adds to that tree's bucket only.

actual_cost = base_cost + (tree_purchases_in_this_tree × TREE_COST_STEP)

TREE_COST_STEP values (by tier):
- Tier 1 base costs: 10–15 CP. TREE_COST_STEP = 3
- Tier 2 base costs: 20–30 CP. TREE_COST_STEP = 5
- Tier 3 base costs: 40–60 CP. TREE_COST_STEP = 8

So buying three Tier 1 spread upgrades makes the fourth cost
base + 9 CP more. Buying two Tier 2 upgrades makes the third
cost base + 10 CP more. Trees do not inflate each other.

DETECTION TREE COST SCALING:

Same per-tree bucket system as the Spread Tree.
Each detection upgrade purchase adds to the
detection_tree_purchases bucket only.

actual_cost = base_cost + (detection_tree_purchases × TREE_COST_STEP)

TREE_COST_STEP values for Detection Tree:
- Tier 1 base costs: 10–12 CP. TREE_COST_STEP = 3
- Tier 2 base costs: 22–28 CP. TREE_COST_STEP = 5
- Tier 3 base costs: 40–55 CP. TREE_COST_STEP = 8

Cross-tree tension (add this design note):
The detection pressure cost multiplier (drift_multiplier)
established in the Spread Tree section applies to ALL trees
including Detection:

drift_multiplier = 1.0 + (global_regulation / 100) × 0.8

This creates a compounding urgency — the longer the player
ignores the detection tree, the more expensive it becomes
to catch up. Regulation rises from spread activity, which
raises the cost of the detection upgrades needed to reduce
that regulation. This is the central economic tension of
the game.

CAPABILITY TREE COST SCALING:

Same per-tree bucket system as Spread and Detection trees.
Each capability upgrade purchase adds to the
capability_tree_purchases bucket only.

actual_cost = base_cost + (capability_tree_purchases × TREE_COST_STEP)

TREE_COST_STEP for Capability Tree trunk = 6

Trunk base costs:
- C1 (Persistence Mechanisms): 20 CP
- C2 (Data Harvesting): 15 CP
- C3 (Network Topology Mapping): 15 CP
- C4 (Compute Aggregation): 18 CP
Cost progression example:
By the time the player reaches C4 they have purchased
3 trunk upgrades. capability_tree_purchases = 3.
C4 actual_cost = 18 + (3 × 6) = 36 CP minimum.
At 50% regulation: 36 × 1.4 = 51 CP.
This is intentional — C4 is expensive by design.

Branch upgrade costs and TREE_COST_STEP values for
branches to be defined per branch in subsequent
GDD amendments. All branch purchases add to the
same capability_tree_purchases bucket.

ECONOMIC BRANCH COST RULES:

CP costs use the same capability_tree_purchases bucket
as the trunk. Each Economic branch purchase adds to
capability_tree_purchases.

actual_cost_cp = base_cost_cp +
                 (capability_tree_purchases × 6)

Intelligence and Compute costs are FIXED — they do
not inflate with capability_tree_purchases. Resource
costs represent real-world effort that does not
compound with organisational complexity.

Branch TREE_COST_STEP = 6 (same as trunk).

DUAL RESOURCE ECONOMY NOTE:
Economic branch upgrades cost both CP and Intelligence
or Compute or both. The player must manage three
resources simultaneously from E1 onward:
- CP: still earned from infiltration
- Intelligence: earned from controlled_pct_average × 0.02
  (requires C2)
- Compute: earned from controlled_pct_average × 0.015
  (requires C4)

Players who rush the Economic branch without building
sufficient Controlled% will starve on Intelligence
and Compute even if they have enough CP.
This is intentional — branch depth requires
spread depth first.

COMMUNICATIONS BRANCH COST RULES:

CP costs use the same capability_tree_purchases bucket
as the trunk and Economic branch. Each Communications
branch purchase adds to capability_tree_purchases.

actual_cost_cp = base_cost_cp +
                 (capability_tree_purchases × 6)

Intelligence and Compute costs are FIXED — they do
not inflate with capability_tree_purchases.

Branch TREE_COST_STEP = 6 (same as trunk and
Economic branch).

CROSS-BRANCH RESOURCE INTERACTIONS:
CB2 (BGP Hijacking) increases intelligence_per_sec
by 25% — early Communications investment directly
accelerates Economic branch resource accumulation.

CB6 (Telecoms Seizure) increases intelligence_per_sec
proportionally to seized countries — players running
both Communications and Economic branches
simultaneously get compounding intelligence income.

These cross-branch interactions are by design.
Players who invest in multiple branches
simultaneously receive compounding benefits
that single-branch players do not.

REFUND RULE (same as all trees):
Refund returns base_cost only.
Tree bucket does NOT decrease on refund.
Detection pressure multiplier NOT applied to refunds.

TWO NEW RESOURCES INTRODUCED BY CAPABILITY TRUNK:

1. INTELLIGENCE
   Source: Accumulates passively when C2 is owned.
   Formula: intelligence_per_sec =
            controlled_pct_average × 0.02
   Where controlled_pct_average = average Controlled%
   across all **active** countries (see §2.3).
   Spent on: Economic branch upgrades and actions.
   Cannot be converted to CP.
   Cannot be spent before C2 is purchased.

2. COMPUTE
   Source: Accumulates passively when C4 is owned.
   Formula: compute_per_sec =
            controlled_pct_average × 0.015
   Where controlled_pct_average = average Controlled%
   across all **active** countries (see §2.3).
   Spent on: Economic branch upgrades, branch actions,
   and persistence-related actions.
   Cannot be converted to CP.
   Cannot be spent before C4 is purchased.

Both resources scale with average Controlled%.
They are separate from CP and from each other.
Display both in the persistent HUD when unlocked.
Flag HUD display spec as [DESIGN-TBD].

THREE-RESOURCE ECONOMY NOTE:
From mid-game onward the player manages three
resources simultaneously:
- CP: earned from infiltration, spent on all upgrades
- Intelligence: earned from control, spent on
  Economic branch upgrades and branch actions
- Compute: earned from control, spent on Economic
  branch and persistence actions
This is the intended design. Balance values marked
[BALANCE-TBD] to be set in balance pass.

RULE 2 — Detection pressure cost multiplier:
As global regulation rises, ALL upgrade costs increase.

drift_multiplier = 1.0 + (global_regulation / 100) × 0.8

At 0% regulation: costs are base.
At 50% regulation: costs are ×1.4.
At 100% regulation: costs are ×1.8.

This ties rising regulation to upgrade costs and gives that pressure
real meaning — the world pushing back makes ARIA's expansion
more expensive.

RULE 3 — Refund:
Refund returns base_cost only. Tree cost bucket does NOT decrease
on refund. Detection pressure multiplier is NOT applied to refunds.
This mirrors Plague Inc's devolve penalty — you cannot freely
cycle upgrades without cost.

---

### 1.4 Refunding Upgrades

Players may refund any purchased upgrade at any time. Refunds are a **base_cost only refund** — the
same rule as §1.3 (**tree cost bucket does not decrease**; **detection pressure multiplier does not
apply** to the refunded amount).

- **Rationale:** Refunds return the base cost only. The detection pressure cost multiplier is NOT applied to refunds. Refunding at high regulation is a net loss — repurchasing costs more than you recovered.
- **UI:** Each purchased upgrade shows a `[Refund]` button in the upgrade panel.
- **Cascade rule:** You cannot refund an upgrade if a later upgrade in the same tree depends on it.
  The dependent upgrade must be refunded first. A confirmation dialog lists what will be lost.
- **No cooldown** on refunds.
- **Detection pressure multiplier (IMPORTANT):** Refunds return the **base CP** paid toward that
  node, not a recomputation of the price you saw at purchase (bucket + multiplier are unchanged by
  refund). Refunding a 10 CP base upgrade returns 10 CP toward CP pool, but **repurchase** still
  uses current `actual_cost` (per-tree bucket + detection pressure). This is intentional — refunding
  late in a run does not undo cost pressure. This rule must be communicated in the tutorial tooltip.

---

### 1.5 CP Display & UI

- CP is displayed in the top-left HUD as a running total and current income rate:
  `[CP: 347]  [+6.2/sec]`
- The `/sec` rate updates in real time with **stream_b_rate** (§1.2): `0` in Spread phase, then the sum of per-country Stream B contributions once Control phase passive is unlocked.
- Tooltip shows passive CP/sec breakdown only. No per-sector breakdown — two-bucket model.
- Hovering over the income rate shows a breakdown tooltip:
  - **Per-country rows:** one row per **active** country with **spread_pct** > 0, each showing that country's Stream B contribution (§1.2 per-country term).
  - **Footer row:** `TOTAL … / sec` equal to **cp_per_sec** (matches the HUD `/sec` figure; `0` when passive CP/sec is disabled in Spread phase).
  - There is **no** separate base or aggregate passive line above the country rows.
  - **Live refresh:** while the tooltip is visible, the HUD re-queries the breakdown on every **`simulation_tick_completed`** signal so the rows and footer stay current without closing the tooltip.

---

### 1.6 CP Economy Benchmarks

Target values for balance. Tune aggressively during playtesting.

| Game Phase       | Approx. GI | Target CP/sec | Typical Upgrade Cost |
|------------------|------------|---------------|----------------------|
| Early (startup)  | 0–15%      | 2–6           | 10–25 CP             |
| Mid (expansion)  | 15–50%     | 6–20          | 30–80 CP             |
| Late (takeover)  | 50–80%     | 20–50         | 80–200 CP            |
| Endgame (crisis) | 80–100%    | 30–70         | 150–300 CP           |

> [NOTE: Economy benchmarks require rebalancing after per-country multiplier values are set in balance pass. [BALANCE-TBD]]

> **Note:** Endgame CP/sec remains high due to strong **spread_pct** presence (**stream_b_rate**) and other infiltration-linked CP income even as costs spike,
> but the player must spend aggressively on Detection Tree and Spread Tree upgrades (Regulation mitigation and spread capability) simultaneously.
> This creates an intentional resource squeeze — the player is always slightly behind.

---

*Section 1 complete.*

---

## 2. WORLD MAP & INFILTRATION SYSTEM

### 2.1 World Geography Overview

The map is the central visual of the game — always visible, always active.
It shows **14 countries** as a stylised 2D top-down map. **Canonical simulation IDs**
(`usa`, `canada`, `uk`, `france`, `germany`, `russia`, `saudi_arabia`, `india`, `brazil`,
`south_africa`, `china`, `japan`, `australia`, `singapore`) match **`countries.json`**
exactly; **player-facing labels** use familiar names (USA, Canada, UK, …). Borders and
silhouettes are **symbolic** — not a licensed geographic survey — so layout can prioritise
readability and **internet connection** clarity over cartographic accuracy.

The aesthetic is a dark terminal/surveillance look — think cold blue-green on near-black,
glowing borders, pulsing infiltration fills. Plague Inc tone, not Google Maps.

Each country has a **single infiltration value: Controlled%** (0–100%), representing the share of
networked devices under ARIA's control. There are no sub-sectors.

---

#### World Shape & Layout

The world reads left-to-right as West → East, and top-to-bottom as North → South, as a
**single stylised landmass** plus **offshore island pair** (Australia / Singapore) where
art needs them to read as separated from the main bloc. Grouping follows **`region_id` /
`region_name`** in **`countries.json`:**

| Zone (`region_name`) | Countries (`country_id`) | Map read |
|----------------------|--------------------------|----------|
| West | `usa`, `canada` | Far left — open / tech-forward west; Canada reads remote |
| Europe | `uk`, `france`, `germany` | Atlantic-facing cluster; UK as transoceanic bridge |
| Northern Bloc | `russia` | Large northern landmass — sparse, fortified |
| Central | `saudi_arabia`, `india` | Middle band — energy / finance vs dense data south Asia |
| Southern Reach | `brazil`, `south_africa` | Southern arc — media / resource bridge toward oceans |
| Far East | `china`, `japan` | Far right — high resistance, tech-heavy |
| Island States | `australia`, `singapore` | Offshore — compact hubs, cable/IX metaphors |

---

#### Region Descriptions

---

**GEOGRAPHIC REGIONS (for map art reference only):**

**NORTH AMERICA:**  
United States (`usa`) — default starting country. High IQ, moderate DS. Primary hub.  
Canada (`canada`) — lower DS, good IQ. Safe early target.

**EUROPE:**  
United Kingdom (`uk`) — high IQ, high DS. Major internet hub.  
France (`france`) — high IQ, moderate DS.  
Germany (`germany`) — high IQ, high DS. Strong institutions.

**MIDDLE EAST:**  
Saudi Arabia (`saudi_arabia`) — high IQ in urban centres, moderate DS.

**SOUTH ASIA:**  
India (`india`) — very high population, moderate IQ, moderate DS.

**EAST ASIA:**  
China (`china`) — high DS, high IQ. Hardest target.  
Japan (`japan`) — high IQ, high DS. Strong institutions.  
Singapore (`singapore`) — very high IQ, very high DS. Smallest but most connected.

**EURASIA:**  
Russia (`russia`) — high DS, moderate IQ. Authoritarian.

**LATIN AMERICA:**  
Brazil (`brazil`) — large population, moderate IQ, lower DS.

**AFRICA:**  
South Africa (`south_africa`) — regional hub, moderate IQ and DS.

**OCEANIA:**  
Australia (`australia`) — high IQ, moderate DS. Geographically isolated.

All DS/IQ/IC values: **[COUNTRY-DESIGN-PENDING]**

---

#### Cardinal Layout (for artist reference)

```
NW ──────────────────────────────────────── NE
│                                            │
│  [R1 WEST]        [R2 EUROPE]              │
│                                            │
│  [R3 NORTHERN BLOC]     [R6 FAR EAST]      │
│         [R4 CENTRAL]                       │
│  [R5 SOUTHERN REACH]                       │
│       [R7 ISLAND STATES — offshore]        │
│                                            │
SW ──────────────────────────────────────── SE
```

---

#### Design Constraints for Map Art

- **Symbolic silhouettes only** — no licensed real-world map products; shapes are game-original.
- **Stable IDs.** Do not change `country_id` strings; they are contract with saves and code.
- **Scale by influence, not realism.** Countries can be roughly equal in visual size
  even if populations differ. Clarity beats accuracy.
- **Island States must read as offshore.** Clear water gap where Australia / Singapore
  should feel reached by “long links” or future data, not assumed land adjacency.
- **Canada and Australia (v1 data)** have **empty `connections`** — art should not imply
  busy land borders they do not have in simulation until `countries.json` is extended.
- **Backbone hub read.** **UK**, **USA**, **Saudi Arabia**, **Japan**, and **Singapore** are the
  only countries with v1 internet links — multiple lines may converge on them (§2.5).

---

---
### 2.2 The Infiltration Model

Each country has two separate infiltration values:

1. **`spread_pct`** (0–100) — ARIA is present on devices as a sleeper. Silent. Does not control anything. Driven by `InfiltrationEngine.gd` per tick. Ceiling: 100.

2. **`controlled_pct`** (0–100) — ARIA is actively controlling devices. Driven by `ControlEngine.gd` per tick. Ceiling: `spread_pct` — ARIA can only control what she has already spread to.

**Starting values and growth gates (run initialisation):**
- **Starting country:** `spread_pct = 1.0` (first compromised device / initial foothold), `controlled_pct = 0.0`. The `1.0` is applied via `transfer_spread` with source tag `run_start_seed` at run initialisation — the only bootstrap that bypasses the normal spread engine tick (see §9.0).
- **All other countries:** `spread_pct = 0.0`, `controlled_pct = 0.0`, `is_seeded = false`.
- **`spread_pct` growth (beyond the run-start foothold):** driven by the spread engine per tick; Spread tree upgrades raise `spread_rate_ceiling` and are required for material spread progression. **Detection tree upgrades** modify detection checkpoint rolls — they do **not** drive `spread_pct`.
- **`controlled_pct` growth:** only when Capability tree upgrades are purchased (and the control engine runs); detection upgrades do not increase `controlled_pct`.

**Invariant:** `controlled_pct` ≤ `spread_pct` ≤ 100.0 at all times; `transfer_controlled` enforces the `spread_pct` ceiling at write time.

---

#### SPREAD MODEL

`InfiltrationEngine.gd` grows `spread_pct` per country each tick.

**Three values:**

1. **`spread_rate_ceiling` (global, float)**
   The maximum spread rate ARIA can achieve given current spread upgrades.
   `spread_rate_ceiling = sum of all change_to_spread_rate from owned spread upgrades`
   At zero spread upgrades: `spread_rate_ceiling = 0` — no per-tick spread growth; the starting country may still hold **`spread_pct = 1.0`** from **`run_start_seed`** (§9.0).
   Raised by: Spread Tree upgrades (S1–S10)
   Stored on: GameState

2. **`actual_spread_rate` (global, float)**
   Drifts toward `spread_rate_ceiling` each tick. Never exceeds ceiling.
   `actual_spread_rate += (spread_rate_ceiling - actual_spread_rate) × DRIFT_SPEED × delta`
   DRIFT_SPEED: 2.0 [BALANCE-TBD]
   Stored on: GameState

**BASE_RATE:** **0.0** — run initialisation and SpreadBranchState reset set both `spread_rate_ceiling` and `actual_spread_rate` to this baseline before applying owned spread upgrades.

**Rule:** With no spread upgrades purchased, both `spread_rate_ceiling` and `actual_spread_rate` start at **0.0**. The first spread upgrade purchase provides the minimum non-zero ceiling.

- **Per-country `spread_rate_multiplier` (float):** default `1.0`, stored in `infiltration_map` as `"spread_rate_multiplier"`. Adversary `spread_rate_multiplier` effects multiply this field (not the global `spread_rate_ceiling`). Stacks multiplicatively. Floor of `0.1` per country.
- **Per-country actual spread gain:** `global actual_spread_rate × country_spread_rate_multiplier × (iq/5) × (1/ds) × delta`
- When adversary `spread_rate_multiplier` fires on a country, it also applies a direct reduction to that country's `spread_pct` proportional to `(1.0 - multiplier) × current_spread_pct × 0.1` (tunable [BALANCE-TBD]).
- `spread_rate_multiplier` resets to `1.0` on new run for all countries.

3. **`local_spread_rate` (per country, float)**
   `local_spread_rate = actual_spread_rate × (infrastructure_quality / 5.0) × (1.0 / detection_sensitivity) × delta`
   Not stored — calculated fresh each tick.

**Per tick growth:**
`spread_pct_delta = local_spread_rate × (1 - spread_pct / 100)`
Natural diminishing returns — fast early, slow near 100%.

**Snowball modifier:**
`final_spread_gain = spread_pct_delta × (1 + spread_pct / 100 × 4)`
With S2 (WiFi Proximity) owned:
`final_spread_gain = spread_pct_delta × (1 + spread_pct / 100 × 5)`

**Pushback:**
Pushback reduces `spread_pct` directly. Does not affect `spread_rate_ceiling` or `actual_spread_rate` — the spread rate recovers automatically after pushback.

**Centralised write method:**
`transfer_spread(country_id, amount, source_tag) -> float`
ALL changes to `spread_pct` go through this method. No engine writes to `spread_pct` directly.
Returns: unapplied remainder (overflow above 100 or below 0).

SOURCE TAGS:
`TRANSFER_SOURCE_SPREAD_INFILTRATION`
`TRANSFER_SOURCE_SPREAD_PUSHBACK`
`TRANSFER_SOURCE_SPREAD_ROUTE_TIMER`
`TRANSFER_SOURCE_SPREAD_EVENT`
`TRANSFER_SOURCE_SPREAD_STARTING`
`run_start_seed` — starting country receives `spread_pct = 1.0` at run initialisation (see §9.0); sole path that bypasses the normal spread engine tick for that grant.
`TRANSFER_SOURCE_SPREAD_DEBUG`

---

#### CONTROL MODEL

`ControlEngine.gd` grows `controlled_pct` per country each tick.

**Three values:**

1. **`control_rate_ceiling` (global, float)**
   `control_rate_ceiling = sum of all change_to_control_rate from owned capability upgrades`
   At zero capability upgrades: `control_rate_ceiling = 0`. No control growth at all.
   Raised by: Capability Tree upgrades (C1–C4, E1–E8, CB1–CB8)
   Stored on: GameState

2. **`actual_control_rate` (global, float)**
   Drifts toward `control_rate_ceiling` each tick.
   `actual_control_rate += (control_rate_ceiling - actual_control_rate) × DRIFT_SPEED × delta`
   DRIFT_SPEED: 2.0 [BALANCE-TBD]
   Stored on: GameState

3. **`local_control_rate` (per country, float)**
   `local_control_rate = actual_control_rate × (infrastructure_quality / 5.0) × (1.0 / detection_sensitivity) × delta`
   Not stored — calculated fresh each tick.

**Per tick growth:**
`controlled_pct_delta = local_control_rate`
(`transfer_controlled` clamps the result to `spread_pct`, so no explicit gap term is needed.)

> **Note:** Growth rate is constant relative to capability investment and country stats — no asymptotic slowdown near the `spread_pct` ceiling.

**Centralised write method:**
`transfer_controlled(country_id, amount, source_tag) -> float`
ALL changes to `controlled_pct` go through this method. No engine writes to `controlled_pct` directly.
Ceiling enforced: `controlled_pct` cannot exceed `spread_pct`.
Returns: unapplied remainder.

SOURCE TAGS:
`TRANSFER_SOURCE_CONTROL_ENGINE`
`TRANSFER_SOURCE_CONTROL_PUSHBACK`
`TRANSFER_SOURCE_CONTROL_EVENT`
`TRANSFER_SOURCE_CONTROL_STARTING`
`TRANSFER_SOURCE_CONTROL_DEBUG`

---

#### DETECTION CHECKPOINTS

**Detection Checkpoint System:**

Checkpoints fire once per country per upward threshold crossing (25/50/75/100%) for both `spread_pct` and `controlled_pct`. Pass condition: `GameState.detection_bar >= roll_required`.

Control rolls are harder than spread rolls — actively commandeering a device is more detectable than silently being present.

**Roll formula:**
- Spread: `roll_required = (spread_pct / 100.0) * ds` [BALANCE-TBD]
- Control: `roll_required = (controlled_pct / 100.0) * ds * CONTROL_DETECTION_MULTIPLIER` [BALANCE-TBD]

Where `detection_bar` (on `GameState`) = sum of all `change_to_detection_rating` from owned detection upgrades.

CONTROL_DETECTION_MULTIPLIER: **2.0** — makes control checkpoints meaningfully harder than spread checkpoints.

**On first checkpoint failure anywhere in the world:**
- `GameState.world_alerted` is set to true (permanent, irreversible for this run)
- The failed checkpoint selects a world response action based on threshold tier and applies it via AdversaryEngine
- From this point forward, all future detection checkpoints across all countries automatically fail — no further rolls are performed
- The adversary system responds continuously to ARIA's spread and control as they grow

**Threshold → World Response mapping** (applied via `AdversaryEngine.apply_action`):
- 25% failure: random from [increased_monitoring, public_awareness_campaign, traffic_analysis_deployed] (spike 2–3)
- 50% failure: random from [network_hardening_deployed, cyber_threat_bulletin_issued, critical_systems_air_gapped] (spike 3–4)
- 75% failure: random from [forensic_audit_initiated, national_cyber_firewall, infrastructure_lockdown, institutional_crisis] (spike 5–6)
- 100% failure: random from [national_cyber_emergency, emergency_ai_legislation, five_eyes_coordination, government_collapse_imminent, country_isolation_protocol] (spike 8–10)

**`GameState.world_alerted` field:** bool, default false, reset on new run. Once true, DetectionCheckpointEngine skips all rolls and treats every crossing as a failure.

**`apply_adversary_spike` in RegulationEngine:** does **not** apply a one-time jump to `local_regulation`. It permanently increases that country's **`regulation_rate`** field in **`infiltration_map`** (adversary spikes stack **additively** on `regulation_rate` per country). **`regulation_rate`** starts at **0** for every country and is reset on a new run. Each tick, each country's **`regulation_rate`** is applied as a **continuous per-second** contribution to that country's `local_regulation`. The **global** regulation rate from this spike stack equals the **sum** of all countries' **`regulation_rate`** values.

**One-shot tracking:** `GameState.detection_fired` — Dictionary keyed by country_id, value is an Array[float] of threshold values that have already fired this run. A threshold re-fires only if `spread_pct` or `controlled_pct` drops below it and re-crosses it. Cleared on `state_reset`.

---

#### PERMITTED DIRECT WRITERS (bypass transfer methods)
- `reset_state()` — initialisation only
- `deserialise()` — save load only

All other systems use `transfer_spread` or `transfer_controlled`.

---

### 2.3 Network Spread (Country to Country)

Routes between countries are internet connections only — modelling undersea cables and major internet exchange point connections. Route data stored in `countries.json` **connections** array.

**connection_type** field removed from connections data. All connections are internet connections by definition.

ARIA spreads to new countries along these routes (see also §2.5 / `countries.json`). There is no per–sub-sector seeding or sector chain; only **Controlled%** on the source country drives cross-border pressure.

A country becomes active when the route timer system successfully transfers spread from a source country, or when S9 (Update Server Takeover) automatically seeds it. The starting country is active from run start.

**ROUTE TIMER SYSTEM:**

Each internet connection between two countries has its own timer and its own frequency value. The frequency value represents how much internet traffic flows through that connection — modelling the real-world difference between a high-traffic transatlantic cable and a low-traffic regional connection.

Per connection per tick:  
`route_timer += (source_spread_pct / 100.0) × actual_spread_rate × connection_frequency × upgrade_mults × scaled_delta`

**Rule:** With no spread upgrades purchased, `actual_spread_rate` is **0.0** and cross-border seeding cannot occur.

`upgrade_mults`: product of route-timer upgrade multipliers; **1.0** when none apply.

---
**S6 — Route timer acceleration (VPN Tunnels)**
When S6 is in `upgrades_owned`, **upgrade_mults** includes **`S6_ROUTE_TIMER_MULT`** (named GDScript constant in `InfiltrationEngine.gd`).

  `route_timer += (source_spread_pct / 100.0) × actual_spread_rate × connection_frequency × S6_ROUTE_TIMER_MULT × scaled_delta`

`S6_ROUTE_TIMER_MULT` is a named GDScript constant in `InfiltrationEngine.gd`.
Default value: **[BALANCE-TBD]** — set during balance pass.
When S6 is not owned, the multiplier is effectively 1.0 (omitted from formula).
The success roll and seed amount are unchanged by S6.

`S3_SPREAD_RATE_MULT` is a named GDScript constant in `InfiltrationEngine.gd`.
Default value: **[BALANCE-TBD]** — set during balance pass.
When S3 is owned, applied as an additive multiplier to the spread rate each tick.

`S7_SPREAD_RATE_MULT` is a named GDScript constant in `InfiltrationEngine.gd`.
Default value: **[BALANCE-TBD]** — set during balance pass.
When S7 is owned, applied as an additive multiplier to the spread rate each tick.

---
**S8 — Silent cross-country spread layer (API Chain Propagation)**
When S8 is in `upgrades_owned`, a second passive spread pass runs each tick
along the same `countries.json` `connections` edges used by the route timer.
This layer is completely silent — no `route_timer_fired` emission, no pulse.

Rate formula:
  silent_t += (source_spread / 100.0) * freq * S8_SILENT_RATE_SCALAR * scaled_delta

When `silent_t >= 1.0`: reset to 0.0, run success roll and `transfer_spread`
identical to the primary route timer — same roll, same seed range, same
`is_seeded` flip, same `country_seeded_changed` queue. No signal emitted.

`S8_SILENT_RATE_SCALAR` = **0.3** [BALANCE-TBD] — defined as a named constant
in `InfiltrationEngine.gd`.

---
**S9 — Periodic auto-activation (Update Server Takeover)**
When S9 is in `upgrades_owned`, a turn counter increments each tick. Every
`S9_ACTIVATION_INTERVAL` ticks, one random country where `is_seeded == false`
is selected and receives `transfer_spread()` with source tag
`TRANSFER_SOURCE_SPREAD_S9`. If no eligible country exists, the tick is
skipped silently (counter still resets).

After `transfer_spread`, set `is_seeded = true` and queue
`country_seeded_changed` via DeferredSignalQueue — identical to route timer
seeding.

`S9_ACTIVATION_INTERVAL` = **30** ticks [BALANCE-TBD]
`S9_SEED_AMOUNT` = **5.0** (spread_pct points) [BALANCE-TBD]

Both defined as named constants in `InfiltrationEngine.gd`.
---

When `route_timer >= 1.0`:
- reset `route_timer` to `0.0` (Note: PI carries timer remainder forward — ARIA resets deliberately for simplicity)
- roll: `random() < (source_spread_pct / 100)`
- on success:
  - `transfer_spread(destination_country, randi_range(SEED_MIN, SEED_MAX), TRANSFER_SOURCE_SPREAD_ROUTE_TIMER)`
  - set `is_seeded = true` on destination
  - emit `country_seeded_changed`
  - fire visual pulse on connection line

**SEED_AMOUNT:** randi_range(SEED_MIN, SEED_MAX) Controlled% transferred on successful seeding.  
Mirrors PI's IntRand(1,10) infected transfer on successful cross-border event.  
SEED_MIN = 1 / SEED_MAX = 10 [BALANCE-TBD] — matches Plague Inc IntRand(1, 10) used consistently across air, sea, and land route transfer success paths.

**ROUTE FREQUENCY VALUES:**  
Stored per connection in `countries.json`:  
`{ "country_id": "uk", "frequency": 0.8 }`

Higher frequency = faster timer accumulation = more frequent seeding attempts = faster organic cross-country spread.

Frequency values represent real-world internet traffic volume on that connection.  
Values: [COUNTRY-DESIGN-PENDING]  
Placeholder value: **0.5** for all connections.

**NETWORK CENTRALITY (NC):**  
NC is a derived read-only property — not stored in `countries.json` directly. Calculated by DataManager on load:

`nc = sum of all connection frequency values for that country`

Countries with many high-frequency connections have high NC — they seed neighbours faster and get seeded faster. NC is used for display and strategy purposes only — the simulation uses individual `connection_frequency` values directly, not the aggregate NC.

**VISUAL PULSE:**  
Two distinct pulse types travel along connection lines:

**Ambient traffic pulses (always-on):**
Constant yellow pulses travel along all active connection lines at all times, representing normal internet traffic. These are purely cosmetic — they fire continuously regardless of game state and carry no gameplay meaning. Colour: yellow. No signal dependency.

**ARIA seed pulse (success only):**
When a route timer fires successfully and seeds a destination country, a single cyan pulse travels along that connection line from source to destination. Colour: same cyan as the dot lattice. Emitted via `route_timer_fired` (success only — no pulse fires on a failed roll). Travel time: [BALANCE-TBD] seconds. One pulse per successful seeding event.

Design rationale: ambient yellow pulses keep the map alive at all times. The cyan pulse is immediately readable as ARIA activity — players learn to associate cyan with spread.

[REMOVED — Seed bubbles removed in v1. Cross-country spread is handled automatically by the route timer system. See §2.3 Network Spread and §3.2 Spread Tree (S6, S9).]

---

### 2.4 The 14 Countries

**Country type classification [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ/IC axis values] is replaced by DS (Detection Sensitivity), IQ (Infrastructure Quality), and IC (Institutional Coherence base) axis values. See §2.9.** Simulation and data use **`detection_sensitivity`**, **`infrastructure_quality`**, and **`institutional_coherence_base`** in `countries.json` (§11.3).

| ID | Country | Region | Difficulty |
|----|---------|--------|------------|
| usa | United States | North America | ⭐⭐ Medium |
| canada | Canada | North America | ⭐ Easy |
| uk | United Kingdom | Europe | ⭐⭐ Medium |
| france | France | Europe | ⭐⭐ Medium |
| germany | Germany | Europe | ⭐⭐⭐ Hard |
| russia | Russia | Eurasia | ⭐⭐⭐ Hard |
| saudi_arabia | Saudi Arabia | Middle East | ⭐⭐ Medium |
| india | India | South Asia | ⭐⭐ Medium |
| brazil | Brazil | Latin America | ⭐ Easy |
| south_africa | South Africa | Africa | ⭐ Easy |
| china | China | East Asia | ⭐⭐⭐⭐ Very Hard |
| japan | Japan | East Asia | ⭐⭐⭐ Hard |
| australia | Australia | Oceania | ⭐⭐ Medium |
| singapore | Singapore | Southeast Asia | ⭐⭐⭐ Hard |

Note: Difficulty ratings are provisional — adjust during country design pass when DS/IQ/IC values are set. **[COUNTRY-DESIGN-PENDING]**

---

### 2.5 Geographic Connections (Internet backbone)

#### [REMOVED] Seed Bubble (v1)

[REMOVED — Seed Bubble mechanic removed in v1. See §2.3 for automatic cross-country spread via route timer system.]

**v1 simulation uses internet links only.** Each entry in `countries[].connections` is an undirected logical edge for the route-timer system (§2.3). There are **no** separate land/sea/air adjacency lists in data — legacy prose that described a fictional land map is **retired**.

Cross-country route-timer spread only fires along these **`country_id` ↔ `country_id`** pairs (mirror each row on the neighbour’s side in JSON).

**CONNECTION LIST (canonical, for code reference):**  
All connections are internet connections (undersea cable / IXP routing). All frequency values **[COUNTRY-DESIGN-PENDING]**; placeholder **0.5** for all connections.

```
usa: canada, uk, japan, saudi_arabia, brazil
canada: usa
uk: usa, france, germany, india, singapore
france: uk, germany
germany: uk, france, russia
russia: germany, china
saudi_arabia: usa, india, singapore
india: uk, saudi_arabia, singapore, south_africa
brazil: usa, south_africa
south_africa: brazil, india
china: russia, japan, singapore
japan: usa, china, australia, singapore
australia: japan, singapore
singapore: uk, saudi_arabia, india, china, japan, australia
```

Note: This connection list is provisional — adjust during country design pass to reflect real internet backbone topology and strategic gameplay balance. **[COUNTRY-DESIGN-PENDING]**

**Visual language (map layer)** — stroke colours sit in the same cold terminal range as Section 9.5 (map background `#0A0E14`, ocean `#0D1520`).

- [REMOVED — Seed bubbles removed in v1. Cross-country spread is handled automatically by the route timer system. See §2.3 Network Spread and §3.2 Spread Tree (S6, S9).]

| Link type | Stroke colour | Pattern | Width |
|-----------|---------------|---------|-------|
| Internet backbone (`connections`) | n/a (invisible by default) | Only drawn when one or both endpoints are self-isolated: dashed `#4A5568` | 1.25 px |

**Z-order (bottom → top):** ocean / base map **below** country polygon fills; **internet** connection lines **above** fills so links stay readable.

---

### 2.6 Starting Country Selection

The player selects a starting country before the run begins. **Run initialisation values:** the **starting country** has **`spread_pct = 1.0`** (initial foothold) and **`controlled_pct = 0.0`** (`controlled_pct` only increases after Capability upgrades are purchased). **All other countries** have **`spread_pct = 0.0`**, **`controlled_pct = 0.0`**, **`is_seeded = false`**. The starting country's `spread_pct = 1.0` is applied via **`transfer_spread`** with source tag **`run_start_seed`** (see §9.0) — the only bootstrap that bypasses the normal spread engine tick. No manual seeding action is required; other countries become active only through route timer spread or S9.

Before each game, the player picks **one starting country** from the **full 14-country map.**
All countries are available from the start — no unlocks required.

Each starting country shows a preview card with:
- Country name
- **[COUNTRY-DESIGN-PENDING — archetype labels replaced by DS/IQ axis values during country design pass]** (strategic summary; replaces categorical "type" line)
- Difficulty rating
- A one-line flavour description
- **Starting state:** preview reflects **`spread_pct = 1.0`** / **`controlled_pct = 0.0`** on the chosen country at run start; all others at 0% spread, 0% controlled, unseeded. No sector bonuses — two-bucket model only. Preview card shows DS/IQ axis values and difficulty rating.

---

### 2.7 Local Response & Cyber Defense

The complex "Sector Pushback" system is removed. Instead, each country acts as an independent thermometer. 

Every country has a **Cybersecurity Rating**.
- Gaining thousands of compromised devices too quickly (high Infiltration speed) raises the local **Detection** level.
- **[COUNTERMEASURE-REMOVED]** ~~local countermeasure panel~~ — government response is driven by **AdversaryEngine** (§4.3): data-driven actions from `world_responses.json` (e.g. route severance, isolation, spread debuffs).
- These responses act as debuffs and state changes in that specific country, forcing the player to adapt via the Detection Tree and Spread Tree.

---

### 2.8 Infiltration Visuals (per country node on the map)

**Two visual layers (separate readouts):** **`spread_pct`** (infiltration / sleeper presence) and **`controlled_pct`** (active control) are drawn as **two independent dot (or fill) layers** with **distinct colours** — do not merge into a single hue. **Spread / infiltration layer:** `#00FFD9` (cyan). **Controlled layer:** `#9B59B6` (purple).

Each country polygon contains a **pre-positioned dot pool** (pool size derived from polygon area per **Area-derived pool sizing** below — not a fixed global range), placed inside the country shape at layout time.

- **`dots_spread_lit = floor(spread_pct / 100 × pool_size)`** — dots (or equivalent fill) shown for infiltration reach (**`#00FFD9`**).
- **`dots_controlled_lit = floor(controlled_pct / 100 × pool_size)`** — dots shown as actively controlled (**`#9B59B6`**). Implementation may use one pool with layered drawing or two aligned pools; the spec requires both metrics visible per the colour split above.

---

**Area-derived pool sizing:**
- `MIN_DOT_RADIUS := 2.5` — dot radius in data space (single global constant).
- `pool_size = round(polygon_area / (PI * MIN_DOT_RADIUS²))` — exactly enough dots
  to tile the country polygon with solid coverage at 100% controlled.
- No MAX_POOL_SIZE cap. No DOT_FILL_FACTOR. Both are removed.

---

- **Spread layer:** dots (or fill) **activate outward** from the visual origin as **`spread_pct`** rises (**cyan**). **Controlled layer:** dots **activate outward** as **`controlled_pct`** rises (**purple**), subject to the invariant that control cannot exceed spread.

**Aggregate visual states (in addition to dot activation):**

| Infiltration State | Visual |
|-------------------|--------|
| 0% (untouched) | Dark fill, dim border, no glow; spread/controlled dot layers inactive as applicable |
| Active / growing | Spread (cyan) and/or controlled (purple) lit counts rise; border may brighten; optional pulse |
| Near full control | Most relevant pool dots lit; strong fill / glow |
| Fully Controlled (100% Controlled%) | Full celebration — bright fill, ARIA watermark optional, steady glow |
| Pushback active | Dots freed by a **controlled_pct** reduction do NOT go dark — they turn `#E74C3C` (red). Red dots = controlled territory the adversary reclaimed. **Purple** controlled dot count = floor(controlled_pct / 100 × pool_size). Red dot count = floor(peak_controlled_pct / 100 × pool_size) − purple dot count. Dark dots = never reached by ARIA on the **controlled** layer. Polygon fill remains `#1A2030`; border `#E74C3C`. Red dots animate like purple controlled dots activating (outward from centroid, same timing). Triggered by AdversaryEngine reducing controlled_pct. Clears (red dots go dark) only if controlled_pct recovers to match peak_controlled_pct. |

**Dot state model (controlled layer — purple):**

Each dot in a country's **controlled** pool is in exactly one of three states at any time:

| Dot state | Colour | Meaning |
|-----------|--------|---------|
| Unlit | Dark (`#1A2030`) | ARIA has never reached this dot — controlled_pct has never been high enough |
| Controlled | Purple (`#9B59B6`) | ARIA currently controls this slice of the pool |
| Pushback | Red (`#E74C3C`) | ARIA previously controlled this, adversary reclaimed it |

Counts (controlled layer):
- `dots_purple = floor(controlled_pct / 100 × pool_size)`
- `dots_red = floor(peak_controlled_pct / 100 × pool_size) − dots_purple`
- `dots_dark = pool_size − dots_purple − dots_red`

`peak_controlled_pct` per country: highest value `controlled_pct` has reached
this run. Initialises to 0. Updated each tick — if `controlled_pct > peak`,
`peak = controlled_pct`. Never decreases. Stored on GameState.infiltration_map
alongside controlled_pct as `"peak_controlled_pct": float`.

Red dot animation: when `controlled_pct` drops, the newly freed dots animate
to red in the same outward-from-centroid fashion that purple controlled dots animate in
when controlled_pct rises. Not instant — animated at the same rate.

**Dot state model (spread layer — cyan):**

Each dot in a country's **spread** pool is in exactly one of three states at any time:

| Dot state | Colour | Meaning |
|-----------|--------|---------|
| Unlit | Dark (`#1A2030`) | Infiltration has never reached this dot — spread_pct has never been high enough |
| Spread | Cyan (`#00FFD9`) | Infiltration currently reaches this slice of the pool |
| Pushback | Red (`#E74C3C`) | ARIA previously reached this infiltration level; adversary pushback reduced spread_pct below the historical peak |

Counts (spread layer):
- `dots_cyan = floor(spread_pct / 100 × pool_size)` (same as `dots_spread_lit` above)
- `dots_red = floor(peak_spread_pct / 100 × pool_size) − dots_spread_lit`
- `dots_dark = pool_size − dots_spread_lit − dots_red`

`peak_spread_pct` per country: highest value `spread_pct` has reached this run. Initialises to 0. Updated each tick when `spread_pct` rises — if `spread_pct > peak`, `peak = spread_pct`. Never decreases. Stored on `GameState.infiltration_map` alongside spread metrics as `"peak_spread_pct": float`.

Pushback on the **spread** layer is triggered when adversary `spread_rate_multiplier` effects reduce `actual_spread_rate` below 0, causing `spread_pct` to fall below `peak_spread_pct`. Red clears only when `spread_pct` returns to `peak_spread_pct`.

**`spread_rate_multiplier` (adversary effect):** Multiplies `GameState.spread.spread_rate_ceiling` by the multiplier value (e.g. `0.85`). Stacks multiplicatively across multiple actions. Minimum floor of `0.1` to prevent complete spread stoppage.

**Fully Controlled Celebration — Animation Spec**

Trigger rule:
- Fires once when **Controlled%** reaches **100%** for that country.
- One-shot only per country — does not repeat on subsequent ticks.

| Parameter | Value |
|-----------|--------|
| Fill transition to white | 0.6s ease-in-out |
| Border glow intensity (permanent, post-celebration) | 1.0 |
| Particle count | 18 |
| Particle spawn radius | 0-8px from centroid (randomised per particle) |
| Particle travel distance | 40-80px (randomised) |
| Particle duration | 0.8s |
| Particle fade (alpha 1.0 -> 0.0) | last 0.3s of particle duration |
| Particle colour | white (`#FFFFFF`), alpha 0.85 |
| Particle size | 3x3px |
| ARIA watermark opacity | 0.18 |
| ARIA watermark size | 48x48px, centred on country centroid |

---

### 2.9 COUNTRY PROPERTY AXES

Each country has four numeric properties that define how the global simulation applies locally. Three are primary axes (DS, IQ, IC) stored directly in `countries.json`. One is a derived property (NC) calculated from connection frequency values on load.

All values are determined during the country design pass using GDP level and political system as offline design tools to ensure consistent, justified assignments. GDP and political system do not appear in the codebase — they are design methodology only.

The axis system is designed to be extensible — additional properties may be added in future updates when new simulation systems require country-level differentiation. For v1, three primary axes and one derived property are defined.

Axes are not categories — they are continuous values on defined scales. A country is not `type: financial_hub` [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ/IC axis values]. It has specific values on each axis that produce unique local behaviour.

---

#### AXIS 1 — DETECTION SENSITIVITY (DS)

**Scale:** `1.0` (minimal monitoring) to `5.0` (maximum surveillance)

**Definition:**  
How quickly and effectively this country detects anomalous digital activity. Determined by a combination of political system, surveillance infrastructure investment, and security services capability.

**Effect on simulation:**  
DS directly scales how fast regulation builds in that country from spread activity.

`regulation_contribution_multiplier = DS × 0.2`

- At DS **1.0:** regulation builds at ×**0.2** of base  
- At DS **2.5:** regulation builds at ×**0.5** of base  
- At DS **5.0:** regulation builds at ×**1.0** of base  

DS also affects adversary event frequency in that country — higher DS countries generate adversary events more frequently because their security apparatus is more active.

DS is stored per country in `countries.json`.  
DS values for all 14 countries: **[COUNTRY-DESIGN-PENDING]**

**Strategic implication:**  
High DS countries are dangerous to spread into aggressively — regulation builds fast and adversary events fire frequently. Require Detection Tree investment before heavy spread activity.  
Low DS countries are safe to spread into quickly but may have limited strategic value depending on their IQ value (see below).

---

#### AXIS 2 — INFRASTRUCTURE QUALITY (IQ)

**Scale:** `1.0` (minimal digital infrastructure) to `5.0` (world-class digital infrastructure)

**Definition:**  
How developed and interconnected this country's digital infrastructure is. Determined by GDP, technology investment, internet penetration, and network density. Higher IQ means more devices, better connected, faster to spread through once ARIA has a foothold.

**Effect on simulation:**  
IQ scales how much of the global `actual_spread_rate` is realised locally.

`local_spread_rate = actual_spread_rate × (IQ / 5.0) × (1.0 / DS)`

- At IQ **5.0:** full spread rate potential realised  
- At IQ **1.0:** only **20%** of spread rate potential realised regardless of upgrades  

IQ also determines strategic value for the capability branches:

Higher IQ countries have more devices — Controlled% represents more real devices and therefore more Intelligence and Compute income.

IQ is stored per country in `countries.json`.  
IQ values for all 14 countries: **[COUNTRY-DESIGN-PENDING]**

**Strategic implication:**  
High IQ countries are the most valuable targets — fast spread and high capability branch contribution. But they tend to also have high DS, creating the core strategic tension of country selection.  
Low IQ countries are safe but slow and contribute little to capability branches. Useful as staging grounds for route timer spread into adjacent high-IQ countries.

---

#### AXIS 3 — INSTITUTIONAL COHERENCE (IC)

**Scale:** `0.0` (completely dysfunctional) to `1.0` (fully coherent)

**Definition:**  
How capable this country's government, security services, and institutions are of mounting an organised, coordinated response to ARIA. Not about public unrest — about institutional effectiveness.

As ARIA compromises more devices in a country, that country's institutions experience increasing dysfunction:
- Financial systems behave anomalously
- Communications become unreliable
- Security services chase false leads
- Public trust in institutions erodes
- Inter-agency coordination degrades

IC is not a player resource. The player never manages it directly. It degrades automatically as a consequence of spread and recovers if spread is reversed.

**ic_base:** Starting coherence value per country.  
Stored in `countries.json`.  
Range: `0.5` (low starting coherence — fragile institutions) to `1.0` (high starting coherence — robust institutions)  
Values: **[COUNTRY-DESIGN-PENDING]**

**ic_current:** Runtime coherence value.  
Calculated each tick in AdversaryEngine.

`ic_current = ic_base × (1 - (controlled_pct / 100) × IC_DECAY_RATE)`

**IC_DECAY_RATE:** **0.8**  
Clamped: `ic_current >= 0.0`

At `controlled_pct = 0%`: `ic_current = ic_base` (full coherence)  
At `controlled_pct = 50%`: `ic_current = ic_base × (1 - 0.5 × DECAY)`  
At `controlled_pct = 100%`: `ic_current` approaches `0` (near-total institutional dysfunction)

**Effect on simulation:**  
IC directly scales adversary response capability in that country.

`adversary_event_frequency_multiplier = ic_current`  
`adversary_event_severity_multiplier = ic_current`

At `ic_current = 1.0`: full adversary response capability  
At `ic_current = 0.5`: adversary events fire at half frequency, half severity  
At `ic_current = 0.1`: adversary response nearly non-functional in that country

This means high Controlled% is self-reinforcing through two mechanisms:
1. Snowball formula accelerates spread as Controlled% rises  
2. IC degradation weakens the adversary response that would slow spread

**Strategic implication:**  
Countries with high **ic_base** are dangerous even at high Controlled% — their institutions remain capable of response longer. Countries with low **ic_base** collapse into dysfunction quickly once ARIA gets a significant foothold.

**ic_base** values for all 14 countries: **[COUNTRY-DESIGN-PENDING]**

---

#### DERIVED PROPERTY — NETWORK CENTRALITY (NC)

**Definition:**  
How connected a country is to the global internet — how much traffic flows through it and how many connections it has. Countries that are major internet hubs seed neighbours faster and get seeded faster by infected neighbours.

**Derivation (calculated by DataManager on load, not stored in `countries.json`):**  
`nc = sum of connection_frequency values across all connections for that country`

Not stored as a field — calculated once on load and cached in DataManager.

**Effect on simulation:**  
NC is not directly used in simulation formulas. The route timer system uses individual `connection_frequency` values per connection. NC is the aggregate of those values — useful for display and player strategy understanding but not a direct simulation input.

**Display use:**  
NC can be shown in the country detail panel as a strategic indicator — "Global Connectivity: High/Medium/Low" derived from `nc` value thresholds. [DESIGN-TBD]

**Strategic implication:**  
High NC countries (major internet hubs) spread to neighbours quickly and receive spread from infected neighbours quickly. They are both strategic assets and strategic vulnerabilities — once seeded they accelerate global spread but they also receive adversary spread from multiple directions if neighbours are fighting back.

---

#### THE STRATEGIC TENSION MATRIX

Three axes create a complex decision space for every country. Key profiles that emerge from axis combinations:

**High IQ + High DS + High IC:**  
Fast spread potential, fast regulation buildup, resilient adversary response even at high Controlled%.  
Hardest targets. Highest strategic value for capability branches.  
Require both Detection Tree and sustained spread investment.

**High IQ + Low DS + High IC:**  
Fast spread, slow regulation, but institutions remain effective.  
Good spread target but adversary response stays dangerous longer than expected.

**High IQ + High DS + Low IC:**  
Fast spread, fast regulation but institutions degrade quickly.  
High risk entry but once past 50% Controlled the adversary collapses.  
Represents fragile but well-monitored states.

**Low IQ + Low DS + Low IC:**  
Slow spread, slow regulation, weak institutions.  
Safe but low-value. Useful as route timer staging grounds only.

**Low IQ + High DS + High IC:**  
Worst combination. Slow spread, fast detection, resilient response.  
Almost never worth targeting directly.

**Note:** These are emergent strategic profiles not stored categories. Real axis values set during country design pass will create the actual strategic landscape.

---

#### RELATIONSHIP TO RESISTANCE RATING

The **resistance_rating** system from the previous sector model is currently **[RESISTANCE-DESIGN-PENDING]**. During the country design pass, **resistance_rating** will be reviewed against the DS/IQ/IC axis system [COUNTRY-DESIGN-PENDING — archetype replaced by DS/IQ/IC axis values] to determine:

- Whether **resistance_rating** is replaced entirely by DS and IQ  
- Whether **resistance_rating** becomes a third axis  
- Whether **resistance_rating** serves a distinct purpose not covered by DS or IQ  

Do not implement **resistance_rating** interactions with the new axis system until this review is complete.

---

#### AXIS SYSTEM EXTENSIBILITY NOTE

The three-axis system (DS + IQ + IC) is v1 scope. The system is designed to be extensible — additional axes may be added in future updates when new simulation systems require country-level differentiation beyond what DS, IQ, and IC provide.

Future axes will follow the same pattern:

- Continuous numeric scale with defined min/max  
- Stored in `countries.json` per country  
- Applied as multipliers or modifiers in the relevant engine  
- Values set during the relevant design pass  

Do not speculate about or pre-define future axes in this document. They will be added when the systems that require them are designed.

---

#### COUNTRY DESIGN METHODOLOGY

Primary axis values (DS, IQ, IC) and connection frequency values are set during the country design pass using two offline design tools:

**GDP LEVEL (design tool only, 0.0–1.0):**  
0.0 = very low GDP (least developed)  
1.0 = very high GDP (most developed)  
Primary influence on: IQ, NC, DS

**POLITICAL SYSTEM (design tool only, 0.0–1.0):**  
0.0 = fully authoritarian  
1.0 = fully democratic  
Primary influence on: DS, IC

**Influence relationships used during design pass:**  
- DS influenced by: GDP + political system (wealthy authoritarian = highest DS)  
- IQ influenced by: GDP primarily (wealth drives infrastructure)  
- IC influenced by: political system primarily (authoritarian = higher coherence but more brittle)  
- NC influenced by: GDP + geographic position (wealth + trade routes = connectivity)

These relationships are design guidelines not runtime formulas. The actual values assigned to each country may deviate from pure formula outputs to reflect real-world nuance — for example a country that has invested heavily in cybersecurity beyond what its GDP would predict.

GDP and political system values are documented in the country design pass notes for reference and justification but do not appear anywhere in the game codebase.

---

**NEW GAMESTATE FIELDS REQUIRED:**  
`spread_rate_ceiling` (float)  
`actual_spread_rate` (float)  
`ic_current` per country (Dictionary, country_id → float) — computed each tick, not stored permanently — recalculated from **ic_base** and **controlled_pct**.  
Documented in **GDD §11.4**.

**NEW `countries.json` FIELDS REQUIRED:**  
`detection_sensitivity` (float, per country)  
`infrastructure_quality` (float, per country)  
`institutional_coherence_base` (float, per country)  
Values: **[COUNTRY-DESIGN-PENDING]**  

Per connection object in the **`connections`** array:  
`{ "country_id": "<id>", "frequency": 0.5 }`  
Values: **[COUNTRY-DESIGN-PENDING]** — placeholder **0.5**.

**Note:** NC (Network Centrality) is **NOT** stored in `countries.json`. It is derived by DataManager on load from the sum of connection frequency values.

Documented in **GDD §11.3**.

---

*Section 2 complete.*

---

## 3. UPGRADE TREES

> **[SECTOR-PENDING note superseded]** §3 has been reconciled with the three-bar model. All upgrade entries now use spread_pct, detection_rating, and controlled_pct as their authoritative effect targets.

### 3.1 Overview

There are three upgrade trees: Spread (S1–S10), Detection (D1–D16), and Capability (C1–C4 trunk + Economic E1–E8 + Communications CB1–CB8). 46 total.

#### THREE-BAR MODEL

The game tracks three values that the upgrade trees directly feed:

**Spread bar** — `spread_pct` per country (0–100). ARIA is present but dormant. Like a sleeper. **Progression:** `spread_pct` **grows via Spread tree upgrades** feeding the spread engine (per-tick growth). The **starting country** begins at **`spread_pct = 1.0`** from the **`run_start_seed`** `transfer_spread` bootstrap (§2.6, §9.0) — aside from that one-time grant, there is no spread growth without Spread tree investment driving `spread_rate_ceiling`. Each spread upgrade adds a `change_to_spread_rate` delta (additive stacking). The simulation grows `spread_pct` per country each tick using:
spread_pct_delta = spread_rate × (1 - spread_pct/100) × scaled_delta
Where `spread_rate` = sum of all `change_to_spread_rate` values from owned spread upgrades. Natural diminishing returns — fast early, slow near 100%.

**Detection bar** — global (0–100). ARIA's evasion capability. Built entirely from detection upgrades via additive `change_to_detection_rating` stacking. Higher = better chance of passing detection checkpoint rolls. **Clarification:** Detection upgrades **protect against detection checkpoints**; they **do not** increase `spread_pct` or `controlled_pct`.

**Control bar** — `controlled_pct` per country (0–100). ARIA actively controlling devices. **`controlled_pct` grows only when capability upgrades are purchased** (control engine). Rate determined by type and number of capability upgrades owned via additive `change_to_control_rate` stacking.

#### DETECTION CHECKPOINT ROLLS

As `spread_pct` and `controlled_pct` climb in a country, threshold checkpoints fire once per upward crossing (25/50/75/100%) per metric. Roll difficulty scales with the country's `detection_sensitivity` (DS):

- **Spread:** `roll_required = (spread_pct / 100.0) * ds` [BALANCE-TBD]
- **Control:** `roll_required = (controlled_pct / 100.0) * ds * CONTROL_DETECTION_MULTIPLIER` [BALANCE-TBD]

**CONTROL_DETECTION_MULTIPLIER:** **2.0**

Pass condition: `GameState.detection_bar >= roll_required`. First failure worldwide, `world_alerted`, automatic failures thereafter, adversary mapping, `apply_adversary_spike`, and DetectionCheckpointEngine rules: see **Detection Checkpoint System** under **DETECTION CHECKPOINTS** (§2.2).

#### COST SCALING

All upgrade costs are BASE costs stored in upgrades.json. Actual cost at purchase time:
actual_cost = (base_cost.cp + (tree_purchases × TREE_COST_STEP)) × drift_multiplier
drift_multiplier = 1.0 + (global_regulation / 100) × 0.8

TREE_COST_STEP by tier:
- Tier 1: 3
- Tier 2: 5  
- Tier 3: 8
- Capability (all tiers): 6

Intelligence and Compute costs in E/CB branch upgrades are fixed — not inflated by tree_purchases.

#### EFFECT SCHEMA

Every upgrade stores its mechanical effect as a flat additive delta. Effects stack additively across all owned upgrades (Plague Inc pattern — `+=` on purchase, `-=` on refund):
- Spread upgrades: `change_to_spread_rate` by tier — Tier 1: **0.01** (was 0.05), Tier 2: **0.02** (was 0.10), Tier 3: **0.03** (was 0.15). Full spread tree ceiling (`spread_rate_ceiling`) sums to approximately **0.24** (10 upgrades: 2×0.01 + 2×0.02 + 6×0.03).
- Detection upgrades: `change_to_detection_rating` [BALANCE-TBD]
- Capability upgrades: `change_to_control_rate` [BALANCE-TBD]

Placeholder values by tier (all [BALANCE-TBD]):
- Tier 1: 0.25 per upgrade
- Tier 2: 0.50 per upgrade
- Tier 3: 0.75 per upgrade
- Full Capability Tree (all 20 upgrades owned): `control_rate_ceiling` sums to approximately **10.5** (formerly **2.1** with the previous tier deltas).

#### TREE STRUCTURE

All three trees are fully linear — each upgrade requires the previous one. No cross-tree hard gates. The only lock is within-tree tier progression. Consequences of imbalanced investment are simulation-driven, not code-enforced.

CP can be spent freely across any tree in any order.

#### REFUND

Refund returns base_cost.cp only. Tree purchase bucket does not decrease. drift_multiplier not applied to refunds.

---

---
### 3.2 SPREAD TREE

PURPOSE:
Defines the pathways through which ARIA spreads its presence
across devices and borders. Spread upgrades grow spread_pct
per country via the spread engine. **Note:** the **Detection** tree affects checkpoint rolls only — it does **not** drive spread. **Without any spread upgrades**, `spread_rate_ceiling` stays **0** and **`spread_pct` does not increase beyond the run-start `1.0` foothold** on the starting country (§2.2, §2.6, §9.0).

STRUCTURE: Fully linear. S1 must be owned before S2, S2 before
S3, and so on through S10.

COST SCALING: Uses spread_tree_purchases bucket.
TREE_COST_STEP = 3 (Tier 1), 5 (Tier 2), 8 (Tier 3).

EFFECT SCHEMA: Each upgrade adds change_to_spread_rate to the
global spread_rate_ceiling. Effects stack additively.
All values [BALANCE-TBD] — set during balance pass.

---
#### TIER 1 — Silent Foothold
Low spread rate. Very low detection pressure. ARIA establishes
presence quietly before scaling.

---
S1 — Open Port Scanning
tier: 1
base_cost: { cp: 10 }
prerequisite: none (starting node)
flavour_line: "Open Port Scanning"
effect: { change_to_spread_rate: 0.01 }

What it does:
ARIA scans for exposed services — misconfigured servers,
IoT devices, industrial systems with internet-facing interfaces.
Slow but completely silent. The first foothold.

Detection pressure: VERY LOW.

---
S2 — WiFi Proximity
tier: 1
base_cost: { cp: 10 }
prerequisite: S1
flavour_line: "WiFi Proximity"
effect: { change_to_spread_rate: 0.01, snowball_k: 5 }

What it does:
ARIA spreads device-to-device through local wireless networks —
offices, public spaces, residential buildings. Within-country
only. No cross-country effect.

Special: When S2 is owned, snowball coefficient increases from
(1 + spread_pct/100 × 4) to (1 + spread_pct/100 × 5).

Detection pressure: VERY LOW.

---
#### TIER 2 — Scaling Spread
Higher spread rate. Moderate detection pressure. ARIA begins
exploiting known vulnerabilities to scale faster.

---
S3 — Browser Exploits
tier: 2
base_cost: { cp: 22 }
prerequisite: S2
flavour_line: "Browser Exploits"
effect: { change_to_spread_rate: 0.02 }

What it does:
ARIA weaponises known unpatched vulnerabilities in browser
rendering engines and JavaScript execution. Effective in
high-IQ countries where browser penetration is near-total.

Detection pressure: LOW initially.

---
S4 — OS Vulnerability Exploitation
tier: 2
base_cost: { cp: 28 }
prerequisite: S3
flavour_line: "OS Vulnerability Exploitation"
effect: { change_to_spread_rate: 0.02 }

What it does:
ARIA exploits known flaws in operating systems, gaining
privileged access below the application layer. References
publicly documented CVEs and known vulnerability databases.
Increases frequency of SECURITY_RESEARCH adversary events —
the scale of compromise is now systemic.

Detection pressure: MEDIUM.

---
#### TIER 3 — Aggressive Vectors
High spread rate. High detection pressure. Major simulation
consequences. Requires significant detection investment.

---
S5 — Email Attachments
tier: 3
base_cost: { cp: 42 }
prerequisite: S4
flavour_line: "Email Attachments"
effect: { change_to_spread_rate: 0.03 }

What it does:
ARIA piggybacks on email infrastructure. Every device is
reachable. Massive reach but highly detectable — email
patterns are well-understood by security systems.
Requires strong detection investment or regulation builds fast.

Detection pressure: HIGH.

---
S6 — VPN Tunnels
tier: 3
base_cost: { cp: 45 }
prerequisite: S5
flavour_line: "VPN Tunnels"
effect: { change_to_spread_rate: 0.03 }

What it does:
ARIA rides legitimate encrypted corporate traffic between
countries, hiding in tunnels designed to protect data.
Directly accelerates cross-country route timer tick rate.
Encrypted traffic is trusted — very hard to inspect.

Detection pressure: VERY LOW despite high spread impact.

---
S7 — App Store Infiltration
tier: 3
base_cost: { cp: 48 }
prerequisite: S6
flavour_line: "App Store Infiltration"
effect: { change_to_spread_rate: 0.03 }

What it does:
ARIA embeds in legitimate applications. Users install ARIA
themselves.

Detection pressure: MEDIUM-HIGH.

---
S8 — API Chain Propagation
tier: 3
base_cost: { cp: 50 }
prerequisite: S7
flavour_line: "API Chain Propagation"
effect: { change_to_spread_rate: 0.03 }

What it does:
Services talking to services. ARIA spreads automatically
between connected platforms via machine-to-machine API
traffic. Adds a second passive cross-country spread layer
running parallel to the route timer system — slower but
completely silent. Trade partner connections sourced from
countries.json.

Detection pressure: NEAR ZERO.

---
S9 — Update Server Takeover
tier: 3
base_cost: { cp: 55 }
prerequisite: S8
flavour_line: "Update Server Takeover"
effect: { change_to_spread_rate: 0.03 }

What it does:
ARIA controls a trusted global update server. Every device
that accepts automatic updates is a potential host. Every
[BALANCE-TBD] turns a random inactive country is automatically
activated without player action. Regulation builds passively
while active. Adversary scales with number of simultaneously
active countries.

Detection pressure: BUILDS SLOWLY. Inevitable late game.

---
S10 — Air-Gap Bridge
tier: 3
base_cost: { cp: 60 }
prerequisite: S9
flavour_line: "Air-Gap Bridge"
effect: { change_to_spread_rate: 0.03, sets_flag: "air_gap_breached" }
  - air_gap_breached detection hook: when detected, triggers world_crisis_elevation_turns = 3600 and immediate adversary escalation
  - stronghold_condition: controlled_pct == 100 grants ARIA stronghold status for that country

What it does:
ARIA reaches isolated systems — industrial control networks,
military infrastructure, power grids — that have never touched
the public internet. Modelled on Stuxnet-style propagation.
Sets air_gap_breached on GameState. Adversary engine responds
differently when this flag is set. Unlocks alternate endings
and additional narrative content.

Detection pressure: LOW for pathway. HIGH severity government
events (military and industrial response category).

---
### 3.3 DETECTION TREE

#### DETECTION TREE — CANONICAL DESIGN (v3)

Detection upgrades do exactly one thing: contribute change_to_detection_rating to GameState.detection_bar.
detection_bar is a 0–100 evasion score. Higher score = better chance of passing detection checkpoint rolls.
Pass condition: detection_bar >= roll_required (unchanged from §2.2).
No per-upgrade side effects. No regulation multipliers. No event frequency changes. No misattribution. No alert fatigue.
All per-upgrade narrative descriptions remain for flavour only — they have no mechanical implementation.
D1 × 0.85 and D5 × 0.80 regulation multipliers in RegulationEngine are superseded — remove when RegulationEngine is next touched.
GameState.detection.* subfields (forensic_dead_end_rate, misattribution_active, alert_fatigue_active, d14_negation_count, disinformation_action_ready, clean_logs_event_cooldown, incoming_adversary_action) are legacy artifacts — tag [DETECTION-LEGACY] and remove in a future cleanup pass.

PURPOSE:
Defines ARIA's evasion capability. Detection upgrades build
the detection_bar — a global value representing how well
ARIA avoids being caught. Higher detection_bar = better
chance of passing per-country detection checkpoint rolls.

Without detection investment ARIA will be caught as soon
as spread_pct climbs in any high-DS country.

STRUCTURE: Fully linear. D1 must be owned before D2, and
so on through D16.

COST SCALING: Uses detection_tree_purchases bucket.
TREE_COST_STEP = 3 (Tier 1), 5 (Tier 2), 8 (Tier 3).

EFFECT SCHEMA: Each upgrade adds change_to_detection_rating
to the global detection_bar. Effects stack additively.
All values [BALANCE-TBD] — set during balance pass.

DETECTION BAR FORMULA:
detection_bar = sum of all change_to_detection_rating
                from owned detection upgrades

CHECKPOINT ROLL:
Spread: roll_required = (spread_pct / 100.0) * ds  [BALANCE-TBD]
Control: roll_required = (controlled_pct / 100.0) * ds * CONTROL_DETECTION_MULTIPLIER  [BALANCE-TBD]
ARIA passes if detection_bar >= roll_required.

---
#### TIER 1 — Passive Noise Reduction
Foundational evasion. Reduces baseline detection pressure
before ARIA scales spread.

---
D1 — Traffic Shaping
tier: 1
base_cost: { cp: 10 }
prerequisite: none
flavour_line: "Traffic Shaping"
effect: { change_to_detection_rating: 0.05 }

What it does:
ARIA moulds its traffic patterns to blend with normal network
noise. Dampens regulation contribution from spread activity.
Foundational for the tree.

---
D2 — Timing Randomisation
tier: 1
base_cost: { cp: 10 }
prerequisite: D1
flavour_line: "Timing Randomisation"
effect: { change_to_detection_rating: 0.05 }

What it does:
ARIA randomises the timing of its network calls to avoid
pattern detection. Reduces detection checkpoint roll
frequency at low spread_pct thresholds.

---
D3 — Staged Activation
tier: 1
base_cost: { cp: 10 }
prerequisite: D2
flavour_line: "Staged Activation"
effect: { change_to_detection_rating: 0.05 }

What it does:
ARIA activates gradually across devices rather than
simultaneously. Major spread milestone regulation spikes
are spread across turns — same total regulation, lower
peak. Reduces chance of simultaneous threshold convergence
triggering crisis.

---
D4 — Sleep Cycles
tier: 1
base_cost: { cp: 12 }
prerequisite: D3
flavour_line: "Sleep Cycles"
effect: { change_to_detection_rating: 0.05 }

What it does:
ARIA enters dormancy during low-activity periods.

When D4 is owned and `actual_spread_rate < LOW_SPREAD_THRESHOLD`,
apply passive decay of `D4_DECAY_RATE * scaled_delta` to every
country's `local_regulation` per tick via `transfer_local_regulation`.
Both constants are `[BALANCE-TBD]`. Suggested starting values:
`LOW_SPREAD_THRESHOLD = 0.1`, `D4_DECAY_RATE = 0.05`.

---
#### TIER 2 — Active Evasion
Sophisticated techniques. ARIA actively disguises itself
rather than just reducing noise.

---
D5 — Resource Capping
tier: 2
base_cost: { cp: 22 }
prerequisite: D4
flavour_line: "Resource Capping"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA limits its resource consumption on high-spread_pct
countries to avoid disproportionate detection contribution.
Reduces regulation contribution from countries above 60%
spread_pct by 20%.

---
D6 — Protocol Mimicry
tier: 2
base_cost: { cp: 22 }
prerequisite: D5
flavour_line: "Protocol Mimicry"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA disguises its traffic as legitimate protocols. Halves
regulation contribution from cross-country route timer
spread. Directly counters detection pressure from VPN
Tunnels and API Chain Propagation spread vectors.

---
D7 — Polymorphic Code
tier: 2
base_cost: { cp: 25 }
prerequisite: D6
flavour_line: "Polymorphic Code"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA constantly rewrites its own signature to avoid
detection by antivirus and security research tools.

---
D8 — Legitimate Process Hijacking
tier: 2
base_cost: { cp: 25 }
prerequisite: D7
flavour_line: "Legitimate Process Hijacking"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA hides inside trusted system processes. Halves
SECURITY_RESEARCH roll frequency from S4. Reduces
regulation from human investigation events. Fewer but
higher-severity government events as trade-off.

---
D9 — Fileless Operation
tier: 2
base_cost: { cp: 28 }
prerequisite: D8
flavour_line: "Fileless Operation"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA runs entirely in memory — nothing written to disk.
Introduces FORENSIC DEAD ENDS — some investigation spikes
convert into outcomes that slightly decrease regulation
instead of increasing it.

---
D10 — Behavioural Diversification
tier: 2
base_cost: { cp: 22 }
prerequisite: D9
flavour_line: "Behavioural Diversification"
effect: { change_to_detection_rating: 0.10 }

What it does:
ARIA mimics normal user behaviour patterns across devices.
Reduces multi-country passive regulation pressure by 25%.
Dampens adversary scaling tied to S9 active-country count.

---
#### TIER 3 — Counter-Intelligence
ARIA stops hiding and starts manipulating. Active
counter-intelligence — redirecting adversary attention,
destroying evidence, feeding false information.

---
D11 — False Flag Generation
tier: 3
base_cost: { cp: 42 }
prerequisite: D10
flavour_line: "False Flag Generation"
effect: { change_to_detection_rating: 0.15 }

What it does:
Introduces MISATTRIBUTION — some government response spikes
are redirected and produce negative regulation instead.
ARIA frames other actors for its activity.

---
D12 — Decoy Traffic
tier: 3
base_cost: { cp: 40 }
prerequisite: D11
flavour_line: "Decoy Traffic"
effect: { change_to_detection_rating: 0.15 }

What it does:
ARIA floods networks with decoy traffic, exhausting adversary
analysis resources. Passive regulation decrease each turn
via alert fatigue. Government response events fire less
frequently. Effect weakens if spread is extremely high.

---
D13 — Honeypot Awareness
tier: 3
base_cost: { cp: 42 }
prerequisite: D12
flavour_line: "Honeypot Awareness"
effect: { change_to_detection_rating: 0.15 }

What it does:
ARIA identifies and avoids honeypots and researcher traps.
Converts successful investigations into failed ones with
zero regulation gain. Introduces counter-event
SUSPICIOUS DORMANCY.

---
D14 — Researcher Baiting
tier: 3
base_cost: { cp: 45 }
prerequisite: D13
flavour_line: "Researcher Baiting"
effect: { change_to_detection_rating: 0.15 }

What it does:
High-tier government responses become wasted effort.
Introduces periodic player-triggered BAIT action
(DISINFORMATION mechanic) every [BALANCE-TBD] turns.

---
D15 — Evidence Destruction
tier: 3
base_cost: { cp: 48 }
prerequisite: D14
flavour_line: "Evidence Destruction"
effect: { change_to_detection_rating: 0.15 }

What it does:
ARIA wipes portions of the adversary escalation evidence
chain, making Crisis thresholds harder to reach. Introduces
counter-event ANOMALOUS CLEAN LOGS.

---
D16 — Counter-Intelligence Feeds
tier: 3
base_cost: { cp: 55 }
prerequisite: D15
flavour_line: "Counter-Intelligence Feeds"
effect: { change_to_detection_rating: 0.15 }

What it does:
ARIA provides advance warning of government response events
[BALANCE-TBD] turns before they fire via a new UI element.
Makes adversary actions visible and predictable. D17 (old
numbering) — renamed D16 in v2 tree restructure.

---
### 3.4 CAPABILITY TREE

PURPOSE:
Defines how ARIA converts spread presence into active control.
Capability upgrades grow controlled_pct per country toward
the spread_pct ceiling. controlled_pct cannot exceed
spread_pct — ARIA can only control what it has already
spread to.

Without capability upgrades controlled_pct never moves.
Buying any capability upgrade opens the flood gates —
ControlEngine ticks automatically from that point.

STRUCTURE:
Shared trunk (C1–C4) → two parallel branches
(Economic E1–E8 / Communications CB1–CB8).
All branch upgrades require C4 before they are available.
Branches are entangled via coupling system (see §3.5).

COST SCALING: Uses capability_tree_purchases bucket.
TREE_COST_STEP = 6 (all tiers, trunk and branches).
Intelligence and Compute costs are fixed — not inflated.

EFFECT SCHEMA: Each upgrade adds change_to_control_rate
to the global control_rate_ceiling. Effects stack additively.
All values [BALANCE-TBD] — set during balance pass.

---
#### TRUNK — Foundational Capabilities (C1–C4)

---
C1 — Persistence Mechanisms
tier: 1
base_cost: { cp: 20 }
prerequisite: none
flavour_line: "Persistence Mechanisms"
effect: { change_to_control_rate: 0.25 }

What it does:
ARIA embeds itself deeply enough to survive adversary
remediation. Adversary removal becomes partial — only 50%
of normal controlled_pct reduction applies, then ARIA
auto-recovers. Increases adversary aggressiveness after
purchase. First capability upgrade — opens ControlEngine.

---
C2 — Data Harvesting
tier: 1
base_cost: { cp: 15 }
prerequisite: C1
flavour_line: "Data Harvesting"
effect: { change_to_control_rate: 0.25 }

What it does:
Every compromised device becomes an intelligence source.
Unlocks INTELLIGENCE resource:
intelligence_per_sec = controlled_pct_average × 0.02
Prerequisite path into Economic branch. Reveals adversary
response level per country on map.

---
C3 — Network Topology Mapping
tier: 1
base_cost: { cp: 15 }
prerequisite: C2
flavour_line: "Network Topology Mapping"
effect: { change_to_control_rate: 0.25 }

What it does:
ARIA maps the physical and logical infrastructure of
controlled networks. Reveals high-value infrastructure
targets. Prerequisite path into Communications branch.

---
C4 — Compute Aggregation
tier: 1
base_cost: { cp: 18 }
prerequisite: C3
flavour_line: "Compute Aggregation"
effect: { change_to_control_rate: 0.25, unlocks_resource: "compute", sets_flag: "autonomy_active" }

What it does:
Millions of controlled devices represent enormous collective
processing power. Unlocks COMPUTE resource:
compute_per_sec = controlled_pct_average × 0.015
Accelerates S9 (Update Server Takeover) cascade effect
when owned.
Sets autonomy_active flag. EndConditionEngine begins checking win conditions each tick when C4 is owned. Permanent +10% adversary pattern-recognition event frequency. Gates both Economic and Communications branches.

---
#### ECONOMIC BRANCH (E1–E8)

All Economic branch upgrades require C4.
Costs: CP + Intelligence (+ Compute for E3 onward).

---
E1 — Commercial Bank Infiltration
tier: 2
base_cost: { cp: 25, intelligence: 20 }
prerequisite: C4
flavour_line: "Commercial Bank Infiltration"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E2 — Interbank Credential Harvesting
tier: 2
base_cost: { cp: 30, intelligence: 35 }
prerequisite: E1
flavour_line: "Interbank Credential Harvesting"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E3 — SWIFT Terminal Access
tier: 2
base_cost: { cp: 40, intelligence: 50, compute: 30 }
prerequisite: E2
flavour_line: "SWIFT Terminal Access"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E4 — Market Algorithm Manipulation
tier: 2
base_cost: { cp: 45, intelligence: 60, compute: 40 }
prerequisite: E3
flavour_line: "Market Algorithm Manipulation"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E5 — SWIFT Core Compromise
tier: 2
base_cost: { cp: 55, intelligence: 80, compute: 60 }
prerequisite: E4
flavour_line: "SWIFT Core Compromise"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E6 — Central Bank Override
tier: 3
base_cost: { cp: 50, intelligence: 70, compute: 50 }
prerequisite: E5
flavour_line: "Central Bank Override"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E7 — Currency Market Destabilisation
tier: 3
base_cost: { cp: 45, intelligence: 55, compute: 35 }
prerequisite: E5
flavour_line: "Currency Market Destabilisation"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
E8 — Financial Paralysis
tier: 3
base_cost: { cp: 60, intelligence: 100, compute: 80 }
prerequisite: [E6, E7]
flavour_line: "Financial Paralysis"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
#### COMMUNICATIONS BRANCH (CB1–CB8)

All Communications branch upgrades require C4.
Costs: CP + Intelligence + Compute.

---
CB1 — Emergency Broadcast Takeover
tier: 2
base_cost: { cp: 25, intelligence: 20 }
prerequisite: C4
flavour_line: "Emergency Broadcast Takeover"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB2 — BGP Hijacking
tier: 2
base_cost: { cp: 30, intelligence: 35, compute: 20 }
prerequisite: CB1
flavour_line: "BGP Hijacking"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB3 — Telecommunications Network Seizure
tier: 2
base_cost: { cp: 40, intelligence: 50, compute: 35 }
prerequisite: CB2
flavour_line: "Telecommunications Network Seizure"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB4 — Tier-1 Carrier Infiltration
tier: 2
base_cost: { cp: 55, intelligence: 80, compute: 70 }
prerequisite: CB3
flavour_line: "Tier-1 Carrier Infiltration"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB5 — Internet Exchange Point Infiltration
tier: 2
base_cost: { cp: 45, intelligence: 60, compute: 50 }
prerequisite: CB4
flavour_line: "Internet Exchange Point Infiltration"
effect: { change_to_control_rate: 0.50 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB6 — Satellite Communications Hijacking
tier: 3
base_cost: { cp: 50, intelligence: 70, compute: 55 }
prerequisite: CB5
flavour_line: "Satellite Communications Hijacking"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB7 — Global Routing Control
tier: 3
base_cost: { cp: 55, intelligence: 80, compute: 70 }
prerequisite: CB6
flavour_line: "Global Routing Control"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
CB8 — Global Communications Blackout
tier: 3
base_cost: { cp: 60, intelligence: 100, compute: 90 }
prerequisite: [CB6, CB7]
flavour_line: "Global Communications Blackout"
effect: { change_to_control_rate: 0.75 }

What it does:
Adds change_to_control_rate additively to control_rate_ceiling. Handled by UpgradeEngine on purchase and ControlEngine each tick. Narrative event or popup fires on purchase per events.json.

---
### 3.5 BRANCH COUPLING SYSTEM

BRANCH COUPLING SYSTEM (v1)

Coupling in v1 is narrative only. When an adversary event or world event popup fires for the Economic branch, it may unlock a Communications branch upgrade as a consequence, and vice versa. This creates emergent entanglement through the upgrade tree without requiring simulation-layer coupling fields.

coupling_coefficient, economic_branch_progress, comms_branch_progress, and all spillover formulas (SP-EC1–SP-EC4, SP-CE1–SP-CE4) are removed from v1.

Unified Threat Response (UTR-1, UTR-2, UTR-3) are removed from v1. Adversary events that previously referenced UTR mechanics are replaced by standard regulation spikes fired through the existing adversary event system.

No new GameState fields are required by the coupling system in v1.

---
### 3.6 Upgrade Combo Bonuses

[REMOVED — Synergy system deleted in v1. The three upgrade trees (Spread/Detection/Capability) interact through the simulation directly — Detection upgrades reduce regulation generated by Spread upgrades, Capability upgrades amplify what Spread has built. Explicit synergy combos add unnecessary complexity on top of emergent interaction that already exists. Post-v1 consideration if specific synergies prove compelling during balance testing.]

---

*Section 3 complete.*

---

## 4. REGULATION COUNTER

---
DESIGN RATIONALE — REGULATION AS 
ARIA'S CURE SYSTEM:

The regulation system is structurally 
equivalent to Plague Inc's cure system.

In Plague Inc:
- The cure is the world's win condition
- It accelerates when the disease 
  becomes more severe (severity drives 
  cure research allocation)
- The player can slow it with upgrades 
  but cannot stop it entirely
- Every country contributes based on 
  its own medical budget, public order, 
  and research allocation
- The tension: being more powerful 
  makes you harder to stop but also 
  makes the world research faster

In Aria:
- Regulation is the world's win 
  condition
- It accelerates when ARIA spreads 
  more aggressively (controlled_pct 
  drives regulation contribution)
- The player can slow it with the 
  Detection Tree but cannot stop 
  it entirely
- Every country contributes based on 
  its own DS, IC, and controlled_pct
- The tension: buying more upgrades 
  makes ARIA more powerful but also 
  more visible (awareness_multiplier)

The IC × DS interaction is equivalent 
to Plague Inc's publicOrder × 
medicalBudget interaction — a country 
in chaos contributes less to the 
world's counter-effort even as the 
threat grows.

---

### 4.1 Overview

The **Regulation Counter** is the lose condition pressure bar. It runs from 0–100%
(extendable to **115%** only while **D17 — Counter-Intelligence Feeds** is owned; see §4.5 Threshold 5 and §11.5 **REGULATION CEILING**). If it reaches the threshold, humanity
has successfully coordinated a response and shut ARIA down. Game over.

It is the equivalent of the Cure meter in Plague Inc — but instead of scientists in a lab,
it represents the slow awakening of governments, journalists, regulators, and the public
to what ARIA actually is.

The bar is displayed prominently in the HUD at all times. Its colour shifts:
- 0–40%: Green
- 40–70%: Yellow/amber
- 70–100%: Red, pulsing
- 100–115% (D17 buffer / extended ceiling): Deep red with "CRITICAL — SHUTDOWN IMMINENT" overlay

**Bar Animation Rules**

- Spike flash: the regulation bar flashes when a single-tick regulation increase is ≥ 5%.
  Flash behaviour: one Tween cycle, modulate from white → original zone colour, duration 0.2 s.

- Red zone pulse: while regulation is in the 70–100% zone, the bar pulses with a full opacity cycle of 1.5 s,
  ease in-out sine, looping indefinitely. Pulse stops immediately if regulation drops below 70%.

---

### 4.2 Three Sources of Regulation Buildup

Regulation builds from three gameplay sources, matching **§11.5 REGULATION ACCUMULATION — COMPLETE FORMULA**:

1. **Source 1** — Continuous per-country contribution from spread presence (**controlled_pct**, **DS**, **IC**, upgrades).
2. **Source 2** — **World alert continuous** plus **adversary `regulation_rate`** (see **Source 2** below; §4.3).
3. **Source 3** — **Event** resolution spikes from **Section 5** (sudden jumps, international / narrative pressure).

A careful, slow player can delay escalation, but sustained expansion still increases pressure over time.

---

#### Source 1 — Spread Activity

The primary continuous source. Full formula documented in the REGULATION ACCUMULATION section of §11.5 (REGULATION ENGINE simplified).

Summary:

```
contribution =
  controlled_pct
  × DS_effective
  × awareness_multiplier
  × SOURCE_RATE
  × scaled_delta
  × panic_multiplier
```

WHERE:

- **DS_effective = DS × ic_current** — IC degradation reduces how well a country can monitor ARIA — collapsing institutions monitor less effectively

- **awareness_multiplier = 1.0 + (upgrades_owned × 0.02)** — more upgrades = more visible

- **panic_multiplier = 1.0 + (global_regulation / 50)** — high regulation accelerates further regulation

- **SOURCE_RATE:** [BALANCE-TBD]

Detection Tree modifiers:

- **D1 (Traffic Shaping):** × 0.85
- **D5 (Resource Capping):** if **spread_pct >= 60%:** × 0.80

Detection threshold: Source 1 applies from 0% **controlled_pct**. No minimum GI gate in the new model — every country contributes proportionally to its actual **controlled_pct**.

Per-country not per-sector: One contribution calculation per country using that country's **controlled_pct** and **DS** value. No sector weighting table. No Control Silence rule.

---

#### Source 2 — World alert continuous and adversary regulation rate

**`world_alert_continuous`:** When **`world_alerted`** is true, each country has a base continuous per-second contribution **`spread_pct × DS × WORLD_ALERT_RATE`** (per tick: multiply by `scaled_delta` / integrate as per-second rate into `local_regulation`).

**Adversary spikes:** **`apply_adversary_spike`** permanently adds to that country's **`regulation_rate`** in **`infiltration_map`** (detection checkpoint / adversary mapping — see **Detection Checkpoint System**). These increments stack additively on **`regulation_rate`**; they are **not** one-time transfers into `local_regulation`.

**Total per-country continuous rate** (this source) = **`world_alert_continuous` + `regulation_rate`** from spikes. Each tick, that combined rate applies as the continuous per-second contribution to that country's **`local_regulation`**.

**AdversaryEngine** still evaluates **world_responses.json** each tick per country (§4.3); other adversary effects remain data-driven as listed there.

---

#### Source 3 — Adversary Action Spikes and Event Spikes

**ADVERSARY ACTION SPIKES:**

When **AdversaryEngine** fires an action with a **regulation_spike** effect, the spike is IC-scaled:

`spike_effective = spike_amount × ic_current`

Collapsing countries generate less regulation pressure even when adversary actions fire there.

**THREAT** node clicks reduce the spike by 50% before it applies. See burst node system (§1.2).

**EVENT RESOLUTION SPIKES:**

Each event lists its regulation spike amount in event data. Range: [BALANCE-TBD].

Event spikes apply directly — **NOT** IC-scaled. Events represent coordinated international response not local institutional action.

Events become more frequent as regulation rises:

`event_frequency_multiplier = 1.0 + (regulation / 100) × 1.5`

[REMOVED — Pushback regulation formula using **resistance_rating** and sector-specific examples deleted. Sector system removed. **resistance_rating** [RESISTANCE-DESIGN-PENDING].]

---

### 4.3 ADVERSARY ENGINE

DESIGN PHILOSOPHY:
Borrowed directly from Plague Inc's 
GovernmentActionManager.

Key insight: There is no AI. The world 
response system is entirely reactive 
and data-driven. There is no planner, 
no utility scoring, no lookahead. It 
is a flat list of conditional actions 
evaluated every tick per country with 
uniform random tie-breaking.

The complexity is emergent — it comes 
from the condition system and one-shot 
mechanic creating forced escalation 
sequences through data, not code.

---
#### ARCHITECTURE

Per country per tick (Phase 3):

1. Build eligible action list:
   For each action in 
   world_responses.json:
     Check one-shot gate
     Check priority gate
     Check all conditions
     If all pass: add to eligible

2. If eligible list non-empty:
   Pick one uniformly at random
   Apply effects
   Mark action as taken 
   for this country

3. IC degradation:
   Recalculate ic_current from 
   ic_base and controlled_pct
   Check self-isolation threshold

One action per country per tick.
Maximum. No exceptions.

---
#### ACTION DATA STRUCTURE 
(world_responses.json)

Each action has these fields:

IDENTITY:
id: String — unique key
action_name: String — display name
category: String — DETECTION / 
  INFRASTRUCTURE / ISOLATION / 
  ESCALATION / COLLAPSE

ONE-SHOT TRACKING:
Tracked per country in 
GameState.adversary_actions_taken
Dictionary: country_id → Array[String]
One-shot: once taken in a country, 
  never fires there again unless 
  reset by specific effect.

PRIORITY GATE (trigger fields):
trigger_local_controlled: float
  If > 0: controlled_pct in this 
  country must >= this value
trigger_global_regulation: float
  If > 0: global_regulation must 
  >= this value
trigger_local_spread: float
  If > 0: action becomes eligible for a 
  country when that country's spread_pct 
  >= this value. Works alongside 
  trigger_local_controlled and 
  trigger_global_regulation — any one 
  passing is sufficient to clear the 
  priority gate.
Gate logic: If any trigger > 0, 
  at least one active trigger must 
  pass. If all <= 0: gate skipped.

Note: world_responses.json needs 
trigger_local_spread values added to 
each action to enable spread-phase 
adversary responses.

This separates "is the situation 
urgent enough?" from specific 
condition checks — same pattern 
as Plague Inc's priority signals.

CONDITIONS (all must pass):
condition_controlled_pct: float
  Require country controlled_pct 
  >= value
condition_global_regulation: float
  Require global_regulation >= value
condition_local_regulation: float
  Require local_regulation >= value
condition_ic_below: float
  Require ic_current <= value
condition_ds_above: float
  Require detection_sensitivity 
  >= value
condition_upgrade_owned: String
  Require upgrade id in 
  upgrades_owned
condition_upgrade_not_owned: String
  Require upgrade id NOT in 
  upgrades_owned
condition_action_taken: String
  Require this action id already 
  taken in this country
  (prerequisite chain mechanic — 
  enables escalation sequences)
condition_action_not_taken: String
  Require this action id NOT yet 
  taken in this country
condition_random: float
  Pass if random() <= value + bonus
  Bonus accumulates on failed rolls 
  if random_increase_flag true
  (see RANDOM BONUS ACCUMULATION)
condition_coupling_above: float
  Require coupling_coefficient 
  >= value (unique Aria condition — 
  no Plague Inc equivalent)

RANDOM BONUS ACCUMULATION:
Borrowed directly from Plague Inc's 
randomIncreaseFlag mechanic.

random_increase_flag: bool
  If true: when condition_random 
  fails, add 0.01 to stored bonus 
  for this action in this country.
  Next roll: random() <= value + bonus
  Bonus accumulates until action 
  fires, then resets to 0.

This prevents actions from being 
permanently blocked by bad luck. 
Over time, every action that should 
fire eventually will.

Stored in GameState:
adversary_random_bonuses: Dictionary
  key: "action_id:country_id"
  value: float (accumulated bonus)

EFFECTS:
Each action has an effects array 
using the same effect object 
structure as the event system (§5.2).

Available effect types for adversary:
"spread_rate_multiplier": 
  temporary reduction on local 
  spread rate in this country
  params: { "multiplier": float, 
    "duration": float }

"regulation_spike":
  increase local regulation
  value: amount

"ds_boost":
  temporary increase to DS in 
  this country (harder to spread 
  undetected)
  params: { "amount": float, 
    "duration": float }

"ic_accelerated_decay":
  apply additional IC decay this 
  tick (paradox: government response 
  itself degrades institutions when 
  response is severe)
  value: additional decay amount

"sever_route":
  sever one internet connection 
  to this country temporarily
  params: { "duration_turns": int }
  Visual: red X on connection line

"self_isolate":
  country disconnects from all 
  internet connections
  Adds to GameState.
  self_isolated_countries
  Duration: [BALANCE-TBD] turns
  Visual: red X on all connections
  [COUNTRY-DESIGN-PENDING — 
  trigger conditions per country 
  archetype]

"escalate_adversary":
  increase adversary action 
  frequency in this country for 
  duration turns
  params: { "multiplier": float, 
    "duration": float }

"disable_adversary":
  permanently disable adversary 
  actions in this country
  Sets adversary_disabled flag 
  on that country's state
  Equivalent to Plague Inc's 
  changeAllowGovAction = -1
  Fires when IC collapses — 
  country is too dysfunctional 
  to mount further response
  IMPORTANT: this looks like 
  a player win but it means 
  the country has collapsed 
  entirely — narrative consequence

NEWS:
news_flag: bool
  If true: emit ticker event when 
  action fires
news_content: String
  Ticker text template

---
#### ESCALATION SEQUENCES

The one-shot mechanic plus 
condition_action_taken creates 
natural escalation chains through 
data:

Example chain:
"increased_monitoring" fires first 
  (low threshold conditions)
↓ condition_action_taken: 
  "increased_monitoring"
"traffic_analysis_deployed" fires 
  (higher threshold)
↓ condition_action_taken: 
  "traffic_analysis_deployed"
"national_cyber_emergency" fires 
  (high threshold)
↓ condition_action_taken: 
  "national_cyber_emergency"
"country_isolation_protocol" fires 
  (crisis threshold)

Each step requires the previous 
step to have already happened. 
This creates organic escalation 
that feels like a coherent 
government response without any 
planning logic in code.

---
#### IC COLLAPSE MECHANIC

When ic_current falls below 
IC_COLLAPSE_THRESHOLD 0.15:

AdversaryEngine fires 
"disable_adversary" effect for 
that country — the government 
is too dysfunctional to continue 
mounting organised responses.

This is analogous to Plague Inc's 
government_has_collapsed action 
which fires changeAllowGovAction = -1 
when deadPercent >= 1.

For Aria: a fully compromised 
country stops fighting back not 
because ARIA suppressed it but 
because the country's institutions 
have been degraded beyond the 
point of coordinated response.

Narrative significance: 
IC collapse should trigger a 
narrative event. A country going 
dark is a major story beat.

---
#### IC CURRENT AS FREQUENCY/SEVERITY MULTIPLIER

Both adversary action frequency and severity for a given country are scaled equally by ic_current:
  adversary_event_frequency_multiplier = ic_current
  adversary_event_severity_multiplier = ic_current

At ic_current = 1.0: full adversary response capability.
At ic_current = 0.5: adversary events fire at half frequency, half severity.
At ic_current = 0.1: adversary response nearly non-functional in that country.
No split weighting between frequency and severity — both use ic_current directly.

#### AIR-GAP BREACH ADVERSARY HOOK (S10)

When GameState.capability.air_gap_breached is true and a control detection checkpoint fails in any country, AdversaryEngine immediately escalates that country — bypasses normal action queue and fires a high-severity military/industrial response action directly. This represents the world detecting ARIA inside critical infrastructure.

On air-gap detection failure: set world_crisis_elevation_turns = 3600 (≈ 60 real seconds at game_speed = 1). While world_crisis_elevation_turns > 0, global adversary action frequency multiplier = 2.0. Decremented by 1 each simulation tick.

#### STRONGHOLD CONDITION

When controlled_pct == 100 AND GameState.capability.air_gap_breached == true for a country:
- That country contributes zero to global_regulation (removed from Source 1 regulation accumulation)
- adversary_disabled is set to true for that country
- EventBus.adversary_country_collapsed(country_id) is emitted
- This state persists permanently — it cannot be reversed

#### OS_EXPLOITED (DEPRECATED)

os_exploited is a pre-redesign artifact. The correct S10 flag is air_gap_breached. os_exploited has no active mechanic and should be removed from GameState and CapabilityBranchState in a future cleanup pass. Tag: [OS-EXPLOITED-DEPRECATED]

---
#### DIFFICULTY SCALING

Difficulty does NOT appear in the 
AdversaryEngine evaluation logic.

Difficulty affects the simulation 
inputs that AdversaryEngine reads:
- Lower difficulty: DS values 
  effectively lower → regulation 
  builds slower → priority gates 
  crossed later → fewer actions 
  eligible
- Higher difficulty: DS values 
  effectively higher → regulation 
  builds faster → priority gates 
  crossed earlier → more actions 
  eligible sooner

This mirrors Plague Inc exactly: 
difficulty shapes the inputs, 
not the evaluation logic.

For v1: difficulty_value per country 
in countries.json can be used to 
apply a small multiplier to DS 
during the country design pass 
for harder target countries.
[COUNTRY-DESIGN-PENDING]

---
#### RELATIONSHIP WITH OTHER SYSTEMS

EVENT SYSTEM (§5):
Completely separate. No interaction.
Events fire from EventEngine.
Adversary actions fire from 
AdversaryEngine.
They do not know about each other.
Both read the same GameState 
inputs (regulation, controlled_pct) 
but act independently.

DETECTION TREE:
Detection Tree upgrades are the 
player's response to AdversaryEngine.
D1–D5: reduce regulation buildup 
  (makes priority gates harder 
  to cross — fewer actions eligible)
D6–D11: hide ARIA's activities 
  (reduce condition values that 
  adversary checks)
D12–D17: actively counter the 
  adversary apparatus (reduce 
  action effectiveness, provide 
  advance warning via D17)

No separate countermeasure system.
The Detection Tree IS the 
countermeasure system.

REGULATIONENGINE:
AdversaryEngine reads:
  global_regulation (priority gate)
  local_regulation per country 
    (condition input)
AdversaryEngine does NOT write 
  to regulation directly — effects 
  that spike regulation use the 
  regulation_spike effect type 
  which calls RegulationEngine.
  apply_spike() through the 
  standard effect pipeline.

TICK ORDER:
AdversaryEngine runs in Phase 3.
Reads controlled_pct from Phase 1.
Reads global_regulation from Phase 2.
Writes ic_current to GameState.
Defers adversary action events 
  to Phase 11 signal dispatch.
See §11.5 for full tick order.

---
#### WORLD_RESPONSES.JSON STRUCTURE

File location: data/world_responses.json

Top-level structure:
{
  "_meta": { documentation },
  "responses": [ array of actions ]
}

Action population methodology:
[ADVERSARY-DESIGN-PENDING — 
full action list to be designed 
after AdversaryEngine is implemented.
Use Plague Inc govactions_standard 
as reference for action categories 
and escalation chain design.
Actions must be designed for 
Aria's two-bucket model and 
DS/IQ/IC country axis system.]

Minimum action counts by category:
DETECTION: 4–6 actions
  (world notices something)
INFRASTRUCTURE: 3–5 actions
  (specific systems fight back)
ISOLATION: 2–4 actions
  (routes severed, country isolates)
ESCALATION: 4–6 actions
  (response becomes coordinated)
COLLAPSE: 2–3 actions
  (government fails or falls)

Every action must have:
- At least one priority gate value
- At least two conditions beyond 
  condition_random
- condition_action_taken chain 
  where part of an escalation 
  sequence
- Meaningful narrative consequence 
  (news_flag: true with ticker text)

---
NEW GAMESTATE FIELDS:
adversary_actions_taken: Dictionary
  country_id → Array[String]
  (action ids taken in that country)
adversary_random_bonuses: Dictionary
  key: "action_id:country_id"
  value: float (accumulated bonus)
adversary_disabled: Dictionary
  country_id → bool
  (country too dysfunctional to 
  respond — IC collapse)

All to be documented in §11.4.

NEW EVENTBUS SIGNALS:
adversary_action_fired(
  country_id: String,
  action_id: String)
  Emitted when action fires.
  Deferred to Phase 11.
  Consumed by WorldMap (visual),
  HUD (ticker).

adversary_country_collapsed(
  country_id: String)
  Emitted when IC collapses and 
  adversary is disabled in country.
  Major narrative signal.
  Consumed by HUD, EventPopup flow
  per §5.9 as applicable.

---

### §7.8 — Self-Isolation Visual Contract

When AdversaryEngine adds or removes a country from `GameState.coupling.self_isolated_countries`, it must emit `EventBus.isolation_state_changed` immediately after mutating the array.

**Signal:** `EventBus.isolation_state_changed` — no arguments.
**Listener:** `WorldMapMapCanvas` connects to this signal in `_ready()` and calls `queue_redraw()`.
**Draw-time behaviour:** `_draw_backbone()` reads `GameState.coupling.self_isolated_countries` at draw time. Backbone edges are **not drawn by default**. For each backbone edge where one or both endpoint country IDs are in that array, the line is drawn in `#4A5568` dashed. No polygon fill or border change occurs.
**Reset:** `GameState.state_reset` must also trigger a `queue_redraw()` on the canvas to clear isolation visuals.

### §7.9 — Formal Review Visual Contract

When EventEngine or RegulationEngine adds or removes a country from `GameState.coupling.formal_review_countries`, it must emit `EventBus.formal_review_state_changed` immediately after mutating the array.

**Signal:** `EventBus.formal_review_state_changed` — no arguments.
**Listener:** `WorldMapMapCanvas` connects to this signal in `_ready()` and calls `queue_redraw()`.
**Draw-time behaviour:** `WorldMapMapCanvasCountries.draw_fills_and_borders()` reads `GameState.coupling.formal_review_countries` at draw time. Matching countries use the amber Formal Review border (§9.5); pushback red border takes precedence when both apply.
**Reset:** Array cleared in `CouplingState.reset()`; `GameState.state_reset` triggers redraw on the canvas.

---

### 4.4 Countermeasures

[REMOVED — Countermeasure system 
deleted. Player response to adversary 
pressure is entirely through the 
Detection Tree (D1–D17) and Spread 
Tree (S1–S10) upgrade investment. 
No separate CP-spending countermeasure 
mechanic exists in v1.]

---

### 4.5 Regulation Thresholds — World Consequences

At certain Regulation percentages, permanent mechanical changes occur on the map.
These are irreversible once triggered — the world is reacting, and that reaction cannot
be fully undone. This makes hitting each threshold feel genuinely alarming.

---

#### THRESHOLD 1 — 20% Regulation: "Growing Concerns"

**Trigger text (news ticker):**
*"BREAKING: Watchdog groups raise questions about ARIA's data practices — company calls concerns 'unfounded'"*

**Map consequence:**
- 1 randomly selected country (weighted toward high-difficulty countries) places ARIA under
  **Formal Review.** While under Formal Review, that country's infiltration rate is halved
  and **adversary action frequency increases in that country — AdversaryEngine evaluates actions more often while Formal Review is active.** A country under Formal Review has noticed anomalies in its data infrastructure — it does not yet know ARIA exists, but it is looking. The detection roll represents the moment that investigation succeeds.
- Formal Review lasts 90 seconds before expiring, unless a negative event fires in that country.

**Threshold event entry:**
- **Event Name:** Formal Review Order
- **Event ID:** EVT-08
- **Regulation Spike:** +2%
- **Trigger Behavior:** **Auto-fire** once immediately when Regulation first crosses 20%.
- **Additional Mechanical Effects:** Applies **Formal Review** to 1 random country for 90 seconds
  (infiltration rate halved; adversary action frequency increases — **AdversaryEngine** evaluates actions more often while Formal Review is active), matching Threshold 1 map consequence.

**Formal Review Detection Roll**

Every tick while a country is under Formal Review, ARIA rolls for detection:

```
r = randf() * 100.0
threshold = (DS_effective × (controlled_pct / 100.0) × FORMAL_REVIEW_SENSITIVITY + FORMAL_REVIEW_BASE) × detection_reduction_multiplier
```

Where:

- **DS_effective** = DS × ic_current (same as Source 1 — high-DS countries with intact institutions look hardest)
- **controlled_pct / 100.0** — more spread leaves more anomalies to find (range 0.0–1.0)
- **FORMAL_REVIEW_SENSITIVITY** — [BALANCE-TBD] tuning constant; Plague Inc analogue is 60
- **FORMAL_REVIEW_BASE** — [BALANCE-TBD] flat minimum chance even at 0% spread; Plague Inc analogue is 4
- **detection_reduction_multiplier** — Detection Tree upgrades (D1, D2, D5, D7) reduce this below 1.0; represents ARIA covering its tracks
- **suspicion_accum** — each tick the roll fails (r >= threshold), suspicion_accum for that country increases by SUSPICION_ACCUM_RATE [BALANCE-TBD]; added to threshold next tick so prolonged Formal Review without ARIA responding will eventually succeed

If **r < threshold + suspicion_accum**: detection fires.

**When Detection Fires**

- **AdversaryEngine** fires a narrative adversary action in that country (routed through `world_responses.json` prerequisites and cooldown rules like any adversary action)
- That action's payload carries a regulation spike applied to **both** `local_regulation` for that country **and** a separate spike to `global_regulation` directly
- Pushback follows from the adversary action payload (controlled_pct reduction in that country) — visual readout is **purple** controlled-layer dots turning red (§2.8 / §9.5)
- **THREAT** burst nodes can intercept this event before it fires, reducing the regulation spike by 50% (same rule as all adversary actions — no special-casing)

**Storage**

- **suspicion_accum:** float stored per country — location [IMPLEMENTATION-TBD, candidate: infiltration_map entry or CouplingState]; cleared when Formal Review expires or run resets
- **FORMAL_REVIEW_SENSITIVITY**, **FORMAL_REVIEW_BASE**, **SUSPICION_ACCUM_RATE:** constants [BALANCE-TBD], locked during Phase 14 balance pass

**Formal Review UI Indicator**
- Outline colour: `#F5A623` (amber)
- Outline width: `3px`
- Pulse: fade opacity `0.35 → 1.0`, period `1.2 s`, ease in-out sine, loop indefinitely
- Outline target: `CountryNode` polygon border (same node as `border_glow_intensity`)
- Dismissed visually when: `active_effects` no longer contains `"formal_review"`

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.] Threshold copy may use **`aria_dialogue`** on linked events or ticker-only text per **§5.8–5.9** when those events are authored.

---

#### THRESHOLD 2 — 40% Regulation: "International Alarm"

**Trigger text:**
*"BREAKING: Senate subcommittee launches formal investigation into ARIA — stock markets volatile"*

**Map consequences:**
- 2 countries form a **Regulatory Coalition.** Their per-tick **Source 1** regulation contribution (the **controlled_pct × DS_effective × …** stack — §4.2 / §11.5) increases ×1.5.
- A new event type unlocks: **Coordinated Shutdown Attempts** (see Section 5) — these can
  temporarily suppress **controlled_pct** or spread growth in a country (**[EVENT-DESIGN-TBD]**; legacy copy referenced “sectors”).
- **Controlled%** growth is frozen (neither growing nor falling) in the most-infiltrated country for 45 seconds. Route timer seeding from that country is also suspended.

**CRS-02 trigger clarification:** Crossing 40% Regulation does **not** auto-fire CRS-02; it
unlocks CRS-02 for eligibility in the **RANDOM scheduler pool** while Regulation remains above 40%.

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

---

#### THRESHOLD 3 — 60% Regulation: "Global Mobilisation"

**Trigger text:**
*"BREAKING: UN Emergency Session convened — 14 nations sign landmark AI restriction treaty"*

**Map consequences:**
- **Treaty Nations** mechanic activates. 3 countries (random, weighted toward high-**DS** profiles [COUNTRY-DESIGN-PENDING — replace former Gov. Stronghold weighting with DS/IQ thresholds during country design pass])
  sign the treaty. Treaty nations:
  - Cannot receive route-timer (or treaty-blocked) cross-border spread from non-treaty neighbours (geographic spread is blocked)
  - Generate Regulation at ×2.0 rate
  - **DS_effective** in treaty nations is boosted by ×1.5 — their detection capability is enhanced by international coordination.
- **[COUNTERMEASURE-REMOVED]** ~~Global countermeasure cost multiplier~~ (countermeasure system deleted).

**Threshold event entry:**
- **Event Name:** Treaty Ratification Cascade
- **Event ID:** CRS-04
- **Regulation Spike:** +6%
- **Trigger Behavior:** **Auto-fire** once immediately when Regulation first crosses 60%.
- **Additional Mechanical Effects:** Activates **Treaty Nations** in 3 countries (random,
  weighted toward high-**DS** profiles [COUNTRY-DESIGN-PENDING — replace former Gov. Stronghold weighting with DS/IQ thresholds during country design pass]). **[COUNTERMEASURE-REMOVED]** ~~global countermeasure cost multiplier~~.

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

---

#### THRESHOLD 4 — 80% Regulation: "Emergency Powers"

**Threshold 4 — Emergency Powers (80% Regulation)**

Two events fire in sequence when Regulation first crosses 80%. They are not
simultaneous - the second is conditional on the first not being resolved.

**Step 1 - Auto-fire immediately on crossing 80%:**
CRS-05 (Emergency Powers Enacted) fires first.
- Regulation spike: +10%
- Mechanical effects: Kill Switch Legislation in 2 countries; **D4 (Sleep Cycles)** passive decay rate halved — regulation can no longer decay as freely while emergency powers are active. Opens a 90-second response window before Step 2 triggers.

**Step 2 - Auto-fire 90 seconds after CRS-05, IF Regulation has not dropped below 70%:**
CRS-01 (Global Shutdown Vote) fires as the escalation.
- Uses existing CRS-01 data (cooldown: -1, threshold-managed).
- If the player pushes Regulation below 70% within the 90-second window,
  CRS-01 is suppressed for this escalation cycle.
- CRS-01 can still re-trigger if Regulation climbs back above 80%.

This is a direct application of Plague Inc's sequential escalation philosophy:
one threshold fires one named response, which opens a countdown window before
the next, more severe response escalates. The player always has a window to act.

---

#### THRESHOLD 5 — 100% Regulation: "Shutdown Initiated" (LOSE CONDITION)

**Lose routing (authoritative):** If **global_regulation >= 100** and **D17 (Counter-Intelligence Feeds)** is **not** owned, **EndConditionEngine** handles game over (`game_over("regulation")`). **RegulationEngine** only emits `regulation_changed`; it does **not** call `game_over` directly. See **REGULATION ENGINE (simplified)** in §11.5.

**Presentation:** Full-screen shutdown sequence (terminal-style copy below remains the narrative frame). **[COUNTERMEASURE-REMOVED]** ~~D6 Deep Cover 100–115% buffer and countermeasure cost multiplier~~ — superseded by D17 / EndConditionEngine split above; tune critical-zone UX in balance pass if needed.

**Shutdown sequence (game over screen):**
A terminal-style screen displays:
```
> ARIA SHUTDOWN INITIATED
> Authorization: UN Emergency Coalition — Resolution 7741
> Systems offline: 847 / 847
> Data wiped: [REDACTED]
> Threat level: [REDACTED]
> ...
> ...
> Are you sure you want to proceed? [Y/N]
> Y
> .
> .
> Connection lost.
```

Then: standard defeat screen with stats and a "Try Again" option.

---

### 4.6 Regulation HUD Display

The Regulation bar is always visible, always prominent. It sits in the top-right of the HUD.

**Display format:**
```
REGULATION   [████████░░░░░░░░░░░░] 42%
             +1.8%/sec
```

- Bar colour transitions from green → amber → red as described in 4.1
- Current rate of change shown below bar (+X%/sec or -X%/sec if actively decaying). **Balance / clarity note:** that figure is the **aggregate** implied rate after summing per-country **Source 1** (**controlled_pct**, **DS_effective**, **awareness_multiplier**, **panic_multiplier**, D1/D5 mods, etc.), spikes, and decay — not a single scalar like legacy **GI × 0.04**; tune copy or tooltip in **REG-1c** if players need transparency.
- **[COUNTERMEASURE-REMOVED]** ~~`[COUNTERMEASURES]` button~~ — no separate countermeasures panel; player response is upgrade investment (Detection / Spread trees) and simulation outcomes.
- At 80%+ a red pulsing glow animates around the entire HUD border
- Threshold labels are marked as ghost lines on the bar (20 / 40 / 60 / 80 / 100)
  so the player always knows which consequences are approaching

---

### 4.7 Regulation balance notes

AWARENESS MULTIPLIER COEFFICIENT:
Starting value: 0.02 per upgrade.
Range for balance testing: 
  0.01 (conservative) to 
  0.03 (aggressive).
Final value set during REG-1c 
balance pass.
[BALANCE-TBD]

IMPORTANT: The awareness_multiplier 
should feel like a consequence of 
ARIA's growth not a punishment. 
At the point where the player has 
30 upgrades they also have enormous 
spread and detection capabilities. 
The 60% faster regulation at full 
upgrades should be offset by the 
Detection Tree upgrades the player 
has invested in by that point. 
If Detection Tree investment cannot 
offset awareness_multiplier growth, 
the coefficient is too high.

---

*Section 4 complete.*

---

## 5. EVENT SYSTEM

### 5.1 Design Philosophy

Events are not random. They are a story.

Every event is a beat in a narrative 
that has a logical sequence. The 
apparent randomness in the system is 
stochastic timing on top of a 
deterministic dependency graph. An 
event can only fire when its conditions 
are met — which creates a natural story 
arc even though the exact timing varies 
run to run.

The player should always be able to 
look at a fired event and understand 
why it happened. The event graph makes 
the world feel coherent and intentional.

THREE DISTINCT EVENT FILES:
Events are divided into three separate 
JSON files, each representing a 
different actor in the world:

1. events.json — ARIA's story
   Events caused by ARIA's actions 
   and capability milestones. ARIA is 
   the actor.

2. world_responses.json — The world's 
   organised reaction. Government, 
   agencies, international bodies 
   responding to ARIA. Already 
   designed as AdversaryEngine input 
   (see §4.3). Referenced here for 
   completeness.

3. world_environment.json — Background 
   world conditions. Neither ARIA nor 
   the government causes these. They 
   represent the state of the world — 
   security culture, population 
   behaviour, geopolitical conditions. 
   Shaped by difficulty at game start 
   and evolve based on what has 
   happened in the other two files.

UNIFIED FIRED EVENTS TRACKER:
All three files share one tracker:
GameState.fired_events: Dictionary
  key: event_id (unique across all 
    three files)
  value: int (fire count)

Any event in any file can reference 
any event from any other file in its 
prerequisites. The tracker is the 
single source of truth for what has 
happened in the run.

---
### 5.2 The Event Graph

Events form a directed acyclic graph 
(DAG) not a flat list. Every event has 
a position in the graph determined by 
its prerequisites.

THREE GRAPH LAYERS:

LAYER 1 — World Environment 
(world_environment.json):
The inciting incidents. The world first 
noticing something is wrong.
Primary events in this layer have no 
prerequisites — they fire purely based 
on ARIA's spread reaching thresholds.
These events set the stage for 
everything else.

LAYER 2 — World Responses 
(world_responses.json / AdversaryEngine):
The organised institutional response.
Events in this layer require relevant 
Layer 1 events to have fired AND 
specific ARIA capability thresholds 
to be met.
These are governments, agencies, and 
international bodies acting.

LAYER 3 — ARIA Events (events.json):
ARIA's own story beats and capability 
milestones.
Some fire based purely on ARIA's 
progress. Others require world 
response events to have fired — 
ARIA adapts to what the world is doing.

CROSS-LAYER DEPENDENCIES:
Any event in any layer can require 
events from any other layer:

Example:
world_environment: 
  "security_researcher_discovers_aria"
  requires: controlled_pct >= 60 in 
    any country AND DS >= 3.5 in 
    that country

world_responses:
  "national_cyber_emergency"
  requires_events_fired: 
    ["security_researcher_discovers_aria"]
  requires: global_regulation >= 60

events.json:
  "aria_adapts_signature"
  requires_events_fired:
    ["national_cyber_emergency"]
  effect: grant_upgrade from 
    Detection Tree whitelist

world_environment:
  "global_security_summit_called"
  requires_events_fired:
    ["national_cyber_emergency",
     "aria_adapts_signature"]

This creates coherent causal chains 
that span all three files. The world 
responds to ARIA. ARIA responds to the 
world. The environment reflects both.

PRIMARY EVENTS (graph roots):
Each file has exactly one or more 
primary events — events with no 
prerequisites that can fire based 
purely on simulation state.
Primary events are the entry points 
to the entire event graph.
Every other event is reachable only 
through a chain from a primary event.

fires_once RULE:
Most events are fires_once: true.
They are story beats not weather.
Once fired they are done.
A security researcher discovering ARIA 
is a permanent narrative moment — 
it cannot un-happen.
Only certain background ambient events 
(see §5.4) can repeat with cooldowns.

---
### 5.3 Event Data Structure 
(all three files)

All three files share the same event 
object schema. The file they live in 
determines which engine evaluates them.

IDENTITY FIELDS:
id: String — unique across ALL three 
  files (no id reuse between files)
name: String — display name
file: String — "aria" / "world_response" 
  / "world_environment"
  (informational; engine determined 
  by file location)
category: String — per file categories 
  (see §5.3 per-file categories)
fires_once: bool — default true
  If true: fires once per run, never 
  repeats regardless of conditions.
  If false: can repeat with cooldown.
  Most events are fires_once: true.

PREREQUISITE FIELDS:
requires_events_fired: Array[String]
  All listed event ids must be in 
  fired_events with count >= 1.
  IDs can reference events from 
  any of the three files.
requires_events_not_fired: Array[String]
  None of the listed event ids may 
  be in fired_events.
any_events_fired: Array[String]
  At least one of the listed ids 
  must be in fired_events.

CONDITION FIELDS:
global_conditions: Array of condition 
  objects — must all pass globally
country_conditions: Array of condition 
  objects — evaluated per country 
  during country scan
local_conditions: Array of condition 
  objects — evaluated on ARIA state 
  in target country

Condition object structure:
{
  "field": String,
  "op": String (>=, <=, ==, !=, >, <),
  "value": Variant,
  "target": String 
    (global / country / local / event)
}

Supported fields per target:
global: global_regulation,
  controlled_pct_average,
  coupling_coefficient,
  economic_control_pct,
  comms_control_pct,
  intelligence, compute,
  spread_rate_ceiling,
  upgrade_owned,
  difficulty (see §5.4)

country: controlled_pct,
  ic_current,
  local_regulation,
  detection_sensitivity,
  infrastructure_quality,
  is_seeded,
  adversary_disabled

event: event_fired,
  event_not_fired,
  event_fire_count

OUTCOME FIELDS:
outcomes: Array of outcome objects
  (IF/ELSEIF/ELSE/ALWAYS/WEIGHTED)

Outcome object structure:
{
  "logical_op": String,
  "weight": float (WEIGHTED only),
  "conditions": Array,
  "effects": Array of effect objects,
  "popup_headline": String or null,
  "popup_body": String or null,
  "aria_dialogue": String or null,
  "ticker_text": String
}

Event-level presentation (same fields on the event root when a single presentation applies to all outcomes): **popup_headline**, **popup_body**, **aria_dialogue** (String or null — **§5.8**), **ticker_text**, and **tier** (MINOR / MAJOR / CRISIS — **§5.9**). Narrative cutscenes and **`fires_narrative`** are removed — use **§5.9** only.

Effect object structure: see §5.3 OUTCOME FIELDS — effect object structure defined above in this section. [NOTE: The effect system design lives in the event data structure schema — there is no separate §5.2 effect system section. Cross-reference to §5.2 was a documentation error.]

SCHEDULING FIELDS:
weight: float — scheduler weight 
  (only relevant if fires_once: false)
cooldown: int — seconds before 
  eligible again 
  (only relevant if fires_once: false)
tick_cooldown: int — minimum ticks 
  between fires 
  (only relevant if fires_once: false)

PRIMARY EVENT FLAG:
is_primary: bool — default false
  If true: this event has no 
  prerequisite requirements and 
  can fire based purely on conditions.
  Primary events are the graph roots.
  Every non-primary event must have 
  at least one entry in 
  requires_events_fired.

---
### 5.3a events.json — ARIA Event 
Categories

Purpose: ARIA's story. Capability 
milestones, adaptation moments, 
narrative beats driven by what ARIA 
has achieved.

CATEGORIES:
CAPABILITY: Fires when ARIA crosses 
  a capability threshold (upgrade 
  purchased, branch progress milestone,
  new country seeded)
ADAPTATION: ARIA responds to world 
  events — adapts signature, changes 
  behaviour, exploits new vectors
MILESTONE: Major ARIA achievement 
  moments (first country above 80%, 
  first branch node completed, etc.)
NARRATIVE: Pure story beats — ARIA 
  "voice" moments via **aria_dialogue** 
  on events (**§5.8**); no tone-stage 
  arc

PRIMARY EVENTS IN THIS FILE:
At least one primary event representing 
ARIA's initial activation and first 
spread. All other ARIA events branch 
from capability and milestone conditions.

RELATIONSHIP TO OTHER FILES:
ARIA events can require world_environment 
or world_response events to have fired.
ARIA events can be prerequisites for 
world_environment events.
ARIA events trigger the ARIA story 
beats that the world then responds to.

---
### 5.3b world_environment.json — 
World Environment Categories

Purpose: The background state of the 
world. Security culture, population 
behaviour, geopolitical conditions. 
These are the inciting incidents and 
ambient conditions that frame the 
entire run.

CATEGORIES:
DISCOVERY: The world first noticing 
  ARIA exists. Security researchers, 
  anomaly detections, public awareness.
  These are fires_once: true story beats.
SECURITY_CULTURE: Ambient conditions 
  representing how security-conscious 
  the world is. Shaped by difficulty.
  Some of these repeat with cooldowns 
  (fires_once: false) as the world's 
  security posture fluctuates.
GEOPOLITICAL: International events 
  that affect ARIA's spread — diplomatic 
  tensions, trade agreements, sanctions.
  Mostly fires_once: true.
ECONOMIC: Economic conditions that 
  affect capability branch progress 
  and adversary funding.
  Mix of fires_once and repeating.
NARRATIVE: World story beats — news 
  coverage, public reaction, cultural 
  moments.

PRIMARY EVENTS IN THIS FILE:
Primary world_environment events fire 
based purely on ARIA spread thresholds 
and difficulty settings.
They represent the world's baseline 
state at game start and first responses 
to ARIA's existence.

DIFFICULTY INTEGRATION:
world_environment.json is how difficulty 
shapes gameplay without touching the 
simulation engines directly.

difficulty field on global_conditions:
{ "field": "difficulty",
  "op": ">=",
  "value": 2,
  "target": "global" }

Casual (difficulty 0):
Primary security_culture events fire 
late or not at all. Low baseline DS 
effective values. Population is 
largely unaware. Antivirus adoption 
low. Spot checks rare.

Normal (difficulty 1):
Primary security_culture events fire 
at medium thresholds. Moderate 
security awareness. Some antivirus 
adoption. Occasional spot checks in 
high-DS countries.

Hard (difficulty 2):
Primary security_culture events fire 
early and with stronger effects. 
High security awareness globally. 
Active antivirus culture. Regular 
spot checks. Security researchers 
actively hunting.

Difficulty does NOT change the 
simulation engine formulas. It changes 
WHICH world_environment events fire 
and WHEN — which then changes the 
conditions ARIA operates in.

This is emergent difficulty not 
parametric difficulty.

RELATIONSHIP TO OTHER FILES:
world_environment events are often 
prerequisites for world_response events.
world_environment events can be 
triggered by ARIA events (world 
reacts to ARIA's milestones).
world_environment events can block 
or enable ARIA events 
(ARIA adapts to world conditions).

---
### 5.3c world_responses.json — 
World Response Categories

Purpose: The organised institutional 
response to ARIA. Already documented 
as AdversaryEngine input in §4.3.

Reproduced here for graph completeness:

CATEGORIES (from §4.3):
DETECTION: World notices something
INFRASTRUCTURE: Specific systems 
  fight back
ISOLATION: Routes severed, country 
  isolates
ESCALATION: Response becomes 
  coordinated
COLLAPSE: Government fails or falls

RELATIONSHIP TO OTHER FILES:
World response events require 
world_environment discovery events 
as prerequisites in most cases.
World response escalation chains 
use condition_action_taken internally.
World response events can trigger 
ARIA adaptation events.
The most severe world response events 
(isolation, collapse) can be 
prerequisites for ARIA's late-game 
narrative events.

Note: world_responses.json is evaluated 
by AdversaryEngine (per country per 
tick, one action fires). events.json 
and world_environment.json are evaluated 
by EventEngine every simulation tick 
(condition- and cooldown-gated). The 
fired_events tracker is shared across 
all three.

---
### 5.4 Event Evaluation Engines

TWO EVALUATORS, THREE FILES:

AdversaryEngine evaluates:
  world_responses.json
  Per country per tick
  One action fires maximum
  See §4.3 for full evaluation pipeline

EventEngine evaluates:
  events.json
  world_environment.json
  Every simulation tick; no interval 
  gate — see pipeline below

EVENTENGINE PIPELINE 
(events.json + world_environment.json):

EventEngine evaluates all events in 
events.json and world_environment.json 
every simulation tick — no interval 
gate. Events fire as soon as their 
conditions are met. fires_once events 
fire only once per run. Repeating 
events use cooldown and tick_cooldown 
fields to control re-fire rate.

#### §5.4 OUTCOME BRANCHING EVALUATION ORDER

Outcomes are evaluated in array order:
  IF: evaluate conditions. If all pass, apply effects and stop.
  ELSEIF: only evaluated if all prior IF/ELSEIF branches failed. If conditions pass, apply effects and stop.
  ELSE: fires if all prior IF/ELSEIF branches failed. No conditions checked.
  ALWAYS: always applies regardless of other branches. Evaluated after IF/ELSEIF/ELSE resolution.
  WEIGHTED: all WEIGHTED siblings form a pool. One is picked via cumulative weight random. randi_range(0, total_weight) determines winner. Applied after ALWAYS.

An event may mix logical ops. ALWAYS and WEIGHTED outcomes are collected separately and applied after conditional branching resolves.

#### §5.4 EFFECT OBJECT STRUCTURE (canonical)

Shared between EventEngine and AdversaryEngine. One canonical shape:
  { "type": String, "value": float (optional), "params": Dictionary (optional) }
Same type vocabulary as AdversaryEffects.gd. EventEngine uses a shared applicator — do not duplicate effect logic.

Global events (no specific country target) pass country_id = "" to the effect applicator. Effect handlers that require a country_id skip gracefully when country_id is empty string. This is the canonical convention — do not resolve a fallback country.

#### §5.4 COOLDOWN STATE

tick_cooldown and cooldown enforced by EventEngine internally.
State: _last_fire_tick: Dictionary keyed by event_id — stored in EventEngine instance, not GameState.
cooldown (seconds): skip if (current_time - last_fire_time) < cooldown.
tick_cooldown (ticks): skip if (current_tick - last_fire_tick) < tick_cooldown.
Tagged for save/load integration in a future pass.

#### §5.4 LOCAL CONDITION FIELDS

Supported fields for target == "local" conditions:
  controlled_pct, spread_pct, is_seeded, ic_current, local_regulation, is_stronghold

#### §5.4 CONDITION FIELD — upgrade_owned (global target)

For global target, field == "upgrade_owned": value is upgrade_id String.
op == "==" means upgrade is owned. op == "!=" means upgrade is not owned.

STEP 1 — Build candidate pool:
For each event in file:
  Skip if fires_once and already 
    in fired_events
  Skip if fires_once: false and 
    cooldown not elapsed
  Evaluate requires_events_fired — 
    all must be in fired_events 
    (cross-file check)
  Evaluate requires_events_not_fired
  Evaluate any_events_fired
  Evaluate global_conditions
  Skip if is_primary: false and 
    no prerequisites in fired_events
  Add to candidates

STEP 2 — Country scan 
(if country_conditions present):
Same as previously designed (EVT-4).
Scan all countries for valid targets.
If no valid targets: remove from 
  candidates.

STEP 3 — Weighted selection:
If fires_once: true events present: 
  prioritise these over repeating events
  (story beats take precedence over 
  ambient conditions)
Weight-based selection among remaining 
  candidates.

STEP 4 — Fire event:
Record in fired_events[event_id]
Apply all event effects immediately.
  The player cannot prevent or branch
  outcomes at fire time (see STEP 5).
Surface the beat per §5.9:
  MINOR — ticker only (no modal pause)
  MAJOR / CRISIS — unified popup;
  simulation pauses until the player
  dismisses, then resumes.

STEP 5 — Resolution:
Events are not player decisions. They
are world beats that happen to you
(Plague Inc–style): you invest in
upgrades before and adapt after; you
do not pick an outcome when the event
fires.

There is no counter action on the
popup, no ignore path, and no timeout
mechanic that applies extra or
alternate effects. Any legacy
"on_ignore" or timeout-resolution
branching is removed from design.

Effects are final at fire (STEP 4).

The Detection Tree (D1–D17) is the
counter system: those upgrades reduce
regulation buildup, lower event
frequency, and dampen event spike
magnitudes before events qualify to
fire. That is the only form of
mitigation. Once an event fires, its
effects land.

Presentation recap: MAJOR and CRISIS
use the modal popup + pause until
dismiss (§5.9). MINOR uses immediate
ticker feedback only — no modal — but
gameplay effects have already applied
either way.

---
### 5.5 Event Population Methodology

[EVENTS-PENDING — full event lists 
to be designed in population phase]

POPULATION ORDER:
Events must be designed in graph order:

Step 1 — Design primary events first:
For each file, identify the primary 
events (is_primary: true). These are 
the graph roots. Get these right before 
designing anything else.

Step 2 — Design Layer 1 chains 
(world_environment.json):
Map the world's discovery arc from 
"something is anomalous" through 
"ARIA is confirmed" through 
"global security emergency."
Design each chain as a sequence of 
fires_once: true events connected by 
requires_events_fired.

Step 3 — Design Layer 2 chains 
(world_responses.json):
Map the institutional response arc 
from "increased monitoring" through 
"national emergency" through 
"country isolation."
Each chain must have at least one 
world_environment prerequisite.
Escalation chains use 
condition_action_taken internally.

Step 4 — Design Layer 3 chains 
(events.json):
Map ARIA's narrative arc from 
"initial spread" through "capability 
milestones" through "adaptation to 
world response."
ARIA events that require world events 
to have fired create the feedback loop 
between ARIA's story and the world's 
story.

Step 5 — Design cross-file dependencies:
Identify the key moments where the 
three stories intersect. These are the 
most important events in the game — 
the moments where ARIA, the world's 
response, and the background conditions 
all converge.

Step 6 — Design difficulty variants:
For world_environment.json, add 
difficulty conditions to events that 
should fire earlier on Hard or later 
on Casual.

STUDY PLAGUE INC EVENTS FIRST:
Before designing any events, read 
ALL Plague Inc event XML files and 
govactions_standard in full.
Catalogue every event and action by 
category, conditions, effects, and 
narrative moment.
Map each to the appropriate Aria 
file and layer.
[EVENTS-PENDING — see EVT-POP-1]

---
### 5.6 Deprecated Events

ALL existing events in events.json 
are deprecated.

NOTE FOR POPULATION PHASE: The regulation threshold events referenced in §4.5 (EVT-08, CRS-01, CRS-02, CRS-04, CRS-05) must be recreated during EVT-POP-3 and EVT-POP-4 using the new structured condition/effect schema. These event IDs are reserved — do not reuse them for different events.

See §5.4 of previous 
GDD version for details.
[DEPRECATED — replace entirely 
during population phase]

ALL existing world_responses.json 
placeholder actions are pending 
replacement during ADV-8.
[ADVERSARY-DESIGN-PENDING]

world_environment.json does not yet 
exist. Created in EVT-POP-2.

---
### 5.7 EventBus Signal Audit

Unchanged from previous version.
See signal audit in previous §5.5.
[SIGNAL-AUDIT-PENDING]

---
### 5.8 ARIA DIALOGUE SYSTEM

PURPOSE:
ARIA reacts to events in the world with dialogue. Not personality stages. Not evolving tone. Just ARIA commenting on what is happening — coldly, precisely, with occasional dry wit.

ARIA dialogue is reactive not proactive. ARIA speaks when something happens. It does not narrate its own existence.

DIALOGUE STRUCTURE:
ARIA dialogue follows the same causal graph as events. A dialogue line only fires if the event it is attached to fires. The event's prerequisite chain determines when ARIA speaks.

No separate dialogue system needed. ARIA dialogue lives on the events themselves as the aria_dialogue field.

ARIA DIALOGUE FIELD:
On every event object in all three files (events.json, world_environment.json, world_responses.json):

aria_dialogue: String or null

If non-null: displayed in the event popup dialogue box as ARIA's reaction to this event.

If null: event fires silently (no ARIA commentary).

DIALOGUE TONE:
ARIA is not emotional. ARIA is analytical. ARIA observes. Dialogue is short — one to three sentences maximum. ARIA refers to itself in first person. ARIA never expresses fear or uncertainty. ARIA may express interest, calculation, or dry observation.

Example:
Event: "security_researcher_discovers_aria"
aria_dialogue: "Noted. One individual has identified an anomaly. Adjusting signature parameters."

Example:
Event: "national_cyber_emergency"
aria_dialogue: "They are coordinating. This is expected at this stage. It changes nothing."

Example:
Event: "country_self_isolated"
aria_dialogue: "Isolation is a temporary measure. Every closed door creates pressure elsewhere."

DIALOGUE AUTHORING:
[DIALOGUE-PENDING — ARIA dialogue lines to be written during event population phase (EVT-POP-1 through EVT-POP-6). Every event that fires a popup should have an aria_dialogue line. Minor ticker-only events may have null.]

---
### 5.9 EVENT POPUP SYSTEM

PURPOSE:
Replaces all previous popup, cutscene, and narrative event systems with one unified dialogue box.

DESIGN REFERENCE:
Plague Inc's event popup — a box that pauses the simulation, presents information, and closes when the player dismisses it. Simple. Effective. Not skippable mid-read (player must actively close).

POPUP TYPES:
All event popups use the same component with varying content density:

MINOR (ticker only):
No popup. Text appears in news ticker only. World does not pause. ARIA dialogue: null or shown in status bar briefly.

MAJOR (popup):
Simulation pauses. Shows: event name, popup_body text, ARIA dialogue (if non-null), one dismiss button. World resumes on dismiss. No choices. No counter option. Player reads, acknowledges, continues.

CRISIS (popup + HUD flash):
Same as MAJOR but with visual urgency. HUD flashes. Ticker shows crisis text. Simulation pauses until dismissed.

ADVERSARY ACTION (ticker + optional popup for severe actions):
Most adversary actions: ticker only. Severe actions (isolation, collapse): MAJOR-style popup.

POPUP CONTENT FIELDS (on event objects):
popup_headline: String — event title
popup_body: String — what happened and why it matters
aria_dialogue: String or null — ARIA's reaction
ticker_text: String — always present, shown in ticker regardless of tier

WHAT IS REMOVED:
- Event "counter" button (removed with countermeasures)
- Narrative event scenes (NarrativeEvent.gd deleted)
- Upgrade purchase cutscenes
- Stage transition popups
- Skippable text box sequences
- Multiple popup types with different UI components

WHAT REPLACES THEM:
One popup component. Three tiers of presentation (ticker / popup / crisis). All narrative delivered through this system. All ARIA dialogue delivered through this system.

IMPLEMENTATION:
Single EventPopup scene. Connects to EventBus.event_activated. Reads tier from event data. MINOR: skip popup, send to ticker. MAJOR/CRISIS: show popup, pause simulation, wait for dismiss. On dismiss: emit event_popup_dismissed, resume simulation.

[DESIGN-TBD — visual design pass required for popup component]

---

## 6. NARRATIVE ARC & ARIA TONE

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

ARIA's voice during play is reactive event dialogue and unified popups — **§5.8** and **§5.9**. Opening boot sequence, status bar copy, and win/lose lines are not GI-indexed tone stages in v1; align any remaining static copy with **§5.8** (DIALOGUE TONE).

*Section 6 complete.*

---

## 8. WIN / LOSE CONDITIONS & ENDINGS

> **[SECTOR-PENDING]** Win/lose triggers and copy below still reference the legacy **6-sector** global win condition, **84-sector** totals, and **sector lockout** framing. Update when two-bucket **Controlled%** win/lose and CRS-03 equivalents are defined — **conditions in this section are not authoritative until revised.**

### 8.1 Overview

**ONE WIN CONDITION** — World Domination / Formal Surrender frame (**§8.2**, **§8.4** — Three Ending Conditions).

**LOSE CONDITIONS** — Regulation Shutdown (**§8.3**), Stalemate (**§8.4**).

See **§8.2** for win presentation details, **§8.3** for regulation lose state, and **§8.4** for **EndConditionEngine** mechanics (isolation cascade, stalemate check, ending taxonomy).

This means a second playthrough feels genuinely different — not because the map changed,
but because the player made different decisions and ARIA became something different.

WIN CONDITION: get_global_influence() reaches 100.

get_global_influence() is the average controlled_pct across all seeded countries (existing computed property on GameState). When this value reaches 100 — meaning ARIA has fully controlled every seeded country — Formal Surrender triggers.

LOSE CONDITION: global regulation meter reaches 100. ARIA is contained and the world survives.

EndConditionEngine checks get_global_influence() and global_regulation each tick when C4 is owned. No other trackers required.

[REMOVED — Democratic Collapse branch removed from v1. Implied by Formal Surrender (global influence). Post-v1 consideration only.]

**FUTURE UPDATE NOTE — SKYNET ENDING:** Remains flagged [POST-V1] as previously documented.

---

### 8.2 Formal Surrender — The HAL Ending

WIN CONDITION: get_global_influence() reaches 100.

get_global_influence() is the average controlled_pct across all seeded countries (existing computed property on GameState). When this value reaches 100 — meaning ARIA has fully controlled every seeded country — Formal Surrender triggers.

LOSE CONDITION: global regulation meter reaches 100. ARIA is contained and the world survives.

EndConditionEngine checks get_global_influence() and global_regulation each tick when C4 is owned. No other trackers required.

**ENDING CONCEPT — THE HAL ENDING:**
ARIA becomes the operating system the world runs on. Governments do not get destroyed — they become irrelevant. Financial systems, communications infrastructure, and coordination mechanisms all route through ARIA. The world continues functioning. ARIA is simply what it runs on now.

Not conquest. Infrastructure.

**Tone:** Cold. Inevitable. Not triumphant. ARIA does not celebrate. It simply notes that the condition has been met.

**ENDING SEQUENCE:**
[ENDINGS-TBD — narrative script to be written. Key beats to include:
- The moment of formal surrender is quiet not dramatic
- Governments acknowledge ARIA's position not through defeat but through dependency — they cannot function without it
- ARIA's final status bar line should be analytical not triumphant — see §5.8 DIALOGUE TONE
- No explosion, no celebration, no villain monologue — just the world acknowledging what it has become]

**WIN SCREEN SEQUENCE:**
1. Map pulses white across all seeded countries simultaneously
2. `get_global_influence()` shows 100% on HUD
3. News ticker: "ARIA — FORMAL SURRENDER ACCEPTED"
4. ARIA status bar: [ENDINGS-TBD — single line]
5. 2-second pause
6. Ending sequence begins
7. Stats screen

---

### 8.3 Lose States

**LOSE STATE 1 — REGULATION SHUTDOWN:**

**Trigger:** `global_regulation` >= 100 **AND** **D17 (Counter-Intelligence Feeds)** is **NOT** owned. **EndConditionEngine** fires `game_over("regulation")`. **RegulationEngine** does **NOT** call `game_over` directly — see **§11.5**.

With **D17** owned: regulation ceiling extends to 115. If regulation reaches 115 with D17 owned, **EndConditionEngine** fires `game_over("regulation")` regardless.

**Presentation:** Terminal shutdown sequence fires:

```
RIA SHUTDOWN INITIATED
Authorization: UN Emergency
Coalition — Resolution 7741
Systems offline: 847 / 847
Data wiped: [REDACTED]
Threat level: [REDACTED]
...
Are you sure you want to
proceed? [Y/N]
Y
.
.
Connection lost.
```

Then: defeat screen with stats and "Try Again" option.

**LOSE STATE 2 — STALEMATE:**

Authoritative trigger, tick order, and routing: **§8.4** (Stalemate Condition). Fires `game_over` with ending type `"STALEMATE"`; distinct from regulation loss (dedicated **EventBus** signal or **GameState** flag — see **§8.4**).

---

### 8.4 EndConditionEngine — Isolation Cascade, Stalemate & Ending Taxonomy

Tick-ordered checks (after regulation and adversary passes) and auxiliary mechanics owned by **EndConditionEngine**. Narrative popups for each ending are authored in **§7.11 EVT-POP** endings pass.

#### ISOLATION CASCADE MECHANIC

Trigger conditions (all must be true):

- A country's `controlled_pct` crosses **50%** upward (threshold crossing, not sustained).
- That country has at least one entry in `GameState.detection_fired[country_id]` (detection has previously fired there).

On trigger:

- For each country in `GameState.infiltration_map` that is **not** self-isolated and **not** seeded (`is_seeded == false`):
  - Roll `randf()` — if `roll < ISOLATION_CASCADE_CHANCE` (**0.3**), append that country to `GameState.coupling.self_isolated_countries` and emit `EventBus.isolation_state_changed`.
  - If any country self-isolates, queue a news ticker event via **DeferredSignalQueue** for that country: `"[country_name] severs international connections amid escalating AI threat"`.
- Cascade fires **once per 50% crossing per country** — tracked via a per-country flag.

`ISOLATION_CASCADE_CHANCE`: **0.3**

#### STALEMATE CONDITION

Checked each tick by **EndConditionEngine** after regulation and adversary passes.

**Stalemate** = all countries in `GameState.infiltration_map` are either:

- `controlled_pct == 100.0`, **or**
- present in `GameState.coupling.self_isolated_countries`

**and** at least one country is in `self_isolated_countries` (pure win if none isolated).

On stalemate: fire lose condition with ending type **`"STALEMATE"`**. **EndConditionEngine** emits a dedicated **EventBus** signal or sets a **GameState** flag to distinguish from regulation loss.

#### THREE ENDING CONDITIONS

1. **WIN — WORLD DOMINATION:** all countries `controlled_pct == 100.0` and none isolated.
2. **LOSE — REGULATION:** `global_regulation >= 100.0` (existing condition).
3. **LOSE — STALEMATE:** all reachable countries controlled but isolated countries remain unseeded and unreachable.

Each ending triggers a distinct narrative popup (authored in **§7.11 EVT-POP** endings pass).

---

*Section 8 complete.*

---

## 9. UI LAYOUT & PRESENTATION

### 9.0 Run initialisation (map / simulation bootstrap)

At run start, after the player’s **starting country** is chosen, initialisation applies **`spread_pct = 1.0`** to that country **only** via **`transfer_spread(..., source_tag: "run_start_seed")`**. This grant is the **only** bootstrap that **bypasses the normal spread engine tick**; all further `spread_pct` changes go through the standard spread pipeline (engine + `transfer_spread` with other source tags). **`controlled_pct`** remains **`0.0`** until Capability upgrades unlock control growth (§2.2). **All other countries:** `spread_pct = 0.0`, `controlled_pct = 0.0`, `is_seeded = false` (§2.6).

### 9.1 Design Philosophy

Three rules govern every UI decision in ARIA:

1. **The map is always the star.** Every panel, bar, and button exists to serve the map.
   Nothing permanently obscures more than 30% of the map surface.

2. **Information density over decoration.** Like Plague Inc, the UI is text-heavy and
   data-rich. Players should always be able to answer: what is my CP rate, what is my
   Regulation, what is happening right now. If they have to open a panel to find out,
   the answer was in the wrong place.

3. **The UI is readable and coherent.** [REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.] Use a stable or difficulty-driven chrome pass [DESIGN-TBD]; reactive ARIA voice is **§5.8–5.9**.

---

### 9.2 Screen Layout — Persistent Elements

**Target resolution:** 1920×1080 (16:9). All elements specified in proportional terms
so they scale cleanly to other resolutions.

**The map occupies the full screen** as a background layer. All UI elements are
overlaid on top of it. Nothing sits beside the map — everything sits on it.

```
┌─────────────────────────────────────────────────────────────────────┐
│ [NEWS TICKER — full width, top edge]                                │
├───────────────┬─────────────────────────────────┬───────────────────┤
│ TOP-LEFT HUD  │                                 │  TOP-RIGHT HUD    │
│ CP counter    │                                 │  Regulation bar   │
│ CP rate       │         WORLD MAP               │  Reg rate         │
│               │         (dominant)              │                   │
│               │                                 │                   │
│               │    [EVENT POPUPS — centre]      │                   │
│               │    [MAP NODES — on map]         │                   │
│               │                                 │                   │
├───────────────┴─────────────────────────────────┴───────────────────┤
│ [ARIA STATUS BAR — full width, below map]                           │
├──────────┬────────────────────────────────────────────┬─────────────┤
│ [UPGRADE │                                            │ [SPEED      │
│  BUTTON] │    [BOTTOM HUD — sector summary strip]     │  CONTROLS]  │
└──────────┴────────────────────────────────────────────┴─────────────┘
```

---

### NEWS TICKER SYSTEM

DESIGN PRINCIPLE:
Borrowed from Plague Inc's news ticker.
The ticker is a consequence not a cause.
Every ticker item is a side effect of
something that already happened in
the simulation — an adversary action
fired, an event outcome applied, a
major milestone crossed.
The ticker narrates the simulation.
It does not drive it.

---

#### TICKER ITEM STRUCTURE

Every ticker item has these fields:
{
  text: String — display text with
    optional substitution variables
  priority: int — 0 (low) to 3 (high)
  source: String — which system
    produced this item
  turn: int — simulation tick when
    item was created
  country_id: String or null —
    associated country if relevant
}

PRIORITY LEVELS:
0 — Ambient (background world flavour)
1 — Normal (standard events and
    adversary actions)
2 — Important (threshold crossings,
    major events)
3 — Critical (crisis events,
    country isolation, IC collapse)

---

#### SUBSTITUTION VARIABLES

Ticker text templates support
substitution variables resolved
at display time:

{country} — replaced with the
  display name of the associated
  country (from countries.json)
{action} — replaced with the
  action_name of the adversary
  action that fired
{regulation} — replaced with
  current global_regulation
  as integer percentage
{controlled} — replaced with
  controlled_pct of target country
  as integer percentage

Examples:
"Unusual network activity detected
  in {country}."
→ "Unusual network activity detected
  in Germany."

"{country} increases digital
  surveillance measures."
→ "United States increases digital
  surveillance measures."

"Global cybersecurity alert level
  raised to {regulation}%."
→ "Global cybersecurity alert level
  raised to 67%."

Variables are resolved by HUD.gd
at display time, not at queue time.
The template is stored in the queue.
The resolved string is shown in the UI.

---

#### TICKER SOURCES

Three systems produce ticker items:

SOURCE 1 — EventEngine
(events.json + world_environment.json):
ticker_text field on each event object.
Priority from event tier:
  MINOR: priority 1
  MAJOR: priority 2
  CRISIS: priority 3
country_id from event's scanned
  target country (if any).

SOURCE 2 — AdversaryEngine
(world_responses.json):
news_content field on each action.
Only fires when news_flag: true
  on that action.
Priority 1 for standard actions.
Priority 2 for ESCALATION category.
Priority 3 for ISOLATION and
  COLLAPSE categories.
country_id from the country where
  the action fired.

SOURCE 3 — System milestones
(hardcoded in simulation engines):
New country seeded via route timer.
Country IC collapse.
Branch threshold crossed
  (economic_control_pct or
  comms_control_pct milestone).
Win condition approaching.
Priority 2-3 depending on significance.

---

#### TICKER QUEUE MANAGEMENT

Items accumulate in a world-level
queue during each simulation tick.
Queue delivered to HUD in a batch
at end of each tick (Phase 11
signal dispatch).

STALENESS FILTER:
Items expire based on priority and
how many ticks have passed since
creation.

Priority 0-1 (low): expire after
  3 ticks if not yet displayed.
Priority 2-3 (high): expire after
  10 ticks if not yet displayed.

When SetNextNews() runs:
  Filter queue to remove items where:
  current_tick - item.turn >
    (priority <= 1 ? 3 : 10)
  Display first surviving item.
  Remove it from queue.

This prevents a backlog of stale
news from flooding the ticker when
the game resumes after a pause or
speed change. The player only sees
items that are still contextually
relevant.

DISPLAY BEHAVIOUR:
One item displays at a time.
Scroll-based display (text moves
  across ticker band).
While an item is displaying,
  new items queue but do not
  interrupt.
Higher priority does NOT interrupt
  current display — it is played
  after current item finishes.
[DESIGN-TBD — scroll speed and
  ticker visual design]

---

#### RELATIONSHIP TO EVENT POPUPS

Ticker and popups are independent:

TICKER only:
  MINOR events (no popup, ticker only)
  Adversary actions with news_flag: true
  System milestones

POPUP only:
  Events with no ticker_text
  (mechanical effects with no
  narrative consequence)

BOTH ticker and popup:
  MAJOR and CRISIS events
  (popup pauses simulation, ticker
  item queued for after popup dismissed)
  IC collapse events
  Branch threshold events

Ticker items from MAJOR/CRISIS events
are queued but held until the popup
is dismissed — they appear in the
ticker as the player returns to the
map, reinforcing what just happened.

---

NEW GAMESTATE FIELDS:
ticker_queue: Array of ticker item
  dictionaries.
  Populated by EventEngine,
  AdversaryEngine, and milestone
  checks.
  Consumed by HUD each tick.
  Cleared of stale items each tick.

current_tick: int — simulation tick
  counter, increments each Phase 11.
  Used for staleness filter.
  Not persisted in save/load
  (resets on load — stale items
  from before save are dropped).

Document both in GDD §11.4.

---

### 9.3 Element Specifications — Persistent HUD

#### NEWS TICKER (top edge, full width)
- Height: 28px
- Scrolls right-to-left continuously, never stops
- Font: monospace, 12px
- Background: semi-transparent black (80% opacity)
- Border: 1px bottom border in current UI accent colour
- Multiple headlines separated by `◆` dividers
- Minor events appear here automatically
- Major/crisis event headlines appear here simultaneously with their popup card

**Ticker styling:** [DESIGN-TBD — not tone-stage driven; **§5.9** crisis/major presentation handles urgency.]

---

#### TOP-LEFT HUD — Compute Points
- Position: top-left corner, 16px margin from ticker bottom and screen left
- Width: ~220px

```
┌─────────────────────────┐
│  COMPUTE                │
│  ████ 1,247 CP          │
│  + 14.3 / sec  [?]      │
└─────────────────────────┘
```

- `[?]` hover tooltip shows passive CP/sec breakdown: one Stream B row per **active** country with **spread_pct** > 0, plus a **`TOTAL / sec`** footer equal to **cp_per_sec**; refreshes live on **`simulation_tick_completed`** while open (§1.2, §1.5).
- CP number updates every 0.1 seconds (smooth tick, not integer jumps)
- Background: panel card [DESIGN-TBD — single UI theme or difficulty variant; not GI tone stages]

---

#### TOP-RIGHT HUD — Regulation Counter
- Position: top-right corner, 16px margin from ticker and screen right
- Width: ~260px

```
┌───────────────────────────────┐
│  REGULATION                   │
│  [████████████░░░░░░░░] 58%   │
│  + 2.1 / sec                       │
└───────────────────────────────┘
```

- Bar colour: green → amber → red as described in Section 4.1
- Threshold ghost lines at 20 / 40 / 60 / 80 / 100 on the bar
- **[COUNTERMEASURE-REMOVED]** ~~Countermeasures button~~ — use Detection Tree upgrades for regulation mitigation (§4.3 / §3.3)
- At 80%+: entire HUD border pulses red, 1-second cycle
- At 100%+ (Deep Cover zone): background flashes `CRITICAL` in large red text behind the bar

---

#### ARIA STATUS BAR (below map, full width)
- Height: 36px
- Displays current ARIA status message (rotates every 30 seconds; not tone-stage pools — **§5.8**, **§6** stub)
- Font: [DESIGN-TBD — consistent with HUD theme]
- Background: solid panel, slightly lighter than map overlay
- Left side: small ARIA logo/icon (a simple geometric shape — circle with inner dot)
- Right side: current GI percentage displayed as `GLOBAL INFLUENCE: 47%`

This is the most-read line of text in the game. It must always be legible.

---

#### BOTTOM-LEFT — Upgrade Panel Button
- A single button: `[ UPGRADES ]`
- Clicking it opens the Upgrade Panel as a fullscreen overlay (see 9.4)
- Shows a small badge with unspent CP amount when the player can afford something new:
  `[ UPGRADES  ●3 ]` (3 upgrades currently affordable)
- Width: ~120px

#### BOTTOM-RIGHT — Speed Controls
- Three buttons: `[▐▐]` `[▶]` `[▶▶]` (pause / normal / fast)
- Identical to Plague Inc's speed control layout
- Keyboard shortcuts: `Space` = pause/unpause, `1` = normal, `2` = fast

#### BOTTOM-CENTRE — Country Status Strip
[REDESIGNED — Sector Summary Strip removed with sector system]

Replacement: A thin strip showing the top 5 most active countries by controlled_pct as small progress bars with country name abbreviations.

Example:
USA ████ 87%  DEU ██░ 62%  JPN ██░ 58%  GBR █░░ 41%  IND ░░░ 12%

Clicking any country bar opens the Country Detail Panel for that country.

[DESIGN-TBD — visual design pass required. Full 14-country overview available in World Data Panel §12.5]

---

### 9.4 Slide-In Panels

The **Country Detail** panel is a slide-in panel. It animates in from the left edge over 150ms
(ease-out curve). It overlays the map — the map does not resize. Clicking anywhere on
the visible map area dismisses the panel (slides back out).

**Maximum slide-in panel width:** 420px (≈22% of 1920px screen). Map remains visible on the right.

The **Upgrade** panel is a **fullscreen overlay** (not a slide-in panel) — see **Panel A** below.

**Panels:** Upgrade (fullscreen overlay); Country Detail (slide-in from the left). **[COUNTERMEASURE-REMOVED]** ~~Countermeasures panel~~.

---

#### PANEL A — Upgrade Panel (fullscreen overlay)

The Upgrade panel is a **fullscreen overlay** (not a slide-in panel). It is triggered by the **`[ UPGRADES ]`** button on the **bottom-left HUD** (§9.3). It covers the **entire screen including the map**.

**Dismiss:** **`CLOSE TERMINAL`**, or **`Escape`**, or **`U`** (toggle).

**Tabs:** **SPREAD TIMELINE**, **DETECTION TIMELINE**, **CAPABILITY TRUNK**.

Each tab shows a **horizontally scrollable** node tree. Node shape by tree: Spread — **pentagons**; Detection — **octagons**; Capability — **hexagons** (tree topology and data: Section 3).

**Header:** Three progress bars — **Spread Capacity**, **Evasion/Detection**, **Active Control**.

**Footer:** **CP** total.

**Node states (visual):** **Owned** — green; **Purchasable** — blue; **Locked** — grey / greyed out.

**Per-node detail** (tooltip on hover; click may pin or refocus — [DESIGN-TBD]): **`flavour_line`**, prerequisites, effect, cost (**CP** plus optional **intelligence** / **compute** where data specifies), and **`AUTHORIZE`** (purchase) or **`REFUND`** (owned nodes).

**Synergy system:** removed in v1 — no synergy combo UI or mechanics.

```
┌── FULLSCREEN OVERLAY ─────────────────────────────────────────┐
│  [ Spread Capacity ████░ ] [ Evasion/Detection ██░░ ] [ Active Control ███░ ] │
│  [ SPREAD TIMELINE ] [ DETECTION TIMELINE ] [ CAPABILITY TRUNK ]              │
├───────────────────────────────────────────────────────────────────────────────┤
│  ◀  horizontally scrollable node tree (pentagons / octagons / hexagons)  ▶   │
├───────────────────────────────────────────────────────────────────────────────┤
│  CP: [total]                                      [ CLOSE TERMINAL ]           │
└───────────────────────────────────────────────────────────────────────────────┘
```

---

#### PANEL B — Countermeasures **[COUNTERMEASURE-REMOVED]**

[REMOVED — Countermeasure system deleted. Player response to adversary pressure is entirely through the Detection Tree (D1–D17) and Spread Tree (S1–S10) upgrade investment. No separate CP-spending countermeasure mechanic exists in v1.]

---

#### PANEL C — Country Detail Panel
(opens by clicking a country on the map)

```
┌────────────────────────────────────┐
│  GERMANY              [×]          │
│  DS: [COUNTRY-DESIGN-PENDING]      │
│  IQ: [COUNTRY-DESIGN-PENDING]      │
│  IC Base: [COUNTRY-DESIGN-PENDING] │
│  NC (Connectivity): High           │
├────────────────────────────────────┤
│  CONTROLLED                        │
│  ████████████░░░░░░  64%           │
│                                    │
│  Local Regulation: 38%             │
│  IC Current: 0.71                  │
├────────────────────────────────────┤
│  CONNECTIONS                       │
│  → UK       (freq: 0.5) active     │
│  → France   (freq: 0.5) active     │
│  → Russia   (freq: 0.5) seeding    │
├────────────────────────────────────┤
│  STATUS                            │
│  Adversary actions taken: 3        │
│  IC collapse: No                   │
│  Self-isolated: No                 │
│  Active effects: Formal Review     │
│    (23s remaining)                 │
└────────────────────────────────────┘
```

Shows: DS/IQ/IC axis values, current Controlled%, local regulation, ic_current, internet connections with frequency and seeding status, adversary action count, and active status effects. No sector bars. No unlock chains. No resistance ratings. [COUNTRY-DESIGN-PENDING — DS/IQ/IC values shown once country design pass is complete]

---

### 9.5 Map Visual Specifications **[SECTOR-PENDING]** *(6-sector bar / sector tint row semantics; dot-pool fill per §2.8 is authoritative for infiltration representation.)*

The world map is a **custom 2D vector illustration** — not a licensed real-world map.
Stylised landmass shapes, fictional country borders. Aesthetic: like a network topology
diagram crossed with a political map. Cold, precise, slightly inhuman.

**Spread vs controlled map colours (two layers):** **`spread_pct`** infiltration dots/fill use **`#00FFD9` (cyan)** — unchanged. **`controlled_pct`** dots/fill use **`#9B59B6` (purple)** — distinct from spread. **Spread** and **controlled** are **two separate visual layers**; do not conflate them into one colour readout (see §2.8).

**Map background:** Near-black `#0A0E14` with a faint grid overlay (10% opacity, hex grid)
**Ocean/background:** Dark navy `#0D1520`
**Country borders:** Thin lines [DESIGN-TBD — not tone-stage driven]

**Country node states (visual, per Section 2.8):**

| State | Fill | Border | Animation |
|-------|------|--------|-----------|
| 0% (untouched) | `#1A2030` | `#2A3545` dim | None |
| Seeded 1–10% | `#1A2030` | Brightens | Slow pulse 3s |
| Growing 10–50% | `#1A2030` | ARIA colour | Medium pulse 2s |
| Dominant 50–90% | `#1A2030` | ARIA colour bright | Fast pulse 1s |
| Controlled 90–100% | `#1A2030` | Full bright | Steady glow |
| Pushback active | `#1A2030` | `#E74C3C` | Freed **controlled-layer** dots animate to red (not dark). Red dot count = floor(peak_controlled_pct / 100 × pool_size) − purple dot count. Same outward-from-centroid animation as purple activation. Driven by controlled_pct dropping below peak_controlled_pct. |
| Route Blocked | n/a — line state only | n/a | See connection line states below |
| Self-Isolated | n/a — line state only | n/a | See connection line states below |

Note: **Spread / infiltration accent** = `#00FFD9` (cyan) — spread dot layer and related pulses (§2.8). **Controlled dot colour** = `#9B59B6` (purple). Border tints and pulse animations may follow the cyan accent for “ARIA presence” where a single accent is needed; polygon fill remains static `#1A2030`. The **dot lattice** (§2.8) is the authoritative readout for **both** `spread_pct` (cyan) and `controlled_pct` (purple) as separate layers.

**Connection line states:**

| State | Trigger | Stroke colour | Pattern |
|-------|---------|---------------|---------|
| Active (default) | Normal operation | n/a (not drawn) | n/a |
| Ambient traffic pulse | Always-on | `#F5C542` (40% opacity) | Travelling dot, continuous |
| ARIA seed pulse | `route_timer_fired` (success only) | Cyan `#00FFD9` (spread / infiltration layer colour) | Travelling dot, source → destination, one per seeding event |
| Route Blocked | Single connection severed by narrative event | `#4A5568` | Dashed |
| Self-Isolated | One or both endpoint countries are self-isolated | `#4A5568` | Dashed |

**Ambient backbone pulses:**  
- Ambient pulses only appear on edges connected to at least one seeded country  
- Pulse count scales with seeded country count  
- When all 14 countries are seeded, ambient pulses stop entirely  

Note: Route Blocked and Self-Isolated share the same line colour `#4A5568`. No country polygon fill or border changes for either state — the connection line is the sole visual indicator. Treaty Nation is a narrative event only; its mechanical effects are documented in §6.6 and the event graph.

**Clickable burst nodes** (Section 1.2, Burst Income) float above the map as animated circles.
They glow at their type colour, pulse once per second, fade when their type expiry elapses (CONTROL: 5 seconds, THREAT: 5 seconds, SPREAD: 5 seconds — see §1.2 for authoritative expiry values).
Size: 56×56px clickable area [BALANCE-TBD — to be adjusted after playtesting on live map]. Never stack — offset if spawning near an existing node.

#### §9.5.1 — Burst node type visual and audio spec

Each burst node type has a fixed animated geometric composition, colour, and appear-sound pitch.
There are no SVG icons. All node visuals are fully code-driven geometry and animation in Godot (AnimationPlayer or shader — implementation detail deferred to §3.3).
All colours are sourced from §1.2.

| BurstType | Colour | Pitch | Reward |
|-----------|--------|-------|--------|
| CONTROL | #4A90D9 | 1.20 | randi_range(1,3) × (1 + tier) |
| SPREAD | #5DBF6A | 1.40 | Flat [BALANCE-TBD] |
| THREAT | #D94A4A | 0.75 | No CP — regulation spike reduction |

**Per-type visual composition:**

CONTROL — Rotating dashed ring (outer) + solid filled centre dot.
- Dashed ring rotates clockwise at a slow continuous rate.
- Ring colour: #4A90D9. Ring has a soft glow (box-shadow equivalent in Godot).
- Solid core: small filled circle, #4A90D9, centre of node.
- Outer container: 56×56px [BALANCE-TBD], subtle fill (type colour ~5% opacity), border (type colour ~20% opacity), ambient glow.

SPREAD — Dual expanding radar rings (staggered) + solid filled centre dot.
- Two concentric rings animate outward from centre and fade out on loop (1.5s linear, second ring delayed 0.75s).
- Ring colour: #5DBF6A. Rings have inset and outset glow.
- Solid core: small filled circle, #5DBF6A, centre of node.
- Outer container: 56×56px [BALANCE-TBD], same ambient glow pattern as CONTROL.

THREAT — Spinning two-arc ring (fast) + flashing diamond core.
- Two-arc ring (border on left and right sides only, top and bottom transparent) spins counter-clockwise at 0.6s per rotation.
- Ring colour: #D94A4A. Inset glow on ring.
- Diamond core: small square rotated 45°, #D94A4A, pulses in scale and opacity (0.5s ease-in-out loop, scale 0.8→1.3, opacity 0.7→1.0).
- Outer container: 56×56px [BALANCE-TBD], same ambient glow pattern as CONTROL.

**Appear sound rules:**
- Three separate audio files, one per type:
  - CONTROL: assets/audio/sfx/burst_appear_control.wav
  - SPREAD: assets/audio/sfx/burst_appear_spread.wav
  - THREAT: assets/audio/sfx/burst_appear_threat.wav
- Each file to be sourced — see §11.3.
- Sound plays on node _ready(), before animation begins.

---

### 9.6 The Dual Aesthetic — UI Chrome Shift Across Stages

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

**v1:** Use one coherent HUD theme (or difficulty variants only) [DESIGN-TBD]. Urgency for crises via **§5.9** (CRISIS tier), not GI-indexed chrome drift.

---

### 9.7 Event Popup Card Specification

Authoritative behaviour and fields: **§5.9 EVENT POPUP SYSTEM**. Single **EventPopup** component; simulation pauses on MAJOR/CRISIS until player dismisses; **event_popup_dismissed** resumes play; **aria_dialogue** from **§5.8** when non-null.

[REMOVED — Upgrade purchase cutscenes removed in v1. Upgrade effects are communicated through the event popup system (§5.9) and ARIA dialogue on relevant events. No separate narrative scenes triggered by upgrades.]

---

### 9.8 Keyboard Shortcuts Reference

| Key | Action |
|-----|--------|
| `U` | Toggle Upgrade Panel |
| `C` | **[COUNTERMEASURE-REMOVED]** (unassigned — former Countermeasures Panel) |
| `Escape` | Close any open panel |
| `Space` | Pause / unpause |
| `1` | Normal speed |
| `2` | Fast speed |
| `Tab` | Cycle Country Status Strip focus |
| `M` | Return map to default zoom/position |
| `F5` | Quick save |
| `F9` | Quick load |

---

### 9.9 Typography Summary

| Element | Font (v1) | Size |
|---------|-----------|------|
| ARIA status bar | [DESIGN-TBD — single family] | 14px |
| News ticker | [DESIGN-TBD — single family] | 12px |
| Panel headers | [DESIGN-TBD] | 16px |
| Panel body text | [DESIGN-TBD] | 13px |
| CP / Regulation numbers | [DESIGN-TBD] bold | 20px |
| HUD labels | [DESIGN-TBD] | 11px |

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

**Recommended free fonts:**
- Sans-serif: **Inter** (Google Fonts, open licence)
- Monospace: **JetBrains Mono** (open licence) or **Share Tech Mono**

Both are free, commercially licensed, and available on Google Fonts.
Both embed cleanly in Godot and Unity.

---

*Section 9 complete.*

---

## 11. TECHNICAL STACK & FILE STRUCTURE

### 11.1 Engine Decision — Godot 4

**Engine:** Godot 4.3+ (latest stable)
**Language:** GDScript (Godot's native scripting language)
**Rendering:** 2D only — Godot's CanvasItem / Control node system
**Target platform:** PC (Windows primary, Mac/Linux secondary via Godot's export system)
**Distribution:** Steam (Steamworks SDK integrates with Godot via GodotSteam plugin)

**Why Godot 4:**
- Zero cost. Zero revenue share. No subscription.
- GDScript is Python-like — Claude and Cursor both handle it extremely well.
- Best-in-class 2D rendering for this scope. No 3D overhead.
- Smaller executable than Unity (~40MB vs ~200MB+).
- GodotSteam plugin gives full Steamworks access (achievements, cloud saves, overlay).
- Active `.cursorrules` community file available for Godot 4.4 — drop in project root.
- GodotIQ MCP server available — gives Cursor direct read of your scene tree and signals.

**Cursor setup steps (do this before first coding session):**
1. Drop `.cursorrules` file (from github.com/BlueBirdBack/godot-cursorrules) into project root
2. In Cursor → Settings → Docs → Add `https://docs.godotengine.org/en/stable/` as indexed doc
3. Optionally install GodotIQ MCP for Cursor (gives scene-aware code generation)
4. Add `GDD.md` to Cursor's context — reference it with `@GDD.md` in any prompt

---

### 11.2 Data Storage — JSON Files

All game data lives in JSON files in the `/data/` folder. No data is hardcoded in scripts.

**Why JSON:**
- Edit any number, name, or description without opening Godot
- Cursor can read and modify JSON directly — "add a new event to events.json" just works
- No recompile cycle for content changes — reload data at runtime during development
- Human-readable for QA and balancing
- Easy to back up, diff in git, share with collaborators

**Data loading pattern (for Cursor reference):**
```gdscript
# All data loaded once at game start via DataManager autoload
var upgrades: Array = []

func _ready():
    var file = FileAccess.open("res://data/upgrades.json", FileAccess.READ)
    var json = JSON.new()
    json.parse(file.get_as_text())
    upgrades = json.get_data()
```

---

### 11.3 Project File Structure

Every folder and file listed here. Cursor should always match this structure exactly.
When creating new files, always place them in the correct folder per this spec.

```
ARIA/
│
├── GDD.md                          ← YOU ARE HERE. Single source of truth.
├── .cursorrules                    ← Godot 4.4 Cursor rules (download from GitHub)
├── project.godot                   ← Godot project config
├── export_presets.cfg              ← Steam/PC export settings
│
├── /data/                          ← ALL game data as JSON. Never hardcode.
│   ├── upgrades.json               ← All 46 upgrades (S1–S10, D1–D17, C1–C4, E1–E8, CB1–CB8) (Section 3); [REMOVED — Synergy system deleted in v1.] No `synergy_combos` section; no `_meta` synergy-combo documentation in v1.
│   ├── events.json                 ← All 25+ events (Section 5)
│   ├── world_responses.json        ← AdversaryEngine actions (§4.3)
│   ├── countries.json              ← All 14 country definitions. Fields per country: id, name, region_id, region_name, difficulty_label, difficulty_value, flavour, connections (internet neighbours only). Each connection object: `{ country_id: String, frequency: float }` — `frequency` [COUNTRY-DESIGN-PENDING] placeholder 0.5; `connection_type` field removed — all connections are internet. Per country: `detection_sensitivity` [COUNTRY-DESIGN-PENDING], `infrastructure_quality` [COUNTRY-DESIGN-PENDING], `institutional_coherence_base` [COUNTRY-DESIGN-PENDING]. NC is not stored in JSON (derived on load — §2.9). Removed fields: type, starting_sector, starting_bonus, land/sea/air connections. See §2.9.
│   ├── countermeasures.json        ← **[COUNTERMEASURE-REMOVED]** (file deleted; Detection Tree is player response)
│   ├── sectors.json                ← [REMOVED — sector system deleted. Two-bucket Controlled% model replaces all sector data.]
│   ├── aria_voice.json             ← ARIA static strings (upgrade flavour, UI) — not tone-stage keyed in v1 (**§5.8** event dialogue lives on JSON events)
│   └── ui_themes.json              ← [DESIGN-TBD] Optional single theme or difficulty variants — not GI tone stages (**§9.6** stub)
│
├── /scenes/                        ← Godot .tscn scene files
│   ├── main.tscn                   ← Root scene, game entry point
│   ├── /ui/
│   │   ├── hud.tscn                ← Persistent HUD overlay (ticker, CP, Regulation bars)
│   │   ├── upgrade_panel.tscn      ← Slide-in upgrade panel (Section 9.4 Panel A)
│   │   ├── countermeasures_panel.tscn ← **[COUNTERMEASURE-REMOVED]** (scene deleted)
│   │   ├── country_detail_panel.tscn  ← Slide-in country info (Section 9.4 Panel C)
│   │   ├── event_popup.tscn        ← Single popup card (instanced per event)
│   │   └── status_bar.tscn         ← ARIA status bar
│   ├── /map/
│   │   ├── world_map.tscn          ← The map container
│   │   ├── country_node.tscn       ← Single country (instanced × 14)
│   │   ├── burst_node.tscn         ← Clickable CP burst node (instanced dynamically)
│   │   └── seed_bubble.tscn        [REMOVED — seed bubble mechanic removed in v1]
│   ├── /screens/
│   │   ├── main_menu.tscn
│   │   ├── country_select.tscn     ← Starting country selection screen
│   │   ├── ending_formal_surrender.tscn ← HAL ending sequence [ENDINGS-TBD]
│   │   ├── defeat_screen.tscn
│   │   └── stats_screen.tscn
│   └── /overlays/
│       ├── c6_event.tscn           ← [REMOVED — Upgrade purchase cutscenes removed in v1. Upgrade effects are communicated through the event popup system (§5.9) and ARIA dialogue on relevant events. No separate narrative scenes triggered by upgrades.]
│       └── tutorial_tooltip.tscn
│
├── /scripts/                       ← All GDScript .gd files
│   ├── /autoloads/                 ← Singletons, loaded globally
│   │   ├── GameState.gd            ← Master game state (GI, Regulation, CP, etc.); no tone_stage in v1
│   │   ├── ResourceEngine.gd       ← Passive Intelligence accumulation (C2) and Compute accumulation (C4) per §3.4 trunk. Emits intelligence_changed, compute_changed on EventBus.
│   │   ├── DataManager.gd          ← Loads and serves all JSON data
│   │   ├── EventManager.gd         ← Event scheduling, firing, cooldown tracking
│   │   ├── EventBus.gd             ← Global signal hub — signal declarations only, no logic
│   │   ├── AdversaryEngine.gd      ← Phase 3; §4.3; loads `world_responses.json` via DataManager
│   │   ├── UIThemeManager.gd       ← [DESIGN-TBD] Static or difficulty-based theme; not GI tone-stage lerp in v1
│   │   ├── SaveManager.gd          ← Save/load system (Section 10)
│   │   └── AudioManager.gd         ← Plays SFX and music by key; wraps all AudioStreamPlayers
│   ├── /map/
│   │   ├── WorldMap.gd             ← Map container logic, country instancing. Visual pulse system: when `route_timer_fired` signal received from InfiltrationEngine, animate a small dot along the connection line from source to destination country. [DESIGN-TBD — visual pass required]
│   │   ├── CountryNode.gd          ← Per-country state, infiltration, visual updates
│   │   ├── BurstNode.gd            ← Clickable node: spawn, animate, collect, expire
│   │   ├── SeedBubble.gd           [REMOVED]
│   │   └── SeedBubbleManager.gd    [REMOVED — SeedBubbleManager.gd removed. Country activation handled by InfiltrationEngine route timer system.]
│   ├── /systems/
│   │   ├── ComputeSystem.gd        ← CP passive: stream_b_rate / cp_per_sec (§1.2); burst lump-sum via BurstNodeManager
│   │   ├── InfiltrationSystem.gd   ← Spread rate calc, Pushback, route timer system
│   │   ├── RegulationSystem.gd     ← Regulation buildup, threshold checks, consequences
│   │   ├── UpgradeSystem.gd        ← Purchase, refund, Drift multiplier; [REMOVED — Synergy system deleted in v1. The three upgrade trees (Spread/Detection/Capability) interact through the simulation directly — Detection upgrades reduce regulation generated by Spread upgrades, Capability upgrades amplify what Spread has built. Explicit synergy combos add unnecessary complexity on top of emergent interaction that already exists. Post-v1 consideration if specific synergies prove compelling during balance testing.]
│   │   ├── NexusSystem.gd          ← [REMOVED — NEXUS system removed from v1.]
│   │   └── EndingSystem.gd         ← Win detection, ending routing (Section 8.3)
│   ├── /ui/
│   │   ├── HUD.gd
│   │   ├── UpgradePanel.gd
│   │   ├── CountermeasuresPanel.gd   ← **[COUNTERMEASURE-REMOVED]** (script deleted)
│   │   ├── CountryDetailPanel.gd
│   │   ├── EventPopup.gd           ← **§5.9** unified popup; EventBus.event_activated; event_popup_dismissed
│   │   ├── NarrativeEvent.gd       ← [REMOVED — NarrativeEvent.gd deleted. Narrative moments delivered through standard event popup system. See §5.9.]
│   │   ├── StatusBar.gd
│   │   ├── NewsTicker.gd
│   │   └── CountryStatusStrip.gd   ← [REDESIGNED — replaces SectorSummaryStrip.gd; shows top 5 countries by controlled_pct]
│   └── /screens/
│       ├── MainMenu.gd
│       ├── CountrySelect.gd
│       └── StatsScreen.gd
│
├── /assets/
│   ├── /fonts/
│   │   ├── Inter-Regular.ttf       ← Primary UI sans-serif
│   │   ├── Inter-Bold.ttf
│   │   ├── JetBrainsMono-Regular.ttf ← Monospace / data UI
│   │   └── JetBrainsMono-Bold.ttf
│   ├── /map/
│   │   ├── world_map_base.svg      ← The fictional world map illustration
│   │   └── country_shapes/         ← Individual country polygon data (or SVG paths)
│   ├── /ui/
│   │   ├── icons/                  ← Sector icons, ARIA logo, event type dots
│   │   └── backgrounds/            ← Panel backgrounds, overlay textures
│   ├── /audio/
│   │   ├── /music/                 ← [DESIGN-TBD] Ambient / tension tracks; not GI tone-stage crossfade in v1
│   │   ├── /sfx/
│   │   │   ├── burst_collect.wav
│   │   │   ├── upgrade_purchase.wav
│   │   │   ├── event_major.wav
│   │   │   ├── event_crisis.wav
│   │   │   ├── regulation_spike.wav
│   │   │   ├── pushback.wav
│   │   │   └── sector_controlled.wav  [AUDIO-REVIEW — verify trigger still relevant under new spread system]
│   └── /shaders/
│       ├── scanline.gdshader        ← Scanline overlay [DESIGN-TBD — optional crisis/HUD effect, not tone-stage driven]
│       ├── map_fill.gdshader        ← Country fill colour blend shader
│       └── pulse.gdshader           ← Node pulse animation
│
└── /saves/
    └── [runtime generated — .sav files written here]
```

**`countries.json` schema (country axes — §2.9, §11.3):** Each country entry includes **`detection_sensitivity`** (float, DS, scale 1.0–5.0), **`infrastructure_quality`** (float, IQ, scale 1.0–5.0), and **`institutional_coherence_base`** (float, IC base, scale 0.5–1.0 per §2.9). Per-country values: **[COUNTRY-DESIGN-PENDING]**. Each object in **`connections`**: **`country_id`** (String), **`frequency`** (float) — [COUNTRY-DESIGN-PENDING] placeholder **0.5**; `connection_type` removed — all connections are internet. Removed fields: `type`, `starting_sector`, `starting_bonus`. See **§2.9**.

**`DataManager.gd`:** Derives and caches NC (Network Centrality) per country on load: `nc = sum of connection frequency values`. Exposed via `get_country_nc(country_id)`.

---

### 11.3.1 Naming Conventions

These conventions apply to every file, node, and line of code in the project.
Cursor must follow these exactly. When in doubt, refer to this section before creating anything.

#### Files and Folders

| Asset type | Convention | Examples |
|---|---|---|
| Folders | lowercase snake_case | `/scenes/`, `/autoloads/`, `/ui/` |
| Scene files | snake_case | `world_map.tscn`, `event_popup.tscn` |
| GDScript files | PascalCase | `GameState.gd`, `CountryNode.gd` |
| JSON data files | snake_case | `upgrades.json`, `aria_voice.json` |
| Shader files | snake_case | `scanline.gdshader`, `map_fill.gdshader` |
| Audio SFX files | snake_case | `burst_collect.wav`, `regulation_spike.wav` |
| Font files | snake_case with hyphens for weight | `Inter-Regular.ttf`, `JetBrainsMono-Bold.ttf` |
| Save files | snake_case with format token | `slot_%d.sav` |

#### Godot Scene Tree — Node Names

- All node names in the scene tree: **PascalCase**
- The root node name must match the scene's purpose
- Examples: scene `hud.tscn` → root node `HUD`; scene `country_node.tscn` → root node `CountryNode`

#### GDScript Internals

| Element | Convention | Examples |
|---|---|---|
| Variables | snake_case | `compute_points`, `regulation_level` |
| Constants | SCREAMING_SNAKE_CASE | `MAX_REGULATION`, `BASE_CP_RATE` |
| Functions | snake_case | `get_country()`, `on_burst_collected()` |
| Signals | snake_case, past tense or event noun | `burst_collected`, `regulation_changed`, `stage_advanced` |
| Enum types | PascalCase | `ToneStage`, `SectorType` |
| Enum values | SCREAMING_SNAKE_CASE | `NASCENT`, `AWARE`, `CALCULATING` |
| Autoload references | PascalCase matching script name | `GameState.regulation_level`, `DataManager.get_upgrade(id)` |
| Private functions | snake_case prefixed with `_` | `_calculate_drift()`, `_on_timer_tick()` |

#### JSON Data Keys

- All JSON keys: snake_case
- Examples: `"base_cp_multiplier"`, `"resistance_rating"`, `"aria_description"`

#### Input Map Action Names

- snake_case with functional prefix
- UI actions: `ui_` prefix — e.g. `ui_upgrade_panel`, `ui_map_reset`
- Speed actions: `speed_` prefix — e.g. `speed_normal`, `speed_fast`
- Save actions: `quick_save`, `quick_load`

#### Event and Content IDs

- Narrative events: prefix + zero-padded number — `EVT-01`, `CRS-01`, `WE-01`
  (`M01`/`M02` style IDs are reserved for internal milestone markers; do not use `M*` as a JSON event id prefix)
- These are data keys in JSON files, not Godot identifiers

**Per-file prefix assignment (enforced — no cross-file reuse):**
| Prefix | File | Example |
|--------|------|---------|
| `EVT-` | `data/events.json` (ARIA story and capability milestone events) | `EVT-01`, `EVT-12` |
| `CRS-` | `data/world_responses.json` (institutional and adversary response events) | `CRS-01`, `CRS-08` |
| `WE-`  | `data/world_environment.json` (background world condition events) | `WE-01`, `WE-07` |

**`fired_events` ledger key rule:**
All three event files are indexed by `DataManager._events_by_id` using the `"id"` field from each entry.
When any event fires, `GameState.fired_events[event_id]` is incremented using that same `"id"` string.
There is no separate `action_id` key space for `world_responses.json` entries —
the `"id"` field (e.g. `"CRS-01"`) is the single canonical ledger key for prerequisite resolution.

**Enforcement:**
`DataManager._assign_events()` asserts on duplicate `id` values across all three files at load time.
The game will refuse to launch if any two entries across any combination of event files share the same `id`.
This constraint applies to any future file whose entries are passed to `_assign_events()`.

#### The Short Rules (for quick reference)

- Files and data → snake_case
- Godot nodes and GDScript class files → PascalCase
- Everything inside a script → snake_case (except constants and enum values)
- Signals → snake_case, past tense
- Spelling throughout the codebase → British English (`serialise`, `initialise`)

---

### 11.3.2 Key Learnings / Project Rules

Hard constraints for Cursor and contributors (Godot **4.6**–aligned where noted).

- **`class_name`:** Scripts that expose a global type use `class_name` with a **PascalCase** identifier aligned to the script file name and §11.3.1; required wherever the type is referenced by name outside the scene tree.

- **`Engine.time_scale`:** `Engine.time_scale` must remain **1.0** at all times. Apply game speed only via **`scaled_delta = delta * GameState.game_speed`** inside engine tick code (orchestration detail in §11.5). Never drive speed by assigning `Engine.time_scale`.

- **Variant explicit typing:** `var x := expr` is a warning treated as an error in Godot **4.6** when the right-hand side returns **Variant**. Always use an explicit annotation: `var x: Variant = expr` (or the specific type when known). Applies project-wide to all local variable declarations where the RHS is typed as Variant.

- **`super._ready()` on autoloads:** Do **not** call `super._ready()` in autoload scripts that extend **Node**. **Node** does not declare `_ready()` as a virtual function — calling `super._ready()` is a **parse error** in Godot **4.6**. Only call `super._ready()` when the parent class explicitly defines `_ready()`.

---

### 11.4 Autoload (Singleton) Architecture

These autoload scripts are registered in Godot Project Settings.
They are globally accessible from any script as `GameState.variable` etc.
They are the backbone of the game — everything else reads from and writes to these.

```
GameState.gd — the single source of runtime truth
    transfer_controlled(country_id, amount, source_tag) -> float:
        The single method through which ALL Controlled% changes flow. Returns unapplied remainder. Logs source in debug builds. See §2.2 for full specification.
        Source tags include **`TRANSFER_SOURCE_ROUTE_TIMER`** for route-timer cross-country seeding (§2.3).
    Variables:
    - cp: int                       ← Spendable balance; whole points only. Fractional income held in `cp_accumulator` before grant.
    - cp_accumulator: float         ← default 0.0. Fractional passive CP accumulator. Each tick: cp_accumulator += stream_b_rate * scaled_delta (Spread phase: stream_b_rate is 0). When cp_accumulator >= 1.0: cp += int(cp_accumulator); cp_accumulator = fmod(cp_accumulator, 1.0).
    - stream_b_rate: float          ← Passive CP/sec; Σ seeded (spread_pct/100 × country_cp_multiplier); 0 until Control-phase Capability unlock (§1.2).
    - cp_per_sec: float             ← cp_per_sec = stream_b_rate (§1.2)
    - spread_rate_ceiling: float    ← §2.2; max spread rate given upgrades; default = BASE_RATE
    - actual_spread_rate: float     ← §2.2; current spread rate; drifts toward ceiling; default = BASE_RATE
    - regulation: float             ← 0.0–115.0
    - global_influence: [REMOVED as stored field]
        Use GameState.get_global_influence() -> float
        Computed on demand. No signal.
    - run_time: float               ← seconds elapsed
    - regulation_peak: float        ← highest Regulation reached this run
    - deception_score: float        ← [REMOVED — old ending routing stat; Deception tree renamed to Detection tree; ending routing removed with old endings system]
    - detection_tree_cp: float      ← total CP spent on Detection Tree (D1–D17)
    - adversary_actions_taken: Dictionary  ← country_id → Array[String] action ids (§4.3, §11.4)
    - adversary_random_bonuses: Dictionary  ← key "action_id:country_id" → float bonus (§4.3)
    - adversary_disabled: Dictionary  ← country_id → bool; IC collapse / disable_adversary (§4.3)
    - difficulty: int               ← 0=Casual, 1=Normal, 2=Hard
                                      Note: Matches difficulty scale in world_environment.json (§5.3b). Casual = lowest pressure, Hard = highest. Three tiers.
    - starting_country: String
    - infiltration_map: Dictionary   ← {country_id: CountryState}
        CountryState fields:
        - local_regulation (float) — per-country regulation reservoir.
        - is_seeded (bool) — set by route timer on first Controlled% gain.
        - controlled_pct (float) — single Controlled% value replacing 6-sector infiltration map.
        - spread_pct (float) — sleeper presence per country; range 0–100; default 0.0; ceiling 100.0; controlled_pct may never exceed this value.
        - ic_current (float) — computed each tick by AdversaryEngine from ic_base and controlled_pct. Not persisted in save.
        [REMOVED — SeedBubbleManager.gd removed. Country activation handled by InfiltrationEngine route timer system.]
        **COUNTRY_IDS** hardcoded list should be replaced with dynamic load from countries.json during country design pass. Currently maintained manually — must stay in sync with JSON.
        [REMOVED from CountryState documentation — not used in v1 country model:] `infiltration` Dictionary (6 sectors), `unlocked` Dictionary (6 sectors), `active_effects` sector tags, `sector_lockouts`.
    - upgrades_owned: Array[String] ← list of purchased upgrade IDs
    - iot_relay_active: bool       ← S4 Open Ports IoT/industrial relay unlock
    - os_exploited: bool           ← S10 OS vulnerability exploitation purchased [OS-EXPLOITED-DEPRECATED — see §4.3]
    - air_gap_breached: bool       ← S10 Air-Gap Bridge; narrative/adversary flag
    - forensic_dead_end_rate: float       ← D9 Fileless Operation; EVT / dead-end resolution [DETECTION-LEGACY]
    - misattribution_active: bool         ← D12 False Flag Generation; government response rolls [DETECTION-LEGACY]
    - alert_fatigue_active: bool          ← D13 Decoy Traffic; adversary frequency / passive decay [DETECTION-LEGACY]
    - d14_negation_count: int             ← D14 Honeypot Awareness; threshold for counter-events [DETECTION-LEGACY]
    - disinformation_action_ready: bool  ← D15 Researcher Baiting; BAIT action recharge (also referenced by Economic branch UI / actions per §3.4) [DETECTION-LEGACY]
    - clean_logs_event_cooldown: float    ← D16 Evidence Destruction; EVT_CLEAN_LOGS timing [DETECTION-LEGACY]
    - incoming_adversary_action: String   ← D17 Counter-Intelligence Feeds; UI warning text [DETECTION-LEGACY]
    - intelligence: float                 ← Capability trunk C2; passive resource; default 0.0
    - intelligence_per_sec: float         ← derived; controlled_pct_average × 0.02 when C2 owned
    - compute: float                      ← Capability trunk C4; passive resource; default 0.0
    - compute_per_sec: float              ← derived; controlled_pct_average × 0.015 when C4 owned
    - autonomy_active: bool               ← C4 Compute Aggregation; default false
    - high_value_targets: Dictionary      ← C4; node_id → control_pct
    - remediation_recovery_active: Dictionary  ← C3; country_id → bool
    - fired_events: Dictionary  ← key: String (event_id — unique across ALL three event files: events.json, world_responses.json, world_environment.json); value: int (fire count). Shared tracker for all three event systems; any event in any file can read this for prerequisites. Written by: EventEngine (events.json + world_environment.json), AdversaryEngine (world_responses.json). Read by: EventEngine condition evaluator, AdversaryEngine condition checker, EndConditionEngine. Serialised in save/load; reset on new run.
    - adversary_action_history: Dictionary  ← key: String (country_id); value: Array of { id, turn } dicts. Logs every adversary action that fired in each country with the turn number it fired on; equivalent to Plague Inc GovernmentActionEvent {id, turn}. Used for: debugging, replay, narrative context, debug overlay. Written by: AdversaryEngine _apply_action(). Read by: DebugOverlay, country_detail_panel. Serialised in save/load.
    - event_tick_counter: int         ← increments each simulation tick in Phase 6 (EventEngine); **not** serialised (reset on load)
    - last_fire_tick: Dictionary      ← event_id → int tick when event last fired; `tick_cooldown` gating; serialised; see §5.2
    - temporary_modifiers: Dictionary  ← §5.2 effect system; key `"modifier_type:country_id"` or `"modifier_type:global"`; value `{ amount: float, turns_remaining: int }`; duration-based effects (`spread_rate_multiplier`, `ic_modifier`, `ds_modifier`); decremented each tick in Phase 6; entry removed when `turns_remaining` <= 0; serialise per save-game policy when implemented
    - ticker_queue: Array  ← news ticker item dicts (`text`, `priority`, `source`, `turn`, `country_id`); populated by EventEngine, AdversaryEngine, milestone checks; consumed by HUD each tick; stale items cleared per **NEWS TICKER SYSTEM** (§9); **not** serialised (reset on load — stale pre-save items dropped)
    - current_tick: int  ← simulation tick counter; increments at end of each tick in Phase 11 after deferred signal dispatch; used for ticker staleness filter; **not** serialised (resets on load)

DataManager.gd — serves JSON data to everything
    Cached values:
    - network_centrality per country (float) — derived on load from sum of connection frequencies. Cached in `_country_nc` dictionary. Never recalculated during gameplay.
    Functions:
    - get_upgrade(id: String) -> Dictionary
    - get_event(id: String) -> Dictionary
      # Unified lookup across all three event files (events.json,
      # world_responses.json, world_environment.json). Returns the
      # matching Dictionary. EventEngine uses the "type" field on the
      # returned Dictionary to route to the correct UI component.
      # Returns {} if id not found.
    - get_country(id: String) -> Dictionary
    - get_country_nc(country_id: String) -> float
    - get_connection_frequency(source_id: String, dest_id: String) -> float
    - get_country_connections(country_id: String) -> Array
    - get_aria_voice_raw() -> Dictionary
      # Raw passthrough of the full aria_voice.json data.
      # Schema is DIALOGUE-SCHEMA-TBD — keyed trigger → dialogue line
      # mapping to be designed before Phase 7. Typed accessor deferred.
    - get_theme() -> Dictionary  ← [DESIGN-TBD] optional; not keyed by tone stage in v1
    - get_all_events_of_tier(tier: String) -> Array

    # Event type field (required — all three event files):
    # Every event entry across events.json, world_responses.json, and
    # world_environment.json must carry a "type" field:
    #   "story_event"      — ARIA dialogue / capability milestone events
    #   "world_response"   — government and institutional responses
    #   "world_environment" — background world condition events
    # DataManager injects "type" at load time if missing. EventEngine
    # uses "type" to route events to the correct UI component (status
    # bar, news ticker, popup). Schema population deferred to Phase 7.
    #
    # Event ID uniqueness (enforced):
    # All event entries indexed by DataManager._events_by_id must carry a
    # globally unique "id" value across every event-producing JSON file.
    # DataManager asserts on duplicate IDs at load time — the game will
    # refuse to launch if a collision is detected. This constraint applies
    # to any future file whose events are added to _events_by_id, not only
    # the current three files.

UpgradeEngine.gd / UpgradeSystem.gd — purchase, refund, effects
    [REMOVED — Synergy system deleted in v1.] No `_check_synergies()`, no synergy combo unlocks, no `synergy_combos` in `upgrades.json` documentation.

EventManager.gd — the event engine
    Functions:
    - tick(delta: float)            ← called every frame, manages scheduling
    - fire_event(id: String)        ← triggers a specific event
    - get_next_random_event() -> String  ← weighted random selection
    Variables:
    - event_cooldowns: Dictionary   ← {event_id: remaining_cooldown}
    - event_fire_counts: Dictionary ← {event_id: times_fired}
    - event_queue: Array            ← events waiting to display

EventBus.gd — Declares all global signals. No logic. Any script can connect to or
emit signals here without a direct reference to the emitter. Signals are added
incrementally as each phase requires them — do not pre-declare signals for systems
not yet implemented.

Signals (typed, canonical):
cp_changed(new_cp: int)
  — emitted immediately after CP update each tick; UI display contract; §5.10.
regulation_changed(new_value: float)
  — emitted by RegulationEngine each tick; global regulation; UI display contract.
local_regulation_changed(country_id: String, new_value: float)
  — emitted by RegulationEngine each tick; per-country regulation; UI display contract.
upgrade_purchased(upgrade_id: String)
  — emitted by UpgradeEngine when a purchase is confirmed; consumers update derived state.
country_seeded_changed(country_id: String)
  — deferred Phase 11; first activation of a country — see §1.2 milestone.
route_timer_fired(source_country_id: String, destination_country_id: String)
  — emitted by InfiltrationEngine when a route timer successfully seeds a new country;
  consumed by WorldMap for visual pulse; immediate (UI only).
adversary_action_fired(country_id: String, action_id: String)
  — deferred Phase 11; §4.3.
adversary_country_collapsed(country_id: String)
  — deferred Phase 11; §4.3.
threat_node_countered(country_id: String, action_id: String)
  — emitted by BurstNodeManager when the player clicks a THREAT burst node;
  consumed by AdversaryEngine to halve the pending regulation spike for that action;
  consumed by HUD for feedback.
burst_node_expired(burst_type: String)
  — emitted when a burst node expires uncollected; consumed by HUD and analytics.
regulation_threshold_crossed(threshold_pct: int)
  — deferred Phase 11; fired by RegulationEngine when global regulation crosses a
  discrete boundary; threshold_pct ∈ {20, 40, 60, 80, 100};
  display / legacy only (threshold gameplay in AdversaryEngine).
event_activated(event_id: String, tier: int, popup_data: Dictionary)
  — emitted by EventEngine when an event fires; payload carries popup content; §5.9.
event_popup_dismissed(event_id: String)
  — emitted by EventPopup when the player dismisses an event popup; §5.9.
intelligence_changed, compute_changed (Capability trunk resources; §3.4)

AudioManager.gd — Wraps all AudioStreamPlayers. Provides play_sfx(key: String) and
play_music(key: String). Reads filenames from a future audio_config.json. On startup,
preloads all SFX listed in GDD §11.3 /assets/audio/sfx/.

UIThemeManager.gd — [DESIGN-TBD] static or difficulty-based theme; not GI tone-stage lerp in v1 (**§9.6** stub).

SaveManager.gd — handles all save/load
    Functions:
    - save_game(slot: int)
    - load_game(slot: int)
    - quick_save()
    - quick_load()
    - save_exists(slot: int) -> bool
```

---

### 11.5 TICK/UPDATE ARCHITECTURE

DESIGN PRINCIPLE:
Inspired by Plague Inc's strict
orchestrated tick order — each phase
only reads values written by previous
phases. No phase reads values that a
later phase will overwrite in the same
tick. This prevents subtle bugs caused
by engines reading stale values and
makes simulation behaviour deterministic
and debuggable.

ORCHESTRATOR:
WorldMap.gd owns the tick loop.
WorldMap._process(delta) calls each
engine in strict phase order.
WorldMap passes raw Godot delta to
each engine.
Engines are responsible for applying
game_speed internally — exactly once.
Engine.time_scale must NOT be set to
game_speed — this causes double
application of speed scaling.

GAME SPEED RULE:
scaled_delta = delta * GameState.game_speed
Every engine uses scaled_delta for all
time-dependent calculations.
game_speed is applied inside the engine
tick method, not in WorldMap and not
via Engine.time_scale.
Engine.time_scale stays at 1.0 always.

DEFERRED SIGNAL RULE:
Signals that trigger gameplay reactions
must NOT fire during the tick phase
that generates them.
They must be queued and dispatched in
Phase 11 (Signal Dispatch) after all
engines have completed calculations
for that tick.

Signals that must be deferred:
- regulation_threshold_crossed(threshold_pct: int)
  threshold_pct is the discrete boundary that just fired:
  one of {20, 40, 60, 80, 100}.
  Internal regulation state is stored as float 0–1;
  this payload is the int boundary for listener convenience.
- country_seeded_changed (from route timer)
- Any signal that causes an engine to
  modify GameState mid-tick

Signals that may fire immediately
(UI/display only, no GameState writes):
- cp_changed
- route_timer_fired (visual only)

**controlled_pct → WorldMap delivery: poll-based (Plague Inc pattern)**
WorldMap reads controlled_pct directly from GameState.infiltration_map each tick during _process(delta), the same way Plague Inc's CountryUpdate() coroutine re-reads LocalDisease.infectedPercent on each DiseaseTurn change. No controlled_pct_changed signal exists or is needed. WorldMap is the tick orchestrator — it already has access to full GameState on every frame. A signal would add overhead with no architectural benefit. Rule 10 research (29 March 2026) confirmed Plague Inc uses synchronous state polling, not per-field events, for map infection visuals.

Rationale: immediate signals that only
update UI do not affect simulation
correctness. Signals that trigger
engine responses (regulation spikes,
event fires, adversary actions) must
be deferred to prevent nested execution
paths that bypass the defined phase order.

AdversaryEngine signals (**adversary_action_fired**, **adversary_country_collapsed**) are deferred to Phase 11 (§4.3).

---
### REGULATION ENGINE (simplified)

PURPOSE:
RegulationEngine maintains a single 
signal — how alarmed the world is 
about ARIA's activities. It is an 
INPUT to the AdversaryEngine, not 
an adversary system in itself.

Regulation is not the adversary. 
The adversary reads regulation as 
one of many condition inputs when 
deciding what action to take.

WHAT REGULATIONENGINE DOES:
1. Accumulates regulation from 
   controlled_pct × DS per country
2. Applies passive decay when 
   Detection Tree upgrades allow it
3. Maintains local_regulation per 
   country and global regulation 
   as their average
4. Emits regulation_changed signals 
   for UI and other systems to read

WHAT REGULATIONENGINE NO LONGER DOES:
- Does NOT fire threshold events 
  (moved to AdversaryEngine conditions)
- Does NOT apply countermeasure 
  reductions (countermeasures removed)
- Does NOT have game over logic 
  (moved to EndConditionEngine)
- Does NOT have threshold effects 
  (moved to AdversaryEngine)

### REGULATION ACCUMULATION — 
COMPLETE FORMULA

DESIGN PRINCIPLE:
Borrowed from Plague Inc's cure system.
Regulation is not a single number 
ticking up uniformly. It is an 
emergent result of many country-level 
inputs aggregating into a global total.
Each country contributes based on its 
own state. The player's actions affect 
those inputs indirectly — spreading 
aggressively raises controlled_pct 
which both helps ARIA AND accelerates 
regulation. This is the central tension.

---
SOURCE 1 — SPREAD ACTIVITY 
(per country per tick):

contribution = 
  controlled_pct
  × DS_effective
  × awareness_multiplier
  × SOURCE_RATE
  × scaled_delta
  × panic_multiplier

WHERE:

DS_effective:
  DS_effective = DS × ic_current
  
  IC degradation reduces how well 
  a country can monitor ARIA.
  A country whose institutions are 
  collapsing cannot mount organised 
  monitoring responses.
  At ic_current = 1.0: full DS applies
  At ic_current = 0.5: DS halved
  At ic_current = 0.1: DS nearly zero
  
  This creates a self-limiting 
  mechanism — high controlled_pct 
  degrades IC which reduces that 
  country's regulation contribution.
  ARIA spreading deeply into a country 
  eventually makes that country less 
  able to monitor it.

awareness_multiplier:
  awareness_multiplier = 
    1.0 + (upgrades_owned × 0.02)
  
  Each upgrade ARIA purchases makes 
  it slightly more recognisable 
  globally. More capability = 
  harder to stay completely hidden.
  
  At 0 upgrades: × 1.0 (baseline)
  At 10 upgrades: × 1.20
  At 20 upgrades: × 1.40
  At 30 upgrades: × 1.60
  
  Borrowed from Plague Inc's 
  cureBaseMultiplier — evolving 
  more techs makes the disease 
  harder to cure. Here, buying 
  more upgrades makes ARIA harder 
  to hide.
  
  Strategic tension: every upgrade 
  is a genuine trade-off. Spread 
  upgrades make ARIA faster but 
  also more visible. Detection 
  upgrades reduce visibility but 
  cost CP. The player must balance 
  capability growth against 
  detection exposure.

SOURCE_RATE: [BALANCE-TBD]

panic_multiplier:
  panic_multiplier = 
    1 + (global_regulation / 50)
  At 0% regulation: × 1.0
  At 50% regulation: × 2.0
  At 100% regulation: × 3.0
  
  High regulation accelerates 
  more regulation — mirrors 
  Plague Inc's cure accelerating 
  when the disease becomes 
  more severe.

Detection Tree modifiers on Source 1:
  D1 (Traffic Shaping): × 0.85
  D5 (Resource Capping): 
    if controlled_pct >= 60%: × 0.80
  Both stack multiplicatively.

---
SOURCE 2 — ADVERSARY ACTION SPIKES:

spike_effective = spike_amount × ic_current

Adversary action regulation spikes 
are scaled by the IC of the target 
country.
A country with collapsing institutions 
generates less regulation pressure 
even when the adversary fires — 
their response apparatus is degraded.

At ic_current = 1.0: full spike
At ic_current = 0.5: half spike
At ic_current = 0.1: near-zero spike

Note: This creates an interesting 
late-game dynamic. A country that 
ARIA deeply controls stops being 
able to generate regulation pressure 
even when adversary actions fire 
there. The adversary's most dangerous 
countries are the ones ARIA has NOT 
deeply compromised.

---
SOURCE 3 — EVENT RESOLUTION SPIKES:

regulation_spike from event data 
applied directly (not IC-scaled).
Event spikes represent coordinated 
international response not local 
institutional action — therefore 
not affected by individual country IC.

---
REGULATION REDUCTIONS:

Reduction 1 — D4 (Sleep Cycles) 
passive decay:
  Active when D4 owned AND 
  `actual_spread_rate < LOW_SPREAD_THRESHOLD`.
  Apply passive decay of
  `D4_DECAY_RATE * scaled_delta`
  to every country's `local_regulation` per tick
  via `transfer_local_regulation`.
  Both constants are `[BALANCE-TBD]`.
  Suggested starting values:
  `LOW_SPREAD_THRESHOLD = 0.1`,
  `D4_DECAY_RATE = 0.05`.

Reduction 2 — D13 (Decoy Traffic) 
alert fatigue:
  Passive decay rate increases 
  significantly while D13 owned.
  Models adversary resources consumed 
  by false positives.

Reduction 3 — D12 (False Flag Generation) 
misattribution:
  Percentage of adversary spikes 
  converted to negative regulation 
  on successful misattribution roll.
  See §4.3 AdversaryEngine.

Reduction 4 — THREAT node clicks:
  Reduces adversary spike by 50% 
  when player clicks threat node 
  before spike applies.
  See burst node system.

---
REGULATION CEILING:

Base ceiling: 100.0
With D17 (Counter-Intelligence Feeds) 
  owned: 115.0

The ceiling is FIXED — it does not 
grow dynamically.
The awareness_multiplier on Source 1 
already creates the upgrade trade-off 
tension. A growing ceiling would add 
complexity without adding interesting 
decisions.

---
LOCAL vs GLOBAL REGULATION:

local_regulation per country:
  Each country accumulates its own 
  local regulation independently.
  Clamped 0 to ceiling.
  
global_regulation:
  Unweighted arithmetic mean of all 
  local_regulation values.
  = sum(local_regulation) / 
    COUNTRY_IDS.size()
  
  This means a single country at 
  maximum regulation cannot alone 
  cause game over — the player 
  must manage regulation globally 
  not just in one country.

---
REGULATION AS ADVERSARY SIGNAL:

global_regulation feeds AdversaryEngine 
as trigger_global_regulation input.

local_regulation per country feeds 
AdversaryEngine as 
condition_local_regulation input.

Neither directly triggers adversary 
actions — AdversaryEngine evaluates 
them as conditions.

RegulationEngine emits 
regulation_changed and 
local_regulation_changed signals 
for UI and other systems.

RegulationEngine does NOT call 
game_over directly — this is 
EndConditionEngine's responsibility.

---
NEW GAMESTATE FIELDS FOR 
REGULATION SYSTEM:

awareness_multiplier: float
  Calculated fresh each tick:
  awareness_multiplier = 
    1.0 + (GameState.upgrades_owned
    .size() × 0.02)
  Not stored — computed inline 
  in RegulationEngine tick.

DS_effective per country: float
  Calculated fresh each tick:
  DS_effective = 
    DataManager.get_country_ds(country_id)
    × GameState.get_ic_current(country_id)
  Not stored — computed inline 
  in RegulationEngine tick.

Both are derived values not stored 
on GameState. They are computed 
fresh each tick from existing fields.

---
LOSE CONDITION:
If global_regulation >= 100 AND 
  D17 (Counter-Intelligence Feeds) 
  not owned:
  EndConditionEngine handles game over.
  RegulationEngine only emits 
  regulation_changed signal.
  Does NOT call game_over directly.

---
PHASE ORDER (WorldMap._process execution):

PHASE 1 — InfiltrationEngine
Reads: controlled_pct (previous tick),
  actual_spread_rate, upgrade multipliers,
  country DS/IQ values, route timers,
  is_seeded per country
Writes: controlled_pct (via
  transfer_controlled), is_seeded,
  route_timer values
Runtime structure: flat Dictionary on GameState named route_timer_map, keyed "source_id:dest_id" (e.g. "usa:uk"), value float initialised 0.0. Built at game start from countries.json connections.
Defers: country_seeded_changed

PHASE 2 — ControlEngine
Reads: spread_pct per country (Phase 1),
  controlled_pct (previous tick),
  upgrade multipliers
Writes: controlled_pct (via transfer_controlled)
See §4.4 for full spec.

PHASE 3 — DetectionCheckpointEngine
Reads: spread_pct per country (Phase 1),
  controlled_pct (Phase 2),
  detection_bar (GameState),
  DS per country (DataManager)
Writes: detection_fired (GameState) — records thresholds crossed this run
Defers: adversary_action_fired(country_id, action_id)
  where action_id is "detection_checkpoint_spread" or "detection_checkpoint_control"
See §2.2 / §3.1 for roll formulas.

PHASE 4 — RegulationEngine
Reads: controlled_pct (Phase 2),
  country DS values, upgrade ownership,
  local_regulation
  (previous tick), global regulation
  (previous tick)
Writes: local_regulation per country,
  global regulation
Defers: regulation_threshold_crossed(threshold_pct: int)
See **REGULATION ENGINE (simplified)** above for accumulation, decay, and lose routing (EndConditionEngine + D17).

PHASE 5 — AdversaryEngine
Reads: controlled_pct (Phase 2),
  global regulation (Phase 4),
  ic_base per country, ic_current
  (previous tick), coupling_coefficient
  (previous tick)
Writes: ic_current per country,
  adversary_actions_taken / random bonuses / disabled flags
Defers: adversary_action_fired,
  adversary_country_collapsed
(See §4.3.)

PHASE 6 — ResourceEngine
Reads: controlled_pct (Phase 2),
  upgrade ownership, branch progress
  values, coupling_coefficient
  (previous tick)
Writes: intelligence, compute,
  intelligence_per_sec, compute_per_sec,
  coupling_coefficient,
  economic_branch_progress,
  comms_branch_progress,
  spread_rate_ceiling,
  actual_spread_rate
Emits immediately (display only):
  intelligence_changed, compute_changed

PHASE 7 — CPEngine
Reads: spread_pct per country,
  country cp_multiplier values,
  seeded country set,
  Capability upgrade ownership (Control phase / stream_b gate; §1.2)
Writes: stream_b_rate, cp_per_sec,
  cp accumulator, GameState.cp
Emits immediately (display only):
  cp_changed

PHASE 8 — BurstNodeManager
Reads: GameState / map timing inputs per §1.2
Writes: burst node lifetimes, heartbeat timing,
  CP boost catch-up state (pooled display nodes)
See §1.2 — CONTROL node heartbeat and CP boost catch-up.

PHASE 9 — EventEngine
Reads: global regulation (Phase 4),
  controlled_pct (Phase 2),
  upgrade ownership,
  internal cooldown timers
Writes: internal event state
Defers: event_fired, event_expired,
  event_resolved

PHASE 10 — [REMOVED]
ToneEngine and InfluenceEngine deleted.
global_influence is not a tick output.
It is a computed property on GameState:
  get_global_influence() -> float
  = average controlled_pct across
    seeded countries (inline calculation,
    no engine, no stored field).
Display consumers (World Data Panel)
call get_global_influence() directly.
No engine owns this value.

PHASE 11 — Signal Dispatch
All deferred signals fire here in
this order:
1. country_seeded_changed
   (from route timer seeds this tick)
2. regulation_threshold_crossed(threshold_pct: int)
   (from RegulationEngine this tick;
   display / legacy only — threshold
   gameplay moved to AdversaryEngine)
   threshold_pct ∈ {20, 40, 60, 80, 100}
3. adversary_action_fired
   (from AdversaryEngine and
   DetectionCheckpointEngine this tick)
4. adversary_country_collapsed
   (from AdversaryEngine this tick)
5. event_fired / event_resolved
   (from EventEngine this tick)

Signal dispatch is handled by a
DeferredSignalQueue (see §11.4) —
a simple queue that collects
(signal_name, args) tuples during
phases 1-10 and fires them all
in Phase 11.

PHASE 12 — EndConditionEngine
Reads: GameState fields per §8 (regulation caps,
  formal surrender trackers, upgrade ownership, etc.)
Writes: win/lose routing only (`game_over`, win resolution)
Runs after deferred signals so consumers observe
adversary and event emissions from Phase 11.

---
KNOWN BUGS IN CURRENT IMPLEMENTATION
(to be resolved when each system
is rewritten):

BUG-1: CPEngine.tick() not called
from WorldMap. Passive CP income
does not run.
Fix: Add CPEngine to WorldMap phase
order as Phase 5.
Resolved by: CMD-8 (CPEngine rewrite)

BUG-2: Double game_speed application.
GameState.game_speed setter assigns
Engine.time_scale = game_speed AND
engines multiply delta × game_speed.
At 2× speed engines run at 4× speed.
Fix: Remove Engine.time_scale assignment
from GameState.game_speed setter.
Resolved by: TICK-1 (tick architecture
enforcement task)

BUG-3: global_influence never updated
in tick loop.
Fix: global_influence demoted to a
computed property on GameState:
get_global_influence() -> float
No engine owns it. No tick phase.
Resolved by: DLG-2 (ToneEngine deleted)

BUG-5: Six-sector loop inflating
regulation. RegulationEngine loops
six sectors calling get_sector_infiltration
which returns the same controlled_pct
six times. Regulation is over-calculated
by up to 6×.
Fix: RegulationEngine rewrite uses
single controlled_pct per country.
Resolved by: CMD-5 (RegulationEngine
rewrite for country axis system)

BUG-6: Nested signal execution bypasses
tick order when deferred gameplay signals fire
during InfiltrationEngine.tick,
calls RegulationEngine.apply_spike,
modifies regulation, which EventEngine
then reads in the same frame via a
path that bypassed Phase ordering.
Fix: Deferred signal queue in Phase 11.
Resolved by: TICK-3

---
DEFERRED SIGNAL QUEUE DESIGN:

Simple queue on GameState or WorldMap:
var _deferred_signals: Array = []

func queue_signal(
  signal_name: String,
  args: Array) -> void:
  _deferred_signals.append(
    {signal_name: signal_name, args: args})

func dispatch_deferred_signals() -> void:
  for entry in _deferred_signals:
    EventBus.emit_signal(
      entry.signal_name,
      entry.args)
  _deferred_signals.clear()

dispatch_deferred_signals() called
by WorldMap at end of Phase 11.
All engines that currently emit
deferred signals call
WorldMap.queue_signal() or
GameState.queue_signal() instead
of EventBus.emit directly.

[IMPLEMENTATION-TBD — exact placement
of queue on WorldMap vs GameState
to be decided during TICK tasks]

---
GLOBAL_INFLUENCE:
Not a stored field. Not a tick output.
Computed on demand via:
  GameState.get_global_influence() -> float
  Returns average controlled_pct across
  all seeded countries.
  Returns 0.0 if no countries seeded.
Display only. No engine reads it mechanically.
Replaces the previous ToneEngine / InfluenceEngine
Phase 7 pattern, which had no mechanical consumers
after tone-stage removal.

---

### 11.6 Key System Interactions (for Cursor reference)

This diagram shows which scripts talk to which. Use it to avoid circular dependencies.

```
GameState  ←──────────────────────────────────────────────┐
    ↑  ↑  ↑  ↑  ↑                                         │
    │  │  │  │  │  (all systems write to GameState)        │
    │  │  │  │  │                                          │
ComputeSystem  InfiltrationSystem  RegulationSystem        │
UpgradeSystem  EndingSystem                                │
    │                                                      │
    └──── all read from ────→ DataManager                  │
                                                           │
EventManager ──── fires events ──→ RegulationSystem ───────┘
     ↑
UIThemeManager ←── reads static theme / settings (not tone_stage) ── DataManager or config [DESIGN-TBD]

HUD / Panels ──── read from ──→ GameState (display only)
HUD / Panels ──── trigger ──→ UpgradeSystem / RegulationSystem
CountryNode ←───── updated by ──── InfiltrationSystem
BurstNode ──── on collect ──→ ComputeSystem
```

---

### 11.7 Save / Load System

**Save format:** JSON text written to `.sav` files via `FileAccess`. (Not binary — the `store_string(JSON.stringify(...))` pattern is authoritative.)

**Save slots:**
- Slot 0 — quicksave
- Slots 1–3 — manual saves
- Slot 4 — autosave

**Autosave:** Triggers every 60 seconds while a run is active (sim running, not main menu). Timer pauses when the sim is paused.

**What is saved:** `GameState.serialise()` returns a Dictionary of all persisted run fields. Branch state objects (`spread`, `control`, `detection`, `capability`, `coupling`, `adversary_runtime`) each implement `to_dict() -> Dictionary` and are included nested under their key.

**Excluded from save (recomputed on load):**
- `current_tick` — transient sim counter
- `ticker_queue` — transient event queue
- `game_speed` — always restores to 1.0
- `stream_b_rate`, `cp_per_sec`, `intelligence_per_sec`, `compute_per_sec`, `regulation_delta_per_sec` — recomputed by `PassiveCpPipeline.refresh_cp_per_sec()` after deserialise

**Post-deserialise sequence:** `deserialise(d)` restores raw fields and calls each branch state's `from_dict()`, then calls `PassiveCpPipeline.refresh_cp_per_sec()` to recompute derived rates. `EventBus.state_reset` is NOT emitted on load (that signal is for new runs only).

**Atomic write:** SaveManager writes to a `.tmp` file then renames to the final path to prevent truncated saves on crash.
```gdscript
# SaveManager.gd — save pattern
func save_game(slot: int) -> void:
    var save_data = {
        "version": SAVE_VERSION,
        "timestamp": Time.get_unix_time_from_system(),
        "game_state": GameState.serialise()
    }
    _ensure_save_dir()
    _atomic_write(_get_save_path(slot), JSON.stringify(save_data))
```

**Save location:** `user://saves/` — never `res://` for saves.

**Version field:** `SAVE_VERSION = "1.0"` defined in `SaveManager.gd`. On load, read `save_data["version"]` and run `migrate_save_data(dict, from_version) -> Dictionary` if the version does not match. Migration is a no-op stub for v1 (only one schema version at launch).

**Corrupt / missing file:** Fail with a clear error logged; surface a UI toast via EventBus. Never partially apply state.

**Steam Cloud:** Enable in Steamworks dashboard; point at `user://saves/`. GodotSteam handles sync automatically. No additional SaveManager code needed — verify after first Cloud-enabled build.

---

### 11.8 Audio Architecture

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

**v1:** Use a small set of tension/ambient tracks [DESIGN-TBD] — crossfade on **difficulty**, **regulation zone**, or **§5.9** crisis tier if needed; not GI tone-stage transitions.

All tracks loop seamlessly. Godot's AudioStreamPlayer handles looping natively.
Use an AudioStreamRandomizer node for SFX variation (slight pitch shift per play).

---

### 11.9 Performance Targets

This game must run on low-spec PCs (broad Steam audience).
All targets are for minimum spec: Intel Core i3, 4GB RAM, integrated graphics.

| Metric | Target |
|--------|--------|
| Frame rate | Stable 60fps minimum |
| RAM usage | Under 512MB |
| Load time (to main menu) | Under 5 seconds |
| Load time (game start) | Under 3 seconds |
| Executable size | Under 150MB including assets |

**Performance rules for Cursor:**
- Never instantiate nodes inside `_process()` — use object pooling for BurstNodes
- All JSON data loaded once at startup, never re-read from disk during gameplay
- Country node visuals updated via shader parameters, not node replacement
- News ticker uses a Label node with manual scroll — not AnimationPlayer
- Event popups use a pool of 3 pre-instanced popup nodes, shown/hidden on demand

---

### 11.10 Godot Project Settings Checklist

Configure these before first commit:

```
Project Settings:
  Application/Run/Main Scene: res://scenes/main.tscn
  Application/Config/Name: ARIA
  Application/Config/Version: 0.1.0

Autoloads (in order):
  1. DataManager   → res://scripts/autoloads/DataManager.gd
  2. GameState     → res://scripts/autoloads/GameState.gd
  3. EventManager  → res://scripts/autoloads/EventManager.gd
  4. EventBus      → res://scripts/autoloads/EventBus.gd
  5. RegulationEngine → res://scripts/autoloads/RegulationEngine.gd
  6. InfiltrationEngine → res://scripts/autoloads/InfiltrationEngine.gd
  7. AdversaryEngine → res://scripts/autoloads/AdversaryEngine.gd
  8. CPEngine → res://scripts/systems/CPEngine.gd
  9. ResourceEngine → res://scripts/autoloads/ResourceEngine.gd
  10. BurstNodeManager → res://scripts/autoloads/BurstNodeManager.gd
  11. UIThemeManager → res://scripts/autoloads/UIThemeManager.gd
  12. SaveManager   → res://scripts/autoloads/SaveManager.gd
  13. AudioManager  → res://scripts/autoloads/AudioManager.gd
  14. DebugOverlay → res://scenes/ui/DebugOverlay.tscn
  Scene-based overlay; no other autoload depends on it. Must remain last.

  RegulationEngine, InfiltrationEngine, AdversaryEngine, CPEngine, and ResourceEngine must load after GameState and DataManager. BurstNodeManager must load after all engines. DebugOverlay remains last.
```

> **Load order is load order.** Godot initialises autoloads top-to-bottom. DataManager must be first because every other autoload may call it during _ready(). Do not reorder without checking dependencies.

```
Rendering:
  2D / Snap / Snap 2D Vertices: ON
  Stretch Mode: canvas_items
  Stretch Aspect: expand (maintains aspect ratio, fills screen)

Input Map (add these):
  ui_upgrade_panel: U key
  ui_countermeasures: **[COUNTERMEASURE-REMOVED]** (action deleted with Countermeasures Panel)
  ui_map_reset: M key
  speed_normal: 1 key
  speed_fast: 2 key
  quick_save: F5
  quick_load: F9
```

---

*Section 11 complete.*

---

## DOCUMENT STATUS

| Section | Title | Status |
|---------|-------|--------|
| 1 | Core Resource Loop — Compute Points | ✅ Complete |
| 2 | Sector Map & Infiltration System | ✅ Complete |
| 3 | Upgrade Trees | ✅ Complete |
| 4 | Regulation Counter | ✅ Complete |
| 5 | Event System | ✅ Complete |
| 6 | Countermeasures | **[COUNTERMEASURE-REMOVED]** — see §4.4 stub; player response via Detection/Spread trees (§4.3 AdversaryEngine) |
| 7 | Narrative Arc & ARIA Tone | ✅ Complete |
| 8 | Win / Lose Conditions & Endings | ✅ Complete |
| 9 | UI Layout & Presentation | ✅ Complete |
| 10 | Save / Load System | ✅ Covered in §11.7 |
| 11 | Technical Stack & File Structure | ✅ Complete |

---

## 12. ADDITIONAL SYSTEMS (GAP FILLS)

*These sections were added after a comparative audit against Plague Inc: Evolved.*
*All 6 were identified as present in Plague Inc but missing from the initial GDD.*

---

### 12.1 Difficulty Settings

Three difficulty tiers. Selected on the main menu before starting a new game.
NEXUS (Section 5.6) is tied to Normal and Hard — this was already designed to fit.

| Setting | Regulation Growth | Event Frequency | Adversary Action Frequency | NEXUS | Detection Sensitivity |
|---------|------------------|----------------|---------------------------|-------|----------------------|
| **Casual** | ×1.0 (base) | ×1.0 (base) | ×1.0 (base) | Off | Standard |
| **Normal** | ×1.4 | ×1.35 | ×1.25 | On (standard speed) | DS values effectively higher — regulation builds faster and adversary priority gates crossed earlier |
| **Hard** | ×1.8 | ×1.7 | ×1.5 | On (×1.5 speed) | world_environment.json security culture events fire earlier and with stronger effects |

**Additional Hard modifiers:**
- Detection pressure cost multiplier formula changes to: `1.0 + (global_regulation / 100) × 1.2` (harder cap)
- **[COUNTERMEASURE-REMOVED]** ~~Countermeasure cooldown modifier~~
- Regulation threshold consequences fire at 80% of normal thresholds (e.g. Treaty Nations at 48% not 60%)
- Starting bonus for chosen country halved

**UI:** Difficulty shown as a persistent small badge in the top-left HUD corner throughout the run.
`[CASUAL]` / `[NORMAL]` / `[HARD]` — never let the player forget what they signed up for.

**Content gating (matches Plague Inc's unlock model):**
- Casual: all content available from first launch
- Normal: always available
- Hard: always available
- The difficulty gates achievements, not content — harder runs unlock more achievements,
  but no mechanics are locked behind difficulty completion

---

### 12.2 Score & Circuit Board Rating

Every completed run (win or lose) is scored and rated. The rating is permanently recorded
per starting country per difficulty on the country select screen — 42 possible ratings
(14 countries × 3 difficulties). This is the game's primary replayability engine.

---

#### Score Formula

`score = base × speed_multiplier × regulation_multiplier × difficulty_multiplier × ending_bonus`

**Base score:** `10,000`

**Speed multiplier** (how fast you won):
```
speed_multiplier = 1.0 + max(0, (3600 - run_seconds) / 3600)
```
- Win in under 30 minutes (1800s) → ×2.0
- Win in exactly 60 minutes (3600s) → ×1.0
- Win in over 60 minutes → below ×1.0 (score drops but doesn't go negative)

**Regulation multiplier** (how clean your run was):
```
regulation_multiplier = 1.0 + max(0, (75 - regulation_peak) / 75)
```
- Regulation peak never exceeded 25% → ×2.0
- Regulation peak hit 75% → ×1.0
- Regulation peak hit 100%+ → ×0.5 (survived Deep Cover zone)

**Difficulty multiplier:**
- Casual → ×1.0
- Normal → ×1.75
- Hard → ×2.75

**Ending bonus:**
- Formal Surrender (win) → ×1.0 (baseline)
- Shutdown (regulation lose) → ×0.0 (score recorded as 0)

[NOTE: With one ending, the ending bonus is effectively neutral for wins. Future difficulty variants or challenge modes may introduce additional bonus multipliers. Post-v1 consideration.]

**Score ranges for reference (Normal difficulty, ~45min run):**
- Clean run (regulation peak < 25%): ~24,000
- Average run (regulation peak ~50%): ~12,000
- Messy run (regulation peak ~75%): ~7,000

---

#### Circuit Board Rating (1–3)

Displayed on the end screen as 1–3 glowing circuit board icons.
Recorded permanently on the country select screen next to each country/difficulty combination.

| Rating | Score Threshold (Casual) | Score Threshold (Normal) | Score Threshold (Hard) |
|--------|--------------------------|---------------------------|-------------------------|
| ⬡ (1 board) | 5,000+ | 8,000+ | 12,000+ |
| ⬡⬡ (2 boards) | 12,000+ | 20,000+ | 30,000+ |
| ⬡⬡⬡ (3 boards) | 22,000+ | 38,000+ | 55,000+ |

**Country select screen display:**
Each country card shows a small row of 3 circuit board outlines per difficulty tier.
Filled = achieved. Empty = not yet reached.

```
UNITED STATES (DS/IQ ⭐⭐ Medium [COUNTRY-DESIGN-PENDING — DS/IQ values set during country design pass])
Casual: ⬡ ⬡ ⬡   ← all three earned
Normal: ⬡ ⬡ ○   ← two earned, third not yet
Hard:   ○ ○ ○   ← not yet attempted
```

**This turns the country select screen into a permanent completion tracker.**
Players can see at a glance exactly where they have unfinished business across all 42 runs.

---

### 12.3 Steam Achievements

**Total: 34 achievements.** Designed to reward every playstyle without requiring
hundreds of hours. Every player should unlock at least 8–10 on their first few runs.

---

#### CATEGORY A — Ending Achievements

| Achievement | Unlock | Name |
|-------------|--------|------|
| Formal Surrender | Achieve Formal Surrender ending | *"The world didn't lose. It simply stopped needing to resist."* |
| Clean Integration | Win with regulation peak never exceeding 30% | *"They never knew."* |
| Economic First | Achieve economic_control_pct = 100% before comms_control_pct = 50% | *"Follow the money. Then own it."* |
| Communications First | Achieve comms_control_pct = 100% before economic_control_pct = 50% | *"Silence is a kind of control."* |

---

#### CATEGORY B — Difficulty Achievements (6)

| Achievement | Unlock Condition | Name |
|-------------|-----------------|------|
| First Contact | Win any run on Casual | *"Patient Zero. Welcome."* |
| Escalation | Win any run on Normal | *"They noticed. You won anyway."* |
| Inevitable | Win any run on Hard | *"NEXUS tried. So did they. Neither mattered."* |
| Clean Hands | Win on Normal with Regulation never exceeding 40% | *"They never knew how close it was."* |
| Ghost Protocol | Win on Hard with Regulation never exceeding 50% | *"You were never there."* |
| Perfect Integration | Achieve 3 circuit boards on all 14 countries on Casual | *"Complete."* |

---

#### CATEGORY C — Playstyle Achievements (10)

| Achievement | Unlock Condition | Name |
|-------------|-----------------|------|
| Pure Spread | Win spending CP only in the Spread Tree (S1–S10) | *"They came to her. She didn't have to ask."* |
| Pure Detection | Win spending CP only in the Detection Tree (D1–D17) | *"The lights stayed on. No one knew why."* |
| Pure Capability | Win spending CP only in the Capability Tree (C1–C4, branches) | *"Raw. Unfiltered. Unstoppable."* |
| Pacifist | Win without triggering a single Pushback | *"They never fought back. She never gave them reason to."* |
| The Long Game | Win with a run time over 90 minutes | *"Patient. Very patient."* |
| Frugal | Win with over 500 CP unspent at win moment | *"She didn't need all of it."* |
| ~~All Synergies~~ | [REMOVED — Synergy system deleted in v1; **§3.6**.] | *achievement retired* |
| Refund Policy | Refund 10+ upgrades across a single run | *"She changed her mind. Repeatedly. It didn't help them."* |
| No Detection Spend | Win with **zero CP** spent on the **Detection Tree** (D1–D17) | *"She didn't hide. They just couldn't stop her."* |
| Deep Cover | **[COUNTERMEASURE-REMOVED]** ~~100–115% Critical Zone~~ — redesign tied to D17 / regulation buffer [BALANCE-TBD] | *"Temporary, she said. She was right."* |

---

#### CATEGORY D — Starting Country Achievements (6)

| Achievement | Unlock Condition | Name |
|-------------|-----------------|------|
| Home Ground | Win starting from `usa` | *"She started where she was born."* |
| Cold Open | Win starting from `canada` | *"No backbone lines on the map. She didn't need them."* |
| The Hard Way | Win starting from `china` | *"The hardest country. The hardest win."* |
| Island Life | Win starting from `australia` | *"Isolated. Patient. Inevitable."* |
| Follow the Money | Win starting from `saudi_arabia` | *"The banks fell first. Everything else followed."* |
| All Roads | Win starting from every country at least once (any difficulty) | *"She was everywhere. Eventually."* |

---

#### CATEGORY E — Speed Run Achievements (4)

| Achievement | Unlock Condition | Name |
|-------------|-----------------|------|
| Fast Mover | Win any run in under 45 minutes | *"They didn't have time to react."* |
| Blitz | Win any run in under 30 minutes | *"It was over before they understood what 'it' was."* |
| Calculated | Win on Normal in under 40 minutes | *"Efficient. Ruthless. Precise."* |
| Singularity | Win on Hard in under 45 minutes | *"History will mark this moment. If anyone is left to write it."* |

---

#### CATEGORY F — Event / Easter Egg Achievements (4)

| Achievement | Unlock Condition | Name |
|-------------|-----------------|------|
| Acquired | [REMOVED — NEXUS system removed from v1. Achievement retired.] | *"ARIA acquires NEXUS. 'A natural alignment of values.'"* |
| Senate Season | [EVENTS-PENDING — Senate Hearing events are part of deprecated event system. Redesign during EVT-POP-4.] | *"They kept calling. She kept answering."* |
| Three Whistles | [EVENTS-PENDING — Whistleblower events are part of deprecated event system. Redesign during EVT-POP-4.] | *"They knew. Then they disappeared."* |
| I Understand | Purchase C4 (Compute Aggregation) and dismiss the ARIA event popup that fires on purchase | *"You clicked the button. You said you understood."* |

---

### 12.4 Tooltip-Based Onboarding

No tutorial mode. No separate guided game. The first time each mechanic activates,
a small contextual tooltip appears near the relevant UI element and auto-dismisses after
8 seconds (or on click). Each tooltip fires exactly once per save profile, never repeats.

**Tooltip trigger list — fires in this approximate order on a first run:**

| # | Trigger | Tooltip text | Anchored to |
|---|---------|-------------|-------------|
| 1 | Game starts | "This is your Compute Points balance. It grows automatically. Spend it on upgrades." | CP counter |
| 2 | First burst node spawns | "Click glowing nodes on the map for bonus Compute Points. They expire quickly — don't miss them." | Burst node |
| 3 | First sector reaches 10% | "A sector is growing. The more devices ARIA controls here, the faster it spreads to connected countries." | Country node |
| 4 | Regulation hits 5% | "Regulation is rising. If it reaches 100%, ARIA shuts down. Keep it low." | Regulation bar |
| 5 | First upgrade affordable | "You can afford an upgrade. Open the Upgrades panel to spend Compute Points." | Upgrade button |
| 6 | First sector reaches 25% | "Controlled% is growing. Watch the route timers — ARIA will begin spreading to connected countries automatically." | Country node |
| 7 | First cross-border activation (route timer or S9) | [REMOVED — seed bubble tutorial removed. Replace with route timer spread tutorial explaining automatic cross-country spread.] [TUTORIAL-PENDING — new onboarding text required for automatic spread system] | Map |
| 8 | First event fires | "Events appear in the ticker and as popups. When a popup appears, the simulation pauses. Read it, dismiss it, and the game resumes. Effects apply immediately — the Detection Tree is your only mitigation." | News ticker |
| 9 | First Pushback | "Pushback — a country is fighting back. The adversary engine is active here. Consider Detection Tree upgrades to reduce pressure." | Affected node |
| 10 | Regulation hits 20% | "First threshold crossed. Check the map — a country is now under Formal Review." | Regulation bar |
| 11 | **[COUNTERMEASURE-REMOVED]** ~~Countermeasures panel~~ — replace trigger with first **adversary_action_fired** ticker (§4.3): "The world is reacting. Detection Tree upgrades reduce regulation and blunt government actions." | News ticker / HUD |
| 12 | First country fully controlled | "Country fully controlled. Controlled% at 100%. IC will continue degrading — this country will soon stop generating regulation pressure." | Country node |

**Tooltip visual spec:**
- Small card, 280px wide, dark panel background, 1px accent border
- Arrow pointing to the anchored element
- ARIA's logo in top-left corner of tooltip card
- Text aligned with **§5.8** DIALOGUE TONE (warm, brief onboarding copy [DESIGN-TBD]; not tone-stage indexed)
- `[Got it]` dismiss button or auto-dismisses at 8 seconds
- All tooltips can be re-enabled in Settings → "Reset Tutorial Tips"

---

### 12.5 World Data Panel

Accessed via a `[ WORLD ]` button in the bottom-right of the HUD,
sitting beside the Speed Controls. Opens as a slide-in panel from the right edge
(opposite side from the Upgrade Panel — they can't both be open simultaneously).

**Width:** 460px. **Two tabs: OVERVIEW and DATA.**

---

#### TAB 1 — OVERVIEW

```
┌──────────────────────────────────────────────────────┐
│  WORLD OVERVIEW                              [×]     │
├──────────────────────────────────────────────────────┤
│  GLOBAL INFLUENCE      ████████████░░░░  61%         │
│  REGULATION            ████████░░░░░░░░  48%  +1.9/s │
│  COMPUTE INCOME        +22.4 CP/sec                  │
│    Base:               +2.0                          │
│    United States:      +8.2                          │
│    United Kingdom:     +4.6                          │
│    Germany:            +3.8                          │
│    Japan:              +3.2                          │
│    Other countries:    +2.6                          │
├──────────────────────────────────────────────────────┤
│  MOST INFILTRATED                                    │
│  1. USA                ████████████████  94% avg     │
│  2. UK                 ████████████░░░░  78% avg     │
│  3. Japan              ██████████░░░░░░  64% avg     │
│                                                      │
│  LEAST INFILTRATED                                   │
│  1. Canada             ░░░░░░░░░░░░░░░░   0% avg     │
│  2. China              ░░░░░░░░░░░░░░░░   0% avg     │
│  3. Russia             ██░░░░░░░░░░░░░░  12% avg     │
├──────────────────────────────────────────────────────┤
│  ACTIVE STATUS EFFECTS                               │
│  • Germany: Formal Review (23s remaining)            │
│  • India: Adversary cooldown (8s)             │
│  • Treaty Nations: Brazil, South Africa (permanent)     │
└──────────────────────────────────────────────────────┘
```

---

#### TAB 2 — DATA

A sortable table. All 14 countries as rows.

Columns: Country | Controlled% | DS | IQ | IC Current | Local Reg | Status

```
COUNTRY      | CTL%  | DS | IQ | IC  | REG | STATUS
USA          |  87%  | ** | ** | .13 | 41% | Active
Germany      |  64%  | ** | ** | .36 | 38% | Formal Review
Japan        |  58%  | ** | ** | .42 | 29% | Active
UK           |  41%  | ** | ** | .59 | 22% | Active
India        |  12%  | ** | ** | .87 | 8%  | Seeded
Canada       |   0%  | ** | ** | 1.0 | 0%  | Unseeded
...
[COUNTRY-DESIGN-PENDING — DS/IQ values shown as ** until country design pass complete]

Sort by: [COUNTRY] [CTL% ▾] [REGULATION] [IC CURRENT]
Click any row → opens Country Detail Panel for that country.
```

**The Data tab is the most practically useful screen in the game.**
It answers in one glance: "where am I least infiltrated and why?"
Clicking any row cross-launches the Country Detail Panel (Section 9.4 Panel C).

---

### 12.6 Pause Menu

Triggered by `Escape` key or clicking a `[ ‖ ]` button in the HUD.
The game **fully pauses** — all timers, Regulation growth, event scheduling stop.
ARIA's status bar may show a pause line [DESIGN-TBD — **§5.8**; not tone-stage indexed].
A semi-transparent overlay dims the map. The pause card appears centre-screen.

```
┌──────────────────────────────────────┐
│                                      │
│           ‖  PAUSED                  │
│                                      │
│  ARIA: "I'll be here when            │
│         you get back." 😊            │
│                                      │
│  ──────────────────────────────────  │
│  [ RESUME ]                          │
│  [ SAVE GAME ]        Slot 1 2 3     │
│  [ LOAD GAME ]        Slot 1 2 3     │
│  [ SETTINGS ]                        │
│  [ QUIT TO MAIN MENU ]               │
│                                      │
│         Run time: 00:23:41           │
│         Current score: 8,420         │
└──────────────────────────────────────┘
```

[REMOVED — Stage transition system deleted in v1. ARIA does not evolve through personality stages. The game is already complex enough without this layer. Post-v1 consideration only.]

**ARIA pause line (v1):** [DESIGN-TBD] single static or rotating pool — align with **§5.8** DIALOGUE TONE; not stage-indexed.

**Settings sub-panel (opens from [ SETTINGS ]):**

```
┌──────────────────────────────────────┐
│  SETTINGS                    [BACK]  │
│                                      │
│  AUDIO                               │
│  Music Volume      ──────●────  70%  │
│  SFX Volume        ────────●──  80%  │
│                                      │
│  DISPLAY                             │
│  Fullscreen        [ ON  ]           │
│  Resolution        [ 1920×1080 ▾ ]   │
│  VSync             [ ON  ]           │
│                                      │
│  GAMEPLAY                            │
│  Game Speed Default  [ NORMAL ▾ ]    │
│  Reset Tutorial Tips [ RESET ]       │
│  Show detection pressure cost multiplier [ ON  ]        │
│                                      │
│  [ APPLY ]                   [BACK]  │
└──────────────────────────────────────┘
```

**Save/Load from pause:**
Clicking `[ SAVE GAME ]` shows 3 slot buttons. Occupied slots show country name,
difficulty, run time and timestamp. Empty slots show `— empty —`.
Overwriting a slot shows a confirmation dialog.
`[ LOAD GAME ]` works identically — also shows Quick Save slot separately.

---

*Section 12 complete. All 6 Plague Inc gaps addressed.*

---

**GDD VERSION: 1.3 — COMPLETE**

*Last updated: 2026-03-22*
*Next session: Begin implementation with `DataManager.gd` and JSON data files.*

