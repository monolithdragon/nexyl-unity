using UnityEngine;

namespace Nexyl.Inspector.Tests
{
    /// <summary>Wave 2 attributes on the wrong members on purpose: NXL2010 and NXL2011 (P07-T05).</summary>
    public sealed class BrokenWave2Target : MonoBehaviour
    {
        [ValueDropdown("missing")] public int noValues;
        [MinMaxSlider(0f, 1f)] public float notAVector;
        [TypePicker] public int notAReference;
        [PreviewField] public int notAnObject;
    }
}