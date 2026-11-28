# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-11-28

### Added
- Constants generation (`nexyl.workflow.generate_constants`, **Tools > Nexyl > Workflow > Generate Constants...**): `Tags`, `Layers`, `LayerMasks`, `SortingLayers`, `Scenes` and `SceneBuildIndices` in one class. The output is deterministic and the file is written only when its content changes. Optional `ConstantsConfig` asset (namespace, class name, output folder).
- Play from the bootstrap scene (`nexyl.workflow.set_bootstrap`, **Tools > Nexyl > Workflow > Play From Bootstrap Scene**): per-user setting in `UserSettings/Nexyl/Workflow.json`.
- Scene switcher (**Window > Nexyl > Scene Switcher**) and the commands `nexyl.workflow.list_scenes` and `nexyl.workflow.open_scene`; opening a scene never discards unsaved changes.
- Diagnostics NXL5001-NXL5004.
