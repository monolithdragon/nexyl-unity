using System;
using Nexyl.Serialization.Generated;
using UnityEngine;

namespace Nexyl.Sandbox.GeneratorSmoke
{
    /// <summary>
    /// IL2CPP smoke test (P02 criterion 5): in a player started with -nexylSmoke, calls the generated code,
    /// prints the NEXYL_SMOKE_OK marker to the player log and quits. Does nothing otherwise, so the editor
    /// Console stays clean.
    /// </summary>
    internal static class GeneratorSmokeProbe
    {
        internal const string Argument = "-nexylSmoke";
        internal const string Marker = "NEXYL_SMOKE_OK";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Run()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), Argument) < 0)
            {
                return;
            }

            var backend = Application.isEditor ? "Editor" : (IsIl2Cpp() ? "IL2CPP" : "Mono");
            Debug.Log(Marker + " backend=" + backend + " assembly=" + NexylGeneratedInfo.AssemblyName + " hello=\"" + NexylGeneratedInfo.Hello() + "\"");
            Application.Quit(0);
        }

        private static bool IsIl2Cpp()
        {
#if ENABLE_IL2CPP
            return true;
#else
            return false;
#endif
        }
    }
}
