using System;
using Nexyl.Core.Editor.Pipeline;
using NUnit.Framework;
using Unity.Pipeline.Commands;

namespace Nexyl.Core.Editor.Pipeline.Tests
{
    /// <summary>
    /// FR-CORE-07 acceptance: with com.unity.pipeline installed, the Pipeline registry finds the Nexyl commands,
    /// and they run through the Nexyl command layer. This assembly compiles only with NEXYL_HAS_PIPELINE.
    /// </summary>
    internal sealed class NexylPipelineCommandsTests
    {
        [Test]
        public void DiscoverCommands_PipelineInstalled_FindsNexylListAndRun()
        {
            var found = 0;
            foreach (var info in CommandRegistry.DiscoverCommands())
            {
                if (string.Equals(info.Group, NexylPipelineCommands.Group, StringComparison.Ordinal) &&
                    (info.Name == "list" || info.Name == "run"))
                {
                    found++;
                }
            }

            Assert.That(found, Is.EqualTo(2));
        }

        [Test]
        public void List_ReturnsNexylEnvelope()
        {
            Assert.That(NexylPipelineCommands.List(), Does.Contain("\"schema\":\"nexyl.command-list/1\""));
        }

        [Test]
        public void Run_DestructiveWithoutConfirm_OnlyPlans()
        {
            var json = NexylPipelineCommands.Run("nexyl.test.counter");

            Assert.That(json, Does.Contain("\"status\":\"PlannedOnly\""));
        }

        [Test]
        public void Run_InvalidArgs_FailsWithNxl0402()
        {
            var json = NexylPipelineCommands.Run("nexyl.core.list_commands", "novalue");

            Assert.That(json, Does.Contain("NXL0402"));
        }
    }
}
