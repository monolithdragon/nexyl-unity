namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>Where a type layout came from (D-058 2.).</summary>
    internal enum LayoutSource
    {
        /// <summary>Rows emitted at compile time by Nexyl.Inspector.Generator.</summary>
        Generated = 0,

        /// <summary>Rows read from the type with cached reflection (no generated layout).</summary>
        Reflection = 1,
    }
}
