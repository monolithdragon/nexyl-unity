using System;
using System.Collections.Generic;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// A command request read from the Unity command line (FR-AGT-01, D-053 8.):
    /// <c>-nexylCommand &lt;id&gt; [-nexylArg name=value]... [-nexylResult &lt;project-relative path&gt;]</c>.
    /// </summary>
    public sealed class CommandLineRequest
    {
        /// <summary>Default project-relative path of the result file.</summary>
        public const string DefaultResultPath = "Logs/Nexyl/Commands/last-result.json";

        private CommandLineRequest(string commandId, CommandArguments arguments, string resultPath)
        {
            CommandId = commandId;
            Arguments = arguments;
            ResultPath = resultPath;
        }

        /// <summary>The command identifier.</summary>
        public string CommandId { get; }

        /// <summary>The arguments.</summary>
        public CommandArguments Arguments { get; }

        /// <summary>Project-relative path of the result file.</summary>
        public string ResultPath { get; }

        /// <summary>Parses the process arguments. Unknown options are ignored, because Unity has its own.</summary>
        /// <param name="args">The process arguments.</param>
        /// <param name="request">The request, or null on failure.</param>
        /// <param name="error">One sentence that names the fix, or null on success.</param>
        /// <returns>True on success.</returns>
        public static bool TryParse(IReadOnlyList<string> args, out CommandLineRequest? request, out string? error)
        {
            string? commandId = null;
            var resultPath = DefaultResultPath;
            var items = new List<string>();
            for (var i = 0; i < args.Count; i++)
            {
                var option = args[i];
                var isCommand = string.Equals(option, "-nexylCommand", StringComparison.OrdinalIgnoreCase);
                var isArg = string.Equals(option, "-nexylArg", StringComparison.OrdinalIgnoreCase);
                var isResult = string.Equals(option, "-nexylResult", StringComparison.OrdinalIgnoreCase);
                if (!isCommand && !isArg && !isResult)
                {
                    continue;
                }

                if (i + 1 >= args.Count)
                {
                    request = null;
                    error = "The option " + option + " needs a value. Add it after the option.";
                    return false;
                }

                var value = args[++i];
                if (isCommand)
                {
                    commandId = value;
                }
                else if (isArg)
                {
                    items.Add(value);
                }
                else
                {
                    resultPath = value;
                }
            }

            if (commandId == null || commandId.Length == 0)
            {
                request = null;
                error = "No command was given. Pass -nexylCommand <id>, for example -nexylCommand nexyl.core.list_commands.";
                return false;
            }

            if (!CommandArguments.TryParse(items, out var arguments, out var invalidItem))
            {
                request = null;
                error = "The argument '" + invalidItem + "' is not name=value. Pass every -nexylArg as name=value.";
                return false;
            }

            request = new CommandLineRequest(commandId, arguments, resultPath);
            error = null;
            return true;
        }
    }
}
