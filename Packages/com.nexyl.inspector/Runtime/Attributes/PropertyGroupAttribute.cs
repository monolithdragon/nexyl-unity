namespace Nexyl.Inspector
{
    /// <summary>
    /// Base class of the group attributes. Members with the same <see cref="GroupPath"/> are drawn together, at the
    /// position of the first member. A path with slashes (<c>"Movement/Speed"</c>) nests groups.
    /// </summary>
    public abstract class PropertyGroupAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="groupPath">Group path; the last segment is the group label.</param>
        protected PropertyGroupAttribute(string groupPath)
        {
            GroupPath = groupPath;
        }

        /// <summary>Group path; the last segment is the group label.</summary>
        public string GroupPath { get; }
    }
}
