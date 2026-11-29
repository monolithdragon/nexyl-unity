namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>One token: its kind, its 1-based column (counting the '@'), and its text or number value.</summary>
    internal readonly struct ExprToken
    {
        public ExprToken(ExprTokenKind kind, int column, string? text, double number)
        {
            Kind = kind;
            Column = column;
            Text = text;
            Number = number;
        }

        public ExprTokenKind Kind { get; }

        public int Column { get; }

        /// <summary>The identifier name or the unescaped string literal.</summary>
        public string? Text { get; }

        public double Number { get; }

        /// <summary>How the token is shown in an error message.</summary>
        public string Display()
        {
            switch (Kind)
            {
                case ExprTokenKind.End: return "the end";
                case ExprTokenKind.Identifier: return "'" + Text + "'";
                case ExprTokenKind.Number: return "a number";
                case ExprTokenKind.String: return "a string";
                default: return "'" + Symbol(Kind) + "'";
            }
        }

        public static string Symbol(ExprTokenKind kind)
        {
            switch (kind)
            {
                case ExprTokenKind.True: return "true";
                case ExprTokenKind.False: return "false";
                case ExprTokenKind.Null: return "null";
                case ExprTokenKind.Not: return "!";
                case ExprTokenKind.AndAnd: return "&&";
                case ExprTokenKind.OrOr: return "||";
                case ExprTokenKind.Equal: return "==";
                case ExprTokenKind.NotEqual: return "!=";
                case ExprTokenKind.Less: return "<";
                case ExprTokenKind.LessOrEqual: return "<=";
                case ExprTokenKind.Greater: return ">";
                case ExprTokenKind.GreaterOrEqual: return ">=";
                case ExprTokenKind.OpenParen: return "(";
                case ExprTokenKind.CloseParen: return ")";
                case ExprTokenKind.Dot: return ".";
                default: return kind.ToString();
            }
        }
    }
}
