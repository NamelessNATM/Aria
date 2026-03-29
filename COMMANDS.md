# Debug console commands

The in-game debug console is available **only in debug builds** (`OS.is_debug_build()` is true — editor and debug exports). Press the physical **backtick / tilde** key (`KEY_QUOTELEFT`) to toggle it. In release exports the console is not instantiated and does not process input.

Authoritative behaviour lives in [`scripts/debug/DebugCommandRegistry.gd`](scripts/debug/DebugCommandRegistry.gd). Update this table whenever you add or change a command.

Optional: release export presets can use **exclude filters** for `res://scenes/debug/**` and `res://scripts/debug/**` if you want those assets omitted from the release `.pck`; runtime guards remain the primary safety mechanism.

| Command | Arguments | Description | Example |
| --- | --- | --- | --- |
| `route_pulse` | `<source_id> <dest_id>` | Emits `EventBus.route_timer_fired(source_id, dest_id)` so subscribers (e.g. WorldMap route pulse) run without the infiltration sim. | `route_pulse USA CAN` |
