using System;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Tree;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// A deliberately broken drawer. It has no parameterless constructor, so TypeCache discovery skips it and it only
    /// exists in the chains the tests build.
    /// </summary>
    internal sealed class ThrowingDrawer : IInspectorDrawer
    {
        private readonly string _member;
        private readonly bool _throwInCanDraw;

        public ThrowingDrawer(string member, bool throwInCanDraw)
        {
            _member = member;
            _throwInCanDraw = throwInCanDraw;
        }

        public int Priority => 1000;

        public bool CanDraw(InspectorNode node)
        {
            if (_throwInCanDraw && node.Name == _member)
            {
                throw new InvalidOperationException("CanDraw failed on purpose");
            }

            return node.Name == _member;
        }

        public VisualElement Create(InspectorNode node, DrawContext context) => throw new InvalidOperationException("Create failed on purpose");
    }
}
