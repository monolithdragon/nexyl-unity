using System;
using System.IO;
using System.Text.RegularExpressions;
using Nexyl.Core.Diagnostics;
using UnityEditor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace Nexyl.Core.Editor.Paths
{
    /// <summary>
    /// Finds the project-relative root folder of a package (FR-CORE-05, D-028), both when the package is installed
    /// under <c>Packages/</c> (UPM) and when it was imported under <c>Assets/</c> (for example from a .unitypackage).
    /// No package path is hard-coded.
    /// </summary>
    public static class NexylPackagePaths
    {
        /// <summary>GUID of <c>Nexyl.Core.asmdef</c>; fixed in its .meta file and used as the Assets/ fallback marker.</summary>
        public const string CoreMarkerGuid = "9309de825aee45d48f0458c0d0962018";

        /// <summary>Project-relative root of Nexyl Core, for example <c>Packages/com.nexyl.core</c>.</summary>
        /// <exception cref="InvalidOperationException">The root cannot be resolved; the message is the diagnostic.</exception>
        public static string CoreRoot
        {
            get
            {
                if (TryGetPackageRoot(NexylCoreInfo.PackageName, CoreMarkerGuid, out var root, out var diagnostic))
                {
                    return root;
                }

                throw new InvalidOperationException(diagnostic!.ToString());
            }
        }

        /// <summary>
        /// Resolves the project-relative root of a package. First asks the Package Manager; if the package is not a
        /// UPM package (Assets/ install), walks up from a marker asset to the folder whose package.json has this name.
        /// </summary>
        /// <param name="packageName">The package name, for example <c>com.nexyl.core</c>.</param>
        /// <param name="markerGuid">GUID of any asset inside the package (fixed in its .meta file).</param>
        /// <param name="root">The root path with '/' separators, for example <c>Assets/Nexyl/com.nexyl.core</c>.</param>
        /// <param name="diagnostic">NXL0301 when the root cannot be resolved; otherwise null.</param>
        /// <returns>True if resolved.</returns>
        public static bool TryGetPackageRoot(string packageName, string markerGuid, out string root, out Diagnostic? diagnostic)
        {
            var info = PackageInfo.FindForPackageName(packageName);
            if (info != null && !string.IsNullOrEmpty(info.assetPath))
            {
                root = info.assetPath;
                diagnostic = null;
                return true;
            }

            return TryResolveFromMarker(packageName, markerGuid, out root, out diagnostic);
        }

        /// <summary>The Assets/ fallback, separate so that tests can exercise it in a Packages/ install too.</summary>
        internal static bool TryResolveFromMarker(string packageName, string markerGuid, out string root, out Diagnostic? diagnostic)
        {
            var markerPath = AssetDatabase.GUIDToAssetPath(markerGuid);
            if (!string.IsNullOrEmpty(markerPath))
            {
                var folder = Parent(markerPath);
                while (!string.IsNullOrEmpty(folder))
                {
                    var manifest = folder + "/package.json";
                    if (HasPackageName(manifest, packageName))
                    {
                        root = folder;
                        diagnostic = null;
                        return true;
                    }

                    folder = Parent(folder);
                }
            }

            root = string.Empty;
            diagnostic = new Diagnostic(DiagnosticCodes.PackageRootNotFound, Severity.Error,
                "The root folder of package '" + packageName + "' was not found. Reimport the package so that its files and .meta files are complete.",
                "paths#nxl0301");
            return false;
        }

        private static bool HasPackageName(string projectRelativeManifest, string packageName)
        {
            // Path.GetFullPath maps project-relative Packages/ and Assets/ paths to their physical location in the editor.
            var fullPath = Path.GetFullPath(projectRelativeManifest);
            if (!File.Exists(fullPath))
            {
                return false;
            }

            var json = File.ReadAllText(fullPath);
            var match = Regex.Match(json, "\"name\"\\s*:\\s*\"([^\"]+)\"");
            return match.Success && string.Equals(match.Groups[1].Value, packageName, StringComparison.Ordinal);
        }

        private static string Parent(string path)
        {
            var index = path.LastIndexOf('/');
            return index > 0 ? path.Substring(0, index) : string.Empty;
        }
    }
}
