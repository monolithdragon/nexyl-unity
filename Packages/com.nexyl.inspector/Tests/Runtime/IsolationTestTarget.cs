using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component for drawer isolation (P06-T04, ROADMAP P06 2nd condition).</summary>
    public sealed class IsolationTestTarget : MonoBehaviour
    {
        [ReadOnly] public int boom = 1;
        public int neighbour = 2;
        [BoxGroup("Group")] public int grouped = 3;
    }
}
