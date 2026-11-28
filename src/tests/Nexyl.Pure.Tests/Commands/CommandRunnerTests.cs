using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Commands
{
    internal sealed class CommandRunnerTests
    {
        private static readonly DateTime FixedStart = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Run_DestructiveWithoutConfirm_PlansOnly()
        {
            var command = new RecordingCommand(CommandKind.Destructive);

            var result = CommandRunner.Run(command);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(result.DryRun, Is.True);
            Assert.That(command.LastDryRun, Is.True);
            Assert.That(command.Applied, Is.EqualTo(0));
        }

        [Test]
        public void Run_DestructiveWithConfirm_Applies()
        {
            var command = new RecordingCommand(CommandKind.Destructive);

            var result = CommandRunner.Run(command, Args("confirm=true"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(result.DryRun, Is.False);
            Assert.That(command.Applied, Is.EqualTo(1));
        }

        [Test]
        public void Run_DestructiveWithConfirmAndDryRun_PlansOnly()
        {
            var command = new RecordingCommand(CommandKind.Destructive);

            var result = CommandRunner.Run(command, Args("confirm=true", "dry_run=true"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.PlannedOnly));
            Assert.That(command.Applied, Is.EqualTo(0));
        }

        [Test]
        public void Run_ReadOnly_NeverDryRun()
        {
            var command = new RecordingCommand(CommandKind.ReadOnly);

            var result = CommandRunner.Run(command);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Succeeded));
            Assert.That(result.DryRun, Is.False);
        }

        [Test]
        public void Run_CommandThrows_FailsWithNxl0403()
        {
            var command = new RecordingCommand(CommandKind.ReadOnly) { Throw = true };

            var result = CommandRunner.Run(command);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.CommandThrew));
            Assert.That(result.Diagnostics[0].Message, Does.Contain("InvalidOperationException"));
        }

        [Test]
        public void Run_ErrorDiagnostic_Fails()
        {
            var command = new RecordingCommand(CommandKind.ReadOnly) { RequireName = true };

            var result = CommandRunner.Run(command);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.InvalidCommandArgument));
        }

        [Test]
        public void Run_InvalidBool_ReportsNxl0402()
        {
            var command = new RecordingCommand(CommandKind.ReadOnly);

            var result = CommandRunner.Run(command, Args("verbose=yes"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Message, Does.Contain("verbose"));
        }

        [Test]
        public void Run_Cancelled_IsCancelled()
        {
            var command = new RecordingCommand(CommandKind.Destructive) { CancelRun = true };

            var result = CommandRunner.Run(command, Args("confirm=true"));

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Cancelled));
        }

        [Test]
        public void Run_InvalidIdentifier_FailsWithoutExecuting()
        {
            var command = new RecordingCommand(CommandKind.ReadOnly, "Bad.Id");

            var result = CommandRunner.Run(command);

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.InvalidCommandDefinition));
            Assert.That(command.Executions, Is.EqualTo(0));
        }

        [Test]
        public void ToJson_FixedRun_MatchesEnvelopeSchema()
        {
            var command = new RecordingCommand(CommandKind.Destructive);

            var json = CommandRunner.Run(command, null, () => FixedStart, "run1").ToJson();

            Assert.That(json, Does.StartWith(
                "{\"schema\":\"nexyl.command-result/1\",\"command\":\"nexyl.test.record\",\"runId\":\"run1\"," +
                "\"status\":\"PlannedOnly\",\"dryRun\":true,\"startedUtc\":\"2026-11-28T12:00:00.000Z\",\"durationMs\":"));
            Assert.That(json, Does.EndWith(",\"data\":{\"schema\":\"nexyl.test/1\",\"dryRun\":true},\"diagnostics\":[]}"));
        }

        [Test]
        public void ToJson_DiagnosticWithLocation_WritesLocation()
        {
            var diagnostic = new Diagnostic("NXL0402", Severity.Error, "Bad \"value\".", "commands#nxl0402",
                new DiagnosticLocation(assetPath: "Assets/a.asset", line: 3));
            var result = new CommandResult("nexyl.test.record", "r", CommandStatus.Failed, false, FixedStart, 5, null, new[] { diagnostic });

            var json = result.ToJson();

            Assert.That(json, Does.EndWith(
                "\"durationMs\":5,\"data\":null,\"diagnostics\":[{\"code\":\"NXL0402\",\"severity\":\"Error\"," +
                "\"message\":\"Bad \\\"value\\\".\",\"helpAnchor\":\"commands#nxl0402\",\"location\":{\"assetPath\":\"Assets/a.asset\",\"line\":3}}]}"));
        }

        [Test]
        public void NotFound_UnknownId_FailsWithNxl0401()
        {
            var result = CommandRunner.NotFound("nexyl.test.missing");

            Assert.That(result.Status, Is.EqualTo(CommandStatus.Failed));
            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.CommandNotFound));
        }

        internal static CommandArguments Args(params string[] items)
        {
            Assert.That(CommandArguments.TryParse(items, out var arguments, out _), Is.True);
            return arguments;
        }

        internal sealed class RecordingCommand : INexylCommand
        {
            public RecordingCommand(CommandKind kind, string id = "nexyl.test.record")
            {
                Kind = kind;
                Id = id;
            }

            public string Id { get; }

            public CommandKind Kind { get; }

            public string Description => "Records how it was called.";

            public bool Throw { get; set; }

            public bool RequireName { get; set; }

            public bool CancelRun { get; set; }

            public int Executions { get; private set; }

            public int Applied { get; private set; }

            public bool LastDryRun { get; private set; }

            public IJsonWritable? Execute(CommandContext context)
            {
                Executions++;
                LastDryRun = context.IsDryRun;
                if (Throw)
                {
                    throw new InvalidOperationException("boom");
                }

                if (RequireName && context.RequireString("name") == null)
                {
                    return null;
                }

                context.GetBool("verbose", false);
                if (CancelRun)
                {
                    context.Cancel();
                    return null;
                }

                if (!context.IsDryRun)
                {
                    Applied++;
                }

                return new Data(context.IsDryRun);
            }

            private sealed class Data : IJsonWritable
            {
                private readonly bool _dryRun;

                public Data(bool dryRun) => _dryRun = dryRun;

                public void WriteJson(JsonWriter writer)
                {
                    writer.WriteStartObject();
                    writer.WriteString("schema", "nexyl.test/1");
                    writer.WriteBool("dryRun", _dryRun);
                    writer.WriteEndObject();
                }
            }
        }
    }

    internal sealed class CommandCatalogTests
    {
        [Test]
        public void Constructor_DuplicateAndInvalidIds_AreRejected()
        {
            var catalog = new CommandCatalog(new INexylCommand[]
            {
                new CommandRunnerTests.RecordingCommand(CommandKind.ReadOnly, "nexyl.test.b"),
                new CommandRunnerTests.RecordingCommand(CommandKind.ReadOnly, "nexyl.test.a"),
                new CommandRunnerTests.RecordingCommand(CommandKind.ReadOnly, "nexyl.test.dup"),
                new CommandRunnerTests.RecordingCommand(CommandKind.ReadOnly, "nexyl.test.dup"),
                new CommandRunnerTests.RecordingCommand(CommandKind.ReadOnly, "not valid"),
            });

            Assert.That(catalog.Commands.Count, Is.EqualTo(2));
            Assert.That(catalog.Commands[0].Id, Is.EqualTo("nexyl.test.a"));
            Assert.That(catalog.TryGet("nexyl.test.dup", out _), Is.False);
            Assert.That(catalog.Rejected.Count, Is.EqualTo(3));
            Assert.That(catalog.Rejected[0].Code, Is.EqualTo(DiagnosticCodes.InvalidCommandDefinition));
        }

        [Test]
        public void Run_UnknownId_FailsWithNxl0401()
        {
            var catalog = new CommandCatalog(new List<INexylCommand>());

            var result = catalog.Run("nexyl.test.missing");

            Assert.That(result.Diagnostics[0].Code, Is.EqualTo(DiagnosticCodes.CommandNotFound));
        }
    }
}
