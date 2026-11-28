using System.Text;

namespace Nexyl.Core.Editor.Text
{
    /// <summary>Turns free text (project, tag, layer and scene names) into C# identifiers for generated code.</summary>
    public static class Identifiers
    {
        /// <summary>
        /// Keeps ASCII letters and digits, starts every word with a capital and prefixes a leading digit with an
        /// underscore: <c>my-game 2</c> becomes <c>MyGame2</c>, <c>3d shooter</c> becomes <c>_3dShooter</c>.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="fallback">The result when no letter or digit is left.</param>
        /// <returns>A valid C# identifier (never a keyword, because keywords are lowercase).</returns>
        public static string ToPascal(string text, string fallback)
        {
            var builder = new StringBuilder(text.Length);
            var upperNext = true;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
                {
                    builder.Append(upperNext ? char.ToUpperInvariant(c) : c);
                    upperNext = false;
                }
                else
                {
                    upperNext = true;
                }
            }

            if (builder.Length == 0)
            {
                return fallback;
            }

            if (builder[0] >= '0' && builder[0] <= '9')
            {
                builder.Insert(0, '_');
            }

            return builder.ToString();
        }

        /// <summary>
        /// Returns true for a dotted C# namespace or a type name made of identifiers (<c>MyGame.Generated</c>):
        /// ASCII letters, digits and underscores, not starting with a digit.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>True when valid.</returns>
        public static bool IsQualifiedName(string? text)
        {
            if (text == null || text.Length == 0)
            {
                return false;
            }

            var start = true;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '.')
                {
                    if (start)
                    {
                        return false;
                    }

                    start = true;
                    continue;
                }

                var letter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';
                var digit = c >= '0' && c <= '9';
                if (!letter && !(digit && !start))
                {
                    return false;
                }

                start = false;
            }

            return !start;
        }
    }
}
