namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Command identifiers: <c>&lt;namespace&gt;.&lt;group&gt;.&lt;verb&gt;</c> in snake_case, for example
    /// <c>nexyl.setup.apply</c> (DATA_DICTIONARY 2.). Nexyl's own commands use the <c>nexyl</c> namespace.
    /// </summary>
    public static class CommandIds
    {
        /// <summary>Maximum length of an identifier.</summary>
        public const int MaxLength = 96;

        /// <summary>
        /// Returns true if <paramref name="id"/> has exactly three dot-separated segments, and every segment starts
        /// with a lowercase ASCII letter followed by lowercase ASCII letters, digits or underscores.
        /// </summary>
        /// <param name="id">The identifier to check.</param>
        /// <returns>True for a valid identifier.</returns>
        public static bool IsValid(string? id)
        {
            if (id == null || id.Length == 0 || id.Length > MaxLength)
            {
                return false;
            }

            var segments = 1;
            var segmentStart = true;
            for (var i = 0; i < id.Length; i++)
            {
                var c = id[i];
                if (c == '.')
                {
                    if (segmentStart)
                    {
                        return false;
                    }

                    segments++;
                    segmentStart = true;
                    continue;
                }

                var isLetter = c >= 'a' && c <= 'z';
                if (segmentStart && !isLetter)
                {
                    return false;
                }

                if (!isLetter && !(c >= '0' && c <= '9') && c != '_')
                {
                    return false;
                }

                segmentStart = false;
            }

            return segments == 3 && !segmentStart;
        }
    }
}
