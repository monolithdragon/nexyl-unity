using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// On a <c>[SerializeReference]</c> field: a dropdown of the concrete serializable types assignable to the field
    /// (and "None"). Choosing a type assigns a new instance, as one Undo step; the instance's fields are drawn below.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class TypePickerAttribute : NexylPropertyAttribute
    {
    }
}