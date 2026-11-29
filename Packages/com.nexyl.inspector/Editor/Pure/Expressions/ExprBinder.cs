using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// Binds a syntax tree to the members of an inspected type and type-checks it (D-062 2.–3.). Member paths are
    /// resolved by an <see cref="IExpressionResolver"/>; an enum literal ("Mode.Fast") is resolved within the enum type
    /// of the other operand, never by looking a type up by name. Errors are NXL2009 (binding), with a column.
    /// </summary>
    internal sealed class ExprBinder
    {
        private readonly string _text;
        private readonly IExpressionResolver _resolver;
        private readonly List<ExprNode> _nodes = new List<ExprNode>();
        private ExprError? _error;

        private ExprBinder(string text, IExpressionResolver resolver)
        {
            _text = text;
            _resolver = resolver;
        }

        /// <summary>Parses and binds <paramref name="text"/>; returns null and an error when it cannot be used.</summary>
        public static CompiledExpression? Compile(string text, IExpressionResolver resolver, out ExprError? error)
        {
            var syntax = ExprParser.Parse(text, out error);
            if (syntax == null)
            {
                return null;
            }

            var binder = new ExprBinder(text, resolver);
            var root = binder.Bind(syntax);
            if (root.Index >= 0 && root.Type != ExprType.Bool)
            {
                binder.Fail(syntax.Column, "The expression '" + text + "' is a " + Name(root.Type) + ", not a bool; compare it, for example with '== true' or '!= null'.");
            }

            error = binder._error;
            return error == null ? new CompiledExpression(text, binder._nodes.ToArray(), root.Index) : null;
        }

        private Bound Bind(ExprSyntax syntax)
        {
            switch (syntax.Kind)
            {
                case ExprSyntaxKind.Literal:
                    return Add(new ExprNode { Kind = ExprSyntaxKind.Literal, Left = -1, Right = -1, Constant = syntax.Literal }, TypeOf(syntax.Literal), null);
                case ExprSyntaxKind.Path:
                {
                    if (!_resolver.TryResolve(syntax.Segments, out var slot, out var type, out var enumKey, out var reason))
                    {
                        return Fail(syntax.Column, Unresolved(syntax, reason));
                    }

                    return Add(new ExprNode { Kind = ExprSyntaxKind.Path, Left = -1, Right = -1, Slot = slot }, type, enumKey);
                }

                case ExprSyntaxKind.Not:
                {
                    var operand = Bind(syntax.Left!);
                    if (operand.Index < 0)
                    {
                        return operand;
                    }

                    if (operand.Type != ExprType.Bool)
                    {
                        return Fail(syntax.Column, "'!' needs a bool at column " + ExprLexer.Column(syntax.Column) + " in '" + _text + "', found a " + Name(operand.Type) + ".");
                    }

                    return Add(new ExprNode { Kind = ExprSyntaxKind.Not, Left = operand.Index, Right = -1 }, ExprType.Bool, null);
                }

                case ExprSyntaxKind.And:
                case ExprSyntaxKind.Or:
                {
                    var left = Bind(syntax.Left!);
                    var right = left.Index < 0 ? left : Bind(syntax.Right!);
                    if (right.Index < 0)
                    {
                        return right;
                    }

                    var symbol = syntax.Kind == ExprSyntaxKind.And ? "&&" : "||";
                    if (left.Type != ExprType.Bool || right.Type != ExprType.Bool)
                    {
                        var bad = left.Type != ExprType.Bool ? syntax.Left! : syntax.Right!;
                        return Fail(bad.Column, "'" + symbol + "' needs bool operands; the part at column " + ExprLexer.Column(bad.Column) + " in '" + _text + "' is a "
                                                + Name(left.Type != ExprType.Bool ? left.Type : right.Type) + ".");
                    }

                    return Add(new ExprNode { Kind = syntax.Kind, Left = left.Index, Right = right.Index }, ExprType.Bool, null);
                }

                default:
                    return BindCompare(syntax);
            }
        }

        private Bound BindCompare(ExprSyntax syntax)
        {
            var leftSyntax = syntax.Left!;
            var rightSyntax = syntax.Right!;
            var left = TryBindOperand(leftSyntax, out var leftReason);
            var right = TryBindOperand(rightSyntax, out var rightReason);

            // An unresolved path next to an enum is tried as an enum literal of that enum type.
            if (left.Index < 0 && right.Index >= 0 && right.Type == ExprType.Enum)
            {
                left = EnumLiteral(leftSyntax, right.EnumKey);
            }
            else if (right.Index < 0 && left.Index >= 0 && left.Type == ExprType.Enum)
            {
                right = EnumLiteral(rightSyntax, left.EnumKey);
            }

            if (_error != null)
            {
                return Bound.None;
            }

            if (left.Index < 0)
            {
                return Fail(leftSyntax.Column, leftReason ?? Unresolved(leftSyntax, null));
            }

            if (right.Index < 0)
            {
                return Fail(rightSyntax.Column, rightReason ?? Unresolved(rightSyntax, null));
            }

            var mode = CompareMode(syntax, left, right);
            if (_error != null)
            {
                return Bound.None;
            }

            return Add(new ExprNode { Kind = ExprSyntaxKind.Compare, Left = left.Index, Right = right.Index, Op = syntax.Op, CompareAs = mode }, ExprType.Bool, null);
        }

        // Binds an operand; an unresolved path is not an error yet (it may be an enum literal), only its reason is kept.
        private Bound TryBindOperand(ExprSyntax syntax, out string? reason)
        {
            reason = null;
            if (syntax.Kind != ExprSyntaxKind.Path)
            {
                return Bind(syntax);
            }

            if (!_resolver.TryResolve(syntax.Segments, out var slot, out var type, out var enumKey, out var why))
            {
                reason = Unresolved(syntax, why);
                return Bound.None;
            }

            return Add(new ExprNode { Kind = ExprSyntaxKind.Path, Left = -1, Right = -1, Slot = slot }, type, enumKey);
        }

        private Bound EnumLiteral(ExprSyntax syntax, string? enumKey)
        {
            if (syntax.Kind != ExprSyntaxKind.Path || enumKey == null || syntax.Segments.Count < 2
                || !_resolver.TryResolveEnumLiteral(enumKey, syntax.Segments, out var value))
            {
                return Bound.None;
            }

            return Add(new ExprNode { Kind = ExprSyntaxKind.Literal, Left = -1, Right = -1, Constant = ExprValue.FromEnum(value) }, ExprType.Enum, enumKey);
        }

        private ExprType CompareMode(ExprSyntax syntax, Bound left, Bound right)
        {
            var ordering = syntax.Op != ExprCompareOp.Equal && syntax.Op != ExprCompareOp.NotEqual;
            var l = left.Type;
            var r = right.Type;
            if (l == ExprType.Number && r == ExprType.Number)
            {
                return ExprType.Number;
            }

            if (ordering)
            {
                Fail(syntax.Column, "Only numbers can be ordered with '" + ExprToken.Symbol(OpToken(syntax.Op)) + "' at column " + ExprLexer.Column(syntax.Column) + " in '" + _text
                                    + "'; found a " + Name(l) + " and a " + Name(r) + ".");
                return ExprType.Null;
            }

            if (l == r && l != ExprType.Object && l != ExprType.Enum)
            {
                return l;
            }

            if (l == ExprType.Enum && r == ExprType.Enum)
            {
                if (left.EnumKey == right.EnumKey)
                {
                    return ExprType.Enum;
                }

                Fail(syntax.Column, "The two sides at column " + ExprLexer.Column(syntax.Column) + " in '" + _text + "' are different enum types.");
                return ExprType.Null;
            }

            if ((l == ExprType.String && r == ExprType.Null) || (l == ExprType.Null && r == ExprType.String))
            {
                return ExprType.String;
            }

            if ((l == ExprType.Object && r == ExprType.Null) || (l == ExprType.Null && r == ExprType.Object))
            {
                return ExprType.Object;
            }

            var hint = l == ExprType.Object || r == ExprType.Object ? " An object can only be compared with null." : string.Empty;
            Fail(syntax.Column, "Cannot compare a " + Name(l) + " with a " + Name(r) + " at column " + ExprLexer.Column(syntax.Column) + " in '" + _text + "'." + hint);
            return ExprType.Null;
        }

        private string Unresolved(ExprSyntax syntax, string? reason)
        {
            return "'" + syntax.PathText + "' at column " + ExprLexer.Column(syntax.Column) + " in '" + _text + "' "
                   + (reason ?? "is not a field, property or parameterless method of the inspected object.");
        }

        private Bound Add(ExprNode node, ExprType type, string? enumKey)
        {
            _nodes.Add(node);
            return new Bound(_nodes.Count - 1, type, enumKey);
        }

        private Bound Fail(int column, string message)
        {
            if (_error == null)
            {
                _error = new ExprError(false, column, message);
            }

            return Bound.None;
        }

        private static ExprType TypeOf(ExprValue value)
        {
            switch (value.Kind)
            {
                case ExprValueKind.Bool: return ExprType.Bool;
                case ExprValueKind.Number: return ExprType.Number;
                case ExprValueKind.String: return ExprType.String;
                default: return ExprType.Null;
            }
        }

        private static ExprTokenKind OpToken(ExprCompareOp op)
        {
            switch (op)
            {
                case ExprCompareOp.Less: return ExprTokenKind.Less;
                case ExprCompareOp.LessOrEqual: return ExprTokenKind.LessOrEqual;
                case ExprCompareOp.Greater: return ExprTokenKind.Greater;
                default: return ExprTokenKind.GreaterOrEqual;
            }
        }

        internal static string Name(ExprType type)
        {
            switch (type)
            {
                case ExprType.Bool: return "bool";
                case ExprType.Number: return "number";
                case ExprType.Enum: return "enum";
                case ExprType.String: return "string";
                case ExprType.Object: return "object reference";
                default: return "null";
            }
        }

        private readonly struct Bound
        {
            public Bound(int index, ExprType type, string? enumKey)
            {
                Index = index;
                Type = type;
                EnumKey = enumKey;
            }

            public static Bound None => new Bound(-1, ExprType.Null, null);

            public int Index { get; }

            public ExprType Type { get; }

            public string? EnumKey { get; }
        }
    }
}
