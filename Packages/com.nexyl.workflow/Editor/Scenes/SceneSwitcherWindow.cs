using System.Collections.Generic;
using Nexyl.Core.Editor.Commands;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// <b>Window &gt; Nexyl &gt; Scene Switcher</b> (FR-WF-03, D-022 UI Toolkit): a searchable list of the scenes,
    /// build scenes first. Click a scene to open it (unsaved changes are offered for saving first); the + button
    /// adds it to the open scenes. Both run <c>nexyl.workflow.open_scene</c>.
    /// </summary>
    internal sealed class SceneSwitcherWindow : EditorWindow
    {
        private readonly List<SceneEntry> _visible = new List<SceneEntry>();
        private List<SceneEntry> _all = new List<SceneEntry>();
        private ListView? _list;
        private ToolbarSearchField? _search;

        [MenuItem("Window/Nexyl/Scene Switcher")]
        internal static SceneSwitcherWindow Open()
        {
            var window = GetWindow<SceneSwitcherWindow>();
            window.titleContent = new GUIContent("Scenes");
            return window;
        }

        internal IReadOnlyList<SceneEntry> VisibleScenes => _visible;

        internal void SetFilter(string text)
        {
            if (_search != null)
            {
                _search.value = text;
            }

            ApplyFilter(text);
        }

        private void CreateGUI() => Build();

        // Separate from CreateGUI so that batchmode tests (no graphics device, no shown window) can build the UI.
        internal void Build()
        {
            var toolbar = new Toolbar();
            _search = new ToolbarSearchField { style = { flexGrow = 1 } };
            _search.RegisterValueChangedCallback(evt => ApplyFilter(evt.newValue));
            toolbar.Add(_search);
            toolbar.Add(new ToolbarButton(Reload) { text = "Refresh" });
            rootVisualElement.Add(toolbar);

            _list = new ListView(_visible, 20, MakeItem, BindItem)
            {
                selectionType = SelectionType.None,
                style = { flexGrow = 1 },
            };
            rootVisualElement.Add(_list);
            Reload();
        }

        private void OnProjectChange() => Reload();

        private void Reload()
        {
            _all = ProjectData.AllScenes();
            ApplyFilter(_search != null ? _search.value : string.Empty);
        }

        private void ApplyFilter(string text)
        {
            _visible.Clear();
            _visible.AddRange(SceneList.Filter(_all, text));
            _list?.RefreshItems();
        }

        private VisualElement MakeItem()
        {
            var row = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            var open = new Button { name = "open", style = { flexGrow = 1, unityTextAlign = TextAnchor.MiddleLeft } };
            var add = new Button { name = "add", text = "+", tooltip = "Add to the open scenes" };
            row.Add(open);
            row.Add(add);
            return row;
        }

        private void BindItem(VisualElement element, int index)
        {
            var entry = _visible[index];
            var open = element.Q<Button>("open");
            var add = element.Q<Button>("add");
            open.text = entry.IsInBuild ? "[" + entry.BuildIndex + "] " + entry.Name : entry.Name;
            open.tooltip = entry.Path;
            open.clickable = new Clickable(() => OpenScene(entry.Path, false));
            add.clickable = new Clickable(() => OpenScene(entry.Path, true));
        }

        private static void OpenScene(string path, bool additive)
        {
            // Offer to save first, so the command never has to discard changes (it refuses with NXL5003 instead).
            if (!additive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            NexylCommands.Run(OpenSceneCommand.CommandId, CommandArguments.Empty
                .With("scene", path)
                .With("additive", additive ? "true" : "false")
                .With(CommandArguments.Confirm, "true"));
        }
    }
}
