namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>Visual kind of a member group.</summary>
    internal enum GroupKind
    {
        /// <summary>An intermediate path segment that no attribute declares: a plain vertical container.</summary>
        Plain = 0,
        Foldout,
        Box,
        Horizontal,

        /// <summary>A tab group: a toolbar of its tab pages, one page shown at a time (TabGroup).</summary>
        Tab,

        /// <summary>One page of a tab group.</summary>
        TabPage,
    }
}
