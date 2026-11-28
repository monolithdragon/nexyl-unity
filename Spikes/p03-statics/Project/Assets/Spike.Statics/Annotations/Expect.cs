// P03-T03 spike (throwaway). Ground truth for the statics scan: every corpus static member carries [Expect].
using System;
using System.Runtime.CompilerServices;

namespace Spike.Statics
{
    public enum Risk
    {
        /// <summary>Immutable or harmless; nothing to do.</summary>
        None = 0,
        /// <summary>Editor-only state; survives play mode by design.</summary>
        Info = 1,
        /// <summary>Reset already registered (manual SubsystemRegistration reset or [AutoStaticsCleanup]).</summary>
        Handled = 2,
        /// <summary>Probably leaks, needs a human decision (readonly reference, [ThreadStatic]).</summary>
        Medium = 3,
        /// <summary>Leaks across play mode sessions without domain reload.</summary>
        High = 4,
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Event, AllowMultiple = false)]
    public sealed class ExpectAttribute : Attribute
    {
        public ExpectAttribute(Risk risk, bool leaksWhenMutated = false, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Risk = risk;
            LeaksWhenMutated = leaksWhenMutated;
            File = file;
            Line = line;
        }

        public Risk Risk { get; }
        public bool LeaksWhenMutated { get; }
        public string File { get; }
        public int Line { get; }
    }
}
