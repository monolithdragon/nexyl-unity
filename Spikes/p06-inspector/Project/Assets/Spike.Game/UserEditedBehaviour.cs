using Spike.Inspector;
using UnityEngine;

namespace Spike.Game
{
    /// <summary>Has a user CustomEditor (Spike.Game.Editor) and a Nexyl attribute: which editor wins?</summary>
    public sealed class UserEditedBehaviour : MonoBehaviour
    {
        public bool x;
        [SpikeShowIf("x")] public int y;
    }
}
