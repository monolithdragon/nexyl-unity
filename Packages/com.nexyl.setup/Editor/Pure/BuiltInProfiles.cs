using System;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// Profiles that ship with the package. <c>profile=builtin:default</c> selects <see cref="Default"/>, so an empty
    /// project can be set up without creating a profile asset first.
    /// </summary>
    public static class BuiltInProfiles
    {
        /// <summary>Prefix of built-in profile references.</summary>
        public const string Prefix = "builtin:";

        /// <summary>Identifier of the default profile.</summary>
        public const string DefaultId = "default";

        /// <summary>Returns a built-in profile by reference, for example <c>builtin:default</c>.</summary>
        /// <param name="reference">The reference.</param>
        /// <param name="profile">The profile, or null.</param>
        /// <returns>True when the reference names a built-in profile.</returns>
        public static bool TryGet(string reference, out ProfileData? profile)
        {
            if (string.Equals(reference, Prefix + DefaultId, StringComparison.Ordinal))
            {
                profile = Default();
                return true;
            }

            profile = null;
            return false;
        }

        /// <summary>
        /// The default Nexyl project layout: project folders, a runtime and an editor assembly definition, git and
        /// editor configuration files, and the settings Nexyl relies on (no domain reload, D-011).
        /// </summary>
        /// <returns>The profile.</returns>
        public static ProfileData Default() =>
            new ProfileData(
                ProfileData.CurrentSchemaVersion,
                DefaultId,
                "Nexyl default project",
                folders: new[]
                {
                    "Assets/_Project/Art",
                    "Assets/_Project/Audio",
                    "Assets/_Project/Prefabs",
                    "Assets/_Project/Scenes",
                    "Assets/_Project/Settings",
                    "Assets/_Project/Scripts/Runtime",
                    "Assets/_Project/Scripts/Editor",
                },
                files: new[]
                {
                    new FileSpec(".gitignore", GitIgnore),
                    new FileSpec(".gitattributes", GitAttributes),
                    new FileSpec(".editorconfig", EditorConfig),
                },
                assemblies: new[]
                {
                    new AssemblySpec("{{PROJECT_NAMESPACE}}", "{{PROJECT_NAMESPACE}}", "Assets/_Project/Scripts/Runtime"),
                    new AssemblySpec("{{PROJECT_NAMESPACE}}.Editor", "{{PROJECT_NAMESPACE}}.Editor", "Assets/_Project/Scripts/Editor",
                        new[] { "{{PROJECT_NAMESPACE}}" }, isEditor: true),
                },
                settings: new[]
                {
                    new SettingSpec(SetupSettingKeys.EnterPlayModeOptionsEnabled, "true"),
                    new SettingSpec(SetupSettingKeys.DisableDomainReload, "true"),
                    new SettingSpec(SetupSettingKeys.SerializationMode, "ForceText"),
                    new SettingSpec(SetupSettingKeys.LineEndingsForNewScripts, "Unix"),
                });

        private const string GitIgnore =
            "# Unity\n" +
            "/[Ll]ibrary/\n" +
            "/[Tt]emp/\n" +
            "/[Oo]bj/\n" +
            "/[Bb]uild/\n" +
            "/[Bb]uilds/\n" +
            "/[Ll]ogs/\n" +
            "/[Uu]ser[Ss]ettings/\n" +
            "/[Mm]emoryCaptures/\n" +
            "/[Rr]ecordings/\n" +
            "\n" +
            "# IDE\n" +
            ".vs/\n" +
            ".idea/\n" +
            "*.csproj\n" +
            "*.sln\n" +
            "*.slnx\n" +
            "*.user\n" +
            "*.pidb\n" +
            "*.pdb\n" +
            "*.mdb\n" +
            "\n" +
            "# OS\n" +
            ".DS_Store\n" +
            "Thumbs.db\n";

        private const string GitAttributes =
            "* text=auto eol=lf\n" +
            "*.cs diff=csharp\n" +
            "*.unity merge=unityyamlmerge eol=lf\n" +
            "*.prefab merge=unityyamlmerge eol=lf\n" +
            "*.asset merge=unityyamlmerge eol=lf\n" +
            "*.meta eol=lf\n" +
            "*.png binary\n" +
            "*.jpg binary\n" +
            "*.psd binary\n" +
            "*.wav binary\n" +
            "*.mp3 binary\n" +
            "*.ogg binary\n" +
            "*.fbx binary\n" +
            "*.dll binary\n";

        private const string EditorConfig =
            "root = true\n" +
            "\n" +
            "[*]\n" +
            "charset = utf-8\n" +
            "end_of_line = lf\n" +
            "insert_final_newline = true\n" +
            "trim_trailing_whitespace = true\n" +
            "\n" +
            "[*.cs]\n" +
            "indent_style = space\n" +
            "indent_size = 4\n";
    }
}
