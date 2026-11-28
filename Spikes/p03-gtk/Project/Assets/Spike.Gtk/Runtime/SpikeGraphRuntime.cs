// P03-T02 spike (throwaway): GTK-independent runtime model (R-02) - [SerializeReference] nodes over a float slot array (D-020).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spike.Gtk
{
    [Serializable]
    public abstract class RtNode
    {
        public abstract void Execute(float[] slots);
    }

    [Serializable]
    public sealed class RtConst : RtNode
    {
        public int output;
        public float value;
        public override void Execute(float[] slots) => slots[output] = value;
    }

    [Serializable]
    public sealed class RtAdd : RtNode
    {
        public int a;
        public int b;
        public int output;
        public override void Execute(float[] slots) => slots[output] = slots[a] + slots[b];
    }

    /// <summary>Allocation-free executor: one virtual call per node per tick.</summary>
    public sealed class SpikeExecutor
    {
        private readonly RtNode[] _nodes;
        private readonly float[] _slots;
        private readonly int _result;

        public SpikeExecutor(SpikeGraphAsset asset)
        {
            _nodes = asset.nodes.ToArray();
            _slots = new float[Math.Max(1, asset.slotCount)];
            _result = asset.resultSlot;
        }

        public int NodeCount => _nodes.Length;

        public float Tick()
        {
            var nodes = _nodes;
            for (int i = 0; i < nodes.Length; i++) nodes[i].Execute(_slots);
            return _result >= 0 ? _slots[_result] : float.NaN;
        }
    }
}
