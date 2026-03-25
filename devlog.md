# devlog.md

All notable changes to this project are documented in this file.

This project follows Semantic Versioning.

## [0.0.1] - 2026-03-25
### Changed
- Updated HUD Compute Power panel (`CPPanel`) styling (panel StyleBoxFlat, margins, icon, label typography/alignment).
- Added glassmorphism blur layer behind `CPPanel` content via `CPBlurRect` shader, adjusted CPTotalLabel glow via LabelSettings, and fixed baseline alignment of CP rate by wrapping it in `CPRatePad`.
- Adjusted `CPPanel` to remove fixed width, updated `CPIcon` sizing/alignment flags, and tinted CPU icon cyan-blue for consistent HUD color grading.

