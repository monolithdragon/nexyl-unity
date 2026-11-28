using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Writes log entries to daily UTF-8 files with size-based rotation (default 5 MB x 5 files, ARCHITECTURE.md 8.1).
    /// <see cref="Write"/> only queues the formatted line; <see cref="Flush"/> appends the queue to disk.
    /// The owner must call <see cref="Flush"/> regularly (for example once per editor update) and before code unloads.
    /// </summary>
#if UNITY_6000_5_OR_NEWER
    // Static state is reset by NexylLifecycle, not by Unity (D-052, K-09).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public sealed class RotatingFileLogSink : ILogSink
    {
        /// <summary>Default size limit of one file in bytes.</summary>
        public const long DefaultMaxFileBytes = 5L * 1024 * 1024;

        /// <summary>Default number of files kept.</summary>
        public const int DefaultMaxFiles = 5;

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        private readonly ConcurrentQueue<QueuedLine> _queue = new ConcurrentQueue<QueuedLine>();
        private readonly object _flushGate = new object();
        private readonly StringBuilder _batch = new StringBuilder(4096);

        /// <summary>Creates a file sink.</summary>
        /// <param name="directory">Folder of the log files; the caller validates that it is inside the project.</param>
        /// <param name="minimumLevel">The lowest level written.</param>
        /// <param name="maxFileBytes">Size limit of one file.</param>
        /// <param name="maxFiles">Number of files kept, at least 1.</param>
        /// <param name="filePrefix">File name prefix.</param>
        public RotatingFileLogSink(string directory, LogLevel minimumLevel = LogLevel.Info,
            long maxFileBytes = DefaultMaxFileBytes, int maxFiles = DefaultMaxFiles, string filePrefix = "nexyl")
        {
            if (string.IsNullOrEmpty(directory))
            {
                throw new ArgumentException("Directory must not be empty.", nameof(directory));
            }

            if (maxFileBytes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxFileBytes));
            }

            if (maxFiles < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxFiles));
            }

            Directory = directory;
            MinimumLevel = minimumLevel;
            MaxFileBytes = maxFileBytes;
            MaxFiles = maxFiles;
            FilePrefix = filePrefix;
        }

        /// <inheritdoc />
        public LogLevel MinimumLevel { get; }

        /// <summary>Folder of the log files.</summary>
        public string Directory { get; }

        /// <summary>Size limit of one file in bytes.</summary>
        public long MaxFileBytes { get; }

        /// <summary>Number of files kept.</summary>
        public int MaxFiles { get; }

        /// <summary>File name prefix.</summary>
        public string FilePrefix { get; }

        /// <summary>True if entries are waiting for <see cref="Flush"/>.</summary>
        public bool HasPending => !_queue.IsEmpty;

        /// <inheritdoc />
        public void Write(in LogEntry entry)
        {
            _queue.Enqueue(new QueuedLine(entry.TimestampUtc, LogLineFormatter.Format(entry)));
        }

        /// <inheritdoc />
        public void Flush()
        {
            if (_queue.IsEmpty)
            {
                return;
            }

            lock (_flushGate)
            {
                System.IO.Directory.CreateDirectory(Directory);
                string? currentPath = null;
                while (_queue.TryDequeue(out var line))
                {
                    var path = LogFileRotation.PathFor(Directory, FilePrefix, line.TimestampUtc);
                    if (currentPath != null && !string.Equals(path, currentPath, StringComparison.Ordinal))
                    {
                        AppendBatch(currentPath);
                    }

                    currentPath = path;
                    _batch.Append(line.Text);
                    if (_batch.Length >= 64 * 1024)
                    {
                        AppendBatch(currentPath);
                    }
                }

                if (currentPath != null)
                {
                    AppendBatch(currentPath);
                }
            }
        }

        private void AppendBatch(string path)
        {
            if (_batch.Length == 0)
            {
                return;
            }

            var text = _batch.ToString();
            _batch.Length = 0;
            LogFileRotation.PrepareForAppend(path, Utf8NoBom.GetByteCount(text), MaxFileBytes, MaxFiles);
            File.AppendAllText(path, text, Utf8NoBom);
        }

        private readonly struct QueuedLine
        {
            public QueuedLine(DateTime timestampUtc, string text)
            {
                TimestampUtc = timestampUtc;
                Text = text;
            }

            public DateTime TimestampUtc { get; }

            public string Text { get; }
        }
    }
}
