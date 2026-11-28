using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;

namespace Nexyl.Sandbox.Editor.Tests
{
    /// <summary>Guards the sandbox rules: domain reload stays disabled (D-011), IL2CPP and the expected API compatibility level.</summary>
    internal sealed class SandboxSettingsTests
    {
        [Test]
        public void EnterPlayModeOptions_DomainReload_IsDisabled()
        {
            Assert.That(EditorSettings.enterPlayModeOptionsEnabled, Is.True);
            Assert.That(EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload,
                Is.EqualTo(EnterPlayModeOptions.DisableDomainReload));
        }

        [Test]
        public void StandaloneScriptingBackend_IsIl2Cpp()
        {
            Assert.That(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone),
                Is.EqualTo(ScriptingImplementation.IL2CPP));
        }

        [Test]
        public void StandaloneApiCompatibility_IsExpectedForUnityVersion()
        {
            // Unity 7 migrates projects to ApiCompatibilityLevel.NET (KNOWN_ISSUES K-11); 6.x keeps .NET Standard 2.1.
            Assert.That(PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone),
                Is.EqualTo(SandboxSetup.ExpectedApiCompatibility));
        }
    }
}
