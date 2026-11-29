using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test ScriptableObject (P06-T03).</summary>
    public sealed class AssetTestTarget : ScriptableObject
    {
        [HorizontalGroup("Row", 0.25f)] public int left;
        [HorizontalGroup("Row")] public int right;
        [Required] public Object? reference;
    }
}
