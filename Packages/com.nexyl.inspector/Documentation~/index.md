# Nexyl Inspector

Attribute-driven inspector on Unity serialization. Add attributes to the fields and methods of a `MonoBehaviour` or `ScriptableObject`; nothing else is needed.

## Requirements

- Unity 6.6 (6000.6) or newer, `com.nexyl.core`.
- UI Toolkit. No third-party dependencies, no network access.

## Attributes

All attributes are in the `Nexyl.Inspector` namespace and are editor-only (`[Conditional("UNITY_EDITOR")]`): they are not in your player build.

| Attribute | Target | Effect |
|---|---|---|
| `[ShowIf("member")]` | field | Shown only while `member` is true on every selected object |
| `[HideIf("member")]` | field | Hidden while `member` is true on every selected object |
| `[EnableIf("member")]` | field | Editable only while `member` is true on every selected object |
| `[DisableIf("member")]` | field | Read-only while `member` is true on every selected object |
| `[ReadOnly]` | field | Shown, never editable |
| `[Required("message")]` | object reference field | Error box while the reference is empty on any selected object (default message: "&lt;Field&gt; is required.") |
| `[InfoBox("text", InfoMessageType.Warning, VisibleIf = "member")]` | field (repeatable) | Message box above the field, optionally only while `member` is true |
| `[OnValueChanged("Method")]` | field (repeatable) | Calls the parameterless method on every selected object after you change the field in the inspector |
| `[Button("Label")]` | method | Button that calls the method on every selected object (a static method once). Parameters of type int, long, float, double, bool, string, enum or Unity object get a field each |
| `[ShowInInspector]` | property or non-serialized field | Shows the member; editable when it has a setter and an editable type (see below) |
| `[TabGroup("Path", "Tab")]` | field, property or button | The member goes on tab `Tab` of the tab group `Path`; the selected tab is stored per user |
| `[ValueDropdown("member")]` | field | A dropdown of the values that `member` (field, property or parameterless method returning an array or list) returns when the inspector opens; a value outside the list is shown as its own entry |
| `[TypePicker]` | `[SerializeReference]` field | A dropdown of "None" and every concrete `[Serializable]` class assignable to the field (with a parameterless constructor); choosing one assigns a new instance. With several objects selected, each gets its own instance |
| `[ValidateInput("condition", "message")]` | field or property (repeatable) | Error box while `condition` (a bool member or an `@` expression) is false on any selected object |
| `[InlineEditor(expanded)]` | object reference field | The referenced object's inspector in a foldout below the field (up to 3 levels; an object already shown above is not drawn again) |
| `[AssetsOnly]` / `[SceneObjectsOnly]` | object reference field | Error box when the reference is a scene object / an asset; `AssetsOnly` also hides scene objects in the picker |
| `[MinMaxSlider(min, max)]` | `Vector2` or `Vector2Int` field | A range slider (x is the low end, y the high end; `Vector2Int` ends are rounded) |
| `[PreviewField(height)]` | object reference field | A preview image of the referenced asset below the field |
| `[FoldoutGroup("Path", expanded)]` | field or button | Foldout; its open state is stored per user |
| `[BoxGroup("Path", showLabel)]` | field or button | Box with an optional title |
| `[HorizontalGroup("Path", width)]` | field or button | Side by side; `width` 0 shares the row, 0..1 is a fraction, above 1 is pixels |

A condition `member` is the name of a bool field, property or parameterless method of the same object (private is fine). Use `nameof(...)` to keep it refactoring-safe. A condition can also be an expression that starts with `@` (see below).

## Expressions

`[ShowIf("@_health > 0 && _mode == Mode.Fast")]` - every condition (`ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, `InfoBox.VisibleIf`) accepts an expression.

| Part | Examples |
|---|---|
| Members of the same object: fields, properties, parameterless methods (private is fine; a method is named without `()`) | `_health`, `IsReady`, `Level` |
| Fields of nested serializable classes or structs | `_stats.armor` |
| Literals | `true`, `false`, `null`, `42`, `-1.5`, `1e3`, `'text'`, `"text"` |
| Enum values, named with their enum type | `Mode.Fast`, `Enemy.Mode.Fast` |
| Logic | `!`, `&&`, `||`, parentheses |
| Comparisons | `==`, `!=` on bools, numbers, enums, strings; `<`, `<=`, `>`, `>=` on numbers; objects only with `== null` / `!= null` (Unity's null check: a destroyed object is null) |

What expressions cannot do, on purpose: no method calls with arguments, no assignments, no arithmetic, no indexers, no type names except enum values, no members of Unity objects (`_target.name`). Expressions are limited to 256 characters, 64 parts and 16 levels of nesting. They are compiled once per type and evaluated without allocations and without reflection on the hot path.

With several objects selected, an expression is true only when it is true on every object. An invalid expression hides and disables nothing; it is reported once per type (NXL2008, NXL2009) with the column of the problem. When a value cannot be read (for example a null class in the middle of `_stats.armor`), the condition is ignored for that refresh.

Group paths nest with `/`: `[BoxGroup("Movement")]` and `[HorizontalGroup("Movement/Speed")]` put a row inside the box. A group appears where its first member is. Buttons come after the fields unless they are in a group.

```csharp
using Nexyl.Inspector;
using UnityEngine;

public partial class Enemy : MonoBehaviour
{
    [SerializeField] private bool _isBoss;
    [ShowIf(nameof(_isBoss)), BoxGroup("Boss")] [SerializeField] private float _rageThreshold = 0.5f;
    [Required] [SerializeField] private GameObject _prefab;
    [OnValueChanged(nameof(Recalculate))] [SerializeField] private int _level = 1;
    [SerializeField, ReadOnly] private int _health;

    private void Recalculate() => _health = _level * 100;

    [Button("Reset health")]
    private void ResetHealth() => _health = _level * 100;
}
```

Unity's own attributes (`[Range]`, `[Tooltip]`, `[Header]`, `[TextArea]`, …) and your custom property drawers keep working on the same fields.

## Properties and non-serialized fields

`[ShowInInspector]` shows a property or a field Unity does not serialize, after the serialized fields. Other Nexyl attributes (`ReadOnly`, `ShowIf`, `InfoBox`, groups, `OnValueChanged`) work on it too.

```csharp
[SerializeField] private int _level = 1;
[ShowInInspector] public int Level { get => _level; set => _level = Mathf.Max(1, value); }
[ShowInInspector, ReadOnly] public float Dps => _level * 2.5f;
[System.NonSerialized, ShowInInspector] public int debugCounter;
```

- Editable value types: int, long, float, double, bool, string, enums and Unity object references. Other types, members without a setter, and static members are shown read-only.
- Every edit is one Undo step, also for state Unity does not serialize: Nexyl stores the value in a hidden Undo record and writes it back through the setter on Undo and Redo. A setter that writes a serialized field also records the prefab override of that field.
- Non-serialized values are not saved with the scene or prefab, as in Unity.
- The values are refreshed every 100 ms while the inspector is open.

## Undo, prefabs and multi-object editing

- Every edit goes through Unity's `SerializedProperty`: Undo, prefab overrides (whole field) and multi-object editing behave as in Unity's default inspector.
- `[Button]` and `[OnValueChanged]` record every selected object for Undo before the call; changes on prefab instances are recorded as overrides. An `[OnValueChanged]` call is part of the Undo step of the change. It is not called for Undo and Redo themselves; keep derived data in serialized fields or recompute it in `OnValidate`.
- With several objects selected, a condition is true only when it is true on every object.

## How the inspector is chosen

1. For every type with Nexyl attributes, the Nexyl generator (shipped in the package) adds an editor-only `CustomEditor` to the type's own assembly. It is chosen even when another global inspector package is installed.
2. A fallback editor covers attributed types the generator did not see. Types without Nexyl attributes keep Unity's default inspector.
3. When another inspector draws the object (your own `CustomEditor`, another inspector package, an IMGUI editor), the field-level attributes (`ShowIf`, `HideIf`, `EnableIf`, `DisableIf`, `ReadOnly`, `Required`, `InfoBox`, `ValidateInput`, `AssetsOnly`, `SceneObjectsOnly`) still work. Groups, tabs, buttons, `OnValueChanged`, `[ShowInInspector]` and the custom controls (`ValueDropdown`, `TypePicker`, `MinMaxSlider`, `PreviewField`, `InlineEditor`) need the Nexyl inspector.

Your own `CustomEditor` for a type always wins.

**Tip:** declare the type `partial`. The generator can then read private condition members and call private methods without reflection. Without `partial`, private members are read with cached reflection; it works the same, only slower.

## Turning it off

**Tools > Nexyl > Inspector > Enable Nexyl Inspector** turns the Nexyl inspector off or on for you (stored in `UserSettings/Nexyl/Inspector.json`, not version controlled). When it is off, every type gets Unity's default inspector; only the field-level attributes stay.

## Commands

| Command | Kind | Arguments |
|---|---|---|
| `nexyl.inspector.describe` | ReadOnly | `type` (full type name): layout source, attributed members, configuration issues |
| `nexyl.inspector.set_enabled` | Destructive | `enabled` (default `true`); `confirm=true` to save |

## Diagnostics

| Code | Severity | Meaning and fix |
|---|---|---|
| <a id="nxl2001"></a>NXL2001 | Error | A drawer failed; the member is drawn by Unity instead. Fix or remove the drawer |
| <a id="nxl2002"></a>NXL2002 | Warning | A condition names a member that is not a bool field, property or parameterless method. Fix the name or the member type |
| <a id="nxl2003"></a>NXL2003 | - | No longer reported (0.1 only: expressions were not supported) |
| <a id="nxl2004"></a>NXL2004 | Warning | The same group path is declared with two group kinds. Use one group attribute per path |
| <a id="nxl2005"></a>NXL2005 | Warning | A Nexyl attribute is on a field Unity does not serialize. Make it public or add `[SerializeField]` |
| <a id="nxl2006"></a>NXL2006 | Error | A button, change callback or condition method threw. Fix the method |
| <a id="nxl2007"></a>NXL2007 | Warning | `[Button]` or `[OnValueChanged]` names a method that does not exist or has parameters |
| <a id="nxl2008"></a>NXL2008 | Warning | An expression has a syntax error or exceeds a limit. The message names the column; fix the expression |
| <a id="nxl2009"></a>NXL2009 | Warning | An expression names an unknown member or compares incompatible types. Fix the member name or the comparison |
| <a id="nxl2010"></a>NXL2010 | Warning | `[ValueDropdown]` names a member that is not an array or list. Fix the name or the member type |
| <a id="nxl2011"></a>NXL2011 | Warning | A wave 2 attribute is on a field of the wrong type (for example `[MinMaxSlider]` on a float); the field is drawn normally |
| <a id="nxl2101"></a>NXL2101 | Error | `nexyl.inspector.describe`: no such MonoBehaviour or ScriptableObject type. Pass the full type name |

Configuration warnings are reported once per type and editor session.

## Limitations (0.2)

- A field of a `[Serializable]` class whose members have Nexyl attributes is drawn as a foldout of its members; their conditions refer to the nested object (`[ShowIf(nameof(enabled))]` reads the nested class's `enabled`). Up to 4 levels. `[Button]`, `[ShowInInspector]` and `[OnValueChanged]` work only on the inspected type itself.
- Nested structs, arrays and lists are drawn by Unity; on their members only `ReadOnly`, `Required` and `InfoBox` without `VisibleIf` apply.
- No public drawer API yet; no separate static inspector window (static members are shown read-only on the type's inspector).
