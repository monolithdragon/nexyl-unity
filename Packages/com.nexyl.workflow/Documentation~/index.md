# Nexyl Workflow

## Requirements

- Unity 6.6 (6000.6) or newer, `com.nexyl.core`.
- Editor only. No third-party dependencies, no network access.

## Type-safe constants

**Tools > Nexyl > Workflow > Generate Constants...** shows whether the file would change and writes it after confirmation. The generated class (default `Assets/Generated/Nexyl/GameConstants.cs`, namespace = the project folder name as an identifier) contains:

| Nested class | Content | Use |
|---|---|---|
| `Tags` | Tag names, including the built-in tags | `gameObject.CompareTag(GameConstants.Tags.Player)` |
| `Layers` | Layer indices | `gameObject.layer = GameConstants.Layers.Ground` |
| `LayerMasks` | `1 << index` for every layer | `Physics.Raycast(ray, 100f, GameConstants.LayerMasks.Ground)` |
| `SortingLayers` | Sorting layer names | `renderer.sortingLayerName = GameConstants.SortingLayers.Foreground` |
| `Scenes` | Paths of the enabled build scenes | `SceneManager.LoadScene(GameConstants.Scenes.Main)` |
| `SceneBuildIndices` | Build indices of the enabled build scenes | `SceneManager.LoadScene(GameConstants.SceneBuildIndices.Main)` |

Names become PascalCase identifiers (`Enemy Boss` becomes `EnemyBoss`); a colliding name gets a suffix (`EnemyBoss_2`). The output depends only on the project data: no timestamp, LF line endings. When nothing changed, the file is not rewritten and Unity does not recompile.

To change the defaults, create **Assets > Create > Nexyl > Constants Config**. The command also takes the arguments `namespace`, `class_name` and `output_folder`. Regenerate after you change tags, layers, sorting layers or the build scene list.

## Play from the bootstrap scene

**Tools > Nexyl > Workflow > Play From Bootstrap Scene** toggles it. When it is on, Play always starts from the bootstrap scene (the first enabled build scene, or the scene given to `nexyl.workflow.set_bootstrap scene=<path>`), and Unity returns to the open scenes afterwards. The setting is per user (`UserSettings/Nexyl/Workflow.json`, not version controlled).

## Scene switcher

**Window > Nexyl > Scene Switcher** lists the enabled build scenes first, with their build index, then every other scene under `Assets/`. Type to filter. Click a scene to open it (Unity offers to save changes first); **+** adds it to the open scenes.

## Commands

| Command | Kind | Arguments |
|---|---|---|
| `nexyl.workflow.generate_constants` | Destructive | `namespace`, `class_name`, `output_folder`; `confirm=true` to write |
| `nexyl.workflow.set_bootstrap` | Destructive | `enabled` (default `true`), `scene`; `confirm=true` to save |
| `nexyl.workflow.list_scenes` | ReadOnly | `filter` |
| `nexyl.workflow.open_scene` | Destructive | `scene`, `additive`; `confirm=true` to open |

## Diagnostics

### NXL5001
The namespace or the class name of the constants is not a valid C# name. Use letters, digits and underscores, and do not start with a digit.

### NXL5002
The scene does not exist. Pass the asset path of a scene; `nexyl.workflow.list_scenes` lists them.

### NXL5003
An open scene has unsaved changes, so another scene was not opened. Save the scenes first, or open the scene additively.

### NXL5004
There is no bootstrap scene. Add a scene to the build profile, or pass `scene=<path>`.
