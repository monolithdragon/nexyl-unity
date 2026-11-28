using System;
using System.IO;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Setup.Editor
{
    /// <summary><c>nexyl.setup.plan</c>: shows what a profile would change (FR-SET-02, FR-SET-05). Never writes.</summary>
    internal sealed class SetupPlanCommand : INexylCommand
    {
        public string Id => "nexyl.setup.plan";

        public CommandKind Kind => CommandKind.ReadOnly;

        public string Description => "Plans the changes of a setup profile (profile=<asset path> or builtin:default) without writing anything.";

        public IJsonWritable? Execute(CommandContext context) =>
            SetupCommandSupport.Plan(context, new EditorProject(SetupCommandSupport.ProjectRoot()));
    }
}
