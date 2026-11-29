namespace Nexyl.Inspector
{
    /// <summary>
    /// Base class of the attributes that depend on a condition member: a serialized bool field, or a bool field,
    /// property or parameterless method of the same object. Expressions (<c>"@..."</c>) are not supported yet.
    /// </summary>
    public abstract class ConditionAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="condition">Name of the bool member that is evaluated on every inspected object.</param>
        protected ConditionAttribute(string condition)
        {
            Condition = condition;
        }

        /// <summary>Name of the bool member that is evaluated on every inspected object.</summary>
        public string Condition { get; }
    }
}
