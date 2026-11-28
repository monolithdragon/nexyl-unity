# Spike P03-T05 - Optional Unity Pipeline adapter (throwaway)

`Spike.Pipeline.Core` stands for the Nexyl command layer and knows nothing about the Pipeline.
`Spike.Pipeline.Adapter` is the leaf adapter: `versionDefines` on `com.unity.pipeline` (`1.0.0` -> `NEXYL_HAS_PIPELINE`)
plus `defineConstraints: ["NEXYL_HAS_PIPELINE"]`; it references only `Unity.Pipeline.Attributes`.
`Spike.Pipeline.Probe` (same constraint) checks discovery through the public `CommandRegistry.DiscoverCommands()`.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-pipeline/run-spike.ps1
```

## Result (2026-11-28, 6000.6.11f1)

| Variant | Manifest | Adapter compiled | Errors / warnings (all assemblies) | Discovery |
|---|---|---|---|---|
| A | no `com.unity.pipeline` | no | 0 / 0 | - |
| B | `com.unity.pipeline` 1.0.1 | yes | 0 / 0 | `nexyl.spike scan` found among 197 commands; direct call `Success`, result `{"command":"nexyl.spike.scan","dryRun":true}` |
| C | `com.unity.pipeline` 0.10.0-exp.1 | no (below the version expression) | 0 / 0 | - |

Facts read from the package (1.0.1, Unity Terms of Service licence): `[CliCommand]`, `[CliArg]`, `CommandEffect`,
`ExitCode`, `CommandContext` are in `Unity.Pipeline.Attributes` (namespace `Unity.Pipeline.Commands`, no define
constraints); `CommandRegistry` is in `Unity.Pipeline` (editor and selected dev builds). The package documentation
("Shipping commands from another package") recommends exactly this versionDefines + defineConstraints pattern.
Output: `artifacts/spikes/pipeline/{A-none,B-current,C-old}/result.json`, `summary.json`.
