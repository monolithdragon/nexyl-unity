using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Draws the members of the group in a box, optionally with a title.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class BoxGroupAttribute : PropertyGroupAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="groupPath">Group path; the last segment is the box title.</param>
        /// <param name="showLabel">Whether the title is shown.</param>
        public BoxGroupAttribute(string groupPath, bool showLabel = true)
            : base(groupPath)
        {
            ShowLabel = showLabel;
        }

        /// <summary>Whether the title is shown.</summary>
        public bool ShowLabel { get; }
    }
}
