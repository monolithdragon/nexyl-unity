using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// Play from the bootstrap scene (FR-WF-02): sets <c>EditorSceneManager.playModeStartScene</c> from the user
    /// settings on every code load. Unity does not persist that property, and it holds no Nexyl static state.
    /// </summary>
    internal static class BootstrapPlayMode
    {
        [InitializeOnLoadMethod]
        private static void ApplyOnLoad() => Apply(WorkflowUserSettings.Load(ProjectData.ProjectRoot()));

        /// <summary>Applies the settings; returns the start scene path, or empty when Play starts from the open scene.</summary>
        internal static string Apply(WorkflowUserSettings settings)
        {
            if (!settings.PlayFromBootstrap)
            {
                EditorSceneManager.playModeStartScene = null;
                return string.Empty;
            }

            var path = ResolveScenePath(settings.BootstrapSceneGuid);
            var scene = path.Length > 0 ? AssetDatabase.LoadAssetAtPath<SceneAsset>(path) : null;
            EditorSceneManager.playModeStartScene = scene;
            return scene != null ? path : string.Empty;
        }

        /// <summary>The scene of the GUID, or the first enabled build scene when the GUID is empty or unknown.</summary>
        internal static string ResolveScenePath(string guid)
        {
            if (guid.Length > 0)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path))
                {
                    return path;
                }
            }

            var build = ProjectData.BuildScenes();
            return build.Count > 0 ? build[0].Value : string.Empty;
        }
    }
}
