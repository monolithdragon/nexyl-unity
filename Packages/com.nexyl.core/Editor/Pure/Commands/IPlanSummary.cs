namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Optional interface for the data of a destructive command's dry-run. The editor shows the summary in the
    /// confirmation dialog before it runs the command for real (D-019, FR-SET-02).
    /// </summary>
    public interface IPlanSummary
    {
        /// <summary>A short, human-readable list of what the confirmed run would change.</summary>
        /// <returns>The summary text.</returns>
        string Summarize();
    }
}
