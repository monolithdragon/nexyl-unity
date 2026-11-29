using System;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>
    /// Method calls of the inspector, with the write rule of ARCHITECTURE.md 7.1 (FR-INS-05):
    /// <c>Undo.RecordObjects</c> on every inspected object before the call, the call on every object (a static method
    /// once), then prefab instance modifications are recorded and the objects are marked dirty. A method that throws
    /// is logged (NXL2006); the other objects are still called and the inspector keeps working.
    /// </summary>
    internal static class InspectorActions
    {
        /// <summary>Runs a [Button] method as one Undo step. Returns the number of successful calls.</summary>
        public static int InvokeButton(InspectorTree tree, ButtonNode node)
        {
            return Invoke(tree, node.Method, "Nexyl: " + node.Label, collapseIntoCurrentGroup: false, node.HasParameters ? node.Arguments : null);
        }

        /// <summary>
        /// Runs the [OnValueChanged] methods of a node after its value changed. The calls are merged into the Undo
        /// step of the change, so one Undo reverts both. Not called for Undo/Redo itself.
        /// </summary>
        public static int NotifyValueChanged(InspectorTree tree, PropertyNode node)
        {
            if (node.Context != null)
            {
                return 0; // members of nested classes: OnValueChanged is not supported yet (the method would be looked up on the wrong type)
            }

            var calls = 0;
            var attributes = node.Attributes;
            for (var i = 0; i < attributes.Count; i++)
            {
                var method = attributes[i].Arg0;
                if (attributes[i].Kind == AttributeKind.OnValueChanged && method != null)
                {
                    calls += Invoke(tree, method, "Nexyl: " + node.Label, collapseIntoCurrentGroup: true, null);
                }
            }

            return calls;
        }

        private static int Invoke(InspectorTree tree, string method, string undoName, bool collapseIntoCurrentGroup, object?[]? arguments)
        {
            var access = tree.Type.Access;
            if (arguments == null ? !access.HasMethod(method) : !access.HasButtonMethod(method))
            {
                return 0; // NXL2007 was reported when the type was first inspected.
            }

            // The UI may still hold unapplied changes; make the objects current before the call.
            tree.SerializedObject.ApplyModifiedProperties();
            var group = Undo.GetCurrentGroup();
            var targets = tree.Targets;
            Undo.RecordObjects(targets, undoName);
            var isStatic = arguments == null ? access.IsStaticMethod(method) : access.ButtonMethod(method)?.IsStatic == true;
            var calls = 0;
            for (var i = 0; i < targets.Length; i++)
            {
                var target = targets[i];
                if (target == null)
                {
                    continue;
                }

                try
                {
                    if (access.TryInvoke(target, method, arguments))
                    {
                        calls++;
                    }
                }
                catch (Exception e)
                {
                    NexylLog.Error(InspectorLog.Category, e, InspectorDiagnosticCodes.MethodCallFailed + " '" + tree.Type.Layout.TypeName + "." + method +
                        "' threw " + e.GetType().Name + ": " + e.Message + " Fix the method so that it does not throw.");
                }

                RecordModifications(target);
                if (isStatic)
                {
                    break;
                }
            }

            if (collapseIntoCurrentGroup)
            {
                Undo.CollapseUndoOperations(group);
            }
            else
            {
                Undo.IncrementCurrentGroup();
            }

            tree.SerializedObject.Update();
            return calls;
        }

        /// <summary>Records prefab instance modifications and marks the object dirty (after a method call or a member write).</summary>
        internal static void RecordModifications(Object target)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(target))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }

            EditorUtility.SetDirty(target);
        }
    }
}
