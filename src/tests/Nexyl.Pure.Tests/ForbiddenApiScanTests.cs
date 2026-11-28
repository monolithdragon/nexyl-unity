using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Nexyl.Pure.Tests
{
    /// <summary>
    /// Text scan over every C# file in Packages/ for APIs and language features that are forbidden
    /// (ARCHITECTURE.md 6., D-012) or not supported by Unity 6.3 (D-006). It compensates for R-24:
    /// the sandbox runs on 6.6, which would not catch 6.3-only failures.
    /// </summary>
    internal sealed class ForbiddenApiScanTests
    {
        private static readonly (string Name, Regex Pattern)[] Rules =
        {
            ("init-only setter (unsupported in Unity 6.3)", new Regex(@"\binit\s*;")),
            ("record type (unsupported in Unity serialization)", new Regex(@"\brecord\s+(class\s+|struct\s+)?[A-Za-z_]\w*\s*[({<:]")),
            ("module initializer (unsupported in Unity 6.3)", new Regex(@"\bModuleInitializer\b")),
            ("SkipLocalsInit (unsupported in Unity 6.3)", new Regex(@"\bSkipLocalsInit\b")),
            ("unmanaged calling convention (unsupported in Unity 6.3)", new Regex(@"delegate\s*\*\s*unmanaged")),
            ("AppDomain.GetAssemblies", new Regex(@"\bGetAssemblies\s*\(")),
            ("Assembly.Location", new Regex(@"(Assembly\s*\(\s*\)|\.Assembly|\bassembly)\.Location\b")),
            ("AppDomain.DomainUnload", new Regex(@"\bDomainUnload\b")),
            ("BinaryFormatter", new Regex(@"\bBinaryFormatter\b")),
            ("Type.GetType from data", new Regex(@"\bType\.GetType\s*\(")),
            ("network API (D-018)", new Regex(@"\b(HttpClient|WebClient|UnityWebRequest|TcpClient|UdpClient)\b|System\.Net\.Sockets")),
        };

        [Test]
        public void PackageSources_ContainNoForbiddenApis()
        {
            var packages = Path.Combine(RepoPaths.Root(), "Packages");
            var violations = new List<string>();
            foreach (var file in Directory.EnumerateFiles(packages, "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (var i = 0; i < lines.Length; i++)
                {
                    var code = StripLineComment(lines[i]);
                    foreach (var (name, pattern) in Rules)
                    {
                        if (pattern.IsMatch(code))
                        {
                            violations.Add($"{Path.GetRelativePath(packages, file)}:{i + 1}: {name}: {lines[i].Trim()}");
                        }
                    }
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [TestCase("public int Size { get; init; }")]
        [TestCase("public record Point(int X, int Y);")]
        [TestCase("[System.Runtime.CompilerServices.ModuleInitializer]")]
        [TestCase("var all = AppDomain.CurrentDomain.GetAssemblies();")]
        [TestCase("var p = typeof(X).Assembly.Location;")]
        [TestCase("var f = new BinaryFormatter();")]
        [TestCase("var t = Type.GetType(name);")]
        [TestCase("using var c = new HttpClient();")]
        public void Rules_DetectForbiddenSample(string sample)
        {
            var matched = false;
            foreach (var (_, pattern) in Rules)
            {
                matched |= pattern.IsMatch(StripLineComment(sample));
            }

            Assert.That(matched, Is.True, sample);
        }

        [TestCase("var location = diagnostic.Location;")]
        [TestCase("// init; is mentioned in a comment only")]
        [TestCase("internal sealed class RecordKeeper { }")]
        public void Rules_IgnoreAllowedSample(string sample)
        {
            foreach (var (name, pattern) in Rules)
            {
                Assert.That(pattern.IsMatch(StripLineComment(sample)), Is.False, name + ": " + sample);
            }
        }

        private static string StripLineComment(string line)
        {
            var index = line.IndexOf("//", System.StringComparison.Ordinal);
            return index >= 0 ? line.Substring(0, index) : line;
        }
    }
}
