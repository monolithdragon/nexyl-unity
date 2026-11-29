using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Shows an error box under an object reference field while it is empty (null or missing) on any inspected object.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class RequiredAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="message">Message of the error box; when null, "&lt;Field&gt; is required." is shown.</param>
        public RequiredAttribute(string? message = null)
        {
            Message = message;
        }

        /// <summary>Message of the error box, or null for the default message.</summary>
        public string? Message { get; }
    }
}
