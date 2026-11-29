using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>
    /// D-062 4.: the expression language cannot run arbitrary code. Its sources use no reflection, no type lookup by
    /// name and no dynamic invocation; the editor resolver never looks a type up from a string.
    /// </summary>
    internal sealed class ExpressionSafetyScanTests
    {
        private static readonly Regex TypeLookup = new Regex(@"\.GetType\s*\(\s*[^)\s]|\bActivator\b|\bAssembly\s*\.\s*Load");

        private static readonly Regex Reflection = new Regex(@"System\.Reflection|\.Invoke\s*\(|\bDynamicInvoke\b|\bdynamic\b|System\.Linq\.Expressions");

        [Test]
        public void ExpressionSources_UseNoReflectionOrTypeLookup()
        {
            var dir = Path.Combine(RepoPaths.Root(), "Packages", "com.nexyl.inspector", "Editor", "Pure", "Expressions");
            var files = Directory.GetFiles(dir, "*.cs");
            Assert.That(files, Is.Not.Empty);
            var violations = new List<string>();
            foreach (var file in files)
            {
                Scan(file, violations, TypeLookup, Reflection);
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void MemberAccessor_NeverLooksTypesUpByName()
        {
            var file = Path.Combine(RepoPaths.Root(), "Packages", "com.nexyl.inspector", "Editor", "Layout", "MemberAccessor.cs");
            var violations = new List<string>();
            Scan(file, violations, TypeLookup);
            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [TestCase("var t = asm.GetType(name);")]
        [TestCase("Activator.CreateInstance(t);")]
        [TestCase("Assembly.Load(bytes);")]
        public void TypeLookupRule_DetectsSamples(string sample)
        {
            Assert.That(TypeLookup.IsMatch(sample), Is.True);
        }

        [TestCase("using System.Reflection;")]
        [TestCase("method.Invoke(target, null);")]
        [TestCase("Expression.Lambda(x); // System.Linq.Expressions")]
        public void ReflectionRule_DetectsSamples(string sample)
        {
            Assert.That(Reflection.IsMatch(sample), Is.True);
        }

        [TestCase("var kind = value.GetType();")]
        [TestCase("reader.Read(target, node.Slot);")]
        public void Rules_IgnoreSafeCode(string sample)
        {
            Assert.That(TypeLookup.IsMatch(sample) || Reflection.IsMatch(sample), Is.False);
        }

        private static void Scan(string file, List<string> violations, params Regex[] rules)
        {
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var code = lines[i];
                var comment = code.IndexOf("//", System.StringComparison.Ordinal);
                if (comment >= 0)
                {
                    code = code.Substring(0, comment);
                }

                foreach (var rule in rules)
                {
                    if (rule.IsMatch(code))
                    {
                        violations.Add(Path.GetFileName(file) + ":" + (i + 1) + ": " + lines[i].Trim());
                    }
                }
            }
        }
    }
}
