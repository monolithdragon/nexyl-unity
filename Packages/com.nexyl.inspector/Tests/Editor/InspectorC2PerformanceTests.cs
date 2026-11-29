using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Nexyl.Inspector.Editor.Editors;
using Nexyl.Inspector.Editor.Expressions;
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
    /// L7, blocking (P07-T06, NFR-04, A-11): the inspector budgets with the C2 pipeline on 200 members of
    /// <see cref="WideExpressionTarget"/>: 50 expression conditions, 20 [ShowInInspector] members (refreshed every
    /// poll) and wave 2 fields. Same budgets as P06 (first draw ≤ 50 ms, redraw ≤ 5 ms, idle 0 bytes), plus the
    /// expression evaluation cost on the generated and the compiled-delegate path (0 bytes). Needs -Graphics (K-22).
    /// </summary>
    [Category("Performance")]
    internal sealed class InspectorC2PerformanceTests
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

            _go = new GameObject("perf-c2");
            _go.AddComponent<WideExpressionTarget>();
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
        public IEnumerator FirstDraw_200MembersWithExpressions_MedianWithinBudget()
        {
            var target = _go!.GetComponent<WideExpressionTarget>();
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
            Report("c2FirstDrawColdMs", new List<double> { cold });
            Report("c2FirstDrawMs", samples);
            Assert.That(Median(samples), Is.LessThanOrEqualTo(FirstDrawBudgetMs), "NFR-04: first draw of 200 members <= 50 ms");
        }

        [UnityTest]
        public IEnumerator Redraw_200MembersWithExpressions_MedianWithinBudget()
        {
            var element = Attach();
            yield return null;
            var target = _go!.GetComponent<WideExpressionTarget>();
            var samples = new List<double>();
            for (var i = 0; i < 50; i++)
            {
                target.toggle = i % 2 == 0;
                target.Pure1 = i;
                element.Tree.SerializedObject.Update();
                var watch = Stopwatch.StartNew();
                element.Refresh();
                watch.Stop();
                samples.Add(watch.Elapsed.TotalMilliseconds);
            }

            Report("c2RedrawMs", samples);
            Assert.That(Median(samples), Is.LessThanOrEqualTo(RedrawBudgetMs), "NFR-04: redraw <= 5 ms");
            Assert.That(element.ViewOf("e1")!.style.display.value, Is.EqualTo(DisplayStyle.None), "the last refresh (toggle false) hid it");
            Assert.That(((FloatField)element.ViewOf("Pure1")!.Content!).value, Is.EqualTo(49f), "member refreshed");
        }

        [UnityTest]
        public IEnumerator IdleRefresh_200MembersWithExpressions_AllocatesNothing()
        {
            var element = Attach();
            yield return null;
            _go!.GetComponent<WideExpressionTarget>().toggle = true; // evaluate the right-hand sides too
            element.Tree.SerializedObject.Update();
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
            Report("c2IdleRefreshAllocBytesPer100", new List<double> { allocated });
            Assert.That(allocated, Is.EqualTo(0), "NFR-04: no GC allocation while idle, with expressions and members");
        }

        [Test]
        public void ExpressionEvaluation_GeneratedAndCompiledPaths_AllocateNothing()
        {
            var type = typeof(WideExpressionTarget);
            var target = _go!.GetComponent<WideExpressionTarget>();
            target.toggle = true;
            var generated = new MemberAccessor(type, GeneratedLayout.TryBind(InspectedTypeCache.GeneratedLayoutClasses()[type]));
            var compiled = new MemberAccessor(type, null);
            const string text = "@toggle && hp > 3 && mode == Mode.Slow && title != 'x'";
            var g = ExprBinder.Compile(text, generated, out _)!;
            var c = ExprBinder.Compile(text, compiled, out _)!;
            const int reads = 10000;
            for (var i = 0; i < 100; i++)
            {
                g.TryEvaluate(target, generated, out _);
                c.TryEvaluate(target, compiled, out _);
            }

            var gBefore = GC.GetAllocatedBytesForCurrentThread();
            var watch = Stopwatch.StartNew();
            for (var i = 0; i < reads; i++)
            {
                g.TryEvaluate(target, generated, out _);
            }

            var generatedNs = watch.Elapsed.TotalMilliseconds * 1e6 / reads;
            var gAlloc = GC.GetAllocatedBytesForCurrentThread() - gBefore;
            var cBefore = GC.GetAllocatedBytesForCurrentThread();
            watch.Restart();
            for (var i = 0; i < reads; i++)
            {
                c.TryEvaluate(target, compiled, out _);
            }

            var compiledNs = watch.Elapsed.TotalMilliseconds * 1e6 / reads;
            var cAlloc = GC.GetAllocatedBytesForCurrentThread() - cBefore;

            Assert.That(g.TryEvaluate(target, generated, out var gv) && c.TryEvaluate(target, compiled, out var cv) && gv == cv && gv, Is.True);
            Report("expressionGeneratedNs", new List<double> { generatedNs });
            Report("expressionCompiledNs", new List<double> { compiledNs });
            Report("expressionGeneratedAllocBytesPer10k", new List<double> { gAlloc });
            Report("expressionCompiledAllocBytesPer10k", new List<double> { cAlloc });
            Assert.That(gAlloc, Is.EqualTo(0), "generated expression reads do not allocate");
            Assert.That(cAlloc, Is.EqualTo(0), "compiled-delegate expression reads do not allocate (K-25)");
        }

        private NexylInspectorElement Attach()
        {
            _editor = UnityEditor.Editor.CreateEditor(_go!.GetComponent<WideExpressionTarget>());
            var element = (NexylInspectorElement)NexylInspectorFactory.Create(_editor)!;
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
