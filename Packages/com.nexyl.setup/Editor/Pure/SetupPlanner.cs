using System;
using System.Collections.Generic;
using System.Text;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.IO;
using Nexyl.Core.Hashing;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// Compares a profile with the project and plans the changes (ARCHITECTURE.md 7.4, FR-SET-02, FR-SET-03).
    /// The planner only reads. A second plan after a successful apply contains no actions (idempotence).
    /// </summary>
    public static class SetupPlanner
    {
        /// <summary>Script created next to every planned assembly definition, so that Unity compiles the assembly.</summary>
        public const string AnchorFile = "AssemblyInfo.cs";

        private const string AnchorContent =
            "// Created by Nexyl Setup so that this assembly definition has a script and Unity compiles it.\n" +
            "// Add assembly attributes here, for example [assembly: InternalsVisibleTo(\"MyGame.Tests\")].\n";

        /// <summary>Plans the changes that bring the project to the profile.</summary>
        /// <param name="profile">The profile.</param>
        /// <param name="state">Read access to the project.</param>
        /// <param name="tokens">Token values, for example <c>PROJECT_NAMESPACE</c>; see <see cref="SetupTokens"/>.</param>
        /// <param name="createdUtc">Plan time.</param>
        /// <returns>The plan; its diagnostics explain skipped or rejected entries.</returns>
        public static SetupPlan Plan(ProfileData profile, IProjectState state, IReadOnlyDictionary<string, string> tokens, DateTime createdUtc)
        {
            var actions = new List<SetupAction>();
            var diagnostics = new List<Diagnostic>();
            var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (profile.SchemaVersion > ProfileData.CurrentSchemaVersion || profile.SchemaVersion < 1)
            {
                diagnostics.Add(new Diagnostic(SetupDiagnosticCodes.UnsupportedSchemaVersion, Severity.Error,
                    "Profile '" + profile.ProfileId + "' has schema version " + profile.SchemaVersion + ", but this package reads version " +
                    ProfileData.CurrentSchemaVersion + ". Update Nexyl Setup or recreate the profile.",
                    "index#nxl4004"));
                return new SetupPlan(profile.ProfileId, createdUtc, actions, diagnostics);
            }

            for (var i = 0; i < profile.Folders.Count; i++)
            {
                var folder = Normalize(SetupTokens.Apply(profile.Folders[i], tokens));
                if (Accept(state, folder, targets, diagnostics) && !state.FolderExists(folder))
                {
                    AddFolderChain(state, folder, actions, targets);
                }
            }

            for (var i = 0; i < profile.Assemblies.Count; i++)
            {
                var assembly = profile.Assemblies[i];
                var name = SetupTokens.Apply(assembly.Name, tokens);
                var folder = Normalize(SetupTokens.Apply(assembly.Folder, tokens));
                var target = folder.Length == 0 ? name + ".asmdef" : folder + "/" + name + ".asmdef";
                var content = AsmdefText.Create(name, SetupTokens.Apply(assembly.RootNamespace, tokens), References(assembly, tokens), assembly.IsEditor);
                PlanFile(state, target, content, FileWriteMode.CreateIfMissing, ActionKind.CreateAssembly, actions, targets, diagnostics);

                // Unity warns about an asmdef without scripts ("will not be compiled"), so add an anchor script (D-015).
                var anchor = folder.Length == 0 ? AnchorFile : folder + "/" + AnchorFile;
                PlanFile(state, anchor, AnchorContent, FileWriteMode.CreateIfMissing, ActionKind.CreateFile, actions, targets, diagnostics);
            }

            for (var i = 0; i < profile.Files.Count; i++)
            {
                var file = profile.Files[i];
                var target = Normalize(SetupTokens.Apply(file.Target, tokens));
                var content = NormalizeText(SetupTokens.Apply(file.Content, tokens));
                PlanFile(state, target, content, file.Mode, ActionKind.CreateFile, actions, targets, diagnostics);
            }

            for (var i = 0; i < profile.Settings.Count; i++)
            {
                PlanSetting(state, profile.Settings[i], actions, targets, diagnostics);
            }

            if (profile.Packages.Count > 0)
            {
                diagnostics.Add(new Diagnostic(SetupDiagnosticCodes.PackagesNotSupported, Severity.Warning,
                    "Profile '" + profile.ProfileId + "' lists " + profile.Packages.Count +
                    " packages, which this build does not add. Add them with the Package Manager.",
                    "index#nxl4007"));
            }

            return new SetupPlan(profile.ProfileId, createdUtc, actions, diagnostics);
        }

        /// <summary>Returns the hash summary used for file contents in a plan, for example <c>fnv1a64:0123…</c>.</summary>
        /// <param name="content">The content.</param>
        /// <returns>The summary.</returns>
        public static string HashOf(string content) => "fnv1a64:" + StableHash.ToHex(StableHash.Fnv1a64(content));

        private static void PlanFile(IProjectState state, string target, string content, FileWriteMode mode, ActionKind createKind,
            List<SetupAction> actions, HashSet<string> targets, List<Diagnostic> diagnostics)
        {
            if (!Accept(state, target, targets, diagnostics))
            {
                return;
            }

            var current = state.ReadFile(target);
            if (current == null)
            {
                var slash = target.LastIndexOf('/');
                if (slash > 0)
                {
                    var folder = target.Substring(0, slash);
                    if (!state.FolderExists(folder))
                    {
                        AddFolderChain(state, folder, actions, targets);
                    }
                }

                actions.Add(new SetupAction(createKind, target, null, HashOf(content), ActionRisk.Low, content));
                return;
            }

            if (string.Equals(NormalizeText(current), content, StringComparison.Ordinal))
            {
                return;
            }

            if (mode == FileWriteMode.CreateIfMissing)
            {
                diagnostics.Add(new Diagnostic(SetupDiagnosticCodes.ExistingFileKept, Severity.Info,
                    "'" + target + "' exists with different content and is kept. Set the profile entry to Overwrite to replace it.",
                    "index#nxl4008", new DiagnosticLocation(assetPath: target)));
                return;
            }

            actions.Add(new SetupAction(ActionKind.ModifyFile, target, HashOf(current), HashOf(content), ActionRisk.High, content));
        }

        private static void PlanSetting(IProjectState state, SettingSpec setting, List<SetupAction> actions,
            HashSet<string> targets, List<Diagnostic> diagnostics)
        {
            if (!state.TryGetSetting(setting.Key, out var current))
            {
                diagnostics.Add(new Diagnostic(SetupDiagnosticCodes.UnsupportedSetting, Severity.Error,
                    "The setting '" + setting.Key + "' is not supported. Use a key from the supported settings list.",
                    "index#nxl4002"));
                return;
            }

            if (!state.TryNormalizeSetting(setting.Key, setting.Value, out var normalized))
            {
                diagnostics.Add(new Diagnostic(SetupDiagnosticCodes.InvalidSettingValue, Severity.Error,
                    "The value '" + setting.Value + "' is not valid for the setting '" + setting.Key + "'. Use a value from the supported settings list.",
                    "index#nxl4003"));
                return;
            }

            if (!targets.Add("setting:" + setting.Key))
            {
                diagnostics.Add(Duplicate(setting.Key));
                return;
            }

            if (!string.Equals(current, normalized, StringComparison.Ordinal))
            {
                actions.Add(new SetupAction(ActionKind.ModifySetting, setting.Key, current, normalized, ActionRisk.Medium, normalized));
            }
        }

        private static bool Accept(IProjectState state, string path, HashSet<string> targets, List<Diagnostic> diagnostics)
        {
            if (!ProjectPaths.TryResolve(state.Root, path, out _, out var pathDiagnostic))
            {
                if (pathDiagnostic != null)
                {
                    diagnostics.Add(pathDiagnostic);
                }

                return false;
            }

            if (!targets.Add(path))
            {
                diagnostics.Add(Duplicate(path));
                return false;
            }

            return true;
        }

        private static void AddFolderChain(IProjectState state, string folder, List<SetupAction> actions, HashSet<string> targets)
        {
            // Plan missing parents first, so the plan reads top-down and rollback removes them in reverse.
            var parts = folder.Split('/');
            var builder = new StringBuilder(folder.Length);
            for (var i = 0; i < parts.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append('/');
                }

                builder.Append(parts[i]);
                var path = builder.ToString();
                var key = "folder:" + path;
                if (!state.FolderExists(path) && targets.Add(key))
                {
                    actions.Add(new SetupAction(ActionKind.CreateFolder, path, null, "folder", ActionRisk.Low, string.Empty));
                }
            }
        }

        private static IReadOnlyList<string> References(AssemblySpec assembly, IReadOnlyDictionary<string, string> tokens)
        {
            var result = new string[assembly.References.Count];
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = SetupTokens.Apply(assembly.References[i], tokens);
            }

            return result;
        }

        private static Diagnostic Duplicate(string target) =>
            new Diagnostic(SetupDiagnosticCodes.DuplicateTarget, Severity.Error,
                "The profile writes '" + target + "' more than once. Keep one entry for each target.",
                "index#nxl4006");

        private static string Normalize(string path) => path.Replace('\\', '/').Trim().TrimEnd('/');

        private static string NormalizeText(string text) => text.Replace("\r\n", "\n");
    }
}
