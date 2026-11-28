namespace Nexyl.Core.Editor.Commands
{
    /// <summary>What a command may do to the project (DATA_DICTIONARY 4., ARCHITECTURE.md 8.6 T5).</summary>
    public enum CommandKind
    {
        /// <summary>The command only reads; it always runs for real.</summary>
        ReadOnly = 0,

        /// <summary>The command changes the project. Without <c>confirm=true</c> it only plans (dry-run, D-019).</summary>
        Destructive = 1,
    }
}
