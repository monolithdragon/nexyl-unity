namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A message shown with a node (InfoBox, Required).</summary>
    internal readonly struct NodeMessage
    {
        public NodeMessage(InfoMessageType type, string text)
        {
            Type = type;
            Text = text;
        }

        public InfoMessageType Type { get; }

        public string Text { get; }
    }
}
