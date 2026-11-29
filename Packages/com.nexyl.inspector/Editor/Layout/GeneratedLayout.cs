using System;
using System.Collections.Generic;
using System.Reflection;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Handle to a layout class emitted by Nexyl.Inspector.Generator (format 1). Its methods are bound to delegates
    /// once, so conditions and button calls need no reflection per call (D-032, D-058 2.).
    /// </summary>
    internal sealed class GeneratedLayout
    {
        internal delegate bool TryGetBoolHandler(object target, string member, out bool value);

        private readonly TryGetBoolHandler _tryGetBool;
        private readonly Func<object, string, bool> _tryInvoke;

        private GeneratedLayout(Type layoutClass, string?[][] rows, TryGetBoolHandler tryGetBool, Func<object, string, bool> tryInvoke)
        {
            LayoutClass = layoutClass;
            Rows = rows;
            _tryGetBool = tryGetBool;
            _tryInvoke = tryInvoke;
        }

        public Type LayoutClass { get; }

        public IReadOnlyList<string?[]> Rows { get; }

        /// <summary>Binds a generated layout class; returns null when its shape does not match format 1.</summary>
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
            return new GeneratedLayout(layoutClass, rows,
                (TryGetBoolHandler)Delegate.CreateDelegate(typeof(TryGetBoolHandler), tryGetBool),
                (Func<object, string, bool>)Delegate.CreateDelegate(typeof(Func<object, string, bool>), tryInvoke));
        }

        public bool TryGetBool(object target, string member, out bool value) => _tryGetBool(target, member, out value);

        public bool TryInvoke(object target, string method) => _tryInvoke(target, method);
    }
}
