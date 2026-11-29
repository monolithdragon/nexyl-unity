using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Reads bool conditions and calls parameterless methods of one inspected type. Uses the generated accessors when
    /// they cover the member, otherwise reflection (non-partial types with private members, D-058 2.): bool readers are
    /// compiled once into typed delegates, so a read never allocates.
    /// Read-only access to the object's own members; it never writes fields (FR-INS-05).
    /// </summary>
    internal sealed class MemberAccessor
    {
        private const BindingFlags AnyMember = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private readonly Type _type;
        private readonly GeneratedLayout? _generated;
        private readonly Dictionary<string, MemberInfo?> _bools = new Dictionary<string, MemberInfo?>();
        private readonly Dictionary<string, MethodInfo?> _methods = new Dictionary<string, MethodInfo?>();
        private readonly Dictionary<string, Func<object, bool>?> _readers = new Dictionary<string, Func<object, bool>?>();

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

            var reader = BoolReader(name);
            if (reader == null)
            {
                value = false;
                return false;
            }

            value = reader(target);
            return true;
        }

        // A typed delegate compiled once per member (editor only): no boxing per read, also on CoreCLR where
        // FieldInfo.GetValue boxes the bool every time (K-25), and private members of non-partial types work.
        private Func<object, bool>? BoolReader(string name)
        {
            if (_readers.TryGetValue(name, out var cached))
            {
                return cached;
            }

            Func<object, bool>? reader = null;
            var member = ResolveBool(name);
            if (member != null)
            {
                var target = Expression.Parameter(typeof(object), "target");
                var instance = IsStatic(member) ? null : Expression.Convert(target, member.DeclaringType ?? _type);
                Expression read = member switch
                {
                    FieldInfo f => Expression.Field(instance, f),
                    PropertyInfo p => Expression.Property(instance, p),
                    MethodInfo m => Expression.Call(instance, m),
                    _ => Expression.Constant(false),
                };
                reader = Expression.Lambda<Func<object, bool>>(read, target).Compile();
            }

            _readers.Add(name, reader);
            return reader;
        }

        private static bool IsStatic(MemberInfo member) => member switch
        {
            FieldInfo f => f.IsStatic,
            PropertyInfo p => p.GetMethod?.IsStatic == true,
            MethodInfo m => m.IsStatic,
            _ => false,
        };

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
