using System;
using System.Collections.Generic;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using Nexyl.Pure.Tests.Logging;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Lifecycle
{
    internal sealed class NexylLifecycleTests
    {
        private const string Owner1 = "Tests.Owner1";
        private const string Owner2 = "Tests.Owner2";
        private const string Owner3 = "Tests.Owner3";

        private static int _state;

        [SetUp]
        public void SetUp() => Clean();

        [TearDown]
        public void TearDown() => Clean();

        [Test]
        public void ResetAll_RegisteredReset_RestoresState()
        {
            NexylLifecycle.RegisterReset(Owner1, () => _state = 0);
            _state = 42;
            var countBefore = NexylLifecycle.ResetCount;

            var failures = NexylLifecycle.ResetAll();

            Assert.That(failures, Is.Empty);
            Assert.That(_state, Is.EqualTo(0));
            Assert.That(NexylLifecycle.ResetCount, Is.EqualTo(countBefore + 1));
            Assert.That(NexylLifecycle.LastResetMilliseconds, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void RegisterReset_SameOwnerTwice_ReplacesAndKeepsOrder()
        {
            var calls = new List<string>();
            NexylLifecycle.RegisterReset(Owner1, () => calls.Add("1a"));
            NexylLifecycle.RegisterReset(Owner2, () => calls.Add("2"));
            NexylLifecycle.RegisterReset(Owner1, () => calls.Add("1b"));

            NexylLifecycle.ResetAll();

            Assert.That(calls, Is.EqualTo(new[] { "1b", "2" }));
        }

        [Test]
        public void ResetAll_ThrowingReset_IsIsolatedReportedAndLogged()
        {
            var sink = new CapturingSink(LogLevel.Error);
            NexylLog.AddSink("test.lifecycle", sink);
            try
            {
                var ran = false;
                NexylLifecycle.RegisterReset(Owner1, () => throw new InvalidOperationException("boom"));
                NexylLifecycle.RegisterReset(Owner2, () => ran = true);

                var failures = NexylLifecycle.ResetAll();

                Assert.That(ran, Is.True, "A failing reset must not stop the others.");
                Assert.That(failures, Has.Count.EqualTo(1));
                Assert.That(failures[0].Code, Is.EqualTo("NXL0101"));
                Assert.That(failures[0].Message, Does.Contain(Owner1).And.Contain("boom"));
                Assert.That(sink.Entries, Has.Count.EqualTo(1));
                Assert.That(sink.Entries[0].Category, Is.EqualTo(NexylLifecycle.LogCategory));
                Assert.That(sink.Entries[0].Exception, Does.Contain("boom"));
            }
            finally
            {
                NexylLog.RemoveSink("test.lifecycle");
            }
        }

        [Test]
        public void NotifyCodeUnloading_RunsInReverseRegistrationOrder()
        {
            var calls = new List<string>();
            NexylLifecycle.RegisterCodeUnloading(Owner1, () => calls.Add("1"));
            NexylLifecycle.RegisterCodeUnloading(Owner2, () => calls.Add("2"));
            NexylLifecycle.RegisterCodeUnloading(Owner3, () => calls.Add("3"));

            NexylLifecycle.NotifyCodeUnloading();

            Assert.That(calls, Is.EqualTo(new[] { "3", "2", "1" }));
        }

        [Test]
        public void ResetCallback_CanRegisterDuringReset()
        {
            NexylLifecycle.RegisterReset(Owner1, () => NexylLifecycle.RegisterReset(Owner2, () => { }));
            Assert.That(NexylLifecycle.ResetAll(), Is.Empty);
            Assert.That(NexylLifecycle.IsResetRegistered(Owner2), Is.True);
        }

        [Test]
        public void Unregister_RemovesCallback()
        {
            NexylLifecycle.RegisterReset(Owner1, () => _state = 0);
            Assert.That(NexylLifecycle.UnregisterReset(Owner1), Is.True);
            Assert.That(NexylLifecycle.UnregisterReset(Owner1), Is.False);
            _state = 7;
            NexylLifecycle.ResetAll();
            Assert.That(_state, Is.EqualTo(7));
        }

        [Test]
        public void Register_InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentException>(() => NexylLifecycle.RegisterReset("", () => { }));
            Assert.Throws<ArgumentNullException>(() => NexylLifecycle.RegisterReset(Owner1, null!));
        }

        private static void Clean()
        {
            foreach (var owner in new[] { Owner1, Owner2, Owner3 })
            {
                NexylLifecycle.UnregisterReset(owner);
                NexylLifecycle.UnregisterCodeUnloading(owner);
            }

            _state = 0;
        }
    }
}
