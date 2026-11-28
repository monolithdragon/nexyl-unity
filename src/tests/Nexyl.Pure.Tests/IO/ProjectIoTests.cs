using System;
using System.IO;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.IO;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.IO
{
    internal sealed class ProjectIoTests
    {
        private string _root = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "nexyl-io-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, true);
            }
        }

        [TestCase("Assets/Settings/a.asset")]
        [TestCase("Assets\\Settings\\a.asset")]
        [TestCase("Logs/Nexyl/Commands/last-result.json")]
        public void TryResolve_ProjectRelativePath_ResolvesInsideRoot(string relative)
        {
            Assert.That(ProjectPaths.TryResolve(_root, relative, out var full, out var diagnostic), Is.True);

            Assert.That(diagnostic, Is.Null);
            Assert.That(full, Does.StartWith(_root));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("../outside.txt")]
        [TestCase("Assets/../../outside.txt")]
        [TestCase("/etc/passwd")]
        [TestCase("C:/Windows/win.ini")]
        [TestCase("Assets/a\u0000b")]
        public void TryResolve_UnsafePath_RejectsWithNxl0302(string relative)
        {
            Assert.That(ProjectPaths.TryResolve(_root, relative, out var full, out var diagnostic), Is.False);

            Assert.That(full, Is.Null);
            Assert.That(diagnostic!.Code, Is.EqualTo(DiagnosticCodes.PathOutsideProject));
        }

        [Test]
        public void WriteAllText_NewAndExistingFile_LeavesNoTempFile()
        {
            var path = Path.Combine(_root, "sub", "a.txt");

            AtomicFile.WriteAllText(path, "one");
            AtomicFile.WriteAllText(path, "two");

            Assert.That(File.ReadAllText(path), Is.EqualTo("two"));
            Assert.That(Directory.GetFiles(Path.Combine(_root, "sub")), Has.Length.EqualTo(1));
        }

        [Test]
        public void WriteAllTextIfChanged_SameContent_DoesNotWrite()
        {
            var path = Path.Combine(_root, "a.txt");
            AtomicFile.WriteAllText(path, "same");
            var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            File.SetLastWriteTimeUtc(path, stamp);

            Assert.That(AtomicFile.WriteAllTextIfChanged(path, "same"), Is.False);
            Assert.That(File.GetLastWriteTimeUtc(path), Is.EqualTo(stamp));
            Assert.That(AtomicFile.WriteAllTextIfChanged(path, "other"), Is.True);
            Assert.That(File.ReadAllText(path), Is.EqualTo("other"));
        }

        [Test]
        public void WriteAllText_Utf8_HasNoBom()
        {
            var path = Path.Combine(_root, "b.txt");

            AtomicFile.WriteAllText(path, "é");

            Assert.That(File.ReadAllBytes(path), Is.EqualTo(new byte[] { 0xC3, 0xA9 }));
        }
    }
}
