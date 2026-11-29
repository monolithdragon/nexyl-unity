using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// [MinMaxSlider] on a Vector2 or Vector2Int field (P07-T05, FR-INS-08): UI Toolkit's MinMaxSlider. A Vector2 is
    /// bound directly; a Vector2Int is written through the value source with rounded ends.
    /// </summary>
    internal sealed class MinMaxSliderDrawer : IInspectorDrawer
    {
        public int Priority => 10;

        public bool CanDraw(InspectorNode node) =>
            node is PropertyNode p && p.Source.Property != null && node.Spec?.Find(AttributeKind.MinMaxSlider) != null
            && (p.Source.Property.propertyType == SerializedPropertyType.Vector2 || p.Source.Property.propertyType == SerializedPropertyType.Vector2Int);

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var serialized = property.Source.Property!;
            var spec = node.Spec!.Find(AttributeKind.MinMaxSlider)!;
            var min = spec.Arg0AsFloat(0f);
            var max = spec.Arg1AsFloat(1f);
            var slider = new MinMaxSlider(property.Label, min, max, min, max) { name = "nexyl-minmax-" + property.Name };
            slider.AddToClassList(MinMaxSlider.alignedFieldUssClassName);
            if (serialized.propertyType == SerializedPropertyType.Vector2)
            {
                slider.SetValueWithoutNotify(serialized.vector2Value); // the binding fills it only once on a panel
                slider.BindProperty(serialized);
                slider.RegisterValueChangedCallback(_ => context.ValueChanged(property));
                return slider;
            }

            slider.SetValueWithoutNotify(serialized.vector2IntValue);
            slider.RegisterValueChangedCallback(e =>
            {
                property.Source.SetValue(new Vector2Int(Mathf.RoundToInt(e.newValue.x), Mathf.RoundToInt(e.newValue.y)), "Nexyl: " + property.Label);
                context.ValueChanged(property);
            });
            slider.TrackPropertyValue(serialized, p => slider.SetValueWithoutNotify(p.vector2IntValue));
            return slider;
        }
    }
}