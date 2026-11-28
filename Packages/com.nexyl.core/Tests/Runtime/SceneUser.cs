using Nexyl.Core.Scenes;
using UnityEngine;

namespace Nexyl.Core.Tests
{
    /// <summary>Test component that holds a <see cref="SceneReference"/> inside a scene. Public and in its own file, so AddComponent finds its script.</summary>
    public sealed class SceneUser : MonoBehaviour
    {
        [SerializeField] private SceneReference _scene = new SceneReference();

        public SceneReference Scene
        {
            get => _scene;
            set => _scene = value;
        }
    }
}
