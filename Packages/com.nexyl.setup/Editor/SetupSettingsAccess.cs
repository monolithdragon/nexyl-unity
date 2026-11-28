using System;
using UnityEditor;
using UnityEditor.Build;

namespace Nexyl.Setup.Editor
{
    /// <summary>Reads, validates and writes the supported settings of <see cref="SetupSettingKeys"/> (allowlist, D-019).</summary>
    internal static class SetupSettingsAccess
    {
        public static bool TryGet(string key, out string value)
        {
            switch (key)
            {
                case SetupSettingKeys.EnterPlayModeOptionsEnabled:
                    value = Bool(EditorSettings.enterPlayModeOptionsEnabled);
                    return true;
                case SetupSettingKeys.DisableDomainReload:
                    value = Bool((EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0);
                    return true;
                case SetupSettingKeys.DisableSceneReload:
                    value = Bool((EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableSceneReload) != 0);
                    return true;
                case SetupSettingKeys.SerializationMode:
                    value = EditorSettings.serializationMode.ToString();
                    return true;
                case SetupSettingKeys.LineEndingsForNewScripts:
                    value = EditorSettings.lineEndingsForNewScripts.ToString();
                    return true;
                case SetupSettingKeys.CompanyName:
                    value = PlayerSettings.companyName;
                    return true;
                case SetupSettingKeys.ProductName:
                    value = PlayerSettings.productName;
                    return true;
                case SetupSettingKeys.StandaloneScriptingBackend:
                    value = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone).ToString();
                    return true;
                default:
                    value = string.Empty;
                    return false;
            }
        }

        public static bool TryNormalize(string key, string value, out string normalized)
        {
            switch (key)
            {
                case SetupSettingKeys.EnterPlayModeOptionsEnabled:
                case SetupSettingKeys.DisableDomainReload:
                case SetupSettingKeys.DisableSceneReload:
                    normalized = value.Trim().ToLowerInvariant();
                    return normalized == "true" || normalized == "false";
                case SetupSettingKeys.SerializationMode:
                    return TryEnum<SerializationMode>(value, out normalized);
                case SetupSettingKeys.LineEndingsForNewScripts:
                    return TryEnum<LineEndingsMode>(value, out normalized);
                case SetupSettingKeys.StandaloneScriptingBackend:
                    return TryEnum<ScriptingImplementation>(value, out normalized);
                case SetupSettingKeys.CompanyName:
                case SetupSettingKeys.ProductName:
                    normalized = value.Trim();
                    return normalized.Length > 0;
                default:
                    normalized = value;
                    return false;
            }
        }

        public static void Set(string key, string value)
        {
            switch (key)
            {
                case SetupSettingKeys.EnterPlayModeOptionsEnabled:
                    EditorSettings.enterPlayModeOptionsEnabled = value == "true";
                    break;
                case SetupSettingKeys.DisableDomainReload:
                    EditorSettings.enterPlayModeOptions = Flag(EnterPlayModeOptions.DisableDomainReload, value == "true");
                    break;
                case SetupSettingKeys.DisableSceneReload:
                    EditorSettings.enterPlayModeOptions = Flag(EnterPlayModeOptions.DisableSceneReload, value == "true");
                    break;
                case SetupSettingKeys.SerializationMode:
                    EditorSettings.serializationMode = (SerializationMode)Enum.Parse(typeof(SerializationMode), value);
                    break;
                case SetupSettingKeys.LineEndingsForNewScripts:
                    EditorSettings.lineEndingsForNewScripts = (LineEndingsMode)Enum.Parse(typeof(LineEndingsMode), value);
                    break;
                case SetupSettingKeys.CompanyName:
                    PlayerSettings.companyName = value;
                    break;
                case SetupSettingKeys.ProductName:
                    PlayerSettings.productName = value;
                    break;
                case SetupSettingKeys.StandaloneScriptingBackend:
                    PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,
                        (ScriptingImplementation)Enum.Parse(typeof(ScriptingImplementation), value));
                    break;
                default:
                    throw new ArgumentException("Unsupported setting '" + key + "'.", nameof(key));
            }
        }

        private static EnterPlayModeOptions Flag(EnterPlayModeOptions flag, bool on) =>
            on ? EditorSettings.enterPlayModeOptions | flag : EditorSettings.enterPlayModeOptions & ~flag;

        private static string Bool(bool value) => value ? "true" : "false";

        private static bool TryEnum<T>(string value, out string normalized) where T : struct
        {
            // Only defined member names are accepted; numbers are not (Enum.TryParse would accept "7").
            foreach (var name in Enum.GetNames(typeof(T)))
            {
                if (string.Equals(name, value.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    normalized = name;
                    return true;
                }
            }

            normalized = value;
            return false;
        }
    }
}
