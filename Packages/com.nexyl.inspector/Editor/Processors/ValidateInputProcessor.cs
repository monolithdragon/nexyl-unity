using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[ValidateInput]: an error message while the condition is false on any inspected object (P07-T05, FR-INS-08).</summary>
    internal sealed class ValidateInputProcessor : IAttributeProcessor
    {
        public AttributeKind Kind => AttributeKind.ValidateInput;

        public int Priority => 0;

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            var valid = context.AllTrue(attribute.Arg0, out var known);
            if (known && !valid)
            {
                attribute.CachedText ??= attribute.Arg1 ?? node.Label + " is not valid.";
                node.State.AddMessage(InfoMessageType.Error, attribute.CachedText);
            }
        }
    }
}