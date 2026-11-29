using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Values;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Draws [ShowInInspector] members (FR-INS-06): a concrete UI Toolkit control per value kind. The control is not
    /// bound to a serialized property, so a refresh callback reads the value with the typed getter (no boxing) and
    /// updates the control only when it changed. Edits go through <see cref="MemberSource.SetValue"/> (Undo, D-064).
    /// Unsupported value kinds show their text read-only.
    /// </summary>
    internal sealed class MemberFieldDrawer : IInspectorDrawer
    {
        public const string ReadOnlyTooltip = "Read-only: this member has no setter, is static, or its type cannot be edited with Undo.";

        public int Priority => 0;

        public bool CanDraw(InspectorNode node) => node is PropertyNode p && p.Source is MemberSource;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var source = (MemberSource)property.Source;
            var access = source.Access;
            VisualElement control;
            switch (access.Kind)
            {
                case MemberValueKind.Int:
                    control = Bind(new IntegerField(property.Label), source, access.Get<int>(), property, context);
                    break;
                case MemberValueKind.Long:
                    control = Bind(new LongField(property.Label), source, access.Get<long>(), property, context);
                    break;
                case MemberValueKind.Float:
                    control = Bind(new FloatField(property.Label), source, access.Get<float>(), property, context);
                    break;
                case MemberValueKind.Double:
                    control = Bind(new DoubleField(property.Label), source, access.Get<double>(), property, context);
                    break;
                case MemberValueKind.Bool:
                    control = Bind(new Toggle(property.Label), source, access.Get<bool>(), property, context);
                    break;
                case MemberValueKind.String:
                    control = Bind(new TextField(property.Label), source, access.Get<string>(), property, context);
                    break;
                case MemberValueKind.Object:
                    control = Bind(new ObjectField(property.Label) { objectType = access.ValueType, allowSceneObjects = true }, source, access.Get<Object>(), property, context);
                    break;
                case MemberValueKind.Enum:
                    control = BindEnum(source, property, context);
                    break;
                default:
                    var text = new TextField(property.Label) { value = source.GetValue(0)?.ToString() ?? "null", tooltip = ReadOnlyTooltip };
                    text.AddToClassList(TextField.alignedFieldUssClassName);
                    control = text;
                    break;
            }

            control.name = "nexyl-member-" + property.Name;
            if (source.IsReadOnly)
            {
                control.tooltip = ReadOnlyTooltip;
            }

            return control;
        }

        private static VisualElement Bind<T>(BaseField<T> control, MemberSource source, Func<object, T> get, PropertyNode node, DrawContext context)
        {
            control.AddToClassList(BaseField<T>.alignedFieldUssClassName);
            var last = get(source.GetTarget(0));
            control.SetValueWithoutNotify(last);
            control.showMixedValue = IsMixed(source, get, last);
            control.RegisterValueChangedCallback(evt =>
            {
                if (source.IsReadOnly)
                {
                    return;
                }

                source.SetValue(evt.newValue, "Nexyl: " + node.Label);
                last = evt.newValue;
                control.showMixedValue = false;
                context.ValueChanged(node);
            });
            context.AddRefresher(() =>
            {
                var value = get(source.GetTarget(0));
                if (!EqualityComparer<T>.Default.Equals(value, last))
                {
                    last = value;
                    control.SetValueWithoutNotify(value);
                }

                if (source.TargetCount > 1)
                {
                    var mixed = IsMixed(source, get, value);
                    if (mixed != control.showMixedValue)
                    {
                        control.showMixedValue = mixed;
                    }
                }
            });
            return control;
        }

        private static VisualElement BindEnum(MemberSource source, PropertyNode node, DrawContext context)
        {
            var access = source.Access;
            var get = access.Get<long>();
            var last = get(source.GetTarget(0));
            var control = new EnumField(node.Label, ToEnum(access.ValueType, last));
            control.AddToClassList(EnumField.alignedFieldUssClassName);
            control.showMixedValue = IsMixed(source, get, last);
            control.RegisterValueChangedCallback(evt =>
            {
                if (source.IsReadOnly || evt.newValue == null)
                {
                    return;
                }

                last = Convert.ToInt64(evt.newValue, System.Globalization.CultureInfo.InvariantCulture);
                source.SetValue(last, "Nexyl: " + node.Label);
                control.showMixedValue = false;
                context.ValueChanged(node);
            });
            context.AddRefresher(() =>
            {
                var value = get(source.GetTarget(0));
                if (value != last)
                {
                    last = value;
                    control.SetValueWithoutNotify(ToEnum(access.ValueType, value)); // boxes only when the value changed
                }
            });
            return control;
        }

        private static Enum ToEnum(Type type, long value) => (Enum)Enum.ToObject(type, value);

        private static bool IsMixed<T>(MemberSource source, Func<object, T> get, T first)
        {
            for (var i = 1; i < source.TargetCount; i++)
            {
                if (!EqualityComparer<T>.Default.Equals(first, get(source.GetTarget(i))))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
