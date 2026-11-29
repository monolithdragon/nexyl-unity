using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Test component with invalid expressions on purpose: NXL2008 and NXL2009, nothing hidden (P07-T02, D-062 6.).</summary>
    public sealed class BrokenExpressionTarget : MonoBehaviour
    {
        public int hp;
        public GameObject? prefab;

        [ShowIf("@hp +")] public int syntax;
        [HideIf("@missing")] public int unknown;
        [DisableIf("@hp == 'x'")] public int mismatch;
        [ShowIf("@prefab.name == 'x'")] public int throughUnityObject;
    }
}
