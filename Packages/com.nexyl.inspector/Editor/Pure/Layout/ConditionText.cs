namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>Classifies the text of a condition or method reference (C1: member names only, FR-INS-07 is P07).</summary>
    internal static class ConditionText
    {
        public enum Kind
        {
            Empty = 0,
            Member,
            Expression,
            Invalid,
        }

        public static Kind Classify(string? text)
        {
            if (text == null || text.Trim().Length == 0)
            {
                return Kind.Empty;
            }

            if (text[0] == '@')
            {
                return Kind.Expression;
            }

            return IsIdentifier(text) ? Kind.Member : Kind.Invalid;
        }

        private static bool IsIdentifier(string text)
        {
            if (!(char.IsLetter(text[0]) || text[0] == '_'))
            {
                return false;
            }

            for (var i = 1; i < text.Length; i++)
            {
                if (!(char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
