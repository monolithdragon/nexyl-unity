using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>
    /// Turns one attribute into node state: visibility, enabled state, messages (FR-INS-03). Called on every refresh,
    /// so implementations must not allocate (NFR-04). Internal now; the public extension point comes with P12
    /// (FR-INS-12). Implementations need a parameterless constructor; they are found with TypeCache.
    /// </summary>
    internal interface IAttributeProcessor
    {
        AttributeKind Kind { get; }

        /// <summary>Higher runs first; built-in processors use 0.</summary>
        int Priority { get; }

        void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context);
    }
}
