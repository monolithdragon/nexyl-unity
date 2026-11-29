using UnityEditor;
using UnityEngine.UIElements;

namespace Spike.Game.Editor
{
    [CustomEditor(typeof(UserEditedBehaviour))]
    public sealed class UserEditedBehaviourEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            return new Label("user editor") { name = "user-editor-root" };
        }
    }
}
