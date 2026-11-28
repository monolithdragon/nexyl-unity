using System;

namespace Nexyl.Setup.Editor
{
    /// <summary>A project setting of a profile, from the supported list (<c>Documentation~/index.md</c>).</summary>
    public sealed class SettingSpec
    {
        /// <summary>Creates a setting entry.</summary>
        /// <param name="key">Supported setting key, for example <c>editor.enter_play_mode_options</c>.</param>
        /// <param name="value">The value as text.</param>
        public SettingSpec(string key, string value)
        {
            Key = key ?? throw new ArgumentNullException(nameof(key));
            Value = value ?? string.Empty;
        }

        /// <summary>The setting key.</summary>
        public string Key { get; }

        /// <summary>The value as text.</summary>
        public string Value { get; }
    }
}
