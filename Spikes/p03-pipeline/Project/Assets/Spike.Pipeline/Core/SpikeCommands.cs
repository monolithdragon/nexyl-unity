// P03-T05 spike (throwaway): stands for the Nexyl command layer (FR-CORE-06). Knows nothing about the Pipeline.
using System;
using System.IO;
using UnityEditor.Compilation;
using UnityEngine;

namespace Spike.Pipeline
{
    public static class SpikeCommands
    {
        public static string Scan(bool dryRun) => "{\"command\":\"nexyl.spike.scan\",\"dryRun\":" + (dryRun ? "true" : "false") + "}";

        // -executeMethod Spike.Pipeline.SpikeCommands.Report : which spike assemblies were compiled.
        public static void Report()
        {
            bool adapter = false, probe = false;
            foreach (var a in CompilationPipeline.GetAssemblies(AssembliesType.Editor))
            {
                if (a.name == "Spike.Pipeline.Adapter") adapter = true;
                if (a.name == "Spike.Pipeline.Probe") probe = true;
            }
            string defines = string.Join(",", Array.FindAll(UnityEditor.EditorUserBuildSettings.activeScriptCompilationDefines, d => d.StartsWith("NEXYL", StringComparison.Ordinal)));
            Write("report.json", "{\"unity\":\"" + Application.unityVersion + "\",\"adapterCompiled\":" + Lower(adapter) + ",\"probeCompiled\":" + Lower(probe) + ",\"globalNexylDefines\":\"" + defines + "\"}");
        }

        private static string Lower(bool b) => b ? "true" : "false";

        public static void Write(string name, string json)
        {
            string dir = Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT") ?? Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../artifacts/spikes/pipeline"));
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, name), json);
        }
    }
}
