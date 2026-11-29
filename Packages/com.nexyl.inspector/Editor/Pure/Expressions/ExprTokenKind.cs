namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>Token kinds of the expression language (D-062 1.).</summary>
    internal enum ExprTokenKind
    {
        End = 0,
        Identifier,
        Number,
        String,
        True,
        False,
        Null,
        Not,
        AndAnd,
        OrOr,
        Equal,
        NotEqual,
        Less,
        LessOrEqual,
        Greater,
        GreaterOrEqual,
        OpenParen,
        CloseParen,
        Dot,
    }
}
