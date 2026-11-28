// P03-T03 spike (throwaway): reflection-based scan of static state in user assemblies, public API only
// (CompilationPipeline + Assembly.Load by name; no AppDomain.GetAssemblies, D-012).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEditor.Compilation;
using UnityEngine;

namespace Spike.Statics.Editor
{
    [Serializable]
    public sealed class Finding
    {
        public string assembly = "";
        public string type = "";
        public string member = "";
        public string kind = "";
        public string risk = "";
        public string reason = "";
        public bool reported = true;
        public bool editorOnly;
        public bool openGeneric;
        public bool hasExpectation;
        public string expectedRisk = "";
        public bool expectedLeak;
        public string expectedFile = "";
        public int expectedLine;
        public string locatedFile = "";
        public int locatedLine;
        [NonSerialized] public FieldInfo? field;
    }

    public static class StaticsScanner
    {
        private const BindingFlags StaticDeclared = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private const string AutoCleanup = "Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute";
        private const string NoAutoCleanup = "Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanupAttribute";
        private static readonly Regex BackingField = new Regex("^<(.+)>k__BackingField$");

        public static List<UnityEditor.Compilation.Assembly> UserAssemblies(string prefix)
        {
            var result = new List<UnityEditor.Compilation.Assembly>();
            foreach (var a in CompilationPipeline.GetAssemblies(AssembliesType.Editor))
            {
                if (!a.name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                if (a.sourceFiles.Length == 0 || !a.sourceFiles[0].StartsWith("Assets/", StringComparison.Ordinal)) continue;
                result.Add(a);
            }
            return result;
        }

        public static List<Finding> Scan(List<UnityEditor.Compilation.Assembly> assemblies, out int typeCount)
        {
            var findings = new List<Finding>();
            typeCount = 0;
            foreach (var compiled in assemblies)
            {
                var asm = System.Reflection.Assembly.Load(new AssemblyName(compiled.name));
                bool editorOnly = (compiled.flags & UnityEditor.Compilation.AssemblyFlags.EditorAssembly) != 0;
                foreach (var type in GetTypes(asm))
                {
                    if (type.IsDefined(typeof(CompilerGeneratedAttribute), false) || type.Name.IndexOf('<') >= 0) continue;
                    typeCount++;
                    bool autoCleaned = HasAttribute(type, AutoCleanup);
                    var resetFields = FieldsTouchedByPlayModeInitializers(type);
                    foreach (var field in type.GetFields(StaticDeclared))
                    {
                        findings.Add(Classify(compiled.name, type, field, editorOnly, autoCleaned, resetFields));
                    }
                }
            }
            return findings;
        }

        private static Finding Classify(string assembly, Type type, FieldInfo field, bool editorOnly, bool autoCleaned, HashSet<FieldInfo> resetFields)
        {
            var f = new Finding { assembly = assembly, type = type.FullName ?? type.Name, field = field, editorOnly = editorOnly, openGeneric = type.ContainsGenericParameters };
            var match = BackingField.Match(field.Name);
            if (match.Success) { f.kind = "AutoProperty"; f.member = match.Groups[1].Value; }
            else if (type.GetEvent(field.Name, StaticDeclared) != null) { f.kind = "Event"; f.member = field.Name; }
            else { f.kind = "Field"; f.member = field.Name; }

            var expect = field.GetCustomAttribute<ExpectAttribute>();
            if (expect != null)
            {
                f.hasExpectation = true;
                f.expectedRisk = expect.Risk.ToString();
                f.expectedLeak = expect.LeaksWhenMutated;
                f.expectedFile = expect.File.Replace('\\', '/');
                f.expectedLine = expect.Line;
            }

            Risk risk;
            if (field.IsLiteral) { risk = Risk.None; f.reason = "const"; f.reported = false; }
            else if (editorOnly) { risk = Risk.Info; f.reason = "editor-only assembly"; }
            else if (HasAttribute(field, NoAutoCleanup)) { risk = Risk.Info; f.reason = "[NoAutoStaticsCleanup]: kept on purpose"; }
            else if (autoCleaned) { risk = Risk.Handled; f.reason = "[AutoStaticsCleanup]"; }
            else if (resetFields.Contains(field)) { risk = Risk.Handled; f.reason = "written or cleared in a RuntimeInitializeOnLoadMethod"; }
            else if (field.IsDefined(typeof(ThreadStaticAttribute), false)) { risk = Risk.Medium; f.reason = "[ThreadStatic]"; }
            else if (field.IsInitOnly)
            {
                if (IsImmutable(field.FieldType)) { risk = Risk.None; f.reason = "readonly, immutable type"; }
                else if (IsCollection(field.FieldType)) { risk = Risk.High; f.reason = "readonly reference to a mutable collection"; }
                else { risk = Risk.Medium; f.reason = "readonly reference, contents may change"; }
            }
            else { risk = Risk.High; f.reason = "mutable static"; }
            f.risk = risk.ToString();
            return f;
        }

        private static IEnumerable<Type> GetTypes(System.Reflection.Assembly asm)
        {
            try { return asm.GetTypes(); }
            catch (ReflectionTypeLoadException e)
            {
                var list = new List<Type>();
                foreach (var t in e.Types) if (t != null) list.Add(t);
                return list;
            }
        }

        private static bool HasAttribute(MemberInfo member, string fullName)
        {
            for (var m = member; m != null; m = m.DeclaringType)
            {
                foreach (var a in m.GetCustomAttributesData())
                    if (a.AttributeType.FullName == fullName) return true;
                if (!(m is Type)) break; // fields: only the field itself
            }
            return false;
        }

        private static bool IsImmutable(Type t)
        {
            var u = Nullable.GetUnderlyingType(t) ?? t;
            return u.IsPrimitive || u.IsEnum || u == typeof(string) || u == typeof(decimal) || u == typeof(DateTime)
                || u == typeof(TimeSpan) || u == typeof(Guid) || u == typeof(object) || typeof(Type).IsAssignableFrom(u)
                || typeof(Delegate).IsAssignableFrom(u);
        }

        private static bool IsCollection(Type t) => t.IsArray || (t != typeof(string) && typeof(IEnumerable).IsAssignableFrom(t));

        // Fields that a play mode initializer ([RuntimeInitializeOnLoadMethod], runs on every entry without domain reload)
        // writes (stsfld) or reads (ldsfld, e.g. list.Clear()). Walks the IL with the public OpCodes table.
        private static HashSet<FieldInfo> FieldsTouchedByPlayModeInitializers(Type type)
        {
            var result = new HashSet<FieldInfo>();
            foreach (var method in type.GetMethods(StaticDeclared))
            {
                if (!method.IsDefined(typeof(RuntimeInitializeOnLoadMethodAttribute), false)) continue;
                var body = method.GetMethodBody();
                var il = body?.GetILAsByteArray();
                if (il == null) continue;
                int i = 0;
                while (i < il.Length)
                {
                    OpCode op;
                    if (il[i] == 0xFE) { op = TwoByte[il[i + 1]]; i += 2; }
                    else { op = OneByte[il[i]]; i += 1; }
                    int size = OperandSize(op, il, i);
                    if ((op == OpCodes.Stsfld || op == OpCodes.Ldsfld || op == OpCodes.Ldsflda) && size == 4)
                    {
                        int token = BitConverter.ToInt32(il, i);
                        try
                        {
                            var resolved = method.Module.ResolveField(token);
                            if (resolved != null) result.Add(resolved);
                        }
                        catch (ArgumentException) { }
                    }
                    i += size;
                }
            }
            return result;
        }

        private static readonly OpCode[] OneByte = new OpCode[256];
        private static readonly OpCode[] TwoByte = new OpCode[256];

        static StaticsScanner()
        {
            foreach (var fi in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (!(fi.GetValue(null) is OpCode op)) continue;
                ushort v = unchecked((ushort)op.Value);
                if (v < 0x100) OneByte[v] = op; else if ((v & 0xFF00) == 0xFE00) TwoByte[v & 0xFF] = op;
            }
        }

        private static int OperandSize(OpCode op, byte[] il, int at)
        {
            switch (op.OperandType)
            {
                case OperandType.InlineNone: return 0;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar: return 1;
                case OperandType.InlineVar: return 2;
                case OperandType.InlineI8:
                case OperandType.InlineR: return 8;
                case OperandType.InlineSwitch: return 4 + 4 * BitConverter.ToInt32(il, at);
                default: return 4;
            }
        }
    }
}
