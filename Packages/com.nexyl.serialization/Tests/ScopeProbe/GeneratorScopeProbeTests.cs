using NUnit.Framework;

namespace Nexyl.Serialization.ScopeProbe.Editor.Tests
{
    /// <summary>
    /// P02 criterion 4, negative half: this assembly does not reference Nexyl.Serialization, so the generator
    /// must not have produced anything in it. Nexyl.Core does not reference it either.
    /// </summary>
    internal sealed class GeneratorScopeProbeTests
    {
        private const string GeneratedTypeName = "Nexyl.Serialization.Generated.NexylGeneratedInfo";

        [Test]
        public void NonReferencingAssembly_HasNoGeneratedInfo()
        {
            Assert.That(typeof(GeneratorScopeProbeTests).Assembly.GetType(GeneratedTypeName), Is.Null);
        }

        [Test]
        public void CoreAssembly_HasNoGeneratedInfo()
        {
            Assert.That(typeof(Nexyl.Core.NexylCoreInfo).Assembly.GetType(GeneratedTypeName), Is.Null);
        }
    }
}
