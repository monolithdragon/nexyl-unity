using System;
using Nexyl.Inspector.Editor.Layout;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>
    /// What processors may read during a refresh: the inspected objects and their member accessor. For members of a
    /// nested serializable class (P07-T04, D-060 4.) the "objects" are the nested instances, one per inspected object,
    /// resolved before every refresh with a compiled field path; conditions are then relative to the nested class.
    /// </summary>
    internal sealed class ProcessorContext
    {
        private readonly Func<object, object?>? _nested;
        private Object[] _roots;
        private object[] _targets;

        public ProcessorContext(InspectedType type, Object[] targets)
        {
            Type = type;
            _roots = targets;
            _targets = targets;
        }

        private ProcessorContext(InspectedType type, Object[] roots, Func<object, object?> nested)
        {
            Type = type;
            _roots = roots;
            _nested = nested;
            _targets = new object[roots.Length];
            RefreshTargets();
        }

        public InspectedType Type { get; }

        /// <summary>The objects conditions are evaluated on: the inspected objects, or the nested instances.</summary>
        public object[] Targets => _targets;

        /// <summary>A context for a nested serializable class: <paramref name="path"/> reads the nested instance from an inspected object.</summary>
        public static ProcessorContext ForNested(InspectedType nestedType, Object[] roots, Func<object, object?> path) =>
            new ProcessorContext(nestedType, roots, path);

        public void SetTargets(Object[] targets)
        {
            _roots = targets;
            if (_nested == null)
            {
                _targets = targets;
                return;
            }

            if (_targets.Length != targets.Length)
            {
                _targets = new object[targets.Length];
            }

            RefreshTargets();
        }

        /// <summary>Re-reads the nested instances (they can be replaced by Undo or by code). No allocation when the count is unchanged.</summary>
        public void RefreshTargets()
        {
            if (_nested == null)
            {
                return;
            }

            for (var i = 0; i < _roots.Length; i++)
            {
                var root = _roots[i];
                _targets[i] = (root == null ? null : _nested(root))!; // a null entry is skipped by AllTrue
            }
        }

        /// <summary>
        /// True when the condition (a bool member name or a "@..." expression) is true on every inspected object
        /// (multi-edit rule, D-060 1., D-061 3.). <paramref name="known"/> is false when the condition cannot be read
        /// (already reported as NXL2002, NXL2008 or NXL2009) or an expression's result is unknown on an object; callers
        /// then keep the default state, so a typo never hides data.
        /// </summary>
        public bool AllTrue(string? member, out bool known)
        {
            known = false;
            if (member == null)
            {
                return false;
            }

            var kind = ConditionText.Classify(member);
            if (kind == ConditionText.Kind.Expression)
            {
                return AllTrueExpression(member, out known);
            }

            if (kind != ConditionText.Kind.Member)
            {
                return false;
            }

            for (var i = 0; i < _targets.Length; i++)
            {
                var target = _targets[i];
                if (target == null || !Type.Access.TryGetBool(target, member, out var value))
                {
                    return false;
                }

                known = true;
                if (!value)
                {
                    return false;
                }
            }

            return known;
        }

        private bool AllTrueExpression(string text, out bool known)
        {
            known = false;
            var expression = Type.Expression(text);
            if (expression == null)
            {
                return false;
            }

            var all = true;
            for (var i = 0; i < _targets.Length; i++)
            {
                var target = _targets[i];
                if (target == null || !expression.TryEvaluate(target, Type.Access, out var value))
                {
                    return false;
                }

                all &= value;
            }

            known = _targets.Length > 0;
            return all && known;
        }
    }
}
