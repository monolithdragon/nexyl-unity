using System.IO;
using Nexyl.Core.Logging;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Core.Editor.Logging
{
    /// <summary>
    /// Installs the editor-only sinks: the rotating file log in <c>Logs/Nexyl/</c> (Info and above) and the
    /// in-memory ring buffer (ARCHITECTURE.md 8.1). The file sink is flushed on every editor update, when the
    /// editor quits and before code unloads.
    /// </summary>
    internal static class EditorLoggingBootstrap
    {
        internal const string FileSinkId = "nexyl.file";
        internal const string MemorySinkId = "nexyl.memory";

        [InitializeOnLoadMethod]
        internal static void Install()
        {
            // Application.dataPath is <project>/Assets, so the parent is the project root (D-019: writes stay inside it).
            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
            var directory = Path.Combine(Path.Combine(projectRoot, "Logs"), "Nexyl");
            NexylLog.AddSink(FileSinkId, new RotatingFileLogSink(directory));
            if (!NexylLog.TryGetSink(MemorySinkId, out _))
            {
                NexylLog.AddSink(MemorySinkId, new RingBufferLogSink());
            }

            EditorApplication.update -= FlushPending;
            EditorApplication.update += FlushPending;
            EditorApplication.quitting -= NexylLog.Flush;
            EditorApplication.quitting += NexylLog.Flush;
        }

        private static void FlushPending()
        {
            if (NexylLog.TryGetSink(FileSinkId, out var sink) && sink is RotatingFileLogSink file && file.HasPending)
            {
                file.Flush();
            }
        }
    }
}
