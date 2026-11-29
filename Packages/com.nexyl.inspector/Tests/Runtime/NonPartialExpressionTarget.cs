using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component without partial: private expression members are read with compiled delegates (P07-T02).</summary>
    public sealed class NonPartialExpressionTarget : MonoBehaviour
    {
        [SerializeField] private int hp = 10;
        [ShowIf("@hp > 3 && Ready")] public int gated;

        public int Hp
        {
            get => hp;
            set => hp = value;
        }

        private bool Ready => hp < 100;
    }
}
