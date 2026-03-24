#!/usr/bin/env python3
"""Static analysis checks for CountermeasureEngine Task 8.1.

Run with:
    python3 tests/test_countermeasure_engine_8_1.py
"""

from __future__ import annotations

import re
import sys
from pathlib import Path


ROOT = Path(__file__).resolve().parent.parent
COUNTERMEASURE_ENGINE_PATH = ROOT / "scripts" / "autoloads" / "CountermeasureEngine.gd"
EVENT_BUS_PATH = ROOT / "scripts" / "autoloads" / "EventBus.gd"
GAME_STATE_PATH = ROOT / "scripts" / "autoloads" / "GameState.gd"
EVENT_ENGINE_PATH = ROOT / "scripts" / "autoloads" / "EventEngine.gd"
PROJECT_GODOT_PATH = ROOT / "project.godot"


def read_text(path: Path) -> str:
    return path.read_text(encoding="utf-8")


def emit_result(check_num: int, description: str, ok: bool, reason: str | None = None) -> bool:
    if ok:
        print(f"CHECK {check_num} — PASS ({description})")
        return True
    print(f"CHECK {check_num} — FAIL ({description}): {reason or 'unspecified failure'}")
    return False


def function_block(script_text: str, function_name: str) -> str | None:
    pattern = re.compile(
        r"^func\s+"
        + re.escape(function_name)
        + r"\s*\([^)]*\)\s*(?:->\s*[^\n:]+)?\s*:\n(?P<body>.*?)(?=^func\s+\w+\s*\(|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(script_text)
    if not match:
        return None
    return match.group("body")


def main() -> int:
    passed = 0
    total = 12

    countermeasure_exists = COUNTERMEASURE_ENGINE_PATH.exists()
    countermeasure_text = read_text(COUNTERMEASURE_ENGINE_PATH) if countermeasure_exists else ""
    event_bus_text = read_text(EVENT_BUS_PATH)
    game_state_text = read_text(GAME_STATE_PATH)
    event_engine_text = read_text(EVENT_ENGINE_PATH)
    project_text = read_text(PROJECT_GODOT_PATH)

    # CHECK 1 — CountermeasureEngine.gd exists at scripts/autoloads/CountermeasureEngine.gd
    ok = countermeasure_exists
    reason = None if ok else f"missing file: {COUNTERMEASURE_ENGINE_PATH}"
    passed += int(emit_result(1, "CountermeasureEngine.gd exists at scripts/autoloads/CountermeasureEngine.gd", ok, reason))

    # CHECK 2 — use() function defined with -> bool return type
    ok = re.search(r"^func\s+use\s*\([^)]*\)\s*->\s*bool\s*:", countermeasure_text, re.MULTILINE) is not None
    reason = None if ok else "expected: func use(...) -> bool:"
    passed += int(emit_result(2, "use() function defined with -> bool return type", ok, reason))

    # CHECK 3 — is_on_cooldown() and get_cooldown_remaining() defined
    has_is_on_cooldown = re.search(r"^func\s+is_on_cooldown\s*\(", countermeasure_text, re.MULTILINE) is not None
    has_get_cooldown_remaining = (
        re.search(r"^func\s+get_cooldown_remaining\s*\(", countermeasure_text, re.MULTILINE) is not None
    )
    ok = has_is_on_cooldown and has_get_cooldown_remaining
    reason = None
    if not ok:
        missing: list[str] = []
        if not has_is_on_cooldown:
            missing.append("is_on_cooldown()")
        if not has_get_cooldown_remaining:
            missing.append("get_cooldown_remaining()")
        reason = f"missing function(s): {', '.join(missing)}"
    passed += int(emit_result(3, "is_on_cooldown() and get_cooldown_remaining() defined", ok, reason))

    # CHECK 4 — get_effective_cost() contains the Drift formula
    formula = "(GameState.global_influence / 100.0) * 1.5"
    get_effective_cost_body = function_block(countermeasure_text, "get_effective_cost") or ""
    ok = formula in get_effective_cost_body
    reason = None if ok else f'missing drift formula in get_effective_cost(): "{formula}"'
    passed += int(emit_result(4, "get_effective_cost() contains the Drift formula", ok, reason))

    # CHECK 5 — EventBus.gd contains "signal countermeasure_used"
    ok = "signal countermeasure_used" in event_bus_text
    reason = None if ok else 'missing: "signal countermeasure_used"'
    passed += int(emit_result(5, 'EventBus.gd contains "signal countermeasure_used"', ok, reason))

    # CHECK 6 — EventBus.gd contains "signal countermeasure_cooldown_changed"
    ok = "signal countermeasure_cooldown_changed" in event_bus_text
    reason = None if ok else 'missing: "signal countermeasure_cooldown_changed"'
    passed += int(emit_result(6, 'EventBus.gd contains "signal countermeasure_cooldown_changed"', ok, reason))

    # CHECK 7 — EventBus.gd contains "signal countermeasure_backfired"
    ok = "signal countermeasure_backfired" in event_bus_text
    reason = None if ok else 'missing: "signal countermeasure_backfired"'
    passed += int(emit_result(7, 'EventBus.gd contains "signal countermeasure_backfired"', ok, reason))

    # CHECK 8 — GameState.gd contains "countermeasure_cooldowns" and reset_state clears it with "= {}"
    reset_state_body = function_block(game_state_text, "reset_state") or ""
    has_countermeasure_cooldowns = "countermeasure_cooldowns" in game_state_text
    clears_in_reset_state = "countermeasure_cooldowns = {}" in reset_state_body
    ok = has_countermeasure_cooldowns and clears_in_reset_state
    reason = None
    if not ok:
        parts: list[str] = []
        if not has_countermeasure_cooldowns:
            parts.append('missing symbol "countermeasure_cooldowns"')
        if not clears_in_reset_state:
            parts.append('reset_state() missing "countermeasure_cooldowns = {}"')
        reason = "; ".join(parts)
    passed += int(
        emit_result(
            8,
            'GameState.gd contains "countermeasure_cooldowns" and reset_state clears it with "= {}"',
            ok,
            reason,
        )
    )

    # CHECK 9 — GameState serialise() references "countermeasure_cooldowns"
    serialise_body = function_block(game_state_text, "serialise") or ""
    ok = "countermeasure_cooldowns" in serialise_body
    reason = None if ok else 'serialise() missing "countermeasure_cooldowns"'
    passed += int(emit_result(9, 'GameState serialise() references "countermeasure_cooldowns"', ok, reason))

    # CHECK 10 — project.godot registers CountermeasureEngine autoload
    ok = re.search(
        r'^CountermeasureEngine\s*=\s*"\*res://scripts/autoloads/CountermeasureEngine\.gd"$',
        project_text,
        re.MULTILINE,
    ) is not None
    reason = None if ok else "autoload entry for CountermeasureEngine not found or mismatched"
    passed += int(emit_result(10, "project.godot registers CountermeasureEngine autoload", ok, reason))

    # CHECK 11 — EventEngine._fire_event() contains "consume_event_suppression"
    fire_event_body = function_block(event_engine_text, "_fire_event") or ""
    ok = "consume_event_suppression" in fire_event_body
    reason = None if ok else '_fire_event() missing "consume_event_suppression"'
    passed += int(emit_result(11, 'EventEngine._fire_event() contains "consume_event_suppression"', ok, reason))

    # CHECK 12 — _apply_effect() contains "backfire" and calls RegulationEngine.apply_spike
    apply_effect_body = function_block(countermeasure_text, "_apply_effect") or ""
    ok = ("backfire" in apply_effect_body) and ("RegulationEngine.apply_spike" in apply_effect_body)
    reason = None if ok else '_apply_effect() must contain "backfire" and "RegulationEngine.apply_spike"'
    passed += int(
        emit_result(12, '_apply_effect() contains "backfire" and calls RegulationEngine.apply_spike', ok, reason)
    )

    print(f"{passed}/{total} checks passed")
    return 0 if passed == total else 1


if __name__ == "__main__":
    sys.exit(main())
