using System;
using System.Text.RegularExpressions;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Nexyl.Core.Tests
{
    /// <summary>L4: logging and lifecycle in play mode.</summary>
    internal sealed class UnityConsoleLogSinkTests
    {
        [Test]
        public void Warning_ReachesConsoleAsWarning()
        {
            LogAssert.Expect(LogType.Warning, "[Nexyl.Core.Tests] be careful");
            NexylLog.Warning("Nexyl.Core.Tests", "be careful");
        }

        [Test]
        public void ErrorWithException_ReachesConsoleAsError()
        {
            LogAssert.Expect(LogType.Error, new Regex(@"^\[Nexyl\.Core\.Tests\] failed\n.*InvalidOperationException: boom"));
            NexylLog.Error("Nexyl.Core.Tests", new InvalidOperationException("boom"), "failed");
        }

        [Test]
        public void InfoAndDebug_StayOutOfConsole()
        {
            NexylLog.Info("Nexyl.Core.Tests", "quiet");
            NexylLog.Debug("Nexyl.Core.Tests", "quiet");
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void PlayMode_LifecycleResetRan_AndLoggingIsRegistered()
        {
            Assert.That(NexylLifecycle.ResetCount, Is.GreaterThanOrEqualTo(1));
            Assert.That(NexylLifecycle.IsResetRegistered(UnityLoggingBootstrap.LifecycleOwner), Is.True);
            Assert.That(NexylLog.TryGetSink(UnityConsoleLogSink.Id, out _), Is.True);
        }
    }
}
