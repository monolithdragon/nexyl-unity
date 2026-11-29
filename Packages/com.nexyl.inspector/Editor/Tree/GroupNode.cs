using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A group of nodes (FoldoutGroup, BoxGroup, HorizontalGroup or a plain container).</summary>
    internal sealed class GroupNode : InspectorNode
    {
        public GroupNode(GroupLayoutNode layout)
            : base(layout.Path, layout.Label, null)
        {
            Layout = layout;
        }

        public GroupLayoutNode Layout { get; }

        public GroupKind Kind => Layout.Kind;
    }
}
