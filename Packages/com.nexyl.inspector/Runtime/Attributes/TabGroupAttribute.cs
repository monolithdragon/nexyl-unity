using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Puts the member on the tab <see cref="Tab"/> of the tab group <see cref="PropertyGroupAttribute.GroupPath"/>.
    /// The selected tab is stored per user.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class TabGroupAttribute : PropertyGroupAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="groupPath">Path of the tab group; nest with '/'.</param>
        /// <param name="tab">Title of the tab.</param>
        public TabGroupAttribute(string groupPath, string tab)
            : base(groupPath)
        {
            Tab = tab;
        }

        /// <summary>Title of the tab.</summary>
        public string Tab { get; }
    }
}