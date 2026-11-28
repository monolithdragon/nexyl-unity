# Spike P03-T02 - Graph Toolkit importer + runtime executor (throwaway)

`Project/` (6000.6.11f1). Editor side: `SpikeGraph : Graph` (`[Graph("spikegraph")]`), `AddNode`, `ResultNode`,
`SpikeGraphImporter : ScriptedImporter` (`GraphDatabase.LoadGraphForImporter` -> topological conversion).
Runtime side (no GTK reference, R-02): `SpikeGraphAsset` with `[SerializeReference] List<RtNode>` over a float slot
array (D-020), `SpikeExecutor` (one virtual call per node, no allocation).
`GtkSpikeRunner.Run` builds a chain of 1 000 `AddNode`s programmatically, saves, imports, reloads, executes 10 000 ticks.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-gtk/run-spike.ps1                            # project version (6.6)
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-gtk/run-spike.ps1 -UnityVersion 7000.0.0a22  # copy, switched
```

## Result (2026-11-28)

| | 6000.6.11f1 | 7000.0.0a22 |
|---|---|---|
| Compile (same source) | 0 errors, 0 warnings | 0 errors, 0 warnings (after removing a spike-only static that UAL0010 + `-warnaserror` rejected) |
| Graph nodes built / reloaded | 1 002 / 1 002 | 1 002 / 1 002 |
| Build + save / import | 1 089 ms / 265 ms | 1 324 ms / 166 ms |
| Runtime nodes, result | 2 001, 1001 (expected 1001) | 2 001, 1001 |
| Tick, 1 000-node chain (editor, Mono / CoreCLR) | **0.0077 ms, 0 bytes** | **0.0044 ms, 0 bytes** |

Traps: a `ScriptableObject` produced by an importer must live in a file of the same name (otherwise
"Failed to add object of type"). GTK is an editor module since 6000.4 (`UnityEditor.GraphToolkitModule`, no
package reference); on 6.2-6.3 it is the experimental registry package 0.4.0-exp.2 (not tested: no 6.3 on this machine).
Documented public API 6.6 -> 7: 193 -> 383 members, 0 removed (State Machine, Condition, GraphChanges added).
Output: `artifacts/spikes/gtk-<version>/` (`gtk.json`, `result.json`, `editor.log`).
