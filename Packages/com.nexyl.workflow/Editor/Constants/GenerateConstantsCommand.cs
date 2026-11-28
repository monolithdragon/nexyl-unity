using System.IO;
using System.Text;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using Nexyl.Core.Editor.IO;
using Nexyl.Core.Editor.Text;
using Nexyl.Core.Hashing;
using UnityEditor;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// <c>nexyl.workflow.generate_constants</c> (FR-WF-01): writes the constants class, but only when its content
    /// changed. Plans unless <c>confirm=true</c>. Arguments override the <see cref="ConstantsConfig"/> asset:
    /// <c>namespace</c>, <c>class_name</c>, <c>output_folder</c>.
    /// </summary>
    internal sealed class GenerateConstantsCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.workflow.generate_constants";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Generates type-safe constants for tags, layers, sorting layers and build scenes; writes only on change.";

        public IJsonWritable? Execute(CommandContext context)
        {
            // No ?. on a UnityEngine.Object: it would bypass Unity's null check.
            var config = FindConfig();
            var hasConfig = config != null;
            var configNamespace = hasConfig ? NonEmpty(config!.Namespace) : null; // hasConfig checks config.
            var configClass = hasConfig ? NonEmpty(config!.ClassName) : null; // hasConfig checks config.
            var configFolder = hasConfig ? NonEmpty(config!.OutputFolder) : null; // hasConfig checks config.
            var namespaceName = context.GetString("namespace", configNamespace ?? Identifiers.ToPascal(ProjectData.ProjectName(), "Game")) ?? string.Empty;
            var className = context.GetString("class_name", configClass ?? ConstantsGenerator.DefaultClassName) ?? string.Empty;
            var folder = (context.GetString("output_folder", configFolder ?? ConstantsGenerator.DefaultOutputFolder) ?? string.Empty).TrimEnd('/');

            if (!Identifiers.IsQualifiedName(namespaceName) || !Identifiers.IsQualifiedName(className) || className.IndexOf('.') >= 0)
            {
                context.Report(new Diagnostic(WorkflowDiagnosticCodes.InvalidIdentifier, Severity.Error,
                    "The namespace '" + namespaceName + "' or the class name '" + className + "' is not a valid C# name. Use letters, digits and underscores.",
                    "index#nxl5001"));
                return null;
            }

            var target = folder + "/" + className + ".cs";
            if (!ProjectPaths.TryResolve(ProjectData.ProjectRoot(), target, out var fullPath, out var pathDiagnostic) || fullPath == null)
            {
                if (pathDiagnostic != null)
                {
                    context.Report(pathDiagnostic);
                }

                return null;
            }

            var text = ConstantsGenerator.Generate(ProjectData.ReadConstants(), namespaceName, className);
            var changed = !File.Exists(fullPath) || File.ReadAllText(fullPath, Encoding.UTF8) != text;
            if (!context.IsDryRun && changed)
            {
                AtomicFile.WriteAllText(fullPath, text);
                AssetDatabase.ImportAsset(target);
            }

            return new Result(target, changed, !context.IsDryRun && changed, StableHash.ToHex(StableHash.Fnv1a64(text)));
        }

        private static ConstantsConfig? FindConfig()
        {
            var guids = AssetDatabase.FindAssets("t:" + nameof(ConstantsConfig));
            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<ConstantsConfig>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }

        private static string? NonEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly string _target;
            private readonly bool _changed;
            private readonly bool _written;
            private readonly string _hash;

            public Result(string target, bool changed, bool written, string hash)
            {
                _target = target;
                _changed = changed;
                _written = written;
                _hash = hash;
            }

            public string Summarize() => _changed ? "Write " + _target + "." : _target + " is up to date. Nothing to write.";

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.workflow-constants/1");
                writer.WriteString("target", _target);
                writer.WriteBool("changed", _changed);
                writer.WriteBool("written", _written);
                writer.WriteString("hash", "fnv1a64:" + _hash);
                writer.WriteEndObject();
            }
        }
    }
}
