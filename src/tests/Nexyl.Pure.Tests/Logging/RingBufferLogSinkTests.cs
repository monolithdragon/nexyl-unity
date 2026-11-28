using System;
using System.Collections.Generic;
using Nexyl.Core.Logging;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Logging
{
    internal sealed class RingBufferLogSinkTests
    {
        [Test]
        public void DefaultCapacity_Is2000()
        {
            Assert.That(new RingBufferLogSink().Capacity, Is.EqualTo(2000));
        }

        [Test]
        public void Write_BelowCapacity_KeepsAllInOrder()
        {
            var sink = new RingBufferLogSink(4);
            Write(sink, 3);
            Assert.That(Messages(sink), Is.EqualTo(new[] { "0", "1", "2" }));
        }

        [Test]
        public void Write_OverCapacity_KeepsNewestOldestFirst()
        {
            var sink = new RingBufferLogSink(3);
            Write(sink, 7);
            Assert.That(sink.Count, Is.EqualTo(3));
            Assert.That(Messages(sink), Is.EqualTo(new[] { "4", "5", "6" }));
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            var sink = new RingBufferLogSink(3);
            Write(sink, 5);
            sink.Clear();
            Assert.That(sink.Count, Is.EqualTo(0));
            Write(sink, 1);
            Assert.That(Messages(sink), Is.EqualTo(new[] { "0" }));
        }

        [Test]
        public void Constructor_NonPositiveCapacity_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RingBufferLogSink(0));
        }

        [Test]
        public void Write_DoesNotAllocate()
        {
            var sink = new RingBufferLogSink(16);
            var entry = new LogEntry(DateTime.UtcNow, LogLevel.Info, "c", "m");
            Allocations.AssertNonePerCall(() => sink.Write(entry));
        }

        private static void Write(RingBufferLogSink sink, int count)
        {
            for (var i = 0; i < count; i++)
            {
                sink.Write(new LogEntry(DateTime.UtcNow, LogLevel.Info, "c", i.ToString()));
            }
        }

        private static string[] Messages(RingBufferLogSink sink)
        {
            var list = new List<LogEntry>();
            sink.CopyTo(list);
            return list.ConvertAll(e => e.Message).ToArray();
        }
    }
}
