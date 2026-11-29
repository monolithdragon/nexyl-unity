namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>The value kinds a [ShowInInspector] member can be edited as (D-064 4.); everything else is read-only.</summary>
    internal enum MemberValueKind
    {
        Unsupported = 0,
        Int,
        Long,
        Float,
        Double,
        Bool,
        String,
        Enum,
        Object,
    }
}
