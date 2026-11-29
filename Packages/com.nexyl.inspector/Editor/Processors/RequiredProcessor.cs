using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[Required]: an error message while the object reference is empty (null or missing) on any inspected object.</summary>
    internal sealed class RequiredProcessor : IAttributeProcessor
    {
        public AttributeKind Kind => AttributeKind.Required;

        public int Priority => 0;

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            if (!(node is PropertyNode property) || property.Source.Property == null)
            {
                return;
            }

            var serialized = property.Source.Property;
            if (serialized.propertyType != SerializedPropertyType.ObjectReference)
            {
                return;
            }

            if (IsAnyEmpty(property, serialized))
            {
                attribute.CachedText ??= attribute.Arg0 ?? node.Label + " is required.";
                node.State.AddMessage(InfoMessageType.Error, attribute.CachedText);
            }
        }

        private static bool IsAnyEmpty(PropertyNode node, SerializedProperty serialized)
        {
            var source = node.Source;
            if (!source.HasMixedValue)
            {
                return serialized.objectReferenceValue == null;
            }

            for (var i = 0; i < source.TargetCount; i++)
            {
                if (source.GetValue(i) as UnityEngine.Object == null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
