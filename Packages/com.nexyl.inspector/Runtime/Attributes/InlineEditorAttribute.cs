using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// On an object reference field: draws the referenced object's inspector in a foldout below the field (up to three
    /// levels deep; a reference back to an object that is already being drawn is not drawn again).
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class InlineEditorAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="expanded">Whether the foldout is open by default.</param>
        public InlineEditorAttribute(bool expanded = false)
        {
            Expanded = expanded;
        }

        /// <summary>Whether the foldout is open by default.</summary>
        public bool Expanded { get; }
    }
}