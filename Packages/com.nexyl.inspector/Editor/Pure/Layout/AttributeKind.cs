namespace Nexyl.Inspector.Editor.Layout
{
    /// <summary>The Nexyl inspector attributes known to this version; <see cref="Unknown"/> keeps newer ones readable.</summary>
    internal enum AttributeKind
    {
        Unknown = 0,
        ShowIf,
        HideIf,
        EnableIf,
        DisableIf,
        ReadOnly,
        Required,
        InfoBox,
        OnValueChanged,
        FoldoutGroup,
        BoxGroup,
        HorizontalGroup,
        Button,
        ShowInInspector,
        ValueDropdown,
        TypePicker,
        ValidateInput,
        TabGroup,
        InlineEditor,
        AssetsOnly,
        SceneObjectsOnly,
        MinMaxSlider,
        PreviewField,
    }
}
