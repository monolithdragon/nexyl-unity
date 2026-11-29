using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>
    /// A group of nodes (FoldoutGroup, BoxGroup, HorizontalGroup or a plain container), or a nested serializable class
    /// drawn as a foldout (P07-T04); the latter carries the attributes of its field.
    /// </summary>
    internal sealed class GroupNode : InspectorNode
    {
        public GroupNode(GroupLayoutNode layout, MemberSpec? spec = null)
            : base(layout.Path, layout.Label, spec)
        {
            Layout = layout;
        }

        public GroupLayoutNode Layout { get; }

        public GroupKind Kind => Layout.Kind;

        /// <summary>True for a nested serializable class field drawn as a group of its members.</summary>
        public bool IsNestedObject { get; set; }
    }
}