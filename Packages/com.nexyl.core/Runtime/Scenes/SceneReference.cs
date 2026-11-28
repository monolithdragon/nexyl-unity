using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nexyl.Core.Scenes
{
    /// <summary>
    /// A serializable reference to a scene asset that survives renames and works in builds (FR-CORE-08).
    /// It stores the scene's asset GUID and its path. In the editor <see cref="Path"/> is resolved from the GUID,
    /// so a renamed or moved scene is still found; a player build uses the stored path.
    /// </summary>
    /// <remarks>
    /// <para>The Inspector shows a scene field. The stored path is refreshed when the field is set, by the command
    /// <c>nexyl.core.refresh_scene_references</c> (assets) and during the build (scenes).</para>
    /// <para>Load it with <c>SceneManager.LoadScene(reference.Path)</c>; the scene must be in the build profile.</para>
    /// </remarks>
    [Serializable]
    public sealed class SceneReference
    {
        [SerializeField] private string _guid = string.Empty;
        [SerializeField] private string _path = string.Empty;

        /// <summary>Creates an empty reference.</summary>
        public SceneReference()
        {
        }

        /// <summary>Creates a reference from a GUID and a path (editor tools and tests).</summary>
        /// <param name="guid">The asset GUID of the scene (32 hex characters), or empty.</param>
        /// <param name="path">The project-relative path, for example <c>Assets/Scenes/Main.unity</c>.</param>
        public SceneReference(string guid, string path)
        {
            _guid = guid ?? string.Empty;
            _path = path ?? string.Empty;
        }

        /// <summary>The asset GUID of the scene, or empty.</summary>
        public string Guid => _guid;

        /// <summary>The stored path. In a player this is the only source; in the editor it may be stale after a rename.</summary>
        public string StoredPath => _path;

        /// <summary>
        /// The scene path. In the editor it comes from the GUID (rename-safe), falling back to the stored path;
        /// in a player it is the stored path.
        /// </summary>
        public string Path
        {
            get
            {
#if UNITY_EDITOR
                if (_guid.Length > 0)
                {
                    var resolved = UnityEditor.AssetDatabase.GUIDToAssetPath(_guid);
                    if (!string.IsNullOrEmpty(resolved))
                    {
                        return resolved;
                    }
                }
#endif
                return _path;
            }
        }

        /// <summary>True when the reference points at a scene.</summary>
        public bool IsSet => _guid.Length > 0 || _path.Length > 0;

        /// <summary>The scene name: the file name of <see cref="Path"/> without extension, or empty.</summary>
        public string Name
        {
            get
            {
                var path = Path;
                if (path.Length == 0)
                {
                    return string.Empty;
                }

                var slash = path.LastIndexOf('/');
                var start = slash + 1;
                var dot = path.LastIndexOf('.');
                return dot > start ? path.Substring(start, dot - start) : path.Substring(start);
            }
        }

        /// <summary>The build index of the scene, or -1 when it is not in the build.</summary>
        public int BuildIndex => IsSet ? SceneUtility.GetBuildIndexByScenePath(Path) : -1;

        /// <summary>True when the scene is part of the build.</summary>
        public bool IsInBuild => BuildIndex >= 0;

        /// <summary>True when the stored path differs from the path resolved from the GUID (editor only; always false in a player).</summary>
        public bool IsStoredPathStale => !string.Equals(Path, _path, StringComparison.Ordinal);

        /// <inheritdoc />
        public override string ToString() => IsSet ? Path : "(none)";
    }
}
