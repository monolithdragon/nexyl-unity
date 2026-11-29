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
                var nodes = _tree.Nodes;
                for (var i = 0; i < nodes.Count; i++)
                {
                    var node = nodes[i];
                    var state = node.State;
                    state.Reset();
                    if (node is PropertyNode property && property.IsScriptField)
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
                                processors[p].Process(node, attribute, _context);
                            }
                            catch (Exception e)
                            {
                                ReportOnce(node, attribute.KindName, e);
                            }
                        }
                    }

                    state.Commit();
                }
            }
        }

        private void ReportOnce(InspectorNode node, string kind, Exception e)
        {
            var key = node.Name + "|" + kind;
            if (!_reported.Add(key))
            {
                return;
            }

            NexylLog.Error(InspectorLog.Category, e, InspectorDiagnosticCodes.MethodCallFailed + " [" + kind + "] on '" + _tree.Type.Layout.TypeName + "." + node.Name +
                "' threw " + e.GetType().Name + ": " + e.Message + " Fix the condition member so that it does not throw.");
        }
    }
}
