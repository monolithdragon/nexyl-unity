using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// Recursive-descent parser of the expression grammar (D-062 1.). Enforces the size limits of
    /// <see cref="ExprLimits"/>; never throws on user input. The first error stops parsing.
    /// </summary>
    internal sealed class ExprParser
    {
        private readonly string _text;
        private readonly List<ExprToken> _tokens;
        private int _position;
        private int _nodes;
        private int _depth;
        private ExprError? _error;

        private ExprParser(string text, List<ExprToken> tokens)
        {
            _text = text;
            _tokens = tokens;
        }

        /// <summary>Parses <paramref name="text"/> ("@..."); returns null and an error when it is not valid.</summary>
        public static ExprSyntax? Parse(string text, out ExprError? error)
        {
            if (text.Length == 0 || text[0] != '@')
            {
                error = new ExprError(true, 1, "An expression must start with '@'.");
                return null;
            }

            if (text.Length - 1 > ExprLimits.MaxLength)
            {
                error = new ExprError(true, ExprLimits.MaxLength + 2,
                    "The expression is longer than " + ExprLexer.Column(ExprLimits.MaxLength) + " characters; move part of it into a bool member.");
                return null;
            }

            var tokens = new List<ExprToken>();
            if (!ExprLexer.TryTokenize(text, tokens, out error))
            {
                return null;
            }

            var parser = new ExprParser(text, tokens);
            var root = parser.ParseOr();
            if (root != null && parser.Current.Kind != ExprTokenKind.End)
            {
                parser.Fail(parser.Current.Column, "Unexpected " + parser.Current.Display() + " at column " + ExprLexer.Column(parser.Current.Column) + " in '" + text + "'.");
                root = null;
            }

            error = parser._error;
            return error == null ? root : null;
        }

        private ExprToken Current => _tokens[_position];

        private ExprSyntax? ParseOr()
        {
            var left = ParseAnd();
            while (left != null && Current.Kind == ExprTokenKind.OrOr)
            {
                _position++;
                var right = ParseAnd();
                left = right == null ? null : Node(ExprSyntax.Binary(ExprSyntaxKind.Or, left, right));
            }

            return left;
        }

        private ExprSyntax? ParseAnd()
        {
            var left = ParseUnary();
            while (left != null && Current.Kind == ExprTokenKind.AndAnd)
            {
                _position++;
                var right = ParseUnary();
                left = right == null ? null : Node(ExprSyntax.Binary(ExprSyntaxKind.And, left, right));
            }

            return left;
        }

        private ExprSyntax? ParseUnary()
        {
            if (Current.Kind != ExprTokenKind.Not)
            {
                return ParseComparison();
            }

            var column = Current.Column;
            _position++;
            if (!Enter(column))
            {
                return null;
            }

            var operand = ParseUnary();
            _depth--;
            return operand == null ? null : Node(ExprSyntax.NotNode(column, operand));
        }

        private ExprSyntax? ParseComparison()
        {
            var left = ParsePrimary();
            if (left == null || !TryCompareOp(Current.Kind, out var op))
            {
                return left;
            }

            _position++;
            var right = ParsePrimary();
            if (right == null)
            {
                return null;
            }

            if (TryCompareOp(Current.Kind, out _))
            {
                return Fail(Current.Column, "Comparisons cannot be chained (column " + ExprLexer.Column(Current.Column) + " in '" + _text + "'); combine them with '&&'.");
            }

            return Node(ExprSyntax.CompareNode(op, left, right));
        }

        private ExprSyntax? ParsePrimary()
        {
            var token = Current;
            switch (token.Kind)
            {
                case ExprTokenKind.True:
                    _position++;
                    return Node(ExprSyntax.LiteralNode(token.Column, ExprValue.FromBool(true)));
                case ExprTokenKind.False:
                    _position++;
                    return Node(ExprSyntax.LiteralNode(token.Column, ExprValue.FromBool(false)));
                case ExprTokenKind.Null:
                    _position++;
                    return Node(ExprSyntax.LiteralNode(token.Column, ExprValue.Null));
                case ExprTokenKind.Number:
                    _position++;
                    return Node(ExprSyntax.LiteralNode(token.Column, ExprValue.FromNumber(token.Number)));
                case ExprTokenKind.String:
                    _position++;
                    return Node(ExprSyntax.LiteralNode(token.Column, ExprValue.FromString(token.Text)));
                case ExprTokenKind.Identifier:
                    return ParsePath();
                case ExprTokenKind.OpenParen:
                {
                    _position++;
                    if (!Enter(token.Column))
                    {
                        return null;
                    }

                    var inner = ParseOr();
                    _depth--;
                    if (inner == null)
                    {
                        return null;
                    }

                    if (Current.Kind != ExprTokenKind.CloseParen)
                    {
                        return Fail(Current.Column, "Expected ')' at column " + ExprLexer.Column(Current.Column) + " in '" + _text + "'.");
                    }

                    _position++;
                    return inner;
                }

                default:
                    return Fail(token.Column, "Expected a member, a literal or '(' at column " + ExprLexer.Column(token.Column) + " in '" + _text + "', found " + token.Display() + ".");
            }
        }

        private ExprSyntax? ParsePath()
        {
            var column = Current.Column;
            var segments = new List<string> { Current.Text ?? string.Empty };
            _position++;
            while (Current.Kind == ExprTokenKind.Dot)
            {
                _position++;
                if (Current.Kind != ExprTokenKind.Identifier)
                {
                    return Fail(Current.Column, "Expected a member name after '.' at column " + ExprLexer.Column(Current.Column) + " in '" + _text + "'.");
                }

                segments.Add(Current.Text ?? string.Empty);
                _position++;
                if (segments.Count > ExprLimits.MaxPathSegments)
                {
                    return Fail(column, "The member path at column " + ExprLexer.Column(column) + " has more than " + ExprLexer.Column(ExprLimits.MaxPathSegments) + " parts.");
                }
            }

            if (Current.Kind == ExprTokenKind.OpenParen)
            {
                return Fail(Current.Column, "Method calls with '(' are not supported (column " + ExprLexer.Column(Current.Column) + " in '" + _text + "'); name a parameterless method without parentheses.");
            }

            return Node(ExprSyntax.PathNode(column, segments));
        }

        private bool Enter(int column)
        {
            _depth++;
            if (_depth <= ExprLimits.MaxDepth)
            {
                return true;
            }

            Fail(column, "The expression is nested deeper than " + ExprLexer.Column(ExprLimits.MaxDepth) + " levels at column " + ExprLexer.Column(column) + "; simplify it.");
            return false;
        }

        private ExprSyntax? Node(ExprSyntax node)
        {
            _nodes++;
            if (_nodes <= ExprLimits.MaxNodes)
            {
                return node;
            }

            return Fail(node.Column, "The expression has more than " + ExprLexer.Column(ExprLimits.MaxNodes) + " parts; move part of it into a bool member.");
        }

        private ExprSyntax? Fail(int column, string message)
        {
            if (_error == null)
            {
                _error = new ExprError(true, column, message);
            }

            return null;
        }

        private static bool TryCompareOp(ExprTokenKind kind, out ExprCompareOp op)
        {
            switch (kind)
            {
                case ExprTokenKind.Equal: op = ExprCompareOp.Equal; return true;
                case ExprTokenKind.NotEqual: op = ExprCompareOp.NotEqual; return true;
                case ExprTokenKind.Less: op = ExprCompareOp.Less; return true;
                case ExprTokenKind.LessOrEqual: op = ExprCompareOp.LessOrEqual; return true;
                case ExprTokenKind.Greater: op = ExprCompareOp.Greater; return true;
                case ExprTokenKind.GreaterOrEqual: op = ExprCompareOp.GreaterOrEqual; return true;
                default: op = ExprCompareOp.Equal; return false;
            }
        }
    }
}
