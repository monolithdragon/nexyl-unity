using System;
using System.Collections.Generic;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// [TypePicker] on a [SerializeReference] field (P07-T05, FR-INS-08): a dropdown of "None" and every concrete,
    /// non-generic, serializable type assignable to the field (found with TypeCache, never by name), then Unity's own
    /// drawing of the instance's fields. Choosing a type assigns a new instance through the value source (one Undo step).
    /// </summary>
    internal sealed class TypePickerDrawer : IInspectorDrawer
    {
        public const string NoneLabel = "None";

        public int Priority => 10;

        public bool CanDraw(InspectorNode node) =>
            node is PropertyNode p && p.Source.Property != null && p.Source.Property.propertyType == SerializedPropertyType.ManagedReference
            && node.Spec?.Find(AttributeKind.TypePicker) != null;

        /// <summary>The types offered for a field of <paramref name="baseType"/>, sorted by name.</summary>
        internal static List<Type> Candidates(Type baseType)
        {
            var result = new List<Type>();
            if (IsCandidate(baseType))
            {
                result.Add(baseType);
            }

            foreach (var type in TypeCache.GetTypesDerivedFrom(baseType))
            {
                if (IsCandidate(type))
                {
                    result.Add(type);
                }
            }

            result.Sort((a, b) => string.CompareOrdinal(a.FullName, b.FullName));
            return result;
        }

        private static bool IsCandidate(Type type) =>
            !type.IsAbstract && !type.IsInterface && !type.IsGenericTypeDefinition && !type.ContainsGenericParameters && !type.IsValueType
            && !typeof(UnityEngine.Object).IsAssignableFrom(type) && type.IsDefined(typeof(SerializableAttribute), false) // not Type.IsSerializable: SYSLIB0050 on Unity 7 (K-27)
            && type.GetConstructor(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic, null, Type.EmptyTypes, null) != null;

        /// <summary>A new instance of <paramref name="type"/> (its parameterless constructor, public or not).</summary>
        internal static object Create(Type type) => Activator.CreateInstance(type, nonPublic: true)!;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var property = (PropertyNode)node;
            var source = property.Source;
            var serialized = source.Property!;
            var field = FieldPath.Find(property.OwnerType ?? context.Tree.Type.Type, property.FieldName);
            var candidates = field == null ? new List<Type>() : Candidates(field.FieldType);
            var labels = new List<string> { NoneLabel };
            for (var i = 0; i < candidates.Count; i++)
            {
                labels.Add(Label(candidates[i], candidates));
            }

            var root = new VisualElement { name = "nexyl-type-picker-" + property.Name };
            var dropdown = new PopupField<string>(property.Label, labels, IndexOf(serialized, candidates));
            dropdown.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            dropdown.showMixedValue = serialized.hasMultipleDifferentValues;
            root.Add(dropdown);
            var body = new PropertyField(serialized, " ");
            body.BindProperty(serialized);
            root.Add(body);
            dropdown.RegisterValueChangedCallback(_ =>
            {
                var index = dropdown.index;
                source.SetValue(index <= 0 ? null : Create(candidates[index - 1]), "Nexyl: " + property.Label);
                body.BindProperty(serialized); // rebind: the managed reference type changed
                context.ValueChanged(property);
            });
            dropdown.TrackPropertyValue(serialized, p =>
            {
                var index = IndexOf(p, candidates);
                if (index != dropdown.index)
                {
                    dropdown.SetValueWithoutNotify(labels[index]);
                }
            });
            return root;
        }

        private static int IndexOf(SerializedProperty property, List<Type> candidates)
        {
            var value = property.managedReferenceValue;
            return value == null ? 0 : candidates.IndexOf(value.GetType()) + 1;
        }

        private static string Label(Type type, List<Type> all)
        {
            var name = ObjectNames.NicifyVariableName(type.Name);
            for (var i = 0; i < all.Count; i++)
            {
                if (all[i] != type && all[i].Name == type.Name)
                {
                    return name + " (" + type.Namespace + ")";
                }
            }

            return name;
        }
    }
}