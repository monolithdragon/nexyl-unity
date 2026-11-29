using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Draws the members of the group side by side in one row.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class HorizontalGroupAttribute : PropertyGroupAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="groupPath">Group path; the row has no visible label.</param>
        /// <param name="width">Width of this member: 0 shares the row equally, 0..1 is a fraction, above 1 is pixels.</param>
        public HorizontalGroupAttribute(string groupPath, float width = 0f)
            : base(groupPath)
        {
            Width = width;
        }

        /// <summary>Width of this member: 0 shares the row equally, 0..1 is a fraction, above 1 is pixels.</summary>
        public float Width { get; }
    }
}
