namespace Nexyl.Core.Diagnostics
{
    /// <summary>Where a <see cref="Diagnostic"/> applies. Every part is optional (DATA_DICTIONARY 3.1).</summary>
    public sealed class DiagnosticLocation
    {
        /// <summary>Creates a location. Paths must be project-relative and use '/' separators.</summary>
        /// <param name="assetPath">Project-relative asset path.</param>
        /// <param name="assetGuid">Unity asset GUID.</param>
        /// <param name="objectPath">Hierarchy path inside the asset.</param>
        /// <param name="propertyPath"><c>SerializedProperty.propertyPath</c> of the affected field.</param>
        /// <param name="file">Project-relative source file.</param>
        /// <param name="line">1-based source line, or 0 when unknown.</param>
        public DiagnosticLocation(
            string? assetPath = null,
            string? assetGuid = null,
            string? objectPath = null,
            string? propertyPath = null,
            string? file = null,
            int line = 0)
        {
            AssetPath = assetPath;
            AssetGuid = assetGuid;
            ObjectPath = objectPath;
            PropertyPath = propertyPath;
            File = file;
            Line = line < 0 ? 0 : line;
        }

        /// <summary>Project-relative asset path, for example <c>Assets/Prefabs/Player.prefab</c>.</summary>
        public string? AssetPath { get; }

        /// <summary>Unity asset GUID.</summary>
        public string? AssetGuid { get; }

        /// <summary>Hierarchy path inside the asset, for example <c>Root/Child</c>.</summary>
        public string? ObjectPath { get; }

        /// <summary><c>SerializedProperty.propertyPath</c> of the affected field.</summary>
        public string? PropertyPath { get; }

        /// <summary>Project-relative source file.</summary>
        public string? File { get; }

        /// <summary>1-based source line, or 0 when unknown.</summary>
        public int Line { get; }

        /// <summary>True when no part of the location is set.</summary>
        public bool IsEmpty =>
            AssetPath == null && AssetGuid == null && ObjectPath == null && PropertyPath == null && File == null;
    }
}
