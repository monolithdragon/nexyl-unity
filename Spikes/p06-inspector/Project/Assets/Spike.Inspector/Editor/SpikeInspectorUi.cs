using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Spike.Inspector.Editor
{
    /// <summary>Builds the "Nexyl" UI for an editor and installs the runtime hook (probe 3).</summary>
    public static class SpikeInspectorUi
    {
        public const string RootName = "nexyl-inspector-root";
        public const string DefaultRootName = "nexyl-default-root";

        [InitializeOnLoadMethod]
        private static void Install()
        {
            SpikeEditorHook.Factory = Build;
        }

        public static bool HasNexylAttributes(Type type)
        {
            for (var t = type; t != null && t != typeof(UnityEngine.Object); t = t.BaseType)
            {
                var fields = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                foreach (var f in fields)
                {
                    if (f.IsDefined(typeof(SpikeShowIfAttribute), true))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static VisualElement Build(UnityEditor.Editor editor)
        {
            var root = new VisualElement { name = RootName };
            var property = editor.serializedObject.GetIterator();
            var enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                var field = new PropertyField(property.Copy()) { name = "nexyl-field-" + property.propertyPath };
                if (property.propertyPath == "m_Script")
                {
                    field.SetEnabled(false);
                }

                root.Add(field);
            }

            return root;
        }

        public static VisualElement BuildDefault(UnityEditor.Editor editor)
        {
            var root = new VisualElement { name = DefaultRootName };
            InspectorElement.FillDefaultInspector(root, editor.serializedObject, editor);
            return root;
        }
    }
}
