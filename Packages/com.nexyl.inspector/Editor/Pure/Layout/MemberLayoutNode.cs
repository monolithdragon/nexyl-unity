namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A serialized field, a [ShowInInspector] member or a button method in the layout tree.</summary>
    internal sealed class MemberLayoutNode : LayoutNode
    {
        public MemberLayoutNode(string name, bool isMethod, MemberSpec? spec, bool isShownMember = false)
        {
            Name = name;
            IsMethod = isMethod;
            Spec = spec;
            IsShownMember = isShownMember;
        }

        public string Name { get; }

        public bool IsMethod { get; }

        /// <summary>A property or non-serialized field shown with [ShowInInspector] (read and written by a member source).</summary>
        public bool IsShownMember { get; }

        /// <summary>The member's Nexyl attributes, or null when it has none.</summary>
        public MemberSpec? Spec { get; }
    }
}