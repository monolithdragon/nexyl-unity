using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component with every wave 2 attribute (P07-T05, FR-INS-08).</summary>
    public sealed class Wave2Target : MonoBehaviour
    {
        [ValueDropdown(nameof(Speeds))] public int speed = 1;
        [SerializeReference, TypePicker] public Wave2Shape? shape;
        public int count = 1;
        [ValidateInput("@count > 0", "Count must be positive.")] public int validated = 1;
        [TabGroup("Tabs", "General")] public int general;
        [TabGroup("Tabs", "Advanced")] public int advanced;
        [InlineEditor(true)] public Wave2Settings? settings;
        [AssetsOnly] public GameObject? assetOnly;
        [SceneObjectsOnly] public GameObject? sceneOnly;
        [MinMaxSlider(0f, 10f)] public Vector2 range = new Vector2(2f, 8f);
        [MinMaxSlider(0f, 100f)] public Vector2Int intRange = new Vector2Int(10, 90);
        [PreviewField(32f)] public Texture2D? icon;

        public int[] Speeds => new[] { 1, 2, 5 };
    }
}