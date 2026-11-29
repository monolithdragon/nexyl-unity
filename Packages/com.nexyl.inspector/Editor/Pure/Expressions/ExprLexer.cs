using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// Splits an expression ("@..." text) into tokens (D-062 1.). Never throws on user input: an invalid character,
    /// an unterminated string or an out-of-range number is an <see cref="ExprError"/>.
    /// </summary>
    internal static class ExprLexer
    {
        /// <summary>Tokenizes <paramref name="text"/>, which starts with '@'. The last token is always <see cref="ExprTokenKind.End"/>.</summary>
        public static bool TryTokenize(string text, List<ExprToken> tokens, out ExprError? error)
        {
            error = null;
            var i = 1;
            while (true)
            {
                while (i < text.Length && char.IsWhiteSpace(text[i]))
                {
                    i++;
                }

                if (i >= text.Length)
                {
                    tokens.Add(new ExprToken(ExprTokenKind.End, i + 1, null, 0));
                    return true;
                }

                var c = text[i];
                var column = i + 1;
                if (char.IsLetter(c) || c == '_')
                {
                    var start = i;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                    {
                        i++;
                    }

                    var word = text.Substring(start, i - start);
                    tokens.Add(new ExprToken(KeywordOrIdentifier(word), column, word, 0));
                    continue;
                }

                if (char.IsDigit(c) || (c == '-' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
                {
                    if (!TryReadNumber(text, ref i, out var number, out error))
                    {
                        return false;
                    }

                    tokens.Add(new ExprToken(ExprTokenKind.Number, column, null, number));
                    continue;
                }

                if (c == '\'' || c == '"')
                {
                    if (!TryReadString(text, ref i, out var value, out error))
                    {
                        return false;
                    }

                    tokens.Add(new ExprToken(ExprTokenKind.String, column, value, 0));
                    continue;
                }

                var next = i + 1 < text.Length ? text[i + 1] : '\0';
                ExprTokenKind kind;
                var length = 1;
                switch (c)
                {
                    case '(': kind = ExprTokenKind.OpenParen; break;
                    case ')': kind = ExprTokenKind.CloseParen; break;
                    case '.': kind = ExprTokenKind.Dot; break;
                    case '!':
                        kind = next == '=' ? ExprTokenKind.NotEqual : ExprTokenKind.Not;
                        length = next == '=' ? 2 : 1;
                        break;
                    case '<':
                        kind = next == '=' ? ExprTokenKind.LessOrEqual : ExprTokenKind.Less;
                        length = next == '=' ? 2 : 1;
                        break;
                    case '>':
                        kind = next == '=' ? ExprTokenKind.GreaterOrEqual : ExprTokenKind.Greater;
                        length = next == '=' ? 2 : 1;
                        break;
                    case '=' when next == '=':
                        kind = ExprTokenKind.Equal;
                        length = 2;
                        break;
                    case '&' when next == '&':
                        kind = ExprTokenKind.AndAnd;
                        length = 2;
                        break;
                    case '|' when next == '|':
                        kind = ExprTokenKind.OrOr;
                        length = 2;
                        break;
                    default:
                        error = Unexpected(text, c, column);
                        return false;
                }

                tokens.Add(new ExprToken(kind, column, null, 0));
                i += length;
            }
        }

        private static ExprTokenKind KeywordOrIdentifier(string word)
        {
            switch (word)
            {
                case "true": return ExprTokenKind.True;
                case "false": return ExprTokenKind.False;
                case "null": return ExprTokenKind.Null;
                default: return ExprTokenKind.Identifier;
            }
        }

        private static ExprError Unexpected(string text, char c, int column)
        {
            string hint;
            switch (c)
            {
                case '=': hint = " Use '==' to compare."; break;
                case '&': hint = " Use '&&'."; break;
                case '|': hint = " Use '||'."; break;
                case '+':
                case '-':
                case '*':
                case '/':
                case '%':
                    hint = " Arithmetic is not supported; use a bool member instead.";
                    break;
                default: hint = string.Empty; break;
            }

            return new ExprError(true, column, "Unexpected character '" + c + "' at column " + Column(column) + " in '" + text + "'." + hint);
        }

        private static bool TryReadNumber(string text, ref int i, out double number, out ExprError? error)
        {
            error = null;
            var start = i;
            if (text[i] == '-')
            {
                i++;
            }

            SkipDigits(text, ref i);
            if (i + 1 < text.Length && text[i] == '.' && char.IsDigit(text[i + 1]))
            {
                i++;
                SkipDigits(text, ref i);
            }

            if (i < text.Length && (text[i] == 'e' || text[i] == 'E'))
            {
                var mark = i;
                i++;
                if (i < text.Length && (text[i] == '+' || text[i] == '-'))
                {
                    i++;
                }

                if (i >= text.Length || !char.IsDigit(text[i]))
                {
                    i = mark;
                }
                else
                {
                    SkipDigits(text, ref i);
                }
            }

            if (i < text.Length && (char.IsLetter(text[i]) || text[i] == '_'))
            {
                number = 0;
                error = new ExprError(true, start + 1, "Invalid number at column " + Column(start + 1) + " in '" + text + "'.");
                return false;
            }

            var literal = text.Substring(start, i - start);
            if (!double.TryParse(literal, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
                    CultureInfo.InvariantCulture, out number) || double.IsInfinity(number))
            {
                error = new ExprError(true, start + 1, "Number out of range at column " + Column(start + 1) + " in '" + text + "'.");
                return false;
            }

            return true;
        }

        private static void SkipDigits(string text, ref int i)
        {
            while (i < text.Length && char.IsDigit(text[i]))
            {
                i++;
            }
        }

        private static bool TryReadString(string text, ref int i, out string? value, out ExprError? error)
        {
            error = null;
            var quote = text[i];
            var start = i;
            var sb = new StringBuilder();
            i++;
            while (i < text.Length)
            {
                var c = text[i];
                if (c == quote)
                {
                    i++;
                    value = sb.ToString();
                    return true;
                }

                if (c == '\\')
                {
                    if (i + 1 >= text.Length)
                    {
                        break;
                    }

                    var escaped = text[i + 1];
                    switch (escaped)
                    {
                        case '\\': sb.Append('\\'); break;
                        case '\'': sb.Append('\''); break;
                        case '"': sb.Append('"'); break;
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        default:
                            value = null;
                            error = new ExprError(true, i + 1, "Unknown escape '\\" + escaped + "' at column " + Column(i + 1) + " in '" + text + "'.");
                            return false;
                    }

                    i += 2;
                    continue;
                }

                sb.Append(c);
                i++;
            }

            value = null;
            error = new ExprError(true, start + 1, "Unterminated string starting at column " + Column(start + 1) + " in '" + text + "'.");
            return false;
        }

        internal static string Column(int column) => column.ToString(CultureInfo.InvariantCulture);
    }
}
