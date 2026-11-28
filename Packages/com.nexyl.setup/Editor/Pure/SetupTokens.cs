using System;
using System.Collections.Generic;
using System.Text;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// Token replacement for profile text (ARCHITECTURE.md 8.6 T3: templates use token replacement only, no code).
    /// A token is <c>{{NAME}}</c>; an unknown token stays as it is.
    /// </summary>
    public static class SetupTokens
    {
        /// <summary>Token for the project namespace, for example <c>MyGame</c>.</summary>
        public const string ProjectNamespace = "PROJECT_NAMESPACE";

        /// <summary>Token for the project folder name.</summary>
        public const string ProjectName = "PROJECT_NAME";

        /// <summary>Replaces every known <c>{{NAME}}</c> token.</summary>
        /// <param name="text">The text.</param>
        /// <param name="tokens">Token values by name.</param>
        /// <returns>The text with tokens replaced.</returns>
        public static string Apply(string text, IReadOnlyDictionary<string, string> tokens)
        {
            if (text.IndexOf("{{", StringComparison.Ordinal) < 0)
            {
                return text;
            }

            var builder = new StringBuilder(text.Length + 16);
            var index = 0;
            while (index < text.Length)
            {
                var start = text.IndexOf("{{", index, StringComparison.Ordinal);
                var end = start < 0 ? -1 : text.IndexOf("}}", start + 2, StringComparison.Ordinal);
                if (start < 0 || end < 0)
                {
                    builder.Append(text, index, text.Length - index);
                    break;
                }

                builder.Append(text, index, start - index);
                var name = text.Substring(start + 2, end - start - 2);
                if (tokens.TryGetValue(name, out var value))
                {
                    builder.Append(value);
                }
                else
                {
                    builder.Append(text, start, end + 2 - start);
                }

                index = end + 2;
            }

            return builder.ToString();
        }

        /// <summary>
        /// Turns a project folder name into a C# namespace: letters and digits are kept, every word starts with a
        /// capital, and a leading digit gets an underscore. <c>my-game 2</c> becomes <c>MyGame2</c>.
        /// </summary>
        /// <param name="projectName">The project folder name.</param>
        /// <returns>A valid namespace identifier; <c>Game</c> when nothing is left.</returns>
        public static string ToNamespace(string projectName)
        {
            var builder = new StringBuilder(projectName.Length);
            var upperNext = true;
            for (var i = 0; i < projectName.Length; i++)
            {
                var c = projectName[i];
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
                return "Game";
            }

            if (builder[0] >= '0' && builder[0] <= '9')
            {
                builder.Insert(0, '_');
            }

            return builder.ToString();
        }

        /// <summary>Creates the standard token set for a project.</summary>
        /// <param name="projectName">The project folder name.</param>
        /// <returns>The tokens.</returns>
        public static IReadOnlyDictionary<string, string> ForProject(string projectName) =>
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { ProjectName, projectName },
                { ProjectNamespace, ToNamespace(projectName) },
            };
    }
}
