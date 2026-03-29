# Debug console commands

The in-game debug console is available **only in debug builds** (`OS.is_debug_build()` is true — editor and debug exports). Press the physical **backtick / tilde** key (`KEY_QUOTELEFT`) to toggle it. In release exports the console is not instantiated and does not process input.

Authoritative behaviour lives in [`scripts/debug/DebugCommandRegistry.gd`](scripts/debug/DebugCommandRegistry.gd). Update this table whenever you add or change a command.

Optional: release export presets can use **exclude filters** for `res://scenes/debug/**` and `res://scripts/debug/**` if you want those assets omitted from the release `.pck`; runtime guards remain the primary safety mechanism.

| Command | Arguments | Description | Example |
| --- | --- | --- | --- |
| `route_pulse` | `<source_id> <dest_id>` | Emits `EventBus.route_timer_fired(source_id, dest_id)` so subscribers (e.g. WorldMap route pulse) run without the infiltration sim. | `route_pulse USA CAN` |
| `set_controlled` | `<country_id> <0-100>` | Sets `controlled_pct` for a country in `GameState.infiltration_map` (dot lattice testing). | `set_controlled USA 42.5` |
| `grow_controlled` | `<country_id> <rate_per_sec>` | Increments `controlled_pct` for a country at `rate_per_sec` each second until 100%. | `grow_controlled USA 10` |

### `set_controlled`

**Handler:** `DebugCommandRegistry._set_controlled(args: PackedStringArray) -> String`

- Parses `args[1]` as a float and clamps to `0.0`–`100.0`.
- Ensures `GameState.infiltration_map[country_id]` exists (creates `{}` if missing), then sets `controlled_pct`.
- Returns a short confirmation string, e.g. `set USA controlled_pct -> 42.5`.

### `grow_controlled`

**Handler:** `DebugCommandRegistry._grow_controlled(args: PackedStringArray) -> String`

- Parses `args[1]` as a float (absolute value); rejects non-positive rates.
- Ensures `GameState.infiltration_map[country_id]` exists; if `controlled_pct` is already ≥ 100, returns early.
- Spawns a root `Timer` (0.05 s) that adds `rate × interval` to `controlled_pct` each tick, clamped to 100; stops and frees the timer when 100% is reached or after a step cap.
- Returns a short confirmation string, e.g. `growing USA at 10.0%/sec`.
