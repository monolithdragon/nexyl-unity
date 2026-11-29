using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Makes the field read-only when the condition is true on every inspected object.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class DisableIfAttribute : ConditionAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="condition">Name of the bool member that is evaluated on every inspected object.</param>
        public DisableIfAttribute(string condition)
            : base(condition)
        {
        }
    }
}
