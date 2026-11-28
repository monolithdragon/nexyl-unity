# Nexyl

Nexyl is a first-party Unity framework with editor tooling and a thin runtime foundation. It has no third-party dependencies in its shipped packages.

> **Status:** early development (Phase 02, foundations and toolchain, complete). The repository is public for CI, but it is **not open source**: all rights are reserved (see `LICENSE`).
> The internal design documents live in [`docs/`](docs/) and are written in Hungarian. Start with [`docs/PROJECT_STATE.md`](docs/PROJECT_STATE.md).

## Repository layout

```
docs/        Design, state, decisions, phase descriptions and handoffs (Hungarian)
Packages/    UPM packages: com.nexyl.* (Runtime/ Editor/ Tests/ Documentation~/; Pure/ = Unity-independent)
src/         dotnet-only projects: source generator, Nexyl.Pure, tests
Sandbox/     Unity development projects (domain reload is always disabled)
tools/       Build, test and verification scripts (PowerShell)
```

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| Unity | 6000.6.11f1 for `Sandbox/UnityLatest` | Install through Unity Hub with **Windows Build Support (IL2CPP)**. The packages target Unity 6.3 LTS (`6000.3`) as their minimum. |
| .NET SDK | 10.0.404 (see `global.json`) | Needed only for the generator and the dotnet tests. Package users do not need it. |
| Git | 2.40 or newer | – |
| PowerShell | Windows PowerShell 5.1 or PowerShell 7 | The scripts in `tools/` run on both. |
| C++ build tools | Visual Studio 2019 or newer with the "Desktop development with C++" workload and Windows SDK 10.0.19041 or newer | Needed only for IL2CPP builds on Windows. |
| Unity licence | Personal or higher, activated in Unity Hub | Keep Unity Hub running while the batchmode scripts run. |

## Quick start

```powershell
# dotnet build and tests (L1, L2)
dotnet test src/Nexyl.sln

# Rebuild the source generator DLL into the serialization package
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-generators.ps1

# Unity EditMode and PlayMode tests (L3, L4). Results go to artifacts/unity/.
powershell -NoProfile -ExecutionPolicy Bypass -File tools/run-unity-tests.ps1 -Project Sandbox/UnityLatest -Platform All
```

More verification scripts (each writes JSON to `artifacts/` and exits non-zero on failure):

| Script | Checks |
|---|---|
| `tools/verify-clean-import.ps1` | Fresh clone of HEAD, sandbox opens with 0 errors and 0 warnings |
| `tools/build-il2cpp-smoke.ps1` | Win64 IL2CPP player build, and generated code runs in the player |
| `tools/verify-pure-isolation.ps1` | A Unity reference in a `Pure/` file breaks the dotnet build |
| `tools/verify-warnings-as-errors.ps1` | `csc.rsp` turns warnings into errors in package assemblies |

The scripts find the Unity editor in this order:
1. the `-UnityPath` parameter
2. the `NEXYL_UNITY_PATH` environment variable
3. the default Unity Hub install folder, using the version in the project's `ProjectSettings/ProjectVersion.txt`

On Linux and macOS, run the scripts with `pwsh -File …`.

Before you run a batchmode script, close any Unity Editor that has the same project open, and keep Unity Hub running: batchmode Unity gets its licence through the Hub's licensing client.

## Rules in short

The full rules are in `CLAUDE.md` and `docs/CODING_STANDARDS.md`. The most important ones:

- No third-party dependencies in shipped packages.
- Public Unity API only.
- C# 9 and the .NET Standard 2.1 API.
- Code must work correctly without domain reload.
- Zero errors and zero warnings in the Console.
- Conventional Commits, written in English.
