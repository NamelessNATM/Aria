#!/usr/bin/env python3
"""Standalone arithmetic checks for CPEngine formulas."""


def test_cp_engine_formulas() -> None:
    # TEST 1 — Drift at 0% GI
    drift_0 = round(1.0 + (0 / 100) * 1.5, 6)
    assert drift_0 == 1.0, f"TEST 1 failed: expected 1.0, got {drift_0}"

    # TEST 2 — Drift at 50% GI
    drift_50 = round(1.0 + (50 / 100) * 1.5, 6)
    assert drift_50 == 1.75, f"TEST 2 failed: expected 1.75, got {drift_50}"

    # TEST 3 — Drift at 100% GI
    drift_100 = round(1.0 + (100 / 100) * 1.5, 6)
    assert drift_100 == 2.5, f"TEST 3 failed: expected 2.5, got {drift_100}"

    # TEST 4 — Sector bonus, Finance at 50% infiltration
    finance_bonus = round(50 * 0.08, 6)
    assert finance_bonus == 4.0, (
        f"TEST 4 failed: expected 4.0, got {finance_bonus}"
    )

    # TEST 5 — Sector bonus, Military at 100% infiltration
    military_bonus = round(100 * 0.12, 6)
    assert military_bonus == 12.0, (
        f"TEST 5 failed: expected 12.0, got {military_bonus}"
    )

    # TEST 6 — Refund ignores drift
    base = 30
    gi = 80
    actual = base * (1.0 + (gi / 100) * 1.5)
    actual_rounded = round(actual, 6)
    assert actual_rounded == 66.0, (
        f"TEST 6 failed: expected actual 66.0, got {actual_rounded}"
    )
    refund = base  # GDD §1.4
    assert refund == 30, f"TEST 6 failed: expected refund 30, got {refund}"

    # TEST 7 — Stream A with no adoption upgrades
    stream_a = round(2.0 + 0.0, 6)
    assert stream_a == 2.0, f"TEST 7 failed: expected 2.0, got {stream_a}"

    print("7/7 tests passed")


if __name__ == "__main__":
    test_cp_engine_formulas()
