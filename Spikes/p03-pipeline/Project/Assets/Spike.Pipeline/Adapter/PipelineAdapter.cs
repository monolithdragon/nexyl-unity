// P03-T05 spike (throwaway): thin leaf adapter; compiles only when com.unity.pipeline >= 1.0.0 is installed (D-009).
using Unity.Pipeline.Commands;

namespace Spike.Pipeline.Adapter
{
    public static class PipelineAdapter
    {
        [CliCommand("nexyl.spike", "scan", "P03 spike: dry-run scan through the Nexyl command layer", Effect = CommandEffect.ReadOnly)]
        public static ExitCode Scan([CliArg("dry_run", "Plan only, change nothing")] bool dryRun = true)
        {
            LastResult = SpikeCommands.Scan(dryRun);
            return ExitCode.Success;
        }

        public static string LastResult { get; private set; } = "";
    }
}
