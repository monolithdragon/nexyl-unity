using System;
using System.Diagnostics;

namespace Nexyl.Inspector
{
    /// <summary>Shows a message box above the field. Use <see cref="VisibleIf"/> to show it only under a condition.</summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public sealed class InfoBoxAttribute : NexylPropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="message">Text of the box.</param>
        /// <param name="messageType">Icon of the box.</param>
        public InfoBoxAttribute(string message, InfoMessageType messageType = InfoMessageType.Info)
        {
            Message = message;
            MessageType = messageType;
        }

        /// <summary>Text of the box.</summary>
        public string Message { get; }

        /// <summary>Icon of the box.</summary>
        public InfoMessageType MessageType { get; }

        /// <summary>
        /// Optional name of a bool member; the box is shown only when it is true on every inspected object.
        /// </summary>
        public string? VisibleIf { get; set; }
    }
}
