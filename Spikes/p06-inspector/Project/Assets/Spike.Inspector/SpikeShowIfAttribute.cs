using System;
using System.Diagnostics;
using UnityEngine;

namespace Spike.Inspector
{
    /// <summary>Probe attribute (P06-T01, probe 6): editor-only via [Conditional], drawable via PropertyAttribute.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class SpikeShowIfAttribute : PropertyAttribute
    {
        public SpikeShowIfAttribute(string condition)
        {
            Condition = condition;
        }

        public string Condition { get; }
    }
}
