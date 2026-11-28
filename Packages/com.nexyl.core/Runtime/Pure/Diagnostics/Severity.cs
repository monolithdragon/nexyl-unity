namespace Nexyl.Core.Diagnostics
{
    /// <summary>Severity of a <see cref="Diagnostic"/>.</summary>
    public enum Severity
    {
        /// <summary>Informational; no action is needed.</summary>
        Info = 0,

        /// <summary>Something is likely wrong; the operation continued.</summary>
        Warning = 1,

        /// <summary>The operation failed or was stopped.</summary>
        Error = 2,
    }
}
