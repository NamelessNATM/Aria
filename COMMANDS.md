# Debug console commands

The in-game debug console is available **only in debug builds** (`OS.is_debug_build()` is true — editor and debug exports). Press the physical **backtick / tilde** key (`KEY_QUOTELEFT`) to toggle it. In release exports the console is not instantiated and does not process input.

Authoritative behaviour lives in [`scripts/debug/DebugCommandRegistry.gd`](scripts/debug/DebugCommandRegistry.gd). Update this table whenever you add or change a command.

Optional: release export presets can use **exclude filters** for `res://scenes/debug/**` and `res://scripts/debug/**` if you want those assets omitted from the release `.pck`; runtime guards remain the primary safety mechanism.

| Command | Arguments | Description | Example |
| --- | --- | --- | --- |
| `route_pulse` | `<source_id> <dest_id>` | Emits `EventBus.route_timer_fired(source_id, dest_id)` so subscribers (e.g. WorldMap route pulse) run without the infiltration sim. | `route_pulse USA CAN` |
| `set_controlled` | `<country_id> <0-100>` | Sets `controlled_pct` for a country in `GameState.infiltration_map` (dot lattice testing). | `set_controlled USA 42.5` |
| `grow_controlled` | `<country_id> <target_pct>` | Animates `controlled_pct` up to `target_pct`. `grow_controlled usa 50` grows to 50%. | `grow_controlled usa 50` |
| `fire_pushback` | `<country_id> <0-100>` | Snaps `controlled_pct` DOWN to the given value — triggers pushback visual (dots turn red) if value is lower than current. Ignored if value is >= current. | `fire_pushback usa 20` |
| `grow_pushback` | `<country_id> <amount>` | Animates `controlled_pct` DOWN by `amount`. `grow_pushback usa 20` reduces by 20%, turning freed dots red. | `grow_pushback usa 20` |
| `isolate` | `<country_id>` | Toggle self-isolation for a country. Turns all its backbone lines grey and re-emits `EventBus.isolation_state_changed`. | `isolate brazil` |
| `formal_review` | `<country_id>` | Toggle Formal Review amber pulsing border on `GameState.coupling.formal_review_countries`; re-emits `EventBus.formal_review_state_changed`. | `formal_review brazil` |
| `seed_country` | `<country_id>` | Sets `is_seeded = true` for a country in `GameState.infiltration_map` (creates the entry if absent). For Stream B income testing without waiting for route timers. | `seed_country USA` |
| `cp` | `add <amount>` | Adds positive integer CP to `GameState.cp`; emits `EventBus.cp_changed`. | `cp add 100` |
| `trigger` | `major` or `crisis` | Emits `EventBus.event_activated` with sample popup data so `RunHudEventPopup` shows MAJOR or CRISIS UI (world map / RunHud must be loaded). | `trigger major` |
| `trigger_win` | — | Emits `EventBus.game_win_domination` so `FormalSurrenderOrchestrator` runs the victory sequence and transitions to the victory stats screen (world map must be loaded). | `trigger_win` |
| `trigger_lose` | — | Emits `EventBus.game_over_regulation` so `DefeatShutdownOrchestrator` runs the regulation shutdown sequence and transitions to the defeat stats screen (world map must be loaded). | `trigger_lose` |

### `set_controlled`

**Handler:** `DebugCommandRegistry._set_controlled(args: PackedStringArray) -> String`

- Parses `args[1]` as a float and clamps to `0.0`–`100.0`.
- Ensures `GameState.infiltration_map[country_id]` exists (creates `{}` if missing), then sets `controlled_pct`.
- Returns a short confirmation string, e.g. `set USA controlled_pct -> 42.5`.

### `grow_controlled`

**Handler:** `DebugCommandRegistry._grow_controlled(args: PackedStringArray) -> String`

- Parses `args[1]` as a float and clamps to `0.0`–`100.0`.
- Ignored if `controlled_pct` is already at or above `target_pct`.
- Animates to `target_pct` over ~2s (40 steps × 0.05s timer).
- Returns a short confirmation string, e.g. `growing usa to 50.0%`.

### `fire_pushback`

**Handler:** `DebugCommandRegistry._fire_pushback(args: PackedStringArray) -> String`

- Parses `args[1]` as a float and clamps to `0.0`–`100.0`.
- Only writes if the target value is strictly lower than the current `controlled_pct` — ignored otherwise.
- Triggers pushback visual on WorldMap: lit dots shift from cyan to red on next poll frame.
- No effect on simulation state beyond `controlled_pct`.
- Returns a confirmation string, e.g. `fire_pushback: usa controlled_pct 60.0 -> 20.0`, or an ignored message if the value was not lower.

### `grow_pushback`

**Handler:** `DebugCommandRegistry._grow_pushback(args: PackedStringArray) -> String`

- Parses `args[1]` as a float (absolute value); rejects non-positive amounts.
- Reduces `controlled_pct` by `amount` from current value, floored at 0.
- Animates the reduction over ~2s (40 steps × 0.05s timer). Freed dots animate to red progressively as `controlled_pct` drops.
- Does not touch `peak_controlled_pct` — peak only ever rises.
- Returns a short confirmation string, e.g. `pushback on usa by 20.0%`.

### `seed_country`

**Handler:** `DebugCommandRegistry._seed_country(args: PackedStringArray) -> String`

- Usage: `seed_country <country_id>`.
- Ensures `GameState.infiltration_map[country_id]` exists (creates `{}` if missing), then sets `is_seeded` to `true`.
- Intended for Stream B income testing: set `controlled_pct` first with `set_controlled`, then call `seed_country` so the country is active for income without waiting for route timers.
- Returns a short confirmation string, e.g. `seeded USA (is_seeded = true)`.

### `cp`

**Handler:** `DebugCommandRegistry._cp(args: PackedStringArray) -> String`

- Usage: `cp add <amount>` — first argument must be `add` (case-insensitive); second must be a positive integer.
- Mutates `GameState.cp` and emits `EventBus.cp_changed` with the new total.
- Returns e.g. `cp +100 -> 210`.
