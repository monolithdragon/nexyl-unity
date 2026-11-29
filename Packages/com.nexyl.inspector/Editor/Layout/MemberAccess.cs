using System;
using System.Linq.Expressions;
using System.Reflection;
using Object = UnityEngine.Object;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Typed access to one [ShowInInspector] member (FR-INS-06): a getter and, when writable, a setter compiled once into
    /// delegates (no reflection per call, no boxing for the typed path, K-25). Enums are read and written as their
    /// 64-bit value. Writing is only allowed through <see cref="Values.MemberSource"/> and the Undo proxy (D-064).
    /// </summary>
    internal sealed class MemberAccess
    {
        private MemberAccess(string name, Type valueType, MemberValueKind kind, bool isStatic, bool canWrite, Delegate getter, Delegate? setter,
            Func<object, object?> getBoxed, Action<object, object?>? setBoxed)
        {
            Name = name;
            ValueType = valueType;
            Kind = kind;
            IsStatic = isStatic;
            CanWrite = canWrite;
            Getter = getter;
            Setter = setter;
            GetBoxed = getBoxed;
            SetBoxed = setBoxed;
        }

        public string Name { get; }

        /// <summary>The declared member type.</summary>
        public Type ValueType { get; }

        public MemberValueKind Kind { get; }

        public bool IsStatic { get; }

        /// <summary>
        /// False for a member without a setter, a static member (its value is not part of a Unity object, so Undo cannot
        /// record it, D-063 3.) and an unsupported value kind.
        /// </summary>
        public bool CanWrite { get; }

        /// <summary>
        /// <c>Func&lt;object, T&gt;</c> where T is the member type; for enums <c>Func&lt;object, long&gt;</c>; for Unity
        /// objects <c>Func&lt;object, UnityEngine.Object&gt;</c>; for unsupported kinds <c>Func&lt;object, object&gt;</c>.
        /// </summary>
        public Delegate Getter { get; }

        /// <summary><c>Action&lt;object, T&gt;</c> matching <see cref="Getter"/>, or null when not writable.</summary>
        public Delegate? Setter { get; }

        /// <summary>Boxed read (enums as the enum value), for multi-object comparisons outside the hot path.</summary>
        public Func<object, object?> GetBoxed { get; }

        /// <summary>Boxed write (enums from their 64-bit value or an enum), for the Undo proxy; null when not writable.</summary>
        public Action<object, object?>? SetBoxed { get; }

        /// <summary>The typed getter; throws when <typeparamref name="T"/> does not match the kind (a programming error).</summary>
        public Func<object, T> Get<T>() => (Func<object, T>)Getter;

        /// <summary>The typed setter, or null when not writable.</summary>
        public Action<object, T>? Set<T>() => Setter as Action<object, T>;

        /// <summary>Builds the access for a field or property; null when the member cannot be read.</summary>
        public static MemberAccess? Create(MemberInfo member)
        {
            Type type;
            bool isStatic;
            bool writable;
            switch (member)
            {
                case FieldInfo f:
                    type = f.FieldType;
                    isStatic = f.IsStatic;
                    writable = !f.IsInitOnly && !f.IsLiteral;
                    break;
                case PropertyInfo p when p.GetMethod != null && p.GetIndexParameters().Length == 0:
                    type = p.PropertyType;
                    isStatic = p.GetMethod.IsStatic;
                    writable = p.SetMethod != null;
                    break;
                default:
                    return null;
            }

            var kind = KindOf(type);
            var canWrite = writable && !isStatic && kind != MemberValueKind.Unsupported;
            var storage = kind switch
            {
                MemberValueKind.Enum => typeof(long),
                MemberValueKind.Object => typeof(Object),
                MemberValueKind.Unsupported => typeof(object),
                _ => type,
            };

            var target = Expression.Parameter(typeof(object), "target");
            var instance = isStatic ? null : Expression.Convert(target, member.DeclaringType!);
            var access = member is FieldInfo field ? Expression.Field(instance, field) : Expression.Property(instance, (PropertyInfo)member);
            Expression read = access;
            if (kind == MemberValueKind.Enum)
            {
                read = Expression.Convert(Expression.Convert(access, Enum.GetUnderlyingType(type)), typeof(long));
            }
            else if (storage != type)
            {
                read = Expression.Convert(access, storage);
            }

            var getterType = typeof(Func<,>).MakeGenericType(typeof(object), storage);
            var getter = Expression.Lambda(getterType, read, target).Compile();
            var getBoxed = Expression.Lambda<Func<object, object?>>(Expression.Convert(access, typeof(object)), target).Compile();

            Delegate? setter = null;
            Action<object, object?>? setBoxed = null;
            if (canWrite)
            {
                var value = Expression.Parameter(storage, "value");
                Expression assigned = kind == MemberValueKind.Enum
                    ? Expression.Convert(Expression.Convert(value, Enum.GetUnderlyingType(type)), type)
                    : storage != type ? Expression.Convert(value, type) : (Expression)value;
                var setterType = typeof(Action<,>).MakeGenericType(typeof(object), storage);
                setter = Expression.Lambda(setterType, Expression.Assign(access, assigned), target, value).Compile();

                var boxed = Expression.Parameter(typeof(object), "value");
                var unboxed = kind == MemberValueKind.Enum
                    ? Expression.Convert(Expression.Call(typeof(MemberAccess), nameof(ToEnumValue), null, boxed), type)
                    : Expression.Convert(boxed, type);
                setBoxed = Expression.Lambda<Action<object, object?>>(Expression.Assign(access, unboxed), target, boxed).Compile();
            }

            return new MemberAccess(member.Name, type, kind, isStatic, canWrite, getter, setter, getBoxed, setBoxed);
        }

        // Undo proxy values store enums as long; a boxed enum is converted too. Called by compiled setters only.
        private static long ToEnumValue(object? value)
        {
            switch (value)
            {
                case long l: return l;
                case null: return 0;
                default: return Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        public static MemberValueKind KindOf(Type type)
        {
            if (type == typeof(int))
            {
                return MemberValueKind.Int;
            }

            if (type == typeof(long))
            {
                return MemberValueKind.Long;
            }

            if (type == typeof(float))
            {
                return MemberValueKind.Float;
            }

            if (type == typeof(double))
            {
                return MemberValueKind.Double;
            }

            if (type == typeof(bool))
            {
                return MemberValueKind.Bool;
            }

            if (type == typeof(string))
            {
                return MemberValueKind.String;
            }

            if (type.IsEnum)
            {
                return MemberValueKind.Enum;
            }

            return typeof(Object).IsAssignableFrom(type) ? MemberValueKind.Object : MemberValueKind.Unsupported;
        }
    }
}
