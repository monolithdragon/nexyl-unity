using System;
using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Orders drawers and processors (FR-INS-03): higher priority first; equal priorities by a stable key (type name),
    /// so the order never depends on discovery order.
    /// </summary>
    internal static class PriorityOrder
    {
        public static List<T> Sort<T>(IEnumerable<T> items, Func<T, int> priority, Func<T, string> key)
        {
            var list = new List<T>(items);
            list.Sort((a, b) =>
            {
                var byPriority = priority(b).CompareTo(priority(a));
                return byPriority != 0 ? byPriority : string.CompareOrdinal(key(a), key(b));
            });
            return list;
        }
    }
}
