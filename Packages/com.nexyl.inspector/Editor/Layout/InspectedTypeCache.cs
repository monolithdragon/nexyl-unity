using System;
using System.Collections.Generic;
using Nexyl.Core.Lifecycle;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Per-type cache of <see cref="InspectedType"/>. The generated layouts are found once with
    /// <see cref="TypeCache"/>; types without one are read with reflection. The cache holds Type and MemberInfo
    /// references, so it is cleared before code unloading (ARCHITECTURE.md 8.7); entering play mode without a domain
    /// reload keeps it, because the types do not change.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class InspectedTypeCache
    {
        private const string Owner = "Nexyl.Inspector.InspectedTypeCache";
        private static readonly Dictionary<Type, InspectedType> Types = new Dictionary<Type, InspectedType>();
        private static Dictionary<Type, Type>? _generated;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            NexylLifecycle.RegisterCodeUnloading(Owner, Clear);
        }

        public static InspectedType Get(Type type)
        {
            if (Types.TryGetValue(type, out var cached))
            {
                return cached;
            }

            GeneratedLayout? generated = null;
            if (GeneratedLayoutClasses().TryGetValue(type, out var layoutClass))
            {
                generated = GeneratedLayout.TryBind(layoutClass);
            }

            var layout = generated != null
                ? TypeLayout.FromRows(type.FullName ?? type.Name, LayoutSource.Generated, generated.Rows)
                : TypeLayout.FromRows(type.FullName ?? type.Name, LayoutSource.Reflection, ReflectionLayoutReader.ReadRows(type));
            var inspected = new InspectedType(type, layout, new MemberAccessor(type, generated));
            Types.Add(type, inspected);
            return inspected;
        }

        /// <summary>Generated layout classes by inspected type (formats <see cref="TypeLayout.MinFormatVersion"/> to <see cref="TypeLayout.FormatVersion"/>).</summary>
        public static IReadOnlyDictionary<Type, Type> GeneratedLayoutClasses()
        {
            if (_generated != null)
            {
                return _generated;
            }

            var map = new Dictionary<Type, Type>();
            foreach (var layoutClass in TypeCache.GetTypesWithAttribute<NexylGeneratedLayoutAttribute>())
            {
                var attributes = layoutClass.GetCustomAttributes(typeof(NexylGeneratedLayoutAttribute), false);
                if (attributes.Length == 1 && attributes[0] is NexylGeneratedLayoutAttribute marker
                    && marker.FormatVersion >= TypeLayout.MinFormatVersion && marker.FormatVersion <= TypeLayout.FormatVersion
                    && !map.ContainsKey(marker.Target))
                {
                    map.Add(marker.Target, layoutClass);
                }
            }

            _generated = map;
            return map;
        }

        internal static void Clear()
        {
            Types.Clear();
            _generated = null;
        }
    }
}
