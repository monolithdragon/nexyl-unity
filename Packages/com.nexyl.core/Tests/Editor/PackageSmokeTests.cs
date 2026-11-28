using NUnit.Framework;

namespace Nexyl.Core.Editor.Tests
{
    internal sealed class PackageSmokeTests
    {
        [Test]
        public void PackageName_IsCoreUpmName()
        {
            Assert.That(NexylCoreInfo.PackageName, Is.EqualTo("com.nexyl.core"));
        }
    }
}
