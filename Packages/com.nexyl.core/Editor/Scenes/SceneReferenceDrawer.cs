using Nexyl.Core.Scenes;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Core.Editor.Scenes
{
    /// <summary>Shows a <see cref="SceneReference"/> as a scene field and stores both GUID and path (D-022: UI Toolkit).</summary>
    [CustomPropertyDrawer(typeof(SceneReference))]
    internal sealed class SceneReferenceDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var field = new ObjectField(property.displayName) { objectType = typeof(SceneAsset), allowSceneObjects = false };
            field.AddToClassList(ObjectField.alignedFieldUssClassName);
            field.SetValueWithoutNotify(Load(property));
            field.RegisterValueChangedCallback(evt => Store(property, evt.newValue as SceneAsset));
            return field;
        }

        // IMGUI fallback for custom IMGUI inspectors (D-022 allows IMGUI where Unity requires it).
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            var scene = EditorGUI.ObjectField(position, label, Load(property), typeof(SceneAsset), false) as SceneAsset;
            if (EditorGUI.EndChangeCheck())
            {
                Store(property, scene);
            }

            EditorGUI.EndProperty();
        }

        private static SceneAsset? Load(SerializedProperty property)
        {
            var guid = property.FindPropertyRelative(SceneReferencePaths.GuidField).stringValue;
            var path = guid.Length > 0 ? AssetDatabase.GUIDToAssetPath(guid) : property.FindPropertyRelative(SceneReferencePaths.PathField).stringValue;
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
        }

        private static void Store(SerializedProperty property, SceneAsset? scene)
        {
            var path = scene != null ? AssetDatabase.GetAssetPath(scene) : string.Empty;
            property.serializedObject.Update();
            property.FindPropertyRelative(SceneReferencePaths.GuidField).stringValue = path.Length > 0 ? AssetDatabase.AssetPathToGUID(path) : string.Empty;
            property.FindPropertyRelative(SceneReferencePaths.PathField).stringValue = path;
            property.serializedObject.ApplyModifiedProperties();
        }
    }
}
