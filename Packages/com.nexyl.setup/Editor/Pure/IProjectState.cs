namespace Nexyl.Setup.Editor
{
    /// <summary>Read access to the project, as the planner sees it. All paths are project-relative.</summary>
    public interface IProjectState
    {
        /// <summary>Full path of the project root.</summary>
        string Root { get; }

        /// <summary>Returns true when the folder exists.</summary>
        /// <param name="path">Project-relative path.</param>
        /// <returns>True when it exists.</returns>
        bool FolderExists(string path);

        /// <summary>Returns the file content, or null when the file does not exist.</summary>
        /// <param name="path">Project-relative path.</param>
        /// <returns>The content or null.</returns>
        string? ReadFile(string path);

        /// <summary>Reads a supported setting.</summary>
        /// <param name="key">The setting key.</param>
        /// <param name="value">The current value as text.</param>
        /// <returns>False when the key is not supported.</returns>
        bool TryGetSetting(string key, out string value);

        /// <summary>Returns true when <paramref name="value"/> is valid for <paramref name="key"/>.</summary>
        /// <param name="key">A supported setting key.</param>
        /// <param name="value">The value as text.</param>
        /// <param name="normalized">The value in its canonical form, used for comparison and writing.</param>
        /// <returns>True when valid.</returns>
        bool TryNormalizeSetting(string key, string value, out string normalized);
    }
}
