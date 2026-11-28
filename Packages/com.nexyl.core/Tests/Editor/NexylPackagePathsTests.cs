using Nexyl.Core.Editor.Paths;
using NUnit.Framework;

namespace Nexyl.Core.Editor.Tests
{
    /// <summary>FR-CORE-05 for the Packages/ install. The Assets/ install is checked manually (Documentation~/paths.md).</summary>
    internal sealed class NexylPackagePathsTests
    {
        [Test]
        public void CoreRoot_PackagesInstall_IsPackagesFolder()
        {
            Assert.That(NexylPackagePaths.CoreRoot, Is.EqualTo("Packages/com.nexyl.core"));
        }

        [Test]
        public void TryResolveFromMarker_CoreMarker_FindsSameRoot()
        {
            var ok = NexylPackagePaths.TryResolveFromMarker("com.nexyl.core", NexylPackagePaths.CoreMarkerGuid, out var root, out var diagnostic);
            Assert.That(ok, Is.True, diagnostic?.ToString());
            Assert.That(root, Is.EqualTo("Packages/com.nexyl.core"));
        }

        [Test]
        public void TryGetPackageRoot_UnknownPackage_ReturnsNxl0301()
        {
            var ok = NexylPackagePaths.TryGetPackageRoot("com.nexyl.does-not-exist", "00000000000000000000000000000000", out var root, out var diagnostic);
            Assert.That(ok, Is.False);
            Assert.That(root, Is.Empty);
            Assert.That(diagnostic!.Code, Is.EqualTo("NXL0301"));
        }

        [Test]
        public void TryResolveFromMarker_WrongPackageName_Fails()
        {
            var ok = NexylPackagePaths.TryResolveFromMarker("com.other.package", NexylPackagePaths.CoreMarkerGuid, out _, out var diagnostic);
            Assert.That(ok, Is.False);
            Assert.That(diagnostic, Is.Not.Null);
        }
    }
}
