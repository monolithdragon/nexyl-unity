using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>On an object reference field: only assets can be picked; a scene object shows an error.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class AssetsOnlyAttribute : NexylPropertyAttribute
    {
    }
}