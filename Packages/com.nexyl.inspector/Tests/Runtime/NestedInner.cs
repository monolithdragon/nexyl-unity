using System;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Second nesting level for P07-T04: conditions resolve on this class.</summary>
    [Serializable]
    public sealed class NestedInner
    {
        public bool on;
        [HideIf(nameof(on))] public int hiddenWhenOn = 3;
    }
}