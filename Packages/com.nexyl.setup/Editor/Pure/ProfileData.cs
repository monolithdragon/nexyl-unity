using System;
using System.Collections.Generic;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// A project profile as plain data (FR-SET-01, DATA_DICTIONARY 3.4). The editor converts a
    /// <c>SetupProfile</c> asset to this; the planner and the tests use only this type.
    /// </summary>
    public sealed class ProfileData
    {
        /// <summary>The profile format version this package writes and reads.</summary>
        public const int CurrentSchemaVersion = 1;

        /// <summary>Creates a profile.</summary>
        /// <param name="schemaVersion">Format version.</param>
        /// <param name="profileId">Stable identifier.</param>
        /// <param name="displayName">Name for people.</param>
        /// <param name="folders">Project-relative folders to create.</param>
        /// <param name="files">Files to create or update.</param>
        /// <param name="assemblies">Assembly definitions to create.</param>
        /// <param name="settings">Project settings to set.</param>
        /// <param name="packages">Package names (only internal builds act on them, D-029).</param>
        public ProfileData(int schemaVersion, string profileId, string displayName,
            IReadOnlyList<string>? folders = null, IReadOnlyList<FileSpec>? files = null,
            IReadOnlyList<AssemblySpec>? assemblies = null, IReadOnlyList<SettingSpec>? settings = null,
            IReadOnlyList<string>? packages = null)
        {
            SchemaVersion = schemaVersion;
            ProfileId = profileId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            Folders = folders ?? Array.Empty<string>();
            Files = files ?? Array.Empty<FileSpec>();
            Assemblies = assemblies ?? Array.Empty<AssemblySpec>();
            Settings = settings ?? Array.Empty<SettingSpec>();
            Packages = packages ?? Array.Empty<string>();
        }

        /// <summary>Format version.</summary>
        public int SchemaVersion { get; }

        /// <summary>Stable identifier.</summary>
        public string ProfileId { get; }

        /// <summary>Name for people.</summary>
        public string DisplayName { get; }

        /// <summary>Folders to create.</summary>
        public IReadOnlyList<string> Folders { get; }

        /// <summary>Files to create or update.</summary>
        public IReadOnlyList<FileSpec> Files { get; }

        /// <summary>Assembly definitions to create.</summary>
        public IReadOnlyList<AssemblySpec> Assemblies { get; }

        /// <summary>Project settings to set.</summary>
        public IReadOnlyList<SettingSpec> Settings { get; }

        /// <summary>Package names; ignored with NXL4007 outside internal builds.</summary>
        public IReadOnlyList<string> Packages { get; }
    }
}
