using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Spike.Inspector.Editor
{
    /// <summary>Probe 1: global fallback editor for every MonoBehaviour without its own editor.</summary>
    [CustomEditor(typeof(MonoBehaviour), true, isFallback = true)]
    [CanEditMultipleObjects]
    public sealed class SpikeFallbackBehaviourEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            return SpikeInspectorUi.HasNexylAttributes(target.GetType()) ? SpikeInspectorUi.Build(this) : SpikeInspectorUi.BuildDefault(this);
        }
    }
}
