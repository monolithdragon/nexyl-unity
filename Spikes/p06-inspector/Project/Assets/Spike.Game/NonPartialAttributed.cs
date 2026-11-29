using Spike.Inspector;
using UnityEngine;

namespace Spike.Game
{
    /// <summary>Not partial: the generator can only emit the editor and member names, not private accessors.</summary>
    public sealed class NonPartialAttributed : MonoBehaviour
    {
        public bool flag;
        [SpikeShowIf("flag")] public float amount;
    }
}
