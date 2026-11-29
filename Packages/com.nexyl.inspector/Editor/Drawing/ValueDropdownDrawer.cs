using System.Collections.Generic;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// [ValueDropdown] (P07-T05, FR-INS-08): a popup of the values returned by the named member, read when the inspector
    /// is built. Choosing writes the value through the value source (SerializedProperty: Undo, prefab, multi-edit). A
    /// current value that is not in the list is shown as its own entry.
    /// </summary>
    internal sealed class ValueDropdownDrawer : IInspectorDrawer
    {
        public int Priority => 10;

        public bool CanDraw(InspectorNode node) =>
            node is PropertyNode p && p.Source.Property != null && node.Spec?.Find(AttributeKind.ValueDropdown)?.Arg0 is string member
            && node.Context == null && ReaderOf(p, member) != null; // in a nested class the list would be on the nested instance

        private static System.Func<object, System.Collections.IEnumerable?>? ReaderOf(PropertyNode node, string member) =>
            Layout.InspectedTypeCache.Get(node.Source.GetTarget(0).GetType()).Access.ValuesReader(member);

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var source = property.Source;
            var values = new List<object?>();
            var labels = new List<string>();
            var items = ReaderOf(property, node.Spec!.Find(AttributeKind.ValueDropdown)!.Arg0!)!(source.GetTarget(0));
            if (items != null)
            {
                foreach (var item in items)
                {
                    values.Add(item);
                    labels.Add(item?.ToString() ?? "null");
                }
            }

            var current = source.GetValue(0);
            var index = values.IndexOf(current);
            if (index < 0)
            {
                values.Add(current);
                labels.Add((current?.ToString() ?? "null") + " (not in list)");
                index = values.Count - 1;
            }

            var popup = new PopupField<string>(property.Label, labels, index) { name = "nexyl-dropdown-" + property.Name };
            popup.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            popup.showMixedValue = source.HasMixedValue;
            popup.RegisterValueChangedCallback(_ =>
            {
                source.SetValue(values[popup.index], "Nexyl: " + property.Label);
                context.ValueChanged(property);
            });
            popup.TrackPropertyValue(source.Property!, _ =>
            {
                var i = values.IndexOf(source.GetValue(0));
                if (i >= 0 && i != popup.index)
                {
                    popup.SetValueWithoutNotify(labels[i]);
                }

                popup.showMixedValue = source.HasMixedValue;
            });
            return popup;
        }
    }
}