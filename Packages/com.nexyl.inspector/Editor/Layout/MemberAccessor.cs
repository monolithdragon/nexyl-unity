using System;
using System.Collections.Generic;
using System.Reflection;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Reads bool conditions and calls parameterless methods of one inspected type. Uses the generated accessors when
    /// they cover the member, otherwise cached reflection (non-partial types with private members, D-058 2.).
    /// Read-only access to the object's own members; it never writes fields (FR-INS-05).
    /// </summary>
    internal sealed class MemberAccessor
    {
        private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private readonly Type _type;
        private readonly GeneratedLayout? _generated;
        private readonly Dictionary<string, MemberInfo?> _bools = new Dictionary<string, MemberInfo?>();
        private readonly Dictionary<string, MethodInfo?> _methods = new Dictionary<string, MethodInfo?>();

        public MemberAccessor(Type type, GeneratedLayout? generated)
        {
            _type = type;
            _generated = generated;
        }

        public bool HasBool(string name) => ResolveBool(name) != null;

        public bool HasMethod(string name) => ResolveMethod(name) != null;

        /// <summary>True when the parameterless method is static (it is then called once, not per object).</summary>
        public bool IsStaticMethod(string name) => ResolveMethod(name)?.IsStatic == true;

        /// <summary>Reads a bool member on <paramref name="target"/>; false when it does not exist.</summary>
        public bool TryGetBool(object target, string name, out bool value)
        {
            if (_generated != null && _generated.TryGetBool(target, name, out value))
            {
                return true;
            }

            // The results are object? on Unity 7 (annotated CoreCLR BCL) and oblivious on 6.6 (K-16, K-24): pattern-match.
            var member = ResolveBool(name);
            switch (member)
            {
                case FieldInfo f:
                    value = f.GetValue(f.IsStatic ? null : target) is bool fieldValue && fieldValue;
                    return true;
                case PropertyInfo p:
                    var getter = p.GetMethod;
                    value = getter != null && p.GetValue(getter.IsStatic ? null : target) is bool propertyValue && propertyValue;
                    return true;
                case MethodInfo m:
                    value = m.Invoke(m.IsStatic ? null : target, null) is bool methodValue && methodValue;
                    return true;
                default:
                    value = false;
                    return false;
            }
        }

        /// <summary>Calls a parameterless method; a static method ignores <paramref name="target"/>. Throws what the method throws.</summary>
        public bool TryInvoke(object target, string name)
        {
            if (_generated != null && _generated.TryInvoke(target, name))
            {
                return true;
            }

            var method = ResolveMethod(name);
            if (method == null)
            {
                return false;
            }

            try
            {
                method.Invoke(method.IsStatic ? null : target, null);
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }

            return true;
        }

        private MemberInfo? ResolveBool(string name)
        {
            if (_bools.TryGetValue(name, out var cached))
            {
                return cached;
            }

            MemberInfo? found = null;
            for (var t = _type; t != null && found == null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                foreach (var member in t.GetMember(name, AnyMember))
                {
                    if (member is FieldInfo f && f.FieldType == typeof(bool)
                        || member is PropertyInfo p && p.PropertyType == typeof(bool) && p.GetMethod != null && p.GetIndexParameters().Length == 0
                        || member is MethodInfo m && m.ReturnType == typeof(bool) && m.GetParameters().Length == 0 && !m.IsGenericMethodDefinition)
                    {
                        found = member;
                        break;
                    }
                }
            }

            _bools.Add(name, found);
            return found;
        }

        private MethodInfo? ResolveMethod(string name)
        {
            if (_methods.TryGetValue(name, out var cached))
            {
                return cached;
            }

            MethodInfo? found = null;
            for (var t = _type; t != null && found == null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                foreach (var member in t.GetMember(name, MemberTypes.Method, AnyMember))
                {
                    if (member is MethodInfo m && m.GetParameters().Length == 0 && !m.IsGenericMethodDefinition)
                    {
                        found = m;
                        break;
                    }
                }
            }

            _methods.Add(name, found);
            return found;
        }
    }
}
