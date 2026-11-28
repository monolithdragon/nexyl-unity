using System;
using System.IO;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Setup.Editor
{
    /// <summary>Shared steps of the setup commands: load the profile and plan against the open project.</summary>
    internal static class SetupCommandSupport
    {
        internal const string ProfileArgument = "profile";
        internal const string DefaultProfile = BuiltInProfiles.Prefix + BuiltInProfiles.DefaultId;

        internal static string ProjectRoot() =>
            Directory.GetParent(Application.dataPath)?.FullName ?? Directory.GetCurrentDirectory();

        internal static SetupPlan? Plan(CommandContext context, EditorProject project)
        {
            var reference = context.GetString(ProfileArgument, DefaultProfile) ?? DefaultProfile;
            var profile = Load(reference);
            if (profile == null)
            {
                context.Report(new Diagnostic(SetupDiagnosticCodes.ProfileNotFound, Severity.Error,
                    "No setup profile was found at '" + reference + "'. Pass profile=<asset path of a SetupProfile> or profile=" + DefaultProfile + ".",
                    "index#nxl4001"));
                return null;
            }

            var tokens = SetupTokens.ForProject(Path.GetFileName(project.Root.TrimEnd(Path.DirectorySeparatorChar)));
            var plan = SetupPlanner.Plan(profile, project, tokens, DateTime.UtcNow);
            for (var i = 0; i < plan.Diagnostics.Count; i++)
            {
                context.Report(plan.Diagnostics[i]);
            }

            return plan;
        }

        private static ProfileData? Load(string reference)
        {
            if (BuiltInProfiles.TryGet(reference, out var builtIn))
            {
                return builtIn;
            }

            var asset = AssetDatabase.LoadAssetAtPath<SetupProfile>(reference);
            return asset != null ? asset.ToData() : null;
        }
    }
}
