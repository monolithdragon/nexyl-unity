using System.Collections.Generic;
using Nexyl.Inspector.Editor.Expressions;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>
    /// A resolver and reader over a declared member table, for L1 tests of the expression language. A target is a
    /// <see cref="FakeTarget"/> whose values are looked up by path; an unset value reads as missing.
    /// </summary>
    internal sealed class FakeExpressionMembers : IExpressionResolver, IExpressionReader
    {
        private readonly List<string> _slots = new List<string>();
        private readonly Dictionary<string, (ExprType Type, string? EnumKey)> _members = new Dictionary<string, (ExprType, string?)>();
        private readonly Dictionary<string, Dictionary<string, long>> _enums = new Dictionary<string, Dictionary<string, long>>();

        public int ResolveCalls { get; private set; }

        public FakeExpressionMembers Member(string path, ExprType type, string? enumKey = null)
        {
            _members[path] = (type, enumKey);
            return this;
        }

        public FakeExpressionMembers Enum(string key, string typeName, params (string Name, long Value)[] values)
        {
            var map = new Dictionary<string, long>();
            foreach (var v in values)
            {
                map[typeName + "." + v.Name] = v.Value;
            }

            _enums[key] = map;
            return this;
        }

        public bool TryResolve(IReadOnlyList<string> path, out int slot, out ExprType type, out string? enumKey, out string? reason)
        {
            ResolveCalls++;
            var key = string.Join(".", path);
            if (_members.TryGetValue(key, out var member))
            {
                slot = _slots.IndexOf(key);
                if (slot < 0)
                {
                    _slots.Add(key);
                    slot = _slots.Count - 1;
                }

                type = member.Type;
                enumKey = member.EnumKey;
                reason = null;
                return true;
            }

            slot = -1;
            type = ExprType.Null;
            enumKey = null;
            reason = key == "secret" ? "is a Unity object member; only '== null' is allowed." : null;
            return false;
        }

        public bool TryResolveEnumLiteral(string enumKey, IReadOnlyList<string> path, out long value)
        {
            value = 0;
            return _enums.TryGetValue(enumKey, out var map) && map.TryGetValue(string.Join(".", path), out value);
        }

        public ExprValue Read(object target, int slot)
        {
            return ((FakeTarget)target).Values.TryGetValue(_slots[slot], out var value) ? value : ExprValue.Missing;
        }
    }

    internal sealed class FakeTarget
    {
        public Dictionary<string, ExprValue> Values { get; } = new Dictionary<string, ExprValue>();

        public FakeTarget Set(string path, ExprValue value)
        {
            Values[path] = value;
            return this;
        }
    }
}
