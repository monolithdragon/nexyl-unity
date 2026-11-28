using System;
using System.IO;
using System.Text;

namespace Nexyl.Core.Editor.IO
{
    /// <summary>
    /// Atomic text writes (CODING_STANDARDS.md 10.): the text goes to a temporary file in the same folder, which
    /// then replaces the target. A reader never sees a half-written file. Text is UTF-8 without BOM.
    /// Validate the path with <see cref="ProjectPaths.TryResolve"/> first.
    /// </summary>
    public static class AtomicFile
    {
        private const string TempSuffix = ".nexyl-tmp";

        /// <summary>Writes <paramref name="text"/> atomically, creating the folder when needed.</summary>
        /// <param name="fullPath">Validated full path.</param>
        /// <param name="text">The text.</param>
        public static void WriteAllText(string fullPath, string text)
        {
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var temp = fullPath + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + TempSuffix;
            try
            {
                File.WriteAllText(temp, text, new UTF8Encoding(false));
                if (File.Exists(fullPath))
                {
                    File.Replace(temp, fullPath, null);
                }
                else
                {
                    File.Move(temp, fullPath);
                }
            }
            finally
            {
                if (File.Exists(temp))
                {
                    File.Delete(temp);
                }
            }
        }

        /// <summary>Writes atomically only when the current content differs (FR-WF-01: write only on change).</summary>
        /// <param name="fullPath">Validated full path.</param>
        /// <param name="text">The text.</param>
        /// <returns>True when the file was written.</returns>
        public static bool WriteAllTextIfChanged(string fullPath, string text)
        {
            if (File.Exists(fullPath) && string.Equals(File.ReadAllText(fullPath, Encoding.UTF8), text, StringComparison.Ordinal))
            {
                return false;
            }

            WriteAllText(fullPath, text);
            return true;
        }
    }
}
