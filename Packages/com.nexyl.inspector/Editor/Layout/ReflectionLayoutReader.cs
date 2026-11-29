using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Reads the layout rows of a type with reflection (the fallback when no generated layout exists, D-058 2.).
    /// Produces exactly the rows Nexyl.Inspector.Generator emits: base type first, per type fields, properties, then methods in
    /// declaration order, attributes as <c>["attr", member, kind, arg0, arg1, arg2]</c>.
    /// </summary>
    internal static class ReflectionLayoutReader
    {
        private const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static List<string?[]> ReadRows(Type type)
        {
            var hierarchy = new List<Type>();
            for (var t = type; t != null && !IsUnityOrSystemType(t); t = t.BaseType)
            {
                hierarchy.Insert(0, t);
            }

            var rows = new List<string?[]>();
            foreach (var declaring in hierarchy)
            {
                foreach (var field in declaring.GetFields(Declared))
                {
                    if (!field.IsDefined(typeof(CompilerGeneratedAttribute), false))
                    {
                        AddMember(rows, field, "field");
                    }
                }

                foreach (var property in declaring.GetProperties(Declared))
                {
                    AddMember(rows, property, "property");
                }

                foreach (var method in declaring.GetMethods(Declared))
                {
                    if (!method.IsSpecialName)
                    {
                        AddMember(rows, method, "method");
                    }
                }
            }

            return rows;
        }

        internal static bool IsUnityOrSystemType(Type type)
        {
            var ns = type.Namespace;
            return type == typeof(object) || (ns != null && (ns.StartsWith("UnityEngine", StringComparison.Ordinal) || ns.StartsWith("UnityEditor", StringComparison.Ordinal)));
        }

        private static void AddMember(List<string?[]> rows, MemberInfo member, string kind)
        {
            var opened = false;
            foreach (var attribute in member.GetCustomAttributes(false))
            {
                var row = AttributeRow(member.Name, attribute);
                if (row == null)
                {
                    continue;
                }

                if (!opened)
                {
                    rows.Add(new string?[] { kind, member.Name });
                    opened = true;
                }

                rows.Add(row);
            }
        }

        private static string?[]? AttributeRow(string member, object attribute)
        {
            switch (attribute)
            {
                case ConditionAttribute c:
                    return Row(member, attribute, c.Condition, null, null);
                case ReadOnlyAttribute _:
                    return Row(member, attribute, null, null, null);
                case RequiredAttribute r:
                    return Row(member, attribute, r.Message, null, null);
                case InfoBoxAttribute i:
                    return Row(member, attribute, i.Message, ((int)i.MessageType).ToString(CultureInfo.InvariantCulture), i.VisibleIf);
                case OnValueChangedAttribute o:
                    return Row(member, attribute, o.Method, null, null);
                case FoldoutGroupAttribute f:
                    return Row(member, attribute, f.GroupPath, f.Expanded ? "true" : "false", null);
                case BoxGroupAttribute b:
                    return Row(member, attribute, b.GroupPath, b.ShowLabel ? "true" : "false", null);
                case HorizontalGroupAttribute h:
                    return Row(member, attribute, h.GroupPath, h.Width.ToString("R", CultureInfo.InvariantCulture), null);
                case ButtonAttribute button:
                    return Row(member, attribute, button.Label, null, null);
                case ShowInInspectorAttribute _:
                    return Row(member, attribute, null, null, null);
                case ValueDropdownAttribute v:
                    return Row(member, attribute, v.ValuesMember, null, null);
                case ValidateInputAttribute v:
                    return Row(member, attribute, v.Condition, v.Message, null);
                case TabGroupAttribute tab:
                    return Row(member, attribute, tab.GroupPath, tab.Tab, null);
                case InlineEditorAttribute inline:
                    return Row(member, attribute, inline.Expanded ? "true" : "false", null, null);
                case MinMaxSliderAttribute m:
                    return Row(member, attribute, m.Min.ToString("R", CultureInfo.InvariantCulture), m.Max.ToString("R", CultureInfo.InvariantCulture), null);
                case PreviewFieldAttribute preview:
                    return Row(member, attribute, preview.Height.ToString("R", CultureInfo.InvariantCulture), null, null);
                case TypePickerAttribute _:
                case AssetsOnlyAttribute _:
                case SceneObjectsOnlyAttribute _:
                    return Row(member, attribute, null, null, null);
                default:
                    return null;
            }
        }

        private static string?[] Row(string member, object attribute, string? a0, string? a1, string? a2)
        {
            var name = attribute.GetType().Name;
            var kind = name.EndsWith("Attribute", StringComparison.Ordinal) ? name.Substring(0, name.Length - "Attribute".Length) : name;
            return new[] { "attr", member, kind, a0, a1, a2 };
        }
    }
}
