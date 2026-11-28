using System.Globalization;
using System.Text;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Formats entries for the file log (DATA_DICTIONARY 3.2):
    /// <c>timestamp | level | category | runId | message</c>. Further message lines, the context and the
    /// exception follow on lines indented by four spaces, so every record starts with a timestamp.
    /// </summary>
    internal static class LogLineFormatter
    {
        internal const string TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
        private const string Indent = "    ";

        public static string Format(in LogEntry entry)
        {
            var sb = new StringBuilder(128);
            AppendTo(sb, entry);
            return sb.ToString();
        }

        public static void AppendTo(StringBuilder sb, in LogEntry entry)
        {
            sb.Append(entry.TimestampUtc.ToString(TimestampFormat, CultureInfo.InvariantCulture))
                .Append(" | ").Append(LevelName(entry.Level))
                .Append(" | ").Append(entry.Category)
                .Append(" | ").Append(string.IsNullOrEmpty(entry.RunId) ? "-" : entry.RunId)
                .Append(" | ");
            AppendIndented(sb, entry.Message, firstLineIndented: false);
            sb.Append('\n');
            if (!string.IsNullOrEmpty(entry.Context))
            {
                sb.Append(Indent).Append("context: ");
                AppendIndented(sb, entry.Context!, firstLineIndented: false);
                sb.Append('\n');
            }

            if (!string.IsNullOrEmpty(entry.Exception))
            {
                AppendIndented(sb, entry.Exception!, firstLineIndented: true);
                sb.Append('\n');
            }
        }

        internal static string LevelName(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Trace: return "Trace";
                case LogLevel.Debug: return "Debug";
                case LogLevel.Info: return "Info";
                case LogLevel.Warning: return "Warning";
                case LogLevel.Error: return "Error";
                default: return level.ToString();
            }
        }

        private static void AppendIndented(StringBuilder sb, string text, bool firstLineIndented)
        {
            if (firstLineIndented)
            {
                sb.Append(Indent);
            }

            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '\r')
                {
                    continue;
                }

                sb.Append(c);
                if (c == '\n' && i < text.Length - 1)
                {
                    sb.Append(Indent);
                }
            }

            // Drop a trailing newline from the text; the caller ends the line.
            if (sb.Length > 0 && sb[sb.Length - 1] == '\n')
            {
                sb.Length--;
            }
        }
    }
}
