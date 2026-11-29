namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// Why an expression cannot be used: a syntax error (NXL2008) or a binding error (NXL2009). <see cref="Column"/> is
    /// 1-based and counts the '@' prefix; the message is one English sentence and contains the column.
    /// </summary>
    internal sealed class ExprError
    {
        public ExprError(bool isSyntax, int column, string message)
        {
            IsSyntax = isSyntax;
            Column = column;
            Message = message;
        }

        /// <summary>True for a syntax error, false for a binding (member or type) error.</summary>
        public bool IsSyntax { get; }

        public int Column { get; }

        public string Message { get; }

        public override string ToString() => Message;
    }
}
