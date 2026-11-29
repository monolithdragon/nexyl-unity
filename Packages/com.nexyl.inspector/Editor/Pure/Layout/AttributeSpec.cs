using System;
using System.Globalization;

namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>
    /// One Nexyl attribute on a member, as a layout row (format 1): kind name and up to three string arguments.
    /// <c>Arg0</c>/<c>Arg1</c> are the constructor arguments in order; <c>Arg2</c> is <c>InfoBox.VisibleIf</c>.
    /// </summary>
    internal sealed class AttributeSpec
    {
        public AttributeSpec(string kindName, string? arg0, string? arg1, string? arg2)
        {
            KindName = kindName;
            Kind = ParseKind(kindName);
            Arg0 = arg0;
            Arg1 = arg1;
            Arg2 = arg2;
        }

        public string KindName { get; }

        public AttributeKind Kind { get; }

        public string? Arg0 { get; }

        public string? Arg1 { get; }

        public string? Arg2 { get; }

        /// <summary>The condition or method member name for ShowIf, HideIf, EnableIf, DisableIf, OnValueChanged, ValidateInput; InfoBox.VisibleIf.</summary>
        public string? ReferencedMember
        {
            get
            {
                switch (Kind)
                {
                    case AttributeKind.ShowIf:
                    case AttributeKind.HideIf:
                    case AttributeKind.EnableIf:
                    case AttributeKind.DisableIf:
                    case AttributeKind.OnValueChanged:
                    case AttributeKind.ValidateInput:
                        return Arg0;
                    case AttributeKind.InfoBox:
                        return Arg2;
                    default:
                        return null;
                }
            }
        }

        public bool IsGroup => Kind == AttributeKind.FoldoutGroup || Kind == AttributeKind.BoxGroup || Kind == AttributeKind.HorizontalGroup || Kind == AttributeKind.TabGroup;

        /// <summary>
        /// Display text computed once by the UI (for example the default Required message), so a refresh does not
        /// build strings (NFR-04). The layout is per type, and so is this text.
        /// </summary>
        public string? CachedText { get; set; }

        public bool Arg1AsBool(bool defaultValue)
        {
            if (Arg1 == null)
            {
                return defaultValue;
            }

            return string.Equals(Arg1, "true", StringComparison.Ordinal) || (!string.Equals(Arg1, "false", StringComparison.Ordinal) && defaultValue);
        }

        public float Arg0AsFloat(float defaultValue)
        {
            return Arg0 != null && float.TryParse(Arg0, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : defaultValue;
        }

        public bool Arg0AsBool(bool defaultValue)
        {
            return Arg0 == null ? defaultValue : string.Equals(Arg0, "true", StringComparison.Ordinal) || (!string.Equals(Arg0, "false", StringComparison.Ordinal) && defaultValue);
        }

        public float Arg1AsFloat(float defaultValue)
        {
            return Arg1 != null && float.TryParse(Arg1, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : defaultValue;
        }

        public int Arg1AsInt(int defaultValue)
        {
            return Arg1 != null && int.TryParse(Arg1, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : defaultValue;
        }

        public override string ToString()
        {
            return KindName + "(" + (Arg0 ?? "null") + ", " + (Arg1 ?? "null") + ", " + (Arg2 ?? "null") + ")";
        }

        private static AttributeKind ParseKind(string name)
        {
            switch (name)
            {
                case "ShowIf": return AttributeKind.ShowIf;
                case "HideIf": return AttributeKind.HideIf;
                case "EnableIf": return AttributeKind.EnableIf;
                case "DisableIf": return AttributeKind.DisableIf;
                case "ReadOnly": return AttributeKind.ReadOnly;
                case "Required": return AttributeKind.Required;
                case "InfoBox": return AttributeKind.InfoBox;
                case "OnValueChanged": return AttributeKind.OnValueChanged;
                case "FoldoutGroup": return AttributeKind.FoldoutGroup;
                case "BoxGroup": return AttributeKind.BoxGroup;
                case "HorizontalGroup": return AttributeKind.HorizontalGroup;
                case "Button": return AttributeKind.Button;
                case "ShowInInspector": return AttributeKind.ShowInInspector;
                case "ValueDropdown": return AttributeKind.ValueDropdown;
                case "TypePicker": return AttributeKind.TypePicker;
                case "ValidateInput": return AttributeKind.ValidateInput;
                case "TabGroup": return AttributeKind.TabGroup;
                case "InlineEditor": return AttributeKind.InlineEditor;
                case "AssetsOnly": return AttributeKind.AssetsOnly;
                case "SceneObjectsOnly": return AttributeKind.SceneObjectsOnly;
                case "MinMaxSlider": return AttributeKind.MinMaxSlider;
                case "PreviewField": return AttributeKind.PreviewField;
                default: return AttributeKind.Unknown;
            }
        }
    }
}
