using System;
using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>Services a drawer may use: the tree, drawing child nodes, and the change and button actions.</summary>
    internal sealed class DrawContext
    {
        private readonly Func<InspectorNode, VisualElement> _drawChild;
        private readonly Action<PropertyNode> _valueChanged;
        private readonly Action<ButtonNode> _invokeButton;

        public DrawContext(InspectorTree tree, Func<InspectorNode, VisualElement> drawChild, Action<PropertyNode> valueChanged, Action<ButtonNode> invokeButton)
        {
            Tree = tree;
            _drawChild = drawChild;
            _valueChanged = valueChanged;
            _invokeButton = invokeButton;
        }

        public InspectorTree Tree { get; }

        /// <summary>Draws a child node through the chain (with isolation and state handling).</summary>
        public VisualElement DrawChild(InspectorNode node) => _drawChild(node);

        /// <summary>Call after the user changed the value of the node in the UI (runs OnValueChanged).</summary>
        public void ValueChanged(PropertyNode node) => _valueChanged(node);

        public void InvokeButton(ButtonNode node) => _invokeButton(node);
    }
}
