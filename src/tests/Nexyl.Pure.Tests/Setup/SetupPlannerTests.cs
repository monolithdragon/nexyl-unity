using System;
using System.Collections.Generic;
using System.Linq;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using Nexyl.Setup.Editor;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Setup
{
    internal sealed class SetupPlannerTests
    {
        private static readonly DateTime Now = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        private static readonly IReadOnlyDictionary<string, string> Tokens = SetupTokens.ForProject("my-game");

        [Test]
        public void Plan_EmptyProjectWithDefaultProfile_PlansEveryKind()
        {
            var project = new FakeProject();

            var plan = SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);

            Assert.That(plan.HasErrors, Is.False, string.Join("\n", plan.Diagnostics));
            Assert.That(plan.Actions.Select(a => a.Kind).Distinct(), Is.EquivalentTo(new[]
            {
                ActionKind.CreateFolder, ActionKind.CreateAssembly, ActionKind.CreateFile, ActionKind.ModifySetting,
            }));
            Assert.That(plan.Actions.Any(a => a.Target == "Assets/_Project/Scripts/Runtime/MyGame.asmdef"), Is.True);
            var folders = plan.Actions.Where(a => a.Kind == ActionKind.CreateFolder).Select(a => a.Target).ToList();
            Assert.That(folders.IndexOf("Assets/_Project"), Is.LessThan(folders.IndexOf("Assets/_Project/Scripts")));
            Assert.That(folders, Does.Not.Contain("Assets"), "Existing folders are not planned.");
        }

        [Test]
        public void Plan_Assembly_AddsScriptAnchorSoUnityCompilesIt()
        {
            // Unity warns about an asmdef without scripts ("will not be compiled"); the console must stay clean (D-015).
            var plan = SetupPlanner.Plan(BuiltInProfiles.Default(), new FakeProject(), Tokens, Now);

            var anchor = plan.Actions.Single(a => a.Target == "Assets/_Project/Scripts/Runtime/AssemblyInfo.cs");
            Assert.That(anchor.Kind, Is.EqualTo(ActionKind.CreateFile));
            Assert.That(anchor.Content, Does.StartWith("// "));
        }

        [Test]
        public void Plan_DoesNotWriteAnything()
        {
            var project = new FakeProject();
            var before = project.Snapshot();

            SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);

            Assert.That(project.Writes, Is.EqualTo(0));
            Assert.That(project.Snapshot(), Is.EqualTo(before));
        }

        [Test]
        public void ApplyThenPlan_DefaultProfile_SecondPlanHasNoActions()
        {
            var project = new FakeProject();
            var plan = SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);

            var report = SetupApplier.Apply(plan, project, project, "run1");
            var second = SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);

            Assert.That(report.Applied, Is.EqualTo(plan.Actions.Count));
            Assert.That(second.Actions, Is.Empty);
            Assert.That(second.Summarize(), Does.Contain("Nothing to do"));
        }

        [Test]
        public void Apply_FailureInTheMiddle_RollsBackToTheStartState()
        {
            var project = new FakeProject();
            var before = project.Snapshot();
            var plan = SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);
            project.FailOnWrite = plan.Actions.Count - 1;

            var report = SetupApplier.Apply(plan, project, project, "run1");

            Assert.That(report.Applied, Is.EqualTo(0));
            Assert.That(report.RolledBack, Is.EqualTo(plan.Actions.Count - 2));
            Assert.That(report.Diagnostics.Single().Code, Is.EqualTo(SetupDiagnosticCodes.ApplyFailed));
            Assert.That(project.Snapshot(), Is.EqualTo(before));
        }

        [Test]
        public void Plan_ExistingDifferentFile_CreateIfMissingKeepsIt()
        {
            var project = new FakeProject();
            project.Files[".gitignore"] = "custom\n";

            var plan = SetupPlanner.Plan(BuiltInProfiles.Default(), project, Tokens, Now);

            Assert.That(plan.Actions.Any(a => a.Target == ".gitignore"), Is.False);
            Assert.That(plan.Diagnostics.Single(d => d.Code == SetupDiagnosticCodes.ExistingFileKept).Severity, Is.EqualTo(Severity.Info));
        }

        [Test]
        public void Apply_OverwriteMode_BacksUpAndRollbackRestores()
        {
            var project = new FakeProject();
            project.Files["a.txt"] = "old\r\n";
            var profile = new ProfileData(1, "p", "p",
                files: new[] { new FileSpec("a.txt", "new\n", FileWriteMode.Overwrite), new FileSpec("b.txt", "b") });
            var plan = SetupPlanner.Plan(profile, project, Tokens, Now);
            project.FailOnWrite = 2;

            SetupApplier.Apply(plan, project, project, "run1");

            Assert.That(plan.Actions[0].Kind, Is.EqualTo(ActionKind.ModifyFile));
            Assert.That(plan.Actions[0].Risk, Is.EqualTo(ActionRisk.High));
            Assert.That(project.Backups["run1/a.txt"], Is.EqualTo("old\r\n"));
            Assert.That(project.Files["a.txt"], Is.EqualTo("old\r\n"));
            Assert.That(project.Files.ContainsKey("b.txt"), Is.False);
        }

        [Test]
        public void Plan_CrLfOnlyDifference_IsNotAChange()
        {
            var project = new FakeProject();
            project.Files["a.txt"] = "line\r\n";
            var profile = new ProfileData(1, "p", "p", files: new[] { new FileSpec("a.txt", "line\n", FileWriteMode.Overwrite) });

            Assert.That(SetupPlanner.Plan(profile, project, Tokens, Now).Actions, Is.Empty);
        }

        [TestCase("../outside.txt", "NXL0302")]
        [TestCase("C:/Windows/x.txt", "NXL0302")]
        public void Plan_UnsafeTarget_IsRejected(string target, string code)
        {
            var profile = new ProfileData(1, "p", "p", files: new[] { new FileSpec(target, "x") });

            var plan = SetupPlanner.Plan(profile, new FakeProject(), Tokens, Now);

            Assert.That(plan.Actions, Is.Empty);
            Assert.That(plan.Diagnostics.Single().Code, Is.EqualTo(code));
            Assert.That(plan.HasErrors, Is.True);
        }

        [Test]
        public void Plan_InvalidSettings_ReportErrors()
        {
            var profile = new ProfileData(1, "p", "p", settings: new[]
            {
                new SettingSpec("editor.unknown", "1"),
                new SettingSpec(SetupSettingKeys.SerializationMode, "Yaml"),
                new SettingSpec(SetupSettingKeys.DisableDomainReload, "TRUE"),
                new SettingSpec(SetupSettingKeys.DisableDomainReload, "true"),
            });

            var plan = SetupPlanner.Plan(profile, new FakeProject(), Tokens, Now);

            Assert.That(plan.Diagnostics.Select(d => d.Code), Is.EqualTo(new[]
            {
                SetupDiagnosticCodes.UnsupportedSetting, SetupDiagnosticCodes.InvalidSettingValue, SetupDiagnosticCodes.DuplicateTarget,
            }));
            Assert.That(plan.Actions.Single().Content, Is.EqualTo("true"), "The value is normalized.");
        }

        [Test]
        public void Plan_NewerSchema_IsRejected()
        {
            var plan = SetupPlanner.Plan(new ProfileData(ProfileData.CurrentSchemaVersion + 1, "p", "p"), new FakeProject(), Tokens, Now);

            Assert.That(plan.Diagnostics.Single().Code, Is.EqualTo(SetupDiagnosticCodes.UnsupportedSchemaVersion));
        }

        [Test]
        public void Plan_Packages_WarnsThatThisBuildDoesNotAddThem()
        {
            var plan = SetupPlanner.Plan(new ProfileData(1, "p", "p", packages: new[] { "com.unity.inputsystem" }), new FakeProject(), Tokens, Now);

            Assert.That(plan.Diagnostics.Single().Severity, Is.EqualTo(Severity.Warning));
            Assert.That(plan.HasErrors, Is.False);
        }

        [Test]
        public void WriteJson_SameInput_IsDeterministic()
        {
            string Json()
            {
                var writer = new JsonWriter();
                SetupPlanner.Plan(BuiltInProfiles.Default(), new FakeProject(), Tokens, Now).WriteJson(writer);
                return writer.ToString();
            }

            Assert.That(Json(), Is.EqualTo(Json()));
            Assert.That(Json(), Does.StartWith("{\"schema\":\"nexyl.setup-plan/1\",\"profileId\":\"default\""));
        }
    }

    internal sealed class SetupTokensTests
    {
        [TestCase("my-game 2", "MyGame2")]
        [TestCase("3d shooter", "_3dShooter")]
        [TestCase("---", "Game")]
        [TestCase("Nexyl", "Nexyl")]
        public void ToNamespace_ProjectName_GivesIdentifier(string name, string expected) =>
            Assert.That(SetupTokens.ToNamespace(name), Is.EqualTo(expected));

        [Test]
        public void Apply_KnownAndUnknownTokens_ReplacesOnlyKnown()
        {
            var text = SetupTokens.Apply("{{PROJECT_NAMESPACE}}.Editor {{OTHER}} {{", SetupTokens.ForProject("my game"));

            Assert.That(text, Is.EqualTo("MyGame.Editor {{OTHER}} {{"));
        }

        [Test]
        public void AsmdefText_EditorAssembly_MatchesLayout()
        {
            var text = AsmdefText.Create("A.Editor", "A.Editor", new[] { "A" }, isEditor: true);

            Assert.That(text, Does.StartWith("{\n  \"name\": \"A.Editor\",\n  \"rootNamespace\": \"A.Editor\",\n  \"references\": [\n    \"A\"\n  ],\n  \"includePlatforms\": [\n    \"Editor\"\n  ],"));
            Assert.That(text, Does.EndWith("\"noEngineReferences\": false\n}\n"));
        }
    }
}
