using System;
using System.IO;
using NUnit.Framework;

namespace Nexyl.Generator.Tests
{
    /// <summary>
    /// Minimal golden-file snapshot helper (no third-party snapshot library, D-003).
    /// Set NEXYL_UPDATE_SNAPSHOTS=1 to rewrite the expected files, then review the diff.
    /// </summary>
    internal static class Snapshot
    {
        public static void Match(string actual, string name)
        {
            var path = Path.Combine(SnapshotDirectory(), name);
            var normalized = actual.Replace("\r\n", "\n");
            if (Environment.GetEnvironmentVariable("NEXYL_UPDATE_SNAPSHOTS") == "1")
            {
                File.WriteAllText(path, normalized);
                Assert.Inconclusive("Snapshot updated: " + name);
            }

            Assert.That(File.Exists(path), Is.True, "Missing snapshot " + path + ". Run with NEXYL_UPDATE_SNAPSHOTS=1.");
            var expected = File.ReadAllText(path).Replace("\r\n", "\n");
            Assert.That(normalized, Is.EqualTo(expected), "Snapshot mismatch: " + name);
        }

        private static string SnapshotDirectory()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "global.json")))
            {
                dir = dir.Parent;
            }

            if (dir == null)
            {
                throw new InvalidOperationException("Repository root (global.json) not found.");
            }

            return Path.Combine(dir.FullName, "src", "tests", "Nexyl.Generator.Tests", "Snapshots");
        }
    }
}
