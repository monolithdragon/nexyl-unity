using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Spike.Game;
using Spike.Inspector.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace Spike.Probe
{
    /// <summary>
    /// Probe 7 with a ticking editor loop: -executeMethod Spike.Probe.UiProbe.Run (without -quit). Opens a window,
    /// binds the Nexyl UI, waits editor frames, measures, writes ui.json and exits. Run with and without -nographics.
    /// </summary>
    public static class UiProbe
    {
        private sealed class UiProbeWindow : EditorWindow
        {
        }

        private const int MaxTicks = 600;
        private static int _ticks;
        private static UiProbeWindow _window;
        private static GameObject _go;
        private static VisualElement _root;
        private static UnityEditor.Editor _editor;
        private static Stopwatch _sinceBind;
        private static double _buildMs;
        private static double _settleMs = -1;
        private static readonly StringBuilder Log = new StringBuilder();

        public static void Run()
        {
            try
            {
                _go = new GameObject("ui-probe");
                var c = _go.AddComponent<WideBehaviour>();
                _window = EditorWindow.GetWindow<UiProbeWindow>();
                _window.Show();
                var sw = Stopwatch.StartNew();
                _editor = UnityEditor.Editor.CreateEditor(c);
                _root = _editor.CreateInspectorGUI();
                _window.rootVisualElement.Add(_root);
                _root.Bind(_editor.serializedObject);
                _buildMs = sw.Elapsed.TotalMilliseconds;
                _sinceBind = Stopwatch.StartNew();
                Log.Append("\"panelAttached\":").Append(_root.panel != null ? "true" : "false").Append(',');
                Log.Append(MeasureDirectControls(c)).Append(',');
                Log.Append(MeasureRebuildPropertyFields(c)).Append(',');
                EditorApplication.update += Tick;
            }
            catch (Exception e)
            {
                Finish("\"exception\":" + Quote(e.GetType().Name + ": " + e.Message));
            }
        }

        private static void Tick()
        {
            _ticks++;
            var fields = _root.Query<PropertyField>().ToList();
            var built = 0;
            foreach (var f in fields)
            {
                if (f.childCount > 0) built++;
            }

            if (_settleMs < 0 && fields.Count > 0 && built == fields.Count)
            {
                _settleMs = _sinceBind.Elapsed.TotalMilliseconds;
            }

            if (_settleMs >= 0 || _ticks >= MaxTicks)
            {
                EditorApplication.update -= Tick;
                var drawer = _root.Q(SpikeShowIfDrawer.ElementName) != null;
                var idle = MeasureIdleAllocations();
                Finish(Log
                    + "\"ticks\":" + _ticks.ToString(CultureInfo.InvariantCulture)
                    + ",\"propertyFields\":" + fields.Count.ToString(CultureInfo.InvariantCulture)
                    + ",\"builtFields\":" + built.ToString(CultureInfo.InvariantCulture)
                    + ",\"attributeDrawerInsideNexylUi\":" + (drawer ? "true" : "false")
                    + ",\"buildAndBindMs\":" + _buildMs.ToString("0.###", CultureInfo.InvariantCulture)
                    + ",\"bindSettledAfterMs\":" + _settleMs.ToString("0.###", CultureInfo.InvariantCulture)
                    + ",\"idleAllocBytesOver100Queries\":" + idle.ToString(CultureInfo.InvariantCulture));
            }
        }

        // Nexyl-style drawers: concrete controls bound synchronously with BindProperty (no deferred PropertyField work).
        private static string MeasureDirectControls(Component c)
        {
            var samples = new List<double>();
            var host = new VisualElement();
            _window.rootVisualElement.Add(host);
            for (var i = 0; i < 11; i++)
            {
                var sw = Stopwatch.StartNew();
                var so = new SerializedObject(c);
                var root = new VisualElement();
                var p = so.GetIterator();
                var enter = true;
                var count = 0;
                while (p.NextVisible(enter))
                {
                    enter = false;
                    if (p.propertyPath == "m_Script") continue;
                    VisualElement control;
                    switch (p.propertyType)
                    {
                        case SerializedPropertyType.Integer: { var f = new IntegerField(p.displayName); f.BindProperty(p); control = f; break; }
                        case SerializedPropertyType.Float: { var f = new FloatField(p.displayName); f.BindProperty(p); control = f; break; }
                        case SerializedPropertyType.String: { var f = new TextField(p.displayName); f.BindProperty(p); control = f; break; }
                        case SerializedPropertyType.Boolean: { var f = new Toggle(p.displayName); f.BindProperty(p); control = f; break; }
                        default: { var f = new PropertyField(p.Copy()); f.BindProperty(p); control = f; break; }
                    }

                    root.Add(control);
                    count++;
                }

                host.Add(root);
                sw.Stop();
                samples.Add(sw.Elapsed.TotalMilliseconds);
                host.Clear();
                so.Dispose();
                if (i == 0) Log.Append("\"directControlCount\":").Append(count.ToString(CultureInfo.InvariantCulture)).Append(',');
            }

            host.RemoveFromHierarchy();
            return Stats("directControls", samples);
        }

        // Synchronous part of the PropertyField path, warm (CreateEditor + CreateInspectorGUI + Add + Bind).
        private static string MeasureRebuildPropertyFields(Component c)
        {
            var samples = new List<double>();
            var host = new VisualElement();
            _window.rootVisualElement.Add(host);
            for (var i = 0; i < 11; i++)
            {
                var sw = Stopwatch.StartNew();
                var editor = UnityEditor.Editor.CreateEditor(c);
                var root = editor.CreateInspectorGUI();
                host.Add(root);
                root.Bind(editor.serializedObject);
                sw.Stop();
                samples.Add(sw.Elapsed.TotalMilliseconds);
                host.Clear();
                Object.DestroyImmediate(editor);
            }

            host.RemoveFromHierarchy();
            return Stats("propertyFieldSyncPart", samples);
        }

        private static string Stats(string name, List<double> samples)
        {
            var cold = samples[0];
            samples.RemoveAt(0);
            samples.Sort();
            return "\"" + name + "\":{\"coldMs\":" + cold.ToString("0.###", CultureInfo.InvariantCulture)
                   + ",\"warmMedianMs\":" + samples[samples.Count / 2].ToString("0.###", CultureInfo.InvariantCulture)
                   + ",\"warmMaxMs\":" + samples[samples.Count - 1].ToString("0.###", CultureInfo.InvariantCulture) + "}";
        }

        private static long MeasureIdleAllocations()
        {
            // Baseline for "idle 0 GC": a refresh that only reads serialized values.
            var so = _editor.serializedObject;
            var p = so.FindProperty("toggle");
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 100; i++)
            {
                so.UpdateIfRequiredOrScript();
                _ = p.boolValue;
            }

            return GC.GetAllocatedBytesForCurrentThread() - before;
        }

        private static void Finish(string body)
        {
            var outDir = Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT");
            if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath("Temp/p06-inspector");
            Directory.CreateDirectory(outDir);
            var json = "{\"unityVersion\":" + Quote(Application.unityVersion) + ",\"graphicsDevice\":" + Quote(SystemInfo.graphicsDeviceType.ToString()) + "," + body + "}";
            File.WriteAllText(Path.Combine(outDir, "ui.json"), json, new UTF8Encoding(false));
            Debug.Log("P06 UI probe written to " + outDir);
            if (_editor != null) Object.DestroyImmediate(_editor);
            if (_go != null) Object.DestroyImmediate(_go);
            if (_window != null) _window.Close();
            EditorApplication.Exit(0);
        }

        private static string Quote(string s)
        {
            return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
