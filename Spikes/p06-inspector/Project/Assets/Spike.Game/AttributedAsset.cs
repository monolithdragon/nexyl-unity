using Spike.Inspector;
using UnityEngine;

namespace Spike.Game
{
    public sealed class AttributedAsset : ScriptableObject
    {
        public bool enabled;
        [SpikeShowIf("enabled")] public string note;
    }
}
