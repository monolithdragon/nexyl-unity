using Nexyl.Sandbox.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Sandbox.Editor.Tests
{
    /// <summary>
    /// P06-T07: the sandbox demo component gets the generated Nexyl editor (D-058 level 1) and the Nexyl UI, through
    /// public Unity API only, the way the Inspector window creates it.
    /// </summary>
    internal sealed class InspectorDemoTests
    {
        [Test]
        public void EnemySpawner_GetsTheGeneratedNexylEditorAndUi()
        {
            var go = new GameObject("spawner");
            try
            {
                var spawner = go.AddComponent<EnemySpawner>();
                var editor = UnityEditor.Editor.CreateEditor(spawner);
                try
                {
                    Assert.That(editor.GetType().FullName, Is.EqualTo("Nexyl.Generated.Nexyl_Sandbox_Gameplay_EnemySpawner_NexylEditor"));
                    var ui = editor.CreateInspectorGUI();
                    Assert.That(ui, Is.Not.Null);
                    Assert.That(ui.ClassListContains("nexyl-inspector"), Is.True);
                    Assert.That(ui.Q("nexyl-button-SpawnOne"), Is.Not.Null);
                    Assert.That(ui.Q("nexyl-group-Waves"), Is.Not.Null);
                }
                finally
                {
                    Object.DestroyImmediate(editor);
                }
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
