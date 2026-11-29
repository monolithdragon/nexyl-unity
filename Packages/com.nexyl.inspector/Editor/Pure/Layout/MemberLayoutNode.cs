namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A serialized field or a button method in the layout tree.</summary>
    internal sealed class MemberLayoutNode : LayoutNode
    {
        public MemberLayoutNode(string name, bool isMethod, MemberSpec? spec)
        {
            Name = name;
            IsMethod = isMethod;
            Spec = spec;
        }

        public string Name { get; }

        public bool IsMethod { get; }

        /// <summary>The member's Nexyl attributes, or null when it has none.</summary>
        public MemberSpec? Spec { get; }
    }
}
