# Scene references

`Nexyl.Core.Scenes.SceneReference` is a serializable field for a scene asset that keeps working when the scene is renamed or moved.

```csharp
using Nexyl.Core.Scenes;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelDoor : MonoBehaviour
{
    [SerializeField] private SceneReference _target = new SceneReference();

    public void Enter() => SceneManager.LoadScene(_target.Path);
}
```

- The Inspector shows a scene field. It stores the scene's GUID and its path.
- **In the editor** `Path` comes from the GUID, so a renamed scene is still found.
- **In a player** `Path` is the stored path. The scene must be in the build profile (`IsInBuild`, `BuildIndex`).
- References inside built scenes are refreshed in the build copy automatically. References in ScriptableObject and prefab assets are refreshed with **Tools > Nexyl > Scenes > Refresh Scene References...** (`nexyl.core.refresh_scene_references`; plans first, supports Undo). The build warns when such a reference is stale.
