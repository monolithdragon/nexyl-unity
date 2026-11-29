using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Draws the members of the group in a foldout. The foldout state is stored per user.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class FoldoutGroupAttribute : PropertyGroupAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="groupPath">Group path; the last segment is the foldout label.</param>
        /// <param name="expanded">Whether the foldout is open before the user changes it.</param>
        public FoldoutGroupAttribute(string groupPath, bool expanded = false)
            : base(groupPath)
        {
            Expanded = expanded;
        }

        /// <summary>Whether the foldout is open before the user changes it.</summary>
        public bool Expanded { get; }
    }
}
