using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component with [ShowInInspector] members and a button with parameters (P07-T03, FR-INS-06).</summary>
    public sealed class MemberTestTarget : MonoBehaviour
    {
        public enum Mode
        {
            First = 0,
            Second = 1,
        }

        [SerializeField] private int backing = 1;
        public int score;
        public string lastReason = string.Empty;

        /// <summary>Not serialized: Undo comes from the Nexyl Undo proxy (D-064).</summary>
        [System.NonSerialized, ShowInInspector] public int transientCount;

        /// <summary>A property over a serialized field: Unity's Undo and prefab overrides cover it.</summary>
        [ShowInInspector] public int Backed
        {
            get => backing;
            set => backing = value;
        }

        /// <summary>A property without serialized state.</summary>
        [ShowInInspector] public float Pure { get; set; } = 0.5f;

        [ShowInInspector] public Mode PureMode { get; set; }

        [ShowInInspector] public GameObject? PureTarget { get; set; }

        [ShowInInspector, ReadOnly] public string Label { get; set; } = "label";

        [ShowInInspector] public int Doubled => backing * 2;

        [ShowInInspector] public static int StaticCount => 7;

        [ShowInInspector] public Vector3 Unsupported => new Vector3(1f, 2f, 3f);

        [Button("Add score")]
        public void AddScore(int amount, string reason)
        {
            score += amount;
            lastReason = reason;
        }
    }
}
