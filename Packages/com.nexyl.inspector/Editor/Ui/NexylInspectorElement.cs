using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Ui
{
    /// <summary>
    /// The Nexyl inspector for one or more objects of the same type (FR-INS-01…05): builds the property tree, draws it
    /// through the drawer chain and keeps the node states current. States are re-evaluated when the serialized object
    /// changes and, if any condition reads a member, every 100 ms; both paths are allocation-free when idle (NFR-04).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class NexylInspectorElement : VisualElement
    {
        public const string UssClassName = "nexyl-inspector";
        public const int PollIntervalMs = 100;

        private static readonly ProfilerMarker BuildMarker = new ProfilerMarker("Nexyl.Inspector.Build");

        private readonly List<NodeView> _views = new List<NodeView>();
        private readonly List<Action> _refreshers = new List<Action>();
        private readonly DrawerChain _chain;
        private readonly DrawContext _context;
        private IVisualElementScheduledItem? _poll;

        public NexylInspectorElement(SerializedObject serializedObject, DrawerChain? chain = null)
        {
            using (BuildMarker.Auto())
            {
                AddToClassList(UssClassName);
                _chain = chain ?? DrawerChain.Default;
                Tree = InspectorTree.Build(serializedObject);
                Evaluator = new TreeEvaluator(Tree);
                _context = new DrawContext(Tree, DrawNode, OnValueChanged, OnButton, _refreshers.Add);
                Evaluator.Refresh();
                for (var i = 0; i < Tree.Root.Children.Count; i++)
                {
                    Add(DrawNode(Tree.Root.Children[i]));
                }

                ApplyStates();
                this.TrackSerializedObjectValue(serializedObject, _ => Refresh());
                RegisterCallback<AttachToPanelEvent>(_ => StartPolling());
                RegisterCallback<DetachFromPanelEvent>(_ => StopPolling());
            }
        }

        public InspectorTree Tree { get; }

        public TreeEvaluator Evaluator { get; }

        public IReadOnlyList<NodeView> Views => _views;

        public NodeView? ViewOf(string nodeName)
        {
            for (var i = 0; i < _views.Count; i++)
            {
                if (_views[i].Node.Name == nodeName)
                {
                    return _views[i];
                }
            }

            return null;
        }

        /// <summary>Re-evaluates every node and updates the UI where the state changed.</summary>
        public void Refresh()
        {
            Tree.SerializedObject.UpdateIfRequiredOrScript();
            Evaluator.Refresh();
            ApplyStates();
        }

        private VisualElement DrawNode(InspectorNode node)
        {
            var view = new NodeView(node);
            _views.Add(view);
            view.SetContent(_chain.Create(node, _context));
            return view;
        }

        private void ApplyStates()
        {
            for (var i = 0; i < _refreshers.Count; i++)
            {
                _refreshers[i]();
            }

            for (var i = 0; i < _views.Count; i++)
            {
                _views[i].Apply();
            }
        }

        private void OnValueChanged(PropertyNode node)
        {
            InspectorActions.NotifyValueChanged(Tree, node);
            Refresh();
        }

        private void OnButton(ButtonNode node)
        {
            InspectorActions.InvokeButton(Tree, node);
            Refresh();
        }

        private void StartPolling()
        {
            if (_poll == null && (_refreshers.Count > 0 || NeedsPolling(Tree.Type) || NestedNeedsPolling()))
            {
                _poll = schedule.Execute(Refresh).Every(PollIntervalMs);
            }
        }

        private void StopPolling()
        {
            _poll?.Pause();
            _poll = null;
            Tree.Dispose(); // Per-object SerializedObjects of multi-edit reads; recreated lazily when attached again.
        }

        // A condition or a [ShowInInspector] member may read a property, a method or a non-serialized field, which change without a serialized change
        // (TrackSerializedObjectValue would miss them). Any type with conditions is therefore polled; the poll is cheap
        // and allocation-free.
        private bool NestedNeedsPolling()
        {
            var nested = Tree.NestedContexts;
            for (var i = 0; i < nested.Count; i++)
            {
                if (NeedsPolling(nested[i].Type))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool NeedsPolling(InspectedType type)
        {
            var members = type.Layout.Members;
            for (var i = 0; i < members.Count; i++)
            {
                var attributes = members[i].Attributes;
                for (var a = 0; a < attributes.Count; a++)
                {
                    var attribute = attributes[a];
                    if (attribute.Kind != AttributeKind.OnValueChanged && attribute.ReferencedMember != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
