using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Nexyl.Inspector.Generator
{
    /// <summary>
    /// Nexyl inspector generator (D-058, D-059). For every non-generic, non-abstract MonoBehaviour or ScriptableObject
    /// type that has (or inherits) Nexyl inspector attributes, it emits, behind <c>#if UNITY_EDITOR</c>:
    /// <list type="bullet">
    /// <item>a per-type <c>[CustomEditor(typeof(T))]</c> editor that asks <c>NexylEditorHook</c> for its UI (level 1);</item>
    /// <item>a layout class (format <see cref="FormatVersion"/>): rows describing the attributed members, and switch-based
    /// accessors for bool conditions and parameterless methods, and (format 2) typed readers for the first-level
    /// members of "@..." expressions (D-062 7.), without reflection.</item>
    /// </list>
    /// </summary>
    /// <remarks>
    /// The generated code has no static fields (UAL0010-free on Unity 7) and only uses public Unity API. The layout is
    /// nested into the type when the type and all its containing types are partial, so private members are reachable;
    /// otherwise accessors are emitted only for members accessible from the assembly, and the editor falls back to
    /// cached reflection for the others. Runs only for assemblies that reference Nexyl.Inspector (defense in depth to
    /// Unity's own analyzer scoping, D-041), never for Nexyl.Inspector itself.
    /// </remarks>
    [Generator(LanguageNames.CSharp)]
    public sealed class NexylInspectorGenerator : IIncrementalGenerator
    {
        internal const int FormatVersion = 2;
        internal const string RuntimeAssemblyName = "Nexyl.Inspector";
        internal const string AttributeNamespace = "Nexyl.Inspector";
        internal const string PropertyAttributeBase = "Nexyl.Inspector.NexylPropertyAttribute";
        internal const string ButtonAttribute = "Nexyl.Inspector.ButtonAttribute";
        internal const string ShowInInspectorAttribute = "Nexyl.Inspector.ShowInInspectorAttribute";
        internal const string GeneratedNamespace = "Nexyl.Generated";

        private static readonly string[] ConditionKinds = { "ShowIf", "HideIf", "EnableIf", "DisableIf", "ValidateInput" };

        /// <inheritdoc />
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var outputs = context.CompilationProvider.Select((compilation, token) => Collect(compilation, token));
            context.RegisterSourceOutput(outputs, (production, files) =>
            {
                foreach (var file in files)
                {
                    production.AddSource(file.Key, SourceText.From(file.Value, Encoding.UTF8));
                }
            });
        }

        internal static ImmutableArray<KeyValuePair<string, string>> Collect(Compilation compilation, System.Threading.CancellationToken token)
        {
            if (!Applies(compilation))
            {
                return ImmutableArray<KeyValuePair<string, string>>.Empty;
            }

            var types = new List<INamedTypeSymbol>();
            CollectTypes(compilation.Assembly.GlobalNamespace, types);
            types.Sort((a, b) => string.CompareOrdinal(a.ToDisplayString(), b.ToDisplayString()));
            var result = ImmutableArray.CreateBuilder<KeyValuePair<string, string>>();
            foreach (var type in types)
            {
                token.ThrowIfCancellationRequested();
                var model = TypeModel.TryCreate(compilation, type);
                if (model != null)
                {
                    result.Add(new KeyValuePair<string, string>(model.HintName, Render(model)));
                }
            }

            return result.ToImmutable();
        }

        internal static bool Applies(Compilation compilation)
        {
            if (compilation.AssemblyName == RuntimeAssemblyName)
            {
                return false;
            }

            foreach (var reference in compilation.ReferencedAssemblyNames)
            {
                if (reference.Name == RuntimeAssemblyName)
                {
                    return compilation.GetTypeByMetadataName(PropertyAttributeBase) != null;
                }
            }

            return false;
        }

        private static void CollectTypes(INamespaceOrTypeSymbol container, List<INamedTypeSymbol> result)
        {
            foreach (var member in container.GetMembers())
            {
                if (member is INamespaceSymbol ns)
                {
                    CollectTypes(ns, result);
                }
                else if (member is INamedTypeSymbol type && type.TypeKind == TypeKind.Class)
                {
                    result.Add(type);
                    CollectTypes(type, result);
                }
            }
        }

        internal static string Render(TypeModel model)
        {
            var sb = new StringBuilder();
            sb.Append("// <auto-generated/>\n");
            sb.Append("// Nexyl inspector generator, layout format ").Append(FormatVersion.ToString(CultureInfo.InvariantCulture)).Append(". Do not edit.\n");
            sb.Append("#if UNITY_EDITOR\n");
            sb.Append("#nullable disable\n");
            sb.Append("namespace ").Append(GeneratedNamespace).Append('\n');
            sb.Append("{\n");
            sb.Append("    [global::UnityEditor.CustomEditor(typeof(").Append(model.TypeRef).Append("))]\n");
            sb.Append("    [global::UnityEditor.CanEditMultipleObjects]\n");
            sb.Append("    internal sealed class ").Append(model.MangledName).Append("_NexylEditor : global::UnityEditor.Editor\n");
            sb.Append("    {\n");
            sb.Append("        public override global::UnityEngine.UIElements.VisualElement CreateInspectorGUI()\n");
            sb.Append("        {\n");
            sb.Append("            return global::Nexyl.Inspector.NexylEditorHook.CreateInspector(this);\n");
            sb.Append("        }\n");
            sb.Append("    }\n");
            if (!model.NestLayout)
            {
                RenderLayout(sb, model, "    ", model.MangledName + "_NexylLayout");
            }

            sb.Append("}\n");
            if (model.NestLayout)
            {
                var indent = "";
                if (!model.Type.ContainingNamespace.IsGlobalNamespace)
                {
                    sb.Append("namespace ").Append(model.Type.ContainingNamespace.ToDisplayString()).Append('\n').Append("{\n");
                    indent = "    ";
                }

                var containers = new List<INamedTypeSymbol>();
                for (var t = model.Type; t != null; t = t.ContainingType)
                {
                    containers.Insert(0, t);
                }

                foreach (var c in containers)
                {
                    sb.Append(indent).Append("partial class ").Append(c.Name).Append('\n').Append(indent).Append("{\n");
                    indent += "    ";
                }

                RenderLayout(sb, model, indent, "__NexylInspectorLayout");
                for (var i = 0; i < containers.Count; i++)
                {
                    indent = indent.Substring(4);
                    sb.Append(indent).Append("}\n");
                }

                if (!model.Type.ContainingNamespace.IsGlobalNamespace)
                {
                    sb.Append("}\n");
                }
            }

            sb.Append("#endif\n");
            return sb.ToString();
        }

        private static void RenderLayout(StringBuilder sb, TypeModel model, string indent, string className)
        {
            var i2 = indent + "    ";
            var i3 = i2 + "    ";
            var i4 = i3 + "    ";
            sb.Append(indent).Append("[global::Nexyl.Inspector.NexylGeneratedLayout(typeof(").Append(model.TypeRef).Append("), ")
                .Append(FormatVersion.ToString(CultureInfo.InvariantCulture)).Append(")]\n");
            sb.Append(indent).Append("internal static class ").Append(className).Append('\n').Append(indent).Append("{\n");

            sb.Append(i2).Append("public static string[][] GetRows()\n").Append(i2).Append("{\n");
            sb.Append(i3).Append("return new string[][]\n").Append(i3).Append("{\n");
            foreach (var row in model.Rows)
            {
                sb.Append(i4).Append("new string[] { ");
                for (var c = 0; c < row.Length; c++)
                {
                    if (c > 0)
                    {
                        sb.Append(", ");
                    }

                    sb.Append(row[c] == null ? "null" : SymbolDisplay.FormatLiteral(row[c]!, true));
                }

                sb.Append(" },\n");
            }

            sb.Append(i3).Append("};\n").Append(i2).Append("}\n\n");

            sb.Append(i2).Append("public static bool TryGetBool(object target, string member, out bool value)\n").Append(i2).Append("{\n");
            if (model.Conditions.Count > 0)
            {
                sb.Append(i3).Append("switch (member)\n").Append(i3).Append("{\n");
                foreach (var c in model.Conditions)
                {
                    sb.Append(i4).Append("case ").Append(SymbolDisplay.FormatLiteral(c.Key, true)).Append(": value = ").Append(c.Value).Append("; return true;\n");
                }

                sb.Append(i3).Append("}\n");
            }

            sb.Append(i3).Append("value = false;\n").Append(i3).Append("return false;\n").Append(i2).Append("}\n\n");

            RenderReader(sb, i2, "TryGetNumber", "double", "0d", model.Numbers);
            RenderReader(sb, i2, "TryGetEnum", "long", "0L", model.Enums);
            RenderReader(sb, i2, "TryGetString", "string", "null", model.Strings);
            RenderReader(sb, i2, "TryGetObject", "bool", "false", model.Objects);

            sb.Append(i2).Append("public static bool TryInvoke(object target, string method)\n").Append(i2).Append("{\n");
            if (model.Invokers.Count > 0)
            {
                sb.Append(i3).Append("switch (method)\n").Append(i3).Append("{\n");
                foreach (var c in model.Invokers)
                {
                    sb.Append(i4).Append("case ").Append(SymbolDisplay.FormatLiteral(c.Key, true)).Append(": ").Append(c.Value).Append("; return true;\n");
                }

                sb.Append(i3).Append("}\n");
            }

            sb.Append(i3).Append("return false;\n").Append(i2).Append("}\n");
            sb.Append(indent).Append("}\n");
        }

        private static void RenderReader(StringBuilder sb, string indent, string name, string valueType, string defaultValue, List<KeyValuePair<string, string>> cases)
        {
            var i3 = indent + "    ";
            var i4 = i3 + "    ";
            sb.Append(indent).Append("public static bool ").Append(name).Append("(object target, string member, out ").Append(valueType).Append(" value)\n")
                .Append(indent).Append("{\n");
            if (cases.Count > 0)
            {
                sb.Append(i3).Append("switch (member)\n").Append(i3).Append("{\n");
                foreach (var c in cases)
                {
                    sb.Append(i4).Append("case ").Append(SymbolDisplay.FormatLiteral(c.Key, true)).Append(": value = ").Append(c.Value).Append("; return true;\n");
                }

                sb.Append(i3).Append("}\n");
            }

            sb.Append(i3).Append("value = ").Append(defaultValue).Append(";\n").Append(i3).Append("return false;\n").Append(indent).Append("}\n\n");
        }

        /// <summary>Everything the generator emits for one inspected type.</summary>
        internal sealed class TypeModel
        {
            private TypeModel(INamedTypeSymbol type)
            {
                Type = type;
                TypeRef = "global::" + type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", "");
                MangledName = Mangle(type);
                HintName = type.ToDisplayString().Replace('.', '_').Replace('+', '_') + ".NexylInspector.g.cs";
            }

            public INamedTypeSymbol Type { get; }

            public string TypeRef { get; }

            public string MangledName { get; }

            public string HintName { get; }

            public bool NestLayout { get; private set; }

            public List<string?[]> Rows { get; } = new List<string?[]>();

            public List<KeyValuePair<string, string>> Conditions { get; } = new List<KeyValuePair<string, string>>();

            public List<KeyValuePair<string, string>> Invokers { get; } = new List<KeyValuePair<string, string>>();

            public List<KeyValuePair<string, string>> Numbers { get; } = new List<KeyValuePair<string, string>>();

            public List<KeyValuePair<string, string>> Enums { get; } = new List<KeyValuePair<string, string>>();

            public List<KeyValuePair<string, string>> Strings { get; } = new List<KeyValuePair<string, string>>();

            public List<KeyValuePair<string, string>> Objects { get; } = new List<KeyValuePair<string, string>>();

            public static TypeModel? TryCreate(Compilation compilation, INamedTypeSymbol type)
            {
                if (type.IsAbstract || type.IsGenericType || type.IsStatic || !IsInspectable(type) || !IsReachable(type))
                {
                    return null;
                }

                var hierarchy = new List<INamedTypeSymbol>();
                for (var t = type; t != null && !IsUnityBase(t); t = t.BaseType)
                {
                    hierarchy.Insert(0, t);
                }

                var model = new TypeModel(type) { NestLayout = AllPartial(type) };
                var conditionNames = new List<string>();
                var invokeNames = new List<string>();
                var expressionNames = new List<string>();
                foreach (var declaring in hierarchy)
                {
                    // Fields first, then methods, each in declaration order: the editor's reflection reader produces the
                    // same order, so generated and reflected layouts are comparable row by row.
                    var ordered = declaring.GetMembers().Where(m => m is IFieldSymbol)
                        .Concat(declaring.GetMembers().Where(m => m is IPropertySymbol))
                        .Concat(declaring.GetMembers().Where(m => m is IMethodSymbol));
                    foreach (var member in ordered)
                    {
                        if (member.IsImplicitlyDeclared)
                        {
                            continue;
                        }

                        var attributes = NexylAttributes(member);
                        if (attributes.Count == 0)
                        {
                            continue;
                        }

                        model.Rows.Add(new string?[] { member is IMethodSymbol ? "method" : member is IPropertySymbol ? "property" : "field", member.Name });
                        foreach (var attribute in attributes)
                        {
                            var row = AttributeRow(member.Name, attribute);
                            model.Rows.Add(row);
                            CollectReferences(row, conditionNames, invokeNames, expressionNames);
                        }

                        if (member is IMethodSymbol && attributes.Any(a => a.AttributeClass!.ToDisplayString() == ButtonAttribute))
                        {
                            AddUnique(invokeNames, member.Name);
                        }
                    }
                }

                if (model.Rows.Count == 0)
                {
                    return null;
                }

                var within = model.NestLayout ? (ISymbol)type : compilation.Assembly;
                foreach (var name in conditionNames)
                {
                    var access = BoolAccess(compilation, type, name, within);
                    if (access != null)
                    {
                        model.Conditions.Add(new KeyValuePair<string, string>(name, access));
                    }
                }

                foreach (var name in expressionNames)
                {
                    AddExpressionReader(model, compilation, type, name, within);
                }

                foreach (var name in invokeNames)
                {
                    var call = InvokeCall(compilation, type, name, within);
                    if (call != null)
                    {
                        model.Invokers.Add(new KeyValuePair<string, string>(name, call));
                    }
                }

                return model;
            }

            private static bool IsInspectable(INamedTypeSymbol type)
            {
                for (var t = type.BaseType; t != null; t = t.BaseType)
                {
                    var name = t.ToDisplayString();
                    if (name == "UnityEngine.MonoBehaviour" || name == "UnityEngine.ScriptableObject")
                    {
                        return true;
                    }
                }

                return false;
            }

            private static bool IsUnityBase(INamedTypeSymbol t)
            {
                return t.ContainingNamespace != null && t.ContainingNamespace.ToDisplayString().StartsWith("UnityEngine", StringComparison.Ordinal);
            }

            private static bool IsReachable(INamedTypeSymbol type)
            {
                for (var t = type; t != null; t = t.ContainingType)
                {
                    if (t.DeclaredAccessibility == Accessibility.Private || t.DeclaredAccessibility == Accessibility.Protected
                        || t.DeclaredAccessibility == Accessibility.ProtectedAndInternal)
                    {
                        return false;
                    }
                }

                return true;
            }

            private static bool AllPartial(INamedTypeSymbol type)
            {
                for (var t = type; t != null; t = t.ContainingType)
                {
                    if (t.DeclaringSyntaxReferences.Length == 0)
                    {
                        return false;
                    }

                    foreach (var reference in t.DeclaringSyntaxReferences)
                    {
                        if (!(reference.GetSyntax() is TypeDeclarationSyntax syntax) || !syntax.Modifiers.Any(m => m.IsKind(SyntaxKind.PartialKeyword)))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            private static List<AttributeData> NexylAttributes(ISymbol member)
            {
                var result = new List<AttributeData>();
                if (!(member is IFieldSymbol) && !(member is IMethodSymbol) && !(member is IPropertySymbol))
                {
                    return result;
                }

                foreach (var attribute in member.GetAttributes())
                {
                    var cls = attribute.AttributeClass;
                    if (cls == null || cls.ContainingNamespace == null || cls.ContainingNamespace.ToDisplayString() != AttributeNamespace)
                    {
                        continue;
                    }

                    if (cls.ToDisplayString() == ButtonAttribute || cls.ToDisplayString() == ShowInInspectorAttribute || DerivesFrom(cls, PropertyAttributeBase))
                    {
                        result.Add(attribute);
                    }
                }

                return result;
            }

            private static bool DerivesFrom(INamedTypeSymbol type, string baseName)
            {
                for (var t = type.BaseType; t != null; t = t.BaseType)
                {
                    if (t.ToDisplayString() == baseName)
                    {
                        return true;
                    }
                }

                return false;
            }

            // Row: "attr", member, kind, a0, a1, a2. a0/a1 are the constructor arguments in order, a2 is InfoBox.VisibleIf.
            private static string?[] AttributeRow(string member, AttributeData attribute)
            {
                var name = attribute.AttributeClass!.Name;
                var kind = name.EndsWith("Attribute", StringComparison.Ordinal) ? name.Substring(0, name.Length - "Attribute".Length) : name;
                var row = new string?[] { "attr", member, kind, null, null, null };
                var args = attribute.ConstructorArguments;
                for (var i = 0; i < args.Length && i < 2; i++)
                {
                    row[3 + i] = Format(args[i]);
                }

                foreach (var named in attribute.NamedArguments)
                {
                    if (named.Key == "VisibleIf")
                    {
                        row[5] = Format(named.Value);
                    }
                }

                return row;
            }

            private static string? Format(TypedConstant constant)
            {
                if (constant.IsNull || constant.Value == null)
                {
                    return null;
                }

                switch (constant.Value)
                {
                    case bool b:
                        return b ? "true" : "false";
                    case float f:
                        return f.ToString("R", CultureInfo.InvariantCulture);
                    case double d:
                        return d.ToString("R", CultureInfo.InvariantCulture);
                    case string s:
                        return s;
                    case IFormattable formattable:
                        return formattable.ToString(null, CultureInfo.InvariantCulture);
                    default:
                        return constant.Value.ToString();
                }
            }

            private static void CollectReferences(string?[] row, List<string> conditions, List<string> invokes, List<string> expressions)
            {
                var kind = row[2];
                for (var i = 3; i < row.Length; i++)
                {
                    CollectExpressionNames(row[i], expressions);
                }

                if (Array.IndexOf(ConditionKinds, kind) >= 0 && IsMemberName(row[3]))
                {
                    AddUnique(conditions, row[3]!);
                }
                else if (kind == "InfoBox" && IsMemberName(row[5]))
                {
                    AddUnique(conditions, row[5]!);
                }
                else if (kind == "OnValueChanged" && IsMemberName(row[3]))
                {
                    AddUnique(invokes, row[3]!);
                }
            }

            // The first identifier of every member path in a "@..." text ("a" in "a.b"); the editor resolves the rest.
            // Only a hint: the editor's own parser decides what is valid (D-062 7.).
            private static void CollectExpressionNames(string? text, List<string> names)
            {
                if (text == null || text.Length < 2 || text[0] != '@')
                {
                    return;
                }

                var previous = default(SyntaxToken);
                foreach (var token in SyntaxFactory.ParseTokens(text.Substring(1)))
                {
                    if (token.IsKind(SyntaxKind.IdentifierToken) && !previous.IsKind(SyntaxKind.DotToken))
                    {
                        AddUnique(names, token.ValueText);
                    }

                    previous = token;
                }
            }

            private static void AddExpressionReader(TypeModel model, Compilation compilation, INamedTypeSymbol type, string name, ISymbol within)
            {
                var access = ValueAccess(compilation, type, name, within, out var valueType);
                if (access == null || valueType == null || valueType.TypeKind == TypeKind.TypeParameter)
                {
                    return;
                }

                if (valueType.SpecialType == SpecialType.System_Boolean)
                {
                    if (!model.Conditions.Any(c => c.Key == name))
                    {
                        model.Conditions.Add(new KeyValuePair<string, string>(name, access));
                    }
                }
                else if (valueType.TypeKind == TypeKind.Enum)
                {
                    model.Enums.Add(new KeyValuePair<string, string>(name, "(long)" + access));
                }
                else if (IsNumber(valueType.SpecialType))
                {
                    model.Numbers.Add(new KeyValuePair<string, string>(name, "(double)" + access));
                }
                else if (valueType.SpecialType == SpecialType.System_String)
                {
                    model.Strings.Add(new KeyValuePair<string, string>(name, access));
                }
                else if (valueType.IsReferenceType)
                {
                    // The declared type's own == operator: Unity's null check for Unity objects.
                    model.Objects.Add(new KeyValuePair<string, string>(name, access + " != null"));
                }
            }

            private static bool IsNumber(SpecialType type)
            {
                switch (type)
                {
                    case SpecialType.System_SByte:
                    case SpecialType.System_Byte:
                    case SpecialType.System_Int16:
                    case SpecialType.System_UInt16:
                    case SpecialType.System_Int32:
                    case SpecialType.System_UInt32:
                    case SpecialType.System_Int64:
                    case SpecialType.System_UInt64:
                    case SpecialType.System_Single:
                    case SpecialType.System_Double:
                    case SpecialType.System_Decimal:
                        return true;
                    default:
                        return false;
                }
            }

            private static string? ValueAccess(Compilation compilation, INamedTypeSymbol type, string name, ISymbol within, out ITypeSymbol? valueType)
            {
                valueType = null;
                for (var t = type; t != null && !IsUnityBase(t); t = t.BaseType)
                {
                    foreach (var member in t.GetMembers(name))
                    {
                        if (!compilation.IsSymbolAccessibleWithin(member, within, member.IsStatic ? null : type))
                        {
                            continue;
                        }

                        var receiver = member.IsStatic ? TypeRefOf(t) : "((" + TypeRefOf(type) + ")target)";
                        switch (member)
                        {
                            case IFieldSymbol f:
                                valueType = f.Type;
                                return "(" + receiver + "." + name + ")";
                            case IPropertySymbol p when p.GetMethod != null && p.Parameters.Length == 0
                                                       && compilation.IsSymbolAccessibleWithin(p.GetMethod, within, p.IsStatic ? null : type):
                                valueType = p.Type;
                                return "(" + receiver + "." + name + ")";
                            case IMethodSymbol m when !m.ReturnsVoid && m.Parameters.Length == 0 && !m.IsGenericMethod && m.MethodKind == MethodKind.Ordinary:
                                valueType = m.ReturnType;
                                return "(" + receiver + "." + name + "())";
                        }
                    }
                }

                return null;
            }

            private static bool IsMemberName(string? text)
            {
                return text != null && text.Length > 0 && SyntaxFacts.IsValidIdentifier(text);
            }

            private static void AddUnique(List<string> list, string value)
            {
                if (!list.Contains(value))
                {
                    list.Add(value);
                }
            }

            private static string? BoolAccess(Compilation compilation, INamedTypeSymbol type, string name, ISymbol within)
            {
                for (var t = type; t != null && !IsUnityBase(t); t = t.BaseType)
                {
                    foreach (var member in t.GetMembers(name))
                    {
                        if (!compilation.IsSymbolAccessibleWithin(member, within, member.IsStatic ? null : type))
                        {
                            continue;
                        }

                        var receiver = member.IsStatic ? TypeRefOf(t) : "((" + TypeRefOf(type) + ")target)";
                        switch (member)
                        {
                            case IFieldSymbol f when f.Type.SpecialType == SpecialType.System_Boolean:
                                return receiver + "." + name;
                            case IPropertySymbol p when p.Type.SpecialType == SpecialType.System_Boolean && p.GetMethod != null && p.Parameters.Length == 0
                                                       && compilation.IsSymbolAccessibleWithin(p.GetMethod, within, p.IsStatic ? null : type):
                                return receiver + "." + name;
                            case IMethodSymbol m when m.ReturnType.SpecialType == SpecialType.System_Boolean && m.Parameters.Length == 0 && !m.IsGenericMethod:
                                return receiver + "." + name + "()";
                        }
                    }
                }

                return null;
            }

            private static string? InvokeCall(Compilation compilation, INamedTypeSymbol type, string name, ISymbol within)
            {
                for (var t = type; t != null && !IsUnityBase(t); t = t.BaseType)
                {
                    foreach (var member in t.GetMembers(name))
                    {
                        if (member is IMethodSymbol m && m.Parameters.Length == 0 && !m.IsGenericMethod && m.MethodKind == MethodKind.Ordinary
                            && compilation.IsSymbolAccessibleWithin(m, within, m.IsStatic ? null : type))
                        {
                            return (m.IsStatic ? TypeRefOf(t) : "((" + TypeRefOf(type) + ")target)") + "." + name + "()";
                        }
                    }
                }

                return null;
            }

            private static string TypeRefOf(INamedTypeSymbol type)
            {
                return "global::" + type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", "");
            }

            private static string Mangle(INamedTypeSymbol type)
            {
                var sb = new StringBuilder();
                foreach (var ch in type.ToDisplayString())
                {
                    sb.Append(char.IsLetterOrDigit(ch) ? ch : '_');
                }

                return sb.ToString();
            }
        }
    }
}
