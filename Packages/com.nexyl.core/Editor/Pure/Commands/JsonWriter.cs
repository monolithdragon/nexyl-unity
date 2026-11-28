using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Nexyl.Core.Editor.Commands
{
    /// <summary>
    /// Minimal forward-only JSON writer for command results (FR-AGT-01). The output is compact, deterministic
    /// (properties appear in the order they are written) and culture-invariant. No third-party dependency (D-002).
    /// </summary>
    public sealed class JsonWriter
    {
        private readonly StringBuilder _builder;
        private readonly Stack<bool> _needsComma = new Stack<bool>();
        private bool _afterPropertyName;
        private bool _rootWritten;

        /// <summary>Creates a writer with an empty buffer.</summary>
        public JsonWriter()
        {
            _builder = new StringBuilder(256);
        }

        /// <summary>Starts an object.</summary>
        public void WriteStartObject()
        {
            BeginValue();
            _builder.Append('{');
            _needsComma.Push(false);
        }

        /// <summary>Ends the current object.</summary>
        /// <exception cref="InvalidOperationException">No object or array is open, or a property has no value.</exception>
        public void WriteEndObject() => End('}');

        /// <summary>Starts an array.</summary>
        public void WriteStartArray()
        {
            BeginValue();
            _builder.Append('[');
            _needsComma.Push(false);
        }

        /// <summary>Ends the current array.</summary>
        /// <exception cref="InvalidOperationException">No object or array is open, or a property has no value.</exception>
        public void WriteEndArray() => End(']');

        /// <summary>Writes a property name inside an object. The next call must write its value.</summary>
        /// <param name="name">The property name.</param>
        /// <exception cref="InvalidOperationException">No container is open, or the previous property has no value.</exception>
        public void WritePropertyName(string name)
        {
            if (_needsComma.Count == 0 || _afterPropertyName)
            {
                throw new InvalidOperationException("A property name is only valid inside an object, after a complete value.");
            }

            Separator();
            AppendString(name);
            _builder.Append(':');
            _afterPropertyName = true;
        }

        /// <summary>Writes a string value, or <c>null</c> for a null reference.</summary>
        /// <param name="value">The value.</param>
        public void WriteString(string? value)
        {
            BeginValue();
            if (value == null)
            {
                _builder.Append("null");
            }
            else
            {
                AppendString(value);
            }
        }

        /// <summary>Writes an integer value.</summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(long value)
        {
            BeginValue();
            _builder.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Writes a boolean value.</summary>
        /// <param name="value">The value.</param>
        public void WriteBool(bool value)
        {
            BeginValue();
            _builder.Append(value ? "true" : "false");
        }

        /// <summary>Writes <c>null</c>.</summary>
        public void WriteNull()
        {
            BeginValue();
            _builder.Append("null");
        }

        /// <summary>Writes a property with a string value.</summary>
        /// <param name="name">The property name.</param>
        /// <param name="value">The value, or null.</param>
        public void WriteString(string name, string? value)
        {
            WritePropertyName(name);
            WriteString(value);
        }

        /// <summary>Writes a property with an integer value.</summary>
        /// <param name="name">The property name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumber(string name, long value)
        {
            WritePropertyName(name);
            WriteNumber(value);
        }

        /// <summary>Writes a property with a boolean value.</summary>
        /// <param name="name">The property name.</param>
        /// <param name="value">The value.</param>
        public void WriteBool(string name, bool value)
        {
            WritePropertyName(name);
            WriteBool(value);
        }

        /// <summary>Returns the JSON text written so far.</summary>
        /// <returns>The JSON text.</returns>
        public override string ToString() => _builder.ToString();

        private void BeginValue()
        {
            if (_needsComma.Count == 0)
            {
                if (_rootWritten)
                {
                    throw new InvalidOperationException("A JSON document has exactly one root value.");
                }

                _rootWritten = true;
                return;
            }

            if (_afterPropertyName)
            {
                _afterPropertyName = false;
                return;
            }

            Separator();
        }

        private void Separator()
        {
            if (_needsComma.Pop())
            {
                _builder.Append(',');
            }

            _needsComma.Push(true);
        }

        private void End(char closing)
        {
            if (_needsComma.Count == 0 || _afterPropertyName)
            {
                throw new InvalidOperationException("Nothing to close, or the last property has no value.");
            }

            _needsComma.Pop();
            _builder.Append(closing);
        }

        private void AppendString(string value)
        {
            _builder.Append('"');
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                switch (c)
                {
                    case '"': _builder.Append("\\\""); break;
                    case '\\': _builder.Append("\\\\"); break;
                    case '\n': _builder.Append("\\n"); break;
                    case '\r': _builder.Append("\\r"); break;
                    case '\t': _builder.Append("\\t"); break;
                    case '\b': _builder.Append("\\b"); break;
                    case '\f': _builder.Append("\\f"); break;
                    default:
                        if (c < ' ' || c == (char)0x2028 || c == (char)0x2029)
                        {
                            _builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            _builder.Append(c);
                        }

                        break;
                }
            }

            _builder.Append('"');
        }
    }
}
