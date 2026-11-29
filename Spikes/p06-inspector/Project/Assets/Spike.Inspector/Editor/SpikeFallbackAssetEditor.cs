using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Spike.Inspector.Editor
{
    /// <summary>Probe 1: global fallback editor for every ScriptableObject without its own editor.</summary>
    [CustomEditor(typeof(ScriptableObject), true, isFallback = true)]
    [CanEditMultipleObjects]
    public sealed class SpikeFallbackAssetEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            return SpikeInspectorUi.HasNexylAttributes(target.GetType()) ? SpikeInspectorUi.Build(this) : SpikeInspectorUi.BuildDefault(this);
        }
    }
}
