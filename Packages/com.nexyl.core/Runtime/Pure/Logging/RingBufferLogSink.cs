using System;
using System.Collections.Generic;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Keeps the most recent log entries in memory (2,000 by default), for diagnostic views.
    /// Thread-safe. Writing does not allocate.
    /// </summary>
    public sealed class RingBufferLogSink : ILogSink
    {
        /// <summary>The default capacity (ARCHITECTURE.md 8.1).</summary>
        public const int DefaultCapacity = 2000;

        private readonly object _gate = new object();
        private readonly LogEntry[] _buffer;
        private int _next;
        private int _count;

        /// <summary>Creates a ring buffer sink.</summary>
        /// <param name="capacity">Maximum number of entries kept; must be positive.</param>
        /// <param name="minimumLevel">The lowest level kept.</param>
        public RingBufferLogSink(int capacity = DefaultCapacity, LogLevel minimumLevel = LogLevel.Trace)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
            }

            _buffer = new LogEntry[capacity];
            MinimumLevel = minimumLevel;
        }

        /// <inheritdoc />
        public LogLevel MinimumLevel { get; }

        /// <summary>Maximum number of entries kept.</summary>
        public int Capacity => _buffer.Length;

        /// <summary>Number of entries currently kept.</summary>
        public int Count
        {
            get
            {
                lock (_gate)
                {
                    return _count;
                }
            }
        }

        /// <inheritdoc />
        public void Write(in LogEntry entry)
        {
            lock (_gate)
            {
                _buffer[_next] = entry;
                _next = (_next + 1) % _buffer.Length;
                if (_count < _buffer.Length)
                {
                    _count++;
                }
            }
        }

        /// <inheritdoc />
        public void Flush()
        {
        }

        /// <summary>Copies the kept entries, oldest first, to the end of <paramref name="target"/>.</summary>
        /// <param name="target">The list to append to.</param>
        public void CopyTo(List<LogEntry> target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            lock (_gate)
            {
                var start = (_next - _count + _buffer.Length) % _buffer.Length;
                for (var i = 0; i < _count; i++)
                {
                    target.Add(_buffer[(start + i) % _buffer.Length]);
                }
            }
        }

        /// <summary>Returns the kept entries, oldest first.</summary>
        /// <returns>A new array.</returns>
        public LogEntry[] Snapshot()
        {
            var list = new List<LogEntry>(Count);
            CopyTo(list);
            return list.ToArray();
        }

        /// <summary>Removes every entry.</summary>
        public void Clear()
        {
            lock (_gate)
            {
                Array.Clear(_buffer, 0, _buffer.Length);
                _next = 0;
                _count = 0;
            }
        }
    }
}
