using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>A member (field or method) that carries Nexyl attributes, with its attributes in declaration order.</summary>
    internal sealed class MemberSpec
    {
        private readonly List<AttributeSpec> _attributes = new List<AttributeSpec>();

        public MemberSpec(string name, bool isMethod)
        {
            Name = name;
            IsMethod = isMethod;
        }

        public string Name { get; }

        public bool IsMethod { get; }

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

                var depth = GroupPath.Depth(a.Arg0);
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
