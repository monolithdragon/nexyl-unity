using System;
using System.Reflection;
using Nexyl.Inspector.Editor.Layout;

namespace Nexyl.Inspector.Editor.Tree
{
    /// <summary>
    /// A [Button] method. A method with parameters (FR-INS-06, D-063 4.) keeps the argument values entered in the
    /// inspector here; they are editor UI state, not serialized.
    /// </summary>
    internal sealed class ButtonNode : InspectorNode
    {
        public ButtonNode(string method, string label, MemberSpec spec, ParameterInfo[]? parameters = null)
            : base(method, label, spec)
        {
            Parameters = parameters ?? Array.Empty<ParameterInfo>();
            Arguments = new object?[Parameters.Length];
            for (var i = 0; i < Parameters.Length; i++)
            {
                var parameter = Parameters[i];
                Arguments[i] = parameter.HasDefaultValue ? parameter.DefaultValue
                    : parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null;
                if (parameter.ParameterType == typeof(string) && Arguments[i] == null)
                {
                    Arguments[i] = string.Empty;
                }
            }
        }

        public string Method => Name;

        public ParameterInfo[] Parameters { get; }

        /// <summary>The current argument values, one per parameter.</summary>
        public object?[] Arguments { get; }

        public bool HasParameters => Parameters.Length > 0;
    }
}