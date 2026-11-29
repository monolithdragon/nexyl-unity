using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>
    /// The evaluated state of a node, rewritten by the attribute processors on every refresh. The message list is
    /// reused, so an idle refresh does not allocate (NFR-04).
    /// </summary>
    internal sealed class NodeState
    {
        private readonly List<NodeMessage> _messages = new List<NodeMessage>();

        public bool Visible { get; set; } = true;

        public bool Enabled { get; set; } = true;

        public IReadOnlyList<NodeMessage> Messages => _messages;

        /// <summary>Incremented when the messages change, so the UI rebuilds them only then.</summary>
        public int MessagesVersion { get; private set; }

        private int _pendingCount;
        private bool _pendingDiffers;

        public void Reset()
        {
            Visible = true;
            Enabled = true;
            _pendingCount = 0;
            _pendingDiffers = false;
        }

        /// <summary>Adds a message during a refresh; equal to the previous refresh means no change.</summary>
        public void AddMessage(InfoMessageType type, string text)
        {
            if (_pendingCount < _messages.Count)
            {
                var existing = _messages[_pendingCount];
                if (existing.Type != type || !ReferenceEquals(existing.Text, text) && existing.Text != text)
                {
                    _messages[_pendingCount] = new NodeMessage(type, text);
                    _pendingDiffers = true;
                }
            }
            else
            {
                _messages.Add(new NodeMessage(type, text));
                _pendingDiffers = true;
            }

            _pendingCount++;
        }

        /// <summary>Ends a refresh: drops messages that were not added again.</summary>
        public void Commit()
        {
            if (_pendingCount < _messages.Count)
            {
                _messages.RemoveRange(_pendingCount, _messages.Count - _pendingCount);
                _pendingDiffers = true;
            }

            if (_pendingDiffers)
            {
                MessagesVersion++;
            }
        }
    }
}
