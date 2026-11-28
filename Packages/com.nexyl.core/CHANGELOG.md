# Changelog

All notable changes to this package are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.2.0] - 2026-11-28

### Added
- Command layer (editor, `Nexyl.Core.Editor.Commands`): `INexylCommand`, `CommandKind`, `CommandArguments`, `CommandContext`, `CommandRunner`, `CommandCatalog`, `CommandResult` (JSON envelope `nexyl.command-result/1`), `CommandStatus`, `JsonWriter`, `IJsonWritable`, `IPlanSummary` and `CommandLineRequest`. Destructive commands only plan unless `confirm=true` is given. `NexylCommands` discovers commands with `TypeCache` and runs them from code (`Run`) or for a person (`RunInteractive`: dry-run, confirmation, confirmed run). Batchmode entry point `CommandLineEntry.Run`; built-in command `nexyl.core.list_commands`; menu **Tools > Nexyl > Commands > Copy Command List as JSON**.
- Optional Unity Pipeline adapter `Nexyl.Core.Editor.Pipeline`: compiles only when `com.unity.pipeline` 1.0.0 or newer is installed (Version Defines, `NEXYL_HAS_PIPELINE`) and adds `unity command nexyl list` and `unity command nexyl run`. `CommandArguments.TryParseInline` parses `name=value;name=value`.
- `SceneReference` (runtime, `Nexyl.Core.Scenes`, FR-CORE-08): stores the scene GUID and path; in the editor the path follows renames, a player uses the stored path. Scene field drawer (UI Toolkit with IMGUI fallback), command `nexyl.core.refresh_scene_references` (**Tools > Nexyl > Scenes > Refresh Scene References...**) for assets, automatic refresh of references inside built scenes, and a build warning for stale asset references.
- `Identifiers` (editor, `Nexyl.Core.Editor.Text`): PascalCase identifiers from free text and qualified-name validation for generated code.
- Safe file writes (editor, `Nexyl.Core.Editor.IO`): `ProjectPaths.TryResolve` rejects absolute paths, `..`, paths outside the project and links; `AtomicFile.WriteAllText` and `WriteAllTextIfChanged`.
- Diagnostics NXL0302 (path rejected), NXL0401 (command not found), NXL0402 (invalid argument), NXL0403 (command threw), NXL0404 (invalid command definition).
- Performance baseline tests (category `Performance`, excluded by default).

### Fixed
- Unity 7 compatibility: `NexylLog`, `NexylLifecycle`, `RotatingFileLogSink` and the internal lifecycle hooks declare `[NoAutoStaticsCleanup]`, because their static state is reset by `NexylLifecycle`. The Unity 7 UAL0010/UAL0013 analyzers no longer break the build.

### Changed
- **Minimum Unity version is 6000.6** (`"unity": "6000.6"`, was 6000.3). Code unloading uses only the Lifecycle Management API (`OnCodeUnloading`); the Unity 6.3–6.4 `AssemblyReloadEvents` path is removed.
- `EditorLoggingBootstrap.Install` is internal (it was private) so that the performance tests can call it. No public API change.

## [0.1.0] - 2026-11-28

### Added
- Package skeleton: runtime, editor and test assemblies.
- `StableHash`: deterministic 64-bit FNV-1a hash over UTF-8, with `ToHex` in the persisted form (16 lowercase hex characters).
- `Diagnostic`, `DiagnosticLocation`, `Severity` and `DiagnosticCodes`: `NXL####` diagnostics with code ranges. Core codes NXL0101, NXL0102, NXL0201 and NXL0301.
- `NexylLog`: levels, hierarchical category levels and an allocation-free disabled path. `ILogSink`, `LogEntry`, `LogLevel`, `RingBufferLogSink` (2,000 entries) and `RotatingFileLogSink` (5 MB x 5 files). The Console sink receives only Warning and Error. In the editor, the file log goes to `Logs/Nexyl/`.
- `NexylLifecycle`: registered static state resets on every Play mode entry, and code-unloading callbacks (Unity 6.5+ Lifecycle Management API, `AssemblyReloadEvents` on 6.3–6.4).
- `NexylPackagePaths` (editor): package root resolution for `Packages/` and `Assets/` installs.
- `NexylCoreInfo.PackageName`.
