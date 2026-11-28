using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Nexyl.Core.Editor.Logging;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TestTools;

namespace Nexyl.Core.Editor.Tests
{
    /// <summary>
    /// P02-T12 performance baseline (A-11, NFR-04). Excluded from the default run; run it with
    /// tools/run-unity-tests.ps1 -Platform EditMode -Category Performance.
    /// Results are written as "NEXYL_PERF ..." lines to the test output (NUnit XML).
    /// </summary>
    [Category("Performance")]
    internal sealed class PerformanceBaselineTests
    {
        private const int PlayModeIterations = 5;
        private const string ReloadStartKey = "Nexyl.Core.Editor.Tests.ReloadStartTicks";

        [UnityTest]
        public IEnumerator PlayModeEnterExit_WithoutDomainReload_Baseline()
        {
            var enter = new List<double>();
            var exit = new List<double>();
            var reset = new List<double>();
            for (var i = 0; i < PlayModeIterations; i++)
            {
                var watch = Stopwatch.StartNew();
                yield return new EnterPlayMode();
                enter.Add(watch.Elapsed.TotalMilliseconds);
                reset.Add(NexylLifecycle.LastResetMilliseconds);

                watch.Restart();
                yield return new ExitPlayMode();
                exit.Add(watch.Elapsed.TotalMilliseconds);
            }

            Report("playModeEnterMs", enter);
            Report("playModeExitMs", exit);
            Report("nexylLifecycleResetMs", reset);
            Assert.That(reset, Has.All.LessThan(100.0), "NFR-04: Nexyl initialization per reload <= 100 ms.");
        }

        [Test]
        public void NexylBootstrap_Install_Baseline()
        {
            const int calls = 100;
            UnityLoggingBootstrap.Install();
            EditorLoggingBootstrap.Install();

            var samples = new List<double>();
            for (var i = 0; i < calls; i++)
            {
                var watch = Stopwatch.StartNew();
                UnityLoggingBootstrap.Install();
                EditorLoggingBootstrap.Install();
                samples.Add(watch.Elapsed.TotalMilliseconds);
            }

            Report("nexylBootstrapInstallMs", samples);
            NexylLog.Flush();
            Assert.That(Median(samples), Is.LessThan(100.0), "NFR-04: Nexyl initialization per reload <= 100 ms.");
        }

        [UnityTest]
        public IEnumerator DomainReload_SingleSample_Baseline()
        {
            SessionState.SetString(ReloadStartKey, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
            EditorUtility.RequestScriptReload();
            yield return new WaitForDomainReload();

            var start = long.Parse(SessionState.GetString(ReloadStartKey, "0"), CultureInfo.InvariantCulture);
            SessionState.EraseString(ReloadStartKey);
            var elapsed = TimeSpan.FromTicks(DateTime.UtcNow.Ticks - start).TotalMilliseconds;
            Report("domainReloadMs", new List<double> { elapsed });
            Assert.That(elapsed, Is.GreaterThan(0));
        }

        private static void Report(string name, List<double> samples)
        {
            var sorted = new List<double>(samples);
            sorted.Sort();
            TestContext.Out.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "NEXYL_PERF {0} n={1} median={2:F2} min={3:F2} max={4:F2}",
                name, sorted.Count, Median(sorted), sorted[0], sorted[sorted.Count - 1]));
        }

        private static double Median(List<double> samples)
        {
            var sorted = new List<double>(samples);
            sorted.Sort();
            var mid = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
        }
    }
}
