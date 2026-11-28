using Nexyl.Core.Lifecycle;
using UnityEngine;

namespace Nexyl.Core.Logging
{
    /// <summary>
    /// Installs the Console sink and registers the logging lifecycle callbacks. Runs at editor load and on
    /// every play mode entry or player start. Every step is idempotent.
    /// </summary>
    internal static class UnityLoggingBootstrap
    {
        internal const string LifecycleOwner = "Nexyl.Core.Logging";

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Install()
        {
            NexylLog.AddSink(UnityConsoleLogSink.Id, new UnityConsoleLogSink());
            NexylLifecycle.RegisterReset(LifecycleOwner, NexylLog.ResetConfiguration);
            NexylLifecycle.RegisterCodeUnloading(LifecycleOwner, NexylLog.Flush);
        }
    }
}
