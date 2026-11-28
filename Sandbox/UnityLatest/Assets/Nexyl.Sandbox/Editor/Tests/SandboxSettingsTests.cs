using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;

namespace Nexyl.Sandbox.Editor.Tests
{
    /// <summary>Guards the sandbox rules: domain reload stays disabled (D-011), IL2CPP and .NET Standard 2.1.</summary>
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
        public void StandaloneApiCompatibility_IsNetStandard()
        {
            Assert.That(PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone),
                Is.EqualTo(ApiCompatibilityLevel.NET_Standard));
        }
    }
}
