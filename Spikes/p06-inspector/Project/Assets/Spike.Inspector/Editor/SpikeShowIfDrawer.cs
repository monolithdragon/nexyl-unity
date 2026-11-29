using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Spike.Inspector.Editor
{
    /// <summary>Probe 5: field-level fallback. The distinctive IMGUI height proves which drawer Unity resolved.</summary>
    [CustomPropertyDrawer(typeof(SpikeShowIfAttribute), true)]
    public sealed class SpikeShowIfDrawer : PropertyDrawer
    {
        public const float MarkerHeight = 123f;
        public const string ElementName = "spike-showif-drawer";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return MarkerHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.PropertyField(position, property, label, true);
        }

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var root = new VisualElement { name = ElementName };
            root.Add(new PropertyField(property));
            return root;
        }
    }
}
