using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// One node of the syntax tree (built once per expression text, so allocating here is fine). A path keeps its
    /// segments ("a.b" → ["a", "b"]); a literal keeps its value as an <see cref="ExprValue"/>.
    /// </summary>
    internal sealed class ExprSyntax
    {
        private ExprSyntax(ExprSyntaxKind kind, int column)
        {
            Kind = kind;
            Column = column;
        }

        public ExprSyntaxKind Kind { get; }

        /// <summary>1-based column of the node's first token, counting the '@'.</summary>
        public int Column { get; }

        public ExprSyntax? Left { get; private set; }

        public ExprSyntax? Right { get; private set; }

        public ExprCompareOp Op { get; private set; }

        public ExprValue Literal { get; private set; }

        public IReadOnlyList<string> Segments { get; private set; } = System.Array.Empty<string>();

        public string PathText => string.Join(".", Segments);

        public static ExprSyntax LiteralNode(int column, ExprValue value) => new ExprSyntax(ExprSyntaxKind.Literal, column) { Literal = value };

        public static ExprSyntax PathNode(int column, IReadOnlyList<string> segments) => new ExprSyntax(ExprSyntaxKind.Path, column) { Segments = segments };

        public static ExprSyntax NotNode(int column, ExprSyntax operand) => new ExprSyntax(ExprSyntaxKind.Not, column) { Left = operand };

        public static ExprSyntax Binary(ExprSyntaxKind kind, ExprSyntax left, ExprSyntax right) => new ExprSyntax(kind, left.Column) { Left = left, Right = right };

        public static ExprSyntax CompareNode(ExprCompareOp op, ExprSyntax left, ExprSyntax right) =>
            new ExprSyntax(ExprSyntaxKind.Compare, left.Column) { Op = op, Left = left, Right = right };
    }
}
