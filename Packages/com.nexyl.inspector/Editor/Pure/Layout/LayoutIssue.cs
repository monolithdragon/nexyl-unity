namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A configuration problem found while building a layout; reported once per type (Warning).</summary>
    internal sealed class LayoutIssue
    {
        public LayoutIssue(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public string Code { get; }

        public string Message { get; }

        public override string ToString() => Code + ": " + Message;
    }
}
