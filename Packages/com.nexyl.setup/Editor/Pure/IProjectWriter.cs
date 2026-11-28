namespace Nexyl.Setup.Editor
{
    /// <summary>Write access to the project, used by <see cref="SetupApplier"/>. Paths are validated before.</summary>
    public interface IProjectWriter
    {
        /// <summary>Creates a folder (and its parents).</summary>
        /// <param name="path">Project-relative path.</param>
        void CreateFolder(string path);

        /// <summary>Deletes an empty folder that the run created (rollback).</summary>
        /// <param name="path">Project-relative path.</param>
        void DeleteFolder(string path);

        /// <summary>Writes a file atomically.</summary>
        /// <param name="path">Project-relative path.</param>
        /// <param name="content">The content.</param>
        void WriteFile(string path, string content);

        /// <summary>Deletes a file that the run created (rollback).</summary>
        /// <param name="path">Project-relative path.</param>
        void DeleteFile(string path);

        /// <summary>Sets a supported setting to a normalized value.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        void SetSetting(string key, string value);

        /// <summary>Stores the previous content of a file before it is replaced, for manual recovery.</summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="path">Project-relative path.</param>
        /// <param name="content">The previous content.</param>
        void Backup(string runId, string path, string content);
    }
}
