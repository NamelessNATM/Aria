#!/usr/bin/env python3
from __future__ import annotations

import re
import sys
from pathlib import Path


ROOT = Path(__file__).resolve().parent.parent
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


def node_header_match(scene_text: str, name: str, node_type: str) -> re.Match[str] | None:
    pattern = re.compile(
        r'^\[node name="' + re.escape(name) + r'" type="' + re.escape(node_type) + r'".*\]$',
        re.MULTILINE,
    )
    return pattern.search(scene_text)


def node_exists(scene_text: str, name: str, node_type: str) -> bool:
    return node_header_match(scene_text, name, node_type) is not None


def node_block(scene_text: str, name: str, node_type: str) -> str | None:
    header_match = node_header_match(scene_text, name, node_type)
    if not header_match:
        return None
    start = header_match.end()
    next_node = re.search(r"^\[node ", scene_text[start:], re.MULTILINE)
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


def has_property(block: str, prop: str, value_pattern: str) -> bool:
    return re.search(r"^\s*" + re.escape(prop) + r"\s*=\s*" + value_pattern + r"\s*$", block, re.MULTILINE) is not None


def strip_const_decls(script_text: str) -> str:
    lines = script_text.splitlines(keepends=True)
    out: list[str] = []
    in_const_array = False
    bracket_depth = 0
    for line in lines:
        if in_const_array:
            bracket_depth += line.count("[") - line.count("]")
            if bracket_depth <= 0:
                in_const_array = False
            continue
        if re.match(r"^\s*const\s+\w+\b", line):
            if "[" in line and "]" not in line:
                in_const_array = True
                bracket_depth = line.count("[") - line.count("]")
            continue
        out.append(line)
    return "".join(out)


def func_body_has_raw_hex(script_text: str, hex_literal: str) -> bool:
    for func_match in re.finditer(
        r"^func\s+\w+\s*\([^)]*\)\s*(?:->\s*[^\n:]+)?\s*:\n(?P<body>.*?)(?=^func\s+\w+\s*\(|\Z)",
        script_text,
        re.MULTILINE | re.DOTALL,
    ):
        body = func_match.group("body")
        if hex_literal in body:
            return True
    return False


def main() -> int:
    passed_count = 0
    scene_text = read_text(SCENE_HUD)
    script_text = read_text(SCRIPT_HUD)

    news_ticker_block = node_block(scene_text, "NewsTicker", "Control") or ""
    ticker_bg_block = node_block(scene_text, "TickerBackground", "ColorRect") or ""
    ticker_label_block = node_block(scene_text, "TickerLabel", "Label") or ""
    ticker_border_block = node_block(scene_text, "TickerBorder", "ColorRect") or ""
    regulation_bar_block = node_block(scene_text, "RegulationBar", "ProgressBar") or ""
    regulation_rate_block = node_block(scene_text, "RegulationRateLabel", "Label") or ""

    passed_count += pass_fail(1, node_exists(scene_text, "NewsTicker", "Control"), '"NewsTicker" node type "Control"', "node missing")
    passed_count += pass_fail(2, node_exists(scene_text, "TickerBackground", "ColorRect"), '"TickerBackground" node type "ColorRect"', "node missing")
    passed_count += pass_fail(3, node_exists(scene_text, "TickerLabel", "Label"), '"TickerLabel" node type "Label"', "node missing")
    passed_count += pass_fail(4, node_exists(scene_text, "TickerBorder", "ColorRect"), '"TickerBorder" node type "ColorRect"', "node missing")
    passed_count += pass_fail(5, has_property(news_ticker_block, "anchor_right", r"1\.0"), "NewsTicker anchor_right = 1.0", "property mismatch")
    passed_count += pass_fail(6, has_property(news_ticker_block, "offset_bottom", r"28\.0"), "NewsTicker offset_bottom = 28.0", "property mismatch")
    passed_count += pass_fail(7, has_property(news_ticker_block, "mouse_filter", r"2"), "NewsTicker mouse_filter = 2", "property mismatch")
    passed_count += pass_fail(8, has_property(ticker_border_block, "offset_top", r"-1\.0"), "TickerBorder offset_top = -1.0", "property mismatch")
    passed_count += pass_fail(9, has_property(ticker_label_block, "vertical_alignment", r"1"), "TickerLabel vertical_alignment = 1", "property mismatch")
    passed_count += pass_fail(10, has_property(ticker_label_block, "clip_text", r"false"), "TickerLabel clip_text = false", "property mismatch")

    news_match = node_header_match(scene_text, "NewsTicker", "Control")
    manager_match = node_header_match(scene_text, "EventPopupManager", "Node")
    order_ok = bool(news_match and manager_match and news_match.start() < manager_match.start())
    passed_count += pass_fail(
        11,
        order_ok,
        "NewsTicker declared before EventPopupManager",
        "node declaration order mismatch",
    )
    passed_count += pass_fail(12, has_property(regulation_bar_block, "offset_top", r"36\.0"), "RegulationBar offset_top = 36.0", "property mismatch")
    passed_count += pass_fail(13, has_property(regulation_bar_block, "offset_bottom", r"52\.0"), "RegulationBar offset_bottom = 52.0", "property mismatch")
    passed_count += pass_fail(14, has_property(regulation_rate_block, "offset_top", r"36\.0"), "RegulationRateLabel offset_top = 36.0", "property mismatch")
    passed_count += pass_fail(15, has_property(regulation_rate_block, "offset_bottom", r"52\.0"), "RegulationRateLabel offset_bottom = 52.0", "property mismatch")

    passed_count += pass_fail(16, re.search(r"^\s*const\s+TICKER_SCROLL_SPEED\b", script_text, re.MULTILINE) is not None, "TICKER_SCROLL_SPEED constant declared")
    passed_count += pass_fail(
        17,
        re.search(r"^\s*const\s+TICKER_HEIGHT\s*:\s*int\s*=\s*28\b", script_text, re.MULTILINE) is not None,
        "TICKER_HEIGHT constant declared as 28",
    )
    passed_count += pass_fail(
        18,
        re.search(r"^\s*const\s+TICKER_FONT_COLOURS\b", script_text, re.MULTILINE) is not None and '#CCDDFF' in script_text,
        "TICKER_FONT_COLOURS declared and contains #CCDDFF",
    )
    passed_count += pass_fail(
        19,
        re.search(r"^\s*const\s+TICKER_BG_OPACITIES\b", script_text, re.MULTILINE) is not None and re.search(r"\b0\.70\b", script_text) is not None,
        "TICKER_BG_OPACITIES declared and contains 0.70",
    )
    passed_count += pass_fail(
        20,
        re.search(r"^\s*const\s+TICKER_DIVIDERS\b", script_text, re.MULTILINE) is not None and '"◆"' in script_text,
        'TICKER_DIVIDERS declared and contains "◆"',
    )
    passed_count += pass_fail(
        21,
        re.search(r"^\s*@onready\s+var\s+_ticker_label\b.*\$NewsTicker/TickerLabel\s*$", script_text, re.MULTILINE) is not None,
        "@onready _ticker_label -> $NewsTicker/TickerLabel",
    )
    passed_count += pass_fail(
        22,
        re.search(r"^\s*@onready\s+var\s+_ticker_bg\b.*\$NewsTicker/TickerBackground\s*$", script_text, re.MULTILINE) is not None,
        "@onready _ticker_bg -> $NewsTicker/TickerBackground",
    )
    passed_count += pass_fail(
        23,
        re.search(r"^\s*@onready\s+var\s+_ticker_border\b.*\$NewsTicker/TickerBorder\s*$", script_text, re.MULTILINE) is not None,
        "@onready _ticker_border -> $NewsTicker/TickerBorder",
    )
    passed_count += pass_fail(
        24,
        re.search(r"^\s*var\s+_ticker_queue\b.*Array", script_text, re.MULTILINE) is not None,
        "_ticker_queue declared as Array",
    )
    passed_count += pass_fail(25, re.search(r"^\s*var\s+_ticker_scroll_x\b", script_text, re.MULTILINE) is not None, "_ticker_scroll_x declared")
    passed_count += pass_fail(26, re.search(r"^\s*var\s+_ticker_full_text\b", script_text, re.MULTILINE) is not None, "_ticker_full_text declared")

    ready_block = function_block(script_text, "_ready") or ""
    passed_count += pass_fail(27, "EventBus.minor_event_fired.connect(" in ready_block, "EventBus.minor_event_fired.connect in _ready()")
    event_activated_ticker_connect = re.search(
        r"EventBus\.event_activated\.connect\(\s*(_on_\w*ticker\w*)\s*\)",
        ready_block,
    ) is not None
    passed_count += pass_fail(28, event_activated_ticker_connect, "EventBus.event_activated.connect to ticker handler in _ready()")
    passed_count += pass_fail(29, "_apply_ticker_stage_style(" in ready_block, "_apply_ticker_stage_style( called in _ready()")

    passed_count += pass_fail(30, function_block(script_text, "_rebuild_ticker_text") is not None, "_rebuild_ticker_text() defined")
    passed_count += pass_fail(31, function_block(script_text, "_apply_ticker_stage_style") is not None, "_apply_ticker_stage_style() defined")
    passed_count += pass_fail(32, function_block(script_text, "_enqueue_ticker") is not None, "_enqueue_ticker() defined")
    passed_count += pass_fail(33, function_block(script_text, "_on_minor_event_fired") is not None, "_on_minor_event_fired() defined")
    passed_count += pass_fail(34, function_block(script_text, "_on_event_activated_ticker") is not None, "_on_event_activated_ticker() defined")

    process_block = function_block(script_text, "_process") or ""
    passed_count += pass_fail(35, "TICKER_SCROLL_SPEED" in process_block, "_process() contains TICKER_SCROLL_SPEED")
    passed_count += pass_fail(36, "_ticker_scroll_x" in process_block and "delta" in process_block, "_process() contains _ticker_scroll_x and delta")
    passed_count += pass_fail(37, "_ticker_label.position.x" in process_block, "_process() sets _ticker_label.position.x")

    minor_block = function_block(script_text, "_on_minor_event_fired") or ""
    activated_ticker_block = function_block(script_text, "_on_event_activated_ticker") or ""
    rebuild_block = function_block(script_text, "_rebuild_ticker_text") or ""
    style_block = function_block(script_text, "_apply_ticker_stage_style") or ""

    passed_count += pass_fail(38, "DataManager.get_event(" in minor_block, "_on_minor_event_fired() calls DataManager.get_event(")
    passed_count += pass_fail(39, "_enqueue_ticker(" in minor_block, "_on_minor_event_fired() calls _enqueue_ticker(")
    passed_count += pass_fail(40, "_enqueue_ticker(" in activated_ticker_block, "_on_event_activated_ticker() calls _enqueue_ticker(")
    passed_count += pass_fail(41, "TICKER_DIVIDERS" in rebuild_block, "_rebuild_ticker_text() references TICKER_DIVIDERS")
    passed_count += pass_fail(42, "TICKER_FONT_COLOURS" in style_block, "_apply_ticker_stage_style() references TICKER_FONT_COLOURS")
    passed_count += pass_fail(43, "TICKER_BG_OPACITIES" in style_block, "_apply_ticker_stage_style() references TICKER_BG_OPACITIES")

    no_raw_hex_in_funcs = (
        not func_body_has_raw_hex(script_text, 'Color("#CCDDFF")')
        and not func_body_has_raw_hex(script_text, 'Color("#AACCCC")')
        and not func_body_has_raw_hex(script_text, 'Color("#00FF88")')
    )
    passed_count += pass_fail(
        44,
        no_raw_hex_in_funcs,
        "No raw colour hex literals in method bodies",
        "found ticker hex colour literal inside a func body",
    )

    raw_process_literals = re.search(r"\b(0\.70|0\.80|0\.90)\b", process_block) is not None
    passed_count += pass_fail(
        45,
        not raw_process_literals,
        "No raw 0.70/0.80/0.90 literals in _process()",
        "found 0.70/0.80/0.90 in _process() body",
    )

    total_checks = 45
    print(f"{passed_count}/{total_checks} checks passed")
    return 0 if passed_count == total_checks else 1


if __name__ == "__main__":
    sys.exit(main())
