using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Nexyl.Sandbox.Editor
{
    /// <summary>
    /// Batchmode build entry point for the IL2CPP smoke test (P02 criterion 5):
    /// -executeMethod Nexyl.Sandbox.Editor.SandboxBuild.BuildWin64Il2Cpp -nexylBuildOutput &lt;path to .exe&gt;
    /// Throws on failure, so Unity exits with a non-zero code.
    /// </summary>
    internal static class SandboxBuild
    {
        private const string OutputArgument = "-nexylBuildOutput";
        private const string CleanArgument = "-nexylCleanBuild";

        public static void BuildWin64Il2Cpp()
        {
            var output = ArgumentValue(OutputArgument);
            if (string.IsNullOrEmpty(output))
            {
                throw new ArgumentException("Pass " + OutputArgument + " <path to .exe>.");
            }

            SandboxSetup.Apply();
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { SandboxSetup.MainScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = HasArgument(CleanArgument) ? BuildOptions.CleanBuildCache : BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            foreach (var step in report.steps)
            {
                foreach (var message in step.messages)
                {
                    if (message.type != LogType.Log)
                    {
                        Debug.Log("[Nexyl.Sandbox] Build " + message.type + " in step '" + step.name + "': " + message.content);
                    }
                }
            }

            Debug.Log("[Nexyl.Sandbox] Build result=" + summary.result + " errors=" + summary.totalErrors
                + " warnings=" + summary.totalWarnings + " seconds=" + summary.totalTime.TotalSeconds.ToString("F1")
                + " size=" + summary.totalSize + " output=" + Path.GetFileName(output));
            if (summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("IL2CPP build failed: " + summary.result);
            }
        }

        private static bool HasArgument(string name) => Array.IndexOf(Environment.GetCommandLineArgs(), name) >= 0;

        private static string? ArgumentValue(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.Ordinal))
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
