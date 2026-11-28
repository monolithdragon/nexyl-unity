using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Nexyl.Serialization.Generator;
using NUnit.Framework;

namespace Nexyl.Generator.Tests
{
    /// <summary>Compiles test code in memory and runs the generator on it.</summary>
    internal static class GeneratorHarness
    {
        private static readonly Lazy<ImmutableArray<MetadataReference>> FrameworkReferences =
            new Lazy<ImmutableArray<MetadataReference>>(() =>
            {
                var tpa = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
                return tpa.Split(Path.PathSeparator)
                    .Where(p => Path.GetFileName(p).StartsWith("System.", StringComparison.Ordinal)
                        || Path.GetFileName(p) == "netstandard.dll" || Path.GetFileName(p) == "mscorlib.dll")
                    .Select(p => (MetadataReference)MetadataReference.CreateFromFile(p))
                    .ToImmutableArray();
            });

        private static readonly Lazy<MetadataReference> SerializationStub = new Lazy<MetadataReference>(() =>
        {
            var stub = Compile("Nexyl.Serialization", "namespace Nexyl.Serialization { public static class NexylSerializationInfo { } }");
            return Emit(stub);
        });

        public static CSharpCompilation Compile(string assemblyName, string source, bool referenceSerialization = false)
        {
            var references = new List<MetadataReference>(FrameworkReferences.Value);
            if (referenceSerialization)
            {
                references.Add(SerializationStub.Value);
            }

            return CSharpCompilation.Create(assemblyName,
                new[] { CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp9)) },
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        }

        public static GeneratorRunResult Run(Compilation compilation, out Compilation output)
        {
            // The driver must parse generated code with the same language version as the compilation (C# 9).
            var parseOptions = (CSharpParseOptions)compilation.SyntaxTrees.First().Options;
            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                new[] { new NexylGeneratedInfoGenerator().AsSourceGenerator() }, parseOptions: parseOptions);
            driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out output, out var diagnostics);
            Assert.That(diagnostics, Is.Empty, "Generator diagnostics");
            return driver.GetRunResult().Results.Single();
        }

        public static MetadataReference Emit(Compilation compilation)
        {
            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            Assert.That(result.Success, Is.True, string.Join("\n", result.Diagnostics));
            return MetadataReference.CreateFromImage(stream.ToArray());
        }

        public static byte[] EmitBytes(Compilation compilation)
        {
            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            Assert.That(result.Success, Is.True, string.Join("\n", result.Diagnostics));
            return stream.ToArray();
        }
    }
}
