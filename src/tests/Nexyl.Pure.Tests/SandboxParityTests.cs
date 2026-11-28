using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Nexyl.Pure.Tests
{
    /// <summary>
    /// Sandbox/Unity7 (informational, D-045) is a copy of Sandbox/UnityLatest with its own ProjectSettings and
    /// manifest. The Assets/ folders must stay identical, so both sandboxes test the same code.
    /// Version differences belong behind UNITY_7000_0_OR_NEWER inside the shared files.
    /// </summary>
    internal sealed class SandboxParityTests
    {
        [Test]
        public void SandboxAssets_UnityLatestAndUnity7_AreIdentical()
        {
            var root = RepoPaths.Root();
            var latest = Path.Combine(root, "Sandbox", "UnityLatest", "Assets");
            var unity7 = Path.Combine(root, "Sandbox", "Unity7", "Assets");
            var latestFiles = RelativeFiles(latest);
            var unity7Files = RelativeFiles(unity7);

            var differences = new List<string>();
            differences.AddRange(latestFiles.Except(unity7Files).Select(f => "missing in Unity7: " + f));
            differences.AddRange(unity7Files.Except(latestFiles).Select(f => "missing in UnityLatest: " + f));
            foreach (var file in latestFiles.Intersect(unity7Files))
            {
                if (!File.ReadAllBytes(Path.Combine(latest, file)).SequenceEqual(File.ReadAllBytes(Path.Combine(unity7, file))))
                {
                    differences.Add("content differs: " + file);
                }
            }

            Assert.That(latestFiles, Is.Not.Empty);
            Assert.That(differences, Is.Empty, string.Join("\n", differences));
        }

        private static List<string> RelativeFiles(string folder) =>
            Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/'))
                .OrderBy(f => f, System.StringComparer.Ordinal)
                .ToList();
    }
}
