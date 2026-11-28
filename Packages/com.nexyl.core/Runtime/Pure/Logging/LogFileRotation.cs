using System;
using System.Globalization;
using System.IO;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// File naming and rotation for <see cref="RotatingFileLogSink"/>: one file per UTC day
    /// (<c>nexyl-yyyyMMdd.log</c>). A file that would grow past the size limit is rolled to
    /// <c>nexyl-yyyyMMdd.1.log</c>, <c>.2.log</c>, and so on. At most <c>maxFiles</c> files are kept; the oldest are deleted.
    /// </summary>
    internal static class LogFileRotation
    {
        public static string PathFor(string directory, string prefix, DateTime utc)
        {
            return Path.Combine(directory, prefix + "-" + utc.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".log");
        }

        /// <summary>Rolls <paramref name="path"/> if appending <paramref name="incomingBytes"/> would exceed the limit, then prunes old files.</summary>
        public static void PrepareForAppend(string path, long incomingBytes, long maxFileBytes, int maxFiles)
        {
            var file = new FileInfo(path);
            if (file.Exists && file.Length > 0 && file.Length + incomingBytes > maxFileBytes)
            {
                Roll(path, maxFiles);
            }

            var directory = Path.GetDirectoryName(path);
            if (directory != null)
            {
                // A file about to be created needs a free slot; an existing target already counts.
                var keep = File.Exists(path) ? maxFiles : maxFiles - 1;
                Prune(directory, PrefixOf(path), keep);
            }
        }

        /// <summary>Deletes the oldest files of the prefix until at most <paramref name="keep"/> remain.</summary>
        public static void Prune(string directory, string prefix, int keep)
        {
            if (!Directory.Exists(directory))
            {
                return;
            }

            var files = new DirectoryInfo(directory).GetFiles(prefix + "-*.log");
            if (files.Length <= keep)
            {
                return;
            }

            // Newest first: last write time, then name (the base file sorts before its numbered rolls).
            Array.Sort(files, (a, b) =>
            {
                var byTime = b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc);
                return byTime != 0 ? byTime : string.CompareOrdinal(a.Name, b.Name);
            });
            for (var i = Math.Max(keep, 0); i < files.Length; i++)
            {
                files[i].Delete();
            }
        }

        internal static string NumberedPath(string path, int number)
        {
            var withoutExtension = path.Substring(0, path.Length - ".log".Length);
            return withoutExtension + "." + number.ToString(CultureInfo.InvariantCulture) + ".log";
        }

        private static void Roll(string path, int maxFiles)
        {
            var highest = Math.Max(maxFiles - 1, 1);
            var oldest = NumberedPath(path, highest);
            if (File.Exists(oldest))
            {
                File.Delete(oldest);
            }

            for (var n = highest - 1; n >= 1; n--)
            {
                var source = NumberedPath(path, n);
                if (File.Exists(source))
                {
                    File.Move(source, NumberedPath(path, n + 1));
                }
            }

            File.Move(path, NumberedPath(path, 1));
        }

        private static string PrefixOf(string path)
        {
            var name = Path.GetFileName(path);
            var dash = name.LastIndexOf('-');
            return dash > 0 ? name.Substring(0, dash) : name;
        }
    }
}
