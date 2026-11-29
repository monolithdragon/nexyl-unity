using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Partial test component with "@..." conditions: the generated readers (layout format 2) read them (P07-T02).</summary>
    public sealed partial class ExpressionTestTarget : MonoBehaviour
    {
        public enum Mode
        {
            Slow = 0,
            Fast = 1,
        }

        public int hp = 10;
        public bool isBoss;
        public Mode mode;
        public string title = "Orc";
        public GameObject? prefab;
        public ExpressionStats stats = new ExpressionStats();

        [ShowIf("@hp > 0 && isBoss")] public int bossOnly;
        [EnableIf("@mode == Mode.Fast")] public int fastOnly;
        [EnableIf("@ExpressionTestTarget.Mode.Slow != mode")] public int fastQualified;
        [InfoBox("No prefab", InfoMessageType.Warning, VisibleIf = "@prefab == null")] public int info;
        [HideIf("@stats.armor >= 5")] public int armorLow;
        [ShowIf("@title != 'Orc' || Level > 2")] public int named;

        private int Level => hp / 5;
    }
}
