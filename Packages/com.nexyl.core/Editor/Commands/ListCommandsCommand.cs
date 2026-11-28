using System.Collections.Generic;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary><c>nexyl.core.list_commands</c>: lists every command with its kind and description (FR-AGT-01).</summary>
    internal sealed class ListCommandsCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.core.list_commands";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.ReadOnly;

        public string Description => "Lists every Nexyl command with its identifier, kind and description.";

        public IJsonWritable Execute(CommandContext context) => new CommandList(NexylCommands.Discover().Commands);

        internal sealed class CommandList : IJsonWritable
        {
            private readonly IReadOnlyList<INexylCommand> _commands;

            public CommandList(IReadOnlyList<INexylCommand> commands) => _commands = commands;

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.command-list/1");
                writer.WritePropertyName("commands");
                writer.WriteStartArray();
                for (var i = 0; i < _commands.Count; i++)
                {
                    var command = _commands[i];
                    writer.WriteStartObject();
                    writer.WriteString("id", command.Id);
                    writer.WriteString("kind", command.Kind == CommandKind.Destructive ? "Destructive" : "ReadOnly");
                    writer.WriteString("description", command.Description);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }
        }
    }
}
