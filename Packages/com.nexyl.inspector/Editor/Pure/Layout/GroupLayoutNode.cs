namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A group of members; the root of a layout tree is a <see cref="GroupKind.Plain"/> group with an empty path.</summary>
    internal sealed class GroupLayoutNode : LayoutNode
    {
        public GroupLayoutNode(GroupKind kind, string path, string label, AttributeSpec? spec)
        {
            Kind = kind;
            Path = path;
            Label = label;
            Spec = spec;
        }

        public GroupKind Kind { get; }

        /// <summary>Normalized group path (segments joined by '/'); empty for the root.</summary>
        public string Path { get; }

        public string Label { get; }

        /// <summary>The attribute that declared the group, or null for the root and undeclared intermediate segments.</summary>
        public AttributeSpec? Spec { get; }
    }
}
