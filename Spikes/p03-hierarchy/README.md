# Spike P03-T04 - Hierarchy API (throwaway)

`Project/` (6000.6.11f1): `Callbacks.cs` subscribes to the legacy callback(s) without `-warnaserror`;
`HierarchyProbe.Run` writes a reflection report over the public `EditorApplication` callbacks and
`Unity.Hierarchy.Editor.HierarchyWindow`.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-hierarchy/run-spike.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p03-hierarchy/run-spike.ps1 -UnityVersion 7000.0.0a22
```

## Result (2026-11-28)

| API | 6000.6.11f1 | 7000.0.0a22 |
|---|---|---|
| `EditorApplication.hierarchyWindowItemOnGUI` (int id) | **obsolete, error (CS0619)**: "Use hierarchyWindowItemByEntityIdOnGUI instead" | same |
| `EditorApplication.hierarchyWindowItemByEntityIdOnGUI` | works, not obsolete | works, not obsolete |
| `Unity.Hierarchy.Editor.HierarchyWindow` (EditorWindow) | static events `BindView`, `UnbindView`, `BindViewItem`, `UnbindViewItem`, `PopulateContextMenu`, `GetTooltip`; `InitializingView` obsolete | same, `InitializingView` removed |
| `HierarchyViewColumnDescriptorAttribute`, `HierarchyViewCellDescriptorAttribute` | present | present |
| Documented members (`UnityEditor/UnityEngine.HierarchyModule`) | 246 | 245 (only `InitializingView` removed) |

Not measurable in batchmode: which Hierarchy window is the default in an interactive editor (no window instance).
Output: `artifacts/spikes/hierarchy-<version>/` (`hierarchy.json`, `result.json`, `editor.log`).
