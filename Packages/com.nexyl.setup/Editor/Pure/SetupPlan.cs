using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;

namespace Nexyl.Setup.Editor
{
    /// <summary>The planned changes of one profile (DATA_DICTIONARY 3.5), serialized as <c>nexyl.setup-plan/1</c>.</summary>
    public sealed class SetupPlan : IJsonWritable, IPlanSummary
    {
        /// <summary>Schema identifier of the JSON form.</summary>
        public const string Schema = "nexyl.setup-plan/1";

        /// <summary>Creates a plan.</summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="createdUtc">Plan time.</param>
        /// <param name="actions">The actions in execution order.</param>
        /// <param name="diagnostics">Diagnostics of the planning.</param>
        public SetupPlan(string profileId, DateTime createdUtc, IReadOnlyList<SetupAction> actions, IReadOnlyList<Diagnostic> diagnostics)
        {
            ProfileId = profileId;
            CreatedUtc = createdUtc;
            Actions = actions;
            Diagnostics = diagnostics;
        }

        /// <summary>The profile identifier.</summary>
        public string ProfileId { get; }

        /// <summary>Plan time.</summary>
        public DateTime CreatedUtc { get; }

        /// <summary>The actions in execution order; empty when the project already matches the profile.</summary>
        public IReadOnlyList<SetupAction> Actions { get; }

        /// <summary>Diagnostics of the planning.</summary>
        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        /// <summary>True when an error diagnostic prevents applying the plan.</summary>
        public bool HasErrors
        {
            get
            {
                for (var i = 0; i < Diagnostics.Count; i++)
                {
                    if (Diagnostics[i].Severity == Severity.Error)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <inheritdoc />
        public string Summarize()
        {
            if (Actions.Count == 0)
            {
                return "The project already matches profile '" + ProfileId + "'. Nothing to do.";
            }

            var builder = new StringBuilder();
            builder.Append(Actions.Count.ToString(CultureInfo.InvariantCulture)).Append(" changes for profile '").Append(ProfileId).Append("':\n");
            const int Shown = 25;
            for (var i = 0; i < Actions.Count && i < Shown; i++)
            {
                builder.Append("- ").Append(Actions[i].Kind).Append(' ').Append(Actions[i].Target).Append('\n');
            }

            if (Actions.Count > Shown)
            {
                builder.Append("... and ").Append((Actions.Count - Shown).ToString(CultureInfo.InvariantCulture)).Append(" more.\n");
            }

            builder.Append("A backup of every replaced file goes to Library/Nexyl/Setup/Backups/.");
            return builder.ToString();
        }

        /// <inheritdoc />
        public void WriteJson(JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString("schema", Schema);
            writer.WriteString("profileId", ProfileId);
            writer.WriteString("createdUtc", CreatedUtc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
            writer.WriteNumber("actionCount", Actions.Count);
            writer.WritePropertyName("actions");
            writer.WriteStartArray();
            for (var i = 0; i < Actions.Count; i++)
            {
                var action = Actions[i];
                writer.WriteStartObject();
                writer.WriteString("kind", action.Kind.ToString());
                writer.WriteString("target", action.Target);
                writer.WriteString("risk", action.Risk.ToString());
                writer.WriteString("before", action.Before);
                writer.WriteString("after", action.After);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }
    }
}
