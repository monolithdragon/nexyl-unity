using UnityEngine;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Writes Warning and Error entries to the Unity Console (NFR-03: the Console only receives problems
    /// the user can fix). Lower levels never reach the Console.
    /// </summary>
    internal sealed class UnityConsoleLogSink : ILogSink
    {
        internal const string Id = "nexyl.console";

        public LogLevel MinimumLevel => LogLevel.Warning;

        public void Write(in LogEntry entry)
        {
            var text = Format(entry);
            if (entry.Level >= LogLevel.Error)
            {
                Debug.LogError(text);
            }
            else
            {
                Debug.LogWarning(text);
            }
        }

        public void Flush()
        {
        }

        internal static string Format(in LogEntry entry)
        {
            var text = "[" + entry.Category + "] " + entry.Message;
            if (!string.IsNullOrEmpty(entry.Context))
            {
                text += " (" + entry.Context + ")";
            }

            if (!string.IsNullOrEmpty(entry.Exception))
            {
                text += "\n" + entry.Exception;
            }

            return text;
        }
    }
}
