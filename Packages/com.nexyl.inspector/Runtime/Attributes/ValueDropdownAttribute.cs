using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Draws the field as a dropdown of values. <see cref="ValuesMember"/> names a field, property or parameterless
    /// method of the same object that returns an array or list of the field's type (for example <c>int[]</c> or
    /// <c>List&lt;string&gt;</c>). The list is read when the inspector is built.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class ValueDropdownAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="valuesMember">Name of the member that returns the values.</param>
        public ValueDropdownAttribute(string valuesMember)
        {
            ValuesMember = valuesMember;
        }

        /// <summary>Name of the member that returns the values.</summary>
        public string ValuesMember { get; }
    }
}