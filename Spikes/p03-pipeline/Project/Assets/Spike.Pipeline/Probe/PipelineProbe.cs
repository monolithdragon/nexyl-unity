// P03-T05 spike (throwaway): checks that the Pipeline discovers the adapter's [CliCommand] and that it runs.
using System.Text;
using Spike.Pipeline.Adapter;
using Unity.Pipeline.Commands;

namespace Spike.Pipeline.Probe
{
    public static class PipelineProbe
    {
        // -executeMethod Spike.Pipeline.Probe.PipelineProbe.Run
        public static void Run()
        {
            SpikeCommands.Report();
            var found = new StringBuilder();
            int total = 0;
            foreach (var info in CommandRegistry.DiscoverCommands())
            {
                total++;
                if (info.Group != null && info.Group.StartsWith("nexyl", System.StringComparison.Ordinal)) found.Append(info.FullName).Append(';');
            }
            var exit = PipelineAdapter.Scan(true);
            SpikeCommands.Write("probe.json", "{\"discoveredTotal\":" + total + ",\"nexylCommands\":\"" + found + "\",\"directInvokeExit\":\"" + exit + "\",\"result\":" + PipelineAdapter.LastResult + "}");
        }
    }
}
