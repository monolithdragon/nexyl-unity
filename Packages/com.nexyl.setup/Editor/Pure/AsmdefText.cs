using System.Collections.Generic;
using System.Text;

namespace Nexyl.Setup.Editor
{
    /// <summary>Writes assembly definition files in a stable, diff-friendly layout (LF, 2-space indent).</summary>
    public static class AsmdefText
    {
        /// <summary>Creates the content of an <c>.asmdef</c> file.</summary>
        /// <param name="name">Assembly name.</param>
        /// <param name="rootNamespace">Root namespace.</param>
        /// <param name="references">Referenced assembly names.</param>
        /// <param name="isEditor">True for an editor-only assembly.</param>
        /// <returns>The JSON text, ending with a newline.</returns>
        public static string Create(string name, string rootNamespace, IReadOnlyList<string> references, bool isEditor)
        {
            var builder = new StringBuilder(256);
            builder.Append("{\n");
            builder.Append("  \"name\": ").Append(Quote(name)).Append(",\n");
            builder.Append("  \"rootNamespace\": ").Append(Quote(rootNamespace)).Append(",\n");
            builder.Append("  \"references\": ").Append(Array(references)).Append(",\n");
            builder.Append("  \"includePlatforms\": ").Append(isEditor ? "[\n    \"Editor\"\n  ]" : "[]").Append(",\n");
            builder.Append("  \"excludePlatforms\": [],\n");
            builder.Append("  \"allowUnsafeCode\": false,\n");
            builder.Append("  \"overrideReferences\": false,\n");
            builder.Append("  \"precompiledReferences\": [],\n");
            builder.Append("  \"autoReferenced\": true,\n");
            builder.Append("  \"defineConstraints\": [],\n");
            builder.Append("  \"versionDefines\": [],\n");
            builder.Append("  \"noEngineReferences\": false\n");
            builder.Append("}\n");
            return builder.ToString();
        }

        private static string Array(IReadOnlyList<string> items)
        {
            if (items.Count == 0)
            {
                return "[]";
            }

            var builder = new StringBuilder("[\n");
            for (var i = 0; i < items.Count; i++)
            {
                builder.Append("    ").Append(Quote(items[i])).Append(i + 1 < items.Count ? ",\n" : "\n");
            }

            return builder.Append("  ]").ToString();
        }

        private static string Quote(string value) => "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
    }
}
