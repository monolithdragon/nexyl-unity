namespace Nexyl.Setup.Editor
{
    /// <summary>One planned change.</summary>
    public sealed class SetupAction
    {
        /// <summary>Creates an action.</summary>
        /// <param name="kind">The kind.</param>
        /// <param name="target">Project-relative path or setting key.</param>
        /// <param name="before">Short summary or hash of the current state, or null when nothing exists.</param>
        /// <param name="after">Short summary or hash of the planned state.</param>
        /// <param name="risk">The risk.</param>
        /// <param name="content">Full new file content or setting value.</param>
        public SetupAction(ActionKind kind, string target, string? before, string after, ActionRisk risk, string content)
        {
            Kind = kind;
            Target = target;
            Before = before;
            After = after;
            Risk = risk;
            Content = content;
        }

        /// <summary>The kind.</summary>
        public ActionKind Kind { get; }

        /// <summary>Project-relative path or setting key.</summary>
        public string Target { get; }

        /// <summary>Current state summary, or null.</summary>
        public string? Before { get; }

        /// <summary>Planned state summary.</summary>
        public string After { get; }

        /// <summary>The risk.</summary>
        public ActionRisk Risk { get; }

        /// <summary>Full new file content or setting value; empty for folders.</summary>
        public string Content { get; }
    }
}
