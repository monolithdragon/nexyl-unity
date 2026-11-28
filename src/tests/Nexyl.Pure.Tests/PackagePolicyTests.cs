using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NUnit.Framework;

namespace Nexyl.Pure.Tests
{
    /// <summary>
    /// Package-wide policies that a single source file cannot show: the minimum Unity version (D-045) and the
    /// removal of the Unity 6.3-6.4 lifecycle branch that the minimum made obsolete.
    /// </summary>
    internal sealed class PackagePolicyTests
    {
        private const string MinimumUnity = "6000.6";

        [Test]
        public void PackageManifests_DeclareMinimumUnity()
        {
            var manifests = Directory.GetFiles(Path.Combine(RepoPaths.Root(), "Packages"), "package.json", SearchOption.AllDirectories);
            var violations = new List<string>();
            foreach (var manifest in manifests)
            {
                using var document = JsonDocument.Parse(File.ReadAllText(manifest));
                var unity = document.RootElement.TryGetProperty("unity", out var value) ? value.GetString() : null;
                if (unity != MinimumUnity)
                {
                    violations.Add($"{manifest}: unity = '{unity}', expected '{MinimumUnity}' (D-045)");
                }
            }

            Assert.That(manifests, Is.Not.Empty);
            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }

        [Test]
        public void PackageSources_HaveNoLegacyReloadHook()
        {
            var violations = new List<string>();
            foreach (var file in Directory.EnumerateFiles(Path.Combine(RepoPaths.Root(), "Packages"), "*.cs", SearchOption.AllDirectories))
            {
                if (File.ReadAllText(file).Contains("AssemblyReloadEvents"))
                {
                    violations.Add(file + ": AssemblyReloadEvents is the Unity 6.3-6.4 code-unloading path; use NexylLifecycle (D-045)");
                }
            }

            Assert.That(violations, Is.Empty, string.Join("\n", violations));
        }
    }
}
