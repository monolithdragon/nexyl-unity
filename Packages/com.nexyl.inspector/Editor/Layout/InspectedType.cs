using System;
using System.Collections.Generic;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Expressions;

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
        private readonly Dictionary<string, CompiledExpression?> _expressions = new Dictionary<string, CompiledExpression?>();
        private readonly Dictionary<string, ExprError> _expressionErrors = new Dictionary<string, ExprError>();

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

        /// <summary>
        /// The compiled expression for a "@..." text, compiled once per type (D-062); null when it is invalid (the error
        /// is reported as NXL2008/NXL2009 by the reference check). The lookup does not allocate.
        /// </summary>
        public CompiledExpression? Expression(string text)
        {
            if (_expressions.TryGetValue(text, out var cached))
            {
                return cached;
            }

            var compiled = ExprBinder.Compile(text, Access, out var error);
            _expressions.Add(text, compiled);
            if (error != null)
            {
                _expressionErrors.Add(text, error);
            }

            return compiled;
        }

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
                    if (spec.Kind == AttributeKind.ValueDropdown && (spec.Arg0 == null || Access.ValuesReader(spec.Arg0) == null))
                    {
                        Report(new LayoutIssue(InspectorDiagnosticCodes.ValuesNotFound,
                            "[ValueDropdown] on '" + typeName + "." + member.Name + "' names '" + (spec.Arg0 ?? string.Empty) +
                            "', which is not a field, property or parameterless method returning an array or list. Fix the name or the member type."));
                        continue;
                    }

                    var reference = spec.ReferencedMember;
                    if (reference == null && spec.Kind != AttributeKind.ShowIf && spec.Kind != AttributeKind.HideIf
                        && spec.Kind != AttributeKind.EnableIf && spec.Kind != AttributeKind.DisableIf && spec.Kind != AttributeKind.OnValueChanged)
                    {
                        continue;
                    }

                    var where = "[" + spec.KindName + "] on '" + typeName + "." + member.Name + "'";
                    switch (ConditionText.Classify(reference))
                    {
                        case ConditionText.Kind.Expression when spec.Kind == AttributeKind.OnValueChanged:
                            Report(new LayoutIssue(InspectorDiagnosticCodes.MethodNotFound,
                                where + " names the expression '" + reference + "'; it needs the name of a parameterless method."));
                            break;
                        case ConditionText.Kind.Expression:
                            if (Expression(reference!) == null && _expressionErrors.TryGetValue(reference!, out var error))
                            {
                                Report(new LayoutIssue(error.IsSyntax ? InspectorDiagnosticCodes.ExpressionSyntax : InspectorDiagnosticCodes.ExpressionBinding,
                                    where + " has an invalid expression: " + error.Message + " Fix the expression."));
                            }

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

                if (member.IsMethod && member.IsButton && !Access.HasButtonMethod(member.Name))
                {
                    Report(new LayoutIssue(InspectorDiagnosticCodes.MethodNotFound,
                        "[Button] on '" + typeName + "." + member.Name + "' has a parameter that cannot be edited. Use int, long, float, double, bool, string, enum or Unity object parameters."));
                }
            }
        }
    }
}
