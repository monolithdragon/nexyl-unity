// P03-T03 spike (throwaway): batchmode entry points. Output folder: NEXYL_SPIKE_OUT (set by run-spike.ps1).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace Spike.Statics.Editor
{
    [Serializable]
    public sealed class ScanReport
    {
        public string unityVersion = "";
        public string prefix = "";
        public int assemblies;
        public int types;
        public int staticFields;
        public double scanMilliseconds;
        public double locateMilliseconds;
        public int withExpectation;
        public int exactRiskMatches;
        public int actionableTruePositives;
        public int actionableFalsePositives;
        public int actionableFalseNegatives;
        public int unexpectedFindings;
        public int locatedCorrectly;
        public int locatable;
        public List<Finding> findings = new List<Finding>();
    }

    public static class SpikeRunner
    {
        public static string OutDir =>
            Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT") ?? Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../artifacts/spikes/statics"));

        // -executeMethod Spike.Statics.Editor.SpikeRunner.ScanCorpus
        public static void ScanCorpus() => Write("scan.json", Run("Spike.Statics.Corpus", keepFindings: true));

        // -executeMethod Spike.Statics.Editor.SpikeRunner.ScanGenerated (performance, NFR-04: 5 000 types <= 5 s)
        public static void ScanGenerated() => Write("perf.json", Run("Spike.Statics.Generated", keepFindings: false));

        public static ScanReport Run(string prefix, bool keepFindings)
        {
            var report = new ScanReport { unityVersion = Application.unityVersion, prefix = prefix };
            var watch = Stopwatch.StartNew();
            var assemblies = StaticsScanner.UserAssemblies(prefix);
            var findings = StaticsScanner.Scan(assemblies, out report.types);
            report.scanMilliseconds = watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            SourceLocator.Locate(assemblies, findings);
            report.locateMilliseconds = watch.Elapsed.TotalMilliseconds;
            report.assemblies = assemblies.Count;
            report.staticFields = findings.Count;

            foreach (var f in findings)
            {
                if (!f.hasExpectation) { if (f.reported) report.unexpectedFindings++; continue; }
                report.withExpectation++;
                if (f.risk == f.expectedRisk) report.exactRiskMatches++;
                bool predicted = f.risk == "High" || f.risk == "Medium";
                bool actual = f.expectedRisk == "High" || f.expectedRisk == "Medium";
                if (predicted && actual) report.actionableTruePositives++;
                else if (predicted) report.actionableFalsePositives++;
                else if (actual) report.actionableFalseNegatives++;
                if (f.reported)
                {
                    report.locatable++;
                    if (f.locatedLine == f.expectedLine && f.expectedFile.EndsWith(f.locatedFile, StringComparison.OrdinalIgnoreCase)) report.locatedCorrectly++;
                }
            }
            if (keepFindings) report.findings = findings;
            UnityEngine.Debug.Log($"[spike-statics] {prefix}: types={report.types} statics={report.staticFields} scan={report.scanMilliseconds:F1}ms locate={report.locateMilliseconds:F1}ms exact={report.exactRiskMatches}/{report.withExpectation} TP={report.actionableTruePositives} FP={report.actionableFalsePositives} FN={report.actionableFalseNegatives} located={report.locatedCorrectly}/{report.locatable} unexpected={report.unexpectedFindings}");
            return report;
        }

        public static void Write(string name, object value)
        {
            Directory.CreateDirectory(OutDir);
            File.WriteAllText(Path.Combine(OutDir, name), JsonUtility.ToJson(value, true));
        }
    }
}
