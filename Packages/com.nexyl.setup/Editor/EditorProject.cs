using System.IO;
using System.Text;
using Nexyl.Core.Editor.IO;
using UnityEditor;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// The real project for <see cref="SetupPlanner"/> and <see cref="SetupApplier"/>: files through
    /// <see cref="AtomicFile"/>, settings through <see cref="SetupSettingsAccess"/>, backups in
    /// <c>Library/Nexyl/Setup/Backups/&lt;runId&gt;/</c> (ARCHITECTURE.md 8.4).
    /// </summary>
    internal sealed class EditorProject : IProjectState, IProjectWriter
    {
        internal const string BackupFolder = "Library/Nexyl/Setup/Backups";

        public EditorProject(string root)
        {
            Root = root;
        }

        public string Root { get; }

        public bool FolderExists(string path) => Directory.Exists(Full(path));

        public string? ReadFile(string path)
        {
            var full = Full(path);
            return File.Exists(full) ? File.ReadAllText(full, Encoding.UTF8) : null;
        }

        public bool TryGetSetting(string key, out string value) => SetupSettingsAccess.TryGet(key, out value);

        public bool TryNormalizeSetting(string key, string value, out string normalized) =>
            SetupSettingsAccess.TryNormalize(key, value, out normalized);

        public void CreateFolder(string path) => Directory.CreateDirectory(Full(path));

        public void DeleteFolder(string path)
        {
            var full = Full(path);
            if (Directory.Exists(full) && Directory.GetFileSystemEntries(full).Length == 0)
            {
                Directory.Delete(full);
            }
        }

        public void WriteFile(string path, string content) => AtomicFile.WriteAllText(Full(path), content);

        public void DeleteFile(string path)
        {
            var full = Full(path);
            if (File.Exists(full))
            {
                File.Delete(full);
            }
        }

        public void SetSetting(string key, string value) => SetupSettingsAccess.Set(key, value);

        public void Backup(string runId, string path, string content) =>
            AtomicFile.WriteAllText(Full(BackupFolder + "/" + runId + "/" + path), content);

        /// <summary>Saves settings and imports the new files after an apply.</summary>
        public static void Commit()
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // Paths were validated by the planner (ProjectPaths.TryResolve); this only joins them.
        private string Full(string path) => Path.Combine(Root, path.Replace('/', Path.DirectorySeparatorChar));
    }
}
