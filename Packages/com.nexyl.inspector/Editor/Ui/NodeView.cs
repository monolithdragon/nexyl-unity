using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Ui
{
    /// <summary>
    /// The UI wrapper of one node: its messages above its content. <see cref="Apply"/> touches the UI only when the
    /// node state changed, so an idle refresh does not allocate (NFR-04).
    /// </summary>
    internal sealed class NodeView : VisualElement
    {
        public const string MessagesName = "nexyl-messages";

        private readonly VisualElement _messages;
        private VisualElement? _content;
        private bool _visible = true;
        private bool _enabled = true;
        private int _messagesVersion;

        public NodeView(InspectorNode node)
        {
            Node = node;
            name = "nexyl-node-" + node.Name;
            _messages = new VisualElement { name = MessagesName };
            Add(_messages);
        }

        public InspectorNode Node { get; }

        public VisualElement? Content => _content;

        public void SetContent(VisualElement content)
        {
            _content = content;
            Add(content);
        }

        public void Apply()
        {
            var state = Node.State;
            if (state.Visible != _visible)
            {
                _visible = state.Visible;
                style.display = _visible ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (state.Enabled != _enabled)
            {
                _enabled = state.Enabled;
                _content?.SetEnabled(_enabled);
            }

            if (state.MessagesVersion != _messagesVersion)
            {
                _messagesVersion = state.MessagesVersion;
                _messages.Clear();
                var messages = state.Messages;
                for (var i = 0; i < messages.Count; i++)
                {
                    _messages.Add(new HelpBox(messages[i].Text, ToHelpBox(messages[i].Type)));
                }
            }
        }

        private static HelpBoxMessageType ToHelpBox(InfoMessageType type)
        {
            switch (type)
            {
                case InfoMessageType.Info: return HelpBoxMessageType.Info;
                case InfoMessageType.Warning: return HelpBoxMessageType.Warning;
                case InfoMessageType.Error: return HelpBoxMessageType.Error;
                default: return HelpBoxMessageType.None;
            }
        }
    }
}
