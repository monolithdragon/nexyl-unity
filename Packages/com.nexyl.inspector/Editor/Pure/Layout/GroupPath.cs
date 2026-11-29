using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>Group path helpers: <c>"Movement/Speed"</c> is the group <c>Speed</c> inside the group <c>Movement</c>.</summary>
    internal static class GroupPath
    {
        /// <summary>Splits and trims a path; empty segments are dropped. A null or blank path has no segments.</summary>
        public static List<string> Split(string? path)
        {
            var result = new List<string>();
            if (path == null)
            {
                return result;
            }

            foreach (var raw in path.Split('/'))
            {
                var segment = raw.Trim();
                if (segment.Length > 0)
                {
                    result.Add(segment);
                }
            }

            return result;
        }

        /// <summary>Number of segments minus one (0 for a top-level group, -1 for no group).</summary>
        public static int Depth(string? path) => Split(path).Count - 1;

        /// <summary>The normalized path of the first <paramref name="count"/> segments.</summary>
        public static string Join(List<string> segments, int count)
        {
            return string.Join("/", segments.GetRange(0, count));
        }
    }
}
