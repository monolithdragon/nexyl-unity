using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Values
{
    /// <summary>
    /// Where a member's value lives (FR-INS-02). C1 has <see cref="UnitySerializedSource"/>; the C2 member source
    /// (<see cref="MemberSource"/>, FR-INS-06) and the C3 Nexyl-serialized source (FR-INS-09) implement the same contract.
    /// Every write goes through Unity so that Undo, prefab overrides and multi-object editing stay correct (FR-INS-05).
    /// </summary>
    internal interface IValueSource
    {
        /// <summary>Path of the member inside the inspected object (for serialized members: the property path).</summary>
        string Path { get; }

        /// <summary>The Unity serialized property, or null for sources that are not Unity-serialized.</summary>
        SerializedProperty? Property { get; }

        int TargetCount { get; }

        Object GetTarget(int index);

        /// <summary>True when the member cannot be edited (no setter, static, or an unsupported value type, D-063, D-064).</summary>
        bool IsReadOnly { get; }

        /// <summary>True when the inspected objects hold different values.</summary>
        bool HasMixedValue { get; }

        /// <summary>The value on one inspected object.</summary>
        object? GetValue(int targetIndex);

        /// <summary>Writes the value to every inspected object as one Undo step.</summary>
        void SetValue(object? value, string undoName);
    }
}
