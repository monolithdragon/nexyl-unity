using System;
using System.Collections.Generic;
using Nexyl.Core.Lifecycle;
using Nexyl.Core.Logging;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Tree;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Drawing
{
    /// <summary>
    /// The prioritized drawer chain (FR-INS-03) with drawer isolation (ROADMAP P06, 2nd condition): a drawer that
    /// throws never takes the inspector down. Its node gets Unity's PropertyField (or a plain container for groups)
    /// and an error box; the failure is logged once per drawer and member (NXL2001).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class DrawerChain
    {
        public const string ErrorElementName = "nexyl-drawer-error";
        public const string FallbackElementName = "nexyl-drawer-fallback";

        private const string Owner = "Nexyl.Inspector.DrawerChain";
        private static DrawerChain? _default;

        private readonly IInspectorDrawer[] _drawers;
        private readonly HashSet<string> _reported = new HashSet<string>();

        public DrawerChain(IEnumerable<IInspectorDrawer> drawers)
        {
            _drawers = PriorityOrder.Sort(drawers, d => d.Priority, d => d.GetType().FullName ?? d.GetType().Name).ToArray();
        }

        /// <summary>The drawers found with TypeCache (cached until code unloading).</summary>
        public static DrawerChain Default => _default ??= new DrawerChain(Discover());

        public IReadOnlyList<IInspectorDrawer> Drawers => _drawers;

        public VisualElement Create(InspectorNode node, DrawContext context)
        {
            for (var i = 0; i < _drawers.Length; i++)
            {
                var drawer = _drawers[i];
                bool canDraw;
                try
                {
                    canDraw = drawer.CanDraw(node);
                }
                catch (Exception e)
                {
                    return Fallback(node, context, drawer, e);
                }

                if (!canDraw)
                {
                    continue;
                }

                try
                {
                    return drawer.Create(node, context);
                }
                catch (Exception e)
                {
                    return Fallback(node, context, drawer, e);
                }
            }

            return Fallback(node, context, null, null);
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            NexylLifecycle.RegisterCodeUnloading(Owner, () => _default = null);
        }

        private static List<IInspectorDrawer> Discover()
        {
            var drawers = new List<IInspectorDrawer>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<IInspectorDrawer>())
            {
                if (type.IsAbstract || type.IsInterface || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                try
                {
                    if (Activator.CreateInstance(type) is IInspectorDrawer drawer)
                    {
                        drawers.Add(drawer);
                    }
                }
                catch (Exception e)
                {
                    NexylLog.Error(InspectorLog.DrawingCategory, e, "Inspector drawer " + type.FullName + " could not be created and is skipped.");
                }
            }

            return drawers;
        }

        private VisualElement Fallback(InspectorNode node, DrawContext context, IInspectorDrawer? drawer, Exception? error)
        {
            var root = new VisualElement { name = FallbackElementName };
            if (error != null)
            {
                var drawerName = drawer?.GetType().FullName ?? "?";
                if (_reported.Add(drawerName + "|" + context.Tree.Type.Layout.TypeName + "." + node.Name))
                {
                    NexylLog.Error(InspectorLog.DrawingCategory, error, InspectorDiagnosticCodes.DrawerFailed + " Drawer " + drawerName + " failed on '" +
                        context.Tree.Type.Layout.TypeName + "." + node.Name + "'. The field is drawn by Unity instead; fix or remove the drawer.");
                }

                root.Add(new HelpBox("This member could not be drawn by the Nexyl inspector (" + InspectorDiagnosticCodes.DrawerFailed + "). See the Console.",
                    HelpBoxMessageType.Error) { name = ErrorElementName });
            }

            switch (node)
            {
                case PropertyNode property when property.Source.Property != null:
                    var field = new PropertyField(property.Source.Property, property.Label);
                    field.BindProperty(property.Source.Property);
                    root.Add(field);
                    break;
                case ButtonNode button:
                    var disabled = new Button { text = button.Label };
                    disabled.SetEnabled(false);
                    root.Add(disabled);
                    break;
                default:
                    for (var i = 0; i < node.Children.Count; i++)
                    {
                        root.Add(context.DrawChild(node.Children[i]));
                    }

                    break;
            }

            return root;
        }
    }
}
