using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[SceneObjectsOnly]: an asset is reported as an error.</summary>
    internal sealed class SceneObjectsOnlyProcessor : ObjectScopeProcessor
    {
        public override AttributeKind Kind => AttributeKind.SceneObjectsOnly;

        protected override bool WantsAssets => false;

        protected override string Suffix => " must be a scene object, not an asset.";
    }
}