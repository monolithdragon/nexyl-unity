using System.Collections.Generic;
using UnityEditor;

namespace Nexyl.Core.Editor.Scenes
{
    /// <summary>
    /// Finds and refreshes the stored path of <see cref="Nexyl.Core.Scenes.SceneReference"/> fields. Writes go
    /// through <see cref="SerializedProperty"/> only (CODING_STANDARDS.md 10.).
    /// </summary>
    internal static class SceneReferencePaths
    {
        internal const string TypeName = "SceneReference";
        internal const string GuidField = "_guid";
        internal const string PathField = "_path";

        /// <summary>Returns the property paths of stale references; refreshes them when <paramref name="apply"/> is true.</summary>
        /// <param name="serializedObject">The object to scan.</param>
        /// <param name="apply">True to write the resolved paths (the caller records Undo first).</param>
        /// <returns>The property paths of the stale references.</returns>
        internal static List<string> Refresh(SerializedObject serializedObject, bool apply)
        {
            var stale = new List<string>();
            var iterator = serializedObject.GetIterator();
            var enterChildren = true;
            while (iterator.Next(enterChildren))
            {
                enterChildren = true;
                if (iterator.propertyType != SerializedPropertyType.Generic || iterator.type != TypeName)
                {
                    continue;
                }

                enterChildren = false;
                var guid = iterator.FindPropertyRelative(GuidField);
                var path = iterator.FindPropertyRelative(PathField);
                if (guid == null || path == null || guid.stringValue.Length == 0)
                {
                    continue;
                }

                var resolved = AssetDatabase.GUIDToAssetPath(guid.stringValue);
                if (string.IsNullOrEmpty(resolved) || resolved == path.stringValue)
                {
                    continue;
                }

                stale.Add(iterator.propertyPath);
                if (apply)
                {
                    path.stringValue = resolved;
                }
            }

            if (apply && stale.Count > 0)
            {
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }

            return stale;
        }
    }
}
