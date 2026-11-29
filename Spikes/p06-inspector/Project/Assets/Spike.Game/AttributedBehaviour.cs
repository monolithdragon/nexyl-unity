using Spike.Inspector;
using UnityEngine;

namespace Spike.Game
{
    /// <summary>Partial: the generator can emit nested accessors for private members.</summary>
    public sealed partial class AttributedBehaviour : MonoBehaviour
    {
        [SerializeField] private bool showExtra;
        [SerializeField, SpikeShowIf("showExtra")] private int extra;

        public int Extra => extra;
    }
}
