# Spike P03-T03 - Static state (Reload Doctor feasibility, throwaway)

Unity project `Project/` (6000.6.11f1, domain reload off). The corpus (`Assets/Spike.Statics/Corpus`) annotates every
static member with `[Expect(risk, leaksWhenMutated)]`; `CallerLineNumber` records the declaration line, so the
annotation is the hand-made ground truth.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-statics/run-spike.ps1   # ~20 min, mostly the naive locator on 5 000 types
```

Steps: generated 5 000-type corpus -> import -> `SpikeRunner.ScanCorpus` / `ScanGenerated` -> EditMode snapshot-diff
test -> Unity UAL analyzers via `Assets/Default.globalconfig` -> `[AutoStaticsCleanup]` probes -> restore.
Output: `artifacts/spikes/statics/` (`scan.json`, `perf.json`, `leaks.json`, `ual.json`, `probe.json`, logs).

## Result (2026-11-28, 6000.6.11f1)

| Question | Result |
|---|---|
| Scan, public API only (`CompilationPipeline`, `Assembly.Load(name)`, reflection, IL walk of `[RuntimeInitializeOnLoadMethod]` bodies) | Corpus: 29/30 exact class, **actionable TP 16, FP 0, FN 0**. One extra finding: Unity's generated `__autoCleanup_UnityEngine_PlayModeScope_Both` field (must be filtered) |
| Scale (NFR-04: 5 000 types <= 5 s) | **5 003 types, 20 000 statics: 363 ms** |
| U-06 source location, approach A (text heuristic) | 29/29 exact lines, but the naive per-member regex took **763 s** for 20 000 members: needs a one-pass per-file index |
| U-06 approach B (Unity UAL0010/UAL0013, enabled with `Default.globalconfig`) | Exact lines. Flags 15/16 actionable members (misses `static readonly int[]`), and 7/13 non-actionable ones (immutable readonly, manually reset, editor-only). Cannot tell `PartiallyReset.s_forgotten` from the reset field |
| Snapshot diff over two play mode entries | 16/17 expected leaks detected, 0 false alarms, 0 handled-but-leaked. Miss: `Lazy<T>` content (reference fingerprint). Capture: 1.6 ms for 29 fields |
| `[AutoStaticsCleanup]` on 6.6 | Resets on play mode entry (verified by the diff). Without `partial`: **CS0260** on the type and on a non-partial containing type (K-01 confirmed) |
| Competition inside Unity | 6.6/7 ship `Unity.Analyzers.LongLiving` (UAL0010-0021) **with CodeFixProviders**; on Unity 7 UAL0010/0013 are on by default (see `Spikes/p03-unity7`) |
