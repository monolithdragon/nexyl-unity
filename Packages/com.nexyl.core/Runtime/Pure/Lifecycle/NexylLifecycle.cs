using System;
using System.Collections.Generic;
using System.Diagnostics;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Logging;

namespace Nexyl.Core.Lifecycle
{
    /// <summary>
    /// Lifecycle service (FR-CORE-03, D-011). All mutable static state in Nexyl, and in code built on it, must
    /// register a reset here, so that the code is correct without domain reload.
    /// </summary>
    /// <remarks>
    /// <para>Resets run on every play mode entry and at player start
    /// (<c>RuntimeInitializeLoadType.SubsystemRegistration</c>).</para>
    /// <para>Code-unloading callbacks run before a code reload (Unity 6.5+: <c>OnCodeUnloading</c>; 6.3-6.4:
    /// <c>AssemblyReloadEvents.beforeAssemblyReload</c>), in reverse registration order. Use them to flush
    /// buffers and to drop caches that hold <c>Type</c>, <c>MemberInfo</c> or <c>UnityEngine.Object</c> references.</para>
    /// <para>Registering the same owner again replaces its callback, so register from a hook that runs on every load.</para>
    /// <para>This service is the only allowed holder of static callback lists; its registrations live for the code domain.</para>
    /// </remarks>
#if UNITY_6000_5_OR_NEWER
    // Static state is reset by NexylLifecycle, not by Unity (D-052, K-09).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class NexylLifecycle
    {
        /// <summary>Log category of the lifecycle service.</summary>
        public const string LogCategory = "Nexyl.Core.Lifecycle";

        private static readonly CallbackRegistry Resets =
            new CallbackRegistry("Reset", DiagnosticCodes.ResetCallbackFailed, "lifecycle#nxl0101");

        private static readonly CallbackRegistry CodeUnloading =
            new CallbackRegistry("Code-unloading", DiagnosticCodes.CodeUnloadingCallbackFailed, "lifecycle#nxl0102");

        private static readonly object StatsGate = new object();
        private static int _resetCount;
        private static double _lastResetMilliseconds;

        /// <summary>Number of reset passes since the code was loaded.</summary>
        public static int ResetCount
        {
            get
            {
                lock (StatsGate)
                {
                    return _resetCount;
                }
            }
        }

        /// <summary>Duration of the last reset pass in milliseconds (used by the performance baseline, NFR-04).</summary>
        public static double LastResetMilliseconds
        {
            get
            {
                lock (StatsGate)
                {
                    return _lastResetMilliseconds;
                }
            }
        }

        /// <summary>Number of registered resets.</summary>
        public static int RegisteredResetCount => Resets.Count;

        /// <summary>Registers or replaces the reset of an owner.</summary>
        /// <param name="owner">Stable unique owner name, for example <c>Nexyl.Core.Logging</c>.</param>
        /// <param name="reset">Restores the owner's static state to its initial value. Must not throw.</param>
        public static void RegisterReset(string owner, Action reset) => Resets.Register(owner, reset);

        /// <summary>Removes the reset of an owner.</summary>
        /// <param name="owner">The owner name.</param>
        /// <returns>True if the owner was registered.</returns>
        public static bool UnregisterReset(string owner) => Resets.Unregister(owner);

        /// <summary>Returns true if the owner has a registered reset.</summary>
        /// <param name="owner">The owner name.</param>
        /// <returns>True if registered.</returns>
        public static bool IsResetRegistered(string owner) => Resets.Contains(owner);

        /// <summary>Registers or replaces the code-unloading callback of an owner.</summary>
        /// <param name="owner">Stable unique owner name.</param>
        /// <param name="callback">Flushes buffers and clears caches before code unloads. Must not throw.</param>
        public static void RegisterCodeUnloading(string owner, Action callback) => CodeUnloading.Register(owner, callback);

        /// <summary>Removes the code-unloading callback of an owner.</summary>
        /// <param name="owner">The owner name.</param>
        /// <returns>True if the owner was registered.</returns>
        public static bool UnregisterCodeUnloading(string owner) => CodeUnloading.Unregister(owner);

        /// <summary>Runs every reset. Called by the Unity lifecycle hooks; failures are logged as errors.</summary>
        /// <returns>The diagnostics of failed resets; empty on success.</returns>
        internal static IReadOnlyList<Diagnostic> ResetAll()
        {
            var watch = Stopwatch.StartNew();
            var failures = Run(Resets, reverse: false);
            watch.Stop();
            lock (StatsGate)
            {
                _resetCount++;
                _lastResetMilliseconds = watch.Elapsed.TotalMilliseconds;
            }

            return failures;
        }

        /// <summary>Runs every code-unloading callback in reverse order. Called by the Unity lifecycle hooks.</summary>
        /// <returns>The diagnostics of failed callbacks; empty on success.</returns>
        internal static IReadOnlyList<Diagnostic> NotifyCodeUnloading() => Run(CodeUnloading, reverse: true);

        private static IReadOnlyList<Diagnostic> Run(CallbackRegistry registry, bool reverse)
        {
            var failures = new List<Diagnostic>();
            var exceptions = new List<Exception>();
            registry.InvokeAll(reverse, failures, exceptions);
            for (var i = 0; i < failures.Count; i++)
            {
                NexylLog.Error(LogCategory, exceptions[i], failures[i].ToString());
            }

            return failures;
        }
    }
}
