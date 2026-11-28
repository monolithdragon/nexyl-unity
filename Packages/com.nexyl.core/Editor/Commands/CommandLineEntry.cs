using System;
using System.IO;
using Nexyl.Core.Editor.IO;
using Nexyl.Core.Logging;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Batchmode entry point for scripts and AI agents (FR-AGT-01, FR-SET-05, D-053 8.):
    /// <c>Unity -batchmode -projectPath &lt;p&gt; -executeMethod Nexyl.Core.Editor.Commands.CommandLineEntry.Run
    /// -nexylCommand &lt;id&gt; [-nexylArg name=value]... [-nexylResult &lt;project-relative path&gt;]</c>.
    /// The result JSON goes to the result file inside the project (D-019). Exit code: 0 for Succeeded or
    /// PlannedOnly, 1 otherwise. <c>tools/run-nexyl-command.ps1</c> wraps this.
    /// </summary>
    internal static class CommandLineEntry
    {
        public static void Run()
        {
            var exitCode = Execute(Environment.GetCommandLineArgs(), ProjectRoot());
            NexylLog.Flush();
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(exitCode);
            }
        }

        internal static int Execute(string[] args, string projectRoot)
        {
            CommandResult result;
            string resultPath;
            if (CommandLineRequest.TryParse(args, out var request, out var error) && request != null)
            {
                resultPath = request.ResultPath;
                result = NexylCommands.Run(request.CommandId, request.Arguments);
            }
            else
            {
                resultPath = CommandLineRequest.DefaultResultPath;
                result = CommandRunner.InvalidArguments("nexyl.core.command_line", error ?? "The command line is invalid.");
            }

            if (!ProjectPaths.TryResolve(projectRoot, resultPath, out var fullPath, out var pathDiagnostic) || fullPath == null)
            {
                NexylLog.Error(CommandRunner.LogCategory, pathDiagnostic?.ToString() ?? "Invalid result path.");
                return 1;
            }

            AtomicFile.WriteAllText(fullPath, result.ToJson() + "\n");
            // One machine-readable line in the Unity log, so a caller without file access can still read the outcome.
            Console.WriteLine("NEXYL_COMMAND_RESULT status=" + CommandResult.StatusName(result.Status) + " path=" + resultPath);
            return result.IsSuccess ? 0 : 1;
        }

        // Application.dataPath is <project>/Assets.
        private static string ProjectRoot() => Directory.GetParent(Application.dataPath)?.FullName ?? Directory.GetCurrentDirectory();
    }
}
