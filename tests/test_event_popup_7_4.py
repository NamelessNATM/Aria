#!/usr/bin/env python3
from __future__ import annotations

import re
import sys
from pathlib import Path


ROOT = Path(__file__).resolve().parent.parent

SCENE_EVENT_POPUP = ROOT / "scenes/ui/event_popup.tscn"
SCRIPT_EVENT_POPUP = ROOT / "scripts/ui/EventPopup.gd"
SCRIPT_EVENT_POPUP_MANAGER = ROOT / "scripts/ui/EventPopupManager.gd"
SCENE_HUD = ROOT / "scenes/ui/hud.tscn"
SCRIPT_HUD = ROOT / "scripts/ui/HUD.gd"


def read_text(path: Path) -> str:
    return path.read_text(encoding="utf-8")


def pass_fail(check_no: int, passed: bool, label: str, reason: str = "") -> bool:
    if passed:
        print(f"CHECK {check_no} — PASS ({label})")
        return True
    extra = f": {reason}" if reason else ""
    print(f"CHECK {check_no} — FAIL ({label}){extra}")
    return False


def node_exists(scene_text: str, name: str, node_type: str) -> bool:
    pattern = re.compile(
        r'^\[node name="' + re.escape(name) + r'" type="' + re.escape(node_type) + r'".*\]$',
        re.MULTILINE,
    )
    return pattern.search(scene_text) is not None


def node_block(scene_text: str, name: str, node_type: str) -> str | None:
    header = re.compile(
        r'^\[node name="' + re.escape(name) + r'" type="' + re.escape(node_type) + r'".*\]$',
        re.MULTILINE,
    )
    match = header.search(scene_text)
    if not match:
        return None
    start = match.end()
    next_node = re.search(r'^\[node ', scene_text[start:], re.MULTILINE)
    end = start + next_node.start() if next_node else len(scene_text)
    return scene_text[start:end]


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


def check_minor_guard_in_on_event_activated(script_text: str) -> bool:
    block = function_block(script_text, "_on_event_activated")
    if block is None:
        return False
    lines = block.splitlines()
    for i, line in enumerate(lines):
        if "MINOR" in line:
            for j in range(i, min(i + 4, len(lines))):
                if "return" in lines[j]:
                    return True
    return False


def main() -> int:
    all_passed = 0

    scene_event_popup = read_text(SCENE_EVENT_POPUP)
    script_event_popup = read_text(SCRIPT_EVENT_POPUP)
    script_event_popup_manager = read_text(SCRIPT_EVENT_POPUP_MANAGER)
    scene_hud = read_text(SCENE_HUD)
    script_hud = read_text(SCRIPT_HUD)

    # --- SCENE FILE: scenes/ui/event_popup.tscn ---
    all_passed += pass_fail(
        1,
        re.search(r'^\[node name="EventPopup" type="Control"\]$', scene_event_popup, re.MULTILINE)
        is not None,
        'root node "EventPopup" type "Control"',
        'missing [node name="EventPopup" type="Control"]',
    )
    all_passed += pass_fail(
        2,
        'path="res://scripts/ui/EventPopup.gd"' in scene_event_popup,
        "script attachment res://scripts/ui/EventPopup.gd",
        "script path not found in scene",
    )
    all_passed += pass_fail(3, node_exists(scene_event_popup, "Card", "PanelContainer"), 'node "Card" type "PanelContainer"')
    all_passed += pass_fail(4, node_exists(scene_event_popup, "TierBar", "ColorRect"), 'node "TierBar" type "ColorRect"')
    all_passed += pass_fail(5, node_exists(scene_event_popup, "HeadlineLabel", "Label"), 'node "HeadlineLabel" type "Label"')
    all_passed += pass_fail(6, node_exists(scene_event_popup, "BodyLabel", "Label"), 'node "BodyLabel" type "Label"')
    all_passed += pass_fail(7, node_exists(scene_event_popup, "AriaComment", "Label"), 'node "AriaComment" type "Label"')
    all_passed += pass_fail(8, node_exists(scene_event_popup, "TimerBar", "ProgressBar"), 'node "TimerBar" type "ProgressBar"')
    all_passed += pass_fail(9, node_exists(scene_event_popup, "IgnoreButton", "Button"), 'node "IgnoreButton" type "Button"')
    all_passed += pass_fail(
        10,
        node_exists(scene_event_popup, "CounterButton1", "Button")
        and node_exists(scene_event_popup, "CounterButton2", "Button"),
        '"CounterButton1" and "CounterButton2" exist as Button nodes',
        "one or both counter buttons missing",
    )
    timer_block = node_block(scene_event_popup, "TimerBar", "ProgressBar") or ""
    all_passed += pass_fail(
        11,
        re.search(r"^\s*show_percentage\s*=\s*false\s*$", timer_block, re.MULTILINE) is not None,
        "TimerBar show_percentage = false",
        "TimerBar block missing show_percentage = false",
    )
    cb1_block = node_block(scene_event_popup, "CounterButton1", "Button") or ""
    cb2_block = node_block(scene_event_popup, "CounterButton2", "Button") or ""
    all_passed += pass_fail(
        12,
        re.search(r"^\s*visible\s*=\s*false\s*$", cb1_block, re.MULTILINE) is not None
        and re.search(r"^\s*visible\s*=\s*false\s*$", cb2_block, re.MULTILINE) is not None,
        "CounterButton1 and CounterButton2 visible = false",
        "visible = false not set on both counter buttons",
    )

    # --- SCRIPT: scripts/ui/EventPopup.gd ---
    all_passed += pass_fail(13, re.search(r"^\s*class_name\s+EventPopup\b", script_event_popup, re.MULTILINE) is not None, "class_name EventPopup")
    all_passed += pass_fail(
        14,
        re.search(r"^\s*signal\s+dismissed\s*\(\s*event_id\s*:\s*String\s*\)", script_event_popup, re.MULTILINE) is not None,
        "signal dismissed(event_id: String)",
    )
    all_passed += pass_fail(
        15,
        re.search(r"^\s*const\s+AUTO_DISMISS_SECS_MAJOR\s*:\s*float\s*=\s*[0-9]+(?:\.[0-9]+)?\s*$", script_event_popup, re.MULTILINE) is not None,
        "AUTO_DISMISS_SECS_MAJOR float constant",
    )
    all_passed += pass_fail(
        16,
        re.search(r"^\s*const\s+AUTO_DISMISS_SECS_CRISIS\s*:\s*float\s*=\s*[0-9]+(?:\.[0-9]+)?\s*$", script_event_popup, re.MULTILINE) is not None,
        "AUTO_DISMISS_SECS_CRISIS float constant",
    )
    all_passed += pass_fail(
        17,
        re.search(r"^\s*const\s+TIER_COLOUR_MAJOR\b", script_event_popup, re.MULTILINE) is not None
        and re.search(r"^\s*const\s+TIER_COLOUR_CRISIS\b", script_event_popup, re.MULTILINE) is not None
        and re.search(r"^\s*const\s+TIER_COLOUR_FALLBACK\b", script_event_popup, re.MULTILINE) is not None,
        "all tier colour constants declared",
        "missing one or more tier colour constants",
    )
    all_passed += pass_fail(18, re.search(r"^\s*func\s+initialise\s*\(", script_event_popup, re.MULTILINE) is not None, "func initialise(")
    init_block = function_block(script_event_popup, "initialise") or ""
    all_passed += pass_fail(19, "GameState.tone_stage" in init_block, "initialise() references GameState.tone_stage")
    all_passed += pass_fail(20, "DataManager.get_countermeasure(" in script_event_popup, "CHECK 20 — DataManager.get_countermeasure( called somewhere in EventPopup.gd")
    all_passed += pass_fail(
        21,
        "event_data.get(\"aria_comments\"" in init_block
        or "event_data['aria_comments']" in init_block
        or 'event_data["aria_comments"]' in init_block,
        'initialise() references event_data aria_comments access',
    )
    all_passed += pass_fail(22, re.search(r"^\s*func\s+_auto_dismiss\s*\(", script_event_popup, re.MULTILINE) is not None, "func _auto_dismiss(")
    dismiss_block = function_block(script_event_popup, "_dismiss") or ""
    all_passed += pass_fail(
        23,
        re.search(r"^\s*func\s+_dismiss\s*\(", script_event_popup, re.MULTILINE) is not None
        and "dismissed.emit(" in dismiss_block,
        "func _dismiss( and dismissed.emit(",
        "_dismiss missing or dismissed.emit not called",
    )
    all_passed += pass_fail(24, "queue_free()" in dismiss_block, "_dismiss() calls queue_free()")
    all_passed += pass_fail(
        25,
        re.search(r"^\s*var\s+_dismissed\s*:\s*bool\b", script_event_popup, re.MULTILINE) is not None
        or re.search(r"^\s*var\s+_dismissed\b", script_event_popup, re.MULTILINE) is not None,
        "_dismissed guard variable present",
    )
    all_passed += pass_fail(
        26,
        len(re.findall(r"EventEngine\.resolve_event\s*\(", script_event_popup)) >= 2,
        "EventEngine.resolve_event called at least twice",
    )
    process_block = function_block(script_event_popup, "_process") or ""
    all_passed += pass_fail(
        27,
        "6.0" not in process_block and "30.0" not in process_block and "90.0" not in process_block,
        "no raw timeout literals in _process()",
        "found one of 6.0/30.0/90.0 in _process()",
    )

    # --- SCRIPT: scripts/ui/EventPopupManager.gd ---
    all_passed += pass_fail(28, re.search(r"^\s*class_name\s+EventPopupManager\b", script_event_popup_manager, re.MULTILINE) is not None, "class_name EventPopupManager")
    all_passed += pass_fail(
        29,
        re.search(
            r'^\s*const\s+POPUP_SCENE\b.*preload\("res://scenes/ui/event_popup\.tscn"\)',
            script_event_popup_manager,
            re.MULTILINE,
        )
        is not None,
        'POPUP_SCENE preload("res://scenes/ui/event_popup.tscn")',
    )
    all_passed += pass_fail(
        30,
        re.search(r"^\s*const\s+TICKER_HEIGHT\s*:\s*int\s*=\s*28\s*$", script_event_popup_manager, re.MULTILINE) is not None,
        "TICKER_HEIGHT int = 28",
    )
    all_passed += pass_fail(
        31,
        re.search(r"^\s*const\s+MAX_VISIBLE_POPUPS\s*:\s*int\s*=\s*3\s*$", script_event_popup_manager, re.MULTILINE) is not None,
        "MAX_VISIBLE_POPUPS int = 3",
    )
    ready_block = function_block(script_event_popup_manager, "_ready") or ""
    all_passed += pass_fail(32, "EventBus.event_activated.connect(" in ready_block, "EventBus.event_activated.connect( in _ready()")
    all_passed += pass_fail(33, "EventBus.event_expired.connect(" in ready_block, "EventBus.event_expired.connect( in _ready()")
    all_passed += pass_fail(
        34,
        check_minor_guard_in_on_event_activated(script_event_popup_manager),
        'MINOR guard and early return in _on_event_activated',
    )
    all_passed += pass_fail(35, re.search(r"^\s*func\s+_reflow_positions\s*\(", script_event_popup_manager, re.MULTILINE) is not None, "func _reflow_positions defined")
    all_passed += pass_fail(36, "is_instance_valid(" in script_event_popup_manager, "is_instance_valid( used")
    activated_block = function_block(script_event_popup_manager, "_on_event_activated") or ""
    all_passed += pass_fail(37, "popup.initialise(" in activated_block, "popup.initialise( in _on_event_activated")
    all_passed += pass_fail(38, "popup.dismissed.connect(" in activated_block, "popup.dismissed.connect( in _on_event_activated")

    # --- SCENE FILE: scenes/ui/hud.tscn ---
    all_passed += pass_fail(39, node_exists(scene_hud, "EventPopupManager", "Node"), '"EventPopupManager" node exists in hud.tscn')
    manager_block = node_block(scene_hud, "EventPopupManager", "Node") or ""
    all_passed += pass_fail(
        40,
        re.search(r'^\s*script\s*=\s*ExtResource\("2_event_popup_manager"\)\s*$', manager_block, re.MULTILINE) is not None
        and 'path="res://scripts/ui/EventPopupManager.gd"' in scene_hud,
        "EventPopupManager script res://scripts/ui/EventPopupManager.gd attached",
        "missing script assignment or ext_resource path",
    )

    # --- SCRIPT: scripts/ui/HUD.gd ---
    all_passed += pass_fail(
        41,
        re.search(r"^\s*@?onready\s+var\s+_event_popup_manager\b", script_hud, re.MULTILINE) is not None
        or re.search(r"^\s*var\s+_event_popup_manager\b", script_hud, re.MULTILINE) is not None,
        "_event_popup_manager reference exists",
    )

    total_checks = 41
    print(f"{all_passed}/{total_checks} checks passed")
    return 0 if all_passed == total_checks else 1


if __name__ == "__main__":
    sys.exit(main())
