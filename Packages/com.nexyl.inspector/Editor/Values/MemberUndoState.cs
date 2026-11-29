using System;
using System.Collections.Generic;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Values
{
    /// <summary>
    /// The Undo proxy of [ShowInInspector] members (D-064). Unity's Undo records only serialized state, so a write to a
    /// property or non-serialized field also stores the value here, in a hidden ScriptableObject that is recorded in
    /// the same Undo step. After Undo or Redo the restored values are written back through the members' setters.
    /// Only entries whose version changed are written back, so unrelated Undo steps do not touch members.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class MemberUndoState : ScriptableObject
    {
        private const string Owner = "Nexyl.Inspector.MemberUndoState";
        private static MemberUndoState? _instance;

        [SerializeField] private List<Entry> _entries = new List<Entry>();

        // Not serialized: survives Undo, so it tells which entries Undo/Redo changed.
        private readonly Dictionary<Key, int> _applied = new Dictionary<Key, int>();

        public static MemberUndoState Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = CreateInstance<MemberUndoState>();
                    _instance.hideFlags = HideFlags.HideAndDontSave;
                    _instance.name = "Nexyl Inspector Member Undo";
                }

                return _instance;
            }
        }

        internal int EntryCount => _entries.Count;

        /// <summary>Test hook: the stored version and value of one entry, or null.</summary>
        internal string? Describe(Object target, string member, MemberValueKind kind)
        {
            var entry = Find(target, member, create: false);
            return entry == null ? null : "v" + entry.version + "=" + (entry.Read(kind) ?? "null");
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            Undo.undoRedoEvent -= OnUndoRedo;
            Undo.undoRedoEvent += OnUndoRedo;
            NexylLifecycle.RegisterCodeUnloading(Owner, Unload);
        }

        private static void Unload()
        {
            Undo.undoRedoEvent -= OnUndoRedo;
            if (_instance != null)
            {
                DestroyImmediate(_instance);
            }

            _instance = null;
        }

        /// <summary>Before Undo.RecordObjects: makes the entries hold the current (old) values, outside Undo.</summary>
        public void Capture(Object[] targets, MemberAccess access)
        {
            for (var i = 0; i < targets.Length; i++)
            {
                var target = targets[i];
                if (target == null)
                {
                    continue;
                }

                var entry = Find(target, access.Name, create: true)!;
                entry.Write(access.Kind, access.GetBoxed(target));
                _applied[new Key(target, access.Name)] = entry.version;
            }
        }

        /// <summary>After Undo.RecordObjects: stores the new value as a new version of the entry.</summary>
        public void Store(Object target, MemberAccess access, object? value)
        {
            var entry = Find(target, access.Name, create: true)!;
            entry.Write(access.Kind, value);
            entry.version++;
            _applied[new Key(target, access.Name)] = entry.version;
        }

        private static void OnUndoRedo(in UndoRedoInfo info)
        {
            if (_instance != null)
            {
                _instance.Reapply();
            }
        }

        internal void Reapply()
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                if (entry.target == null)
                {
                    continue;
                }

                var key = new Key(entry.target, entry.member);
                if (_applied.TryGetValue(key, out var version) && version == entry.version)
                {
                    continue;
                }

                _applied[key] = entry.version;
                var access = InspectedTypeCache.Get(entry.target.GetType()).Access.Member(entry.member);

                if (access?.SetBoxed == null)
                {
                    continue;
                }

                // Restoring a recorded value inside Undo/Redo: the step itself is the Undo record (no new RecordObjects).
                // A throwing setter must not break Unity's Undo event; it is reported like a throwing button (NXL2006).
                try
                {
                    access.SetBoxed(entry.target, entry.Read(access.Kind));
                }
                catch (Exception e)
                {
                    NexylLog.Error(InspectorLog.Category, e, InspectorDiagnosticCodes.MethodCallFailed + " Restoring '" + entry.target.GetType().FullName + "." + entry.member +
                        "' after Undo/Redo threw " + e.GetType().Name + ": " + e.Message + " Fix the member's setter so that it does not throw.");
                }
            }
        }

        private Entry? Find(Object target, string member, bool create)
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].target == target && _entries[i].member == member)
                {
                    return _entries[i];
                }
            }

            if (!create)
            {
                return null;
            }

            var entry = new Entry { target = target, member = member };
            _entries.Add(entry);
            return entry;
        }

        private readonly struct Key : IEquatable<Key>
        {
            private readonly Object _target;
            private readonly string _member;

            public Key(Object target, string member)
            {
                _target = target;
                _member = member;
            }

            public bool Equals(Key other) => ReferenceEquals(_target, other._target) && _member == other._member;

            public override bool Equals(object? obj) => obj is Key other && Equals(other);

            public override int GetHashCode() => (System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_target) * 397) ^ StringComparer.Ordinal.GetHashCode(_member);
        }

        /// <summary>One member value of one object; serialized so that Undo restores it.</summary>
        [Serializable]
        private sealed class Entry
        {
            public Object? target;
            public string member = string.Empty;
            public long integer;
            public double number;
            public string? text;
            public Object? reference;
            public int version;

            public void Write(MemberValueKind kind, object? value)
            {
                switch (kind)
                {
                    case MemberValueKind.Int:
                    case MemberValueKind.Long:
                    case MemberValueKind.Enum:
                        integer = value == null ? 0 : Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture);
                        break;
                    case MemberValueKind.Bool:
                        integer = value is bool b && b ? 1 : 0;
                        break;
                    case MemberValueKind.Float:
                    case MemberValueKind.Double:
                        number = value == null ? 0 : Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
                        break;
                    case MemberValueKind.String:
                        text = value as string;
                        break;
                    case MemberValueKind.Object:
                        reference = value as Object;
                        break;
                }
            }

            public object? Read(MemberValueKind kind)
            {
                switch (kind)
                {
                    case MemberValueKind.Int: return (int)integer;
                    case MemberValueKind.Long: return integer;
                    case MemberValueKind.Enum: return integer;
                    case MemberValueKind.Bool: return integer != 0;
                    case MemberValueKind.Float: return (float)number;
                    case MemberValueKind.Double: return number;
                    case MemberValueKind.String: return text;
                    // Undo deserializes a missing reference as Unity's "fake null" object; give the setter a real null.
                    default: return reference == null ? null : reference;
                }
            }
        }
    }
}
