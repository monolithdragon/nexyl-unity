using System;
using System.IO;
using System.Linq;
using Nexyl.Core.Logging;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Logging
{
    internal sealed class LogFileTests
    {
        private static readonly DateTime Day = new DateTime(2026, 11, 28, 12, 0, 0, 123, DateTimeKind.Utc);

        private string _dir = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "nexyl-logtests-" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir))
            {
                Directory.Delete(_dir, true);
            }
        }

        [Test]
        public void Format_SimpleEntry_UsesPipeSeparatedLayout()
        {
            var entry = new LogEntry(Day, LogLevel.Warning, "Nexyl.Core", "Something.", runId: "run-1");
            Assert.That(LogLineFormatter.Format(entry),
                Is.EqualTo("2026-11-28T12:00:00.123Z | Warning | Nexyl.Core | run-1 | Something.\n"));
        }

        [Test]
        public void Format_MultilineAndException_IndentsContinuationLines()
        {
            var entry = new LogEntry(Day, LogLevel.Error, "Nexyl.Core", "line1\r\nline2", "Ex: boom\n  at A()\n",
                context: "Assets/a.prefab");
            Assert.That(LogLineFormatter.Format(entry), Is.EqualTo(
                "2026-11-28T12:00:00.123Z | Error | Nexyl.Core | - | line1\n" +
                "    line2\n" +
                "    context: Assets/a.prefab\n" +
                "    Ex: boom\n" +
                "      at A()\n"));
        }

        [Test]
        public void Flush_WritesUtf8WithoutBomAndLf()
        {
            var sink = new RotatingFileLogSink(_dir);
            sink.Write(new LogEntry(Day, LogLevel.Info, "Nexyl.Core", "árvíz"));
            Assert.That(sink.HasPending, Is.True);
            sink.Flush();
            Assert.That(sink.HasPending, Is.False);

            var path = Path.Combine(_dir, "nexyl-20261128.log");
            var bytes = File.ReadAllBytes(path);
            Assert.That(bytes.Take(3), Is.Not.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }), "No BOM.");
            var text = File.ReadAllText(path);
            Assert.That(text, Does.EndWith("| árvíz\n"));
            Assert.That(text, Does.Not.Contain("\r"));
        }

        [Test]
        public void Write_BelowMinimumLevel_IsNotWrittenThroughNexylLog()
        {
            var sink = new RotatingFileLogSink(_dir, LogLevel.Info);
            NexylLog.AddSink("test.file", sink);
            try
            {
                NexylLog.Debug("Nexyl.Tests", "hidden");
                NexylLog.Info("Nexyl.Tests", "shown");
                sink.Flush();
            }
            finally
            {
                NexylLog.RemoveSink("test.file");
            }

            var text = File.ReadAllText(Directory.GetFiles(_dir).Single());
            Assert.That(text, Does.Contain("shown").And.Not.Contain("hidden"));
        }

        [Test]
        public void Flush_OverSizeLimit_RollsAndKeepsAtMostMaxFiles()
        {
            var sink = new RotatingFileLogSink(_dir, maxFileBytes: 200, maxFiles: 3);
            for (var i = 0; i < 40; i++)
            {
                sink.Write(new LogEntry(Day, LogLevel.Info, "Nexyl.Core", "entry " + i.ToString("D2")));
                sink.Flush();
            }

            var files = Directory.GetFiles(_dir).Select(Path.GetFileName).OrderBy(n => n).ToArray();
            Assert.That(files, Is.EqualTo(new[] { "nexyl-20261128.1.log", "nexyl-20261128.2.log", "nexyl-20261128.log" }));
            foreach (var file in Directory.GetFiles(_dir))
            {
                Assert.That(new FileInfo(file).Length, Is.LessThanOrEqualTo(200), file);
            }

            Assert.That(File.ReadAllText(Path.Combine(_dir, "nexyl-20261128.log")), Does.Contain("entry 39"));
        }

        [Test]
        public void Flush_EntriesOnDifferentDays_GoToDailyFiles()
        {
            var sink = new RotatingFileLogSink(_dir);
            sink.Write(new LogEntry(Day, LogLevel.Info, "c", "day1"));
            sink.Write(new LogEntry(Day.AddDays(1), LogLevel.Info, "c", "day2"));
            sink.Flush();
            Assert.That(File.ReadAllText(Path.Combine(_dir, "nexyl-20261128.log")), Does.Contain("day1"));
            Assert.That(File.ReadAllText(Path.Combine(_dir, "nexyl-20261129.log")), Does.Contain("day2"));
        }

        [Test]
        public void Prune_ManyDailyFiles_KeepsNewest()
        {
            Directory.CreateDirectory(_dir);
            for (var d = 1; d <= 8; d++)
            {
                var path = Path.Combine(_dir, $"nexyl-202611{d:D2}.log");
                File.WriteAllText(path, "x");
                File.SetLastWriteTimeUtc(path, new DateTime(2026, 11, d, 0, 0, 0, DateTimeKind.Utc));
            }

            LogFileRotation.Prune(_dir, "nexyl", 5);

            var names = Directory.GetFiles(_dir).Select(Path.GetFileName).OrderBy(n => n).ToArray();
            Assert.That(names, Is.EqualTo(new[]
            {
                "nexyl-20261104.log", "nexyl-20261105.log", "nexyl-20261106.log", "nexyl-20261107.log", "nexyl-20261108.log",
            }));
        }
    }
}
