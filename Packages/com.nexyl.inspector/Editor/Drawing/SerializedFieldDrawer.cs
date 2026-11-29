using System;
using System.Reflection;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Draws serialized members (FR-INS-03, D-058 7.). int, long, float, double, bool and string fields get a concrete
    /// UI Toolkit control bound synchronously with BindProperty (fast first draw, K-21). Everything else, and every
    /// field that carries a Unity property attribute (Range, Tooltip, Header, TextArea ...), gets Unity's PropertyField,
    /// so Unity's own attributes and custom property drawers keep working.
    /// </summary>
    internal sealed class SerializedFieldDrawer : IInspectorDrawer
    {
        public int Priority => 0;

        public bool CanDraw(InspectorNode node) => node is PropertyNode p && p.Source.Property != null;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var serialized = property.Source.Property!; // CanDraw checked it.
            var notify = HasOnValueChanged(node);
            if (!property.IsScriptField && !HasUnityPropertyAttribute(property.OwnerType ?? context.Tree.Type.Type, property.FieldName))
            {
                switch (serialized.propertyType)
                {
                    case SerializedPropertyType.Integer when serialized.type == "int":
                        return Bind(new IntegerField(property.Label), serialized, property, context, notify);
                    case SerializedPropertyType.Integer when serialized.type == "long":
                        return Bind(new LongField(property.Label), serialized, property, context, notify);
                    case SerializedPropertyType.Float when serialized.type == "float":
                        return Bind(new FloatField(property.Label), serialized, property, context, notify);
                    case SerializedPropertyType.Float when serialized.type == "double":
                        return Bind(new DoubleField(property.Label), serialized, property, context, notify);
                    case SerializedPropertyType.Boolean:
                        return Bind(new Toggle(property.Label), serialized, property, context, notify);
                    case SerializedPropertyType.String:
                        return Bind(new TextField(property.Label), serialized, property, context, notify);
                }
            }

            var field = new PropertyField(serialized, property.Label);
            field.BindProperty(serialized);
            if (notify)
            {
                field.RegisterCallback<SerializedPropertyChangeEvent>(_ => context.ValueChanged(property));
            }

            return field;
        }

        internal static bool HasUnityPropertyAttribute(Type type, string fieldName)
        {
            for (var t = type; t != null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                var field = t.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (field == null)
                {
                    continue;
                }

                foreach (var attribute in field.GetCustomAttributes(typeof(PropertyAttribute), true))
                {
                    if (!(attribute is NexylPropertyAttribute))
                    {
                        return true;
                    }
                }

                return false;
            }

            return false;
        }

        private static bool HasOnValueChanged(InspectorNode node)
        {
            var attributes = node.Attributes;
            for (var i = 0; i < attributes.Count; i++)
            {
                if (attributes[i].Kind == AttributeKind.OnValueChanged)
                {
                    return true;
                }
            }

            return false;
        }

        private static VisualElement Bind<T>(BaseField<T> control, SerializedProperty serialized, PropertyNode node, DrawContext context, bool notify)
        {
            control.AddToClassList(BaseField<T>.alignedFieldUssClassName);
            control.BindProperty(serialized);
            if (notify)
            {
                // Registered after BindProperty, so the binding has written the value before OnValueChanged runs. Binding
                // updates (Undo, external changes) use SetValueWithoutNotify and do not raise this event.
                control.RegisterValueChangedCallback(_ => context.ValueChanged(node));
            }

            return control;
        }
    }
}
