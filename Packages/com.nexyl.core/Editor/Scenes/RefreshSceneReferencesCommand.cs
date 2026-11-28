using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nexyl.Core.Editor.Scenes
{
    /// <summary>
    /// <c>nexyl.core.refresh_scene_references</c>: refreshes the stored path of every <c>SceneReference</c> under
    /// <c>Assets/</c> after scenes were renamed or moved: in ScriptableObject and prefab assets, and in scenes (opened
    /// additively, refreshed and saved). Plans unless <c>confirm=true</c>. Open scenes with unsaved changes are skipped.
    /// </summary>
    // Only the immutable regular expression is static (D-052).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class RefreshSceneReferencesCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.core.refresh_scene_references";

        // A SceneReference in scene YAML: "_guid: <32 hex>" directly followed by "_path: <path>".
        private static readonly Regex ScenePair = new Regex(@"^\s*_guid: ([0-9a-f]{32})\s*\r?\n\s*_path: ?(.*?)\s*$",
            RegexOptions.Multiline | RegexOptions.CultureInvariant);

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Refreshes stale scene paths of SceneReference fields in assets and scenes under Assets/.";

        public IJsonWritable Execute(CommandContext context) => new Result(Scan(apply: !context.IsDryRun), !context.IsDryRun);

        internal static List<string> Scan(bool apply)
        {
            var stale = new List<string>();
            ScanAssets(apply, stale);
            ScanScenes(apply, stale);
            stale.Sort(System.StringComparer.Ordinal);
            return stale;
        }

        private static void ScanAssets(bool apply, List<string> stale)
        {
            var changed = false;
            foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject t:Prefab", new[] { "Assets" }))
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(assetPath))
                {
                    if (asset == null)
                    {
                        continue;
                    }

                    var found = SceneReferencePaths.Refresh(new SerializedObject(asset), apply: false);
                    if (found.Count == 0)
                    {
                        continue;
                    }

                    foreach (var property in found)
                    {
                        stale.Add(assetPath + "#" + property);
                    }

                    if (apply)
                    {
                        Undo.RecordObject(asset, "Refresh Scene References");
                        SceneReferencePaths.Refresh(new SerializedObject(asset), apply: true);
                        EditorUtility.SetDirty(asset);
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                AssetDatabase.SaveAssets();
            }
        }

        private static void ScanScenes(bool apply, List<string> stale)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                var scenePath = AssetDatabase.GUIDToAssetPath(guid);
                var count = CountStaleInSceneText(scenePath);
                if (count == 0)
                {
                    continue;
                }

                stale.Add(scenePath + " (" + count + ")");
                if (apply)
                {
                    RefreshScene(scenePath);
                }
            }
        }

        // Read-only text scan, so that unopened scenes need not be loaded just to check them.
        internal static int CountStaleInSceneText(string scenePath)
        {
            var full = Path.Combine(Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty, scenePath);
            if (!File.Exists(full))
            {
                return 0;
            }

            var count = 0;
            foreach (Match match in ScenePair.Matches(File.ReadAllText(full, Encoding.UTF8)))
            {
                var resolved = AssetDatabase.GUIDToAssetPath(match.Groups[1].Value);
                var stored = match.Groups[2].Value.Trim('\'', '"');
                if (resolved.EndsWith(".unity", System.StringComparison.Ordinal) && resolved != stored)
                {
                    count++;
                }
            }

            return count;
        }

        private static void RefreshScene(string scenePath)
        {
            var scene = SceneManager.GetSceneByPath(scenePath);
            var openedHere = !scene.isLoaded;
            if (!openedHere && scene.isDirty)
            {
                // Never save someone's unsaved work as a side effect (D-019); the next run picks it up.
                return;
            }

            if (openedHere)
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            }

            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component == null)
                    {
                        continue;
                    }

                    var serializedObject = new SerializedObject(component);
                    if (SceneReferencePaths.Refresh(serializedObject, apply: false).Count > 0)
                    {
                        Undo.RecordObject(component, "Refresh Scene References");
                        SceneReferencePaths.Refresh(new SerializedObject(component), apply: true);
                    }
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (openedHere)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly List<string> _stale;
            private readonly bool _applied;

            public Result(List<string> stale, bool applied)
            {
                _stale = stale;
                _applied = applied;
            }

            public string Summarize() => _stale.Count == 0
                ? "Every SceneReference path is up to date."
                : _stale.Count + " places with stale SceneReference paths will be refreshed:\n- " + string.Join("\n- ", _stale);

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.scene-references/1");
                writer.WriteBool("applied", _applied);
                writer.WriteNumber("staleCount", _stale.Count);
                writer.WritePropertyName("stale");
                writer.WriteStartArray();
                for (var i = 0; i < _stale.Count; i++)
                {
                    writer.WriteString(_stale[i]);
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }
        }
    }
}
