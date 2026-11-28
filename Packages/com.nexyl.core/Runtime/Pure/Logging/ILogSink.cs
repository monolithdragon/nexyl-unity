namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Destination of log entries. Implementations must be thread-safe and must not call back into
    /// <see cref="NexylLog"/>.
    /// </summary>
    public interface ILogSink
    {
        /// <summary>The lowest level this sink accepts.</summary>
        LogLevel MinimumLevel { get; }

        /// <summary>Writes one entry. Called only for entries at or above <see cref="MinimumLevel"/>.</summary>
        /// <param name="entry">The entry.</param>
        void Write(in LogEntry entry);

        /// <summary>Writes any buffered entries to their destination.</summary>
        void Flush();
    }
}
