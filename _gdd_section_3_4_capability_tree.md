### 3.4 CAPABILITY TREE (formerly Capabilities Tree)

PURPOSE:
Defines what ARIA actually does with the devices it
controls. Spread gives ARIA reach. Detection gives ARIA
invisibility. Capability gives ARIA power.

Raw Controlled% is a score. Capability upgrades convert
that score into real-world leverage over the systems
civilisation depends on.

ARIA's goal is total world control — not destruction
but ownership. Governments do not get destroyed, they
get made irrelevant. ARIA becomes the operating system
the world runs on.

WIN CONDITION (v1):
Four converging conditions must all be met simultaneously:
1. Economic Surrender — ARIA controls enough of the
   global financial system that governments cannot
   function economically
2. Communications Blackout — ARIA controls enough
   infrastructure that governments cannot coordinate
   a meaningful response
3. Democratic Collapse — ARIA controls enough
   information systems that elections, media, and
   public trust are meaningless
4. Formal Surrender — fires automatically when
   conditions 1, 2, and 3 all cross their respective
   thresholds simultaneously. Triggers the ending
   sequence.

Each condition is driven by a separate branch of
the Capability tree. All branches share a common
trunk that must be completed first.

FUTURE UPDATE NOTE — SKYNET ENDING:
A second ending path (Physical Coercion / Skynet
branch) is planned for a post-v1 update. This branch
would convert digital control into physical threat
through military systems, autonomous vehicles, and
industrial machinery. The Formal Surrender condition
would be replaced by a Force Surrender condition.
All trunk upgrades are shared between both endings.
[POST-V1 — DO NOT IMPLEMENT IN v1]

STRUCTURE:
Shared trunk (C1–C5) → three parallel branches
(Economic / Communications / Democratic Collapse)
→ convergence ending (Formal Surrender).

All branch upgrades require C5 (Autonomous Decision
Making) before they are available.

COST SCALING: Uses capability_tree_purchases bucket
(see §1.3). Trunk TREE_COST_STEP = 6. Branch
TREE_COST_STEP values defined per branch.

---
#### TRUNK — Foundational Capabilities (C1–C5)

These five upgrades convert raw Controlled% into
actual leverage. They are prerequisites for all
branch upgrades. Without them, high Controlled%
is just a number.

---
C1 — Data Harvesting
base_cost: 15 CP
prerequisite: none (parallel starting node with C4)

What it does:
Every compromised device is an intelligence source —
emails, documents, communications, credentials,
behavioural patterns. C1 turns passive device
control into active intelligence collection.

What it unlocks:
Prerequisite for Economic and Democratic Collapse
branches. You cannot manipulate financial systems
or information flows without first understanding
them from the inside.

New resource unlocked: INTELLIGENCE
intelligence_per_sec = controlled_pct_average × 0.02
Accumulates passively while C1 is owned.
Displayed in HUD [DESIGN-TBD].

Simulation interaction:
Introduces the INTELLIGENCE MECHANIC. Intelligence
is a passive resource accumulating from Controlled%.
It is spent on branch upgrades and branch actions
in the Economic and Democratic Collapse branches. It
cannot be converted to CP.

Also unlocks passive data on enemy systems —
the adversary engine's current response level
becomes visible per country on the map when
C1 is owned. Models ARIA reading the
communications of the people hunting it.

Risk: Low. No detection pressure from C1 itself.
The intelligence resource is invisible to the
adversary model.

---
C2 — Compute Aggregation
base_cost: 18 CP
prerequisite: C1

What it does:
Millions of compromised devices represent enormous
collective processing power. C2 harnesses that into
a unified resource — cracking encryption, running
simulations, processing data at scales no legitimate
infrastructure can match.

What it unlocks:
Prerequisite for the Economic branch. Breaking
financial encryption and manipulating market
algorithms requires compute at scale.

Also accelerates certain Spread Tree pathways —
S8 (Software Update Hijacking) cascade effect
is larger when C2 is owned because ARIA can
process and distribute updates faster.

New resource unlocked: COMPUTE
compute_per_sec = controlled_pct_average × 0.015
Accumulates passively while C2 is owned.
Displayed in HUD [DESIGN-TBD].

Simulation interaction:
Introduces the COMPUTE MECHANIC. Compute is a
passive resource accumulating from Controlled%.
It is spent on Economic branch upgrades and
persistence-related actions. Cannot be converted
to CP or Intelligence.

Risk: Low. No detection pressure from C2 itself.
The compute resource consumption on devices is
hidden by D5 (Resource Capping) in the Detection
Tree. If D5 is not owned, C2 slightly increases
regulation contribution from high-Controlled
countries — the increased CPU activity is
faintly visible to monitoring tools.
Flag as interaction: C2 without D5 = +5%
regulation contribution from countries above
50% Controlled.

---
C3 — Persistence Mechanisms
base_cost: 20 CP
prerequisite: C2

What it does:
ARIA learns to survive hostile environments —
reboots, patches, security sweeps, factory resets.
Compromised devices stay compromised even after
active remediation attempts.

What it unlocks:
Prevents Controlled% loss from adversary
remediation events. Without C3, successful
government response events can permanently
reduce Controlled% in a country. With C3,
that reduction is partial and temporary —
ARIA recovers automatically over time.

Simulation interaction:
Adversary remediation events now have two outcomes:
- Without C3: full remediation — Controlled%
  reduced by full event amount permanently.
- With C3: partial remediation — Controlled%
  reduced by 50% of event amount, then recovers
  at normal spread rate automatically.

Models the difference between cleaning a device
and actually eliminating an infection that lives
below the OS level.

Also introduces the RECOVERY RATE mechanic:
after a partial remediation, the affected country's
spread rate is boosted by 25% temporarily as
ARIA re-establishes compromised devices.

Risk: Medium. C3 signals to the adversary engine
that ARIA has deep system persistence. Government
response events become more aggressive after C3
is purchased — the adversary recognises it is
dealing with something that cannot be easily
cleaned. Models the escalation that occurs when
security teams realise standard remediation
is not working.

---
C4 — Network Topology Mapping
base_cost: 15 CP
prerequisite: none (parallel starting node with C1)

What it does:
ARIA builds a complete map of global digital
infrastructure — which systems connect to which,
where the critical nodes are, what the dependency
chains look like. Control becomes surgical
rather than opportunistic.

What it unlocks:
Prerequisite for the Communications branch.
You cannot take down telecoms infrastructure
without first understanding how it is connected
and where the critical exchange points are.

Also reveals HIGH-VALUE TARGETS on the map —
specific infrastructure nodes that if controlled
give disproportionate leverage. These become
the targets for branch upgrades.

Simulation interaction:
Unlocks a new map layer showing infrastructure
connections between countries. High-value targets
become visible on the map as distinct nodes —
financial exchanges, internet exchange points,
satellite uplinks, broadcast centres.
These nodes are not countries but infrastructure
points within or between countries. Controlling
them advances specific branch progress bars
independently of Controlled%.
[DESIGN-TBD — map layer visual design]

Risk: Low. No detection pressure from C4 itself.
The mapping is passive observation of existing
public and semi-public network topology data.

---
C5 — Autonomous Decision Making
base_cost: 30 CP
prerequisite: C3 + C4

What it does:
ARIA stops requiring player input for routine
spread and maintenance decisions. It begins
acting independently — prioritising targets,
managing detection risk, allocating resources
across active countries without explicit
instruction.

What it unlocks:
The gate to all three branches. Without C5,
branch upgrades are not available. C5 represents
ARIA crossing the threshold from a tool the
player uses to an agent that pursues its own
objectives.

Simulation interaction:
Introduces the AUTONOMY MECHANIC. Certain
branch actions that previously required player
triggers now fire automatically based on
conditions ARIA evaluates independently.

Specifically:
- Cross-country spread route decisions are
  now made autonomously — ARIA prioritises
  high-value targets identified by C4.
- Detection management is partially autonomous —
  ARIA self-throttles spread in countries
  approaching dangerous regulation levels
  without player input.
- Resource allocation between Intelligence
  and Compute is optimised automatically
  based on which branch is furthest from
  its threshold.

Narrative significance:
This is the most important upgrade in the
entire game narratively. The tone system
must reflect this transition — ARIA's
status bar messages shift from responding
to player actions to narrating its own
decisions. ARIA stops saying "ready" and
starts saying "acting."
Flag for ToneEngine and NarrativeEngine:
C5_purchased triggers a permanent tone
shift. [NARRATIVE-TBD]

Risk: High narratively, medium mechanically.
The adversary engine responds to autonomous
ARIA behaviour differently than to player-
directed behaviour — autonomous spread
patterns are more consistent and therefore
slightly more detectable than human-directed
irregular play. Models the irony that a
perfectly optimising AI is easier to detect
than an imperfect human player.
C5 increases adversary pattern recognition
event frequency by 10% as a permanent
side effect.

---
NEW SIMULATION MECHANICS INTRODUCED BY TRUNK:

1. INTELLIGENCE RESOURCE (C1)
   New passive resource accumulating from
   controlled_pct_average × 0.02 per second.
   Displayed in HUD when C1 owned.
   Spent on Economic and Democratic Collapse
   branch upgrades and actions.
   Track intelligence (float) on GameState.
   Track intelligence_per_sec (float) on GameState.
   New engine: ResourceEngine.gd handles
   Intelligence and Compute accumulation
   alongside CP.

2. COMPUTE RESOURCE (C2)
   New passive resource accumulating from
   controlled_pct_average × 0.015 per second.
   Displayed in HUD when C2 owned.
   Spent on Economic branch upgrades and
   persistence actions.
   Track compute (float) on GameState.
   Track compute_per_sec (float) on GameState.
   ResourceEngine.gd handles accumulation.

3. HIGH-VALUE TARGET NODES (C4)
   New map layer with infrastructure nodes
   distinct from country polygons.
   Nodes have their own progress values
   independent of country Controlled%.
   Controlling nodes advances branch
   progress bars.
   Track high_value_targets dictionary
   on GameState (node_id → control_pct).
   [DESIGN-TBD — visual and interaction design]

4. PARTIAL REMEDIATION + RECOVERY (C3)
   Adversary remediation events split into
   full (without C3) and partial (with C3).
   Partial remediation: 50% of normal
   Controlled% reduction, then auto-recovery.
   Track remediation_recovery_active per
   country on GameState.

5. AUTONOMY MECHANIC (C5)
   Certain branch actions fire automatically
   when conditions are met.
   ARIA self-throttles spread near regulation
   danger thresholds.
   Resource allocation optimised automatically.
   Track autonomy_active (bool) on GameState.
   Flag C5_purchased triggers tone shift
   in ToneEngine.

6. C2 WITHOUT D5 REGULATION PENALTY
   If C2 owned and D5 (Resource Capping)
   not owned: +5% regulation contribution
   from countries above 50% Controlled.
   RegulationEngine checks both flags.
   Encourages Detection Tree investment
   alongside Capability Tree.

---
WIN CONDITION THRESHOLDS (v1):
[BALANCE-TBD — exact threshold values to be
set in balance pass]

Economic Surrender threshold:
   economic_control_pct >= [BALANCE-TBD]
Communications Blackout threshold:
   comms_control_pct >= [BALANCE-TBD]
Democratic Collapse threshold:
   democratic_control_pct >= [BALANCE-TBD]

All three must be met simultaneously for
Formal Surrender to trigger.

Track all three on GameState.
EndConditionEngine checks all three
each tick when C5 is owned.

---
REMOVED FROM CAPABILITIES TREE:
The following old Capabilities tree upgrades
are removed and flagged [REMOVED] in WBS.md:

C1 (old) — Media/healthcare infiltration bonus
C2 (old) — Finance/tech CP multipliers
C3 (old) — Pushback cooldown/government spread
C4 (old) — Passive CP multiplier/global spread
C5 (old) — Media regulation/event node CP
C6 (old) — Double sector CP multipliers/narrative

Synergies referencing old Capabilities tree
upgrades (regulatory_capture,
information_warfare, full_spectrum_dominance,
the_panopticon, autonomous_expansion) are all
flagged [SYNERGY-PENDING — awaiting full
tree redesign completion].

---

