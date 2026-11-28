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
    /// <para>Code unloading: Unity 6.5+ uses the Lifecycle Management API (<c>[OnCodeUnloading]</c>).
    /// Unity 6.3-6.4 uses <c>AssemblyReloadEvents.beforeAssemblyReload</c>, which only exists in the editor;
    /// the <c>UNITY_EDITOR</c> block is the documented exception for this compatibility shim.</para>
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

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.OnCodeUnloading]
        private static void OnCodeUnloading()
        {
            using (CodeUnloadingMarker.Auto())
            {
                NexylLifecycle.NotifyCodeUnloading();
            }
        }
#elif UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void RegisterLegacyReloadHook()
        {
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
        }

        private static void OnBeforeAssemblyReload()
        {
            using (CodeUnloadingMarker.Auto())
            {
                NexylLifecycle.NotifyCodeUnloading();
            }
        }
#endif
    }
}
