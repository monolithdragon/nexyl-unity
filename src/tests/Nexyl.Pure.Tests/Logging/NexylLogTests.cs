using System;
using Nexyl.Core.Logging;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Logging
{
    internal sealed class NexylLogTests
    {
        private const string A = "test.a";
        private const string B = "test.b";

        [SetUp]
        public void SetUp() => Clean();

        [TearDown]
        public void TearDown() => Clean();

        [Test]
        public void Info_DefaultLevel_ReachesSink()
        {
            var sink = Add(A);
            NexylLog.Info("Nexyl.Tests", "hello");
            Assert.That(sink.Entries, Has.Count.EqualTo(1));
            Assert.That(sink.Entries[0].Level, Is.EqualTo(LogLevel.Info));
            Assert.That(sink.Entries[0].Category, Is.EqualTo("Nexyl.Tests"));
            Assert.That(sink.Entries[0].Message, Is.EqualTo("hello"));
            Assert.That(sink.Entries[0].TimestampUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
        }

        [Test]
        public void Debug_BelowDefaultLevel_IsFiltered()
        {
            var sink = Add(A);
            NexylLog.Debug("Nexyl.Tests", "hidden");
            NexylLog.Trace("Nexyl.Tests", "hidden");
            Assert.That(sink.Entries, Is.Empty);
        }

        [Test]
        public void SinkMinimumLevel_FiltersPerSink()
        {
            var console = Add(A, LogLevel.Warning);
            var file = Add(B, LogLevel.Info);
            NexylLog.Info("Nexyl.Tests", "info");
            NexylLog.Warning("Nexyl.Tests", "warn");
            Assert.That(console.Entries, Has.Count.EqualTo(1), "Below Warning stays out of the Console sink.");
            Assert.That(console.Entries[0].Message, Is.EqualTo("warn"));
            Assert.That(file.Entries, Has.Count.EqualTo(2));
        }

        [Test]
        public void CategoryLevel_AppliesToSubCategories_LongestMatchWins()
        {
            var sink = Add(A);
            NexylLog.SetCategoryLevel("Nexyl.Core", LogLevel.Trace);
            NexylLog.SetCategoryLevel("Nexyl.Core.Noisy", LogLevel.Error);

            NexylLog.Debug("Nexyl.Core.Lifecycle", "sub-category inherits Trace");
            NexylLog.Warning("Nexyl.Core.Noisy.Deep", "filtered by the more specific level");
            NexylLog.Debug("Nexyl.CoreX", "not a sub-category");

            Assert.That(sink.Entries, Has.Count.EqualTo(1));
            Assert.That(sink.Entries[0].Category, Is.EqualTo("Nexyl.Core.Lifecycle"));
        }

        [Test]
        public void ResetConfiguration_RestoresLevels_KeepsSinks()
        {
            var sink = Add(A);
            NexylLog.MinimumLevel = LogLevel.Error;
            NexylLog.SetCategoryLevel("Nexyl.Tests", LogLevel.Trace);

            NexylLog.ResetConfiguration();

            Assert.That(NexylLog.MinimumLevel, Is.EqualTo(NexylLog.DefaultMinimumLevel));
            Assert.That(NexylLog.ClearCategoryLevel("Nexyl.Tests"), Is.False);
            Assert.That(NexylLog.TryGetSink(A, out _), Is.True);
            NexylLog.Info("Nexyl.Tests", "after reset");
            Assert.That(sink.Entries, Has.Count.EqualTo(1));
        }

        [Test]
        public void AddSink_SameId_ReplacesSink()
        {
            var first = Add(A);
            var second = Add(A);
            NexylLog.Info("Nexyl.Tests", "x");
            Assert.That(first.Entries, Is.Empty);
            Assert.That(second.Entries, Has.Count.EqualTo(1));
            Assert.That(NexylLog.RemoveSink(A), Is.True);
            Assert.That(NexylLog.RemoveSink(A), Is.False);
        }

        [Test]
        public void IsEnabled_NoSinkAcceptsLevel_ReturnsFalse()
        {
            Add(A, LogLevel.Warning);
            Assert.That(NexylLog.IsEnabled(LogLevel.Info, "Nexyl.Tests"), Is.False);
            Assert.That(NexylLog.IsEnabled(LogLevel.Warning, "Nexyl.Tests"), Is.True);
        }

        [Test]
        public void FormattedOverloads_FormatWithInvariantCulture()
        {
            var sink = Add(A);
            NexylLog.Info("Nexyl.Tests", "{0} and {1}", 1.5, "x");
            Assert.That(sink.Entries[0].Message, Is.EqualTo("1.5 and x"));
        }

        [Test]
        public void Error_WithException_StoresExceptionText()
        {
            var sink = Add(A);
            NexylLog.Error("Nexyl.Tests", new InvalidOperationException("boom"), "failed");
            Assert.That(sink.Entries[0].Exception, Does.Contain("InvalidOperationException").And.Contain("boom"));
        }

        [Test]
        public void ThrowingSink_IsReportedToOtherSinks_AndDoesNotStopThem()
        {
            Add(A, throwOnWrite: true);
            var healthy = Add(B);
            NexylLog.Warning("Nexyl.Tests", "message");

            Assert.That(healthy.Entries, Has.Count.EqualTo(2));
            Assert.That(healthy.Entries[0].Category, Is.EqualTo(NexylLog.Category));
            Assert.That(healthy.Entries[0].Message, Does.StartWith("NXL0201").And.Contain("'" + A + "'"));
            Assert.That(healthy.Entries[1].Message, Is.EqualTo("message"));
        }

        [Test]
        public void Flush_CallsEverySink()
        {
            var a = Add(A);
            var b = Add(B);
            NexylLog.Flush();
            Assert.That(a.Flushes, Is.EqualTo(1));
            Assert.That(b.Flushes, Is.EqualTo(1));
        }

        [Test]
        public void DisabledLevel_FormattedCall_DoesNotAllocate()
        {
            Add(A, LogLevel.Warning);
            var i = 0;
            Allocations.AssertNonePerCall(() =>
            {
                NexylLog.Info("Nexyl.Tests", "value {0}", i);
                NexylLog.Debug("Nexyl.Tests", "value {0}", i);
                i++;
            });
        }

        private static CapturingSink Add(string id, LogLevel minimumLevel = LogLevel.Trace, bool throwOnWrite = false)
        {
            var sink = new CapturingSink(minimumLevel, throwOnWrite);
            NexylLog.AddSink(id, sink);
            return sink;
        }

        private static void Clean()
        {
            NexylLog.RemoveSink(A);
            NexylLog.RemoveSink(B);
            NexylLog.ResetConfiguration();
        }
    }
}
