using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Workflow.Editor
{
    /// <summary>Reads tags, layers, sorting layers and scenes from the open project with public Unity API (D-010).</summary>
    // Only the immutable built-in tag list is static (D-052).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class ProjectData
    {
        // Built-in tags are not stored in the TagManager's "tags" list.
        private static readonly string[] BuiltInTags = { "Untagged", "Respawn", "Finish", "EditorOnly", "MainCamera", "Player", "GameController" };

        internal static string ProjectRoot() => Directory.GetParent(Application.dataPath)?.FullName ?? Directory.GetCurrentDirectory();

        internal static string ProjectName() => Path.GetFileName(ProjectRoot().TrimEnd(Path.DirectorySeparatorChar));

        internal static ConstantsSnapshot ReadConstants()
        {
            var tags = new List<string>(BuiltInTags);
            var tagManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tagManager.Length > 0)
            {
                var custom = new SerializedObject(tagManager[0]).FindProperty("tags");
                for (var i = 0; custom != null && i < custom.arraySize; i++)
                {
                    var tag = custom.GetArrayElementAtIndex(i).stringValue;
                    if (!string.IsNullOrEmpty(tag) && !tags.Contains(tag))
                    {
                        tags.Add(tag);
                    }
                }
            }

            var layers = new List<KeyValuePair<int, string>>();
            for (var i = 0; i < 32; i++)
            {
                var name = LayerMask.LayerToName(i);
                if (!string.IsNullOrEmpty(name))
                {
                    layers.Add(new KeyValuePair<int, string>(i, name));
                }
            }

            var sorting = new List<string>();
            foreach (var layer in SortingLayer.layers)
            {
                sorting.Add(layer.name);
            }

            return new ConstantsSnapshot(tags, layers, sorting, BuildScenes());
        }

        /// <summary>Enabled build scenes as (build index, path); disabled scenes do not get an index.</summary>
        internal static List<KeyValuePair<int, string>> BuildScenes()
        {
            var scenes = new List<KeyValuePair<int, string>>();
            var index = 0;
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && !string.IsNullOrEmpty(scene.path))
                {
                    scenes.Add(new KeyValuePair<int, string>(index++, scene.path));
                }
            }

            return scenes;
        }

        internal static List<SceneEntry> AllScenes()
        {
            var paths = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            return SceneList.Build(paths, BuildScenes());
        }
    }
}
