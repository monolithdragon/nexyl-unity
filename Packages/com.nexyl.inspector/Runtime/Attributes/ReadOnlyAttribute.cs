using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Shows the field but does not allow editing it in the inspector.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ReadOnlyAttribute : NexylPropertyAttribute
    {
    }
}
