namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>One node of a <see cref="CompiledExpression"/>: an array element, so evaluation does not allocate.</summary>
    internal struct ExprNode
    {
        public ExprSyntaxKind Kind;

        /// <summary>Index of the left (or only) child; -1 when none.</summary>
        public int Left;

        /// <summary>Index of the right child; -1 when none.</summary>
        public int Right;

        /// <summary>Member slot of a path node.</summary>
        public int Slot;

        public ExprCompareOp Op;

        /// <summary>How a comparison compares its operands (the bound type).</summary>
        public ExprType CompareAs;

        /// <summary>The value of a literal (or of an enum literal) node.</summary>
        public ExprValue Constant;
    }
}
