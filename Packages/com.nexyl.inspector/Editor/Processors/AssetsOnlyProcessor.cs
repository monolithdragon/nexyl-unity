using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>[AssetsOnly]: a scene object is reported as an error.</summary>
    internal sealed class AssetsOnlyProcessor : ObjectScopeProcessor
    {
        public override AttributeKind Kind => AttributeKind.AssetsOnly;

        protected override bool WantsAssets => true;

        protected override string Suffix => " must be an asset, not a scene object.";
    }
}