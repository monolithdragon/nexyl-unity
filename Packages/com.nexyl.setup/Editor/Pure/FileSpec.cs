using System;

namespace Nexyl.Setup.Editor
{
    /// <summary>A file of a profile. The content may contain tokens such as <c>{{PROJECT_NAMESPACE}}</c>.</summary>
    public sealed class FileSpec
    {
        /// <summary>Creates a file entry.</summary>
        /// <param name="target">Project-relative target path.</param>
        /// <param name="content">The file content; LF line endings are used.</param>
        /// <param name="mode">What to do when the file exists.</param>
        public FileSpec(string target, string content, FileWriteMode mode = FileWriteMode.CreateIfMissing)
        {
            Target = target ?? throw new ArgumentNullException(nameof(target));
            Content = content ?? string.Empty;
            Mode = mode;
        }

        /// <summary>Project-relative target path.</summary>
        public string Target { get; }

        /// <summary>The file content.</summary>
        public string Content { get; }

        /// <summary>What to do when the file exists.</summary>
        public FileWriteMode Mode { get; }
    }
}
