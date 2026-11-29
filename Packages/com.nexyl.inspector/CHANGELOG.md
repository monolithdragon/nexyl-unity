# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.2.0] - 2026-11-29

### Added
- Expressions in conditions (`"@..."`, D-062): members, nested field paths, literals, enum values, `! && ||`, comparisons; compiled once per type, allocation-free, no reflection on the hot path. Diagnostics NXL2008 (syntax) and NXL2009 (binding).
- Generated layout format 2: typed readers for expression members and `property` rows (formats 1 and 2 are read).
- `[ShowInInspector]` (FR-INS-06): properties and non-serialized fields in the inspector, editable with Undo also for non-serialized state (hidden Undo record, D-064), prefab overrides for serialized fields a setter writes, multi-object editing. Static members, getter-only members and unsupported types are read-only.
- `[Button]` methods with parameters (int, long, float, double, bool, string, enum, Unity object).
- Wave 1 condition, `ReadOnly`, `InfoBox`, `OnValueChanged` and group attributes can be placed on properties.
- Nexyl attributes on members of nested `[Serializable]` classes (up to 4 levels): a foldout of the members, conditions and expressions relative to the nested object, Undo, prefab overrides and multi-object editing on the nested paths.

- Wave 2 attributes (FR-INS-08): `TabGroup`, `ValueDropdown`, `TypePicker` (polymorphic `[SerializeReference]` type picker), `ValidateInput`, `InlineEditor`, `AssetsOnly`, `SceneObjectsOnly`, `MinMaxSlider`, `PreviewField`. Diagnostics NXL2010 and NXL2011.

### Changed
- NXL2003 is no longer reported.
- A `[SerializeReference]` value written to several selected objects gives each object its own instance.

## [0.1.0] - 2026-11-29

### Added
- Wave 1 attributes (`Nexyl.Inspector`, editor-only): `ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, `ReadOnly`, `Required`, `InfoBox`, `OnValueChanged`, `Button`, `FoldoutGroup`, `BoxGroup`, `HorizontalGroup`; base classes `NexylPropertyAttribute`, `ConditionAttribute`, `PropertyGroupAttribute`; `InfoMessageType`.
- Property tree for one or more objects on Unity serialization; every write goes through `SerializedProperty` (Undo, prefab overrides, multi-object editing). Buttons and change callbacks record Undo and prefab instance modifications.
- Prioritized drawer chain with drawer isolation: a failing drawer falls back to Unity's `PropertyField` and is reported once (NXL2001).
- `Nexyl.Inspector.Generator` (Roslyn source generator, editor-only output): a per-type `CustomEditor` and a reflection-free layout for every attributed type. A fallback editor and a field-level property drawer cover the other cases.
- Commands `nexyl.inspector.describe` and `nexyl.inspector.set_enabled`; menu **Tools > Nexyl > Inspector > Enable Nexyl Inspector**.
- Diagnostics NXL2001-NXL2007, NXL2101.
- Infrastructure for generated code (do not use directly): `NexylGeneratedLayoutAttribute`, `NexylEditorHook`.
