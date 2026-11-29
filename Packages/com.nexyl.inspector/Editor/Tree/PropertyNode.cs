using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Values;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A serialized member or a [ShowInInspector] member, with its value source.</summary>
    internal sealed class PropertyNode : InspectorNode
    {
        public PropertyNode(string name, string label, MemberSpec? spec, IValueSource source)
            : base(name, label, spec)
        {
            Source = source;
        }

        public IValueSource Source { get; }

        /// <summary>The Unity script reference field (always read-only, as in Unity's default inspector).</summary>
        public bool IsScriptField => Name == "m_Script";
    }
}
