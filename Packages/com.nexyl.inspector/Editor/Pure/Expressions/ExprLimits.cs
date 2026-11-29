namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>Hard limits of the expression language (D-062 4.). Exceeding one is a syntax error, never an exception.</summary>
    internal static class ExprLimits
    {
        /// <summary>Maximum length of the expression after the '@' prefix.</summary>
        public const int MaxLength = 256;

        /// <summary>Maximum number of syntax nodes.</summary>
        public const int MaxNodes = 64;

        /// <summary>Maximum nesting of parentheses and '!' operators.</summary>
        public const int MaxDepth = 16;

        /// <summary>Maximum number of segments in a member path ("a.b.c").</summary>
        public const int MaxPathSegments = 8;
    }
}
