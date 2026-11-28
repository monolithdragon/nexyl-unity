namespace Nexyl.Core.Editor.Commands
{
    /// <summary>Outcome of a command run (DATA_DICTIONARY 3.3).</summary>
    public enum CommandStatus
    {
        /// <summary>The command ran and changed what it had to change.</summary>
        Succeeded = 0,

        /// <summary>The command reported an error diagnostic or threw an exception.</summary>
        Failed = 1,

        /// <summary>Dry-run: the command produced a plan and changed nothing.</summary>
        PlannedOnly = 2,

        /// <summary>The command or the user cancelled the run.</summary>
        Cancelled = 3,
    }
}
