namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// A command of the Nexyl command layer (FR-CORE-06, ARCHITECTURE.md 7.3). The same object runs from a menu,
    /// a test, the batchmode entry point and the optional Pipeline adapter.
    /// </summary>
    /// <remarks>
    /// <para>Implementations need a public parameterless constructor; the editor discovers them with <c>TypeCache</c>.</para>
    /// <para>A <see cref="CommandKind.Destructive"/> command must check <see cref="CommandContext.IsDryRun"/> and
    /// then only plan. Report expected problems with <see cref="CommandContext.Report"/>; an error diagnostic
    /// makes the run fail. Do not keep state between runs.</para>
    /// </remarks>
    public interface INexylCommand
    {
        /// <summary>The identifier, for example <c>nexyl.setup.apply</c> (<see cref="CommandIds"/>).</summary>
        string Id { get; }

        /// <summary>Whether the command changes the project.</summary>
        CommandKind Kind { get; }

        /// <summary>One English sentence for humans and AI agents.</summary>
        string Description { get; }

        /// <summary>Runs the command.</summary>
        /// <param name="context">Arguments, dry-run flag and diagnostics of this run.</param>
        /// <returns>The result data, or null when the command has no data.</returns>
        IJsonWritable? Execute(CommandContext context);
    }
}
