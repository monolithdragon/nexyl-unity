# Spike P03-T06 - Unity 7 compatibility (throwaway)

Runs the P02 sandbox (packages `com.nexyl.core`, `com.nexyl.serialization`, generator, tests, IL2CPP smoke)
on Unity 7 without touching `Sandbox/` or `Packages/`. The script copies the tracked sandbox files into
`artifacts/spikes/<Name>/project` (gitignored), switches the editor version and calls the existing `tools/` scripts.

```powershell
# Run 1: as is
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-unity7/run-spike.ps1
# Run 2: with the two workarounds applied to the copy only
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-unity7/run-spike.ps1 -Workarounds -Name unity7-run2
```

## Result (2026-11-28, 7000.0.0a22, Windows 11)

| Check | Run 1 (as is) | Run 2 (`-Workarounds`) |
|---|---|---|
| Fresh import | exit 1: 15x UAL0010/UAL0013 as errors in `Nexyl.Core` (`NexylLog`, `NexylLifecycle`, `RotatingFileLogSink`), 2 errors + 2 warnings in `com.unity.ide.rider` 3.1.0 (CS9273/CS1061/CS9258, C# 14 `field` keyword) | exit 0, 0 errors, 0 warnings, 29.4 s |
| EditMode | not run (compile errors) | 16/17: `SandboxSettingsTests.StandaloneApiCompatibility_IsNetStandard` expected `NET_Standard`, was `NET` (Unity 7 migrates the API compatibility level) |
| PlayMode | not run | 5/5 (lifecycle reset with two play mode entries passes) |
| Generator + IL2CPP smoke (`-Clean`) | failed (compile errors) | build exit 0 (140.9 s), `NEXYL_SMOKE_OK backend=IL2CPP`, generated code runs |
| Warnings as errors (A-17) | failed (restore had compile errors) | PASSED: CS0219 and CS8600 are errors in `Nexyl.Core` |

Workarounds (copy only): `com.unity.ide.rider` removed from the manifest; `Assets/Default.ruleset` sets UAL0010 and UAL0013 to `None`.

Artifacts: `artifacts/spikes/unity7-run1/`, `artifacts/spikes/unity7-run2/` (`summary.json`, `import.log`, `unity/*.xml`, `il2cpp/summary.json`, `verify/*.json`).
