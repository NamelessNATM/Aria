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
        rf"^func\s+{re.escape(func_name)}\s*\([^\)]*\)(?:\s*->\s*[^\n]+)?:\n(?P<body>.*?)(?=^func\s+|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(source)
    assert match is not None, f"{func_name} is not defined"
    return match.group(0)


def _extract_match_branch(function_block: str, threshold: str) -> str:
    pattern = re.compile(
        rf"^\s*{re.escape(threshold)}:(?P<body>.*?)(?=^\s*[0-9]+\.[0-9]+:|^\s*func\s+|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(function_block)
    assert match is not None, f"{threshold} branch missing"
    return match.group("body")


def _events_by_id(events_data: dict) -> dict:
    entries = events_data.get("events", [])
    return {
        entry.get("id"): entry
        for entry in entries
        if isinstance(entry, dict) and isinstance(entry.get("id"), str)
    }


def _assert_threshold_event_shape(entry: dict, event_id: str, tier: str, spike: float) -> None:
    assert isinstance(entry, dict), f"{event_id} missing in events.json"
    assert entry.get("id") == event_id, f"{event_id} id mismatch"
    assert entry.get("tier") == tier, f"{event_id} tier mismatch"
    assert entry.get("trigger") == "THRESHOLD", f"{event_id} trigger mismatch"
    assert float(entry.get("regulation_spike")) == spike, f"{event_id} regulation_spike mismatch"
    assert int(entry.get("max_fires")) == 1, f"{event_id} max_fires mismatch"
    assert int(entry.get("cooldown")) == -1, f"{event_id} cooldown mismatch"
    comments = entry.get("aria_comments")
    assert isinstance(comments, list), f"{event_id} aria_comments must be a list"
    assert len(comments) == 5, f"{event_id} aria_comments must contain exactly 5 entries"


def _check_1_evt08(events_by_id: dict) -> None:
    _assert_threshold_event_shape(events_by_id.get("EVT-08"), "EVT-08", "MAJOR", 2.0)


def _check_2_crs04(events_by_id: dict) -> None:
    _assert_threshold_event_shape(events_by_id.get("CRS-04"), "CRS-04", "CRISIS", 6.0)


def _check_3_crs05(events_by_id: dict) -> None:
    _assert_threshold_event_shape(events_by_id.get("CRS-05"), "CRS-05", "CRISIS", 10.0)


def _check_4_crs02_updated_condition(events_by_id: dict) -> None:
    crs02 = events_by_id.get("CRS-02")
    assert isinstance(crs02, dict), "CRS-02 missing in events.json"
    trigger_condition = str(crs02.get("trigger_condition", ""))
    assert "Scheduler-unlock" in trigger_condition, 'CRS-02 trigger_condition missing "Scheduler-unlock"'
    assert "GDD §4.4 Threshold 2" in trigger_condition, 'CRS-02 trigger_condition missing "GDD §4.4 Threshold 2"'
    assert crs02.get("tier") == "CRISIS", 'CRS-02 tier must remain "CRISIS"'
    assert crs02.get("trigger") == "THRESHOLD", 'CRS-02 trigger must remain "THRESHOLD"'


def _check_5_total_event_count(events_data: dict) -> None:
    entries = events_data.get("events", [])
    count = sum(1 for entry in entries if isinstance(entry, dict) and "id" in entry)
    assert count == 28, f"expected 28 events with id, got {count}"


def _check_6_threshold_wiring(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_on_regulation_threshold_crossed")
    branch_20 = _extract_match_branch(block, "20.0")
    branch_40 = _extract_match_branch(block, "40.0")
    branch_60 = _extract_match_branch(block, "60.0")
    branch_80 = _extract_match_branch(block, "80.0")
    assert 'fire_threshold_event("EVT-08")' in branch_20, '20.0 branch missing EVT-08 fire'
    assert "_crs02_scheduler_unlocked = true" in branch_40, "40.0 branch missing CRS-02 scheduler unlock"
    assert 'fire_threshold_event("CRS-04")' in branch_60, '60.0 branch missing CRS-04 fire'
    assert 'fire_threshold_event("CRS-05")' in branch_80, '80.0 branch missing CRS-05 fire'
    assert "TODO" not in block, "TODO comments remain in _on_regulation_threshold_crossed"


def _check_7_escalation_constants(event_engine_text: str) -> None:
    assert "const CRS01_ESCALATION_WINDOW := 90.0" in event_engine_text, "missing CRS01_ESCALATION_WINDOW constant"
    assert "const CRS01_SUPPRESSION_THRESHOLD := 70.0" in event_engine_text, "missing CRS01_SUPPRESSION_THRESHOLD constant"
    assert (
        "GDD §4.4 Threshold 4" in event_engine_text
    ), "missing GDD §4.4 Threshold 4 reference comments near constants"


def _check_8_tick_advances_escalation(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "tick")
    assert "_advance_crs05_escalation_timer" in block, "tick() does not call _advance_crs05_escalation_timer"


def _check_9_escalation_suppression_logic(event_engine_text: str) -> None:
    assert "var _crs05_escalation_timer: float = -1.0" in event_engine_text, "timer does not initialise to -1.0"
    block = _extract_function_block(event_engine_text, "_advance_crs05_escalation_timer")
    assert "CRS01_SUPPRESSION_THRESHOLD" in block, "suppression threshold not used in escalation timer"
    assert '"CRS-01"' in block, 'CRS-01 not referenced in escalation timer'


def _check_10_try_fire_has_scheduler_gate(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_try_fire_event")
    assert "_crs02_scheduler_unlocked" in block, "_try_fire_event missing scheduler unlock gate"


def _check_11_state_reset_clears_new_state(event_engine_text: str) -> None:
    block = _extract_function_block(event_engine_text, "_on_state_reset")
    assert "_crs02_scheduler_unlocked = false" in block, "_on_state_reset missing CRS-02 unlock reset"
    assert "_crs05_escalation_timer = -1.0" in block, "_on_state_reset missing CRS-05 timer reset"


def _check_12_gdd_version_and_threshold4(gdd_text: str) -> None:
    assert "### Version: 1.16" in gdd_text, "GDD version is not 1.16"
    section_match = re.search(
        r"\*\*Threshold 4[^\n]*\*\*(?P<body>.*?)(?=\n\*\*Threshold\s+[0-9]|\n####\s+CRS-01|\Z)",
        gdd_text,
        re.DOTALL,
    )
    assert section_match is not None, "Threshold 4 section not found"
    section = section_match.group("body")
    assert "CRS-05" in section, "Threshold 4 section missing CRS-05"
    assert "CRS-01" in section, "Threshold 4 section missing CRS-01"
    has_90 = ("90-second" in section) or ("90 seconds" in section)
    assert has_90, 'Threshold 4 section missing "90-second" or "90 seconds"'


def run_checks() -> int:
    root = _project_root()
    events_data = _load_json(root / "data" / "events.json")
    event_engine_text = _load_text(root / "scripts" / "autoloads" / "EventEngine.gd")
    gdd_text = _load_text(root / "GDD.md")
    events_by_id = _events_by_id(events_data)

    checks = [
        ("EVT-08 IN events.json", lambda: _check_1_evt08(events_by_id)),
        ("CRS-04 IN events.json", lambda: _check_2_crs04(events_by_id)),
        ("CRS-05 IN events.json", lambda: _check_3_crs05(events_by_id)),
        ("CRS-02 TRIGGER CONDITION UPDATED", lambda: _check_4_crs02_updated_condition(events_by_id)),
        ("TOTAL EVENT COUNT", lambda: _check_5_total_event_count(events_data)),
        ("THRESHOLD FUNCTION WIRES ALL FOUR THRESHOLDS", lambda: _check_6_threshold_wiring(event_engine_text)),
        ("ESCALATION TIMER CONSTANTS", lambda: _check_7_escalation_constants(event_engine_text)),
        ("ESCALATION TIMER ADVANCES IN TICK", lambda: _check_8_tick_advances_escalation(event_engine_text)),
        ("ESCALATION SUPPRESSION LOGIC", lambda: _check_9_escalation_suppression_logic(event_engine_text)),
        ("SCHEDULER UNLOCK GATE IN _try_fire_event", lambda: _check_10_try_fire_has_scheduler_gate(event_engine_text)),
        ("STATE RESET CLEARS NEW STATE", lambda: _check_11_state_reset_clears_new_state(event_engine_text)),
        ("GDD VERSION", lambda: _check_12_gdd_version_and_threshold4(gdd_text)),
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

    print(f"{passed}/12 checks passed.")
    return 0 if passed == total else 1


if __name__ == "__main__":
    sys.exit(run_checks())
