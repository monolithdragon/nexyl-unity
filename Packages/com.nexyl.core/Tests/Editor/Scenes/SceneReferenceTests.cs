using Nexyl.Core.Editor.Commands;
using Nexyl.Core.Editor.Scenes;
using Nexyl.Core.Scenes;
using Nexyl.Core.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nexyl.Core.Editor.Tests.Scenes
{
    /// <summary>FR-CORE-08 acceptance: a SceneReference still works after the scene is renamed, and the stored path is refreshed.</summary>
    internal sealed class SceneReferenceTests
    {
        private const string Folder = "Assets/NexylSceneReferenceTests";
        private const string SourceScene = "Assets/Nexyl.Sandbox/Scenes/Main.unity";
        private const string ScenePath = Folder + "/First.unity";
        private const string RenamedPath = Folder + "/Renamed.unity";
        private const string HolderPath = Folder + "/Holder.asset";

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.CreateFolder("Assets", "NexylSceneReferenceTests");
            Assert.That(AssetDatabase.CopyAsset(SourceScene, ScenePath), Is.True);
        }

        [TearDown]
        public void TearDown() => AssetDatabase.DeleteAsset(Folder);

        [Test]
        public void Path_SceneRenamed_FollowsGuidAndStoredPathIsStale()
        {
            var reference = new SceneReference(AssetDatabase.AssetPathToGUID(ScenePath), ScenePath);

            Assert.That(AssetDatabase.MoveAsset(ScenePath, RenamedPath), Is.Empty);

            Assert.That(reference.Path, Is.EqualTo(RenamedPath));
            Assert.That(reference.Name, Is.EqualTo("Renamed"));
            Assert.That(reference.StoredPath, Is.EqualTo(ScenePath));
            Assert.That(reference.IsStoredPathStale, Is.True);
        }

        [Test]
        public void Empty_HasNoPathAndNoBuildIndex()
        {
            var reference = new SceneReference();

            Assert.That(reference.IsSet, Is.False);
            Assert.That(reference.Path, Is.Empty);
            Assert.That(reference.BuildIndex, Is.EqualTo(-1));
            Assert.That(reference.ToString(), Is.EqualTo("(none)"));
        }

        [Test]
        public void BuildIndex_SandboxMainScene_IsZero()
        {
            var reference = new SceneReference(AssetDatabase.AssetPathToGUID(SourceScene), SourceScene);

            Assert.That(reference.BuildIndex, Is.EqualTo(0));
            Assert.That(reference.IsInBuild, Is.True);
        }

        [Test]
        public void RefreshCommand_StaleAsset_PlansThenRefreshesStoredPath()
        {
            var holder = ScriptableObject.CreateInstance<SceneHolder>();
            holder.Scene = new SceneReference(AssetDatabase.AssetPathToGUID(ScenePath), ScenePath);
            AssetDatabase.CreateAsset(holder, HolderPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.MoveAsset(ScenePath, RenamedPath);

            var plan = NexylCommands.Run("nexyl.core.refresh_scene_references");
            var applied = NexylCommands.Run("nexyl.core.refresh_scene_references", CommandArguments.Empty.With("confirm", "true"));
            var again = NexylCommands.Run("nexyl.core.refresh_scene_references");

            Assert.That(plan.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(plan.ToJson(), Does.Contain("\"staleCount\":1"));
            Assert.That(applied.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneHolder>(HolderPath).Scene.StoredPath, Is.EqualTo(RenamedPath));
            Assert.That(again.ToJson(), Does.Contain("\"staleCount\":0"));
        }

        [Test]
        public void RefreshCommand_StaleReferenceInScene_RefreshesSavedScene()
        {
            const string userScenePath = Folder + "/User.unity";
            // The test runner's own scene is untitled, so open a saved copy additively instead of creating a new scene.
            Assert.That(AssetDatabase.CopyAsset(SourceScene, userScenePath), Is.True);
            var scene = EditorSceneManager.OpenScene(userScenePath, OpenSceneMode.Additive);
            var user = new GameObject("User").AddComponent<SceneUser>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(user.gameObject, scene);
            user.Scene = new SceneReference(AssetDatabase.AssetPathToGUID(ScenePath), ScenePath);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.CloseScene(scene, true);
            AssetDatabase.MoveAsset(ScenePath, RenamedPath);

            var stale = RefreshSceneReferencesCommand.CountStaleInSceneText(userScenePath);
            var applied = NexylCommands.Run("nexyl.core.refresh_scene_references", CommandArguments.Empty.With("confirm", "true"));

            Assert.That(stale, Is.EqualTo(1));
            Assert.That(applied.Status, Is.EqualTo(CommandStatus.Succeeded), applied.ToJson());
            Assert.That(RefreshSceneReferencesCommand.CountStaleInSceneText(userScenePath), Is.EqualTo(0));
        }
    }
}
