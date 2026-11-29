using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A node of the property tree (FR-INS-01): a serialized member, a group or a button.</summary>
    internal abstract class InspectorNode
    {
        private readonly List<InspectorNode> _children = new List<InspectorNode>();

        protected InspectorNode(string name, string label, MemberSpec? spec)
        {
            Name = name;
            Label = label;
            Spec = spec;
        }

        /// <summary>Member name, or group path for groups.</summary>
        public string Name { get; }

        public string Label { get; }

        /// <summary>The member's Nexyl attributes, or null.</summary>
        public MemberSpec? Spec { get; }

        public IReadOnlyList<AttributeSpec> Attributes => Spec != null ? Spec.Attributes : Array.Empty<AttributeSpec>();

        public InspectorNode? Parent { get; private set; }

        public IReadOnlyList<InspectorNode> Children => _children;

        public NodeState State { get; } = new NodeState();

        /// <summary>
        /// The processor context of a member of a nested serializable class (P07-T04): its conditions are evaluated on the
        /// nested instances. Null for members of the inspected type itself (the tree's context is used).
        /// </summary>
        public Processors.ProcessorContext? Context { get; set; }

        /// <summary>Visible itself and all its ancestors are visible.</summary>
        public bool IsEffectivelyVisible
        {
            get
            {
                for (var n = this; n != null; n = n.Parent)
                {
                    if (!n.State.Visible)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public void Add(InspectorNode child)
        {
            child.Parent = this;
            _children.Add(child);
        }
    }
}
