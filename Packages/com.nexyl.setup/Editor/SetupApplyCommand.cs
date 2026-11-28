using System;
using System.IO;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Setup.Editor
{
    /// <summary>
    /// <c>nexyl.setup.apply</c>: applies a profile (FR-SET-03). Without <c>confirm=true</c> it only plans (D-019, D-029).
    /// </summary>
    internal sealed class SetupApplyCommand : INexylCommand
    {
        public string Id => "nexyl.setup.apply";

        public CommandKind Kind => CommandKind.Destructive;

        public string Description => "Applies a setup profile atomically with backup and rollback; only plans unless confirm=true.";

        public IJsonWritable? Execute(CommandContext context)
        {
            var project = new EditorProject(SetupCommandSupport.ProjectRoot());
            var plan = SetupCommandSupport.Plan(context, project);
            if (plan == null || context.IsDryRun || plan.HasErrors)
            {
                return plan;
            }

            var report = SetupApplier.Apply(plan, project, project, context.RunId);
            for (var i = 0; i < report.Diagnostics.Count; i++)
            {
                context.Report(report.Diagnostics[i]);
            }

            if (report.Applied > 0)
            {
                EditorProject.Commit();
            }

            return report;
        }
    }
}
