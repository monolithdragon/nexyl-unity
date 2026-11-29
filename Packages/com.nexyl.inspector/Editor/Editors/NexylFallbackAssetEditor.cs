using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Editors
{
    /// <summary>
    /// Level 2 of D-058: the fallback editor for every ScriptableObject without its own editor. It draws the Nexyl UI only for
    /// types with Nexyl attributes that have no generated editor; for every other type it returns null, so Unity's
    /// default inspector is unchanged.
    /// </summary>
    [CustomEditor(typeof(ScriptableObject), true, isFallback = true)]
    [CanEditMultipleObjects]
    internal sealed class NexylFallbackAssetEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            // Unity's API is not nullable-annotated: null means "use the IMGUI default inspector".
            return NexylInspectorFactory.CreateForFallback(this)!;
        }
    }
}
