namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>Kinds of syntax nodes produced by <see cref="ExprParser"/>.</summary>
    internal enum ExprSyntaxKind
    {
        Literal = 0,
        Path,
        Not,
        And,
        Or,
        Compare,
    }
}
