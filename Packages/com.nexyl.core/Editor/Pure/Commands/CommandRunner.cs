using System;
using System.Diagnostics;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Logging;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Runs one command (ARCHITECTURE.md 7.3): decides dry-run, calls the command, catches its exceptions and builds
    /// the <see cref="CommandResult"/>. A destructive command is a dry-run unless <c>confirm=true</c> is given (D-019).
    /// </summary>
    public static class CommandRunner
    {
        /// <summary>Log category of the command layer.</summary>
        public const string LogCategory = "Nexyl.Core.Commands";

        /// <summary>Runs a command.</summary>
        /// <param name="command">The command.</param>
        /// <param name="arguments">The arguments, or null for none.</param>
        /// <param name="utcNow">Clock for the start time; null uses the system clock.</param>
        /// <param name="runId">Run identifier; null creates a new one.</param>
        /// <returns>The result. The method does not throw for failures of the command itself.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="command"/> is null.</exception>
        public static CommandResult Run(INexylCommand command, CommandArguments? arguments = null,
            Func<DateTime>? utcNow = null, string? runId = null)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            arguments ??= CommandArguments.Empty;
            runId ??= NewRunId();
            var started = utcNow != null ? utcNow() : DateTime.UtcNow;
            var watch = Stopwatch.StartNew();
            var id = command.Id;
            var isDryRun = IsDryRun(command.Kind, arguments);
            var context = new CommandContext(id, runId, arguments, isDryRun);

            IJsonWritable? data = null;
            if (!CommandIds.IsValid(id))
            {
                context.Report(InvalidDefinition(id, command.GetType().FullName ?? command.GetType().Name));
            }
            else
            {
                try
                {
                    data = command.Execute(context);
                }
                catch (Exception exception)
                {
                    // Boundary of the command layer: never swallow silently (CODING_STANDARDS.md 9.).
                    var diagnostic = new Diagnostic(DiagnosticCodes.CommandThrew, Severity.Error,
                        "Command '" + id + "' threw " + exception.GetType().Name + ": " + exception.Message +
                        " Fix the command so that it reports a diagnostic instead of throwing.",
                        "commands#nxl0403");
                    context.Report(diagnostic);
                    NexylLog.Error(LogCategory, exception, diagnostic.ToString());
                    data = null;
                }
            }

            watch.Stop();
            var status = context.IsCancelled ? CommandStatus.Cancelled
                : context.HasErrors ? CommandStatus.Failed
                : isDryRun ? CommandStatus.PlannedOnly
                : CommandStatus.Succeeded;
            var result = new CommandResult(id, runId, status, isDryRun, started, watch.ElapsedMilliseconds, data,
                context.Diagnostics);
            NexylLog.Info(LogCategory, "Command {0} finished: {1}", id, CommandResult.StatusName(status));
            return result;
        }

        /// <summary>Builds the result for an identifier that no registered command has (NXL0401).</summary>
        /// <param name="commandId">The requested identifier.</param>
        /// <param name="utcNow">Clock; null uses the system clock.</param>
        /// <returns>A failed result.</returns>
        public static CommandResult NotFound(string commandId, Func<DateTime>? utcNow = null)
        {
            var diagnostic = new Diagnostic(DiagnosticCodes.CommandNotFound, Severity.Error,
                "No command with the identifier '" + commandId + "' exists. Run nexyl.core.list_commands to see the available commands.",
                "commands#nxl0401");
            return new CommandResult(commandId, NewRunId(), CommandStatus.Failed, false,
                utcNow != null ? utcNow() : DateTime.UtcNow, 0, null, new[] { diagnostic });
        }

        /// <summary>Builds the result for invalid command-line arguments (NXL0402).</summary>
        /// <param name="commandId">The requested identifier.</param>
        /// <param name="message">The message; one sentence that names the fix.</param>
        /// <param name="utcNow">Clock; null uses the system clock.</param>
        /// <returns>A failed result.</returns>
        public static CommandResult InvalidArguments(string commandId, string message, Func<DateTime>? utcNow = null)
        {
            var diagnostic = new Diagnostic(DiagnosticCodes.InvalidCommandArgument, Severity.Error, message, "commands#nxl0402");
            return new CommandResult(commandId, NewRunId(), CommandStatus.Failed, false,
                utcNow != null ? utcNow() : DateTime.UtcNow, 0, null, new[] { diagnostic });
        }

        /// <summary>Returns true when a command of <paramref name="kind"/> runs as a dry-run with these arguments.</summary>
        /// <param name="kind">The command kind.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns>True for a dry-run.</returns>
        public static bool IsDryRun(CommandKind kind, CommandArguments arguments) =>
            kind == CommandKind.Destructive && (!arguments.IsConfirmed || arguments.IsDryRunRequested);

        internal static Diagnostic InvalidDefinition(string? id, string typeName) =>
            new Diagnostic(DiagnosticCodes.InvalidCommandDefinition, Severity.Error,
                "Command type '" + typeName + "' has the invalid or duplicate identifier '" + id +
                "'. Use a unique <namespace>.<group>.<verb> identifier in snake_case.",
                "commands#nxl0404");

        private static string NewRunId() => Guid.NewGuid().ToString("N");
    }
}
