using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>
    /// L1 audit of the inspector write rule (P06-T06, FR-INS-05, ARCHITECTURE.md 7.1) over the sources of
    /// Nexyl.Inspector.Editor: Unity-serialized data is written only through IValueSource / SerializedProperty,
    /// never with reflection; every method call is preceded by Undo.RecordObjects on all targets.
    /// </summary>
    internal sealed class InspectorWriteRuleScanTests
    {
        private static readonly CSharpParseOptions Options = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: new[] { "UNITY_EDITOR" });

        private static IEnumerable<(string Path, SyntaxNode Root)> EditorSources()
        {
            var editor = Path.Combine(RepoPaths.Root(), "Packages", "com.nexyl.inspector", "Editor");
            foreach (var file in Directory.EnumerateFiles(editor, "*.cs", SearchOption.AllDirectories))
            {
                yield return (Path.GetRelativePath(RepoPaths.Root(), file).Replace(Path.DirectorySeparatorChar, '/'),
                    CSharpSyntaxTree.ParseText(File.ReadAllText(file), Options).GetRoot());
            }
        }

        [Test]
        public void InspectorEditor_HasNoReflectionWrites()
        {
            var violations = new List<string>();
            foreach (var (path, root) in EditorSources())
            {
                foreach (var call in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    if (!(call.Expression is MemberAccessExpressionSyntax access))
                    {
                        continue;
                    }

                    var name = access.Name.Identifier.Text;
                    var receiver = access.Expression.ToString();
                    if ((name == "SetValue" || name == "SetValueDirect" || name == "SetRawConstantValue")
                        && !receiver.EndsWith("Source", StringComparison.OrdinalIgnoreCase))
                    {
                        violations.Add(path + ": " + call);
                    }

                    if (name == "RecordObject" && receiver == "Undo")
                    {
                        violations.Add(path + ": Undo.RecordObject records one object; use Undo.RecordObjects on every target: " + call);
                    }
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void InspectorActions_RecordUndoBeforeEveryMethodCall()
        {
            var actions = EditorSources().Single(s => s.Path.EndsWith("Tree/InspectorActions.cs", StringComparison.Ordinal)).Root.ToString();

            var record = actions.IndexOf("Undo.RecordObjects(targets", StringComparison.Ordinal);
            var call = actions.IndexOf("access.TryInvoke(target", StringComparison.Ordinal);
            var prefab = actions.IndexOf("PrefabUtility.RecordPrefabInstancePropertyModifications(target)", StringComparison.Ordinal);

            Assert.That(record, Is.GreaterThan(0));
            Assert.That(call, Is.GreaterThan(record), "Undo.RecordObjects runs before the call");
            Assert.That(prefab, Is.GreaterThan(0), "prefab instance modifications are recorded");
        }

        [TestCase("field.SetValue(target, 1);")]
        [TestCase("info.SetValueDirect(r, 1);")]
        [TestCase("Undo.RecordObject(target, \"x\");")]
        public void Scan_RecognizesForbiddenWrite(string statement)
        {
            var root = CSharpSyntaxTree.ParseText("class A { void M() { " + statement + " } }", Options).GetRoot();
            var calls = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Select(c => (MemberAccessExpressionSyntax)c.Expression)
                .Where(a => (a.Name.Identifier.Text.StartsWith("SetValue", StringComparison.Ordinal) && !a.Expression.ToString().EndsWith("Source", StringComparison.OrdinalIgnoreCase))
                    || (a.Name.Identifier.Text == "RecordObject" && a.Expression.ToString() == "Undo"));

            Assert.That(calls, Is.Not.Empty);
        }
    }
}
