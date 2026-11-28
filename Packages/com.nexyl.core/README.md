# Nexyl Core

Foundation package of the Nexyl framework.

- **Logging:** `NexylLog` with levels, categories, and Console, file and in-memory sinks.
- **Diagnostics:** `Diagnostic` with `NXL####` codes, severity and location.
- **Lifecycle:** `NexylLifecycle` registers static state resets, so code is correct without domain reload.
- **Stable hashing:** `StableHash`, a deterministic 64-bit FNV-1a hash that is identical across processes.
- **Package paths:** `NexylPackagePaths` (editor) finds a package's root from `Packages/` and `Assets/` alike.

Requirements: Unity 6.3 LTS (6000.3) or newer. No third-party dependencies, no network access.

Documentation: see `Documentation~/index.md`.
