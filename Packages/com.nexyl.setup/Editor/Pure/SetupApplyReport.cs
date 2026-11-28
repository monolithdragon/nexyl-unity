using System.Collections.Generic;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;

namespace Nexyl.Setup.Editor
{
    /// <summary>Outcome of <see cref="SetupApplier.Apply"/>, serialized as <c>nexyl.setup-apply/1</c>.</summary>
    public sealed class SetupApplyReport : IJsonWritable
    {
        /// <summary>Creates a report.</summary>
        /// <param name="plan">The applied plan.</param>
        /// <param name="applied">Number of applied actions (0 after a rollback).</param>
        /// <param name="rolledBack">Number of actions undone by a rollback.</param>
        /// <param name="diagnostics">Diagnostics of the apply step.</param>
        public SetupApplyReport(SetupPlan plan, int applied, int rolledBack, IReadOnlyList<Diagnostic> diagnostics)
        {
            Plan = plan;
            Applied = applied;
            RolledBack = rolledBack;
            Diagnostics = diagnostics;
        }

        /// <summary>The applied plan.</summary>
        public SetupPlan Plan { get; }

        /// <summary>Number of applied actions.</summary>
        public int Applied { get; }

        /// <summary>Number of actions undone by a rollback.</summary>
        public int RolledBack { get; }

        /// <summary>Diagnostics of the apply step.</summary>
        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        /// <inheritdoc />
        public void WriteJson(JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString("schema", "nexyl.setup-apply/1");
            writer.WriteString("profileId", Plan.ProfileId);
            writer.WriteNumber("applied", Applied);
            writer.WriteNumber("rolledBack", RolledBack);
            writer.WritePropertyName("plan");
            Plan.WriteJson(writer);
            writer.WriteEndObject();
        }
    }
}
