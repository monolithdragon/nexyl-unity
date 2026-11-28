using System;
using System.IO;
using Nexyl.Core.Diagnostics;

namespace Nexyl.Core.Editor.IO
{
    /// <summary>
    /// Validates project-relative paths before Nexyl writes a file (D-019, ARCHITECTURE.md 8.6 T3): the path must be
    /// relative, must not contain <c>..</c> segments, must stay inside the project root and must not pass through
    /// a symbolic link or junction.
    /// </summary>
    public static class ProjectPaths
    {
        /// <summary>Resolves a project-relative path to a full path inside <paramref name="projectRoot"/>.</summary>
        /// <param name="projectRoot">Full path of the project root (the folder that contains <c>Assets</c>).</param>
        /// <param name="relativePath">Project-relative path with '/' or '\' separators.</param>
        /// <param name="fullPath">The full path, or null when the path is rejected.</param>
        /// <param name="diagnostic">NXL0302 when the path is rejected, otherwise null.</param>
        /// <returns>True when the path is accepted.</returns>
        public static bool TryResolve(string projectRoot, string? relativePath, out string? fullPath, out Diagnostic? diagnostic)
        {
            fullPath = null;
            if (relativePath == null || relativePath.Trim().Length == 0)
            {
                diagnostic = Rejected(relativePath, "it is empty");
                return false;
            }

            var normalized = relativePath.Replace('\\', '/');
            if (Path.IsPathRooted(normalized) || normalized.StartsWith("/", StringComparison.Ordinal) ||
                (normalized.Length >= 2 && normalized[1] == ':'))
            {
                diagnostic = Rejected(relativePath, "it is absolute");
                return false;
            }

            var segments = normalized.Split('/');
            for (var i = 0; i < segments.Length; i++)
            {
                if (segments[i] == "..")
                {
                    diagnostic = Rejected(relativePath, "it contains '..'");
                    return false;
                }

                if (segments[i].IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    diagnostic = Rejected(relativePath, "it contains an invalid character");
                    return false;
                }
            }

            var root = Path.GetFullPath(projectRoot).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var candidate = Path.GetFullPath(Path.Combine(root, normalized.Replace('/', Path.DirectorySeparatorChar)));
            if (!candidate.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                diagnostic = Rejected(relativePath, "it leaves the project folder");
                return false;
            }

            // Reject links on the way, so a junction inside the project cannot redirect a write outside it.
            var current = candidate;
            while (current.Length > root.Length)
            {
                if ((File.Exists(current) || Directory.Exists(current)) &&
                    (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                {
                    diagnostic = Rejected(relativePath, "it passes through a symbolic link or junction");
                    return false;
                }

                current = Path.GetDirectoryName(current) ?? root;
            }

            fullPath = candidate;
            diagnostic = null;
            return true;
        }

        private static Diagnostic Rejected(string? path, string reason) =>
            new Diagnostic(DiagnosticCodes.PathOutsideProject, Severity.Error,
                "The path '" + path + "' was rejected because " + reason + ". Use a project-relative path such as Assets/Settings/file.asset.",
                "paths#nxl0302");
    }
}
