using Nexyl.Core.Scenes;
using UnityEngine;

namespace Nexyl.Core.Editor.Tests.Scenes
{
    /// <summary>Test asset that holds a <see cref="SceneReference"/> (its own file, as Unity requires for ScriptableObjects).</summary>
    internal sealed class SceneHolder : ScriptableObject
    {
        [SerializeField] private SceneReference _scene = new SceneReference();

        public SceneReference Scene
        {
            get => _scene;
            set => _scene = value;
        }
    }
}
