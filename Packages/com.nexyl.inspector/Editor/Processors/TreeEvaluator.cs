using System;
using System.Collections.Generic;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Tree;
using Unity.Profiling;

namespace Nexyl.Inspector.Editor.Processors
{
    /// <summary>
    /// Re-evaluates the state of every node of a tree (FR-INS-03). Allocation-free when nothing changes (NFR-04):
    /// index loops, cached processor arrays, reused message lists. A processor or condition that throws keeps the
    /// node's default state and is logged once (NXL2006).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class TreeEvaluator
    {
        private static readonly ProfilerMarker RefreshMarker = new ProfilerMarker("Nexyl.Inspector.Refresh");

        private readonly InspectorTree _tree;
        private readonly ProcessorContext _context;
        private readonly HashSet<string> _reported = new HashSet<string>();

        public TreeEvaluator(InspectorTree tree)
        {
            _tree = tree;
            _context = new ProcessorContext(tree.Type, tree.Targets);
        }

        public ProcessorContext Context => _context;

        public void Refresh()
        {
            using (RefreshMarker.Auto())
            {
                var nested = _tree.NestedContexts;
                for (var i = 0; i < nested.Count; i++)
                {
                    nested[i].RefreshTargets();
                }

                var nodes = _tree.Nodes;
                for (var i = 0; i < nodes.Count; i++)
                {
                    var node = nodes[i];
                    Evaluate(node, node.Context ?? _context, _reported);
                }
            }
        }

        /// <summary>
        /// Evaluates one node; also used by the field-level drawer (D-058 4.) for a node outside a tree.
        /// <paramref name="reported"/> deduplicates the error log of a throwing processor or condition.
        /// </summary>
        internal static void Evaluate(InspectorNode node, ProcessorContext context, HashSet<string> reported)
        {
            var state = node.State;
            state.Reset();
            if (node is PropertyNode property && (property.IsScriptField || property.Source.IsReadOnly))
            {
                state.Enabled = false;
            }

            var attributes = node.Attributes;
            for (var a = 0; a < attributes.Count; a++)
            {
                var attribute = attributes[a];
                var processors = ProcessorRegistry.For(attribute.Kind);
                for (var p = 0; p < processors.Length; p++)
                {
                    try
                    {
                        processors[p].Process(node, attribute, context);
                    }
                    catch (Exception e)
                    {
                        ReportOnce(node, attribute.KindName, e, context, reported);
                    }
                }
            }

            state.Commit();
        }

        private static void ReportOnce(InspectorNode node, string kind, Exception e, ProcessorContext context, HashSet<string> reported)
        {
            if (!reported.Add(node.Name + "|" + kind))
            {
                return;
            }

            NexylLog.Error(InspectorLog.Category, e, InspectorDiagnosticCodes.MethodCallFailed + " [" + kind + "] on '" + context.Type.Layout.TypeName + "." + node.Name +
                "' threw " + e.GetType().Name + ": " + e.Message + " Fix the condition member so that it does not throw.");
        }
    }
}
