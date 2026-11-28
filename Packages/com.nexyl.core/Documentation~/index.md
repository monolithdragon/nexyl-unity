# Nexyl Core

Nexyl Core is the foundation package of the Nexyl framework. Every other Nexyl package depends on it.

## Requirements

- Unity 6.6 (6000.6) or newer.
- No third-party dependencies. The package works fully offline and collects no telemetry.

## Installation

Add the package to `Packages/manifest.json` with a git URL:

```json
"com.nexyl.core": "https://github.com/<owner>/<repo>.git?path=/Packages/com.nexyl.core#com.nexyl.core/v0.1.0"
```

## Contents

| Feature | Entry point | Assembly |
|---|---|---|
| Logging | `Nexyl.Core.Logging.NexylLog` | `Nexyl.Core` |
| Diagnostics | `Nexyl.Core.Diagnostics.Diagnostic` | `Nexyl.Core` |
| Lifecycle | `Nexyl.Core.Lifecycle.NexylLifecycle` | `Nexyl.Core` |
| Stable hashing | `Nexyl.Core.Hashing.StableHash` | `Nexyl.Core` |
| Package paths | `Nexyl.Core.Editor.Paths.NexylPackagePaths` | `Nexyl.Core.Editor` |
| Scene references | `Nexyl.Core.Scenes.SceneReference` | `Nexyl.Core` |
| Commands | `Nexyl.Core.Editor.Commands.NexylCommands`, `INexylCommand` | `Nexyl.Core.Editor` |
| Safe file writes | `Nexyl.Core.Editor.IO.ProjectPaths`, `AtomicFile` | `Nexyl.Core.Editor` |

## Pages

- [Logging](logging.md)
- [Diagnostics](diagnostics.md)
- [Lifecycle](lifecycle.md)
- [Scene references](scenes.md)
- [Commands](commands.md)
- [Package paths](paths.md), including the manual check for the Assets/ install
