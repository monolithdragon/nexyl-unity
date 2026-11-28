using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// A versioned project profile asset (FR-SET-01, U-05: ScriptableObject, D-053). A new asset starts as a copy of
    /// the built-in default profile. Apply it with <b>Assets &gt; Nexyl &gt; Apply Setup Profile</b> or the command
    /// <c>nexyl.setup.apply profile=&lt;asset path&gt;</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "SetupProfile", menuName = "Nexyl/Setup Profile", order = 1000)]
    public sealed class SetupProfile : ScriptableObject
    {
        [SerializeField] private int _schemaVersion = ProfileData.CurrentSchemaVersion;
        [SerializeField] private string _profileId = "project";
        [SerializeField] private string _displayName = "Project profile";
        [SerializeField] private List<string> _folders = new List<string>();
        [SerializeField] private List<FileEntry> _files = new List<FileEntry>();
        [SerializeField] private List<AssemblyEntry> _assemblies = new List<AssemblyEntry>();
        [SerializeField] private List<SettingEntry> _settings = new List<SettingEntry>();

        [Tooltip("Packages are not added by this build (FR-SET-04, D-029); listed entries produce a warning.")]
        [SerializeField] private List<string> _packages = new List<string>();

        /// <summary>Converts the asset to plain profile data.</summary>
        /// <returns>The profile data.</returns>
        public ProfileData ToData()
        {
            var files = new List<FileSpec>(_files.Count);
            foreach (var file in _files)
            {
                files.Add(new FileSpec(file.Target, file.Content, file.Mode));
            }

            var assemblies = new List<AssemblySpec>(_assemblies.Count);
            foreach (var assembly in _assemblies)
            {
                assemblies.Add(new AssemblySpec(assembly.Name, assembly.RootNamespace, assembly.Folder,
                    assembly.References.ToArray(), assembly.IsEditor));
            }

            var settings = new List<SettingSpec>(_settings.Count);
            foreach (var setting in _settings)
            {
                settings.Add(new SettingSpec(setting.Key, setting.Value));
            }

            return new ProfileData(_schemaVersion, _profileId, _displayName, _folders.ToArray(), files, assemblies, settings, _packages.ToArray());
        }

        // Called by Unity when the asset is created or reset: start from the built-in default profile.
        private void Reset() => CopyFrom(BuiltInProfiles.Default());

        internal void CopyFrom(ProfileData data)
        {
            _schemaVersion = data.SchemaVersion;
            _profileId = data.ProfileId;
            _displayName = data.DisplayName;
            _folders = new List<string>(data.Folders);
            _files = new List<FileEntry>();
            foreach (var file in data.Files)
            {
                _files.Add(new FileEntry { Target = file.Target, Content = file.Content, Mode = file.Mode });
            }

            _assemblies = new List<AssemblyEntry>();
            foreach (var assembly in data.Assemblies)
            {
                _assemblies.Add(new AssemblyEntry
                {
                    Name = assembly.Name,
                    RootNamespace = assembly.RootNamespace,
                    Folder = assembly.Folder,
                    References = new List<string>(assembly.References),
                    IsEditor = assembly.IsEditor,
                });
            }

            _settings = new List<SettingEntry>();
            foreach (var setting in data.Settings)
            {
                _settings.Add(new SettingEntry { Key = setting.Key, Value = setting.Value });
            }

            _packages = new List<string>(data.Packages);
        }

        [Serializable]
        private sealed class FileEntry
        {
            [SerializeField] private string _target = string.Empty;
            [TextArea(3, 20)] [SerializeField] private string _content = string.Empty;
            [SerializeField] private FileWriteMode _mode = FileWriteMode.CreateIfMissing;

            public string Target { get => _target; set => _target = value; }

            public string Content { get => _content; set => _content = value; }

            public FileWriteMode Mode { get => _mode; set => _mode = value; }
        }

        [Serializable]
        private sealed class AssemblyEntry
        {
            [SerializeField] private string _name = string.Empty;
            [SerializeField] private string _rootNamespace = string.Empty;
            [SerializeField] private string _folder = string.Empty;
            [SerializeField] private List<string> _references = new List<string>();
            [SerializeField] private bool _isEditor;

            public string Name { get => _name; set => _name = value; }

            public string RootNamespace { get => _rootNamespace; set => _rootNamespace = value; }

            public string Folder { get => _folder; set => _folder = value; }

            public List<string> References { get => _references; set => _references = value; }

            public bool IsEditor { get => _isEditor; set => _isEditor = value; }
        }

        [Serializable]
        private sealed class SettingEntry
        {
            [SerializeField] private string _key = string.Empty;
            [SerializeField] private string _value = string.Empty;

            public string Key { get => _key; set => _key = value; }

            public string Value { get => _value; set => _value = value; }
        }
    }
}
