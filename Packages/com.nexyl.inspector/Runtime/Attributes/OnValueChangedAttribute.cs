using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Calls a parameterless method on every inspected object (a static method once) after the user changed the
    /// field in the Nexyl inspector. The call is merged into the Undo step of the change, so one Undo reverts both.
    /// It is not called for Undo and Redo themselves (that would break the Redo chain); keep data that must follow
    /// Undo in serialized fields, or derive it in OnValidate.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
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
