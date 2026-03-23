#!/usr/bin/env python3
import json
import re
import sys
from pathlib import Path


COUNTRY_TYPES = [
    "tech_hub",
    "financial_hub",
    "military_state",
    "media_capital",
    "healthcare_leader",
    "gov_stronghold",
]


def _project_root() -> Path:
    return Path(__file__).resolve().parents[1]


def _load_json(path: Path) -> dict:
    with path.open("r", encoding="utf-8") as handle:
        return json.load(handle)


def _load_text(path: Path) -> str:
    with path.open("r", encoding="utf-8") as handle:
        return handle.read()


def _check_rr_table_completeness(sectors_data: dict) -> None:
    sectors = sectors_data.get("sectors", [])
    assert sectors, "data/sectors.json has no sectors"
    for sector in sectors:
        sector_id = sector.get("id", "<unknown>")
        ratings = sector.get("resistance_ratings", {})
        assert isinstance(ratings, dict), f"{sector_id}: resistance_ratings is not a dict"
        for country_type in COUNTRY_TYPES:
            assert country_type in ratings, f"{sector_id}: missing {country_type}"
            value = ratings[country_type]
            assert isinstance(value, int), f"{sector_id}/{country_type}: rating is not int ({value!r})"
            assert 1 <= value <= 10, f"{sector_id}/{country_type}: rating {value} not in [1, 10]"


def _check_rr_spot_values(sectors_data: dict) -> None:
    by_id = {entry.get("id"): entry for entry in sectors_data.get("sectors", [])}
    checks = [
        ("tech", "tech_hub", 2),
        ("tech", "military_state", 6),
        ("military", "media_capital", 9),
        ("government", "gov_stronghold", 2),
        ("media", "military_state", 8),
    ]
    for sector_id, country_type, expected in checks:
        sector = by_id.get(sector_id)
        assert sector is not None, f"missing sector: {sector_id}"
        ratings = sector.get("resistance_ratings", {})
        actual = ratings.get(country_type)
        assert actual == expected, (
            f"{sector_id}/{country_type}: expected {expected}, got {actual}"
        )


def _extract_function_block(source: str, func_name: str) -> str:
    pattern = re.compile(
        rf"^func\s+{re.escape(func_name)}\s*\([^\)]*\)\s*->\s*void:\n(?P<body>.*?)(?=^func\s+|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(source)
    assert match is not None, f"{func_name} is not defined"
    return match.group(0)


def _check_cooldown_base_constant(engine_src: str) -> None:
    assert "const PUSHBACK_COOLDOWN_BASE := 30.0" in engine_src, (
        "missing constant line: const PUSHBACK_COOLDOWN_BASE := 30.0"
    )


def _check_c3_cooldown_hook(engine_src: str) -> None:
    assert "func _get_pushback_cooldown()" in engine_src, "_get_pushback_cooldown not defined"
    check_pushback_block = _extract_function_block(engine_src, "_check_pushback")
    assert "_get_pushback_cooldown()" in check_pushback_block, (
        "_get_pushback_cooldown() is not called inside _check_pushback()"
    )
    assert "_pushback_cooldowns[key] = PUSHBACK_COOLDOWN_BASE" not in check_pushback_block, (
        "hardcoded PUSHBACK_COOLDOWN_BASE assignment still present in _check_pushback()"
    )


def _check_c3_upgrade_data(upgrades_data: dict) -> None:
    upgrades = upgrades_data.get("upgrades", {})
    c3 = upgrades.get("C3")
    assert isinstance(c3, dict), 'upgrade with id "C3" not found'
    effect = c3.get("effect", {})
    actual = effect.get("pushback_cooldown_secs")
    assert actual == 20, f'expected C3 effect.pushback_cooldown_secs == 20, got {actual}'


def run_checks() -> int:
    root = _project_root()
    sectors_data = _load_json(root / "data" / "sectors.json")
    upgrades_data = _load_json(root / "data" / "upgrades.json")
    engine_src = _load_text(root / "scripts" / "autoloads" / "InfiltrationEngine.gd")

    checks_passed = 0
    total_checks = 5

    try:
        _check_rr_table_completeness(sectors_data)
        print("CHECK 1 — PASS (RR table completeness)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 1 — FAIL: {exc}")

    try:
        _check_rr_spot_values(sectors_data)
        print("CHECK 2 — PASS (RR values match GDD §2.7 spot-checks)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 2 — FAIL: {exc}")

    try:
        _check_cooldown_base_constant(engine_src)
        print("CHECK 3 — PASS (cooldown base constant present)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 3 — FAIL: {exc}")

    try:
        _check_c3_cooldown_hook(engine_src)
        print("CHECK 4 — PASS (C3 cooldown hook present and hardcoded assignment removed)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 4 — FAIL: {exc}")

    try:
        _check_c3_upgrade_data(upgrades_data)
        print("CHECK 5 — PASS (C3 upgrade data pushback cooldown is 20s)")
        checks_passed += 1
    except Exception as exc:
        print(f"CHECK 5 — FAIL: {exc}")

    print(f"{checks_passed}/{total_checks} checks passed")
    return 0 if checks_passed == total_checks else 1


if __name__ == "__main__":
    sys.exit(run_checks())
