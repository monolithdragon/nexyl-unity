using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// Draws member groups (FR-INS-04): FoldoutGroup (state per user in EditorPrefs), BoxGroup, HorizontalGroup and
    /// plain containers for undeclared path segments.
    /// </summary>
    internal sealed class GroupDrawer : IInspectorDrawer
    {
        public const string FoldoutPrefsPrefix = "Nexyl.Inspector.Foldout.";

        public int Priority => 0;

        public bool CanDraw(InspectorNode node) => node is GroupNode;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            var group = (GroupNode)node;
            switch (group.Kind)
            {
                case GroupKind.Foldout:
                    return Foldout(group, context);
                case GroupKind.Box:
                    return Box(group, context);
                case GroupKind.Horizontal:
                    return Horizontal(group, context);
                default:
                    var plain = new VisualElement { name = "nexyl-group-" + group.Name };
                    AddChildren(plain, group, context);
                    return plain;
            }
        }

        internal static string FoldoutKey(InspectorTree tree, GroupNode group) => FoldoutPrefsPrefix + tree.Type.Layout.TypeName + "." + group.Name;

        private static VisualElement Foldout(GroupNode group, DrawContext context)
        {
            var key = FoldoutKey(context.Tree, group);
            var foldout = new Foldout { text = group.Label, name = "nexyl-group-" + group.Name };
            foldout.value = EditorPrefs.GetBool(key, group.Layout.Spec != null && group.Layout.Spec.Arg1AsBool(false));
            foldout.RegisterValueChangedCallback(e =>
            {
                if (e.target == foldout)
                {
                    EditorPrefs.SetBool(key, e.newValue);
                }
            });
            AddChildren(foldout, group, context);
            return foldout;
        }

        private static VisualElement Box(GroupNode group, DrawContext context)
        {
            var box = new Box { name = "nexyl-group-" + group.Name };
            box.style.marginTop = 2;
            box.style.marginBottom = 2;
            box.style.paddingLeft = 4;
            box.style.paddingRight = 4;
            box.style.paddingTop = 2;
            box.style.paddingBottom = 4;
            if (group.Layout.Spec == null || group.Layout.Spec.Arg1AsBool(true))
            {
                var title = new Label(group.Label);
                title.style.unityFontStyleAndWeight = UnityEngine.FontStyle.Bold;
                title.style.marginBottom = 2;
                box.Add(title);
            }

            AddChildren(box, group, context);
            return box;
        }

        private static VisualElement Horizontal(GroupNode group, DrawContext context)
        {
            var row = new VisualElement { name = "nexyl-group-" + group.Name };
            row.style.flexDirection = FlexDirection.Row;
            for (var i = 0; i < group.Children.Count; i++)
            {
                var child = group.Children[i];
                var cell = context.DrawChild(child);
                var width = child.Spec?.Find(AttributeKind.HorizontalGroup)?.Arg1AsFloat(0f) ?? 0f;
                if (width > 1f)
                {
                    cell.style.width = width;
                    cell.style.flexShrink = 0;
                }
                else if (width > 0f)
                {
                    cell.style.width = Length.Percent(width * 100f);
                    cell.style.flexShrink = 0;
                }
                else
                {
                    cell.style.flexGrow = 1;
                    cell.style.flexBasis = 0;
                }

                cell.style.minWidth = 0;
                row.Add(cell);
            }

            return row;
        }

        private static void AddChildren(VisualElement parent, GroupNode group, DrawContext context)
        {
            for (var i = 0; i < group.Children.Count; i++)
            {
                parent.Add(context.DrawChild(group.Children[i]));
            }
        }
    }
}
