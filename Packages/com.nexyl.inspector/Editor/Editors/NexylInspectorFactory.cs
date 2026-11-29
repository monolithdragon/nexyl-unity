using System;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Settings;
using Nexyl.Inspector.Editor.Ui;
using UnityEditor;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Editors
{
    /// <summary>
    /// Creates the Nexyl inspector UI for an editor (D-058) and installs itself into <see cref="NexylEditorHook"/>
    /// for the generated per-type editors. Returns null (Unity's default inspector) when the inspector is turned off,
    /// the selection mixes types, or building fails (logged, NXL2001): the inspector never takes the Inspector window down.
    /// </summary>
    internal static class NexylInspectorFactory
    {
        private const string Owner = "Nexyl.Inspector.EditorHook";

        [InitializeOnLoadMethod]
        private static void Install()
        {
            NexylEditorHook.Install(Create);
            NexylLifecycle.RegisterCodeUnloading(Owner, () => NexylEditorHook.Install(null));
        }

        public static VisualElement? Create(UnityEditor.Editor editor)
        {
            if (!InspectorUserSettings.Current.Enabled)
            {
                return null;
            }

            var targets = editor.targets;
            if (targets.Length == 0 || targets[0] == null)
            {
                return null;
            }

            var type = targets[0].GetType();
            for (var i = 1; i < targets.Length; i++)
            {
                if (targets[i] == null || targets[i].GetType() != type)
                {
                    return null;
                }
            }

            try
            {
                return new NexylInspectorElement(editor.serializedObject);
            }
            catch (Exception e)
            {
                NexylLog.Error(InspectorLog.Category, e, InspectorDiagnosticCodes.DrawerFailed + " The Nexyl inspector could not be built for " + type.FullName +
                    "; Unity's default inspector is used instead.");
                return null;
            }
        }

        /// <summary>Used by the fallback editors: Nexyl UI only for types with Nexyl attributes (D-058 3.).</summary>
        public static VisualElement? CreateForFallback(UnityEditor.Editor editor)
        {
            var target = editor.target;
            if (target == null || !InspectedTypeCache.Get(target.GetType()).HasNexylAttributes)
            {
                return null;
            }

            return Create(editor);
        }
    }
}
