using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Values
{
    /// <summary>
    /// A Unity-serialized member of the inspected objects (FR-INS-02). Writes only through
    /// <see cref="SerializedProperty"/> and <see cref="SerializedObject.ApplyModifiedProperties"/>, so Unity records Undo
    /// and prefab overrides and writes every selected object (ARCHITECTURE.md 7.1, FR-INS-05).
    /// </summary>
    internal sealed class UnitySerializedSource : IValueSource, IDisposable
    {
        private readonly SerializedObject _serializedObject;
        private SerializedObject?[]? _perTarget;

        public UnitySerializedSource(SerializedObject serializedObject, string propertyPath)
        {
            _serializedObject = serializedObject;
            Path = propertyPath;
            var property = serializedObject.FindProperty(propertyPath);
            if (property == null)
            {
                throw new ArgumentException("Property '" + propertyPath + "' does not exist on " + serializedObject.targetObject.GetType().FullName + ".", nameof(propertyPath));
            }

            Property = property;
        }

        public string Path { get; }

        public SerializedProperty Property { get; }

        SerializedProperty? IValueSource.Property => Property;

        public int TargetCount => _serializedObject.targetObjects.Length;

        public bool IsReadOnly => false;

        public bool HasMixedValue
        {
            get
            {
                _serializedObject.UpdateIfRequiredOrScript();
                return Property.hasMultipleDifferentValues;
            }
        }

        public Object GetTarget(int index) => _serializedObject.targetObjects[index];

        public object? GetValue(int targetIndex)
        {
            if (TargetCount == 1)
            {
                _serializedObject.UpdateIfRequiredOrScript();
                return Property.boxedValue;
            }

            _perTarget ??= new SerializedObject?[TargetCount];
            var single = _perTarget[targetIndex];
            if (single == null)
            {
                single = new SerializedObject(GetTarget(targetIndex));
                _perTarget[targetIndex] = single;
            }

            single.Update();
            var property = single.FindProperty(Path);
            return property?.boxedValue;
        }

        public void SetValue(object? value, string undoName)
        {
            _serializedObject.Update();
            Property.boxedValue = value;
            Undo.SetCurrentGroupName(undoName);
            _serializedObject.ApplyModifiedProperties();
        }

        public void Dispose()
        {
            if (_perTarget == null)
            {
                return;
            }

            for (var i = 0; i < _perTarget.Length; i++)
            {
                _perTarget[i]?.Dispose();
                _perTarget[i] = null;
            }
        }
    }
}
