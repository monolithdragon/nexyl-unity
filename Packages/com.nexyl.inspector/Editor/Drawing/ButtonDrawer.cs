using System;
using System.Reflection;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Draws [Button] methods (FR-INS-04); the click runs the Undo-recorded call (InspectorActions). A method with
    /// parameters (FR-INS-06) gets one field per parameter in a box above the button; the values are kept on the node.
    /// </summary>
    internal sealed class ButtonDrawer : IInspectorDrawer
    {
        public int Priority => 0;

        public bool CanDraw(InspectorNode node) => node is ButtonNode;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var button = (ButtonNode)node;
            var press = new Button(() => context.InvokeButton(button)) { text = button.Label, name = "nexyl-button-" + button.Method };
            if (!button.HasParameters)
            {
                return press;
            }

            var box = new Box { name = "nexyl-button-parameters-" + button.Method };
            for (var i = 0; i < button.Parameters.Length; i++)
            {
                box.Add(ParameterField(button, i));
            }

            box.Add(press);
            return box;
        }

        private static VisualElement ParameterField(ButtonNode button, int index)
        {
            var parameter = button.Parameters[index];
            var label = UnityEditor.ObjectNames.NicifyVariableName(parameter.Name ?? "Argument " + index);
            var type = parameter.ParameterType;
            switch (MemberAccess.KindOf(type))
            {
                case MemberValueKind.Int: return Field(new IntegerField(label), button, index);
                case MemberValueKind.Long: return Field(new LongField(label), button, index);
                case MemberValueKind.Float: return Field(new FloatField(label), button, index);
                case MemberValueKind.Double: return Field(new DoubleField(label), button, index);
                case MemberValueKind.Bool: return Field(new Toggle(label), button, index);
                case MemberValueKind.String: return Field(new TextField(label), button, index);
                case MemberValueKind.Enum:
                    var enumField = new EnumField(label, (Enum)(button.Arguments[index] ?? Enum.ToObject(type, 0)));
                    enumField.RegisterValueChangedCallback(evt => button.Arguments[index] = evt.newValue);
                    return enumField;
                case MemberValueKind.Object:
                    var objectField = new ObjectField(label) { objectType = type, allowSceneObjects = true, value = button.Arguments[index] as Object };
                    objectField.RegisterValueChangedCallback(evt => button.Arguments[index] = evt.newValue);
                    return objectField;
                default:
                    return new Label(label + ": " + TypeName(parameter));
            }
        }

        private static VisualElement Field<T>(BaseField<T> field, ButtonNode button, int index)
        {
            if (button.Arguments[index] is T value)
            {
                field.SetValueWithoutNotify(value);
            }

            field.RegisterValueChangedCallback(evt => button.Arguments[index] = evt.newValue);
            return field;
        }

        private static string TypeName(ParameterInfo parameter) => parameter.ParameterType.Name + " (not editable)";
    }
}
