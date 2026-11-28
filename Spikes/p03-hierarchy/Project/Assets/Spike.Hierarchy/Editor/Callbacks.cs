// P03-T04 spike (throwaway): both legacy Hierarchy callbacks compiled without -warnaserror, so obsolete warnings show in the log.
using UnityEditor;

namespace Spike.Hierarchy
{
    [InitializeOnLoad]
    internal static class Callbacks
    {
        static Callbacks()
        {
            // hierarchyWindowItemOnGUI (int id): CS0619 on 6000.6.11f1 and 7000.0.0a22 (error-level obsolete).
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += (id, rect) => { };
        }
    }
}
