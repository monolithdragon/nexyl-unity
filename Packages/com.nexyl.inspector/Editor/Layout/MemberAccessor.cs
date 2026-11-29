using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Nexyl.Inspector.Editor.Expressions;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Reads bool conditions, expression members and calls parameterless methods of one inspected type. Uses the
    /// generated accessors when they cover the member, otherwise reflection (non-partial types with private members,
    /// D-058 2.): readers are compiled once into typed delegates, so a read never allocates (K-25).
    /// Read-only access to the object's own members; it never writes fields (FR-INS-05).
    /// </summary>
    internal sealed class MemberAccessor : IExpressionResolver, IExpressionReader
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

        public Type InspectedType => _type;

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

        /// <summary>
        /// Calls a [Button] method with arguments (a click, not the hot path: reflection is allowed here). A static
        /// method ignores <paramref name="target"/>. Throws what the method throws.
        /// </summary>
        public bool TryInvoke(object target, string name, object?[]? arguments)
        {
            if (arguments == null || arguments.Length == 0)
            {
                return TryInvoke(target, name);
            }

            var method = ButtonMethod(name);
            if (method == null || method.GetParameters().Length != arguments.Length)
            {
                return false;
            }

            try
            {
                method.Invoke(method.IsStatic ? null : target, arguments);
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }

            return true;
        }

        /// <summary>True when every parameter of the [Button] method can be edited in the inspector (D-063 4.).</summary>
        public bool HasButtonMethod(string name)
        {
            var method = ButtonMethod(name);
            if (method == null)
            {
                return false;
            }

            foreach (var parameter in method.GetParameters())
            {
                if (parameter.IsOut || parameter.ParameterType.IsByRef || MemberAccess.KindOf(parameter.ParameterType) == MemberValueKind.Unsupported)
                {
                    return false;
                }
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

        // ---- [ShowInInspector] members (FR-INS-06) ----

        private readonly Dictionary<string, MemberAccess?> _members = new Dictionary<string, MemberAccess?>();

        /// <summary>Typed access to a field or property of the inspected type (private included), compiled once; null when absent.</summary>
        public MemberAccess? Member(string name)
        {
            if (_members.TryGetValue(name, out var cached))
            {
                return cached;
            }

            MemberAccess? found = null;
            for (var t = _type; t != null && found == null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                foreach (var member in t.GetMember(name, MemberTypes.Field | MemberTypes.Property, AnyMember))
                {
                    found = MemberAccess.Create(member);
                    if (found != null)
                    {
                        break;
                    }
                }
            }

            _members.Add(name, found);
            return found;
        }

        /// <summary>The parameterless or parameterized [Button] method; null when absent.</summary>
        public MethodInfo? ButtonMethod(string name)
        {
            for (var t = _type; t != null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                foreach (var member in t.GetMember(name, MemberTypes.Method, AnyMember))
                {
                    if (member is MethodInfo m && !m.IsGenericMethodDefinition)
                    {
                        return m;
                    }
                }
            }

            return null;
        }

        private readonly Dictionary<string, Func<object, System.Collections.IEnumerable?>?> _values = new Dictionary<string, Func<object, System.Collections.IEnumerable?>?>();

        /// <summary>
        /// [ValueDropdown]: reads a field, property or parameterless method that returns an array or list (not a string),
        /// compiled once; null when there is no such member.
        /// </summary>
        public Func<object, System.Collections.IEnumerable?>? ValuesReader(string name)
        {
            if (_values.TryGetValue(name, out var cached))
            {
                return cached;
            }

            Func<object, System.Collections.IEnumerable?>? reader = null;
            var member = FindFirstMember(name);
            var type = member == null ? null : ValueType(member);
            if (member != null && type != null && type != typeof(string) && typeof(System.Collections.IEnumerable).IsAssignableFrom(type))
            {
                var target = Expression.Parameter(typeof(object), "target");
                var isStatic = member switch
                {
                    FieldInfo f => f.IsStatic,
                    PropertyInfo p => p.GetMethod?.IsStatic == true,
                    MethodInfo m => m.IsStatic,
                    _ => false,
                };
                var instance = isStatic ? null : Expression.Convert(target, member.DeclaringType ?? _type);
                Expression read = member switch
                {
                    FieldInfo f => Expression.Field(instance, f),
                    PropertyInfo p => Expression.Property(instance, p),
                    _ => Expression.Call(instance, (MethodInfo)member),
                };
                reader = Expression.Lambda<Func<object, System.Collections.IEnumerable?>>(Expression.Convert(read, typeof(System.Collections.IEnumerable)), target).Compile();
            }

            _values.Add(name, reader);
            return reader;
        }

        // ---- expressions (D-062) ----

        private readonly List<Func<object, ExprValue>> _slots = new List<Func<object, ExprValue>>();
        private readonly Dictionary<string, int> _slotByPath = new Dictionary<string, int>();
        private readonly Dictionary<string, Type> _enums = new Dictionary<string, Type>();

        /// <inheritdoc />
        public ExprValue Read(object target, int slot) => _slots[slot](target);

        /// <inheritdoc />
        public bool TryResolve(IReadOnlyList<string> path, out int slot, out ExprType type, out string? enumKey, out string? reason)
        {
            var key = string.Join(".", path);
            enumKey = null;
            reason = null;
            type = ExprType.Null;
            if (_slotByPath.TryGetValue(key, out slot))
            {
                return Describe(MemberChainType(path, out _), out type, out enumKey, out reason);
            }

            slot = -1;
            var memberType = MemberChainType(path, out reason);
            if (memberType == null || !Describe(memberType, out type, out enumKey, out reason))
            {
                return false;
            }

            var read = CompileReader(path, type);
            if (path.Count == 1 && _generated != null)
            {
                read = WithGenerated(path[0], type, read);
            }

            _slots.Add(read);
            slot = _slots.Count - 1;
            _slotByPath.Add(key, slot);
            if (enumKey != null && !_enums.ContainsKey(enumKey))
            {
                _enums.Add(enumKey, memberType);
            }

            return true;
        }

        /// <inheritdoc />
        public bool TryResolveEnumLiteral(string enumKey, IReadOnlyList<string> path, out long value)
        {
            value = 0;
            if (!_enums.TryGetValue(enumKey, out var enumType) || path.Count < 2)
            {
                return false;
            }

            // The qualifier must name the enum type: its simple name, or a suffix of its full name on segment boundaries.
            var qualifier = JoinPrefix(path, path.Count - 1);
            var full = (enumType.FullName ?? enumType.Name).Replace('+', '.');
            if (qualifier != enumType.Name && !(full == qualifier || full.EndsWith("." + qualifier, StringComparison.Ordinal)))
            {
                return false;
            }

            var field = enumType.GetField(path[path.Count - 1], BindingFlags.Public | BindingFlags.Static);
            if (field == null || !field.IsLiteral)
            {
                return false;
            }

            value = ToInt64(field.GetRawConstantValue());
            return true;
        }

        private static string JoinPrefix(IReadOnlyList<string> path, int count)
        {
            var parts = new string[count];
            for (var i = 0; i < count; i++)
            {
                parts[i] = path[i];
            }

            return string.Join(".", parts);
        }

        private static long ToInt64(object? raw)
        {
            switch (raw)
            {
                case ulong u: return unchecked((long)u);
                case null: return 0;
                default: return Convert.ToInt64(raw, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        // The static type at the end of a member path: the first segment is a field, property or parameterless method
        // of the inspected type (private included); every further segment is an instance field of a plain serializable
        // class or struct, never of a Unity object (D-062 2.: no foreign getters run).
        private Type? MemberChainType(IReadOnlyList<string> path, out string? reason)
        {
            reason = null;
            var first = FindFirstMember(path[0]);
            if (first == null)
            {
                return null;
            }

            var current = ValueType(first);
            for (var i = 1; i < path.Count; i++)
            {
                if (typeof(UnityEngine.Object).IsAssignableFrom(current))
                {
                    reason = "goes through the Unity object '" + JoinPrefix(path, i) + "'; only '== null' and '!= null' are allowed on it.";
                    return null;
                }

                var field = FindInstanceField(current, path[i]);
                if (field == null)
                {
                    reason = "is not a field path: '" + path[i] + "' is not a field of " + current.Name + ".";
                    return null;
                }

                current = field.FieldType;
            }

            return current;
        }

        private MemberInfo? FindFirstMember(string name)
        {
            for (var t = _type; t != null && !ReflectionLayoutReader.IsUnityOrSystemType(t); t = t.BaseType)
            {
                foreach (var member in t.GetMember(name, AnyMember))
                {
                    if (member is FieldInfo
                        || member is PropertyInfo p && p.GetMethod != null && p.GetIndexParameters().Length == 0
                        || member is MethodInfo m && m.ReturnType != typeof(void) && m.GetParameters().Length == 0 && !m.IsGenericMethodDefinition)
                    {
                        return member;
                    }
                }
            }

            return null;
        }

        private static FieldInfo? FindInstanceField(Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            for (var t = type; t != null && t != typeof(object); t = t.BaseType)
            {
                var field = t.GetField(name, flags);
                if (field != null)
                {
                    return field;
                }
            }

            return null;
        }

        private static Type ValueType(MemberInfo member) => member switch
        {
            FieldInfo f => f.FieldType,
            PropertyInfo p => p.PropertyType,
            MethodInfo m => m.ReturnType,
            _ => typeof(void),
        };

        private static bool Describe(Type? type, out ExprType exprType, out string? enumKey, out string? reason)
        {
            enumKey = null;
            reason = null;
            exprType = ExprType.Null;
            if (type == null)
            {
                return false;
            }

            if (type == typeof(bool))
            {
                exprType = ExprType.Bool;
            }
            else if (type.IsEnum)
            {
                exprType = ExprType.Enum;
                enumKey = type.FullName ?? type.Name;
            }
            else if (IsNumber(type))
            {
                exprType = ExprType.Number;
            }
            else if (type == typeof(string))
            {
                exprType = ExprType.String;
            }
            else if (!type.IsValueType)
            {
                exprType = ExprType.Object;
            }
            else
            {
                reason = "is a " + type.Name + ", which an expression cannot compare; use a bool member instead.";
                return false;
            }

            return true;
        }

        private static bool IsNumber(Type type)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return true;
                default:
                    return false;
            }
        }

        // One compiled delegate per member path: reads the chain, returns Missing when a class in the middle is null.
        private Func<object, ExprValue> CompileReader(IReadOnlyList<string> path, ExprType type)
        {
            var target = Expression.Parameter(typeof(object), "target");
            var done = Expression.Label(typeof(ExprValue), "done");
            var variables = new List<ParameterExpression>();
            var body = new List<Expression>();

            var first = FindFirstMember(path[0])!;
            var isStatic = first switch
            {
                FieldInfo f => f.IsStatic,
                PropertyInfo p => p.GetMethod?.IsStatic == true,
                MethodInfo m => m.IsStatic,
                _ => false,
            };
            var instance = isStatic ? null : Expression.Convert(target, first.DeclaringType ?? _type);
            Expression current = first switch
            {
                FieldInfo f => Expression.Field(instance, f),
                PropertyInfo p => Expression.Property(instance, p),
                _ => Expression.Call(instance, (MethodInfo)first),
            };

            for (var i = 1; i < path.Count; i++)
            {
                var step = Expression.Variable(current.Type, "step" + i);
                variables.Add(step);
                body.Add(Expression.Assign(step, current));
                if (!current.Type.IsValueType)
                {
                    body.Add(Expression.IfThen(Expression.ReferenceEqual(step, Expression.Constant(null)),
                        Expression.Return(done, Expression.Default(typeof(ExprValue)))));
                }

                current = Expression.Field(step, FindInstanceField(current.Type, path[i])!);
            }

            body.Add(Expression.Label(done, ToExprValue(current, type)));
            var lambda = Expression.Lambda<Func<object, ExprValue>>(Expression.Block(typeof(ExprValue), variables, body), target);
            return lambda.Compile();
        }

        private static Expression ToExprValue(Expression value, ExprType type)
        {
            switch (type)
            {
                case ExprType.Bool:
                    return Expression.Call(typeof(ExprValue), nameof(ExprValue.FromBool), null, value);
                case ExprType.Number:
                    return Expression.Call(typeof(ExprValue), nameof(ExprValue.FromNumber), null, Expression.Convert(value, typeof(double)));
                case ExprType.Enum:
                    var underlying = Expression.Convert(value, Enum.GetUnderlyingType(value.Type));
                    return Expression.Call(typeof(ExprValue), nameof(ExprValue.FromEnum), null, Expression.Convert(underlying, typeof(long)));
                case ExprType.String:
                    return Expression.Call(typeof(ExprValue), nameof(ExprValue.FromString), null, value);
                default:
                    // Unity objects use Unity's overloaded null check (a destroyed object is null).
                    var nonNull = typeof(UnityEngine.Object).IsAssignableFrom(value.Type)
                        ? Expression.NotEqual(Expression.Convert(value, typeof(UnityEngine.Object)), Expression.Constant(null, typeof(UnityEngine.Object)))
                        : (Expression)Expression.ReferenceNotEqual(value, Expression.Constant(null));
                    return Expression.Call(typeof(ExprValue), nameof(ExprValue.FromObject), null, nonNull);
            }
        }

        // The generated switch (format 2) covers accessible first-level members of partial types without reflection;
        // when it does not know the member, the compiled delegate reads it.
        private Func<object, ExprValue> WithGenerated(string name, ExprType type, Func<object, ExprValue> fallback)
        {
            var generated = _generated!;
            switch (type)
            {
                case ExprType.Bool:
                    return target => generated.TryGetBool(target, name, out var b) ? ExprValue.FromBool(b) : fallback(target);
                case ExprType.Number when generated.HasNumbers:
                    return target => generated.TryGetNumber(target, name, out var d) ? ExprValue.FromNumber(d) : fallback(target);
                case ExprType.Enum when generated.HasEnums:
                    return target => generated.TryGetEnum(target, name, out var e) ? ExprValue.FromEnum(e) : fallback(target);
                case ExprType.String when generated.HasStrings:
                    return target => generated.TryGetString(target, name, out var s) ? ExprValue.FromString(s) : fallback(target);
                case ExprType.Object when generated.HasObjects:
                    return target => generated.TryGetObject(target, name, out var o) ? ExprValue.FromObject(o) : fallback(target);
                default:
                    return fallback;
            }
        }
    }
}
