using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>Draws [Button] methods (FR-INS-04); the click runs the Undo-recorded call (InspectorActions).</summary>
    internal sealed class ButtonDrawer : IInspectorDrawer
    {
        public int Priority => 0;

        public bool CanDraw(InspectorNode node) => node is ButtonNode;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var button = (ButtonNode)node;
            return new Button(() => context.InvokeButton(button)) { text = button.Label, name = "nexyl-button-" + button.Method };
        }
    }
}
