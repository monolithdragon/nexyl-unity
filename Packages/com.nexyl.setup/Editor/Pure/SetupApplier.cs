using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Logging;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// Applies a <see cref="SetupPlan"/> (ARCHITECTURE.md 7.4, FR-SET-03): every action is journaled before it runs,
    /// replaced files are backed up, and when an action fails, the completed actions are undone in reverse order.
    /// </summary>
    public static class SetupApplier
    {
        /// <summary>Log category of the setup package.</summary>
        public const string LogCategory = "Nexyl.Setup";

        /// <summary>Applies the plan.</summary>
        /// <param name="plan">A plan without errors.</param>
        /// <param name="state">Read access, used to capture previous file contents and setting values.</param>
        /// <param name="writer">Write access.</param>
        /// <param name="runId">The run identifier, used for the backup folder and the log.</param>
        /// <returns>The report; on failure it contains NXL4005 and the project is rolled back.</returns>
        public static SetupApplyReport Apply(SetupPlan plan, IProjectState state, IProjectWriter writer, string runId)
        {
            var journal = new List<Undo>(plan.Actions.Count);
            var diagnostics = new List<Diagnostic>();
            for (var i = 0; i < plan.Actions.Count; i++)
            {
                var action = plan.Actions[i];
                try
                {
                    journal.Add(Execute(action, state, writer, runId));
                    NexylLog.Info(LogCategory, "[{0}] " + action.Kind + " {1}", runId, action.Target);
                }
                catch (Exception exception)
                {
                    var rollbackFailures = Rollback(journal, writer);
                    var message = "Applying '" + action.Target + "' failed (" + exception.GetType().Name + ": " + exception.Message +
                        "). The " + journal.Count + " completed changes were rolled back" +
                        (rollbackFailures == 0 ? "" : ", " + rollbackFailures + " of them failed; restore them from Library/Nexyl/Setup/Backups/" + runId) +
                        ". Fix the cause and apply again.";
                    var diagnostic = new Diagnostic(SetupDiagnosticCodes.ApplyFailed, Severity.Error, message, "index#nxl4005",
                        new DiagnosticLocation(assetPath: action.Target));
                    NexylLog.Error(LogCategory, exception, diagnostic.ToString());
                    diagnostics.Add(diagnostic);
                    return new SetupApplyReport(plan, 0, journal.Count, diagnostics);
                }
            }

            return new SetupApplyReport(plan, journal.Count, 0, diagnostics);
        }

        private static Undo Execute(SetupAction action, IProjectState state, IProjectWriter writer, string runId)
        {
            switch (action.Kind)
            {
                case ActionKind.CreateFolder:
                    writer.CreateFolder(action.Target);
                    return new Undo(UndoKind.DeleteFolder, action.Target, null);
                case ActionKind.CreateFile:
                case ActionKind.CreateAssembly:
                    writer.WriteFile(action.Target, action.Content);
                    return new Undo(UndoKind.DeleteFile, action.Target, null);
                case ActionKind.ModifyFile:
                    var previous = state.ReadFile(action.Target) ?? string.Empty;
                    writer.Backup(runId, action.Target, previous);
                    writer.WriteFile(action.Target, action.Content);
                    return new Undo(UndoKind.RestoreFile, action.Target, previous);
                case ActionKind.ModifySetting:
                    state.TryGetSetting(action.Target, out var before);
                    writer.SetSetting(action.Target, action.Content);
                    return new Undo(UndoKind.RestoreSetting, action.Target, before);
                default:
                    throw new InvalidOperationException("Unknown action kind " + action.Kind + ".");
            }
        }

        private static int Rollback(List<Undo> journal, IProjectWriter writer)
        {
            var failures = 0;
            for (var i = journal.Count - 1; i >= 0; i--)
            {
                var undo = journal[i];
                try
                {
                    switch (undo.Kind)
                    {
                        case UndoKind.DeleteFolder: writer.DeleteFolder(undo.Target); break;
                        case UndoKind.DeleteFile: writer.DeleteFile(undo.Target); break;
                        case UndoKind.RestoreFile: writer.WriteFile(undo.Target, undo.Previous ?? string.Empty); break;
                        case UndoKind.RestoreSetting: writer.SetSetting(undo.Target, undo.Previous ?? string.Empty); break;
                    }
                }
                catch (Exception exception)
                {
                    failures++;
                    NexylLog.Error(LogCategory, exception, "Rollback of '" + undo.Target + "' failed.");
                }
            }

            return failures;
        }

        private enum UndoKind
        {
            DeleteFolder,
            DeleteFile,
            RestoreFile,
            RestoreSetting,
        }

        private readonly struct Undo
        {
            public Undo(UndoKind kind, string target, string? previous)
            {
                Kind = kind;
                Target = target;
                Previous = previous;
            }

            public UndoKind Kind { get; }

            public string Target { get; }

            public string? Previous { get; }
        }
    }
}
