using UnityEditor;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>Menu items of the command layer (D-022: under <c>Tools/Nexyl/</c>).</summary>
    internal static class CommandMenu
    {
        [MenuItem("Tools/Nexyl/Commands/Copy Command List as JSON")]
        private static void CopyCommandList()
        {
            var result = NexylCommands.RunInteractive(ListCommandsCommand.CommandId);
            if (result.IsSuccess)
            {
                EditorGUIUtility.systemCopyBuffer = result.ToJson();
            }
        }
    }
}
