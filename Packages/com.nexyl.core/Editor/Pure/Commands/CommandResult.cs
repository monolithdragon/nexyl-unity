using System;
using System.Collections.Generic;
using System.Globalization;
using Nexyl.Core.Diagnostics;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>The result envelope of a command run, serialized as <c>nexyl.command-result/1</c> (DATA_DICTIONARY 3.3).</summary>
    public sealed class CommandResult : IJsonWritable
    {
        /// <summary>Schema identifier of the JSON envelope.</summary>
        public const string Schema = "nexyl.command-result/1";

        /// <summary>Creates a result.</summary>
        /// <param name="command">The command identifier.</param>
        /// <param name="runId">The run identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="dryRun">True when only a plan was made.</param>
        /// <param name="startedUtc">Start time in UTC.</param>
        /// <param name="durationMs">Duration in milliseconds.</param>
        /// <param name="data">Command-specific data, or null.</param>
        /// <param name="diagnostics">The diagnostics.</param>
        public CommandResult(string command, string runId, CommandStatus status, bool dryRun, DateTime startedUtc,
            long durationMs, IJsonWritable? data, IReadOnlyList<Diagnostic> diagnostics)
        {
            Command = command;
            RunId = runId;
            Status = status;
            DryRun = dryRun;
            StartedUtc = startedUtc.Kind == DateTimeKind.Utc ? startedUtc : startedUtc.ToUniversalTime();
            DurationMs = durationMs < 0 ? 0 : durationMs;
            Data = data;
            Diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
        }

        /// <summary>The command identifier.</summary>
        public string Command { get; }

        /// <summary>The run identifier.</summary>
        public string RunId { get; }

        /// <summary>The status.</summary>
        public CommandStatus Status { get; }

        /// <summary>True when only a plan was made.</summary>
        public bool DryRun { get; }

        /// <summary>Start time in UTC.</summary>
        public DateTime StartedUtc { get; }

        /// <summary>Duration in milliseconds.</summary>
        public long DurationMs { get; }

        /// <summary>Command-specific data, or null.</summary>
        public IJsonWritable? Data { get; }

        /// <summary>The diagnostics.</summary>
        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        /// <summary>True for <see cref="CommandStatus.Succeeded"/> and <see cref="CommandStatus.PlannedOnly"/>.</summary>
        public bool IsSuccess => Status == CommandStatus.Succeeded || Status == CommandStatus.PlannedOnly;

        /// <summary>Serializes the envelope.</summary>
        /// <returns>Compact JSON.</returns>
        public string ToJson()
        {
            var writer = new JsonWriter();
            WriteJson(writer);
            return writer.ToString();
        }

        /// <inheritdoc />
        public void WriteJson(JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString("schema", Schema);
            writer.WriteString("command", Command);
            writer.WriteString("runId", RunId);
            writer.WriteString("status", StatusName(Status));
            writer.WriteBool("dryRun", DryRun);
            writer.WriteString("startedUtc", StartedUtc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
            writer.WriteNumber("durationMs", DurationMs);
            writer.WritePropertyName("data");
            if (Data == null)
            {
                writer.WriteNull();
            }
            else
            {
                Data.WriteJson(writer);
            }

            writer.WritePropertyName("diagnostics");
            writer.WriteStartArray();
            for (var i = 0; i < Diagnostics.Count; i++)
            {
                WriteDiagnostic(writer, Diagnostics[i]);
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        /// <summary>Returns the JSON name of a status, for example <c>PlannedOnly</c>.</summary>
        /// <param name="status">The status.</param>
        /// <returns>The name.</returns>
        public static string StatusName(CommandStatus status)
        {
            switch (status)
            {
                case CommandStatus.Succeeded: return "Succeeded";
                case CommandStatus.Failed: return "Failed";
                case CommandStatus.PlannedOnly: return "PlannedOnly";
                case CommandStatus.Cancelled: return "Cancelled";
                default: return status.ToString();
            }
        }

        private static void WriteDiagnostic(JsonWriter writer, Diagnostic diagnostic)
        {
            writer.WriteStartObject();
            writer.WriteString("code", diagnostic.Code);
            writer.WriteString("severity", diagnostic.Severity.ToString());
            writer.WriteString("message", diagnostic.Message);
            writer.WriteString("helpAnchor", diagnostic.HelpAnchor);
            var location = diagnostic.Location;
            if (location != null && !location.IsEmpty)
            {
                writer.WritePropertyName("location");
                writer.WriteStartObject();
                WriteOptional(writer, "assetPath", location.AssetPath);
                WriteOptional(writer, "assetGuid", location.AssetGuid);
                WriteOptional(writer, "objectPath", location.ObjectPath);
                WriteOptional(writer, "propertyPath", location.PropertyPath);
                WriteOptional(writer, "file", location.File);
                if (location.Line > 0)
                {
                    writer.WriteNumber("line", location.Line);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndObject();
        }

        private static void WriteOptional(JsonWriter writer, string name, string? value)
        {
            if (value != null)
            {
                writer.WriteString(name, value);
            }
        }
    }
}
