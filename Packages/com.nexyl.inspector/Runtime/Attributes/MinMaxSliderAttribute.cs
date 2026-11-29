using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>On a <c>Vector2</c> or <c>Vector2Int</c> field: a range slider between <see cref="Min"/> and <see cref="Max"/> (x is the low end, y the high end).</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class MinMaxSliderAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="min">The lowest selectable value.</param>
        /// <param name="max">The highest selectable value.</param>
        public MinMaxSliderAttribute(float min, float max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>The lowest selectable value.</summary>
        public float Min { get; }

        /// <summary>The highest selectable value.</summary>
        public float Max { get; }
    }
}