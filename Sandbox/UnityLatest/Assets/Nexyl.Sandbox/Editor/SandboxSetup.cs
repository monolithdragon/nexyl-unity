using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nexyl.Sandbox.Editor
{
    /// <summary>
    /// Applies the mandatory sandbox settings (D-011, D-036). Idempotent; run it with
    /// -executeMethod Nexyl.Sandbox.Editor.SandboxSetup.Apply
    /// </summary>
    internal static class SandboxSetup
    {
        internal const string MainScenePath = "Assets/Nexyl.Sandbox/Scenes/Main.unity";

        internal const EnterPlayModeOptions RequiredPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

        public static void Apply()
        {
            // Domain reload is always disabled in the sandbox, so static state bugs surface immediately.
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = RequiredPlayModeOptions;

            PlayerSettings.companyName = "Nexyl";
            PlayerSettings.productName = "NexylSandbox";
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Standard);

            EnsureMainScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[Nexyl.Sandbox] Sandbox settings applied.");
        }

        private static void EnsureMainScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath) == null)
            {
                System.IO.Directory.CreateDirectory("Assets/Nexyl.Sandbox/Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, MainScenePath);
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
        }
    }
}
