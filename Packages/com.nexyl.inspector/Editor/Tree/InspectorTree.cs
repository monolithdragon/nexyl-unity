using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Processors;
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
            AddChildren(parent, layout, Type, string.Empty, null, 0);
        }

        // prefix: the property path of the nested object ("stats."), empty for the inspected type itself; context: the
        // nested class's processor context, null for the inspected type. Members of nested classes are serialized fields
        // only (buttons and [ShowInInspector] there are not supported yet, D-065).
        private void AddChildren(InspectorNode parent, LayoutNode layout, InspectedType type, string prefix, ProcessorContext? context, int depth)
        {
            for (var i = 0; i < layout.Children.Count; i++)
            {
                var child = layout.Children[i];
                InspectorNode node;
                var nestedLayout = (LayoutNode?)null;
                if (child is GroupLayoutNode group)
                {
                    node = new GroupNode(prefix.Length == 0 ? group : new GroupLayoutNode(group.Kind, prefix + group.Path, group.Label, group.Spec));
                }
                else
                {
                    var member = (MemberLayoutNode)child;
                    if (member.IsMethod)
                    {
                        if (context != null)
                        {
                            continue;
                        }

                        var label = member.Spec?.Find(AttributeKind.Button)?.Arg0;
                        var parameters = type.Access.ButtonMethod(member.Name)?.GetParameters();
                        // Method nodes are created only for [Button] members of the layout, so Spec is never null here.
                        node = new ButtonNode(member.Name, label ?? ObjectNames.NicifyVariableName(member.Name), member.Spec!, parameters);
                    }
                    else if (member.IsShownMember)
                    {
                        var access = context == null ? type.Access.Member(member.Name) : null;
                        if (access == null)
                        {
                            continue; // a member that no longer exists, or one inside a nested class: nothing to show
                        }

                        node = new PropertyNode(member.Name, ObjectNames.NicifyVariableName(member.Name), member.Spec, new MemberSource(SerializedObject, access));
                    }
                    else
                    {
                        var path = prefix + member.Name;
                        var source = new UnitySerializedSource(SerializedObject, path);
                        _sources.Add(source);
                        var nested = depth < MaxNestingDepth ? NestedType(type, member.Name, source.Property) : null;
                        if (nested != null)
                        {
                            var groupLayout = new GroupLayoutNode(GroupKind.Foldout, path, source.Property.displayName, null);
                            node = new GroupNode(groupLayout, member.Spec) { IsNestedObject = true };
                            nestedLayout = BuildNested(nested, source.Property, out var nestedContext, path);
                            node.Context = context;
                            parent.Add(node);
                            _nodes.Add(node);
                            AddChildren(node, nestedLayout, nested, path + ".", nestedContext, depth + 1);
                            continue;
                        }

                        CheckFieldType(type, member.Name, member.Spec, source.Property);
                        node = new PropertyNode(path, source.Property.displayName, member.Spec, source, context == null ? null : type.Type, member.Name);
                    }
                }

                node.Context = context;
                parent.Add(node);
                _nodes.Add(node);
                AddChildren(node, child, type, prefix, context, depth);
            }
        }

        // NXL2011 (once per type): a wave 2 attribute on a field of a type it cannot draw; the field is drawn normally.
        private static void CheckFieldType(InspectedType type, string fieldName, MemberSpec? spec, SerializedProperty property)
        {
            if (spec == null)
            {
                return;
            }

            var attributes = spec.Attributes;
            for (var i = 0; i < attributes.Count; i++)
            {
                string? needs = null;
                switch (attributes[i].Kind)
                {
                    case AttributeKind.MinMaxSlider when property.propertyType != SerializedPropertyType.Vector2 && property.propertyType != SerializedPropertyType.Vector2Int:
                        needs = "a Vector2 or Vector2Int field";
                        break;
                    case AttributeKind.TypePicker when property.propertyType != SerializedPropertyType.ManagedReference:
                        needs = "a [SerializeReference] field";
                        break;
                    case AttributeKind.AssetsOnly when property.propertyType != SerializedPropertyType.ObjectReference:
                    case AttributeKind.SceneObjectsOnly when property.propertyType != SerializedPropertyType.ObjectReference:
                    case AttributeKind.InlineEditor when property.propertyType != SerializedPropertyType.ObjectReference:
                    case AttributeKind.PreviewField when property.propertyType != SerializedPropertyType.ObjectReference:
                        needs = "an object reference field";
                        break;
                }

                if (needs != null)
                {
                    type.Report(new LayoutIssue(InspectorDiagnosticCodes.WrongFieldType,
                        "[" + attributes[i].KindName + "] on '" + type.Layout.TypeName + "." + fieldName + "' needs " + needs + "; it is ignored. Move it or change the field type."));
                }
            }
        }

        /// <summary>Nested serializable classes deeper than this are drawn by Unity (recursion guard).</summary>
        public const int MaxNestingDepth = 4;

        private readonly List<ProcessorContext> _nestedContexts = new List<ProcessorContext>();

        /// <summary>The contexts of nested serializable classes; their targets are re-read before every refresh.</summary>
        public IReadOnlyList<ProcessorContext> NestedContexts => _nestedContexts;

        // A field drawn as a group of its own Nexyl-attributed members: a [Serializable] class (not a struct: reading it
        // would box on every refresh), not a Unity object, not an array or list, whose type has Nexyl attributes.
        private static InspectedType? NestedType(InspectedType owner, string fieldName, SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.Generic || property.isArray)
            {
                return null;
            }

            var field = FieldPath.Find(owner.Type, fieldName);
            var fieldType = field?.FieldType;
            if (fieldType == null || fieldType.IsValueType || fieldType.IsAbstract || fieldType.IsGenericType || typeof(Object).IsAssignableFrom(fieldType))
            {
                return null;
            }

            var nested = InspectedTypeCache.Get(fieldType);
            return nested.HasNexylAttributes ? nested : null;
        }

        private GroupLayoutNode BuildNested(InspectedType nested, SerializedProperty property, out ProcessorContext context, string path)
        {
            var fields = new List<string>();
            var child = property.Copy();
            var end = property.GetEndProperty();
            var enter = true;
            while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
            {
                enter = false;
                fields.Add(child.name);
            }

            var issues = new List<LayoutIssue>();
            var root = LayoutTreeBuilder.Build(nested.Layout.TypeName, fields, nested.Layout, issues);
            for (var i = 0; i < issues.Count; i++)
            {
                nested.Report(issues[i]);
            }

            var reader = FieldPath.Compile(Type.Type, path.Split('.'), out _) ?? (_ => null);
            context = ProcessorContext.ForNested(nested, SerializedObject.targetObjects, reader);
            _nestedContexts.Add(context);
            return root;
        }
    }
}