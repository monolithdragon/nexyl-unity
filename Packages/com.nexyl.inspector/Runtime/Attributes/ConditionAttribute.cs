namespace Nexyl.Inspector
{
    /// <summary>
    /// Base class of the attributes that depend on a condition: the name of a bool field, property or parameterless
    /// method of the same object, or an expression that starts with <c>@</c>, for example
    /// <c>"@_health &gt; 0 &amp;&amp; _mode == Mode.Fast"</c> (members, literals, <c>! &amp;&amp; || == != &lt; &lt;= &gt; &gt;=</c>).
    /// </summary>
    public abstract class ConditionAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="condition">A bool member name, or an expression starting with '@', evaluated on every inspected object.</param>
        protected ConditionAttribute(string condition)
        {
            Condition = condition;
        }

        /// <summary>A bool member name, or an expression starting with '@', evaluated on every inspected object.</summary>
        public string Condition { get; }
    }
}
