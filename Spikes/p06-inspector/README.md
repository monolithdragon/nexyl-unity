# Spike P06-T01 - Inspector mechanism with public API (U-04, throwaway)

Question: how does the Nexyl inspector get drawn for every object using only public Unity API (D-010), and how does it
coexist with another global inspector (Odin-like)? Decision: `docs/DECISIONS.md` D-058.

`Project/` (6000.6.11f1, domain reload off) contains:

| Assembly | Role |
|---|---|
| `Spike.Inspector` (runtime) | `SpikeShowIfAttribute` (`PropertyAttribute` + `[Conditional("UNITY_EDITOR")]`), `SpikeGeneratedLayoutAttribute`, `SpikeEditorHook` (`#if UNITY_EDITOR`); the probe generator DLL is copied to `Analyzers/` at run time |
| `Spike.Inspector.Editor` | fallback editors (`MonoBehaviour`, `ScriptableObject`, `isFallback = true`), the attribute `PropertyDrawer`, the UI builder that installs the hook |
| `Spike.Game` (+ `.Editor`) | test types: plain, attributed (partial / not partial), with a user `CustomEditor`, ScriptableObjects, 200 fields |
| `Spike.Plain` | does not reference `Spike.Inspector` (generator scope) |
| `Spike.Probe.Editor` | `InspectorProbe.Run` (editor choice, drawers, generator, player scripts), `UiProbe.Run` (UI Toolkit with a ticking editor loop) |

`Generator/` is the probe source generator (netstandard2.0, Roslyn 4.3.1). It emits a marker into every compilation it
receives, and, after a self-check, a per-type `[CustomEditor(typeof(T))]` editor plus a layout (nested accessors when `T`
is partial). `PlayerCheck/` reads the player-compiled DLLs with `System.Reflection.Metadata`.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p06-inspector/run-spike.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Spikes/p06-inspector/run-spike.ps1 -UnityVersion 7000.0.0a22
```

Variants run on copies (`artifacts/spikes/p06-inspector-<version>/<variant>-project`): `none`, `foreign` (a competing
`[CustomEditor(typeof(Object), true)]`), `foreignFallback` (the same with `isFallback = true`).
Output: `artifacts/spikes/p06-inspector-<version>/result.json`, per variant `probe.json`, `playercheck.json`, `ui-*/ui.json`.

## Result (2026-11-29): identical on 6000.6.11f1 and 7000.0.0a22

Editor picked by Unity (`Editor.CreateEditor(obj).GetType()`, the same lookup as the Inspector window):

| Target | none | foreign (not fallback) | foreignFallback |
|---|---|---|---|
| `Transform`, `Camera` (built-in) | built-in | built-in | built-in |
| Plain `MonoBehaviour` / `ScriptableObject` | Nexyl fallback | **foreign** | Nexyl fallback |
| Type with Nexyl attributes (partial or not, MB or SO) | **generated per-type** | **generated per-type** | **generated per-type** |
| Type with Nexyl attributes and a user `CustomEditor` | user | user | user |
| Type in an assembly without a Nexyl reference | Nexyl fallback | foreign | Nexyl fallback |

| Probe | Result |
|---|---|
| 1 fallback `isFallback = true` | Covers every user type without an editor; built-in editors untouched; a user editor wins |
| 2 competing global editor | A non-fallback `typeof(Object), true` editor beats the Nexyl fallback (expected); a fallback one does not |
| 3 generated per-type editor | Wins against the non-fallback global editor (exact type match). A user editor for the same type wins over it, consistently in 6 runs. `CustomEditor` exposes only `isFallback` publicly, so the generator cannot detect user editors (it does not need to) |
| 3 player | `CompilePlayerScripts`: no `UnityEditor` reference in any `Spike.*` DLL, no generated editor or layout type, no attribute on fields |
| 4 generator scope | Runs only in `Spike.Inspector` and the assemblies that reference it (not in `Spike.Plain`); the self-check keeps `Spike.Inspector` itself free of output. Partial type: the generated accessor reads the private condition field correctly. Roslyn 4.3 generator works unchanged on Unity 7 (C# 14) |
| 5 `PropertyDrawer` | The attribute drawer resolves in all variants (also under the foreign editor) |
| 6 `[Conditional("UNITY_EDITOR")]` | Present in the editor, removed from the player DLL |
| 7 UI Toolkit | With `-executeMethod` and `-quit` (no editor tick) there is no panel and `PropertyField` stays empty. With `EditorWindow.GetWindow` + editor ticks the panel attaches and all 202 fields build, also under `-nographics`, but then Unity logs "No graphic device is available..." (K-17). With graphics (D3D12, batchmode) the log is clean |
| 8 Unity 7 | Same results; no CS0618 on the APIs used. Only UAL0010/0013 on the spike's own statics (K-09, expected) |

First draw, 200 fields, synchronous part (Stopwatch, i7-9750H):

| Path | 6.6 cold | 6.6 warm median / max | 7 cold | 7 warm median / max |
|---|---|---|---|---|
| Concrete controls + `BindProperty` (Nexyl drawer style) | 69.2 ms | **6.6 / 21.3 ms** | 25.8-37.8 ms | **8.8 / 33.8 ms** |
| `PropertyField` + `Bind` (sync part only; binding is deferred to the next panel update) | 52.3 ms | 37.2 / 50.6 ms | 58-64 ms | 52.3 / 59.5 ms |

Idle: 100 `UpdateIfRequiredOrScript` + value reads allocate 0 bytes.

Not measured here: the deferred `PropertyField` binding cost (happens inside the panel update, not observable with a
Stopwatch); behaviour with the real Odin package (not available, D-057 3.).
