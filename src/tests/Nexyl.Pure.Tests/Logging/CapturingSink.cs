using System;
using System.Collections.Generic;
using Nexyl.Core.Logging;

namespace Nexyl.Pure.Tests.Logging
{
    internal sealed class CapturingSink : ILogSink
    {
        public CapturingSink(LogLevel minimumLevel = LogLevel.Trace, bool throwOnWrite = false)
        {
            MinimumLevel = minimumLevel;
            ThrowOnWrite = throwOnWrite;
        }

        public LogLevel MinimumLevel { get; }

        public bool ThrowOnWrite { get; }

        public List<LogEntry> Entries { get; } = new List<LogEntry>();

        public int Flushes { get; private set; }

        public void Write(in LogEntry entry)
        {
            if (ThrowOnWrite)
            {
                throw new InvalidOperationException("sink failure");
            }

            Entries.Add(entry);
        }

        public void Flush() => Flushes++;
    }
}
