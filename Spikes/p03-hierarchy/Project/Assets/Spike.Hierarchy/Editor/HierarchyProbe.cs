// P03-T04 spike (throwaway): reflection report over the public Hierarchy APIs (read only).
using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Spike.Hierarchy
{
    public static class HierarchyProbe
    {
        // -executeMethod Spike.Hierarchy.HierarchyProbe.Run
        public static void Run()
        {
            var sb = new StringBuilder("{\n  \"unity\": \"" + Application.unityVersion + "\",\n  \"callbacks\": [");
            foreach (var name in new[] { "hierarchyWindowItemOnGUI", "hierarchyWindowItemByEntityIdOnGUI" })
            {
                var f = typeof(EditorApplication).GetField(name, BindingFlags.Public | BindingFlags.Static);
                var obsolete = f?.GetCustomAttribute<ObsoleteAttribute>();
                sb.Append("\n    {\"name\": \"" + name + "\", \"exists\": " + Lower(f != null) + ", \"delegate\": \"" + f?.FieldType.Name
                    + "\", \"obsolete\": " + Lower(obsolete != null) + ", \"obsoleteIsError\": " + Lower(obsolete?.IsError == true)
                    + ", \"message\": \"" + Escape(obsolete?.Message) + "\"},");
            }
            sb.Length--;
            sb.Append("\n  ],\n  \"hierarchyWindowEvents\": [");
            var window = typeof(Unity.Hierarchy.Editor.HierarchyWindow);
            foreach (var e in window.GetEvents(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance))
            {
                bool isStatic = e.AddMethod != null && e.AddMethod.IsStatic;
                sb.Append("\n    {\"name\": \"" + e.Name + "\", \"static\": " + Lower(isStatic) + ", \"obsolete\": " + Lower(e.GetCustomAttribute<ObsoleteAttribute>() != null) + "},");
            }
            sb.Length--;
            sb.Append("\n  ],\n  \"hierarchyWindowIsEditorWindow\": " + Lower(typeof(EditorWindow).IsAssignableFrom(window)));
            sb.Append(",\n  \"hierarchyWindowObsolete\": " + Lower(window.GetCustomAttribute<ObsoleteAttribute>() != null));
            var open = Resources.FindObjectsOfTypeAll(window);
            sb.Append(",\n  \"openHierarchyWindowInstances\": " + open.Length + "\n}\n");
            string dir = Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT") ?? ".";
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "hierarchy.json"), sb.ToString());
        }

        private static string Lower(bool b) => b ? "true" : "false";
        private static string Escape(string? s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
