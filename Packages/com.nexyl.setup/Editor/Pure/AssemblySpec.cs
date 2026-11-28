using System;
using System.Collections.Generic;

namespace Nexyl.Setup.Editor
{
    /// <summary>An assembly definition of a profile; it becomes <c>&lt;folder&gt;/&lt;name&gt;.asmdef</c>.</summary>
    public sealed class AssemblySpec
    {
        /// <summary>Creates an assembly entry.</summary>
        /// <param name="name">Assembly name (tokens allowed).</param>
        /// <param name="rootNamespace">Root namespace (tokens allowed).</param>
        /// <param name="folder">Project-relative folder of the asmdef.</param>
        /// <param name="references">Referenced assembly names.</param>
        /// <param name="isEditor">True for an editor-only assembly.</param>
        public AssemblySpec(string name, string rootNamespace, string folder, IReadOnlyList<string>? references = null, bool isEditor = false)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            RootNamespace = rootNamespace ?? string.Empty;
            Folder = folder ?? throw new ArgumentNullException(nameof(folder));
            References = references ?? Array.Empty<string>();
            IsEditor = isEditor;
        }

        /// <summary>Assembly name.</summary>
        public string Name { get; }

        /// <summary>Root namespace.</summary>
        public string RootNamespace { get; }

        /// <summary>Project-relative folder.</summary>
        public string Folder { get; }

        /// <summary>Referenced assembly names.</summary>
        public IReadOnlyList<string> References { get; }

        /// <summary>True for an editor-only assembly.</summary>
        public bool IsEditor { get; }
    }
}
