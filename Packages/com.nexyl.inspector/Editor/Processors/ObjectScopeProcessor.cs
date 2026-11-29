using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>
    /// [AssetsOnly] and [SceneObjectsOnly] (P07-T05, FR-INS-08): an error message while the reference on any inspected
    /// object is a scene object (AssetsOnly) or an asset (SceneObjectsOnly). Empty references are fine.
    /// </summary>
    internal abstract class ObjectScopeProcessor : IAttributeProcessor
    {
        public abstract AttributeKind Kind { get; }

        public int Priority => 0;

        protected abstract bool WantsAssets { get; }

        protected abstract string Suffix { get; }

        public void Process(InspectorNode node, AttributeSpec attribute, ProcessorContext context)
        {
            if (!(node is PropertyNode property) || property.Source.Property == null
                || property.Source.Property.propertyType != SerializedPropertyType.ObjectReference)
            {
                return;
            }

            var source = property.Source;
            for (var i = 0; i < source.TargetCount; i++)
            {
                var value = source.TargetCount == 1 ? property.Source.Property.objectReferenceValue : source.GetValue(i) as UnityEngine.Object;
                if (value != null && EditorUtility.IsPersistent(value) != WantsAssets)
                {
                    attribute.CachedText ??= node.Label + Suffix;
                    node.State.AddMessage(InfoMessageType.Error, attribute.CachedText);
                    return;
                }
            }
        }
    }
}