// P03-T03 spike (throwaway): U-06 approach A - text heuristic over the CompilationPipeline source files.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Spike.Statics.Editor
{
    public static class SourceLocator
    {
        public static void Locate(List<UnityEditor.Compilation.Assembly> assemblies, List<Finding> findings)
        {
            var linesByFile = new Dictionary<string, string[]>(StringComparer.Ordinal);
            var filesByAssembly = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var a in assemblies)
            {
                filesByAssembly[a.name] = a.sourceFiles;
                foreach (var f in a.sourceFiles) linesByFile[f] = File.ReadAllLines(f);
            }

            foreach (var finding in findings)
            {
                if (!filesByAssembly.TryGetValue(finding.assembly, out var files)) continue;
                string typeName = SimpleTypeName(finding.type);
                var typeDecl = new Regex(@"\b(class|struct|record|interface)\s+" + Regex.Escape(typeName) + @"\b");
                string m = Regex.Escape(finding.member);
                Regex memberDecl = finding.kind switch
                {
                    "AutoProperty" => new Regex(@"\bstatic\b[^=;(]*\b" + m + @"\s*\{"),
                    "Event" => new Regex(@"\bstatic\b.*\bevent\b[^=;(]*\b" + m + @"\b"),
                    _ => new Regex(@"\b(static|const)\b[^=;(]*\b" + m + @"\s*(=|;)"),
                };
                foreach (var file in files)
                {
                    var lines = linesByFile[file];
                    int typeLine = -1;
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (typeLine < 0) { if (typeDecl.IsMatch(lines[i])) typeLine = i; continue; }
                        if (memberDecl.IsMatch(lines[i]))
                        {
                            finding.locatedFile = file.Replace('\\', '/');
                            finding.locatedLine = i + 1;
                            break;
                        }
                    }
                    if (finding.locatedLine > 0) break;
                }
            }
        }

        private static string SimpleTypeName(string fullName)
        {
            string s = fullName;
            int plus = s.LastIndexOf('+');
            if (plus >= 0) s = s.Substring(plus + 1);
            int dot = s.LastIndexOf('.');
            if (dot >= 0) s = s.Substring(dot + 1);
            int tick = s.IndexOf('`');
            if (tick >= 0) s = s.Substring(0, tick);
            return s;
        }
    }
}
