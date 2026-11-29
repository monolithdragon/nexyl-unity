using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[ReadOnly]: shown, never editable.</summary>
    internal sealed class ReadOnlyProcessor : IAttributeProcessor
    {
        public AttributeKind Kind => AttributeKind.ReadOnly;

        public int Priority => 0;

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            node.State.Enabled = false;
        }
    }
}
