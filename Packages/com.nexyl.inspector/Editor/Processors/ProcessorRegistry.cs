using System;
using System.Collections.Generic;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Layout;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>
    /// The attribute processors by kind, found once with TypeCache and ordered by priority (FR-INS-03). An array per
    /// kind, so a refresh looks them up without allocating. Cleared before code unloading (it holds instances of
    /// types from reloadable assemblies, ARCHITECTURE.md 8.7).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class ProcessorRegistry
    {
        private const string Owner = "Nexyl.Inspector.ProcessorRegistry";
        private static readonly IAttributeProcessor[] None = Array.Empty<IAttributeProcessor>();
        private static IAttributeProcessor[][]? _byKind;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            NexylLifecycle.RegisterCodeUnloading(Owner, () => _byKind = null);
        }

        public static IAttributeProcessor[] For(AttributeKind kind)
        {
            var byKind = _byKind ??= Discover();
            var index = (int)kind;
            return index >= 0 && index < byKind.Length ? byKind[index] : None;
        }

        private static IAttributeProcessor[][] Discover()
        {
            var found = new List<IAttributeProcessor>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<IAttributeProcessor>())
            {
                if (type.IsAbstract || type.IsInterface || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                try
                {
                    if (Activator.CreateInstance(type) is IAttributeProcessor processor)
                    {
                        found.Add(processor);
                    }
                }
                catch (Exception e)
                {
                    NexylLog.Error(InspectorLog.Category, e, "Attribute processor " + type.FullName + " could not be created and is skipped.");
                }
            }

            var sorted = PriorityOrder.Sort(found, p => p.Priority, p => p.GetType().FullName ?? p.GetType().Name);
            var kinds = Enum.GetValues(typeof(AttributeKind));
            var result = new IAttributeProcessor[kinds.Length + 1][];
            for (var k = 0; k < result.Length; k++)
            {
                var list = new List<IAttributeProcessor>();
                foreach (var processor in sorted)
                {
                    if ((int)processor.Kind == k)
                    {
                        list.Add(processor);
                    }
                }

                result[k] = list.Count == 0 ? None : list.ToArray();
            }

            return result;
        }
    }
}
