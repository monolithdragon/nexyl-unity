using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>On an object reference field: only scene objects are valid; an asset shows an error.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class SceneObjectsOnlyAttribute : NexylPropertyAttribute
    {
    }
}