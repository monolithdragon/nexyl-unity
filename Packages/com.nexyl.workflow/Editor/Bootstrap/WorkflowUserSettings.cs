using System;
using System.IO;
using System.Text;
using Nexyl.Core.Editor.IO;
using Nexyl.Core.Logging;
using UnityEngine;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// Per-user workflow settings in <c>UserSettings/Nexyl/Workflow.json</c> (not version controlled, D-017).
    /// A file written by a newer schema version is never overwritten, so its unknown fields are not lost
    /// (CLAUDE.md 5.12); changes are then kept in memory for the session only.
    /// </summary>
    [Serializable]
    internal sealed class WorkflowUserSettings
    {
        internal const string RelativePath = "UserSettings/Nexyl/Workflow.json";
        internal const int CurrentSchemaVersion = 1;

        [SerializeField] private int _schemaVersion = CurrentSchemaVersion;
        [SerializeField] private bool _playFromBootstrap;
        [SerializeField] private string _bootstrapSceneGuid = string.Empty;

        public bool PlayFromBootstrap
        {
            get => _playFromBootstrap;
            set => _playFromBootstrap = value;
        }

        public string BootstrapSceneGuid
        {
            get => _bootstrapSceneGuid;
            set => _bootstrapSceneGuid = value ?? string.Empty;
        }

        public static WorkflowUserSettings Load(string projectRoot)
        {
            var path = Path.Combine(projectRoot, RelativePath);
            if (!File.Exists(path))
            {
                return new WorkflowUserSettings();
            }

            var settings = new WorkflowUserSettings();
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path, Encoding.UTF8), settings);
            return settings;
        }

        /// <summary>True when the file comes from a newer version; <see cref="Save"/> then does not write it.</summary>
        public bool IsFromNewerVersion => _schemaVersion > CurrentSchemaVersion;

        public void Save(string projectRoot)
        {
            if (IsFromNewerVersion)
            {
                NexylLog.Warning("Nexyl.Workflow",
                    "{0} was written by a newer Nexyl Workflow and is not overwritten. Update the package to save workflow settings.",
                    RelativePath);
                return;
            }

            if (ProjectPaths.TryResolve(projectRoot, RelativePath, out var full, out _) && full != null)
            {
                AtomicFile.WriteAllText(full, JsonUtility.ToJson(this, true) + "\n");
            }
        }
    }
}
