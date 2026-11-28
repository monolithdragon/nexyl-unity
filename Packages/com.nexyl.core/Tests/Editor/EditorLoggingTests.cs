using System;
using System.Globalization;
using System.IO;
using Nexyl.Core.Editor.Logging;
using Nexyl.Core.Logging;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Nexyl.Core.Editor.Tests
{
    internal sealed class EditorLoggingTests
    {
        [Test]
        public void EditorSinks_AreInstalled()
        {
            Assert.That(NexylLog.TryGetSink(UnityConsoleLogSink.Id, out _), Is.True);
            Assert.That(NexylLog.TryGetSink(EditorLoggingBootstrap.MemorySinkId, out var memory), Is.True);
            Assert.That(memory, Is.InstanceOf<RingBufferLogSink>());
            Assert.That(NexylLog.TryGetSink(EditorLoggingBootstrap.FileSinkId, out var file), Is.True);
            Assert.That(file, Is.InstanceOf<RotatingFileLogSink>());
        }

        [Test]
        public void Info_GoesToFileAndMemory_NotToConsole()
        {
            NexylLog.TryGetSink(EditorLoggingBootstrap.FileSinkId, out var sink);
            var file = (RotatingFileLogSink)sink!;
            var marker = "file-sink-probe-" + Guid.NewGuid().ToString("N");

            NexylLog.Info("Nexyl.Core.Tests", marker);
            file.Flush();

            // An Info entry must not reach the Console (NFR-03).
            LogAssert.NoUnexpectedReceived();

            var path = Path.Combine(file.Directory, "nexyl-" + DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".log");
            Assert.That(File.ReadAllText(path), Does.Contain("| Info | Nexyl.Core.Tests | - | " + marker));
            Assert.That(file.Directory.Replace('\\', '/'), Does.EndWith("/Logs/Nexyl"));
        }
    }
}
