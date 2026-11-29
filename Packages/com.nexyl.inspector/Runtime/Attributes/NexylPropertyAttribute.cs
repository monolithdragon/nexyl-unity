using UnityEngine;

namespace Nexyl.Inspector
{
    /// <summary>
    /// Base class of every field-level Nexyl inspector attribute. It derives from <see cref="PropertyAttribute"/>, so the
    /// Nexyl property drawer also handles the field when another inspector draws the object (D-058, level 3).
    /// The attribute applies to a list or array field as a whole, not to its elements.
    /// </summary>
    public abstract class NexylPropertyAttribute : PropertyAttribute
    {
        /// <summary>Creates the attribute; it applies to collections as a whole.</summary>
        protected NexylPropertyAttribute()
            : base(true)
        {
        }
    }
}
