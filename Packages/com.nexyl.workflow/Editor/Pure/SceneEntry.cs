namespace Nexyl.Workflow.Editor
{
    /// <summary>One scene in the scene switcher (FR-WF-03).</summary>
    public sealed class SceneEntry
    {
        /// <summary>Creates an entry.</summary>
        /// <param name="path">Project-relative scene path.</param>
        /// <param name="buildIndex">Build index of an enabled build scene, or -1.</param>
        public SceneEntry(string path, int buildIndex)
        {
            Path = path;
            BuildIndex = buildIndex;
            var start = path.LastIndexOf('/') + 1;
            var dot = path.LastIndexOf('.');
            Name = dot > start ? path.Substring(start, dot - start) : path.Substring(start);
        }

        /// <summary>Project-relative path.</summary>
        public string Path { get; }

        /// <summary>The file name without extension.</summary>
        public string Name { get; }

        /// <summary>Build index, or -1 when the scene is not an enabled build scene.</summary>
        public int BuildIndex { get; }

        /// <summary>True for an enabled build scene.</summary>
        public bool IsInBuild => BuildIndex >= 0;
    }
}
