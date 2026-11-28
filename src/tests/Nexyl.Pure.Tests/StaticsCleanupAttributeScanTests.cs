using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NUnit.Framework;

namespace Nexyl.Pure.Tests
{
    /// <summary>
    /// D-052, KNOWN_ISSUES K-09: on Unity 7 the UAL0010/UAL0013 analyzers report every type with static fields,
    /// static auto-properties or static field-like events that carries neither <c>[AutoStaticsCleanup]</c> nor
    /// <c>[NoAutoStaticsCleanup]</c>; with <c>-warnaserror+</c> (D-042) this breaks the build. Nexyl static state is
    /// reset by <c>NexylLifecycle</c>, so Nexyl types declare <c>[NoAutoStaticsCleanup]</c>. The sources are parsed
    /// with <c>UNITY_6000_5_OR_NEWER</c> defined, so the attribute in Pure/ files may sit behind that symbol.
    /// </summary>
    internal sealed class StaticsCleanupAttributeScanTests
    {
        private static readonly CSharpParseOptions UnityParseOptions = new CSharpParseOptions(
            LanguageVersion.CSharp9,
            preprocessorSymbols: new[] { "UNITY_6000_5_OR_NEWER", "UNITY_6000_6_OR_NEWER", "UNITY_EDITOR" });

        [Test]
        public void NexylSources_TypesWithStaticState_DeclareStaticsCleanupAttribute()
        {
            var root = RepoPaths.Root();
            var files = Directory.EnumerateFiles(Path.Combine(root, "Packages"), "*.cs", SearchOption.AllDirectories)
                .Concat(Directory.EnumerateDirectories(Path.Combine(root, "Sandbox"))
                    .Select(project => Path.Combine(project, "Assets"))
                    .Where(Directory.Exists)
                    .SelectMany(assets => Directory.EnumerateFiles(assets, "*.cs", SearchOption.AllDirectories)))
                .ToList();

            var violations = new List<string>();
            foreach (var file in files)
            {
                var relative = Path.GetRelativePath(root, file).Replace('\\', '/');
                violations.AddRange(FindViolations(File.ReadAllText(file), relative));
            }

            Assert.That(files, Is.Not.Empty);
            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [TestCase("internal static class A { private static int _count; }")]
        [TestCase("internal static class A { private static readonly object Gate = new object(); }")]
        [TestCase("internal static class A { public static int Count { get; set; } }")]
        [TestCase("internal static class A { public static event System.Action? Changed; }")]
        [TestCase("internal sealed class Outer { private static class Inner { private static int _x; } }")]
        [TestCase("#if UNITY_2099_OR_NEWER\n[NoAutoStaticsCleanup]\n#endif\ninternal static class A { private static int _x; }")]
        public void FindViolations_TypeWithStaticStateWithoutAttribute_ReportsType(string source)
        {
            Assert.That(FindViolations(source, "sample.cs"), Is.Not.Empty, source);
        }

        [TestCase("internal static class A { private const int Size = 4; }")]
        [TestCase("internal static class A { public static int Twice(int x) => x * 2; }")]
        [TestCase("internal static class A { public static int Count => 4; }")]
        [TestCase("internal sealed class A { private int _instance; }")]
        [TestCase("[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]\ninternal static class A { private static int _x; }")]
        [TestCase("#if UNITY_6000_5_OR_NEWER\n[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]\n#endif\ninternal static class A { private static int _x; }")]
        [TestCase("[AutoStaticsCleanup]\ninternal static partial class A { private static int _x; }")]
        public void FindViolations_AllowedType_ReportsNothing(string source)
        {
            Assert.That(FindViolations(source, "sample.cs"), Is.Empty, source);
        }

        private static IEnumerable<string> FindViolations(string source, string path)
        {
            var tree = CSharpSyntaxTree.ParseText(source, UnityParseOptions);
            foreach (var type in tree.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var staticMembers = StaticStateMembers(type).ToList();
                if (staticMembers.Count == 0 || HasCleanupAttribute(type))
                {
                    continue;
                }

                var line = type.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                yield return $"{path}:{line}: type '{type.Identifier.Text}' has static state ({string.Join(", ", staticMembers)}) " +
                             "but no [NoAutoStaticsCleanup] (D-052, K-09)";
            }
        }

        private static IEnumerable<string> StaticStateMembers(TypeDeclarationSyntax type)
        {
            foreach (var member in type.Members)
            {
                switch (member)
                {
                    case FieldDeclarationSyntax field when IsStatic(field.Modifiers) && !field.Modifiers.Any(SyntaxKind.ConstKeyword):
                        foreach (var variable in field.Declaration.Variables)
                        {
                            yield return variable.Identifier.Text;
                        }

                        break;
                    case EventFieldDeclarationSyntax evt when IsStatic(evt.Modifiers):
                        foreach (var variable in evt.Declaration.Variables)
                        {
                            yield return variable.Identifier.Text;
                        }

                        break;
                    case PropertyDeclarationSyntax property when IsStatic(property.Modifiers) && IsAutoProperty(property):
                        yield return property.Identifier.Text;
                        break;
                }
            }
        }

        private static bool IsStatic(SyntaxTokenList modifiers) => modifiers.Any(SyntaxKind.StaticKeyword);

        private static bool IsAutoProperty(PropertyDeclarationSyntax property) =>
            property.AccessorList != null &&
            property.AccessorList.Accessors.All(a => a.Body == null && a.ExpressionBody == null);

        private static bool HasCleanupAttribute(TypeDeclarationSyntax type)
        {
            foreach (var list in type.AttributeLists)
            {
                foreach (var attribute in list.Attributes)
                {
                    var name = attribute.Name.ToString();
                    var simple = name.Substring(name.LastIndexOf('.') + 1);
                    if (simple.EndsWith("Attribute", StringComparison.Ordinal))
                    {
                        simple = simple.Substring(0, simple.Length - "Attribute".Length);
                    }

                    if (simple == "NoAutoStaticsCleanup" || simple == "AutoStaticsCleanup")
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
