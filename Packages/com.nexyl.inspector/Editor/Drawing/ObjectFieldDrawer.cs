using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Object reference fields with [AssetsOnly], [SceneObjectsOnly], [PreviewField] or [InlineEditor] (P07-T05,
    /// FR-INS-08): an ObjectField bound to the property (AssetsOnly hides scene objects in the picker), a preview image,
    /// and the referenced object's inspector in a foldout. The inline inspector is not drawn deeper than
    /// <see cref="MaxInlineDepth"/> levels or for an object that an outer inline inspector already shows.
    /// </summary>
    internal sealed class ObjectFieldDrawer : IInspectorDrawer
    {
        public const int MaxInlineDepth = 3;
        public const string InlineClassName = "nexyl-inline-editor";
        public const string PreviewName = "nexyl-preview";

        public int Priority => 10;

        public bool CanDraw(InspectorNode node) =>
            node is PropertyNode p && p.Source.Property != null && p.Source.Property.propertyType == SerializedPropertyType.ObjectReference
            && node.Spec != null && (node.Spec.Find(AttributeKind.AssetsOnly) != null || node.Spec.Find(AttributeKind.SceneObjectsOnly) != null
                                     || node.Spec.Find(AttributeKind.PreviewField) != null || node.Spec.Find(AttributeKind.InlineEditor) != null);

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var serialized = property.Source.Property!;
            var spec = node.Spec!;
            var root = new VisualElement { name = "nexyl-object-" + property.Name };
            var fieldInfo = FieldPath.Find(property.OwnerType ?? context.Tree.Type.Type, property.FieldName);
            var field = new ObjectField(property.Label)
            {
                objectType = fieldInfo?.FieldType ?? typeof(Object),
                allowSceneObjects = spec.Find(AttributeKind.AssetsOnly) == null,
            };
            field.AddToClassList(ObjectField.alignedFieldUssClassName);
            field.BindProperty(serialized);
            field.RegisterValueChangedCallback(_ => context.ValueChanged(property));
            root.Add(field);

            var preview = spec.Find(AttributeKind.PreviewField);
            Image? image = null;
            if (preview != null)
            {
                image = new Image { name = PreviewName, scaleMode = ScaleMode.ScaleToFit };
                image.style.height = preview.Arg0AsFloat(64f);
                root.Add(image);
            }

            var inline = spec.Find(AttributeKind.InlineEditor);
            Foldout? foldout = null;
            if (inline != null)
            {
                foldout = new Foldout { text = "Inline: " + property.Label, value = inline.Arg0AsBool(false) };
                foldout.AddToClassList(InlineClassName);
                root.Add(foldout);
            }

            void Update(Object? value)
            {
                if (image != null)
                {
                    UpdatePreview(image, value);
                }

                if (foldout != null)
                {
                    UpdateInline(foldout, value);
                }
            }

            Update(serialized.objectReferenceValue);
            root.TrackPropertyValue(serialized, p => Update(p.objectReferenceValue));
            return root;
        }

        private static void UpdatePreview(Image image, Object? value)
        {
            var loaded = value == null ? null : AssetPreview.GetAssetPreview(value);
            image.image = value == null ? null : loaded ?? AssetPreview.GetMiniThumbnail(value);
            if (value != null && loaded == null)
            {
                // Previews load asynchronously: retry a few times (an idle inspector does not keep polling).
                image.schedule.Execute(() => image.image = AssetPreview.GetAssetPreview(value) ?? image.image).Every(100).ForDuration(2000);
            }
        }

        /// <summary>Rebuilds the inline inspector for <paramref name="value"/>, with the depth and cycle guard.</summary>
        internal static void UpdateInline(Foldout foldout, Object? value)
        {
            foldout.Clear();
            foldout.userData = value;
            if (value == null)
            {
                foldout.Add(new Label("None"));
                return;
            }

            var depth = 0;
            for (var e = foldout.parent; e != null; e = e.parent)
            {
                if (e.ClassListContains(InlineClassName))
                {
                    depth++;
                    if (ReferenceEquals(e.userData, value))
                    {
                        foldout.Add(new Label("Already shown above."));
                        return;
                    }
                }
            }

            if (depth >= MaxInlineDepth)
            {
                foldout.Add(new Label("Not shown: more than " + MaxInlineDepth + " nested inline inspectors."));
                return;
            }

            foldout.Add(new InspectorElement(value));
        }
    }
}