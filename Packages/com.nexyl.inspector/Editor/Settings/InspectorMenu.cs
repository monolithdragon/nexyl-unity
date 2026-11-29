using Nexyl.Core.Editor.Commands;
using Nexyl.Inspector.Editor.Commands;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Settings
{
    /// <summary>Menu items of the inspector (D-022); every item runs a command (handoff 2/3.).</summary>
    internal static class InspectorMenu
    {
        private const string EnableItem = "Tools/Nexyl/Inspector/Enable Nexyl Inspector";

        [MenuItem(EnableItem)]
        private static void ToggleEnabled()
        {
            var next = !InspectorUserSettings.Current.Enabled;
            NexylCommands.RunInteractive(SetEnabledCommand.CommandId, CommandArguments.Empty.With("enabled", next ? "true" : "false"));
        }

        [MenuItem(EnableItem, true)]
        private static bool ToggleEnabledValidate()
        {
            Menu.SetChecked(EnableItem, InspectorUserSettings.Current.Enabled);
            return true;
        }
    }
}
