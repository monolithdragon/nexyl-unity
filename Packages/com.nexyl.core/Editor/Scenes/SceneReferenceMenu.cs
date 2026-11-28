using Nexyl.Core.Editor.Commands;
using UnityEditor;

namespace Nexyl.Core.Editor.Scenes
{
    /// <summary>Menu item for <c>nexyl.core.refresh_scene_references</c> (D-022).</summary>
    internal static class SceneReferenceMenu
    {
        [MenuItem("Tools/Nexyl/Scenes/Refresh Scene References...")]
        private static void Refresh() => NexylCommands.RunInteractive(RefreshSceneReferencesCommand.CommandId);
    }
}
