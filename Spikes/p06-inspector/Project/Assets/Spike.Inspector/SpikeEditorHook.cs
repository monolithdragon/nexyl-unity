#if UNITY_EDITOR
using System;
using UnityEngine.UIElements;

namespace Spike.Inspector
{
    /// <summary>
    /// Probe 3: a runtime assembly cannot reference an editor asmdef, so the generated per-type editor (compiled into the
    /// user's runtime assembly under UNITY_EDITOR) asks the editor assembly for its UI through this hook.
    /// Returning null makes Unity fall back to the IMGUI default inspector.
    /// </summary>
    public static class SpikeEditorHook
    {
        public static Func<UnityEditor.Editor, VisualElement> Factory;

        public static VisualElement Create(UnityEditor.Editor editor)
        {
            var factory = Factory;
            return factory == null ? null : factory(editor);
        }
    }
}
#endif
