using System;
using System.Collections.Generic;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// Everything the inspector knows about one inspected type: its layout (generated or reflected), its member
    /// accessor, and its configuration issues. Issues are logged once per type and editor session (Warning:
    /// the user can fix them, D-015).
    /// </summary>
    internal sealed class InspectedType
    {
        private readonly HashSet<string> _reported = new HashSet<string>();
        private readonly List<LayoutIssue> _issues = new List<LayoutIssue>();

        public InspectedType(Type type, TypeLayout layout, MemberAccessor access)
        {
            Type = type;
            Layout = layout;
            Access = access;
            ValidateReferences();
        }

        public Type Type { get; }

        public TypeLayout Layout { get; }

        public MemberAccessor Access { get; }

        /// <summary>True when the type has at least one Nexyl inspector attribute.</summary>
        public bool HasNexylAttributes => Layout.Members.Count > 0;

        public IReadOnlyList<LayoutIssue> Issues => _issues;

        /// <summary>Records and logs an issue once (by message).</summary>
        public void Report(LayoutIssue issue)
        {
            if (!_reported.Add(issue.Message))
            {
                return;
            }

            _issues.Add(issue);
            NexylLog.Warning(InspectorLog.LayoutCategory, issue.Code + " " + issue.Message);
        }

        private void ValidateReferences()
        {
            var typeName = Type.FullName ?? Type.Name;
            for (var i = 0; i < Layout.Members.Count; i++)
            {
                var member = Layout.Members[i];
                for (var a = 0; a < member.Attributes.Count; a++)
                {
                    var spec = member.Attributes[a];
                    var reference = spec.ReferencedMember;
                    if (reference == null && spec.Kind != AttributeKind.ShowIf && spec.Kind != AttributeKind.HideIf
                        && spec.Kind != AttributeKind.EnableIf && spec.Kind != AttributeKind.DisableIf && spec.Kind != AttributeKind.OnValueChanged)
                    {
                        continue;
                    }

                    var where = "[" + spec.KindName + "] on '" + typeName + "." + member.Name + "'";
                    switch (ConditionText.Classify(reference))
                    {
                        case ConditionText.Kind.Expression:
                            Report(new LayoutIssue(InspectorDiagnosticCodes.ExpressionNotSupported,
                                where + " uses the expression '" + reference + "'. Expressions are not supported yet; use the name of a bool field, property or parameterless method."));
                            break;
                        case ConditionText.Kind.Member:
                            if (spec.Kind == AttributeKind.OnValueChanged)
                            {
                                if (!Access.HasMethod(reference!))
                                {
                                    Report(new LayoutIssue(InspectorDiagnosticCodes.MethodNotFound,
                                        where + " names the method '" + reference + "', which does not exist or has parameters. Add a parameterless method with that name."));
                                }
                            }
                            else if (!Access.HasBool(reference!))
                            {
                                Report(new LayoutIssue(InspectorDiagnosticCodes.ConditionNotFound,
                                    where + " names '" + reference + "', which is not a bool field, property or parameterless method. Fix the name or the member type."));
                            }

                            break;
                        default:
                            Report(new LayoutIssue(InspectorDiagnosticCodes.ConditionNotFound,
                                where + " has an empty or invalid member name '" + (reference ?? string.Empty) + "'. Use the name of a bool field, property or parameterless method."));
                            break;
                    }
                }

                if (member.IsMethod && member.IsButton && !Access.HasMethod(member.Name))
                {
                    Report(new LayoutIssue(InspectorDiagnosticCodes.MethodNotFound,
                        "[Button] on '" + typeName + "." + member.Name + "' needs a parameterless method. Remove the parameters or the attribute."));
                }
            }
        }
    }
}
