using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// <c>nexyl.workflow.open_scene</c> (FR-WF-03): opens a scene (<c>scene=&lt;path&gt;</c>, <c>additive=true</c> to
    /// add it). It never discards changes: with unsaved scenes and without <c>additive</c> it reports NXL5003.
    /// Plans unless <c>confirm=true</c>.
    /// </summary>
    internal sealed class OpenSceneCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.workflow.open_scene";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Opens a scene (scene=<path>, additive=true|false); never discards unsaved changes.";

        public IJsonWritable? Execute(CommandContext context)
        {
            var path = context.RequireString("scene");
            var additive = context.GetBool("additive", false);
            if (path == null)
            {
                return null;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                context.Report(new Diagnostic(WorkflowDiagnosticCodes.SceneNotFound, Severity.Error,
                    "No scene exists at '" + path + "'. Run nexyl.workflow.list_scenes to see the scenes.", "index#nxl5002"));
                return null;
            }

            if (!additive && HasUnsavedScenes())
            {
                context.Report(new Diagnostic(WorkflowDiagnosticCodes.UnsavedScenes, Severity.Error,
                    "An open scene has unsaved changes, so '" + path + "' was not opened. Save the scenes first, or pass additive=true.",
                    "index#nxl5003"));
                return null;
            }

            if (!context.IsDryRun)
            {
                EditorSceneManager.OpenScene(path, additive ? OpenSceneMode.Additive : OpenSceneMode.Single);
            }

            return new Result(path, additive);
        }

        internal static bool HasUnsavedScenes()
        {
            for (var i = 0; i < EditorSceneManager.sceneCount; i++)
            {
                if (EditorSceneManager.GetSceneAt(i).isDirty)
                {
                    return true;
                }
            }

            return false;
        }

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly string _path;
            private readonly bool _additive;

            public Result(string path, bool additive)
            {
                _path = path;
                _additive = additive;
            }

            public string Summarize() => (_additive ? "Add " : "Open ") + _path + ".";

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.workflow-open-scene/1");
                writer.WriteString("scene", _path);
                writer.WriteBool("additive", _additive);
                writer.WriteEndObject();
            }
        }
    }
}
