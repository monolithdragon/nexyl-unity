using Nexyl.Core.Editor.Commands;
using Nexyl.Inspector.Editor.Settings;
using UnityEditor;

namespace Nexyl.Inspector.Editor.Commands
{
    /// <summary>
    /// <c>nexyl.inspector.set_enabled</c>: turns the Nexyl inspector (generated and fallback editors) on or off for this
    /// user (D-058 6.). Argument: <c>enabled</c> (default <c>true</c>). Plans unless <c>confirm=true</c>.
    /// </summary>
    internal sealed class SetEnabledCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.inspector.set_enabled";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Turns the Nexyl inspector on or off for this user (enabled=true|false).";

        public IJsonWritable? Execute(CommandContext context)
        {
            var enabled = context.GetBool("enabled", true);
            if (context.HasErrors)
            {
                return null;
            }

            var settings = InspectorUserSettings.Load(InspectorUserSettings.ProjectRoot());
            var changed = settings.Enabled != enabled;
            if (!context.IsDryRun)
            {
                settings.Enabled = enabled;
                settings.Save(InspectorUserSettings.ProjectRoot());
                ActiveEditorTracker.sharedTracker.ForceRebuild();
            }

            return new Result(enabled, changed);
        }

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly bool _enabled;
            private readonly bool _changed;

            public Result(bool enabled, bool changed)
            {
                _enabled = enabled;
                _changed = changed;
            }

            public string Summarize() => (_changed ? "The Nexyl inspector will be turned " : "The Nexyl inspector stays ") + (_enabled ? "on." : "off.");

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.inspector-enabled/1");
                writer.WriteBool("enabled", _enabled);
                writer.WriteBool("changed", _changed);
                writer.WriteString("settingsFile", InspectorUserSettings.RelativePath);
                writer.WriteEndObject();
            }
        }
    }
}
