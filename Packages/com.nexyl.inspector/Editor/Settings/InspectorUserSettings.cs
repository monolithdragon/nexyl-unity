using System;
using System.IO;
using System.Text;
using Nexyl.Core.Editor.IO;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Settings
{
    /// <summary>
    /// Per-user inspector settings in <c>UserSettings/Nexyl/Inspector.json</c> (not version controlled, D-017).
    /// <see cref="Enabled"/> = false turns the generated and fallback editors off (D-058 6.): every type then gets
    /// Unity's default inspector, only the field-level drawers stay. A file from a newer schema is never overwritten
    /// (CLAUDE.md 5.12). The loaded value is cached for the session and cleared before code unloading.
    /// </summary>
    [Serializable]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class InspectorUserSettings
    {
        internal const string RelativePath = "UserSettings/Nexyl/Inspector.json";
        internal const int CurrentSchemaVersion = 1;
        private const string Owner = "Nexyl.Inspector.UserSettings";

        private static InspectorUserSettings? _current;

        [SerializeField] private int _schemaVersion = CurrentSchemaVersion;
        [SerializeField] private bool _enabled = true;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        /// <summary>True when the file comes from a newer version; <see cref="Save"/> then does not write it.</summary>
        public bool IsFromNewerVersion => _schemaVersion > CurrentSchemaVersion;

        /// <summary>The settings of this project, loaded once per session.</summary>
        public static InspectorUserSettings Current => _current ??= Load(ProjectRoot());

        internal static string ProjectRoot() => Directory.GetParent(Application.dataPath)?.FullName ?? Directory.GetCurrentDirectory();

        public static InspectorUserSettings Load(string projectRoot)
        {
            var settings = new InspectorUserSettings();
            var path = Path.Combine(projectRoot, RelativePath);
            if (File.Exists(path))
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(path, Encoding.UTF8), settings);
            }

            return settings;
        }

        /// <summary>Saves and makes these settings current; inspectors pick them up when they are rebuilt.</summary>
        public void Save(string projectRoot)
        {
            _current = this;
            if (IsFromNewerVersion)
            {
                NexylLog.Warning(InspectorLog.Category,
                    "{0} was written by a newer Nexyl Inspector and is not overwritten. Update the package to save inspector settings.",
                    RelativePath);
                return;
            }

            if (ProjectPaths.TryResolve(projectRoot, RelativePath, out var full, out _) && full != null)
            {
                AtomicFile.WriteAllText(full, JsonUtility.ToJson(this, true) + "\n");
            }
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            NexylLifecycle.RegisterCodeUnloading(Owner, () => _current = null);
        }
    }
}
