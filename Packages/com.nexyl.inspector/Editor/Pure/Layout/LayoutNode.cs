using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A node of the Unity-independent layout tree: a group or a member, in drawing order.</summary>
    internal abstract class LayoutNode
    {
        private readonly List<LayoutNode> _children = new List<LayoutNode>();

        public IReadOnlyList<LayoutNode> Children => _children;

        public void Add(LayoutNode child) => _children.Add(child);
    }
}
