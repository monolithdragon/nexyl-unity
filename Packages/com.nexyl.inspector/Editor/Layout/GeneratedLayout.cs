using System;
using System.Collections.Generic;
using System.Reflection;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Handle to a layout class emitted by Nexyl.Inspector.Generator (formats 1 and 2). Its methods are bound to
    /// delegates once, so conditions, expression members and button calls need no reflection per call (D-032, D-058 2.).
    /// Format 2 adds typed readers for the first-level members of expressions (D-062 7.); they are optional, so a
    /// format 1 layout still binds.
    /// </summary>
    internal sealed class GeneratedLayout
    {
        internal delegate bool TryGetBoolHandler(object target, string member, out bool value);

        internal delegate bool TryGetNumberHandler(object target, string member, out double value);

        internal delegate bool TryGetEnumHandler(object target, string member, out long value);

        internal delegate bool TryGetStringHandler(object target, string member, out string? value);

        private readonly TryGetBoolHandler _tryGetBool;
        private readonly Func<object, string, bool> _tryInvoke;
        private TryGetNumberHandler? _tryGetNumber;
        private TryGetEnumHandler? _tryGetEnum;
        private TryGetStringHandler? _tryGetString;
        private TryGetBoolHandler? _tryGetObject;

        private GeneratedLayout(Type layoutClass, string?[][] rows, TryGetBoolHandler tryGetBool, Func<object, string, bool> tryInvoke)
        {
            LayoutClass = layoutClass;
            Rows = rows;
            _tryGetBool = tryGetBool;
            _tryInvoke = tryInvoke;
        }

        public Type LayoutClass { get; }

        public IReadOnlyList<string?[]> Rows { get; }

        public bool HasNumbers => _tryGetNumber != null;

        public bool HasEnums => _tryGetEnum != null;

        public bool HasStrings => _tryGetString != null;

        public bool HasObjects => _tryGetObject != null;

        /// <summary>Binds a generated layout class; returns null when its shape does not match format 1 or 2.</summary>
        public static GeneratedLayout? TryBind(Type layoutClass)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
            var getRows = layoutClass.GetMethod("GetRows", flags, null, Type.EmptyTypes, null);
            var tryGetBool = layoutClass.GetMethod("TryGetBool", flags, null, new[] { typeof(object), typeof(string), typeof(bool).MakeByRefType() }, null);
            var tryInvoke = layoutClass.GetMethod("TryInvoke", flags, null, new[] { typeof(object), typeof(string) }, null);
            if (getRows == null || tryGetBool == null || tryInvoke == null || getRows.ReturnType != typeof(string[][]))
            {
                return null;
            }

            var rows = (string?[][]?)getRows.Invoke(null, null) ?? Array.Empty<string?[]>();
            var layout = new GeneratedLayout(layoutClass, rows,
                (TryGetBoolHandler)Delegate.CreateDelegate(typeof(TryGetBoolHandler), tryGetBool),
                (Func<object, string, bool>)Delegate.CreateDelegate(typeof(Func<object, string, bool>), tryInvoke));
            layout._tryGetNumber = Optional<TryGetNumberHandler>(layoutClass, "TryGetNumber", typeof(double));
            layout._tryGetEnum = Optional<TryGetEnumHandler>(layoutClass, "TryGetEnum", typeof(long));
            layout._tryGetString = Optional<TryGetStringHandler>(layoutClass, "TryGetString", typeof(string));
            layout._tryGetObject = Optional<TryGetBoolHandler>(layoutClass, "TryGetObject", typeof(bool));
            return layout;
        }

        private static T? Optional<T>(Type layoutClass, string name, Type valueType) where T : Delegate
        {
            var method = layoutClass.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null,
                new[] { typeof(object), typeof(string), valueType.MakeByRefType() }, null);
            return method != null && method.ReturnType == typeof(bool) ? (T)Delegate.CreateDelegate(typeof(T), method) : null;
        }

        public bool TryGetBool(object target, string member, out bool value) => _tryGetBool(target, member, out value);

        public bool TryInvoke(object target, string method) => _tryInvoke(target, method);

        public bool TryGetNumber(object target, string member, out double value)
        {
            if (_tryGetNumber != null)
            {
                return _tryGetNumber(target, member, out value);
            }

            value = 0;
            return false;
        }

        public bool TryGetEnum(object target, string member, out long value)
        {
            if (_tryGetEnum != null)
            {
                return _tryGetEnum(target, member, out value);
            }

            value = 0;
            return false;
        }

        public bool TryGetString(object target, string member, out string? value)
        {
            if (_tryGetString != null)
            {
                return _tryGetString(target, member, out value);
            }

            value = null;
            return false;
        }

        /// <summary>Reads whether an object-reference member is non-null (Unity's null check for Unity objects).</summary>
        public bool TryGetObject(object target, string member, out bool isNonNull)
        {
            if (_tryGetObject != null)
            {
                return _tryGetObject(target, member, out isNonNull);
            }

            isNonNull = false;
            return false;
        }
    }
}
