#!/usr/bin/env python3
import json
import sys
from pathlib import Path


def load_sector_chains():
    project_root = Path(__file__).resolve().parents[1]
    data_path = project_root / "data" / "sector_chains.json"
    with data_path.open("r", encoding="utf-8") as f:
        return json.load(f)


def run_checks():
    data = load_sector_chains()
    checks_passed = 0

    # CHECK 1 — Chain count
    try:
        chains = data["sector_chains"]
        n = len(chains)
        assert n == 6, f"Expected 6 chains, got {n}"
        print("CHECK 1 — PASS")
        checks_passed += 1
    except Exception as e:
        print(f"CHECK 1 — FAIL: {e}")
        chains = data.get("sector_chains", [])

    # CHECK 2 — Entry sector has no unlocked_by
    try:
        for chain in chains:
            country_type = chain.get("country_type")
            steps = chain.get("chain", [])
            entry_steps = [s for s in steps if s.get("order") == 1]
            assert entry_steps, f"Chain {country_type}: missing order 1 entry step"
            entry = entry_steps[0]
            value = entry.get("unlocked_by")
            assert value is None, (
                f"Chain {country_type}: entry sector has unlocked_by = {value}, expected null"
            )
        print("CHECK 2 — PASS")
        checks_passed += 1
    except Exception as e:
        print(f"CHECK 2 — FAIL: {e}")

    # CHECK 3 — Each step's unlocked_by matches preceding step's sector_id
    try:
        for chain in chains:
            country_type = chain.get("country_type")
            steps = sorted(chain.get("chain", []), key=lambda s: s.get("order"))
            for idx, step in enumerate(steps):
                order = step.get("order")
                if order is None or order <= 1:
                    continue
                preceding_sector_id = steps[idx - 1].get("sector_id")
                actual = step.get("unlocked_by")
                assert actual == preceding_sector_id, (
                    f"Chain {country_type} step {order}: "
                    f"unlocked_by={actual}, expected={preceding_sector_id}"
                )
        print("CHECK 3 — PASS")
        checks_passed += 1
    except Exception as e:
        print(f"CHECK 3 — FAIL: {e}")

    # CHECK 4 — No duplicate sector_ids within a chain
    try:
        for chain in chains:
            country_type = chain.get("country_type")
            sector_ids = [s.get("sector_id") for s in chain.get("chain", [])]
            seen = set()
            duplicates = []
            for sid in sector_ids:
                if sid in seen and sid not in duplicates:
                    duplicates.append(sid)
                seen.add(sid)
            assert len(set(sector_ids)) == len(sector_ids), (
                f"Chain {country_type}: duplicate sector_id found — {duplicates}"
            )
        print("CHECK 4 — PASS")
        checks_passed += 1
    except Exception as e:
        print(f"CHECK 4 — FAIL: {e}")

    # CHECK 5 — Unlock threshold in _meta is 25.0
    try:
        value = data.get("_meta", {}).get("unlock_threshold_pct")
        assert value == 25, f"Unlock threshold: expected 25, got {value}"
        print("CHECK 5 — PASS")
        checks_passed += 1
    except Exception as e:
        print(f"CHECK 5 — FAIL: {e}")

    print(f"{checks_passed}/5 checks passed")
    return 0 if checks_passed == 5 else 1


if __name__ == "__main__":
    sys.exit(run_checks())
