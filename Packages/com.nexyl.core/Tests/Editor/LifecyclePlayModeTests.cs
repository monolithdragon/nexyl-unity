using System.Collections;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TestTools;

namespace Nexyl.Core.Editor.Tests
{
    /// <summary>
    /// FR-CORE-03 mandatory pattern (ARCHITECTURE.md 8.7): after two consecutive play mode entries without
    /// domain reload, no state is left over.
    /// </summary>
    // The test resets its own static state through NexylLifecycle (D-052).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class LifecyclePlayModeTests
    {
        private const string Owner = "Nexyl.Core.Editor.Tests.LifecyclePlayModeTests";

        // Deliberately static: without domain reload it survives play mode changes unless the reset runs.
        private static int _value;
        private static int _resetCalls;

        [UnityTest]
        public IEnumerator TwoPlayModeEntries_RegisteredStaticState_IsResetEachTime()
        {
            Assume.That(EditorSettings.enterPlayModeOptionsEnabled
                && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0,
                Is.True, "The sandbox must run without domain reload (D-011).");

            NexylLifecycle.RegisterReset(Owner, ResetState);
            try
            {
                _value = 99;
                yield return new EnterPlayMode();
                Assert.That(UnityEngine.Application.isPlaying, Is.True);
                Assert.That(_value, Is.EqualTo(0), "First entry: the reset ran.");
                var callsAfterFirstEntry = _resetCalls;
                _value = 42;
                yield return new ExitPlayMode();

                // Without domain reload the value survives the exit, so the test is meaningful.
                Assert.That(_value, Is.EqualTo(42));

                yield return new EnterPlayMode();
                Assert.That(UnityEngine.Application.isPlaying, Is.True);
                Assert.That(_value, Is.EqualTo(0), "Second entry: no leftover state.");
                Assert.That(_resetCalls, Is.EqualTo(callsAfterFirstEntry + 1));
                yield return new ExitPlayMode();
            }
            finally
            {
                NexylLifecycle.UnregisterReset(Owner);
            }
        }

        [UnityTest]
        public IEnumerator PlayModeEntry_LoggingConfiguration_IsReset()
        {
            NexylLog.MinimumLevel = LogLevel.Error;
            yield return new EnterPlayMode();
            Assert.That(NexylLog.MinimumLevel, Is.EqualTo(NexylLog.DefaultMinimumLevel));
            yield return new ExitPlayMode();
        }

        private static void ResetState()
        {
            _value = 0;
            _resetCalls++;
        }
    }
}
