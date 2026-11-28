using Nexyl.Core.Editor.Commands;
using UnityEditor;

namespace Nexyl.Workflow.Editor
{
    /// <summary>Menu items of the workflow package (D-022).</summary>
    internal static class WorkflowMenu
    {
        private const string PlayFromBootstrap = "Tools/Nexyl/Workflow/Play From Bootstrap Scene";

        [MenuItem("Tools/Nexyl/Workflow/Generate Constants...")]
        private static void GenerateConstants() => NexylCommands.RunInteractive(GenerateConstantsCommand.CommandId);

        [MenuItem(PlayFromBootstrap)]
        private static void TogglePlayFromBootstrap()
        {
            var enabled = !WorkflowUserSettings.Load(ProjectData.ProjectRoot()).PlayFromBootstrap;
            NexylCommands.RunInteractive(SetBootstrapCommand.CommandId, CommandArguments.Empty.With("enabled", enabled ? "true" : "false"));
        }

        [MenuItem(PlayFromBootstrap, true)]
        private static bool TogglePlayFromBootstrapValidate()
        {
            Menu.SetChecked(PlayFromBootstrap, WorkflowUserSettings.Load(ProjectData.ProjectRoot()).PlayFromBootstrap);
            return true;
        }
    }
}
