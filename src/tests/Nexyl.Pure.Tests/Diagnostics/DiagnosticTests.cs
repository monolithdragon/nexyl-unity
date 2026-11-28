using System;
using Nexyl.Core.Diagnostics;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Diagnostics
{
    internal sealed class DiagnosticTests
    {
        [TestCase("NXL0001", true)]
        [TestCase("NXL9999", true)]
        [TestCase("NXL0000", false)]
        [TestCase("NXL123", false)]
        [TestCase("NXL12345", false)]
        [TestCase("nxl0001", false)]
        [TestCase("ABC0001", false)]
        [TestCase("NXL00a1", false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        public void IsValid_Code_ReturnsExpected(string? code, bool expected)
        {
            Assert.That(DiagnosticCodes.IsValid(code), Is.EqualTo(expected));
        }

        [TestCase("NXL0101", "core")]
        [TestCase("NXL1000", "serialization")]
        [TestCase("NXL6003", "reload-doctor")]
        [TestCase("NXL8999", "validator")]
        [TestCase("NXL9000", "reserved")]
        [TestCase("bad", null)]
        public void OwnerOf_Code_ReturnsPackageRange(string code, string? owner)
        {
            Assert.That(DiagnosticCodes.OwnerOf(code), Is.EqualTo(owner));
        }

        [Test]
        public void CoreCodes_AreInCoreRange()
        {
            foreach (var code in new[]
                     {
                         DiagnosticCodes.ResetCallbackFailed, DiagnosticCodes.CodeUnloadingCallbackFailed,
                         DiagnosticCodes.LogSinkFailed, DiagnosticCodes.PackageRootNotFound,
                     })
            {
                Assert.That(DiagnosticCodes.OwnerOf(code), Is.EqualTo("core"), code);
            }
        }

        [Test]
        public void Constructor_InvalidCode_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Diagnostic("XYZ", Severity.Error, "Message.", "anchor"));
        }

        [Test]
        public void Constructor_EmptyMessage_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Diagnostic("NXL0001", Severity.Error, "", "anchor"));
        }

        [Test]
        public void Constructor_EmptyHelpAnchor_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Diagnostic("NXL0001", Severity.Error, "Message.", ""));
        }

        [Test]
        public void ToString_WithoutLocation_FormatsCodeSeverityMessageAndHelp()
        {
            var d = new Diagnostic("NXL0101", Severity.Warning, "Something happened. Fix it.", "lifecycle#nxl0101");
            Assert.That(d.ToString(), Is.EqualTo("NXL0101 Warning: Something happened. Fix it. (help: lifecycle#nxl0101)"));
        }

        [Test]
        public void ToString_WithFullLocation_ListsPartsInOrder()
        {
            var location = new DiagnosticLocation("Assets/a.prefab", "0123", "Root/Child", "m_Field", "Assets/Game.cs", 12);
            var d = new Diagnostic("NXL0001", Severity.Error, "Bad value.", "core#nxl0001", location);
            Assert.That(d.ToString(),
                Is.EqualTo("NXL0001 Error: Bad value. [Assets/a.prefab | Root/Child | m_Field | Assets/Game.cs:12] (help: core#nxl0001)"));
        }

        [Test]
        public void ToString_GuidOnlyLocation_UsesGuid()
        {
            var d = new Diagnostic("NXL0001", Severity.Info, "Note.", "core#nxl0001", new DiagnosticLocation(assetGuid: "abc"));
            Assert.That(d.ToString(), Is.EqualTo("NXL0001 Info: Note. [abc] (help: core#nxl0001)"));
        }

        [Test]
        public void Location_NegativeLine_IsZero()
        {
            Assert.That(new DiagnosticLocation(file: "a.cs", line: -5).Line, Is.EqualTo(0));
            Assert.That(new DiagnosticLocation().IsEmpty, Is.True);
        }
    }
}
