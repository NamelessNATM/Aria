def get_actual_cost(base_cost, gi):
    return base_cost * (1.0 + (gi / 100) * 1.5)


def get_refund_amount(base_cost):
    return base_cost  # GDD §1.4: always base, never drift-adjusted


def prerequisite_met(prereq, owned):
    if prereq is None:
        return True
    if isinstance(prereq, str):
        return prereq in owned
    if isinstance(prereq, dict):
        if "any_of" in prereq:
            return any(x in owned for x in prereq["any_of"])
        if "any_n_of" in prereq:
            return sum(1 for x in prereq["any_n_of"] if x in owned) >= prereq["n"]
    return False


def cascade_safe(target_id, owned, all_prereqs):
    # all_prereqs: dict of {upgrade_id: prerequisite_value}
    for owned_id, prereq in all_prereqs.items():
        if owned_id == target_id or owned_id not in owned:
            continue
        if prereq is None:
            continue
        if isinstance(prereq, str) and prereq == target_id:
            return False
        if isinstance(prereq, dict):
            lst = prereq.get("any_of", prereq.get("any_n_of", []))
            if target_id in lst:
                return False
    return True


def run():
    # TEST 1 — cost gate: cp just under actual cost -> cannot afford
    actual = get_actual_cost(25, 60)  # 25 * 1.9 = 47.5
    assert actual == 47.5, f"T1a: {actual}"
    assert 47.0 < actual, "T1b: cp=47 should be insufficient"
    assert 48.0 >= actual, "T1c: cp=48 should be sufficient"
    print("TEST 1 PASS — cost gate")

    # TEST 2 — refund is always base cost regardless of GI
    for gi in [0, 50, 80, 100]:
        assert get_refund_amount(25) == 25, f"T2 gi={gi}"
    print("TEST 2 PASS — refund always base cost (GDD §1.4)")

    # TEST 3 — null prerequisite -> always met
    assert prerequisite_met(None, []) is True
    print("TEST 3 PASS — null prerequisite")

    # TEST 4 — string prerequisite
    assert prerequisite_met("A1", ["A1", "A2"]) is True
    assert prerequisite_met("A1", ["A2"]) is False
    print("TEST 4 PASS — string prerequisite")

    # TEST 5 — any_of [C4, C5]
    assert prerequisite_met({"any_of": ["C4", "C5"]}, ["C4"]) is True
    assert prerequisite_met({"any_of": ["C4", "C5"]}, ["C5"]) is True
    assert prerequisite_met({"any_of": ["C4", "C5"]}, ["C1", "C2"]) is False
    print("TEST 5 PASS — any_of prerequisite")

    # TEST 6 — any_n_of [D1,D2,D3], n=2
    assert prerequisite_met({"any_n_of": ["D1", "D2", "D3"], "n": 2}, ["D1", "D2"]) is True
    assert (
        prerequisite_met({"any_n_of": ["D1", "D2", "D3"], "n": 2}, ["D1", "D2", "D3"])
        is True
    )
    assert prerequisite_met({"any_n_of": ["D1", "D2", "D3"], "n": 2}, ["D1"]) is False
    print("TEST 6 PASS — any_n_of prerequisite")

    # TEST 7 — cascade: cannot refund A1 when A2 owned
    prereqs = {"A1": None, "A2": "A1", "A3": "A2"}
    assert cascade_safe("A1", ["A1", "A2"], prereqs) is False
    print("TEST 7 PASS — cascade blocks refund of dependency")

    # TEST 8 — cascade: can refund A2 when A3 not owned
    assert cascade_safe("A2", ["A1", "A2"], prereqs) is True
    print("TEST 8 PASS — cascade allows refund when dependent not owned")

    # TEST 9 — synergy detection: autonomous_expansion (C4+A5)
    def synergy_active(required, owned):
        return all(r in owned for r in required)

    assert synergy_active(["C4", "A5"], ["C4", "A5"]) is True
    assert synergy_active(["C4", "A5"], ["C4"]) is False
    print("TEST 9 PASS — synergy activates only when all required owned")

    # TEST 10 — synergy removal: refunding C4 kills autonomous_expansion
    active = ["autonomous_expansion"]
    required_map = {"autonomous_expansion": ["C4", "A5"]}
    upgrade_being_refunded = "C4"
    to_remove = [
        sid
        for sid, reqs in required_map.items()
        if upgrade_being_refunded in reqs and sid in active
    ]
    assert to_remove == ["autonomous_expansion"]
    print("TEST 10 PASS — synergy removed when component refunded")

    # TEST 11 — synergy_combos lookup guard
    # Simulates the fixed DataManager: synergy_combos is at JSON root, not inside upgrades{}
    import json, os
    path = os.path.join(os.path.dirname(__file__), "..", "data", "upgrades.json")
    with open(path) as f:
        raw = json.load(f)
    assert "synergy_combos" in raw, "T11a: synergy_combos missing from JSON root"
    assert "synergy_combos" not in raw["upgrades"], "T11b: synergy_combos must NOT be inside upgrades{}"
    assert len(raw["synergy_combos"]) == 5, "T11c: expected 5 synergy combos (GDD §3.5)"
    print("TEST 11 PASS — synergy_combos is at JSON root, not nested in upgrades{}")

    print("\n11/11 tests passed ✓")


if __name__ == "__main__":
    run()
