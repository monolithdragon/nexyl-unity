using System;
using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>A nested serializable class with Nexyl attributes on its members (P07-T04, D-060 4.).</summary>
    [Serializable]
    public sealed class NestedSettings
    {
        public bool enabled;
        [ShowIf(nameof(enabled))] public int power = 1;
        [EnableIf("@power > 2 && enabled")] public float range;
        [InfoBox("Disabled", InfoMessageType.Warning, VisibleIf = "@!enabled")] public int info;
        [Required] public GameObject? prefab;
        [BoxGroup("Advanced")] public int advanced;
        public NestedInner inner = new NestedInner();
    }
}