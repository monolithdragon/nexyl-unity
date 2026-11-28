using Unity.Profiling;
using UnityEngine;

namespace Nexyl.Core.Lifecycle
{
    /// <summary>
    /// Connects <see cref="NexylLifecycle"/> to the Unity version specific hooks (ARCHITECTURE.md 8.7, 8.8).
    /// This is the only place where the lifecycle depends on the Unity version.
    /// </summary>
    /// <remarks>
    /// <para>Resets: <c>RuntimeInitializeLoadType.SubsystemRegistration</c> runs on every play mode entry, also
    /// without domain reload, and once at player start (all supported versions).</para>
    /// <para>Code unloading: the Lifecycle Management API (<c>[OnCodeUnloading]</c>). The minimum Unity version is
    /// 6000.6 (D-045), so there is no fallback path.</para>
    /// <para>The class is <c>partial</c> because Unity 6.5+ generates the registration of lifecycle methods into
    /// the declaring type (compiler error UAC0031 otherwise, KNOWN_ISSUES K-06).</para>
    /// </remarks>
    // Immutable profiler markers only; the lifecycle state lives in NexylLifecycle (D-052).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static partial class LifecycleHooks
    {
        private static readonly ProfilerMarker ResetMarker = new ProfilerMarker("Nexyl.Core.Lifecycle.Reset");
        private static readonly ProfilerMarker CodeUnloadingMarker = new ProfilerMarker("Nexyl.Core.Lifecycle.CodeUnloading");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnSubsystemRegistration()
        {
            using (ResetMarker.Auto())
            {
                NexylLifecycle.ResetAll();
            }
        }

        [Unity.Scripting.LifecycleManagement.OnCodeUnloading]
        private static void OnCodeUnloading()
        {
            using (CodeUnloadingMarker.Auto())
            {
                NexylLifecycle.NotifyCodeUnloading();
            }
        }
    }
}
