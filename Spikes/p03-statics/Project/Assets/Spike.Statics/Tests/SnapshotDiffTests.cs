// P03-T03 spike (throwaway): play mode snapshot diff. Baseline in edit mode -> play mode 1 (gameplay mutates statics)
// -> exit -> play mode 2 entry: every static whose fingerprint differs from the baseline leaked across sessions.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Spike.Statics.Corpus;
using Spike.Statics.Corpus.Editor;
using Spike.Statics.Editor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Spike.Statics.Tests
{
    [Serializable]
    public sealed class LeakRow
    {
        public string member = "";
        public string risk = "";
        public string expectedRisk = "";
        public bool expectedLeak;
        public bool leaked;
        public string before = "";
        public string after = "";
    }

    [Serializable]
    public sealed class LeakReport
    {
        public string unityVersion = "";
        public int compared;
        public int skippedOpenGeneric;
        public int expectedLeaks;
        public int detectedExpectedLeaks;
        public int unexpectedLeaks;
        public int handledButLeaked;
        public double captureMilliseconds;
        public List<LeakRow> rows = new List<LeakRow>();
    }

    public sealed class SnapshotDiffTests
    {
        [UnityTest]
        public IEnumerator SnapshotDiff_FindsStateThatSurvivesPlayModeWithoutDomainReload()
        {
            var assemblies = StaticsScanner.UserAssemblies("Spike.Statics.Corpus");
            var findings = StaticsScanner.Scan(assemblies, out _);
            var report = new LeakReport { unityVersion = Application.unityVersion };
            var compared = new List<Finding>();
            foreach (var f in findings)
            {
                if (!f.reported || f.field == null) continue;
                if (f.openGeneric) { report.skippedOpenGeneric++; continue; }
                compared.Add(f);
            }

            var watch = System.Diagnostics.Stopwatch.StartNew();
            var baseline = Capture(compared);
            report.captureMilliseconds = watch.Elapsed.TotalMilliseconds;

            yield return new EnterPlayMode();
            CorpusMutator.Mutate();
            EditorCache.s_editorCounter++;
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            var after = Capture(compared);
            yield return new ExitPlayMode();

            for (int i = 0; i < compared.Count; i++)
            {
                var f = compared[i];
                var row = new LeakRow
                {
                    member = f.type + "." + f.member, risk = f.risk, expectedRisk = f.expectedRisk, expectedLeak = f.expectedLeak,
                    before = baseline[i], after = after[i], leaked = baseline[i] != after[i],
                };
                report.rows.Add(row);
                if (row.expectedLeak) { report.expectedLeaks++; if (row.leaked) report.detectedExpectedLeaks++; }
                else if (row.leaked) report.unexpectedLeaks++;
                if (row.leaked && f.risk == "Handled") report.handledButLeaked++;
            }
            report.compared = compared.Count;
            SpikeRunner.Write("leaks.json", report);
            Debug.Log($"[spike-statics] snapshot: compared={report.compared} expectedLeaks={report.expectedLeaks} detected={report.detectedExpectedLeaks} unexpected={report.unexpectedLeaks} handledButLeaked={report.handledButLeaked} capture={report.captureMilliseconds:F2}ms");

            // The two reset mechanisms (manual SubsystemRegistration reset, Unity 6.5+ [AutoStaticsCleanup]) must work.
            Assert.That(report.handledButLeaked, Is.EqualTo(0), "a static classified as Handled survived play mode");
        }

        private static string[] Capture(List<Finding> fields)
        {
            var result = new string[fields.Count];
            for (int i = 0; i < fields.Count; i++) result[i] = Fingerprint(fields[i].field!.GetValue(null));
            return result;
        }

        private static string Fingerprint(object? value)
        {
            switch (value)
            {
                case null: return "null";
                case UnityEngine.Object o: return o == null ? "destroyed-object" : "object:" + o.GetEntityId();
                case string s: return "s:" + s;
                case Delegate d: return "delegate:" + d.GetInvocationList().Length;
                case Array a:
                    var parts = new System.Text.StringBuilder("array:" + RuntimeHelpers.GetHashCode(a) + ":");
                    foreach (var e in a) parts.Append(e).Append(',');
                    return parts.ToString();
                case ICollection c: return "count:" + c.Count;
                default:
                    var t = value.GetType();
                    return t.IsPrimitive || t.IsEnum || value is decimal ? "v:" + value : "ref:" + RuntimeHelpers.GetHashCode(value);
            }
        }
    }
}
