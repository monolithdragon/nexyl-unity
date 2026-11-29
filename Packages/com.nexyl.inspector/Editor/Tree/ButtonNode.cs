using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A [Button] method.</summary>
    internal sealed class ButtonNode : InspectorNode
    {
        public ButtonNode(string method, string label, MemberSpec spec)
            : base(method, label, spec)
        {
        }

        public string Method => Name;
    }
}
