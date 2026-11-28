// P03-T02 spike (throwaway): runtime asset produced by the importer (own file: ScriptableObject rule).
using System.Collections.Generic;
using UnityEngine;

namespace Spike.Gtk
{
    public sealed class SpikeGraphAsset : ScriptableObject
    {
        [SerializeReference] public List<RtNode> nodes = new List<RtNode>();
        public int slotCount;
        public int resultSlot = -1;
    }
}
