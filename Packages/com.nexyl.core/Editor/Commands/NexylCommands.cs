using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Logging;
using Unity.Profiling;
using UnityEditor;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Editor entry point of the command layer (FR-CORE-06): discovers every <see cref="INexylCommand"/> with
    /// <c>TypeCache</c> and runs commands from code, menus and the batchmode entry point.
    /// </summary>
    /// <remarks>The catalog is built on every call (TypeCache is cached by Unity), so there is no static state to reset.</remarks>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class NexylCommands
    {
        private static readonly ProfilerMarker RunMarker = new ProfilerMarker("Nexyl.Core.Commands.Run");

        /// <summary>Builds the catalog of all commands in the loaded assemblies. Rejected commands are logged as warnings.</summary>
        /// <returns>The catalog.</returns>
        public static CommandCatalog Discover()
        {
            var commands = new List<INexylCommand>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<INexylCommand>())
            {
                if (type.IsAbstract || type.IsInterface || type.ContainsGenericParameters || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                try
                {
                    if (Activator.CreateInstance(type) is INexylCommand command)
                    {
                        commands.Add(command);
                    }
                }
                catch (Exception exception)
                {
                    NexylLog.Warning(CommandRunner.LogCategory,
                        "Command type '{0}' could not be created. Give it a public parameterless constructor that does not throw.",
                        type.FullName ?? type.Name);
                    NexylLog.Debug(CommandRunner.LogCategory, "Construction failure: {0}", exception.Message);
                }
            }

            var catalog = new CommandCatalog(commands);
            for (var i = 0; i < catalog.Rejected.Count; i++)
            {
                NexylLog.Warning(CommandRunner.LogCategory, catalog.Rejected[i].ToString());
            }

            return catalog;
        }

        /// <summary>
        /// Runs a command without user interaction, as tests and AI agents do. A destructive command only plans
        /// unless <paramref name="arguments"/> contains <c>confirm=true</c>.
        /// </summary>
        /// <param name="id">The command identifier.</param>
        /// <param name="arguments">The arguments, or null.</param>
        /// <returns>The result.</returns>
        public static CommandResult Run(string id, CommandArguments? arguments = null)
        {
            using (RunMarker.Auto())
            {
                return Discover().Run(id, arguments);
            }
        }

        /// <summary>
        /// Runs a command for a person, for example from a menu: a destructive command first makes a dry-run, shows
        /// the plan in a dialog and only runs for real after confirmation. Problems go to the Console.
        /// </summary>
        /// <param name="id">The command identifier.</param>
        /// <param name="arguments">The arguments, or null.</param>
        /// <returns>The result of the last run.</returns>
        public static CommandResult RunInteractive(string id, CommandArguments? arguments = null) =>
            RunInteractive(id, arguments, ShowConfirmationDialog);

        internal static CommandResult RunInteractive(string id, CommandArguments? arguments, Func<string, string, bool> confirm)
        {
            using (RunMarker.Auto())
            {
                arguments ??= CommandArguments.Empty;
                var catalog = Discover();
                if (!catalog.TryGet(id, out var command) || command == null)
                {
                    return Report(CommandRunner.NotFound(id));
                }

                if (command.Kind == CommandKind.ReadOnly)
                {
                    return Report(CommandRunner.Run(command, arguments));
                }

                var plan = CommandRunner.Run(command, arguments.With(CommandArguments.Confirm, "false"));
                if (!plan.IsSuccess)
                {
                    return Report(plan);
                }

                var summary = plan.Data is IPlanSummary planSummary ? planSummary.Summarize() : "The command will change the project.";
                if (!confirm(command.Description, summary))
                {
                    return new CommandResult(id, plan.RunId, CommandStatus.Cancelled, true, plan.StartedUtc, plan.DurationMs,
                        plan.Data, plan.Diagnostics);
                }

                return Report(CommandRunner.Run(command, arguments.With(CommandArguments.Confirm, "true")));
            }
        }

        private static bool ShowConfirmationDialog(string title, string summary) =>
            EditorUtility.DisplayDialog(title, summary, "Apply", "Cancel");

        private static CommandResult Report(CommandResult result)
        {
            // Console only receives problems the user can fix (D-015); successful runs go to the file log.
            for (var i = 0; i < result.Diagnostics.Count; i++)
            {
                var diagnostic = result.Diagnostics[i];
                if (diagnostic.Severity == Severity.Error)
                {
                    NexylLog.Error(CommandRunner.LogCategory, diagnostic.ToString());
                }
                else if (diagnostic.Severity == Severity.Warning)
                {
                    NexylLog.Warning(CommandRunner.LogCategory, diagnostic.ToString());
                }
            }

            return result;
        }
    }
}
