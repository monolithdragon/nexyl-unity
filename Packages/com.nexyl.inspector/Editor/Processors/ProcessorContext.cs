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
        /// True when the bool member is true on every inspected object (multi-edit rule, P06 [FELTÉTELEZÉS]).
        /// <paramref name="known"/> is false when the member cannot be read (already reported as NXL2002/NXL2003);
        /// callers then keep the default state, so a typo never hides data.
        /// </summary>
        public bool AllTrue(string? member, out bool known)
        {
            known = false;
            if (member == null || ConditionText.Classify(member) != ConditionText.Kind.Member)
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
    }
}
