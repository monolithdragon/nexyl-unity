using System.Collections.Generic;
using Nexyl.Inspector.Editor.Diagnostics;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Builds the layout tree of one inspected type (FR-INS-01): the serialized fields in Unity's order, the [ShowInInspector] members, then the
    /// buttons, each placed into its innermost group. A group appears where its first member is. Group kinds come from
    /// the first attribute that declares the path; an undeclared intermediate segment is a plain container; a second,
    /// different kind for the same path is reported (NXL2004) and ignored.
    /// </summary>
    internal static class LayoutTreeBuilder
    {
        public static GroupLayoutNode Build(string typeName, IReadOnlyList<string> serializedFields, TypeLayout layout, List<LayoutIssue> issues)
        {
            var declared = DeclaredGroups(typeName, layout, issues);
            var root = new GroupLayoutNode(GroupKind.Plain, string.Empty, string.Empty, null);
            var groups = new Dictionary<string, GroupLayoutNode>();
            var serialized = new HashSet<string>();

            for (var i = 0; i < serializedFields.Count; i++)
            {
                var name = serializedFields[i];
                serialized.Add(name);
                layout.TryGetMember(name, out var spec);
                var parent = ParentFor(spec, root, groups, declared);
                parent.Add(new MemberLayoutNode(name, false, spec));
            }

            // [ShowInInspector] members (properties, non-serialized fields) after the serialized fields, in declaration order.
            for (var i = 0; i < layout.Members.Count; i++)
            {
                var member = layout.Members[i];
                if (member.IsMethod || serialized.Contains(member.Name))
                {
                    continue;
                }

                if (member.IsShownMember)
                {
                    ParentFor(member, root, groups, declared).Add(new MemberLayoutNode(member.Name, false, member, isShownMember: true));
                }
                else
                {
                    var what = member.IsProperty ? "Property '" : "Field '";
                    issues.Add(new LayoutIssue(InspectorDiagnosticCodes.MemberNotSerialized,
                        what + typeName + "." + member.Name + "' has Nexyl inspector attributes but is not shown, so they are ignored. " +
                        (member.IsProperty ? "Add [ShowInInspector]." : "Make the field public, add [SerializeField], or add [ShowInInspector].")));
                }
            }

            for (var i = 0; i < layout.Members.Count; i++)
            {
                var member = layout.Members[i];
                if (member.IsMethod && member.IsButton)
                {
                    ParentFor(member, root, groups, declared).Add(new MemberLayoutNode(member.Name, true, member));
                }
            }

            return root;
        }

        private static Dictionary<string, AttributeSpec> DeclaredGroups(string typeName, TypeLayout layout, List<LayoutIssue> issues)
        {
            var declared = new Dictionary<string, AttributeSpec>();
            for (var i = 0; i < layout.Members.Count; i++)
            {
                var attributes = layout.Members[i].Attributes;
                for (var a = 0; a < attributes.Count; a++)
                {
                    var spec = attributes[a];
                    if (!spec.IsGroup)
                    {
                        continue;
                    }

                    var segments = GroupPath.Split(spec.Arg0);
                    if (segments.Count == 0)
                    {
                        continue;
                    }

                    var path = GroupPath.Join(segments, segments.Count);
                    if (!declared.TryGetValue(path, out var first))
                    {
                        declared.Add(path, spec);
                    }
                    else if (first.Kind != spec.Kind)
                    {
                        issues.Add(new LayoutIssue(InspectorDiagnosticCodes.GroupKindConflict,
                            "Group '" + path + "' in " + typeName + " is declared as " + first.KindName + " and as " + spec.KindName +
                            " (on '" + layout.Members[i].Name + "'). The first declaration is used; use one group attribute per path."));
                    }
                }
            }

            return declared;
        }

        private static GroupLayoutNode ParentFor(MemberSpec? spec, GroupLayoutNode root, Dictionary<string, GroupLayoutNode> groups,
            Dictionary<string, AttributeSpec> declared)
        {
            var group = spec?.InnermostGroup();
            if (group == null)
            {
                return root;
            }

            var segments = GroupPath.Split(group.Arg0);
            var parent = root;
            for (var depth = 1; depth <= segments.Count; depth++)
            {
                var path = GroupPath.Join(segments, depth);
                if (!groups.TryGetValue(path, out var node))
                {
                    declared.TryGetValue(path, out var declaring);
                    node = new GroupLayoutNode(KindOf(declaring), path, segments[depth - 1], declaring);
                    groups.Add(path, node);
                    parent.Add(node);
                }

                parent = node;
            }

            return parent;
        }

        private static GroupKind KindOf(AttributeSpec? spec)
        {
            if (spec == null)
            {
                return GroupKind.Plain;
            }

            switch (spec.Kind)
            {
                case AttributeKind.FoldoutGroup: return GroupKind.Foldout;
                case AttributeKind.BoxGroup: return GroupKind.Box;
                case AttributeKind.HorizontalGroup: return GroupKind.Horizontal;
                default: return GroupKind.Plain;
            }
        }
    }
}
