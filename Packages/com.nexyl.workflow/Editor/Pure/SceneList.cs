using System;
using System.Collections.Generic;

namespace Nexyl.Workflow.Editor
{
    /// <summary>Orders and filters the scenes of the scene switcher (FR-WF-03): build scenes first, by build index, then the rest by path.</summary>
    public static class SceneList
    {
        /// <summary>Builds the ordered list.</summary>
        /// <param name="allScenePaths">Every scene asset path in the project.</param>
        /// <param name="buildScenes">Enabled build scenes as (build index, path).</param>
        /// <returns>The entries; each path appears once.</returns>
        public static List<SceneEntry> Build(IEnumerable<string> allScenePaths, IReadOnlyList<KeyValuePair<int, string>> buildScenes)
        {
            var result = new List<SceneEntry>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var ordered = new List<KeyValuePair<int, string>>(buildScenes);
            ordered.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var scene in ordered)
            {
                if (seen.Add(scene.Value))
                {
                    result.Add(new SceneEntry(scene.Value, scene.Key));
                }
            }

            var others = new List<string>();
            foreach (var path in allScenePaths)
            {
                if (seen.Add(path))
                {
                    others.Add(path);
                }
            }

            others.Sort(StringComparer.Ordinal);
            foreach (var path in others)
            {
                result.Add(new SceneEntry(path, -1));
            }

            return result;
        }

        /// <summary>Keeps the entries whose name or path contains <paramref name="query"/> (case-insensitive).</summary>
        /// <param name="entries">The entries.</param>
        /// <param name="query">The search text; empty keeps everything.</param>
        /// <returns>The matching entries in their original order.</returns>
        public static List<SceneEntry> Filter(IReadOnlyList<SceneEntry> entries, string? query)
        {
            var result = new List<SceneEntry>(entries.Count);
            var text = query?.Trim() ?? string.Empty;
            foreach (var entry in entries)
            {
                if (text.Length == 0 || entry.Path.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(entry);
                }
            }

            return result;
        }
    }
}
