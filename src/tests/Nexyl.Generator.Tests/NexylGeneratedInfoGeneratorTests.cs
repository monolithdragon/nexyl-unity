using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace Nexyl.Generator.Tests
{
    /// <summary>L2 tests of the P02 hello-world generator: scope, output snapshot, determinism.</summary>
    internal sealed class NexylGeneratedInfoGeneratorTests
    {
        private const string GameSource = "namespace Game { public static class Program { } }";

        [Test]
        public void ReferencingAssembly_GetsGeneratedInfo_MatchingSnapshot()
        {
            var compilation = GeneratorHarness.Compile("Game.Runtime", GameSource, referenceSerialization: true);

            var result = GeneratorHarness.Run(compilation, out var output);

            Assert.That(result.GeneratedSources, Has.Length.EqualTo(1));
            Assert.That(result.GeneratedSources[0].HintName, Is.EqualTo("NexylGeneratedInfo.g.cs"));
            Snapshot.Match(result.GeneratedSources[0].SourceText.ToString(), "NexylGeneratedInfo.Game.Runtime.verified.txt");
            Assert.That(output.GetDiagnostics().Where(d => d.Severity >= DiagnosticSeverity.Warning), Is.Empty);
        }

        [Test]
        public void NonReferencingAssembly_GetsNothing()
        {
            var compilation = GeneratorHarness.Compile("Game.Other", GameSource, referenceSerialization: false);

            var result = GeneratorHarness.Run(compilation, out var output);

            Assert.That(result.GeneratedSources, Is.Empty);
            Assert.That(output.SyntaxTrees.Count(), Is.EqualTo(1));
        }

        [Test]
        public void SerializationAssemblyItself_GetsNothing()
        {
            var compilation = GeneratorHarness.Compile("Nexyl.Serialization", GameSource, referenceSerialization: false);

            Assert.That(GeneratorHarness.Run(compilation, out _).GeneratedSources, Is.Empty);
        }

        [Test]
        public void GeneratedCode_HasNoModuleInitializer_AndUsesLf()
        {
            var compilation = GeneratorHarness.Compile("Game.Runtime", GameSource, referenceSerialization: true);
            var text = GeneratorHarness.Run(compilation, out _).GeneratedSources[0].SourceText.ToString();

            Assert.That(text, Does.Not.Contain("ModuleInitializer"));
            Assert.That(text, Does.Not.Contain("\r"));
        }

        [Test]
        public void GeneratedHello_RunsAndNamesAssembly()
        {
            var compilation = GeneratorHarness.Compile("Game.Runtime", GameSource, referenceSerialization: true);
            GeneratorHarness.Run(compilation, out var output);

            var assembly = Assembly.Load(GeneratorHarness.EmitBytes(output));
            var type = assembly.GetType("Nexyl.Serialization.Generated.NexylGeneratedInfo", throwOnError: true)!;
            var hello = (string)type.GetMethod("Hello")!.Invoke(null, null)!;

            Assert.That(hello, Is.EqualTo("Hello from Nexyl.Serialization.Generator in Game.Runtime"));
            Assert.That(type.IsNotPublic, Is.True, "Generated type must be internal.");
        }

        [Test]
        public void Output_IsDeterministic()
        {
            var a = GeneratorHarness.Run(GeneratorHarness.Compile("Game.Runtime", GameSource, true), out _);
            var b = GeneratorHarness.Run(GeneratorHarness.Compile("Game.Runtime", GameSource, true), out _);

            Assert.That(a.GeneratedSources[0].SourceText.ToString(), Is.EqualTo(b.GeneratedSources[0].SourceText.ToString()));
        }

        [Test]
        public void AssemblyNameWithQuote_IsEscaped()
        {
            var text = Serialization.Generator.NexylGeneratedInfoGenerator.Render("Odd\"Name\\X");
            Assert.That(text, Does.Contain("AssemblyName = \"Odd\\\"Name\\\\X\";"));
        }
    }
}
