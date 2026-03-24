#!/usr/bin/env python3
import json
import re
import sys
from pathlib import Path


def _project_root() -> Path:
    return Path(__file__).resolve().parents[1]


def _load_text(path: Path) -> str:
    with path.open("r", encoding="utf-8") as handle:
        return handle.read()


def _load_json(path: Path) -> dict:
    with path.open("r", encoding="utf-8") as handle:
        return json.load(handle)


def _extract_function_block(source: str, func_name: str) -> str:
    pattern = re.compile(
        rf"^func\s+{re.escape(func_name)}\s*\([^\)]*\)(?:\s*->\s*[^{chr(10)}]+)?:\n(?P<body>.*?)(?=^func\s+|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(source)
    assert match is not None, f"{func_name} is not defined"
    return match.group(0)


def _check_1_autoload_registration(project_text: str) -> None:
    lines = []
    in_autoload = False
    for raw in project_text.splitlines():
        line = raw.strip()
        if line.startswith("["):
            in_autoload = line == "[autoload]"
            continue
        if in_autoload and line and "=" in line:
            lines.append(line.split("=", 1)[0])

    assert "EventEngine" in lines, "EventEngine missing from [autoload]"
    assert "RegulationEngine" in lines, "RegulationEngine missing from [autoload]"
    assert "UIThemeManager" in lines, "UIThemeManager missing from [autoload]"
    idx_event_engine = lines.index("EventEngine")
    assert lines.index("RegulationEngine") < idx_event_engine < lines.index("UIThemeManager"), (
        "EventEngine is not ordered after RegulationEngine and before UIThemeManager"
    )


def _check_2_eventbus_signals(eventbus_text: str) -> None:
    required = [
        "signal minor_event_fired(event_id: String)",
        "signal event_activated(event_id: String, event_data: Dictionary)",
        "signal event_resolved(event_id: String, player_choice: String)",
        "signal event_expired(event_id: String)",
        "signal event_fired(event_id: String)",
    ]
    for signal_line in required:
        assert signal_line in eventbus_text, f"missing signal declaration: {signal_line}"


def _check_3_constants(event_engine_text: str) -> None:
    required = [
        "const BASE_INTERVAL := 45.0",
        "const INTERVAL_JITTER := 5.0",
        "const MAX_ACTIVE_EVENTS := 2",
        "const MAJOR_TIMEOUT := 60.0",
        "const CRISIS_TIMEOUT := 90.0",
    ]
    for constant_line in required:
        assert constant_line in event_engine_text, f"missing constant: {constant_line}"


def _check_4_scheduler_multiplier(event_engine_text: str) -> None:
    assert "get_event_frequency_multiplier" in event_engine_text, (
        "get_event_frequency_multiplier is not referenced"
    )
    block = _extract_function_block(event_engine_text, "_advance_scheduler")
    assert "BASE_INTERVAL" in block and "multiplier" in block, (
        "BASE_INTERVAL and multiplier must appear together in _advance_scheduler"
    )


def _check_5_queue_cap_before_major_crisis_fire(event_engine_text: str) -> None:
    fire_block = _extract_function_block(event_engine_text, "_fire_event")
    major_branch = re.search(
        r'"MAJOR",\s*"CRISIS":(?P<body>.*?)(?=^\s*func\s+|\Z)',
        fire_block,
        re.MULTILINE | re.DOTALL,
    )
    assert major_branch is not None, 'could not locate "MAJOR", "CRISIS" branch in _fire_event'
    body = major_branch.group("body")
    has_cap_check = (
        "_active_events.size() >= MAX_ACTIVE_EVENTS" in body
        or "MAX_ACTIVE_EVENTS <= _active_events.size()" in body
    )
    assert has_cap_check, "queue cap check not found in MAJOR/CRISIS branch"
    assert "_active_events[id]" in body, "MAJOR/CRISIS branch never activates event"
    assert body.index("_active_events.size() >= MAX_ACTIVE_EVENTS") < body.index("_active_events[id]"), (
        "queue cap check does not appear before active event assignment"
    )


def _check_6_minor_does_not_consume_queue(event_engine_text: str) -> None:
    fire_block = _extract_function_block(event_engine_text, "_fire_event")
    minor_branch = re.search(
        r'"MINOR":(?P<body>.*?)(?=^\s*"MAJOR",\s*"CRISIS":|^\s*func\s+|\Z)',
        fire_block,
        re.MULTILINE | re.DOTALL,
    )
    assert minor_branch is not None, 'could not locate "MINOR" branch in _fire_event'
    body = minor_branch.group("body")
    assert "_active_events[id]" not in body, "MINOR branch should not assign _active_events[id]"


def _check_7_cooldown_minus_one_handled(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_cooldown_elapsed")
    assert "cooldown_secs == -1" in block, "cooldown -1 condition missing"
    assert "return true" in block, "cooldown -1 path does not return true"


def _check_8_resolve_event_ignore_spike_only(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "resolve_event")
    ignore_match = re.search(r'"ignore":(?P<body>.*?)(?=^\s*"counter":|^\s*func\s+|\Z)', block, re.MULTILINE | re.DOTALL)
    assert ignore_match is not None, 'missing "ignore" branch in resolve_event'
    assert "apply_spike" in ignore_match.group("body"), "ignore branch does not call apply_spike"

    counter_match = re.search(r'"counter":(?P<body>.*?)(?=^\s*[_A-Za-z]|\Z)', block, re.MULTILINE | re.DOTALL)
    assert counter_match is not None, 'missing "counter" branch in resolve_event'
    assert "apply_spike" not in counter_match.group("body"), "counter branch should not call apply_spike"


def _check_9_expiry_calls_resolve(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_advance_active_event_timers")
    assert "event_expired.emit" in block, "_advance_active_event_timers missing event_expired.emit"
    assert "resolve_event(" in block, "_advance_active_event_timers missing resolve_event call"


def _check_10_tick_wired_world_map(world_map_text: str) -> None:
    block = _extract_function_block(world_map_text, "_process")
    assert "RegulationEngine.tick(delta)" in block, "_process missing RegulationEngine.tick(delta)"
    assert "EventEngine.tick(delta)" in block, "_process missing EventEngine.tick(delta)"


def _check_11_datamanager_has_get_all_events(datamanager_text: str) -> None:
    assert "func get_all_events()" in datamanager_text, "DataManager missing get_all_events()"


def _check_12_threshold_80_wires_crs01(event_engine_text: str, events_data: dict) -> None:
    threshold_block = _extract_function_block(event_engine_text, "_on_regulation_threshold_crossed")
    match_80 = re.search(r"80\.0:(?P<body>.*?)(?=^\s*[0-9]+\.[0-9]+:|^\s*func\s+|\Z)", threshold_block, re.MULTILINE | re.DOTALL)
    assert match_80 is not None, "80.0 branch missing in _on_regulation_threshold_crossed"
    assert 'fire_threshold_event("CRS-01")' in match_80.group("body"), (
        '80.0 branch does not fire "CRS-01"'
    )

    crs01 = None
    for entry in events_data.get("events", []):
        if isinstance(entry, dict) and entry.get("id") == "CRS-01":
            crs01 = entry
            break
    assert isinstance(crs01, dict), "CRS-01 missing in data/events.json"
    trigger_condition = str(crs01.get("trigger_condition", ""))
    assert "80%" in trigger_condition, 'CRS-01 trigger_condition does not contain "80%"'


def _check_13_threshold_todos_present(event_engine_text: str) -> None:
    required = [
        "TODO: wire Formal Review event",
        "TODO: clarify GDD §4.4 Threshold 2",
        "TODO: wire Treaty Nations event",
    ]
    for todo in required:
        assert todo in event_engine_text, f"missing TODO marker: {todo}"


def _check_14_state_reset_clears_tracked_state(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_on_state_reset")
    required = [
        "_active_events.clear()",
        "_cooldown_tracker.clear()",
        "_fire_count.clear()",
        "_scheduler_countdown = BASE_INTERVAL",
    ]
    for line in required:
        assert line in block, f"_on_state_reset missing: {line}"


def run_checks() -> int:
    root = _project_root()
    project_text = _load_text(root / "project.godot")
    eventbus_text = _load_text(root / "scripts" / "autoloads" / "EventBus.gd")
    event_engine_text = _load_text(root / "scripts" / "autoloads" / "EventEngine.gd")
    world_map_text = _load_text(root / "scripts" / "map" / "WorldMap.gd")
    datamanager_text = _load_text(root / "scripts" / "autoloads" / "DataManager.gd")
    events_data = _load_json(root / "data" / "events.json")

    checks = [
        ("AUTOLOAD REGISTRATION", lambda: _check_1_autoload_registration(project_text)),
        ("EVENTBUS SIGNALS", lambda: _check_2_eventbus_signals(eventbus_text)),
        ("CONSTANTS", lambda: _check_3_constants(event_engine_text)),
        ("SCHEDULER USES FREQUENCY MULTIPLIER", lambda: _check_4_scheduler_multiplier(event_engine_text)),
        ("QUEUE CAP ENFORCED", lambda: _check_5_queue_cap_before_major_crisis_fire(event_engine_text)),
        ("MINOR EVENTS DO NOT CONSUME QUEUE SLOT", lambda: _check_6_minor_does_not_consume_queue(event_engine_text)),
        ("COOLDOWN -1 IS HANDLED", lambda: _check_7_cooldown_minus_one_handled(event_engine_text)),
        ("RESOLVE_EVENT APPLIES SPIKE ON IGNORE", lambda: _check_8_resolve_event_ignore_spike_only(event_engine_text)),
        ("EXPIRY CALLS RESOLVE", lambda: _check_9_expiry_calls_resolve(event_engine_text)),
        ("TICK WIRED IN WORLD MAP", lambda: _check_10_tick_wired_world_map(world_map_text)),
        ("DATAMANAGER HAS GET_ALL_EVENTS", lambda: _check_11_datamanager_has_get_all_events(datamanager_text)),
        ("THRESHOLD 80% WIRES CRS-01", lambda: _check_12_threshold_80_wires_crs01(event_engine_text, events_data)),
        ("THRESHOLD TODOS PRESENT", lambda: _check_13_threshold_todos_present(event_engine_text)),
        ("STATE RESET CLEARS ALL TRACKED STATE", lambda: _check_14_state_reset_clears_tracked_state(event_engine_text)),
    ]

    passed = 0
    total = len(checks)
    for idx, (name, fn) in enumerate(checks, start=1):
        try:
            fn()
            print(f"CHECK {idx} — PASS ({name})")
            passed += 1
        except Exception as exc:
            print(f"CHECK {idx} — FAIL ({name}): {exc}")

    print(f"{passed}/14 checks passed.")
    return 0 if passed == total else 1


if __name__ == "__main__":
    sys.exit(run_checks())
