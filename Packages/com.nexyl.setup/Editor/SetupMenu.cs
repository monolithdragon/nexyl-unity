using Nexyl.Core.Editor.Commands;
using UnityEditor;

namespace Nexyl.Setup.Editor
{
    /// <summary>Menu items of the setup package (D-022). Every item plans first and asks before it writes.</summary>
    internal static class SetupMenu
    {
        private const string ApplyId = "nexyl.setup.apply";

        [MenuItem("Tools/Nexyl/Setup/Apply Default Profile...")]
        private static void ApplyDefault() => NexylCommands.RunInteractive(ApplyId);

        [MenuItem("Assets/Nexyl/Apply Setup Profile...")]
        private static void ApplySelected()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            NexylCommands.RunInteractive(ApplyId, CommandArguments.Empty.With(SetupCommandSupport.ProfileArgument, path));
        }

        [MenuItem("Assets/Nexyl/Apply Setup Profile...", true)]
        private static bool ApplySelectedValidate() => Selection.activeObject is SetupProfile;
    }
}
