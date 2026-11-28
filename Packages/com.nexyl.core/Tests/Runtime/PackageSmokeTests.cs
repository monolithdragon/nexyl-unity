using NUnit.Framework;

namespace Nexyl.Core.Tests
{
    internal sealed class PackageSmokeTests
    {
        [Test]
        public void PackageName_IsAvailableInPlayMode()
        {
            Assert.That(NexylCoreInfo.PackageName, Is.EqualTo("com.nexyl.core"));
        }
    }
}
