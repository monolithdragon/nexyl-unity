using System;
using System.Globalization;
using System.Text;

namespace Nexyl.Core.Diagnostics
{
    /// <summary>
    /// An expected problem, reported as data instead of an exception (ARCHITECTURE.md 8.2, DATA_DICTIONARY 3.1).
    /// </summary>
    public sealed class Diagnostic
    {
        /// <summary>Creates a diagnostic.</summary>
        /// <param name="code">The <c>NXL####</c> code from the owning package's range.</param>
        /// <param name="severity">The severity.</param>
        /// <param name="message">One English sentence that also names the fix.</param>
        /// <param name="helpAnchor">Anchor in the package's <c>Documentation~</c>, for example <c>lifecycle#nxl0101</c>.</param>
        /// <param name="location">Optional location.</param>
        /// <exception cref="ArgumentException">The code is not a valid <c>NXL####</c> code, or a text argument is empty.</exception>
        public Diagnostic(string code, Severity severity, string message, string helpAnchor, DiagnosticLocation? location = null)
        {
            if (!DiagnosticCodes.IsValid(code))
            {
                throw new ArgumentException("Diagnostic code must be NXL followed by four digits: " + code, nameof(code));
            }

            if (string.IsNullOrEmpty(message))
            {
                throw new ArgumentException("Diagnostic message must not be empty.", nameof(message));
            }

            if (string.IsNullOrEmpty(helpAnchor))
            {
                throw new ArgumentException("Diagnostic help anchor must not be empty.", nameof(helpAnchor));
            }

            Code = code;
            Severity = severity;
            Message = message;
            HelpAnchor = helpAnchor;
            Location = location;
        }

        /// <summary>The <c>NXL####</c> code.</summary>
        public string Code { get; }

        /// <summary>The severity.</summary>
        public Severity Severity { get; }

        /// <summary>The message.</summary>
        public string Message { get; }

        /// <summary>The documentation anchor.</summary>
        public string HelpAnchor { get; }

        /// <summary>The location, or null.</summary>
        public DiagnosticLocation? Location { get; }

        /// <summary>
        /// Formats the diagnostic on one line, for example
        /// <c>NXL0101 Error: Message. [Assets/a.prefab | Root/Child | m_Field | File.cs:12] (help: lifecycle#nxl0101)</c>.
        /// </summary>
        /// <returns>The formatted diagnostic.</returns>
        public override string ToString()
        {
            var sb = new StringBuilder(96);
            sb.Append(Code).Append(' ').Append(SeverityName(Severity)).Append(": ").Append(Message);
            var location = Location;
            if (location != null && !location.IsEmpty)
            {
                sb.Append(" [");
                var first = true;
                AppendPart(sb, location.AssetPath ?? location.AssetGuid, ref first);
                AppendPart(sb, location.ObjectPath, ref first);
                AppendPart(sb, location.PropertyPath, ref first);
                if (location.File != null)
                {
                    var file = location.Line > 0
                        ? location.File + ":" + location.Line.ToString(CultureInfo.InvariantCulture)
                        : location.File;
                    AppendPart(sb, file, ref first);
                }

                sb.Append(']');
            }

            sb.Append(" (help: ").Append(HelpAnchor).Append(')');
            return sb.ToString();
        }

        private static string SeverityName(Severity severity)
        {
            switch (severity)
            {
                case Severity.Info: return "Info";
                case Severity.Warning: return "Warning";
                case Severity.Error: return "Error";
                default: return severity.ToString();
            }
        }

        private static void AppendPart(StringBuilder sb, string? part, ref bool first)
        {
            if (part == null)
            {
                return;
            }

            if (!first)
            {
                sb.Append(" | ");
            }

            sb.Append(part);
            first = false;
        }
    }
}
