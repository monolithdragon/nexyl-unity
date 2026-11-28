namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// The project settings a profile may change (allowlist, D-019). Values are text; booleans are <c>true</c> or
    /// <c>false</c>, enumerations use the Unity enum member name.
    /// </summary>
    public static class SetupSettingKeys
    {
        /// <summary><c>EditorSettings.enterPlayModeOptionsEnabled</c>: <c>true</c> or <c>false</c>.</summary>
        public const string EnterPlayModeOptionsEnabled = "editor.enter_play_mode_options_enabled";

        /// <summary>The <c>DisableDomainReload</c> flag of <c>EditorSettings.enterPlayModeOptions</c>: <c>true</c> or <c>false</c>.</summary>
        public const string DisableDomainReload = "editor.disable_domain_reload";

        /// <summary>The <c>DisableSceneReload</c> flag of <c>EditorSettings.enterPlayModeOptions</c>: <c>true</c> or <c>false</c>.</summary>
        public const string DisableSceneReload = "editor.disable_scene_reload";

        /// <summary><c>EditorSettings.serializationMode</c>: <c>ForceText</c>, <c>ForceBinary</c> or <c>Mixed</c>.</summary>
        public const string SerializationMode = "editor.serialization_mode";

        /// <summary><c>EditorSettings.lineEndingsForNewScripts</c>: <c>OSNative</c>, <c>Unix</c> or <c>Windows</c>.</summary>
        public const string LineEndingsForNewScripts = "editor.line_endings_for_new_scripts";

        /// <summary><c>PlayerSettings.companyName</c>: any text.</summary>
        public const string CompanyName = "player.company_name";

        /// <summary><c>PlayerSettings.productName</c>: any text.</summary>
        public const string ProductName = "player.product_name";

        /// <summary>Standalone scripting backend: <c>Mono2x</c> or <c>IL2CPP</c>.</summary>
        public const string StandaloneScriptingBackend = "player.standalone_scripting_backend";
    }
}
