using UnityEngine;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// Optional settings of the constants generator (DATA_DICTIONARY 3.8). Without an asset the defaults are used:
    /// the project namespace, <c>GameConstants</c> and <c>Assets/Generated/Nexyl</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "ConstantsConfig", menuName = "Nexyl/Constants Config", order = 1001)]
    public sealed class ConstantsConfig : ScriptableObject
    {
        [Tooltip("Namespace of the generated class. Empty: the project folder name as an identifier.")]
        [SerializeField] private string _namespace = string.Empty;

        [SerializeField] private string _className = ConstantsGenerator.DefaultClassName;

        [Tooltip("Project-relative folder of the generated file.")]
        [SerializeField] private string _outputFolder = ConstantsGenerator.DefaultOutputFolder;

        /// <summary>Namespace of the generated class, or empty for the project default.</summary>
        public string Namespace => _namespace;

        /// <summary>Class name.</summary>
        public string ClassName => _className;

        /// <summary>Project-relative output folder.</summary>
        public string OutputFolder => _outputFolder;
    }
}
