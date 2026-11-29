using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>200 members for the P07 NFR-04 budgets (P07-T06): 50 expression conditions, 20 [ShowInInspector] members, wave 2 fields.</summary>
    public sealed partial class WideExpressionTarget : MonoBehaviour
    {
        public enum Mode
        {
            Slow = 0,
            Fast = 1,
        }

        public bool toggle;
        public int hp = 10;
        public Mode mode;
        public string title = "Orc";
        [ShowIf("@toggle && hp > 1")] public int e1;
        [ShowIf("@toggle && hp > 2")] public int e2;
        [ShowIf("@toggle && hp > 3")] public int e3;
        [ShowIf("@toggle && hp > 4")] public int e4;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e5;
        [ShowIf("@toggle && hp > 6")] public int e6;
        [ShowIf("@toggle && title != 'x'")] public int e7;
        [ShowIf("@toggle && hp > 8")] public int e8;
        [ShowIf("@toggle && hp > 9")] public int e9;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e10;
        [ShowIf("@toggle && hp > 11")] public int e11;
        [ShowIf("@toggle && hp > 12")] public int e12;
        [ShowIf("@toggle && hp > 13")] public int e13;
        [ShowIf("@toggle && title != 'x'")] public int e14;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e15;
        [ShowIf("@toggle && hp > 16")] public int e16;
        [ShowIf("@toggle && hp > 17")] public int e17;
        [ShowIf("@toggle && hp > 18")] public int e18;
        [ShowIf("@toggle && hp > 19")] public int e19;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e20;
        [ShowIf("@toggle && title != 'x'")] public int e21;
        [ShowIf("@toggle && hp > 22")] public int e22;
        [ShowIf("@toggle && hp > 23")] public int e23;
        [ShowIf("@toggle && hp > 24")] public int e24;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e25;
        [ShowIf("@toggle && hp > 26")] public int e26;
        [ShowIf("@toggle && hp > 27")] public int e27;
        [ShowIf("@toggle && title != 'x'")] public int e28;
        [ShowIf("@toggle && hp > 29")] public int e29;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e30;
        [ShowIf("@toggle && hp > 31")] public int e31;
        [ShowIf("@toggle && hp > 32")] public int e32;
        [ShowIf("@toggle && hp > 33")] public int e33;
        [ShowIf("@toggle && hp > 34")] public int e34;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e35;
        [ShowIf("@toggle && hp > 36")] public int e36;
        [ShowIf("@toggle && hp > 37")] public int e37;
        [ShowIf("@toggle && hp > 38")] public int e38;
        [ShowIf("@toggle && hp > 39")] public int e39;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e40;
        [ShowIf("@toggle && hp > 41")] public int e41;
        [ShowIf("@toggle && title != 'x'")] public int e42;
        [ShowIf("@toggle && hp > 43")] public int e43;
        [ShowIf("@toggle && hp > 44")] public int e44;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e45;
        [ShowIf("@toggle && hp > 46")] public int e46;
        [ShowIf("@toggle && hp > 47")] public int e47;
        [ShowIf("@toggle && hp > 48")] public int e48;
        [ShowIf("@toggle && title != 'x'")] public int e49;
        [ShowIf("@toggle && mode == Mode.Fast")] public int e50;
        [SerializeField] private int b1;
        [SerializeField] private int b2;
        [SerializeField] private int b3;
        [SerializeField] private int b4;
        [SerializeField] private int b5;
        [SerializeField] private int b6;
        [SerializeField] private int b7;
        [SerializeField] private int b8;
        [SerializeField] private int b9;
        [SerializeField] private int b10;
        [MinMaxSlider(0f, 10f)] public Vector2 range = new Vector2(2f, 8f);
        [ValidateInput("@hp > 0", "hp must be positive")] public int validated;
        [TabGroup("Tabs", "A")] public int tabA;
        [TabGroup("Tabs", "B")] public int tabB;
        public float f1;
        public string f2 = "";
        public bool f3;
        public int f4;
        public float f5;
        public string f6 = "";
        public bool f7;
        public int f8;
        public float f9;
        public string f10 = "";
        public bool f11;
        public int f12;
        public float f13;
        public string f14 = "";
        public bool f15;
        public int f16;
        public float f17;
        public string f18 = "";
        public bool f19;
        public int f20;
        public float f21;
        public string f22 = "";
        public bool f23;
        public int f24;
        public float f25;
        public string f26 = "";
        public bool f27;
        public int f28;
        public float f29;
        public string f30 = "";
        public bool f31;
        public int f32;
        public float f33;
        public string f34 = "";
        public bool f35;
        public int f36;
        public float f37;
        public string f38 = "";
        public bool f39;
        public int f40;
        public float f41;
        public string f42 = "";
        public bool f43;
        public int f44;
        public float f45;
        public string f46 = "";
        public bool f47;
        public int f48;
        public float f49;
        public string f50 = "";
        public bool f51;
        public int f52;
        public float f53;
        public string f54 = "";
        public bool f55;
        public int f56;
        public float f57;
        public string f58 = "";
        public bool f59;
        public int f60;
        public float f61;
        public string f62 = "";
        public bool f63;
        public int f64;
        public float f65;
        public string f66 = "";
        public bool f67;
        public int f68;
        public float f69;
        public string f70 = "";
        public bool f71;
        public int f72;
        public float f73;
        public string f74 = "";
        public bool f75;
        public int f76;
        public float f77;
        public string f78 = "";
        public bool f79;
        public int f80;
        public float f81;
        public string f82 = "";
        public bool f83;
        public int f84;
        public float f85;
        public string f86 = "";
        public bool f87;
        public int f88;
        public float f89;
        public string f90 = "";
        public bool f91;
        public int f92;
        public float f93;
        public string f94 = "";
        public bool f95;
        public int f96;
        public float f97;
        public string f98 = "";
        public bool f99;
        public int f100;
        public float f101;
        public string f102 = "";
        public bool f103;
        public int f104;
        public float f105;
        public string f106 = "";
        public bool f107;
        public int f108;

        [ShowInInspector] public int Backed1
        {
            get => b1;
            set => b1 = value;
        }

        [ShowInInspector] public int Backed2
        {
            get => b2;
            set => b2 = value;
        }

        [ShowInInspector] public int Backed3
        {
            get => b3;
            set => b3 = value;
        }

        [ShowInInspector] public int Backed4
        {
            get => b4;
            set => b4 = value;
        }

        [ShowInInspector] public int Backed5
        {
            get => b5;
            set => b5 = value;
        }

        [ShowInInspector] public int Backed6
        {
            get => b6;
            set => b6 = value;
        }

        [ShowInInspector] public int Backed7
        {
            get => b7;
            set => b7 = value;
        }

        [ShowInInspector] public int Backed8
        {
            get => b8;
            set => b8 = value;
        }

        [ShowInInspector] public int Backed9
        {
            get => b9;
            set => b9 = value;
        }

        [ShowInInspector] public int Backed10
        {
            get => b10;
            set => b10 = value;
        }

        [ShowInInspector] public float Pure1 { get; set; }

        [ShowInInspector] public float Pure2 { get; set; }

        [ShowInInspector] public float Pure3 { get; set; }

        [ShowInInspector] public float Pure4 { get; set; }

        [ShowInInspector] public float Pure5 { get; set; }

        [ShowInInspector] public float Pure6 { get; set; }

        [ShowInInspector] public float Pure7 { get; set; }

        [ShowInInspector] public float Pure8 { get; set; }

        [ShowInInspector] public float Pure9 { get; set; }

        [ShowInInspector] public float Pure10 { get; set; }
    }
}
