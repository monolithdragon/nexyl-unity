using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[DisableIf]: read-only when the condition is true on every inspected object.</summary>
    internal sealed class DisableIfProcessor : IAttributeProcessor
    {
        public AttributeKind Kind => AttributeKind.DisableIf;

        public int Priority => 0;

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            var all = context.AllTrue(attribute.Arg0, out var known);
            if (known)
            {
                node.State.Enabled &= !all;
            }
        }
    }
}
