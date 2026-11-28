using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using UnityEditor;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// <c>nexyl.workflow.set_bootstrap</c> (FR-WF-02): turns Play from the bootstrap scene on or off for this user.
    /// Arguments: <c>enabled</c> (default <c>true</c>), <c>scene</c> (asset path; default: the first enabled build scene).
    /// Plans unless <c>confirm=true</c>.
    /// </summary>
    internal sealed class SetBootstrapCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.workflow.set_bootstrap";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Turns Play from the bootstrap scene on or off for this user (enabled=true|false, scene=<path>).";

        public IJsonWritable? Execute(CommandContext context)
        {
            var enabled = context.GetBool("enabled", true);
            var scenePath = context.GetString("scene", null);
            var guid = string.Empty;
            if (scenePath != null)
            {
                guid = AssetDatabase.AssetPathToGUID(scenePath);
                if (guid.Length == 0 || AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
                {
                    context.Report(new Diagnostic(WorkflowDiagnosticCodes.SceneNotFound, Severity.Error,
                        "No scene exists at '" + scenePath + "'. Pass the asset path of a scene, for example Assets/Scenes/Boot.unity.",
                        "index#nxl5002"));
                    return null;
                }
            }

            var resolved = BootstrapPlayMode.ResolveScenePath(guid);
            if (enabled && resolved.Length == 0)
            {
                context.Report(new Diagnostic(WorkflowDiagnosticCodes.NoBootstrapScene, Severity.Error,
                    "There is no bootstrap scene. Add a scene to the build profile or pass scene=<path>.",
                    "index#nxl5004"));
                return null;
            }

            if (!context.IsDryRun)
            {
                var settings = WorkflowUserSettings.Load(ProjectData.ProjectRoot());
                settings.PlayFromBootstrap = enabled;
                settings.BootstrapSceneGuid = guid;
                settings.Save(ProjectData.ProjectRoot());
                BootstrapPlayMode.Apply(settings);
            }

            return new Result(enabled, enabled ? resolved : string.Empty);
        }

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly bool _enabled;
            private readonly string _scene;

            public Result(bool enabled, string scene)
            {
                _enabled = enabled;
                _scene = scene;
            }

            public string Summarize() => _enabled ? "Play will start from " + _scene + "." : "Play will start from the open scene.";

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.workflow-bootstrap/1");
                writer.WriteBool("enabled", _enabled);
                writer.WriteString("scene", _scene);
                writer.WriteEndObject();
            }
        }
    }
}
