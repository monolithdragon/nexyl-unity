using System.Collections.Generic;
using System.Reflection;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Editor.Values;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Level 3 of D-058: the field-level fallback. When another inspector (a user editor, another global inspector,
    /// an IMGUI editor) draws an object, every field with a Nexyl attribute still gets ShowIf, HideIf, EnableIf,
    /// DisableIf, ReadOnly, Required and InfoBox. Groups, buttons and OnValueChanged need the Nexyl inspector.
    /// Inside the Nexyl inspector the drawer only passes the field through (the tree owns the state).
    /// Fields of nested serializable classes support the attributes that need no condition member.
    /// </summary>
    [CustomPropertyDrawer(typeof(NexylPropertyAttribute), true)]
    internal sealed class NexylAttributePropertyDrawer : PropertyDrawer
    {
        public const string UssClassName = "nexyl-attribute-drawer";

        private FieldState? _imgui;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var state = FieldState.Create(property, fieldInfo);
            var view = new NodeView(state.Node);
            view.AddToClassList(UssClassName);
            var field = new PropertyField(property);
            field.BindProperty(property);
            view.SetContent(field);
            view.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                if (view.GetFirstAncestorOfType<NexylInspectorElement>() != null)
                {
                    return;
                }

                state.Refresh();
                view.Apply();
                view.schedule.Execute(() =>
                {
                    state.Refresh();
                    view.Apply();
                }).Every(NexylInspectorElement.PollIntervalMs);
            });
            return view;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var state = ImguiState(property);
            state.Refresh();
            if (!state.Node.State.Visible)
            {
                return -EditorGUIUtility.standardVerticalSpacing;
            }

            var height = EditorGUI.GetPropertyHeight(property, label, true);
            var messages = state.Node.State.Messages;
            for (var i = 0; i < messages.Count; i++)
            {
                height += HelpBoxHeight + EditorGUIUtility.standardVerticalSpacing;
            }

            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var state = ImguiState(property);
            if (!state.Node.State.Visible)
            {
                return;
            }

            var messages = state.Node.State.Messages;
            for (var i = 0; i < messages.Count; i++)
            {
                var box = new Rect(position.x, position.y, position.width, HelpBoxHeight);
                EditorGUI.HelpBox(box, messages[i].Text, ToMessageType(messages[i].Type));
                position.y += HelpBoxHeight + EditorGUIUtility.standardVerticalSpacing;
                position.height -= HelpBoxHeight + EditorGUIUtility.standardVerticalSpacing;
            }

            using (new EditorGUI.DisabledScope(!state.Node.State.Enabled))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        private static float HelpBoxHeight => EditorGUIUtility.singleLineHeight * 2f;

        private FieldState ImguiState(SerializedProperty property)
        {
            if (_imgui == null || !_imgui.Matches(property))
            {
                _imgui = FieldState.Create(property, fieldInfo);
            }

            return _imgui;
        }

        private static MessageType ToMessageType(InfoMessageType type)
        {
            switch (type)
            {
                case InfoMessageType.Info: return MessageType.Info;
                case InfoMessageType.Warning: return MessageType.Warning;
                case InfoMessageType.Error: return MessageType.Error;
                default: return MessageType.None;
            }
        }

        /// <summary>A single field evaluated outside a property tree.</summary>
        internal sealed class FieldState
        {
            private readonly SerializedObject _serializedObject;
            private readonly string _path;
            private readonly ProcessorContext _context;
            private readonly HashSet<string> _reported = new HashSet<string>();

            private FieldState(SerializedObject serializedObject, string path, PropertyNode node, ProcessorContext context)
            {
                _serializedObject = serializedObject;
                _path = path;
                Node = node;
                _context = context;
            }

            public PropertyNode Node { get; }

            public static FieldState Create(SerializedProperty property, FieldInfo? field)
            {
                var serializedObject = property.serializedObject;
                var type = InspectedTypeCache.Get(serializedObject.targetObject.GetType());
                var path = property.propertyPath;
                MemberSpec? spec;
                if (path.IndexOf('.') < 0)
                {
                    type.Layout.TryGetMember(property.name, out spec);
                }
                else
                {
                    spec = NestedSpec(field);
                }

                var node = new PropertyNode(path, property.displayName, spec, new UnitySerializedSource(serializedObject, path));
                return new FieldState(serializedObject, path, node, new ProcessorContext(type, serializedObject.targetObjects));
            }

            public bool Matches(SerializedProperty property) =>
                ReferenceEquals(property.serializedObject, _serializedObject) && property.propertyPath == _path;

            public void Refresh()
            {
                _context.SetTargets(_serializedObject.targetObjects);
                TreeEvaluator.Evaluate(Node, _context, _reported);
            }

            // In a nested serializable class the condition members belong to the nested object, not to the inspected
            // Unity object; C1 keeps only the attributes that need no member there (ReadOnly, Required, InfoBox).
            private static MemberSpec? NestedSpec(FieldInfo? field)
            {
                if (field == null)
                {
                    return null;
                }

                var rows = new List<string?[]> { new string?[] { "field", field.Name } };
                foreach (var attribute in field.GetCustomAttributes(typeof(NexylPropertyAttribute), true))
                {
                    switch (attribute)
                    {
                        case ReadOnlyAttribute _:
                            rows.Add(new[] { "attr", field.Name, "ReadOnly", null, null, null });
                            break;
                        case RequiredAttribute r:
                            rows.Add(new[] { "attr", field.Name, "Required", r.Message, null, null });
                            break;
                        case InfoBoxAttribute i when i.VisibleIf == null:
                            rows.Add(new[] { "attr", field.Name, "InfoBox", i.Message, ((int)i.MessageType).ToString(System.Globalization.CultureInfo.InvariantCulture), null });
                            break;
                    }
                }

                var layout = TypeLayout.FromRows(field.DeclaringType?.FullName ?? field.Name, LayoutSource.Reflection, rows);
                layout.TryGetMember(field.Name, out var spec);
                return spec;
            }
        }
    }
}
