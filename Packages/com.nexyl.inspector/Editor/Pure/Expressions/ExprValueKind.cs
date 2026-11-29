namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>The run-time kind of an <see cref="ExprValue"/>.</summary>
    internal enum ExprValueKind
    {
        /// <summary>The value could not be read (for example a null object in the middle of a field chain).</summary>
        Missing = 0,
        Bool,
        Number,
        Enum,
        String,
        Object,
        Null,
    }
}
