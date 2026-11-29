using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component without partial: private conditions are read with reflection (P06-T03).</summary>
    public sealed class NonPartialTestTarget : MonoBehaviour
    {
        [SerializeField] private bool locked;
        [DisableIf(nameof(locked)), FoldoutGroup("Advanced", true)] public int value;
        [InfoBox("Visible when locked", InfoMessageType.Warning, VisibleIf = nameof(IsLocked))] public string note = "";

        public bool Locked
        {
            get => locked;
            set => locked = value;
        }

        private bool IsLocked() => locked;
    }
}
