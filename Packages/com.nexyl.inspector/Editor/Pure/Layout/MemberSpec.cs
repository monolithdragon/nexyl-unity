using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A member (field, property or method) that carries Nexyl attributes, with its attributes in declaration order.</summary>
    internal sealed class MemberSpec
    {
        private readonly List<AttributeSpec> _attributes = new List<AttributeSpec>();

        public MemberSpec(string name, bool isMethod, bool isProperty = false)
        {
            Name = name;
            IsMethod = isMethod;
            IsProperty = isProperty;
        }

        public string Name { get; }

        public bool IsMethod { get; }

        /// <summary>A C# property (layout format 2 row "property"); shown only with [ShowInInspector].</summary>
        public bool IsProperty { get; }

        /// <summary>True with [ShowInInspector]: a property or a field Unity does not serialize is shown (FR-INS-06, D-063).</summary>
        public bool IsShownMember => Find(AttributeKind.ShowInInspector) != null;

        public IReadOnlyList<AttributeSpec> Attributes => _attributes;

        public bool IsButton => Find(AttributeKind.Button) != null;

        public void Add(AttributeSpec attribute) => _attributes.Add(attribute);

        public AttributeSpec? Find(AttributeKind kind)
        {
            for (var i = 0; i < _attributes.Count; i++)
            {
                if (_attributes[i].Kind == kind)
                {
                    return _attributes[i];
                }
            }

            return null;
        }

        /// <summary>The group attribute with the deepest path (a member is placed into its innermost group).</summary>
        public AttributeSpec? InnermostGroup()
        {
            AttributeSpec? best = null;
            var bestDepth = -1;
            for (var i = 0; i < _attributes.Count; i++)
            {
                var a = _attributes[i];
                if (!a.IsGroup)
                {
                    continue;
                }

                var depth = GroupPath.Depth(a.Arg0) + (a.Kind == AttributeKind.TabGroup ? 1 : 0);
                if (depth > bestDepth)
                {
                    best = a;
                    bestDepth = depth;
                }
            }

            return best;
        }
    }
}
