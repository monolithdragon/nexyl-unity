using System;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Values
{
    /// <summary>
    /// A [ShowInInspector] property or non-serialized field of the inspected objects (FR-INS-06). Reads with compiled
    /// delegates; writes follow the write rule (ARCHITECTURE.md 7.1, D-064): <c>Undo.RecordObjects</c> on every target
    /// and on the Undo proxy, then the setter on every target, then prefab instance modifications and dirty marking.
    /// </summary>
    internal sealed class MemberSource : IValueSource
    {
        private readonly SerializedObject _serializedObject;

        // targetObjects returns a new array on every call; the targets of a SerializedObject never change, so the
        // refresh path reads this copy and does not allocate (NFR-04).
        private readonly Object[] _targets;

        public MemberSource(SerializedObject serializedObject, MemberAccess access)
        {
            _serializedObject = serializedObject;
            _targets = serializedObject.targetObjects;
            Access = access;
        }

        public MemberAccess Access { get; }

        public string Path => Access.Name;

        public SerializedProperty? Property => null;

        public int TargetCount => _targets.Length;

        public bool IsReadOnly => !Access.CanWrite;

        public bool HasMixedValue
        {
            get
            {
                var count = TargetCount;
                if (count < 2)
                {
                    return false;
                }

                var first = GetValue(0);
                for (var i = 1; i < count; i++)
                {
                    if (!Equals(first, GetValue(i)))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public Object GetTarget(int index) => _targets[index];

        public object? GetValue(int targetIndex) => Access.GetBoxed(GetTarget(targetIndex));

        /// <summary>Writes <paramref name="value"/> to every inspected object as one Undo step (see the class remarks).</summary>
        public void SetValue(object? value, string undoName)
        {
            var setter = Access.SetBoxed;
            if (setter == null)
            {
                throw new InvalidOperationException("Member '" + Access.Name + "' is read-only.");
            }

            // The UI may hold unapplied serialized changes; apply them before the setter runs.
            _serializedObject.ApplyModifiedProperties();
            var targets = _targets;
            var proxy = MemberUndoState.Instance;
            proxy.Capture(targets, Access);

            var recorded = new Object[targets.Length + 1];
            Array.Copy(targets, recorded, targets.Length);
            recorded[targets.Length] = proxy;
            Undo.RecordObjects(recorded, undoName);

            for (var i = 0; i < targets.Length; i++)
            {
                var target = targets[i];
                if (target == null)
                {
                    continue;
                }

                setter(target, value);
                proxy.Store(target, Access, value);
                InspectorActions.RecordModifications(target);
            }

            _serializedObject.Update();
        }
    }
}
