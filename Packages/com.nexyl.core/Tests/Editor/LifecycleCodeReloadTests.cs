using System.Collections;
using Nexyl.Core.Lifecycle;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TestTools;

namespace Nexyl.Core.Editor.Tests
{
    /// <summary>
    /// Code-unloading callbacks run before a code reload (6.5+: OnCodeUnloading; 6.3-6.4: AssemblyReloadEvents).
    /// The callback writes to SessionState, which survives the reload.
    /// </summary>
    internal sealed class LifecycleCodeReloadTests
    {
        private const string Owner = "Nexyl.Core.Editor.Tests.LifecycleCodeReloadTests";
        private const string Key = "Nexyl.Core.Editor.Tests.CodeUnloadingRan";

        [UnityTest]
        public IEnumerator ScriptReload_RunsCodeUnloadingCallbacks()
        {
            SessionState.EraseBool(Key);
            NexylLifecycle.RegisterCodeUnloading(Owner, MarkUnloaded);

            EditorUtility.RequestScriptReload();
            yield return new WaitForDomainReload();

            Assert.That(SessionState.GetBool(Key, false), Is.True);
            SessionState.EraseBool(Key);
        }

        private static void MarkUnloaded() => SessionState.SetBool(Key, true);
    }
}
