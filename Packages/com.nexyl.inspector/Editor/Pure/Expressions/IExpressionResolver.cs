using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Expressions
{
    /// <summary>
    /// Resolves member paths of an inspected type at bind time (D-062 2.). Implemented by the editor's member accessor
    /// with generated accessors or compiled delegates; the expression code itself never uses reflection.
    /// </summary>
    internal interface IExpressionResolver
    {
        /// <summary>
        /// Resolves a member path ("a" or "a.b"). On success returns a slot for <see cref="IExpressionReader.Read"/>,
        /// the static type, and for enums a key that identifies the enum type. On failure returns a one-sentence reason.
        /// </summary>
        bool TryResolve(IReadOnlyList<string> path, out int slot, out ExprType type, out string? enumKey, out string? reason);

        /// <summary>Resolves an enum literal ("Mode.Fast") within the enum type identified by <paramref name="enumKey"/>.</summary>
        bool TryResolveEnumLiteral(string enumKey, IReadOnlyList<string> path, out long value);
    }
}
