// P03-T02 spike (throwaway): minimal GTK graph + ScriptedImporter that converts it into the runtime model,
// and a batchmode runner that builds a 1 000-node chain, imports it, executes it and measures tick time and allocations.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Spike.Gtk.Editor
{
    [Graph(SpikeGraph.Extension)]
    [Serializable]
    public class SpikeGraph : Graph
    {
        public const string Extension = "spikegraph";
    }

    [Serializable]
    public class AddNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<float>("a").WithDefaultValue(0f).Build();
            context.AddInputPort<float>("b").WithDefaultValue(1f).Build();
            context.AddOutputPort<float>("result").Build();
        }
    }

    [Serializable]
    public class ResultNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context) => context.AddInputPort<float>("value").Build();
    }

    [ScriptedImporter(1, SpikeGraph.Extension)]
    public sealed class SpikeGraphImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<SpikeGraph>(ctx.assetPath);
            var asset = ScriptableObject.CreateInstance<SpikeGraphAsset>();
            if (graph != null) Convert(graph, asset);
            ctx.AddObjectToAsset("runtime", asset);
            ctx.SetMainObject(asset);
        }

        // Depth-first from the result node, so every node is emitted after its inputs (topological order).
        private static void Convert(SpikeGraph graph, SpikeGraphAsset asset)
        {
            var slotOf = new Dictionary<IPort, int>();
            int nextSlot = 0;
            int Slot(IPort output, Action<int> emit)
            {
                if (slotOf.TryGetValue(output, out int s)) return s;
                s = nextSlot++;
                slotOf[output] = s;
                emit(s);
                return s;
            }

            int Resolve(IPort input)
            {
                var source = input.FirstConnectedPort;
                if (source == null)
                {
                    input.TryGetValue(out float literal);
                    int s = nextSlot++;
                    asset.nodes.Add(new RtConst { output = s, value = literal });
                    return s;
                }
                var node = source.GetNode();
                if (node is IConstantNode constant)
                {
                    return Slot(source, s =>
                    {
                        constant.TryGetValue(out float v);
                        asset.nodes.Add(new RtConst { output = s, value = v });
                    });
                }
                if (node is AddNode add)
                {
                    if (slotOf.TryGetValue(source, out int existing)) return existing;
                    int a = Resolve(add.GetInputPortByName("a"));
                    int b = Resolve(add.GetInputPortByName("b"));
                    return Slot(source, s => asset.nodes.Add(new RtAdd { a = a, b = b, output = s }));
                }
                throw new InvalidOperationException("Unsupported node: " + node.GetType().Name);
            }

            foreach (var node in graph.GetNodes())
            {
                if (node is ResultNode result) asset.resultSlot = Resolve(result.GetInputPortByName("value"));
            }
            asset.slotCount = nextSlot;
        }
    }

    [Serializable]
    public sealed class GtkSpikeReport
    {
        public string unityVersion = "";
        public int requestedAddNodes;
        public int graphNodeCount;
        public int reloadedNodeCount;
        public int runtimeNodeCount;
        public float result;
        public float expected;
        public double buildMilliseconds;
        public double importMilliseconds;
        public int ticks;
        public double tickMillisecondsAverage;
        public long allocatedBytesDuringTicks;
        public bool ok;
    }

    public static class GtkSpikeRunner
    {
        private const string Folder = "Assets/Generated";

        // -executeMethod Spike.Gtk.Editor.GtkSpikeRunner.Run
        public static void Run()
        {
            const int count = 1000;
            var report = new GtkSpikeReport { unityVersion = Application.unityVersion, requestedAddNodes = count, expected = 1f + count };
            Directory.CreateDirectory(Folder);
            string path = Folder + "/Chain." + SpikeGraph.Extension;
            AssetDatabase.DeleteAsset(path);

            var watch = Stopwatch.StartNew();
            var graph = GraphDatabase.CreateGraph<SpikeGraph>(path);
            IPort previous = graph.CreateConstantNode(Vector2.zero, 1f).GetOutputPort(0);
            for (int i = 0; i < count; i++)
            {
                var add = new AddNode();
                graph.AddNode(add);
                graph.Connect(previous, add.GetInputPortByName("a"));
                previous = add.GetOutputPortByName("result");
            }
            var result = new ResultNode();
            graph.AddNode(result);
            graph.Connect(previous, result.GetInputPortByName("value"));
            report.graphNodeCount = graph.NodeCount;
            GraphDatabase.SaveGraph(graph);
            report.buildMilliseconds = watch.Elapsed.TotalMilliseconds;

            watch.Restart();
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            var asset = AssetDatabase.LoadAssetAtPath<SpikeGraphAsset>(path);
            report.importMilliseconds = watch.Elapsed.TotalMilliseconds;
            report.reloadedNodeCount = GraphDatabase.LoadGraph<SpikeGraph>(path)?.NodeCount ?? -1;

            if (asset != null)
            {
                var executor = new SpikeExecutor(asset);
                report.runtimeNodeCount = executor.NodeCount;
                for (int i = 0; i < 100; i++) report.result = executor.Tick();
                report.ticks = 10000;
                long before = GC.GetAllocatedBytesForCurrentThread();
                watch.Restart();
                for (int i = 0; i < report.ticks; i++) report.result = executor.Tick();
                report.tickMillisecondsAverage = watch.Elapsed.TotalMilliseconds / report.ticks;
                report.allocatedBytesDuringTicks = GC.GetAllocatedBytesForCurrentThread() - before;
            }
            report.ok = asset != null && Math.Abs(report.result - report.expected) < 0.001f && report.allocatedBytesDuringTicks == 0;

            string outDir = Environment.GetEnvironmentVariable("NEXYL_SPIKE_OUT") ?? Path.GetFullPath("../../../artifacts/spikes/gtk");
            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(outDir, "gtk.json"), JsonUtility.ToJson(report, true));
            UnityEngine.Debug.Log($"[spike-gtk] unity={report.unityVersion} graphNodes={report.graphNodeCount} runtimeNodes={report.runtimeNodeCount} result={report.result} expected={report.expected} tick={report.tickMillisecondsAverage:F4}ms alloc={report.allocatedBytesDuringTicks} ok={report.ok}");
            if (!report.ok) EditorApplication.Exit(2);
        }
    }
}
