using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Shows a property or a field that Unity does not serialize in the Nexyl inspector. Edits go through Undo, also for
    /// state that Unity does not serialize; prefab instances record the serialized fields a setter writes. A member
    /// without a setter, a static member, and a member of a type other than int, long, float, double, bool, string,
    /// an enum or a Unity object reference is shown read-only.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ShowInInspectorAttribute : Attribute
    {
    }
}
