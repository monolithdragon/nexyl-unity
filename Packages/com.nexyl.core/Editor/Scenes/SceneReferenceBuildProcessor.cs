using Nexyl.Core.Logging;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Nexyl.Core.Editor.Scenes
{
    /// <summary>
    /// Keeps <c>SceneReference</c> paths build-safe (FR-CORE-08): before a build it reports references in assets and
    /// scenes whose stored path is stale. It does not write; the fix is <c>nexyl.core.refresh_scene_references</c>.
    /// </summary>
    /// <remarks>
    /// <c>IProcessSceneWithReport</c> is not used: it is obsolete on Unity 7 (KNOWN_ISSUES K-15), and its successor
    /// <c>AssetPostprocessor.OnProcessScene</c> does not exist on 6.6.
    /// </remarks>
    internal sealed class SceneReferenceBuildProcessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var stale = RefreshSceneReferencesCommand.Scan(apply: false);
            if (stale.Count > 0)
            {
                NexylLog.Warning("Nexyl.Core.Scenes",
                    "{0} SceneReference fields point at renamed scenes, so the build would use old paths. Run Tools > Nexyl > Scenes > Refresh Scene References.",
                    stale.Count);
            }
        }
    }
}
