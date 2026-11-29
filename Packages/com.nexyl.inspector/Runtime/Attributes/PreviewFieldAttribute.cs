using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>On an object reference field: a preview image of the referenced asset below the field.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class PreviewFieldAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="height">Height of the preview in pixels.</param>
        public PreviewFieldAttribute(float height = 64f)
        {
            Height = height;
        }

        /// <summary>Height of the preview in pixels.</summary>
        public float Height { get; }
    }
}