using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>The state of one command run: arguments, dry-run flag and the diagnostics reported so far.</summary>
    public sealed class CommandContext
    {
        private readonly List<Diagnostic> _diagnostics = new List<Diagnostic>();

        /// <summary>Creates a context. <see cref="CommandRunner"/> does this; tests may create one directly.</summary>
        /// <param name="commandId">The command identifier.</param>
        /// <param name="runId">Unique identifier of the run.</param>
        /// <param name="arguments">The arguments.</param>
        /// <param name="isDryRun">True when the command must only plan.</param>
        public CommandContext(string commandId, string runId, CommandArguments arguments, bool isDryRun)
        {
            CommandId = commandId;
            RunId = runId;
            Arguments = arguments;
            IsDryRun = isDryRun;
        }

        /// <summary>The command identifier.</summary>
        public string CommandId { get; }

        /// <summary>Unique identifier of the run; log every write with it (ARCHITECTURE.md 8.6 T6).</summary>
        public string RunId { get; }

        /// <summary>The arguments.</summary>
        public CommandArguments Arguments { get; }

        /// <summary>True when the command must only plan and must not change anything (D-019).</summary>
        public bool IsDryRun { get; }

        /// <summary>True after <see cref="Cancel"/>.</summary>
        public bool IsCancelled { get; private set; }

        /// <summary>The diagnostics reported so far.</summary>
        public IReadOnlyList<Diagnostic> Diagnostics => _diagnostics;

        /// <summary>True when an error diagnostic was reported.</summary>
        public bool HasErrors
        {
            get
            {
                for (var i = 0; i < _diagnostics.Count; i++)
                {
                    if (_diagnostics[i].Severity == Severity.Error)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Reports a diagnostic. An error diagnostic makes the run fail.</summary>
        /// <param name="diagnostic">The diagnostic.</param>
        public void Report(Diagnostic diagnostic)
        {
            if (diagnostic == null)
            {
                throw new ArgumentNullException(nameof(diagnostic));
            }

            _diagnostics.Add(diagnostic);
        }

        /// <summary>Marks the run as cancelled, for example when the user declined a prompt.</summary>
        public void Cancel() => IsCancelled = true;

        /// <summary>Returns a string argument, or <paramref name="defaultValue"/> when it is absent.</summary>
        /// <param name="name">The argument name.</param>
        /// <param name="defaultValue">The default.</param>
        /// <returns>The value.</returns>
        public string? GetString(string name, string? defaultValue = null) =>
            Arguments.TryGet(name, out var value) ? value : defaultValue;

        /// <summary>Returns a required string argument. When it is missing or empty, reports NXL0402 and returns null.</summary>
        /// <param name="name">The argument name.</param>
        /// <returns>The value, or null.</returns>
        public string? RequireString(string name)
        {
            if (Arguments.TryGet(name, out var value) && !string.IsNullOrEmpty(value))
            {
                return value;
            }

            Report(new Diagnostic(DiagnosticCodes.InvalidCommandArgument, Severity.Error,
                "Command '" + CommandId + "' needs the argument '" + name + "'. Pass it as " + name + "=<value>.",
                "commands#nxl0402"));
            return null;
        }

        /// <summary>
        /// Returns a boolean argument (<c>true</c> or <c>false</c>, case-insensitive). An absent argument gives
        /// <paramref name="defaultValue"/>; any other value reports NXL0402 and gives the default.
        /// </summary>
        /// <param name="name">The argument name.</param>
        /// <param name="defaultValue">The default.</param>
        /// <returns>The value.</returns>
        public bool GetBool(string name, bool defaultValue)
        {
            if (!Arguments.TryGet(name, out var value))
            {
                return defaultValue;
            }

            if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Report(new Diagnostic(DiagnosticCodes.InvalidCommandArgument, Severity.Error,
                "Argument '" + name + "' of command '" + CommandId + "' must be true or false. Fix the value '" + value + "'.",
                "commands#nxl0402"));
            return defaultValue;
        }
    }
}
