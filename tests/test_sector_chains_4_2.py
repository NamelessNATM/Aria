#!/usr/bin/env python3
import json
import sys
from pathlib import Path


EXPECTED_CHAINS = {
    "tech_hub": ["tech", "finance", "media", "healthcare", "government", "military"],
    "financial_hub": ["finance", "tech", "government", "media", "healthcare", "military"],
    "military_state": ["military", "government", "finance", "healthcare", "tech", "media"],
    "media_capital": ["media", "tech", "finance", "government", "healthcare", "military"],
    "healthcare_leader": ["healthcare", "government", "finance", "tech", "media", "military"],
    "gov_stronghold": ["government", "military", "finance", "healthcare", "tech", "media"],
}


def load_sector_chains() -> dict:
    project_root = Path(__file__).resolve().parents[1]
    data_path = project_root / "data" / "sector_chains.json"
    with data_path.open("r", encoding="utf-8") as f:
        return json.load(f)


def _assert_chain_sequences(chains: list[dict]) -> None:
    by_type = {entry.get("country_type"): entry for entry in chains}
    assert set(by_type.keys()) == set(EXPECTED_CHAINS.keys()), (
        f"Country types mismatch: expected {sorted(EXPECTED_CHAINS.keys())}, "
        f"got {sorted(by_type.keys())}"
    )
    for country_type, expected_sequence in EXPECTED_CHAINS.items():
        steps = sorted(by_type[country_type].get("chain", []), key=lambda s: s.get("order"))
        actual_sequence = [step.get("sector_id") for step in steps]
        assert actual_sequence == expected_sequence, (
            f"{country_type}: expected {expected_sequence}, got {actual_sequence}"
        )


def _assert_entry_unlocked_by_null(chains: list[dict]) -> None:
    for entry in chains:
        country_type = entry.get("country_type")
        steps = sorted(entry.get("chain", []), key=lambda s: s.get("order"))
        assert steps, f"{country_type}: empty chain"
        first = steps[0]
        assert first.get("order") == 1, f"{country_type}: first step order is not 1"
        assert first.get("unlocked_by") is None, (
            f"{country_type}: entry unlocked_by should be null, got {first.get('unlocked_by')}"
        )


def _assert_unlock_links(chains: list[dict]) -> None:
    for entry in chains:
        country_type = entry.get("country_type")
        steps = sorted(entry.get("chain", []), key=lambda s: s.get("order"))
        for idx in range(1, len(steps)):
            previous_sector = steps[idx - 1].get("sector_id")
            current = steps[idx]
            assert current.get("unlocked_by") == previous_sector, (
                f"{country_type} order {current.get('order')}: "
                f"expected unlocked_by={previous_sector}, got {current.get('unlocked_by')}"
            )


def run_checks() -> int:
    data = load_sector_chains()
    checks_passed = 0
    total_checks = 4

    # CHECK 1 — _meta.unlock_threshold_pct == 25
    try:
        threshold = data.get("_meta", {}).get("unlock_threshold_pct")
        assert threshold == 25, f"expected 25, got {threshold}"
        print("CHECK 1 — PASS (_meta.unlock_threshold_pct == 25)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 1 — FAIL: {exc}")

    chains = data.get("sector_chains", [])

    # CHECK 2 — all 6 ordered chains are present and exact
    try:
        assert len(chains) == 6, f"expected 6 chains, got {len(chains)}"
        _assert_chain_sequences(chains)
        print("CHECK 2 — PASS (all six chains and sequences match)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 2 — FAIL: {exc}")

    # CHECK 3 — entry sector (order == 1) has unlocked_by == null for all
    try:
        _assert_entry_unlocked_by_null(chains)
        print("CHECK 3 — PASS (entry unlocked_by is null for all chains)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 3 — FAIL: {exc}")

    # CHECK 4 — every non-entry unlocked_by matches preceding sector_id
    try:
        _assert_unlock_links(chains)
        print("CHECK 4 — PASS (non-entry unlock links are self-consistent)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 4 — FAIL: {exc}")

    print(f"{checks_passed}/{total_checks} checks passed")
    return 0 if checks_passed == total_checks else 1


if __name__ == "__main__":
    sys.exit(run_checks())
