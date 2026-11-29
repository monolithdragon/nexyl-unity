using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Shows an error message while the condition is false on any selected object. The condition is the name of a bool
    /// field, property or parameterless method, or an expression starting with '@' (for example <c>"@_speed &gt; 0"</c>).
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public sealed class ValidateInputAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="condition">A bool member name or an expression that is true when the value is valid.</param>
        /// <param name="message">The error shown while the value is invalid.</param>
        public ValidateInputAttribute(string condition, string message)
        {
            Condition = condition;
            Message = message;
        }

        /// <summary>A bool member name or an expression that is true when the value is valid.</summary>
        public string Condition { get; }

        /// <summary>The error shown while the value is invalid.</summary>
        public string Message { get; }
    }
}