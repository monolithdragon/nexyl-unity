using System;

namespace Nexyl.Core.Logging
{
    /// <summary>One log entry (DATA_DICTIONARY 3.2).</summary>
    public readonly struct LogEntry
    {
        /// <summary>Creates a log entry.</summary>
        /// <param name="timestampUtc">UTC time of the entry.</param>
        /// <param name="level">The level.</param>
        /// <param name="category">Category in the form <c>Nexyl.&lt;Package&gt;[.&lt;Subsystem&gt;]</c>.</param>
        /// <param name="message">The message.</param>
        /// <param name="exception">Exception text (type, message, stack trace), or null.</param>
        /// <param name="context">Project-relative object or asset reference, or null.</param>
        /// <param name="runId">Correlation id of a command run, or null.</param>
        public LogEntry(DateTime timestampUtc, LogLevel level, string category, string message,
            string? exception = null, string? context = null, string? runId = null)
        {
            TimestampUtc = timestampUtc;
            Level = level;
            Category = category;
            Message = message;
            Exception = exception;
            Context = context;
            RunId = runId;
        }

        /// <summary>UTC time of the entry.</summary>
        public DateTime TimestampUtc { get; }

        /// <summary>The level.</summary>
        public LogLevel Level { get; }

        /// <summary>The category.</summary>
        public string Category { get; }

        /// <summary>The message.</summary>
        public string Message { get; }

        /// <summary>Exception text, or null.</summary>
        public string? Exception { get; }

        /// <summary>Object or asset reference, or null.</summary>
        public string? Context { get; }

        /// <summary>Command run correlation id, or null.</summary>
        public string? RunId { get; }
    }
}
