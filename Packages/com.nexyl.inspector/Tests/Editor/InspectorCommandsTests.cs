using System.IO;
using Nexyl.Core.Editor.Commands;
using Nexyl.Inspector.Editor.Commands;
using Nexyl.Inspector.Editor.Settings;
using Nexyl.Inspector.Tests;
using NUnit.Framework;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>L3 tests of nexyl.inspector.describe and nexyl.inspector.set_enabled (P06-T05, handoff 2/3.).</summary>
    internal sealed class InspectorCommandsTests
    {
        private string _settingsPath = string.Empty;
        private string? _originalSettings;

        [SetUp]
        public void SetUp()
        {
            _settingsPath = Path.Combine(InspectorUserSettings.ProjectRoot(), InspectorUserSettings.RelativePath);
            _originalSettings = File.Exists(_settingsPath) ? File.ReadAllText(_settingsPath) : null;
        }

        [TearDown]
        public void TearDown()
        {
            if (_originalSettings == null)
            {
                if (File.Exists(_settingsPath))
                {
                    File.Delete(_settingsPath);
                }
            }
            else
            {
                File.WriteAllText(_settingsPath, _originalSettings);
            }

            InspectorUserSettings.Load(InspectorUserSettings.ProjectRoot()).Save(InspectorUserSettings.ProjectRoot());
            if (_originalSettings == null && File.Exists(_settingsPath))
            {
                File.Delete(_settingsPath);
            }
        }

        [Test]
        public void Describe_AttributedType_ReturnsGeneratedLayout()
        {
            var result = NexylCommands.Run(DescribeTypeCommand.CommandId,
                CommandArguments.Empty.With("type", typeof(AttributeMatrixTarget).FullName!));
            var json = result.ToJson();

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(json, Does.Contain("\"schema\":\"nexyl.inspector-describe/1\""));
            Assert.That(json, Does.Contain("\"layoutSource\":\"generated\""));
            Assert.That(json, Does.Contain("\"name\":\"Press\",\"kind\":\"method\""));
            Assert.That(json, Does.Contain("\"kind\":\"OnValueChanged\",\"arg0\":\"OnWatchedChanged\""));
        }

        [Test]
        public void Describe_UnknownType_FailsWithDiagnostic()
        {
            var result = NexylCommands.Run(DescribeTypeCommand.CommandId, CommandArguments.Empty.With("type", "No.Such.Type"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.ToJson(), Does.Contain(InspectorCommandCodes.TypeNotFound));
        }

        [Test]
        public void SetEnabled_DryRunPlans_ConfirmWritesUserSettings()
        {
            var plan = NexylCommands.Run(SetEnabledCommand.CommandId, CommandArguments.Empty.With("enabled", "false"));

            Assert.That(plan.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(File.Exists(_settingsPath) ? File.ReadAllText(_settingsPath) : null, Is.EqualTo(_originalSettings), "dry-run does not write");
            Assert.That(InspectorUserSettings.Current.Enabled, Is.True);

            var applied = NexylCommands.Run(SetEnabledCommand.CommandId, CommandArguments.Empty.With("enabled", "false").With("confirm", "true"));

            Assert.That(applied.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(InspectorUserSettings.Current.Enabled, Is.False);
            Assert.That(InspectorUserSettings.Load(InspectorUserSettings.ProjectRoot()).Enabled, Is.False);
            Assert.That(Factory_ReturnsNull(), Is.True, "turned off: Unity's default inspector");
        }

        private static bool Factory_ReturnsNull()
        {
            var go = new UnityEngine.GameObject("disabled");
            try
            {
                var editor = UnityEditor.Editor.CreateEditor(go.AddComponent<AttributeMatrixTarget>());
                var ui = Editors.NexylInspectorFactory.Create(editor);
                UnityEngine.Object.DestroyImmediate(editor);
                return ui == null;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
