using System;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Values;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>A serialized member or a [ShowInInspector] member, with its value source.</summary>
    internal sealed class PropertyNode : InspectorNode
    {
        public PropertyNode(string name, string label, MemberSpec? spec, IValueSource source, Type? ownerType = null, string? fieldName = null)
            : base(name, label, spec)
        {
            Source = source;
            OwnerType = ownerType;
            FieldName = fieldName ?? name;
        }

        public IValueSource Source { get; }

        /// <summary>The type that declares the member; null for the inspected type itself.</summary>
        public Type? OwnerType { get; }

        /// <summary>The member name in <see cref="OwnerType"/> (for nested members <see cref="InspectorNode.Name"/> is the full path).</summary>
        public string FieldName { get; }

        /// <summary>The Unity script reference field (always read-only, as in Unity's default inspector).</summary>
        public bool IsScriptField => Name == "m_Script";
    }
}