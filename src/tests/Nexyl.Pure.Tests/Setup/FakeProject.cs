using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Nexyl.Setup.Editor;

namespace Nexyl.Pure.Tests.Setup
{
    /// <summary>In-memory project for setup tests; can fail on the n-th write to test rollback.</summary>
    internal sealed class FakeProject : IProjectState, IProjectWriter
    {
        private static readonly string[] Supported =
        {
            SetupSettingKeys.EnterPlayModeOptionsEnabled, SetupSettingKeys.DisableDomainReload,
            SetupSettingKeys.SerializationMode, SetupSettingKeys.LineEndingsForNewScripts,
        };

        public FakeProject()
        {
            Settings[SetupSettingKeys.EnterPlayModeOptionsEnabled] = "false";
            Settings[SetupSettingKeys.DisableDomainReload] = "false";
            Settings[SetupSettingKeys.SerializationMode] = "ForceText";
            Settings[SetupSettingKeys.LineEndingsForNewScripts] = "OSNative";
            Folders.Add("Assets");
        }

        // A real, empty folder: ProjectPaths.TryResolve checks for links on disk.
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "nexyl-fake-project");

        public HashSet<string> Folders { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, string> Files { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, string> Settings { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

        public Dictionary<string, string> Backups { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

        public int Writes { get; private set; }

        public int FailOnWrite { get; set; }

        public bool FolderExists(string path) => Folders.Contains(path);

        public string? ReadFile(string path) => Files.TryGetValue(path, out var content) ? content : null;

        public bool TryGetSetting(string key, out string value)
        {
            if (Supported.Contains(key))
            {
                value = Settings[key];
                return true;
            }

            value = string.Empty;
            return false;
        }

        public bool TryNormalizeSetting(string key, string value, out string normalized)
        {
            normalized = value;
            switch (key)
            {
                case SetupSettingKeys.EnterPlayModeOptionsEnabled:
                case SetupSettingKeys.DisableDomainReload:
                    normalized = value.ToLowerInvariant();
                    return normalized == "true" || normalized == "false";
                case SetupSettingKeys.SerializationMode:
                    return value == "ForceText" || value == "ForceBinary" || value == "Mixed";
                case SetupSettingKeys.LineEndingsForNewScripts:
                    return value == "OSNative" || value == "Unix" || value == "Windows";
                default:
                    return false;
            }
        }

        public void CreateFolder(string path)
        {
            Count();
            Folders.Add(path);
        }

        public void DeleteFolder(string path) => Folders.Remove(path);

        public void WriteFile(string path, string content)
        {
            Count();
            Files[path] = content;
        }

        public void DeleteFile(string path) => Files.Remove(path);

        public void SetSetting(string key, string value)
        {
            Count();
            Settings[key] = value;
        }

        public void Backup(string runId, string path, string content) => Backups[runId + "/" + path] = content;

        public string Snapshot() =>
            string.Join("|", Folders.OrderBy(f => f, StringComparer.Ordinal)) + "#" +
            string.Join("|", Files.OrderBy(f => f.Key, StringComparer.Ordinal).Select(f => f.Key + "=" + f.Value)) + "#" +
            string.Join("|", Settings.OrderBy(s => s.Key, StringComparer.Ordinal).Select(s => s.Key + "=" + s.Value));

        private void Count()
        {
            Writes++;
            if (FailOnWrite > 0 && Writes == FailOnWrite)
            {
                // Make later writes succeed, so the rollback itself can run.
                FailOnWrite = 0;
                throw new IOException("Injected failure.");
            }
        }
    }
}
