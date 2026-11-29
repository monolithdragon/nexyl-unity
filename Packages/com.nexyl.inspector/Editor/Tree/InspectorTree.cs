using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Values;
using Unity.Profiling;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>
    /// The property tree of one or more inspected objects of the same type (FR-INS-01, FR-INS-06). Built from Unity's serialized
    /// properties (the truth of what is serialized, in Unity's order) and the type layout (D-058 2.).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class InspectorTree : IDisposable
    {
        private static readonly ProfilerMarker BuildMarker = new ProfilerMarker("Nexyl.Inspector.BuildTree");

        private readonly List<InspectorNode> _nodes = new List<InspectorNode>();
        private readonly List<UnitySerializedSource> _sources = new List<UnitySerializedSource>();

        private InspectorTree(SerializedObject serializedObject, InspectedType type, GroupNode root)
        {
            SerializedObject = serializedObject;
            Type = type;
            Root = root;
        }

        public SerializedObject SerializedObject { get; }

        public InspectedType Type { get; }

        public GroupNode Root { get; }

        /// <summary>Every node below the root, depth first, in drawing order.</summary>
        public IReadOnlyList<InspectorNode> Nodes => _nodes;

        public Object[] Targets => SerializedObject.targetObjects;

        public static InspectorTree Build(SerializedObject serializedObject)
        {
            using (BuildMarker.Auto())
            {
                var type = InspectedTypeCache.Get(serializedObject.targetObject.GetType());
                var fields = new List<string>();
                var iterator = serializedObject.GetIterator();
                var enterChildren = true;
                while (iterator.NextVisible(enterChildren))
                {
                    enterChildren = false;
                    fields.Add(iterator.propertyPath);
                }

                var issues = new List<LayoutIssue>();
                var layoutRoot = LayoutTreeBuilder.Build(type.Layout.TypeName, fields, type.Layout, issues);
                for (var i = 0; i < issues.Count; i++)
                {
                    type.Report(issues[i]);
                }

                var tree = new InspectorTree(serializedObject, type, new GroupNode(layoutRoot));
                tree.AddChildren(tree.Root, layoutRoot);
                return tree;
            }
        }

        public PropertyNode? FindProperty(string name)
        {
            for (var i = 0; i < _nodes.Count; i++)
            {
                if (_nodes[i] is PropertyNode p && p.Name == name)
                {
                    return p;
                }
            }

            return null;
        }

        public InspectorNode? Find(string name)
        {
            for (var i = 0; i < _nodes.Count; i++)
            {
                if (_nodes[i].Name == name)
                {
                    return _nodes[i];
                }
            }

            return null;
        }

        /// <summary>Releases the per-object reads of multi-edit sources; the tree stays usable (they are recreated lazily).</summary>
        public void Dispose()
        {
            for (var i = 0; i < _sources.Count; i++)
            {
                _sources[i].Dispose();
            }
        }

        private void AddChildren(InspectorNode parent, LayoutNode layout)
        {
            for (var i = 0; i < layout.Children.Count; i++)
            {
                var child = layout.Children[i];
                InspectorNode node;
                if (child is GroupLayoutNode group)
                {
                    node = new GroupNode(group);
                }
                else
                {
                    var member = (MemberLayoutNode)child;
                    if (member.IsMethod)
                    {
                        var label = member.Spec?.Find(AttributeKind.Button)?.Arg0;
                        var parameters = Type.Access.ButtonMethod(member.Name)?.GetParameters();
                        // Method nodes are created only for [Button] members of the layout, so Spec is never null here.
                        node = new ButtonNode(member.Name, label ?? ObjectNames.NicifyVariableName(member.Name), member.Spec!, parameters);
                    }
                    else if (member.IsShownMember)
                    {
                        var access = Type.Access.Member(member.Name);
                        if (access == null)
                        {
                            continue; // the layout names a member that no longer exists; nothing to show
                        }

                        node = new PropertyNode(member.Name, ObjectNames.NicifyVariableName(member.Name), member.Spec, new MemberSource(SerializedObject, access));
                    }
                    else
                    {
                        var source = new UnitySerializedSource(SerializedObject, member.Name);
                        _sources.Add(source);
                        node = new PropertyNode(member.Name, source.Property.displayName, member.Spec, source);
                    }
                }

                parent.Add(node);
                _nodes.Add(node);
                AddChildren(node, child);
            }
        }
    }
}
