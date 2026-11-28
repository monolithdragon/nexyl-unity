using Nexyl.Serialization.Generated;
using NUnit.Framework;

namespace Nexyl.Serialization.Editor.Tests
{
    /// <summary>
    /// P02 criterion 4, positive half: this assembly references Nexyl.Serialization, so the generator ran for it.
    /// The negative half is in Nexyl.Serialization.ScopeProbe.Editor.Tests.
    /// </summary>
    internal sealed class GeneratorScopeTests
    {
        private const string GeneratedTypeName = "Nexyl.Serialization.Generated.NexylGeneratedInfo";

        [Test]
        public void ReferencingAssembly_ContainsGeneratedInfo()
        {
            // This line only compiles because the generator ran for this assembly.
            Assert.That(NexylGeneratedInfo.AssemblyName, Is.EqualTo("Nexyl.Serialization.Editor.Tests"));
            Assert.That(NexylGeneratedInfo.Hello(), Is.EqualTo("Hello from Nexyl.Serialization.Generator in Nexyl.Serialization.Editor.Tests"));
            Assert.That(typeof(NexylGeneratedInfo).Assembly, Is.SameAs(typeof(GeneratorScopeTests).Assembly));
        }

        [Test]
        public void SerializationAssemblyItself_HasNoGeneratedInfo()
        {
            Assert.That(typeof(NexylSerializationInfo).Assembly.GetType(GeneratedTypeName), Is.Null);
        }
    }
}
