namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>Reads a resolved member slot on one inspected object, without allocating (NFR-04).</summary>
    internal interface IExpressionReader
    {
        /// <summary>Reads <paramref name="slot"/> on <paramref name="target"/>; a missing value is <see cref="ExprValue.Missing"/>.</summary>
        ExprValue Read(object target, int slot);
    }
}
