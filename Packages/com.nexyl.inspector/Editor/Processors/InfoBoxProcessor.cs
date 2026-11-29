using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[InfoBox]: adds the message; with VisibleIf only while the condition is true on every inspected object.</summary>
    internal sealed class InfoBoxProcessor : IAttributeProcessor
    {
        public AttributeKind Kind => AttributeKind.InfoBox;

        public int Priority => 0;

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            if (attribute.Arg2 != null)
            {
                var all = context.AllTrue(attribute.Arg2, out var known);
                if (known && !all)
                {
                    return;
                }
            }

            node.State.AddMessage((InfoMessageType)attribute.Arg1AsInt((int)InfoMessageType.Info), attribute.Arg0 ?? string.Empty);
        }
    }
}
