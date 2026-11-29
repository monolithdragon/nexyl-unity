using System;
using System.Collections.Generic;
using Nexyl.Core.Diagnostics;
using Nexyl.Core.Editor.Commands;
using Nexyl.Inspector.Editor.Layout;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Commands
{
    /// <summary>
    /// <c>nexyl.inspector.describe</c>: the inspector layout of one MonoBehaviour or ScriptableObject type, for scripts and
    /// AI agents. Arguments: <c>type</c> (full name, required). Read-only. The type is looked up in TypeCache (an
    /// allowlist), never with Type.GetType on the input (D-012).
    /// </summary>
    internal sealed class DescribeTypeCommand : INexylCommand
    {
        internal const string CommandId = "nexyl.inspector.describe";

        public string Id => CommandId;

        public CommandKind Kind => CommandKind.ReadOnly;

        public string Description => "Describes the Nexyl inspector layout of a MonoBehaviour or ScriptableObject type (type=<full name>).";

        public IJsonWritable? Execute(CommandContext context)
        {
            var name = context.RequireString("type");
            if (name == null)
            {
                return null;
            }

            var type = Find(name);
            if (type == null)
            {
                context.Report(new Diagnostic(InspectorCommandCodes.TypeNotFound, Severity.Error,
                    "No MonoBehaviour or ScriptableObject type named '" + name + "' exists. Pass the full type name, for example Game.Player.",
                    "index#nxl2101"));
                return null;
            }

            var inspected = InspectedTypeCache.Get(type);
            return new Result(inspected, InspectedTypeCache.GeneratedLayoutClasses().TryGetValue(type, out var layoutClass) ? layoutClass : null);
        }

        internal static Type? Find(string fullName)
        {
            foreach (var t in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
            {
                if (t.FullName == fullName)
                {
                    return t;
                }
            }

            foreach (var t in TypeCache.GetTypesDerivedFrom<ScriptableObject>())
            {
                if (t.FullName == fullName)
                {
                    return t;
                }
            }

            return null;
        }

        private sealed class Result : IJsonWritable, IPlanSummary
        {
            private readonly InspectedType _type;
            private readonly Type? _layoutClass;

            public Result(InspectedType type, Type? layoutClass)
            {
                _type = type;
                _layoutClass = layoutClass;
            }

            public string Summarize() => _type.Layout.TypeName + ": " + _type.Layout.Members.Count + " attributed members, layout " +
                (_type.Layout.Source == LayoutSource.Generated ? "generated" : "reflected") + ", " + _type.Issues.Count + " issues.";

            public void WriteJson(JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("schema", "nexyl.inspector-describe/1");
                writer.WriteString("type", _type.Layout.TypeName);
                writer.WriteString("layoutSource", _type.Layout.Source == LayoutSource.Generated ? "generated" : "reflection");
                writer.WriteString("generatedLayoutClass", _layoutClass?.FullName);
                writer.WriteBool("hasNexylAttributes", _type.HasNexylAttributes);
                writer.WritePropertyName("members");
                writer.WriteStartArray();
                var members = _type.Layout.Members;
                for (var i = 0; i < members.Count; i++)
                {
                    writer.WriteStartObject();
                    writer.WriteString("name", members[i].Name);
                    writer.WriteString("kind", members[i].IsMethod ? "method" : members[i].IsProperty ? "property" : "field");
                    writer.WritePropertyName("attributes");
                    writer.WriteStartArray();
                    foreach (var attribute in members[i].Attributes)
                    {
                        writer.WriteStartObject();
                        writer.WriteString("kind", attribute.KindName);
                        writer.WriteString("arg0", attribute.Arg0);
                        writer.WriteString("arg1", attribute.Arg1);
                        writer.WriteString("arg2", attribute.Arg2);
                        writer.WriteEndObject();
                    }

                    writer.WriteEndArray();
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WritePropertyName("issues");
                writer.WriteStartArray();
                IReadOnlyList<LayoutIssue> issues = _type.Issues;
                for (var i = 0; i < issues.Count; i++)
                {
                    writer.WriteStartObject();
                    writer.WriteString("code", issues[i].Code);
                    writer.WriteString("message", issues[i].Message);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }
        }
    }
}
