using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>
    /// Test component with a nested serializable class (P07-T04). A condition on a nested member resolves on the nested
    /// instance (its "enabled"), one on the field itself on the root ("showSettings").
    /// </summary>
    public sealed class NestedTestTarget : MonoBehaviour
    {
        public bool showSettings = true;
        [ShowIf(nameof(showSettings))] public NestedSettings settings = new NestedSettings();
        public int after;
    }
}