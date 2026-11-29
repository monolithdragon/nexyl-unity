using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Nexyl.Inspector.Editor.Editors;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L7, blocking from P06 (ARCHITECTURE.md 9.): the NFR-04 inspector budgets on 200 fields.
    /// <list type="bullet">
    /// <item>first draw (editor + Nexyl UI + attach to a window panel) of a new inspector in a warm editor: median ≤ 50 ms
    /// (A-11; the process-wide first draw is reported separately);</item>
    /// <item>redraw (state refresh after a change): median ≤ 5 ms;</item>
    /// <item>idle refresh: 0 bytes allocated.</item>
    /// </list>
    /// Needs a graphics device: run with <c>tools/run-unity-tests.ps1 -Platform EditMode -Category Performance -Graphics</c>
    /// (K-22). Results are "NEXYL_PERF ..." lines in the NUnit XML.
    /// </summary>
    [Category("Performance")]
    internal sealed class InspectorPerformanceTests
    {
        private const int Samples = 11;
        private const double FirstDrawBudgetMs = 50.0;
        private const double RedrawBudgetMs = 5.0;

        private GameObject? _go;
        private PerfWindow? _window;
        private UnityEditor.Editor? _editor;

        private sealed class PerfWindow : EditorWindow
        {
        }

        [SetUp]
        public void SetUp()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore("The inspector performance tests need a window panel: run with -Graphics (K-22).");
            }

            _go = new GameObject("perf");
            _go.AddComponent<WidePerformanceTarget>();
            _window = EditorWindow.GetWindow<PerfWindow>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_window != null)
            {
                _window.Close();
            }

            if (_editor != null)
            {
                Object.DestroyImmediate(_editor);
            }

            if (_go != null)
            {
                Object.DestroyImmediate(_go);
            }
        }

        [UnityTest]
        public IEnumerator FirstDraw_200Fields_MedianWithinBudget()
        {
            var target = _go!.GetComponent<WidePerformanceTarget>();
            var samples = new List<double>();
            var root = _window!.rootVisualElement;
            for (var i = 0; i < Samples; i++)
            {
                var watch = Stopwatch.StartNew();
                var editor = UnityEditor.Editor.CreateEditor(target);
                var ui = NexylInspectorFactory.Create(editor);
                Assert.That(ui, Is.InstanceOf<NexylInspectorElement>());
                root.Add(ui);
                watch.Stop();
                samples.Add(watch.Elapsed.TotalMilliseconds);
                yield return null;
                Assert.That(((NexylInspectorElement)ui!).Views.Count, Is.GreaterThanOrEqualTo(200));
                root.Clear();
                Object.DestroyImmediate(editor);
            }

            var cold = samples[0];
            samples.RemoveAt(0);
            Report("inspectorFirstDrawColdMs", new List<double> { cold });
            Report("inspectorFirstDrawMs", samples);
            Assert.That(Median(samples), Is.LessThanOrEqualTo(FirstDrawBudgetMs), "NFR-04: first draw of 200 fields <= 50 ms");
        }

        [UnityTest]
        public IEnumerator Redraw_200Fields_MedianWithinBudget()
        {
            var element = Attach();
            yield return null;
            var target = _go!.GetComponent<WidePerformanceTarget>();
            var samples = new List<double>();
            for (var i = 0; i < 50; i++)
            {
                target.toggle = i % 2 == 0;
                element.Tree.SerializedObject.Update();
                var watch = Stopwatch.StartNew();
                element.Refresh();
                watch.Stop();
                samples.Add(watch.Elapsed.TotalMilliseconds);
            }

            Report("inspectorRedrawMs", samples);
            Assert.That(Median(samples), Is.LessThanOrEqualTo(RedrawBudgetMs), "NFR-04: redraw <= 5 ms");
            Assert.That(element.ViewOf("conditional1")!.style.display.value, Is.EqualTo(DisplayStyle.None), "the last refresh (toggle false) hid it");
        }

        [UnityTest]
        public IEnumerator IdleRefresh_200Fields_AllocatesNothing()
        {
            var element = Attach();
            yield return null;
            for (var i = 0; i < 10; i++)
            {
                element.Refresh();
            }

            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 100; i++)
            {
                element.Refresh();
            }

            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Report("inspectorIdleRefreshAllocBytesPer100", new List<double> { allocated });
            Assert.That(allocated, Is.EqualTo(0), "NFR-04: no GC allocation while idle");
        }

        [Test]
        public void GeneratedVersusReflection_LayoutAndConditionCost_IsReported()
        {
            var type = typeof(WidePerformanceTarget);
            var layoutClass = InspectedTypeCache.GeneratedLayoutClasses()[type];
            var generatedLayout = new List<double>();
            var reflectedLayout = new List<double>();
            for (var i = 0; i < 50; i++)
            {
                var watch = Stopwatch.StartNew();
                var generated = GeneratedLayout.TryBind(layoutClass)!;
                TypeLayout.FromRows(type.FullName!, LayoutSource.Generated, generated.Rows);
                generatedLayout.Add(watch.Elapsed.TotalMilliseconds);
                watch.Restart();
                TypeLayout.FromRows(type.FullName!, LayoutSource.Reflection, ReflectionLayoutReader.ReadRows(type));
                reflectedLayout.Add(watch.Elapsed.TotalMilliseconds);
            }

            var target = _go!.GetComponent<WidePerformanceTarget>();
            var generatedAccess = new MemberAccessor(type, GeneratedLayout.TryBind(layoutClass));
            var reflectedAccess = new MemberAccessor(type, null);
            const int reads = 10000;
            generatedAccess.TryGetBool(target, "toggle", out _);
            reflectedAccess.TryGetBool(target, "toggle", out _);
            var gBefore = GC.GetAllocatedBytesForCurrentThread();
            var w = Stopwatch.StartNew();
            for (var i = 0; i < reads; i++)
            {
                generatedAccess.TryGetBool(target, "toggle", out _);
            }

            var generatedNs = w.Elapsed.TotalMilliseconds * 1e6 / reads;
            var gAlloc = GC.GetAllocatedBytesForCurrentThread() - gBefore;
            var rBefore = GC.GetAllocatedBytesForCurrentThread();
            w.Restart();
            for (var i = 0; i < reads; i++)
            {
                reflectedAccess.TryGetBool(target, "toggle", out _);
            }

            var reflectedNs = w.Elapsed.TotalMilliseconds * 1e6 / reads;
            var rAlloc = GC.GetAllocatedBytesForCurrentThread() - rBefore;

            Report("layoutGeneratedMs", generatedLayout);
            Report("layoutReflectionMs", reflectedLayout);
            Report("conditionReadGeneratedNs", new List<double> { generatedNs });
            Report("conditionReadReflectionNs", new List<double> { reflectedNs });
            Report("conditionReadGeneratedAllocBytesPer10k", new List<double> { gAlloc });
            Report("conditionReadReflectionAllocBytesPer10k", new List<double> { rAlloc });
            Assert.That(gAlloc, Is.EqualTo(0), "generated condition reads do not allocate");
            Assert.That(rAlloc, Is.EqualTo(0), "reflection fallback reads do not allocate either (compiled accessors; boxing on CoreCLR, K-25)");
        }

        private NexylInspectorElement Attach()
        {
            _editor = UnityEditor.Editor.CreateEditor(_go!.GetComponent<WidePerformanceTarget>());
            var element = (NexylInspectorElement)NexylInspectorFactory.Create(_editor)!; // Enabled by default; asserted in FirstDraw.
            _window!.rootVisualElement.Add(element);
            return element;
        }

        private static void Report(string name, List<double> samples)
        {
            var sorted = new List<double>(samples);
            sorted.Sort();
            TestContext.Out.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "NEXYL_PERF {0} n={1} median={2:F3} min={3:F3} max={4:F3} unity={5}",
                name, sorted.Count, Median(sorted), sorted[0], sorted[sorted.Count - 1], Application.unityVersion));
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
