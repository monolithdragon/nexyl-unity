using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Nexyl.Core.Editor.Commands;
using Nexyl.Core.Hashing;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Setup.Editor.Tests
{
    /// <summary>
    /// ROADMAP P05 criteria 1 and 2 on the real project: the dry-run leaves the file system unchanged, a failed apply
    /// is rolled back, and a second plan after an apply is empty.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class SetupEditorTests
    {
        private const string TestRoot = "Temp/NexylSetupTests";
        private static readonly string[] IgnoredTopFolders = { "Library", "Temp", "Logs", "UserSettings", "obj" };

        private string _projectRoot = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _projectRoot = Directory.GetParent(Application.dataPath)!.FullName; // Assets always has a parent.
            DeleteTestRoot();
        }

        [TearDown]
        public void TearDown() => DeleteTestRoot();

        [Test]
        public void ApplyCommand_WithoutConfirm_LeavesProjectFilesUnchanged()
        {
            var before = SnapshotProject();

            var result = NexylCommands.Run("nexyl.setup.apply");

            Assert.That(result.Status, Is.EqualTo(CommandStatus.PlannedOnly), result.ToJson());
            Assert.That(((SetupPlan)result.Data!).Actions, Is.Not.Empty, "The sandbox does not have the default layout."); // Data is the plan.
            Assert.That(SnapshotProject(), Is.EqualTo(before));
        }

        [Test]
        public void PlanCommand_UnknownProfile_FailsWithNxl4001()
        {
            var result = NexylCommands.Run("nexyl.setup.plan", CommandArguments.Empty.With("profile", "Assets/Missing.asset"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(SetupDiagnosticCodes.ProfileNotFound));
        }

        [Test]
        public void Apply_FailureOnLastAction_RollsBackFilesFoldersAndSetting()
        {
            var project = new EditorProject(_projectRoot);
            SetupSettingsAccess.TryGet(SetupSettingKeys.LineEndingsForNewScripts, out var lineEndings);
            var plan = SetupPlanner.Plan(TestProfile(Other(lineEndings)), project, SetupTokens.ForProject("Sandbox"), DateTime.UtcNow);
            var writer = new FailingWriter(project, failOnSetting: true);
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("NXL4005"));

            var report = SetupApplier.Apply(plan, project, writer, "test-run");

            Assert.That(report.Diagnostics.Single().Code, Is.EqualTo(SetupDiagnosticCodes.ApplyFailed));
            Assert.That(Directory.Exists(Path.Combine(_projectRoot, TestRoot)), Is.False);
            SetupSettingsAccess.TryGet(SetupSettingKeys.LineEndingsForNewScripts, out var after);
            Assert.That(after, Is.EqualTo(lineEndings));
        }

        [Test]
        public void ApplyThenPlan_RealFiles_SecondPlanIsEmpty()
        {
            var project = new EditorProject(_projectRoot);
            var tokens = SetupTokens.ForProject("Sandbox");
            var plan = SetupPlanner.Plan(TestProfile(null), project, tokens, DateTime.UtcNow);

            var report = SetupApplier.Apply(plan, project, project, "test-run");
            var second = SetupPlanner.Plan(TestProfile(null), project, tokens, DateTime.UtcNow);

            Assert.That(report.Applied, Is.EqualTo(plan.Actions.Count));
            Assert.That(File.ReadAllText(Path.Combine(_projectRoot, TestRoot, "a", "Sandbox.asmdef")), Does.Contain("\"name\": \"Sandbox\""));
            Assert.That(second.Actions, Is.Empty);
        }

        [Test]
        public void SetupProfile_CopyOfDefault_RoundTripsToData()
        {
            var asset = ScriptableObject.CreateInstance<SetupProfile>();
            try
            {
                asset.CopyFrom(BuiltInProfiles.Default());

                var data = asset.ToData();

                Assert.That(data.ProfileId, Is.EqualTo(BuiltInProfiles.DefaultId));
                Assert.That(data.Folders, Is.EqualTo(BuiltInProfiles.Default().Folders));
                Assert.That(data.Assemblies.Count, Is.EqualTo(2));
                Assert.That(data.Settings.Count, Is.EqualTo(BuiltInProfiles.Default().Settings.Count));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(asset);
            }
        }

        private static ProfileData TestProfile(string? lineEndings) =>
            new ProfileData(1, "test", "test",
                folders: new[] { TestRoot + "/a/b" },
                files: new[] { new FileSpec(TestRoot + "/a/readme.txt", "hello {{PROJECT_NAME}}\n") },
                assemblies: new[] { new AssemblySpec("{{PROJECT_NAMESPACE}}", "{{PROJECT_NAMESPACE}}", TestRoot + "/a") },
                settings: lineEndings == null ? null : new[] { new SettingSpec(SetupSettingKeys.LineEndingsForNewScripts, lineEndings) });

        private static string Other(string lineEndings) => lineEndings == "Unix" ? "Windows" : "Unix";

        private void DeleteTestRoot()
        {
            var full = Path.Combine(_projectRoot, TestRoot);
            if (Directory.Exists(full))
            {
                Directory.Delete(full, true);
            }
        }

        private string SnapshotProject()
        {
            var lines = new List<string>();
            foreach (var file in Directory.EnumerateFiles(_projectRoot, "*", SearchOption.AllDirectories))
            {
                var relative = file.Substring(_projectRoot.Length + 1).Replace('\\', '/');
                var top = relative.Split('/')[0];
                if (IgnoredTopFolders.Contains(top) || relative.EndsWith(".csproj", StringComparison.Ordinal) ||
                    relative.EndsWith(".sln", StringComparison.Ordinal) || relative.EndsWith(".slnx", StringComparison.Ordinal))
                {
                    continue;
                }

                lines.Add(relative + "=" + StableHash.ToHex(StableHash.Fnv1a64(Encoding.UTF8.GetString(File.ReadAllBytes(file)))));
            }

            foreach (var directory in Directory.EnumerateDirectories(_projectRoot, "*", SearchOption.AllDirectories))
            {
                var relative = directory.Substring(_projectRoot.Length + 1).Replace('\\', '/');
                if (!IgnoredTopFolders.Contains(relative.Split('/')[0]))
                {
                    lines.Add(relative + "/");
                }
            }

            lines.Sort(StringComparer.Ordinal);
            return string.Join("\n", lines);
        }

        /// <summary>Delegates to the real project and throws when a setting is written, after the files.</summary>
        private sealed class FailingWriter : IProjectWriter
        {
            private readonly IProjectWriter _inner;
            private bool _failOnSetting;

            public FailingWriter(IProjectWriter inner, bool failOnSetting)
            {
                _inner = inner;
                _failOnSetting = failOnSetting;
            }

            public void CreateFolder(string path) => _inner.CreateFolder(path);

            public void DeleteFolder(string path) => _inner.DeleteFolder(path);

            public void WriteFile(string path, string content) => _inner.WriteFile(path, content);

            public void DeleteFile(string path) => _inner.DeleteFile(path);

            public void SetSetting(string key, string value)
            {
                if (_failOnSetting)
                {
                    _failOnSetting = false;
                    throw new IOException("Injected failure.");
                }

                _inner.SetSetting(key, value);
            }

            public void Backup(string runId, string path, string content) => _inner.Backup(runId, path, content);
        }
    }
}
