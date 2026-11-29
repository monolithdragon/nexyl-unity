using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Shows a button that calls the parameterless method on every inspected object (a static method once).
    /// The call is recorded for Undo, and prefab instance changes are recorded as overrides.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class ButtonAttribute : Attribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="label">Button text; when null, the method name in title case.</param>
        public ButtonAttribute(string? label = null)
        {
            Label = label;
        }

        /// <summary>Button text, or null for the method name in title case.</summary>
        public string? Label { get; }
    }
}
