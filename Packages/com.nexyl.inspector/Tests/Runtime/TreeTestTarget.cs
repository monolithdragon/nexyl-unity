using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component for the property tree (P06-T03). Partial: the generated layout has private accessors.</summary>
    public sealed partial class TreeTestTarget : MonoBehaviour
    {
        public int health = 10;
        [ReadOnly] public string title = "hero";
        [BoxGroup("Stats")] public float speed = 1f;
        [BoxGroup("Stats")] public float armor = 2f;
        [ShowIf(nameof(showAdvanced))] public int secret;
        public bool showAdvanced;
        public int healCount;

        [Button]
        private void Heal()
        {
            healCount++;
        }
    }
}
