using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Calls a parameterless method on every inspected object after the field was changed in the Nexyl inspector
    /// (also after Undo and Redo of that change). The call is recorded for Undo.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
    public sealed class OnValueChangedAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="method">Name of a parameterless instance or static method of the inspected type.</param>
        public OnValueChangedAttribute(string method)
        {
            Method = method;
        }

        /// <summary>Name of the method to call.</summary>
        public string Method { get; }
    }
}
