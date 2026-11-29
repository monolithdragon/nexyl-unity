using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Nexyl.Inspector.Generator;
using NUnit.Framework;

namespace Nexyl.Generator.Tests
{
    /// <summary>
    /// Compiles user code against minimal Unity stubs and the real Nexyl.Inspector runtime sources
    /// (Packages/com.nexyl.inspector/Runtime), runs <see cref="NexylInspectorGenerator"/> and can load the result.
    /// </summary>
    internal static class InspectorGeneratorHarness
    {
        public const string UnityStubSource = @"
namespace UnityEngine
{
    public class Object { }
    public class Component : Object { }
    public class Behaviour : Component { }
    public class MonoBehaviour : Behaviour { }
    public class ScriptableObject : Object { }
    [System.AttributeUsage(System.AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public abstract class PropertyAttribute : System.Attribute
    {
        protected PropertyAttribute() { }
        protected PropertyAttribute(bool applyToCollection) { }
        public int order { get; set; }
    }
    public sealed class SerializeField : System.Attribute { }
}
namespace UnityEngine.UIElements
{
    public class VisualElement { }
}
namespace UnityEditor
{
    public class Editor : UnityEngine.ScriptableObject
    {
        public virtual UnityEngine.UIElements.VisualElement CreateInspectorGUI() { return null; }
    }
    public sealed class CustomEditor : System.Attribute
    {
        public CustomEditor(System.Type inspectedType) { }
        public CustomEditor(System.Type inspectedType, bool editorForChildClasses) { }
        public bool isFallback { get; set; }
    }
    public sealed class CanEditMultipleObjects : System.Attribute { }
}
namespace Unity.Scripting.LifecycleManagement
{
    public sealed class NoAutoStaticsCleanupAttribute : System.Attribute { }
}
";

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

        private static readonly Lazy<byte[]> StubImage = new Lazy<byte[]>(() =>
            GeneratorHarness.EmitBytes(Create("UnityStubs", new[] { UnityStubSource }, Array.Empty<MetadataReference>(), editor: true, nullable: false)));

        private static readonly Lazy<byte[]> InspectorImage = new Lazy<byte[]>(() =>
        {
            var runtime = Path.Combine(RepoRoot(), "Packages", "com.nexyl.inspector", "Runtime");
            var sources = Directory.GetFiles(Path.Combine(runtime, "Attributes"), "*.cs")
                .Concat(Directory.GetFiles(Path.Combine(runtime, "Generated"), "*.cs"))
                .OrderBy(p => p, StringComparer.Ordinal)
                .Select(File.ReadAllText)
                .ToArray();
            return GeneratorHarness.EmitBytes(Create("Nexyl.Inspector", sources, new[] { Stubs }, editor: true, nullable: true));
        });

        public static MetadataReference Stubs => MetadataReference.CreateFromImage(StubImage.Value);

        public static MetadataReference Inspector => MetadataReference.CreateFromImage(InspectorImage.Value);

        public static CSharpCompilation CompileUser(string assemblyName, string source, bool referenceInspector = true, bool editor = true)
        {
            var references = new List<MetadataReference> { Stubs };
            if (referenceInspector)
            {
                references.Add(Inspector);
            }

            return Create(assemblyName, new[] { source }, references, editor, nullable: true);
        }

        public static GeneratorRunResult Run(Compilation compilation, out Compilation output)
        {
            var parseOptions = (CSharpParseOptions)compilation.SyntaxTrees.First().Options;
            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                new[] { new NexylInspectorGenerator().AsSourceGenerator() }, parseOptions: parseOptions);
            driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out output, out var diagnostics);
            Assert.That(diagnostics, Is.Empty, "Generator diagnostics");
            return driver.GetRunResult().Results.Single();
        }

        public static string Source(GeneratorRunResult result, string hintName)
        {
            var source = result.GeneratedSources.SingleOrDefault(s => s.HintName == hintName);
            Assert.That(source.HintName, Is.EqualTo(hintName), "Generated file " + hintName + " missing. Got: " +
                string.Join(", ", result.GeneratedSources.Select(s => s.HintName)));
            return source.SourceText.ToString();
        }

        /// <summary>Emits the output and loads it with the stubs and Nexyl.Inspector into a collectible context.</summary>
        public static Assembly Load(Compilation output, out AssemblyLoadContext context)
        {
            var images = new Dictionary<string, byte[]>
            {
                ["UnityStubs"] = StubImage.Value,
                ["Nexyl.Inspector"] = InspectorImage.Value,
            };
            var userImage = GeneratorHarness.EmitBytes(output);
            var alc = new AssemblyLoadContext("nexyl-inspector-generator-test", isCollectible: true);
            alc.Resolving += (ctx, name) => name.Name != null && images.TryGetValue(name.Name, out var bytes) ? ctx.LoadFromStream(new MemoryStream(bytes)) : null;
            context = alc;
            return alc.LoadFromStream(new MemoryStream(userImage));
        }

        private static CSharpCompilation Create(string assemblyName, IEnumerable<string> sources, IEnumerable<MetadataReference> references, bool editor, bool nullable)
        {
            var parseOptions = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: editor ? new[] { "UNITY_EDITOR" } : Array.Empty<string>());
            return CSharpCompilation.Create(assemblyName,
                sources.Select(s => CSharpSyntaxTree.ParseText(s, parseOptions)),
                FrameworkReferences.Value.Concat(references),
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                    nullableContextOptions: nullable ? NullableContextOptions.Enable : NullableContextOptions.Disable));
        }

        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "global.json")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? throw new InvalidOperationException("Repository root (global.json) not found.");
        }
    }
}
