"""
ARIA — Unit Test: Upgrade Prerequisites
=======================================
WBS ref: Phase 5 · UpgradeEngine — Unit test: verify all 18 upgrades load with correct prerequisites
GDD ref: §3.2 (Adoption), §3.3 (Capabilities), §3.4 (Deception)

Run from project root:
    python3 tests/test_upgrade_prerequisites.py

Pass criteria:
  - All 18 upgrade IDs present in upgrades.json
  - Every upgrade has a "prerequisite" field
  - Each prerequisite matches the exact GDD-specified value (null, string, or dict)
  - All string prerequisites reference a valid upgrade ID
  - All dict prerequisites reference valid upgrade IDs
  - No upgrade is missing from any prerequisite reference
"""

import json
import sys
import os

DATA_PATH = os.path.join(os.path.dirname(__file__), "..", "data", "upgrades.json")

# ── GDD §3.2 / §3.3 / §3.4 — canonical expected prerequisites ────────────────
# null   → no prerequisite (available from game start)
# string → single prerequisite by ID
# dict   → complex prerequisite shape (any_of OR any_n_of+n)
EXPECTED_PREREQUISITES = {
    # ADOPTION TREE — §3.2 — linear chain
    "A1": None,
    "A2": "A1",
    "A3": "A2",
    "A4": "A3",
    "A5": "A4",
    "A6": "A5",

    # CAPABILITIES TREE — §3.3 — hex-web, converges at C6
    "C1": None,
    "C2": "C1",
    "C3": "C1",
    "C4": "C2",
    "C5": "C3",
    "C6": {"any_of": ["C4", "C5"]},   # C4 OR C5 — §3.3 special rule

    # DECEPTION TREE — §3.4 — two tiers
    # Tier 1: all available from game start
    "D1": None,
    "D2": None,
    "D3": None,
    # Tier 2: unlocked when any 2 of D1/D2/D3 purchased
    "D4": {"any_n_of": ["D1", "D2", "D3"], "n": 2},
    "D5": {"any_n_of": ["D1", "D2", "D3"], "n": 2},
    "D6": {"any_n_of": ["D1", "D2", "D3"], "n": 2},
}

ALL_IDS = set(EXPECTED_PREREQUISITES.keys())

# ── helpers ───────────────────────────────────────────────────────────────────

def load_upgrades(path: str) -> dict:
    with open(path, "r", encoding="utf-8") as f:
        data = json.load(f)
    # Support both flat dict and nested {"upgrades": {...}}
    if "upgrades" in data and isinstance(data["upgrades"], dict):
        return data["upgrades"]
    return data

def check_prereq_matches(uid: str, actual, expected) -> list[str]:
    """Return list of failure messages for this upgrade's prerequisite."""
    failures = []

    if expected is None:
        if actual is not None:
            failures.append(
                f"  {uid}: expected null, got {json.dumps(actual)}"
            )

    elif isinstance(expected, str):
        if actual != expected:
            failures.append(
                f"  {uid}: expected string '{expected}', got {json.dumps(actual)}"
            )

    elif isinstance(expected, dict):
        if not isinstance(actual, dict):
            failures.append(
                f"  {uid}: expected dict {json.dumps(expected)}, got {json.dumps(actual)}"
            )
        else:
            # Check keys match
            if set(actual.keys()) != set(expected.keys()):
                failures.append(
                    f"  {uid}: dict keys mismatch — expected {sorted(expected.keys())}, got {sorted(actual.keys())}"
                )
            else:
                for k, v in expected.items():
                    if k == "n":
                        if actual.get("n") != v:
                            failures.append(
                                f"  {uid}: dict['n'] expected {v}, got {actual.get('n')}"
                            )
                    else:
                        # any_of or any_n_of — compare as sorted lists
                        if sorted(actual.get(k, [])) != sorted(v):
                            failures.append(
                                f"  {uid}: dict['{k}'] expected {sorted(v)}, got {sorted(actual.get(k, []))}"
                            )

    return failures


# ── test cases ────────────────────────────────────────────────────────────────

def test_all_18_ids_present(upgrades: dict) -> list[str]:
    failures = []
    for uid in sorted(ALL_IDS):
        if uid not in upgrades:
            failures.append(f"  MISSING upgrade: {uid}")
    extra = set(upgrades.keys()) - ALL_IDS
    for uid in sorted(extra):
        failures.append(f"  UNEXPECTED upgrade id in file: {uid}")
    return failures


def test_prerequisite_field_exists(upgrades: dict) -> list[str]:
    failures = []
    for uid in sorted(ALL_IDS):
        if uid not in upgrades:
            continue  # caught by previous test
        if "prerequisite" not in upgrades[uid]:
            failures.append(f"  {uid}: missing 'prerequisite' field entirely")
    return failures


def test_prerequisite_values(upgrades: dict) -> list[str]:
    failures = []
    for uid in sorted(ALL_IDS):
        if uid not in upgrades:
            continue
        if "prerequisite" not in upgrades[uid]:
            continue
        actual = upgrades[uid]["prerequisite"]
        expected = EXPECTED_PREREQUISITES[uid]
        failures.extend(check_prereq_matches(uid, actual, expected))
    return failures


def test_prerequisite_refs_are_valid(upgrades: dict) -> list[str]:
    """Ensure every string/list ID inside a prerequisite actually exists."""
    failures = []
    for uid in sorted(ALL_IDS):
        if uid not in upgrades:
            continue
        prereq = upgrades[uid].get("prerequisite")
        if prereq is None:
            continue
        if isinstance(prereq, str):
            if prereq not in ALL_IDS:
                failures.append(
                    f"  {uid}: prerequisite '{prereq}' is not a known upgrade ID"
                )
        elif isinstance(prereq, dict):
            ref_list = prereq.get("any_of") or prereq.get("any_n_of") or []
            for ref in ref_list:
                if ref not in ALL_IDS:
                    failures.append(
                        f"  {uid}: prerequisite ref '{ref}' is not a known upgrade ID"
                    )
    return failures


# ── runner ────────────────────────────────────────────────────────────────────

def run_all_tests():
    print("=" * 60)
    print("ARIA — Upgrade Prerequisite Unit Test")
    print("=" * 60)

    # Load
    if not os.path.exists(DATA_PATH):
        print(f"\n✗ FATAL: upgrades.json not found at:\n  {os.path.abspath(DATA_PATH)}")
        print("\nRun this script from the project root, or adjust DATA_PATH.")
        sys.exit(1)

    upgrades = load_upgrades(DATA_PATH)
    print(f"\nLoaded {len(upgrades)} upgrades from upgrades.json\n")

    tests = [
        ("1. All 18 IDs present",              test_all_18_ids_present),
        ("2. 'prerequisite' field exists",      test_prerequisite_field_exists),
        ("3. Prerequisite values match GDD",    test_prerequisite_values),
        ("4. Prerequisite refs are valid IDs",  test_prerequisite_refs_are_valid),
    ]

    total_pass = 0
    total_fail = 0

    for name, fn in tests:
        failures = fn(upgrades)
        if not failures:
            print(f"  ✓  {name}")
            total_pass += 1
        else:
            print(f"  ✗  {name}")
            for msg in failures:
                print(msg)
            total_fail += 1

    print()
    print("-" * 60)
    if total_fail == 0:
        print(f"ALL {total_pass}/{total_pass} CHECKS PASSED ✓")
        print()
        print("Prerequisite summary (GDD §3.2 / §3.3 / §3.4):")
        for uid in sorted(ALL_IDS):
            if uid not in upgrades:
                continue
            p = upgrades[uid].get("prerequisite")
            label = "null" if p is None else json.dumps(p)
            print(f"  {uid:4s}  {label}")
        sys.exit(0)
    else:
        print(f"FAILED: {total_fail} check(s) failed. See above.")
        sys.exit(1)


if __name__ == "__main__":
    run_all_tests()