using System.Collections.Generic;
using Nexyl.Core.Editor.Commands;

namespace Nexyl.Workflow.Editor
{
    /// <summary><c>nexyl.workflow.list_scenes</c> (FR-WF-03): build scenes first, then the other scenes under <c>Assets/</c>.</summary>
    internal sealed class ListScenesCommand : INexylCommand
    {
        public string Id => "nexyl.workflow.list_scenes";

        public CommandKind Kind => CommandKind.ReadOnly;

        public string Description => "Lists the scenes: enabled build scenes by build index, then every other scene under Assets/.";

        public IJsonWritable Execute(CommandContext context) =>
            new Result(SceneList.Filter(ProjectData.AllScenes(), context.GetString("filter", null)));

        private sealed class Result : IJsonWritable
        {
            private readonly List<SceneEntry> _scenes;

            public Result(List<SceneEntry> scenes) => _scenes = scenes;

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.workflow-scenes/1");
                writer.WritePropertyName("scenes");
                writer.WriteStartArray();
                foreach (var scene in _scenes)
                {
                    writer.WriteStartObject();
                    writer.WriteString("name", scene.Name);
                    writer.WriteString("path", scene.Path);
                    writer.WriteNumber("buildIndex", scene.BuildIndex);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }
        }
    }
}
