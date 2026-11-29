using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Creates the UI of a node (FR-INS-03). The chain asks drawers by priority; the first that can draw a node wins.
    /// A drawer that throws is isolated: the node falls back to Unity's PropertyField with an error (NXL2001), the
    /// other nodes keep working. Internal now; the public drawer API comes with P12 (FR-INS-12). Implementations need
    /// a parameterless constructor; they are found with TypeCache.
    /// </summary>
    internal interface IInspectorDrawer
    {
        /// <summary>Higher is asked first. Built-in: groups and buttons 0, concrete fields 0, PropertyField -1000.</summary>
        int Priority { get; }

        bool CanDraw(InspectorNode node);

        VisualElement Create(InspectorNode node, DrawContext context);
    }
}
