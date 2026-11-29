using System.Collections.Generic;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// The Nexyl attributes of one inspected type, parsed from layout rows (formats 1 and 2 share the rows; format 2
    /// adds typed expression readers to the generated class, D-062 7.). Generated and reflected layouts
    /// produce the same rows, so one parser serves both (D-058 2.):
    /// <list type="bullet">
    /// <item><c>["field", name]</c>, <c>["property", name]</c> (format 2) or <c>["method", name]</c> opens a member;</item>
    /// <item><c>["attr", member, kind, arg0, arg1, arg2]</c> adds an attribute to an opened member.</item>
    /// </list>
    /// Unknown row kinds and attributes of unopened members are ignored, so newer generators stay readable.
    /// </summary>
    internal sealed class TypeLayout
    {
        /// <summary>The newest generated layout format this editor reads.</summary>
        public const int FormatVersion = 2;

        /// <summary>The oldest generated layout format this editor still reads.</summary>
        public const int MinFormatVersion = 1;

        private readonly List<MemberSpec> _members = new List<MemberSpec>();
        private readonly Dictionary<string, MemberSpec> _byName = new Dictionary<string, MemberSpec>();

        private TypeLayout(string typeName, LayoutSource source)
        {
            TypeName = typeName;
            Source = source;
        }

        public string TypeName { get; }

        public LayoutSource Source { get; }

        /// <summary>Attributed members: fields, then properties, then methods, base type first (the generator's order).</summary>
        public IReadOnlyList<MemberSpec> Members => _members;

        public static TypeLayout FromRows(string typeName, LayoutSource source, IReadOnlyList<string?[]> rows)
        {
            var layout = new TypeLayout(typeName, source);
            for (var i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                if (row == null || row.Length < 2 || row[0] == null || row[1] == null)
                {
                    continue;
                }

                var kind = row[0]!;
                var name = row[1]!;
                if (kind == "field" || kind == "method" || kind == "property")
                {
                    if (!layout._byName.ContainsKey(name))
                    {
                        var member = new MemberSpec(name, kind == "method", kind == "property");
                        layout._members.Add(member);
                        layout._byName.Add(name, member);
                    }
                }
                else if (kind == "attr" && row.Length >= 3 && row[2] != null && layout._byName.TryGetValue(name, out var owner))
                {
                    owner.Add(new AttributeSpec(row[2]!, Cell(row, 3), Cell(row, 4), Cell(row, 5)));
                }
            }

            return layout;
        }

        public bool TryGetMember(string name, out MemberSpec? member)
        {
            if (_byName.TryGetValue(name, out var found))
            {
                member = found;
                return true;
            }

            member = null;
            return false;
        }

        private static string? Cell(string?[] row, int index) => index < row.Length ? row[index] : null;
    }
}
