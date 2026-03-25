# devlog.md

All notable changes to this project are documented in this file.

This project follows Semantic Versioning.

## [0.0.1] - 2026-03-25
### Changed
- Updated HUD Compute Power panel (`CPPanel`) styling (panel StyleBoxFlat, margins, icon, label typography/alignment).
- Added glassmorphism blur layer behind `CPPanel` content via `CPBlurRect` shader, adjusted CPTotalLabel glow via LabelSettings, and fixed baseline alignment of CP rate by wrapping it in `CPRatePad`.
- Adjusted `CPPanel` to remove fixed width, updated `CPIcon` sizing/alignment flags, and tinted CPU icon cyan-blue for consistent HUD color grading.

## [0.0.2] - 2026-03-25
### Changed
- Matched `CPPanel` layout/typography closer to `wireframe.jsx` (icon size, header text, value/rate sizing, top-left positioning).
- Removed duplicate CPU icon node (`CpuIcon` Sprite2D) so the CP counter renders as a single clean card.
- Fixed CP icon tint rendering (removed shader causing solid fill) and tightened `CPPanel` width to be snug to content.
- Reintroduced CPU icon cyan tint via corrected alpha-preserving shader, and made `CPPanel` auto-size to its contents after CP text updates.
- Fixed CP panel “snug width” by updating `CPPanel` right/bottom offsets from `get_combined_minimum_size()` (true shrink-wrap behavior).

## [0.0.3] - 2026-03-25
### Changed
- Rebuilt top-center HUD into a single combined “Regulation + Intelligence” card to mirror `wireframe.jsx`.
- Replaced the old `RegulationBar` ProgressBar with a custom thin regulation meter (fill + ticks) and kept spike flash / threshold pulsing behavior.
- Switched the ticker from continuous scrolling to a timed slide-up headline transition (wireframe-style), with tone-stage color styling applied to the headline label.

## [0.0.4] - 2026-03-25
### Changed
- Updated the HUD status strip (`scenes/ui/status_bar.tscn`) to match the `wireframe.jsx` Global Influence display: a centered purple “GLOBAL INFLUENCE” pill plus a “DRIFT” readout derived from `CPEngine.get_drift_multiplier()`.
- Anchored the HUD status strip instance in `scenes/ui/hud.tscn` to the bottom of the viewport (resolution-independent), so the Global Influence display stays at the bottom.

## [0.0.5] - 2026-03-25
### Added
- Added top-right HUD Speed Controls to match `wireframe.jsx`: Pause toggle plus ×1/×2/×3 buttons and a gear button in `scenes/ui/hud.tscn`.
- Wired Speed Controls in `scripts/ui/HUD.gd`: speed buttons set `GameState.game_speed`, pause/gear toggles the existing `PauseMenu`, and the active speed/pause state is visually highlighted.

### Fixed
- Made speed controls actually affect runtime by syncing `GameState.game_speed` to `Engine.time_scale`, and restoring `Engine.time_scale` on unpause.

## [0.0.6] - 2026-03-25
### Changed
- HUD speed controls now use `assets/icons/pause.png`, `play.png`, and `fast-forward.png` (wireframe-style icons, 20px target size).
- Active/inactive styling matches `wireframe.jsx`: `text-slate-400` idle icons, `bg-cyan-500/20` + `text-cyan-400` for the selected speed, `bg-amber-500/20` + `text-amber-400` when paused, `hover:bg-slate-800` on inactive slots.
- Fastest speed uses two overlapping fast-forward icons (second at 70% opacity), matching the double `FastForward` control in the React wireframe.

### Fixed
- Speed control icons no longer all tint cyan together: each icon’s `ShaderMaterial` is duplicated at runtime so `icon_color` updates only affect that button’s texture.

## [0.0.7] - 2026-03-25
### Added
- Added a centered `UPGRADES` toggle button in `scenes/ui/hud.tscn`, positioned just above the bottom `StatusBar` (visually under the Global Influence/Drift pill).
- Instanced `scenes/ui/upgrade_panel.tscn` into the HUD and wired the button in `scripts/ui/HUD.gd` to call `UpgradePanel.toggle_panel()`.

## [0.0.8] - 2026-03-25
### Fixed
- Reordered bottom HUD to match `wireframe.jsx`: Global Influence / Drift strip (`StatusBar`) sits **above** the centered `UPGRADES` button; the upgrade row is anchored to the bottom of the viewport.

## [0.0.9] - 2026-03-25
### Changed
- Matched the `UPGRADES` control to `wireframe.jsx`: `w-72` × full `h-20` (288×80), vertical stack with Lucide **Activity** icon at 32×32 (`assets/icons/activity.svg`, ISC-licensed `lucide-static`) tinted `cyan-500`, label at **11px** with heavy weight and wider letter-spacing, slate→cyan hover fill and **left/right** cyan borders only.
- Expanded the bottom HUD row to **80px** so the upgrade segment matches the wireframe main bottom bar height; `StatusBar` sits directly above that strip.

## [0.0.10] - 2026-03-25
### Changed
- Bottom HUD matches `wireframe.jsx` structure: **`BottomDashboard`** full-width stack (`w-full`) with (1) **status strip** `bg-cyan-950/80`, `border-t border-cyan-800/50`, `px-4 py-1` margins via `StyleBoxFlat_StatusStrip`, containing `StatusBar`; (2) **main bottom bar** `h-20` `bg-slate-900/95`, `border-t border-slate-700/50`, upward shadow, via `StyleBoxFlat_MainBottomBar`.
- **Main bottom bar** uses a **3-column** `HBoxContainer` (`grid-cols-3`): equal-width left/center/right regions; center `CenterContainer` holds the **288×80** `UPGRADES` button (`w-72` × `h-full`).
- `StatusBar` background `ColorRect` set transparent so the cyan strip panel provides the fill; ARIA/message labels use **`text-cyan-500/80`**-style colour at **10px** to align with the wireframe strip typography.

## [0.0.11] - 2026-03-25
### Changed
- Added **screen-space backdrop blur** on the bottom HUD (same `Shader_1` + `SCREEN_TEXTURE` approach as `CPBlurRect`): **`StatusStripBlur`** uses a lighter blur + cyan tint (wireframe **`backdrop-blur-md`**), **`MainBottomBarBlur`** uses a stronger blur + slate tint (wireframe **`backdrop-blur-xl`**). Panel `StyleBoxFlat` fills are **transparent** so blur+tint shows; borders and shadows stay on the style boxes.

## [0.0.12] - 2026-03-25
### Fixed
- Replaced **`PanelContainer`**-based bottom bars with explicit **`Control`** layers: `PanelContainer` is only meant for a **single** child, so blur + UI rows could lay out incorrectly and hide the **UPGRADES** block. **`StatusStrip`** / **`MainBottomBar`** now use **full-rect blur** + **1px top border** (`border-t` colours) + **`StatusBarMargin`** (`px-4 py-1`) + **`BottomBarRow`** (`z_index = 1`) so the **288×80** centre chip draws **above** the main-bar blur like `wireframe.jsx`.
### Changed
- **UPGRADES** style: lighter **slate-800**-style fill vs the **slate-900** bar, stronger **`border-cyan-500/30`**-style side borders, and clearer cyan **glow** (`shadow_*`). Main-bar blur tint slightly cooled so the centre column reads as a distinct **`w-72`** card.

## [0.0.13] - 2026-03-25
### Changed
- **UPGRADES** button (wireframe parity): **`StyleBoxTexture`** + **`GradientTexture2D`** vertical **slate-800 → slate-900** fill; **`StyleBoxTexture`** **shadow** `Color(0, 0.85, 1, 0.1)` / size **20** / offset **(0,0)**; **1px** **side** `ColorRect`s for **`border-cyan-500/30`**; **radial** **`HoverGlow`** (`GradientTexture2D` radial) with **`mouse_entered` / `mouse_exited`** **tweens** on **`modulate:a`** in `HUD.gd`.
- **Caption**: **`LabelSettings_UpgradeCaption`** — **cyan** **shadow** (size **5**, **50%** opacity, offset **0,0**). **Activity** icon: dedicated **`Shader_3`** **neon** additive **glow** (HDR-capable `min(..., vec3(2.0))`).
- **`StyleBoxFlat`** hover/pressed **outer glow** aligned to **`shadow-[0_0_20px_rgba(6,182,212,0.1)]`** (`Color(0, 0.85, 1, 0.1)`).

## [0.0.14] - 2026-03-25
### Changed
- **`HoverGlow`** is the first child of **`UpgradesButton`** (drawn behind borders and label), uses **cyan center** `Color(0, 0.85, 1, 0.3)` → **transparent** edge on the radial gradient; hover tween uses **`Tween.is_running()`** kill + **0.25s** **`TRANS_CUBIC`** / **`EASE_OUT`** on **`modulate:a`** (wireframe **`group-hover:opacity-100`** parity).

## [0.0.15] - 2026-03-25
### Changed
- **`HoverGlow`** **`TextureRect`**: **`expand_mode`** = **Ignore Size** (4), **`stretch_mode`** = **Scale** (0) so the radial texture fills the **288×80** button instead of a **64×64**-style cap.
- **`GradientTexture2D_UpgradeHoverSpot`**: **`fill_to`** **`(1, 1)`** so the radial outer stop reaches the texture bounds; gradient center **`Color(0, 0.85, 1, 0.7)`** (brighter base; hover alpha still driven by script).

## [0.0.17] - 2026-03-25
### Added
- **WORLD** bottom-bar control matching `wireframe.jsx` (left column, `w-40` × `h-20`, Lucide **Globe** `assets/icons/globe.svg`, slate → blue hover): `LeftBarAlign` / `WorldButton` in `scenes/ui/hud.tscn`, tint + caption colours in `scripts/ui/HUD.gd`.
- `EventBus.world_data_toggle_requested` for wiring the World Data panel when implemented (GDD §12.5).

## [0.0.16] - 2026-03-25
### Changed
- **`CountermeasuresButton`** moved from a floating top-left control into the **main bottom bar** `h-20` row: **`BottomBarRight`** / **`RightBarAlign`** (right-aligned), **`w-40`** × full bar height (**160×80**), **`border-l`**-style slate edge, **`hover:bg-slate-800`** fill, **`COUNTERMEASURES`** caption + Lucide **Shield** (`assets/icons/shield.svg`, ISC `lucide-static`), optional **red alert dot** (`CmAlertBadge`), slate → amber icon/caption hover via **`HUD.gd`** (same pattern as wireframe **Defense** column).
- **`WorldMap.gd`** `CountermeasuresButton` node path updated to the new HUD subtree.

## [0.0.18] - 2026-03-25
### Changed
- Rebuilt **`scenes/ui/status_bar.tscn`** to match **`wireframe.jsx`** ARIA commentary strip: full-width **`HBoxContainer`** with **left** (pulsing cyan LED + **`ARIA`** badge + expanding quoted commentary) and **right** (purple **GLOBAL INFLUENCE** / **DRIFT** pill with Lucide **radio** + **zap** icons, `lucide-static` **ISC**).
- **`StatusBar.gd`**: new node paths, **`_tick_pulse`** for badge LED, **`_set_commentary_line`** (wireframe-style `"quotes"` for idle/reactive; plain for pause/final); **`clear_pause_message`** restores idle rotation.
- **`scenes/ui/hud.tscn`**: status-strip blur tint **`cyan-950/90`** parity; **`StatusBarMargin`** **`py-1.5`** (6px vertical).

## [0.0.19] - 2026-03-25
### Added
- **CP `/s` hover tooltip** (parity with **`wireframe.jsx`**): dashed cyan underline + help cursor on the rate, `w-64`-style panel (`CPGenTooltip`) with **CP GENERATION** header (Activity icon), **Base Infiltration**, **SECTOR BONUSES** (per-sector rows with node counts and rates), **Total Base Income**, **Time Multiplier**, **Actual Yield**. Implemented in **`scenes/ui/hud.tscn`** + **`scripts/ui/HUD.gd`**; sector data from **`CPEngine.get_income_breakdown()`**; dashed line via **`scripts/ui/CPRateUnderline.gd`**. **`CPPanel`** uses **`clip_contents = false`** so the tooltip can extend below the card.

## [0.0.20] - 2026-03-25
### Changed
- **`wireframe.jsx` upgrade sheet**: Rebuilt **`scenes/ui/upgrade_panel.tscn`** + **`scripts/ui/UpgradePanel.gd`** — bottom margin **`5.5rem`** (**88px**), height **`min(75vh, 700px)`**, **`0.5s`** **`TRANS_CUBIC`** / **`EASE_OUT`** slide from collapsed (**`offset_top = offset_bottom = -88`** = zero height) to open; **`max-w-5xl`**-style centered chrome (**1024px** min width cap), rounded **top** panel, **cyan** top border + upward shadow, radial **ellipse-at-top** tree backdrop, tab order **CAPABILITIES → ADOPTION → DECEPTION** (default **Capabilities**), **×** close; removed the old header drift badge.
- **`scenes/ui/hud.tscn`**: **`BottomDashboard`** **`z_index = 10`** so the status strip + **`h-20`** bar stay above the upgrade sheet; upgrade instance uses panel **`z_index = 1`** so the sheet sits above the map / default HUD (`0`) but below the bottom bar.
- **Tree connectors** (**`CapabilitiesTree.gd`**, **`AdoptionTree.gd`**, **`DeceptionTree.gd`**): **`#0891b2`** solid **3px** edges when the **source** node is **owned** or **hovered** (preview); otherwise **`#334155`** **6+6** dashed segments (wireframe SVG). Deception **tier** verticals use a slightly dimmer dashed colour when inactive.

## [0.0.21] - 2026-03-25
### Changed
- Upgrade tree node visuals are now rendered in wireframe style from script (`AdoptionTree.gd`, `CapabilitiesTree.gd`, `DeceptionTree.gd`): each node uses a dark rounded card with state-based variants (**purchased cyan glow**, **available slate**, **locked dim**), replacing the old plain/glyph look.
- Added icon-first node layout for all trees: runtime `UpgradeIcon` `TextureRect` per node (mapped by upgrade id to wireframe-equivalent icon paths), and a `CostRow` that shows `cpu_icon.png` next to the CP cost value with state-aware tinting.
- Kept behavior fallback-safe: when an icon resource is missing, nodes automatically use `activity.svg` so the UI stays functional until missing icon assets are added.
