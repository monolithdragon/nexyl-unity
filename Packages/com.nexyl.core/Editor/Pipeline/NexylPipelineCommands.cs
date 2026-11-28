using Nexyl.Core.Editor.Commands;
using Unity.Pipeline.Commands;

namespace Nexyl.Core.Editor.Pipeline
{
    /// <summary>
    /// Optional Unity Pipeline adapter (FR-CORE-07, D-009). This assembly compiles only when
    /// <c>com.unity.pipeline</c> 1.0.0 or newer is installed (Version Defines, <c>NEXYL_HAS_PIPELINE</c>) and
    /// references only <c>Unity.Pipeline.Attributes</c>. It stays thin: every Nexyl command runs through
    /// <see cref="NexylCommands"/>, so the dry-run default (D-019) and the JSON envelope are the same as everywhere.
    /// </summary>
    /// <remarks>
    /// <c>unity command nexyl list</c> lists the Nexyl commands. <c>unity command nexyl run --id nexyl.setup.plan
    /// --args "profile=Assets/Settings/Nexyl/Default.asset"</c> runs one; the reply's <c>result</c> is the
    /// <c>nexyl.command-result/1</c> JSON text.
    /// </remarks>
    internal static class NexylPipelineCommands
    {
        internal const string Group = "nexyl";

        [CliCommand(Group, "list", "Lists the Nexyl commands (nexyl.command-result/1 JSON).", Effect = CommandEffect.ReadOnly)]
        internal static string List() => NexylCommands.Run("nexyl.core.list_commands").ToJson();

        // Destructive is the worst case: a destructive Nexyl command still only plans unless args contains confirm=true.
        [CliCommand(Group, "run", "Runs a Nexyl command; destructive commands only plan unless args contains confirm=true.",
            Effect = CommandEffect.Destructive)]
        internal static string Run(
            [CliArg("id", "Command identifier, for example nexyl.core.list_commands.", Required = true)] string id,
            [CliArg("args", "Arguments as name=value pairs separated by ';', for example profile=Assets/P.asset;confirm=true.")] string args = "")
        {
            if (!CommandArguments.TryParseInline(args, out var arguments, out var invalidItem))
            {
                return CommandRunner.InvalidArguments(id,
                    "The argument '" + invalidItem + "' is not name=value. Separate name=value pairs with ';'.").ToJson();
            }

            return NexylCommands.Run(id, arguments).ToJson();
        }
    }
}
