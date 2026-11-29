using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>A ScriptableObject referenced by the [InlineEditor] test field (P07-T05).</summary>
    public sealed class Wave2Settings : ScriptableObject
    {
        public int level = 3;
    }
}