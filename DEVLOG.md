# Devlog — ARIA changelog

All notable changes to this project are recorded here using **[Semantic Versioning](https://semver.org/)** (SemVer: `MAJOR.MINOR.PATCH`). Pre-1.0 releases denote incremental development milestones; bump **MINOR** when a WBS phase slice ships meaningful scope, **PATCH** for fixes and small adjustments.

---

## [Unreleased]

- _(none)_

---

## [0.1.0] — 2026-03-22

**WBS:** Phase 0.1 — Repository & project init (complete). All other WBS tasks remain open.

### Added

- Godot 4 project **Aria** with folder layout: `scenes/`, `scripts/`, `assets/`, `data/`, `audio/` (placeholder `.gitkeep` where empty).
- Entry scene `scenes/main.tscn` wired as `run/main_scene` in `project.godot`.
- Git repository with Godot-oriented `.gitignore`.
- Display setup: viewport **1920×1080**, window mode, `canvas_items` stretch with expand aspect (`project.godot`).
- `GDD_VERSION` file pinning design doc revision (**1.1**) with `GDD.md` in project root.
- This devlog for ongoing session and version notes.

### Notes

- **Engine:** Godot **4.6** (Forward Plus), per `project.godot` `config/features`.
