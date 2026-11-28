using System.IO;
using System.Linq;
using Nexyl.Core.Editor.Commands;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nexyl.Workflow.Editor.Tests
{
    /// <summary>
    /// FR-WF-01…03 on the real project. ROADMAP P05 criterion 3: constants generation is deterministic and writes
    /// only on change.
    /// </summary>
    internal sealed class WorkflowEditorTests
    {
        private const string OutputFolder = "Temp/NexylWorkflowTests";
        private const string MainScene = "Assets/Nexyl.Sandbox/Scenes/Main.unity";

        private string _root = string.Empty;
        private string? _savedSettings;

        [SetUp]
        public void SetUp()
        {
            _root = Directory.GetParent(Application.dataPath)!.FullName; // Assets always has a parent.
            var settings = Path.Combine(_root, WorkflowUserSettings.RelativePath);
            _savedSettings = File.Exists(settings) ? File.ReadAllText(settings) : null;
            DeleteOutput();
        }

        [TearDown]
        public void TearDown()
        {
            DeleteOutput();
            var settings = Path.Combine(_root, WorkflowUserSettings.RelativePath);
            if (_savedSettings != null)
            {
                File.WriteAllText(settings, _savedSettings);
            }
            else if (File.Exists(settings))
            {
                File.Delete(settings);
            }

            BootstrapPlayMode.Apply(WorkflowUserSettings.Load(_root));
        }

        [Test]
        public void GenerateConstants_RunTwice_WritesOnceAndSameBytes()
        {
            var args = CommandArguments.Empty.With("output_folder", OutputFolder).With("namespace", "Sandbox");
            var file = Path.Combine(_root, OutputFolder, "GameConstants.cs");

            var plan = NexylCommands.Run(GenerateConstantsCommand.CommandId, args);
            Assert.That(File.Exists(file), Is.False, "The dry-run does not write.");

            var first = NexylCommands.Run(GenerateConstantsCommand.CommandId, args.With("confirm", "true"));
            var bytes = File.ReadAllBytes(file);
            var stamp = new System.DateTime(2020, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);
            File.SetLastWriteTimeUtc(file, stamp);
            var second = NexylCommands.Run(GenerateConstantsCommand.CommandId, args.With("confirm", "true"));

            Assert.That(plan.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(first.ToJson(), Does.Contain("\"changed\":true,\"written\":true"));
            Assert.That(second.ToJson(), Does.Contain("\"changed\":false,\"written\":false"));
            Assert.That(File.GetLastWriteTimeUtc(file), Is.EqualTo(stamp), "An unchanged file is not rewritten.");
            Assert.That(File.ReadAllBytes(file), Is.EqualTo(bytes));
            Assert.That(File.ReadAllText(file), Does.Contain("public const string Main = \"" + MainScene + "\";"));
        }

        [Test]
        public void GenerateConstants_InvalidNamespace_FailsWithNxl5001()
        {
            var result = NexylCommands.Run(GenerateConstantsCommand.CommandId, CommandArguments.Empty.With("namespace", "My Game"));

            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(WorkflowDiagnosticCodes.InvalidIdentifier));
        }

        [Test]
        public void ListScenes_Sandbox_StartsWithBuildScene()
        {
            var json = NexylCommands.Run("nexyl.workflow.list_scenes").ToJson();

            Assert.That(json, Does.Contain("{\"name\":\"Main\",\"path\":\"" + MainScene + "\",\"buildIndex\":0}"));
        }

        [Test]
        public void OpenScene_MissingScene_FailsWithNxl5002()
        {
            var result = NexylCommands.Run(OpenSceneCommand.CommandId,
                CommandArguments.Empty.With("scene", "Assets/Missing.unity").With("confirm", "true"));

            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(WorkflowDiagnosticCodes.SceneNotFound));
        }

        [Test]
        public void OpenScene_WithoutConfirm_OnlyPlans()
        {
            var before = EditorSceneManager.GetActiveScene().path;

            // additive=true: the test runner's scene may have unsaved changes, which would correctly give NXL5003.
            var result = NexylCommands.Run(OpenSceneCommand.CommandId, CommandArguments.Empty.With("scene", MainScene).With("additive", "true"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.PlannedOnly), result.ToJson());
            Assert.That(EditorSceneManager.GetActiveScene().path, Is.EqualTo(before));
        }

        [Test]
        public void SetBootstrap_Confirmed_SetsPlayModeStartSceneAndSavesUserSetting()
        {
            var settingsFile = Path.Combine(_root, WorkflowUserSettings.RelativePath);
            var plan = NexylCommands.Run(SetBootstrapCommand.CommandId);
            Assert.That(File.Exists(settingsFile) ? File.ReadAllText(settingsFile) : null, Is.EqualTo(_savedSettings), "The dry-run does not write.");

            var applied = NexylCommands.Run(SetBootstrapCommand.CommandId, CommandArguments.Empty.With("confirm", "true"));

            Assert.That(plan.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(applied.Status, Is.EqualTo(CommandStatus.Succeeded), applied.ToJson());
            Assert.That(EditorSceneManager.playModeStartScene, Is.Not.Null);
            Assert.That(UnityEditor.AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene), Is.EqualTo(MainScene));
            Assert.That(WorkflowUserSettings.Load(_root).PlayFromBootstrap, Is.True);

            NexylCommands.Run(SetBootstrapCommand.CommandId, CommandArguments.Empty.With("enabled", "false").With("confirm", "true"));
            Assert.That(EditorSceneManager.playModeStartScene, Is.Null);
        }

        [Test]
        public void SceneSwitcher_Filter_ShowsMatchingScenes()
        {
            // Batchmode has no graphics device to show a window, so build the UI of an unshown instance.
            var window = ScriptableObject.CreateInstance<SceneSwitcherWindow>();
            window.Build();
            try
            {
                Assert.That(window.VisibleScenes.Any(s => s.Path == MainScene), Is.True);

                window.SetFilter("does-not-exist");
                Assert.That(window.VisibleScenes, Is.Empty);

                window.SetFilter("main");
                Assert.That(window.VisibleScenes.Single().Path, Is.EqualTo(MainScene));
            }
            finally
            {
                Object.DestroyImmediate(window);
            }
        }

        private void DeleteOutput()
        {
            var folder = Path.Combine(_root, OutputFolder);
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
