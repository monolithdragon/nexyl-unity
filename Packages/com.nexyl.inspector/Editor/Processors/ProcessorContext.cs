using Nexyl.Inspector.Editor.Layout;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>What processors may read during a refresh: the inspected objects and their member accessor.</summary>
    internal sealed class ProcessorContext
    {
        public ProcessorContext(InspectedType type, Object[] targets)
        {
            Type = type;
            Targets = targets;
        }

        public InspectedType Type { get; }

        public Object[] Targets { get; private set; }

        public void SetTargets(Object[] targets) => Targets = targets;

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

            for (var i = 0; i < Targets.Length; i++)
            {
                var target = Targets[i];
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
            for (var i = 0; i < Targets.Length; i++)
            {
                var target = Targets[i];
                if (target == null || !expression.TryEvaluate(target, Type.Access, out var value))
                {
                    return false;
                }

                all &= value;
            }

            known = Targets.Length > 0;
            return all && known;
        }
    }
}
