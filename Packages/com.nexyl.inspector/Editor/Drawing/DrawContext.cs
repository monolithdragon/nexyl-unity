using System;
using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>Services a drawer may use: the tree, drawing child nodes, the change and button actions, and refresh callbacks.</summary>
    internal sealed class DrawContext
    {
        private readonly Func<InspectorNode, VisualElement> _drawChild;
        private readonly Action<PropertyNode> _valueChanged;
        private readonly Action<ButtonNode> _invokeButton;
        private readonly Action<Action>? _addRefresher;

        public DrawContext(InspectorTree tree, Func<InspectorNode, VisualElement> drawChild, Action<PropertyNode> valueChanged, Action<ButtonNode> invokeButton,
            Action<Action>? addRefresher = null)
        {
            Tree = tree;
            _drawChild = drawChild;
            _valueChanged = valueChanged;
            _invokeButton = invokeButton;
            _addRefresher = addRefresher;
        }

        public InspectorTree Tree { get; }

        /// <summary>Draws a child node through the chain (with isolation and state handling).</summary>
        public VisualElement DrawChild(InspectorNode node) => _drawChild(node);

        /// <summary>Call after the user changed the value of the node in the UI (runs OnValueChanged).</summary>
        public void ValueChanged(PropertyNode node) => _valueChanged(node);

        public void InvokeButton(ButtonNode node) => _invokeButton(node);

        /// <summary>
        /// Registers a callback that runs on every refresh (also the 100 ms poll), for controls that are not bound to a
        /// serialized property. It must not allocate when nothing changed (NFR-04).
        /// </summary>
        public void AddRefresher(Action refresh) => _addRefresher?.Invoke(refresh);
    }
}