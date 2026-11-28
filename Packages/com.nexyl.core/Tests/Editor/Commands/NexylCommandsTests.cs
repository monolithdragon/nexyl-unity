using System.IO;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using NUnit.Framework;
using UnityEngine;

namespace Nexyl.Core.Editor.Tests.Commands
{
    /// <summary>
    /// FR-CORE-06 acceptance: the same command object runs from the menu path (<c>RunInteractive</c>), from code
    /// and tests (<c>Run</c>) and from the batchmode entry point, with the D-019 dry-run default.
    /// </summary>
    internal sealed class NexylCommandsTests
    {
        [SetUp]
        public void SetUp() => CounterCommand.ResetState();

        [Test]
        public void Discover_LoadedAssemblies_FindsBuiltInAndTestCommands()
        {
            var catalog = NexylCommands.Discover();

            Assert.That(catalog.TryGet("nexyl.core.list_commands", out _), Is.True);
            Assert.That(catalog.TryGet(CounterCommand.CommandId, out _), Is.True);
        }

        [Test]
        public void Run_DestructiveWithoutConfirm_PlansAndDoesNotApply()
        {
            var result = NexylCommands.Run(CounterCommand.CommandId);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(CounterCommand.Applied, Is.EqualTo(0));
        }

        [Test]
        public void RunInteractive_Confirmed_PlansThenAppliesSameCommand()
        {
            string? shownSummary = null;

            var result = NexylCommands.RunInteractive(CounterCommand.CommandId, null, (title, summary) =>
            {
                shownSummary = summary;
                return true;
            });

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(shownSummary, Is.EqualTo("Increment the counter from 0 to 1."));
            Assert.That(CounterCommand.Executions, Is.EqualTo(2), "One dry-run and one confirmed run.");
            Assert.That(CounterCommand.Applied, Is.EqualTo(1));
        }

        [Test]
        public void RunInteractive_Declined_IsCancelledAndDoesNotApply()
        {
            var result = NexylCommands.RunInteractive(CounterCommand.CommandId, null, (_, __) => false);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Cancelled));
            Assert.That(CounterCommand.Applied, Is.EqualTo(0));
        }

        [Test]
        public void Run_ListCommands_ReturnsJsonWithCommandIds()
        {
            var json = NexylCommands.Run("nexyl.core.list_commands").ToJson();

            Assert.That(json, Does.Contain("\"schema\":\"nexyl.command-list/1\""));
            Assert.That(json, Does.Contain("\"id\":\"" + CounterCommand.CommandId + "\",\"kind\":\"Destructive\""));
        }

        [Test]
        public void Run_UnknownCommand_FailsWithNxl0401()
        {
            var result = NexylCommands.Run("nexyl.test.does_not_exist");

            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.CommandNotFound));
        }

        [Test]
        public void CommandLineEntry_ConfirmedRun_WritesResultInsideProjectAndReturnsZero()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName; // Assets always has a parent.
            const string relative = "Temp/NexylTests/command-result.json";
            var full = Path.Combine(projectRoot, relative);
            try
            {
                var exitCode = CommandLineEntry.Execute(new[]
                {
                    "-nexylCommand", CounterCommand.CommandId, "-nexylArg", "confirm=true", "-nexylResult", relative,
                }, projectRoot);

                Assert.That(exitCode, Is.EqualTo(0));
                Assert.That(CounterCommand.Applied, Is.EqualTo(1));
                Assert.That(File.ReadAllText(full), Does.Contain("\"status\":\"Succeeded\""));
            }
            finally
            {
                if (File.Exists(full))
                {
                    File.Delete(full);
                }
            }
        }

        [Test]
        public void CommandLineEntry_ResultPathOutsideProject_ReturnsOne()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName; // Assets always has a parent.
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("NXL0302"));

            var exitCode = CommandLineEntry.Execute(new[]
            {
                "-nexylCommand", "nexyl.core.list_commands", "-nexylResult", "../outside.json",
            }, projectRoot);

            Assert.That(exitCode, Is.EqualTo(1));
            Assert.That(File.Exists(Path.Combine(Directory.GetParent(projectRoot)!.FullName, "outside.json")), Is.False); // the project folder has a parent.
        }
    }

    /// <summary>Destructive test command with observable static counters, reset in every test's SetUp.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class CounterCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.test.counter";

        internal static int Executions { get; private set; }

        internal static int Applied { get; private set; }

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Increments a test counter.";

        internal static void ResetState()
        {
            Executions = 0;
            Applied = 0;
        }

        public IJsonWritable Execute(CommandContext context)
        {
            Executions++;
            var plan = new Plan(Applied);
            if (!context.IsDryRun)
            {
                Applied++;
            }

            return plan;
        }

        private sealed class Plan : IJsonWritable, IPlanSummary
        {
            private readonly int _from;

            public Plan(int from) => _from = from;

            public string Summarize() => "Increment the counter from " + _from + " to " + (_from + 1) + ".";

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.test-counter/1");
                writer.WriteNumber("from", _from);
                writer.WriteEndObject();
            }
        }
    }
}
