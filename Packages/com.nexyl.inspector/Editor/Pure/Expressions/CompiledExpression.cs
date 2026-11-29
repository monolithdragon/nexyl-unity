using System;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// A bound, type-checked expression (D-062 5.): a node array evaluated recursively with short-circuit logic.
    /// Evaluation does not allocate and does not use reflection; members are read through <see cref="IExpressionReader"/>.
    /// A missing member value makes the result unknown, except where '&amp;&amp;' or '||' already decide it.
    /// </summary>
    internal sealed class CompiledExpression
    {
        private readonly ExprNode[] _nodes;
        private readonly int _root;

        internal CompiledExpression(string text, ExprNode[] nodes, int root)
        {
            Text = text;
            _nodes = nodes;
            _root = root;
        }

        /// <summary>The source text, including the '@'.</summary>
        public string Text { get; }

        internal int NodeCount => _nodes.Length;

        /// <summary>Evaluates on one object; false when the result is unknown (a member could not be read).</summary>
        public bool TryEvaluate(object target, IExpressionReader reader, out bool value)
        {
            var result = Evaluate(_root, target, reader);
            value = result.Kind == ExprValueKind.Bool && result.Bool;
            return result.Kind == ExprValueKind.Bool;
        }

        private ExprValue Evaluate(int index, object target, IExpressionReader reader)
        {
            var node = _nodes[index];
            switch (node.Kind)
            {
                case ExprSyntaxKind.Literal:
                    return node.Constant;
                case ExprSyntaxKind.Path:
                    return reader.Read(target, node.Slot);
                case ExprSyntaxKind.Not:
                {
                    var operand = Evaluate(node.Left, target, reader);
                    return operand.Kind == ExprValueKind.Bool ? ExprValue.FromBool(!operand.Bool) : ExprValue.Missing;
                }

                case ExprSyntaxKind.And:
                {
                    var left = Evaluate(node.Left, target, reader);
                    if (left.Kind == ExprValueKind.Bool && !left.Bool)
                    {
                        return left;
                    }

                    var right = Evaluate(node.Right, target, reader);
                    if (right.Kind == ExprValueKind.Bool && !right.Bool)
                    {
                        return right;
                    }

                    return left.Kind == ExprValueKind.Bool && right.Kind == ExprValueKind.Bool ? ExprValue.FromBool(true) : ExprValue.Missing;
                }

                case ExprSyntaxKind.Or:
                {
                    var left = Evaluate(node.Left, target, reader);
                    if (left.Kind == ExprValueKind.Bool && left.Bool)
                    {
                        return left;
                    }

                    var right = Evaluate(node.Right, target, reader);
                    if (right.Kind == ExprValueKind.Bool && right.Bool)
                    {
                        return right;
                    }

                    return left.Kind == ExprValueKind.Bool && right.Kind == ExprValueKind.Bool ? ExprValue.FromBool(false) : ExprValue.Missing;
                }

                default:
                    return Compare(node, Evaluate(node.Left, target, reader), Evaluate(node.Right, target, reader));
            }
        }

        private static ExprValue Compare(ExprNode node, ExprValue left, ExprValue right)
        {
            if (left.IsMissing || right.IsMissing)
            {
                return ExprValue.Missing;
            }

            bool equal;
            switch (node.CompareAs)
            {
                case ExprType.Number:
                    if (left.Kind != ExprValueKind.Number || right.Kind != ExprValueKind.Number)
                    {
                        return ExprValue.Missing;
                    }

                    return ExprValue.FromBool(Order(node.Op, left.Number, right.Number));
                case ExprType.Bool:
                    if (left.Kind != ExprValueKind.Bool || right.Kind != ExprValueKind.Bool)
                    {
                        return ExprValue.Missing;
                    }

                    equal = left.Bool == right.Bool;
                    break;
                case ExprType.Enum:
                    if (left.Kind != ExprValueKind.Enum || right.Kind != ExprValueKind.Enum)
                    {
                        return ExprValue.Missing;
                    }

                    equal = left.Enum == right.Enum;
                    break;
                case ExprType.String:
                    equal = string.Equals(left.String, right.String, StringComparison.Ordinal);
                    break;
                default:
                    // Object and Null: only (non-)null comparisons are bound.
                    equal = IsNull(left) == IsNull(right);
                    break;
            }

            return ExprValue.FromBool(node.Op == ExprCompareOp.NotEqual ? !equal : equal);
        }

        private static bool IsNull(ExprValue value) => value.Kind == ExprValueKind.Null || (value.Kind == ExprValueKind.Object && !value.Bool)
                                                       || (value.Kind == ExprValueKind.String && value.String == null);

        private static bool Order(ExprCompareOp op, double left, double right)
        {
            switch (op)
            {
                case ExprCompareOp.Equal: return left == right;
                case ExprCompareOp.NotEqual: return left != right;
                case ExprCompareOp.Less: return left < right;
                case ExprCompareOp.LessOrEqual: return left <= right;
                case ExprCompareOp.Greater: return left > right;
                default: return left >= right;
            }
        }
    }
}
