using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>
    /// Every wave 1 attribute on one component (P06-T05, ROADMAP P06 1st condition). All counters are serialized, so
    /// Undo, prefab overrides and multi-edit cover the effects of buttons and change callbacks too.
    /// </summary>
    public sealed partial class AttributeMatrixTarget : MonoBehaviour
    {
        public bool toggle;
        [ShowIf(nameof(toggle))] public int shown = 1;
        [HideIf(nameof(toggle))] public int hidden = 2;
        [EnableIf(nameof(toggle))] public int enabledWhen = 3;
        [DisableIf(nameof(toggle))] public int disabledWhen = 4;
        [ReadOnly] public int readOnly = 5;
        [Required] public GameObject? required;
        [InfoBox("Always shown"), InfoBox("Shown while toggled", InfoMessageType.Warning, VisibleIf = nameof(toggle))] public int info = 6;
        [OnValueChanged(nameof(OnWatchedChanged))] public int watched = 7;
        public int watchedTwice = 14;
        [FoldoutGroup("Fold", true)] public int folded = 8;
        [BoxGroup("Box")] public int boxed = 9;
        [HorizontalGroup("Row")] public int left = 10;
        [HorizontalGroup("Row", 0.3f)] public int right = 11;
        public int pressed;

        [Button("Press me")]
        private void Press()
        {
            pressed++;
        }

        private void OnWatchedChanged()
        {
            watchedTwice = watched * 2;
        }
    }
}
