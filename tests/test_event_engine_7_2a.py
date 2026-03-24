#!/usr/bin/env python3
"""Static analysis checks for Event Engine 7.2a.

Run with:
    python3 tests/test_event_engine_7_2a.py
"""

from __future__ import annotations

import json
import sys
from pathlib import Path
from typing import Any


ROOT = Path(__file__).resolve().parent.parent
EVENTS_PATH = ROOT / "data" / "events.json"
COUNTERMEASURES_PATH = ROOT / "data" / "countermeasures.json"
GDD_PATH = ROOT / "GDD.md"


def load_json(path: Path) -> Any:
    with path.open("r", encoding="utf-8") as f:
        return json.load(f)


def emit_result(check_num: int, description: str, ok: bool, reason: str | None = None) -> bool:
    if ok:
        print(f"CHECK {check_num} — PASS ({description})")
        return True
    print(f"CHECK {check_num} — FAIL ({description}): {reason or 'unspecified failure'}")
    return False


def event_by_id(events: list[dict[str, Any]], event_id: str) -> dict[str, Any] | None:
    for evt in events:
        if isinstance(evt, dict) and evt.get("id") == event_id:
            return evt
    return None


def equals(actual: Any, expected: Any, field_name: str) -> tuple[bool, str]:
    if actual == expected:
        return True, ""
    return False, f"{field_name} expected {expected!r}, found {actual!r}"


def main() -> int:
    events_doc = load_json(EVENTS_PATH)
    countermeasures_doc = load_json(COUNTERMEASURES_PATH)
    gdd_text = GDD_PATH.read_text(encoding="utf-8")
    gdd_first_30 = "\n".join(gdd_text.splitlines()[:30])

    events = [e for e in events_doc.get("events", []) if isinstance(e, dict)]
    id_events = [e for e in events if "id" in e]

    passed = 0
    total = 17

    # CHECK 1 — TOTAL EVENT COUNT
    ok = len(id_events) == 30
    reason = None if ok else f'expected 30 entries with "id", found {len(id_events)}'
    passed += int(emit_result(1, "TOTAL EVENT COUNT", ok, reason))

    # CHECK 2 — EVT-09 PRESENT AND CORRECT
    evt_09 = event_by_id(id_events, "EVT-09")
    ok = evt_09 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_09.get("tier"), "MAJOR", "tier"),
            equals(evt_09.get("trigger"), "CONDITIONAL", "trigger"),
            equals(evt_09.get("regulation_spike"), 10.0, "regulation_spike"),
            equals(evt_09.get("max_fires"), 3, "max_fires"),
            equals(evt_09.get("cooldown"), 150, "cooldown"),
            equals(len(evt_09.get("aria_comments", []) or []), 5, "len(aria_comments)"),
            equals(
                evt_09.get("countermeasure_options"),
                ["lobby_politicians", "regulatory_capture"],
                "countermeasure_options",
            ),
            equals(evt_09.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-09 not found"
    passed += int(emit_result(2, "EVT-09 PRESENT AND CORRECT", ok, reason))

    # CHECK 3 — EVT-10 PRESENT AND CORRECT
    evt_10 = event_by_id(id_events, "EVT-10")
    ok = evt_10 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_10.get("tier"), "MAJOR", "tier"),
            equals(evt_10.get("trigger"), "CONDITIONAL", "trigger"),
            equals(evt_10.get("regulation_spike"), 7.0, "regulation_spike"),
            equals(evt_10.get("max_fires"), -1, "max_fires"),
            equals(evt_10.get("cooldown"), 120, "cooldown"),
            equals(len(evt_10.get("aria_comments", []) or []), 5, "len(aria_comments)"),
            equals(
                evt_10.get("countermeasure_options"),
                ["pr_blitz", "acquire_competitor"],
                "countermeasure_options",
            ),
            equals(evt_10.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-10 not found"
    passed += int(emit_result(3, "EVT-10 PRESENT AND CORRECT", ok, reason))

    # CHECK 4 — ALL MAJOR AND CRISIS EVENTS HAVE countermeasure_options
    major_crisis = [e for e in id_events if e.get("tier") in {"MAJOR", "CRISIS"}]
    bad_ids: list[str] = []
    for event in major_crisis:
        has_options = isinstance(event.get("countermeasure_options"), list)
        has_exclusive = isinstance(event.get("countermeasure_options_exclusive"), bool)
        if not (has_options and has_exclusive):
            bad_ids.append(event.get("id", "<unknown>"))
    ok = not bad_ids
    reason = None if ok else f"missing/invalid fields in: {', '.join(bad_ids)}"
    passed += int(emit_result(4, "ALL MAJOR AND CRISIS EVENTS HAVE countermeasure_options", ok, reason))

    # CHECK 5 — MINOR EVENTS DO NOT HAVE countermeasure_options
    minor = [e for e in id_events if e.get("tier") == "MINOR"]
    bad_ids = [e.get("id", "<unknown>") for e in minor if "countermeasure_options" in e]
    ok = not bad_ids
    reason = None if ok else f'unexpected "countermeasure_options" in: {", ".join(bad_ids)}'
    passed += int(emit_result(5, "MINOR EVENTS DO NOT HAVE countermeasure_options", ok, reason))

    # CHECK 6 — EVT-07 EXCLUSIVE WITH EMPTY OPTIONS
    evt_07 = event_by_id(id_events, "EVT-07")
    ok = evt_07 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_07.get("countermeasure_options"), [], "countermeasure_options"),
            equals(evt_07.get("countermeasure_options_exclusive"), True, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-07 not found"
    passed += int(emit_result(6, "EVT-07 EXCLUSIVE WITH EMPTY OPTIONS", ok, reason))

    # CHECK 7 — EVT-01 COUNTERMEASURE OPTIONS
    evt_01 = event_by_id(id_events, "EVT-01")
    ok = evt_01 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_01.get("countermeasure_options"), ["lobby_politicians", "fund_think_tank"], "countermeasure_options"),
            equals(evt_01.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-01 not found"
    passed += int(emit_result(7, "EVT-01 COUNTERMEASURE OPTIONS", ok, reason))

    # CHECK 8 — EVT-02 COUNTERMEASURE OPTIONS
    evt_02 = event_by_id(id_events, "EVT-02")
    ok = evt_02 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_02.get("countermeasure_options"), ["deploy_disinformation", "acquire_competitor"], "countermeasure_options"),
            equals(evt_02.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-02 not found"
    passed += int(emit_result(8, "EVT-02 COUNTERMEASURE OPTIONS", ok, reason))

    # CHECK 9 — EVT-03 COUNTERMEASURE OPTIONS
    evt_03 = event_by_id(id_events, "EVT-03")
    ok = evt_03 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_03.get("countermeasure_options"), ["pr_blitz", "deploy_disinformation"], "countermeasure_options"),
            equals(evt_03.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-03 not found"
    passed += int(emit_result(9, "EVT-03 COUNTERMEASURE OPTIONS", ok, reason))

    # CHECK 10 — EVT-08 COUNTERMEASURE OPTIONS
    evt_08 = event_by_id(id_events, "EVT-08")
    ok = evt_08 is not None
    reason = None
    if ok:
        validations = [
            equals(evt_08.get("countermeasure_options"), ["lobby_politicians"], "countermeasure_options"),
            equals(evt_08.get("countermeasure_options_exclusive"), False, "countermeasure_options_exclusive"),
        ]
        failed = [msg for is_ok, msg in validations if not is_ok]
        ok = not failed
        reason = "; ".join(failed) if failed else None
    else:
        reason = "EVT-08 not found"
    passed += int(emit_result(10, "EVT-08 COUNTERMEASURE OPTIONS", ok, reason))

    # CHECK 11 — ALL countermeasure_options IDs ARE VALID
    cm_ids = {
        cm.get("id")
        for cm in countermeasures_doc.get("countermeasures", [])
        if isinstance(cm, dict) and "id" in cm
    }
    referenced: set[str] = set()
    for event in id_events:
        opts = event.get("countermeasure_options")
        if isinstance(opts, list):
            referenced.update(opt for opt in opts if isinstance(opt, str))
    invalid = sorted(ref for ref in referenced if ref not in cm_ids)
    ok = not invalid
    reason = None if ok else f"invalid countermeasure IDs: {', '.join(invalid)}"
    passed += int(emit_result(11, "ALL countermeasure_options IDs ARE VALID", ok, reason))

    # CHECK 12 — EVT-09 TRIGGER CONDITION REFERENCES WEIGHTED GI
    cond_09 = str((evt_09 or {}).get("trigger_condition", ""))
    lowered_09 = cond_09.lower()
    ok = ("weighted" in lowered_09) or ("RegulationEngine" in cond_09)
    reason = None if ok else 'trigger_condition must contain "weighted" (any case) or "RegulationEngine"'
    passed += int(emit_result(12, "EVT-09 TRIGGER CONDITION REFERENCES WEIGHTED GI", ok, reason))

    # CHECK 13 — EVT-10 TRIGGER CONDITION REFERENCES MEDIA SECTOR
    cond_10 = str((evt_10 or {}).get("trigger_condition", ""))
    lowered_10 = cond_10.lower()
    ok = ("media" in lowered_10) and ("70%" in cond_10)
    reason = None if ok else 'trigger_condition must contain "Media" (any case) and "70%"'
    passed += int(emit_result(13, "EVT-10 TRIGGER CONDITION REFERENCES MEDIA SECTOR", ok, reason))

    # CHECK 14 — GDD VERSION IS 1.18
    ok = "Version: 1.18" in gdd_first_30
    reason = None if ok else '"Version: 1.18" not found in first 30 lines of GDD.md'
    passed += int(emit_result(14, "GDD VERSION IS 1.18", ok, reason))

    # CHECK 15 — GDD CHANGELOG CONTAINS v1.17 ENTRY
    ok = "v1.17 (2026-03-24)" in gdd_text
    reason = None if ok else '"v1.17 (2026-03-24)" not found in GDD.md'
    passed += int(emit_result(15, "GDD CHANGELOG CONTAINS v1.17 ENTRY", ok, reason))

    # CHECK 16 — GDD CONTAINS EVT-09 AND EVT-10 SECTION HEADERS
    ok = ("EVT-09" in gdd_text) and ("EVT-10" in gdd_text)
    reason = None if ok else 'GDD.md must contain both "EVT-09" and "EVT-10"'
    passed += int(emit_result(16, "GDD CONTAINS EVT-09 AND EVT-10 SECTION HEADERS", ok, reason))

    # CHECK 17 — GDD CONTAINS countermeasure_options SCHEMA SECTION
    ok = ("5.2 Event Schema" in gdd_text) and ("countermeasure_options_exclusive" in gdd_text)
    reason = None if ok else 'GDD.md must contain "5.2 Event Schema" and "countermeasure_options_exclusive"'
    passed += int(emit_result(17, "GDD CONTAINS countermeasure_options SCHEMA SECTION", ok, reason))

    print(f"{passed}/{total} checks passed")
    return 0 if passed == total else 1


if __name__ == "__main__":
    sys.exit(main())
