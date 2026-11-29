using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Spike.Game;
using Spike.Inspector;
using Spike.Inspector.Editor;
using Spike.Plain;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace Spike.Probe
{
    /// <summary>P06-T01 (U-04) probe. Batchmode entry: -executeMethod Spike.Probe.InspectorProbe.Run. Throwaway.</summary>
    public static class InspectorProbe
    {
        private sealed class ProbeWindow : EditorWindow
        {
        }

        private sealed class Json
        {
            private readonly StringBuilder _sb = new StringBuilder();
            private bool _first = true;

            public Json() { _sb.Append('{'); }

            public void Add(string key, string value) { Key(key); _sb.Append(Quote(value)); }
            public void Add(string key, bool value) { Key(key); _sb.Append(value ? "true" : "false"); }
            public void Add(string key, double value) { Key(key); _sb.Append(value.ToString("0.###", CultureInfo.InvariantCulture)); }
            public void AddRaw(string key, string raw) { Key(key); _sb.Append(raw); }

            public override string ToString() { return _sb.ToString() + "}"; }

            private void Key(string key)
            {
                if (!_first) _sb.Append(',');
                _first = false;
                _sb.Append(Quote(key)).Append(':');
            }

            public static string Quote(string s)
            {
                if (s == null) return "null";
                return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
            }

            public static string Array(List<string> items) { return "[" + string.Join(",", items) + "]"; }
        }

        public static void Run()
        {
            var outDir = Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT");
            if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath("Temp/p06-inspector");
            Directory.CreateDirectory(outDir);

            var json = new Json();
            json.Add("unityVersion", Application.unityVersion);
            json.Add("foreignEditor", Environment.GetEnvironmentVariable("SPIKE_FOREIGN") ?? "none");
            Safe(json, "editors", ProbeEditors);
            Safe(json, "conditionalAttribute", ProbeConditionalAttribute);
            Safe(json, "drawerResolution", ProbeDrawers);
            Safe(json, "generatorScope", ProbeGeneratorScope);
            Safe(json, "generatedLayouts", ProbeGeneratedLayouts);
            Safe(json, "customEditorPublicApi", ProbeCustomEditorApi);
            Safe(json, "uiToolkit", ProbeUiToolkit);
            Safe(json, "firstDraw", ProbeFirstDraw);
            if (Environment.GetEnvironmentVariable("SPIKE_PLAYER") == "1")
            {
                Safe(json, "playerScripts", () => ProbePlayerScripts(Path.Combine(outDir, "player-scripts")));
            }

            File.WriteAllText(Path.Combine(outDir, "probe.json"), json.ToString(), new UTF8Encoding(false));
            Debug.Log("P06 inspector probe written to " + outDir);
        }

        private static void Safe(Json json, string key, Func<string> probe)
        {
            try
            {
                json.AddRaw(key, probe());
            }
            catch (Exception e)
            {
                var j = new Json();
                j.Add("exception", e.GetType().Name + ": " + e.Message);
                json.AddRaw(key, j.ToString());
            }
        }

        // Probe 1, 2, 3: which editor type does Unity pick (same lookup as the Inspector window)?
        private static string ProbeEditors()
        {
            var go = new GameObject("probe");
            try
            {
                var items = new List<string>();
                items.Add(EditorCase("Transform (built-in)", go.transform));
                items.Add(EditorCase("Camera (built-in)", go.AddComponent<Camera>()));
                items.Add(EditorCase("PlainBehaviour (no attrs)", go.AddComponent<PlainBehaviour>()));
                items.Add(EditorCase("AttributedBehaviour (attrs, partial)", go.AddComponent<AttributedBehaviour>()));
                items.Add(EditorCase("NonPartialAttributed (attrs)", go.AddComponent<NonPartialAttributed>()));
                items.Add(EditorCase("UserEditedBehaviour (attrs + user editor)", go.AddComponent<UserEditedBehaviour>()));
                items.Add(EditorCase("UnrelatedBehaviour (no Nexyl ref)", go.AddComponent<UnrelatedBehaviour>()));
                items.Add(EditorCase("WideBehaviour (200 fields)", go.AddComponent<WideBehaviour>()));
                var plainAsset = ScriptableObject.CreateInstance<PlainAsset>();
                var attributedAsset = ScriptableObject.CreateInstance<AttributedAsset>();
                items.Add(EditorCase("PlainAsset (SO, no attrs)", plainAsset));
                items.Add(EditorCase("AttributedAsset (SO, attrs)", attributedAsset));
                Object.DestroyImmediate(plainAsset);
                Object.DestroyImmediate(attributedAsset);
                return Json.Array(items);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private static string EditorCase(string label, Object target)
        {
            var j = new Json();
            j.Add("case", label);
            var editor = UnityEditor.Editor.CreateEditor(target);
            try
            {
                j.Add("editor", editor == null ? null : editor.GetType().FullName);
                VisualElement root = null;
                try
                {
                    root = editor == null ? null : editor.CreateInspectorGUI();
                }
                catch (Exception e)
                {
                    j.Add("createInspectorGuiException", e.GetType().Name + ": " + e.Message);
                }

                j.Add("uiRoot", root == null ? "(null: IMGUI)" : root.name);
            }
            finally
            {
                if (editor != null) Object.DestroyImmediate(editor);
            }

            return j.ToString();
        }

        // Probe 6 (editor half): is the [Conditional("UNITY_EDITOR")] attribute present in the editor build?
        private static string ProbeConditionalAttribute()
        {
            var field = typeof(AttributedBehaviour).GetField("extra", BindingFlags.Instance | BindingFlags.NonPublic);
            var j = new Json();
            j.Add("fieldFound", field != null);
            j.Add("attributePresentInEditor", field != null && field.IsDefined(typeof(SpikeShowIfAttribute), true));
            return j.ToString();
        }

        // Probe 5: does Unity resolve the attribute PropertyDrawer (marker height 123)?
        private static string ProbeDrawers()
        {
            var go = new GameObject("probe-drawer");
            try
            {
                var items = new List<string>();
                items.Add(DrawerCase(go.AddComponent<UserEditedBehaviour>(), "y"));
                items.Add(DrawerCase(go.AddComponent<NonPartialAttributed>(), "amount"));
                items.Add(DrawerCase(go.AddComponent<NonPartialAttributed>(), "flag"));
                return Json.Array(items);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private static string DrawerCase(Object target, string path)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(path);
            var j = new Json();
            j.Add("target", target.GetType().Name + "." + path);
            var height = p == null ? -1f : EditorGUI.GetPropertyHeight(p, true);
            j.Add("imguiHeight", height);
            j.Add("nexylDrawerResolved", Mathf.Approximately(height, SpikeShowIfDrawer.MarkerHeight));
            so.Dispose();
            return j.ToString();
        }

        // Probe 4: in which assemblies did the generator run (marker type), and did its self-check gate the output?
        private static string ProbeGeneratorScope()
        {
            var items = new List<string>();
            foreach (var asm in new[]
                     {
                         typeof(SpikeShowIfAttribute).Assembly, typeof(SpikeInspectorUi).Assembly, typeof(PlainBehaviour).Assembly,
                         typeof(UnrelatedBehaviour).Assembly, typeof(InspectorProbe).Assembly
                     })
            {
                var j = new Json();
                j.Add("assembly", asm.GetName().Name);
                j.Add("analyzerRan", asm.GetType("SpikeGenerated.GeneratorRanMarker", false) != null);
                j.Add("layoutsEmitted", asm.GetType("SpikeGenerated.LayoutsEmittedMarker", false) != null);
                items.Add(j.ToString());
            }

            return Json.Array(items);
        }

        // Probe 3/4: generated layouts and accessors (no reflection on the hot path when the type is partial).
        private static string ProbeGeneratedLayouts()
        {
            var items = new List<string>();
            foreach (var type in TypeCache.GetTypesWithAttribute<SpikeGeneratedLayoutAttribute>())
            {
                var attr = (SpikeGeneratedLayoutAttribute)type.GetCustomAttributes(typeof(SpikeGeneratedLayoutAttribute), false)[0];
                var j = new Json();
                j.Add("layoutType", type.FullName);
                j.Add("target", attr.Target.FullName);
                j.Add("hasAccessors", attr.HasAccessors);
                var members = type.GetField("Members", BindingFlags.Public | BindingFlags.Static);
                j.Add("members", members == null ? null : string.Join(",", (string[])members.GetValue(null)));
                if (attr.HasAccessors && typeof(Component).IsAssignableFrom(attr.Target))
                {
                    var go = new GameObject("probe-accessor");
                    try
                    {
                        var c = go.AddComponent(attr.Target);
                        var so = new SerializedObject(c);
                        var cond = so.FindProperty("showExtra");
                        if (cond != null)
                        {
                            cond.boolValue = true;
                            so.ApplyModifiedPropertiesWithoutUndo();
                        }

                        var accessor = type.GetField("ShowExtra", BindingFlags.Public | BindingFlags.Static);
                        if (accessor != null)
                        {
                            var del = (Func<object, bool>)accessor.GetValue(null);
                            j.Add("accessorValueAfterSettingTrue", del(c));
                        }
                    }
                    finally
                    {
                        Object.DestroyImmediate(go);
                    }
                }

                items.Add(j.ToString());
            }

            return Json.Array(items);
        }

        // Probe 3 detail: can the generated editor know a user editor exists, through public CustomEditor API only?
        private static string ProbeCustomEditorApi()
        {
            var members = new List<string>();
            foreach (var m in typeof(CustomEditor).GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                members.Add(Json.Quote(m.MemberType + " " + m.Name));
            }

            return Json.Array(members);
        }

        // Probe 7: UI Toolkit in batchmode (-nographics).
        private static string ProbeUiToolkit()
        {
            var j = new Json();
            j.Add("batchmode", Application.isBatchMode);
            j.Add("graphicsDevice", SystemInfo.graphicsDeviceType.ToString());
            var go = new GameObject("probe-ui");
            ProbeWindow window = null;
            try
            {
                var c = go.AddComponent<AttributedBehaviour>();
                var editor = UnityEditor.Editor.CreateEditor(c);
                var root = editor.CreateInspectorGUI();
                j.Add("rootName", root == null ? null : root.name);
                j.Add("rootChildren", root == null ? -1 : root.childCount);
                if (root != null)
                {
                    root.Bind(editor.serializedObject);
                    var fields = root.Query<PropertyField>().ToList();
                    j.Add("propertyFields", fields.Count);
                    j.Add("firstFieldChildrenAfterBindNoPanel", fields.Count > 0 ? fields[fields.Count - 1].childCount : -1);
                    try
                    {
                        window = ScriptableObject.CreateInstance<ProbeWindow>();
                        window.rootVisualElement.Add(root);
                        j.Add("windowPanelAttached", root.panel != null);
                        root.Bind(editor.serializedObject);
                        j.Add("lastFieldChildrenAfterBindWithPanel", fields.Count > 0 ? fields[fields.Count - 1].childCount : -1);
                        var drawerElement = root.Q(SpikeShowIfDrawer.ElementName);
                        j.Add("attributeDrawerInsideNexylUi", drawerElement != null);
                    }
                    catch (Exception e)
                    {
                        j.Add("windowException", e.GetType().Name + ": " + e.Message);
                    }
                }

                Object.DestroyImmediate(editor);
            }
            finally
            {
                if (window != null) Object.DestroyImmediate(window);
                Object.DestroyImmediate(go);
            }

            return j.ToString();
        }

        // Early NFR-04 signal (A-11): CreateEditor + CreateInspectorGUI + Bind for 200 fields.
        private static string ProbeFirstDraw()
        {
            var go = new GameObject("probe-wide");
            var window = ScriptableObject.CreateInstance<ProbeWindow>();
            try
            {
                var c = go.AddComponent<WideBehaviour>();
                var samples = new List<double>();
                for (var i = 0; i < 11; i++)
                {
                    var sw = Stopwatch.StartNew();
                    var editor = UnityEditor.Editor.CreateEditor(c);
                    var root = editor.CreateInspectorGUI();
                    window.rootVisualElement.Add(root);
                    root.Bind(editor.serializedObject);
                    sw.Stop();
                    samples.Add(sw.Elapsed.TotalMilliseconds);
                    window.rootVisualElement.Clear();
                    Object.DestroyImmediate(editor);
                }

                var first = samples[0];
                samples.RemoveAt(0);
                samples.Sort();
                var j = new Json();
                j.Add("fields", 200);
                j.Add("coldMs", first);
                j.Add("warmMedianMs", samples[samples.Count / 2]);
                j.Add("warmMaxMs", samples[samples.Count - 1]);
                return j.ToString();
            }
            finally
            {
                Object.DestroyImmediate(window);
                Object.DestroyImmediate(go);
            }
        }

        // Probe 3/6 (player half): compile the player scripts; PlayerCheck inspects the DLLs afterwards.
        private static string ProbePlayerScripts(string outDir)
        {
            if (Directory.Exists(outDir)) Directory.Delete(outDir, true);
            Directory.CreateDirectory(outDir);
            var settings = new ScriptCompilationSettings
            {
                target = BuildTarget.StandaloneWindows64,
                group = BuildTargetGroup.Standalone,
                options = ScriptCompilationOptions.None
            };
            var result = PlayerBuildInterface.CompilePlayerScripts(settings, outDir);
            var j = new Json();
            j.Add("outDir", outDir.Replace('\\', '/'));
            var names = new List<string>();
            if (result.assemblies != null)
            {
                foreach (var a in result.assemblies) names.Add(Json.Quote(a));
            }

            j.AddRaw("assemblies", Json.Array(names));
            return j.ToString();
        }
    }
}
