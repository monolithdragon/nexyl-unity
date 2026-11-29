namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>The static type of an expression part, known after binding (D-062 3.).</summary>
    internal enum ExprType
    {
        Bool = 0,
        Number,
        Enum,
        String,
        Object,
        Null,
    }
}
