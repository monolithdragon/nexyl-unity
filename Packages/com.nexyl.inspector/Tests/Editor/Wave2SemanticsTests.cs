using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>L3: what each wave 2 attribute (FR-INS-08) does to the node state and the UI (P07-T05).</summary>
    internal sealed class Wave2SemanticsTests
    {
        private const string Folder = "Assets/NexylWave2Semantics_Temp";

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _created)
            {
                if (o != null && !EditorUtility.IsPersistent(o))
                {
                    Object.DestroyImmediate(o);
                }
            }

            _created.Clear();
            if (AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.DeleteAsset(Folder);
            }
        }

        private Wave2Target NewTarget()
        {
            var go = new GameObject("wave2");
            _created.Add(go);
            return go.AddComponent<Wave2Target>();
        }

        private static InspectorTree Evaluated(params Object[] targets)
        {
            var tree = InspectorTree.Build(new SerializedObject(targets));
            new TreeEvaluator(tree).Refresh();
            return tree;
        }

        private GameObject NewAsset()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "NexylWave2Semantics_Temp");
            }

            var go = new GameObject("asset-source");
            var asset = PrefabUtility.SaveAsPrefabAsset(go, Folder + "/Asset.prefab");
            Object.DestroyImmediate(go);
            return asset;
        }

        [Test]
        public void ValueDropdown_ShowsTheValuesAndTheCurrentOne()
        {
            var target = NewTarget();
            target.speed = 2;
            var element = new NexylInspectorElement(new SerializedObject(target));

            var popup = (PopupField<string>)element.ViewOf("speed")!.Content!;
            Assert.That(popup.choices, Is.EqualTo(new[] { "1", "2", "5" }));
            Assert.That(popup.index, Is.EqualTo(1));
        }

        [Test]
        public void ValueDropdown_ValueNotInTheList_IsShownAsItsOwnEntry()
        {
            var target = NewTarget();
            target.speed = 7;
            var element = new NexylInspectorElement(new SerializedObject(target));

            var popup = (PopupField<string>)element.ViewOf("speed")!.Content!;
            Assert.That(popup.choices.Last(), Is.EqualTo("7 (not in list)"));
            Assert.That(popup.index, Is.EqualTo(3));
        }

        [Test]
        public void TypePicker_OffersTheConcreteSerializableSubtypes()
        {
            Assert.That(TypePickerDrawer.Candidates(typeof(Wave2Shape)), Is.EqualTo(new[] { typeof(Wave2Circle), typeof(Wave2Square) }));
            Assert.That(TypePickerDrawer.Create(typeof(Wave2Circle)), Is.InstanceOf<Wave2Circle>());

            var target = NewTarget();
            target.shape = new Wave2Square();
            var element = new NexylInspectorElement(new SerializedObject(target));
            var popup = element.ViewOf("shape")!.Content!.Q<PopupField<string>>();
            Assert.That(popup.choices, Is.EqualTo(new[] { TypePickerDrawer.NoneLabel, "Wave 2 Circle", "Wave 2 Square" }));
            Assert.That(popup.index, Is.EqualTo(2));
        }

        [TestCase(1, 0)]
        [TestCase(0, 1)]
        public void ValidateInput_ExpressionFalse_ShowsTheError(int count, int messages)
        {
            var target = NewTarget();
            target.count = count;
            using var tree = Evaluated(target);

            var state = tree.Find("validated")!.State;
            Assert.That(state.Messages.Count, Is.EqualTo(messages));
            if (messages == 1)
            {
                Assert.That(state.Messages[0].Text, Is.EqualTo("Count must be positive."));
                Assert.That(state.Messages[0].Type, Is.EqualTo(InfoMessageType.Error));
            }
        }

        [Test]
        public void ValidateInput_MultiEdit_IsInvalidWhenAnyObjectIsInvalid()
        {
            var a = NewTarget();
            var b = NewTarget();
            b.count = 0;
            using var tree = Evaluated(a, b);

            Assert.That(tree.Find("validated")!.State.Messages.Count, Is.EqualTo(1));
        }

        [Test]
        public void TabGroup_PagesUnderOneTabGroup()
        {
            using var tree = InspectorTree.Build(new SerializedObject(NewTarget()));

            var tabs = (GroupNode)tree.Find("Tabs")!;
            Assert.That(tabs.Kind, Is.EqualTo(GroupKind.Tab));
            Assert.That(tabs.Children.Select(c => c.Name), Is.EqualTo(new[] { "Tabs/General", "Tabs/Advanced" }));
            Assert.That(((GroupNode)tabs.Children[1]).Kind, Is.EqualTo(GroupKind.TabPage));
            Assert.That(tabs.Children[1].Children.Single().Name, Is.EqualTo("advanced"));
        }

        [Test]
        public void TabGroup_Ui_ShowsTheSelectedPageOnly()
        {
            var target = NewTarget();
            var tree = InspectorTree.Build(new SerializedObject(target));
            EditorPrefs.SetInt(GroupDrawer.TabKey(tree, (GroupNode)tree.Find("Tabs")!), 1);
            tree.Dispose();

            var element = new NexylInspectorElement(new SerializedObject(target));
            var root = element.ViewOf("Tabs")!.Content!;
            var toggles = root.Query<ToolbarToggle>().ToList();
            Assert.That(toggles.Select(t => t.text), Is.EqualTo(new[] { "General", "Advanced" }));
            Assert.That(toggles[1].value, Is.True);
            Assert.That(root.Q("nexyl-tab-page-Tabs/General").style.display.value, Is.EqualTo(DisplayStyle.None));
            Assert.That(root.Q("nexyl-tab-page-Tabs/Advanced").style.display.value, Is.EqualTo(DisplayStyle.Flex));
            EditorPrefs.DeleteKey(GroupDrawer.TabKey(element.Tree, (GroupNode)element.Tree.Find("Tabs")!));
        }

        [Test]
        public void AssetsOnly_AndSceneObjectsOnly_ReportTheWrongKind()
        {
            var target = NewTarget();
            var scene = new GameObject("scene");
            _created.Add(scene);
            var asset = NewAsset();

            target.assetOnly = asset;
            target.sceneOnly = scene;
            using (var valid = Evaluated(target))
            {
                Assert.That(valid.Find("assetOnly")!.State.Messages, Is.Empty);
                Assert.That(valid.Find("sceneOnly")!.State.Messages, Is.Empty);
            }

            target.assetOnly = scene;
            target.sceneOnly = asset;
            using var invalid = Evaluated(target);
            Assert.That(invalid.Find("assetOnly")!.State.Messages.Single().Text, Does.EndWith("must be an asset, not a scene object."));
            Assert.That(invalid.Find("sceneOnly")!.State.Messages.Single().Text, Does.EndWith("must be a scene object, not an asset."));
        }

        [Test]
        public void ObjectFields_Ui_PickerScope_Preview_AndInlineEditor()
        {
            var target = NewTarget();
            target.settings = ScriptableObject.CreateInstance<Wave2Settings>();
            _created.Add(target.settings);
            var element = new NexylInspectorElement(new SerializedObject(target));

            Assert.That(element.ViewOf("assetOnly")!.Content!.Q<ObjectField>().allowSceneObjects, Is.False);
            Assert.That(element.ViewOf("sceneOnly")!.Content!.Q<ObjectField>().allowSceneObjects, Is.True);
            Assert.That(element.ViewOf("icon")!.Content!.Q<Image>(ObjectFieldDrawer.PreviewName), Is.Not.Null);
            var inline = element.ViewOf("settings")!.Content!.Q<Foldout>();
            Assert.That(inline.ClassListContains(ObjectFieldDrawer.InlineClassName), Is.True);
            Assert.That(inline.value, Is.True, "InlineEditor(expanded: true)");
            Assert.That(inline.Q<InspectorElement>(), Is.Not.Null);
        }

        [Test]
        public void InlineEditor_SameObjectOrTooDeep_IsNotDrawnAgain()
        {
            var settings = ScriptableObject.CreateInstance<Wave2Settings>();
            _created.Add(settings);
            var outer = new Foldout();
            outer.AddToClassList(ObjectFieldDrawer.InlineClassName);
            outer.userData = settings;
            var inner = new Foldout();
            outer.Add(inner);

            ObjectFieldDrawer.UpdateInline(inner, settings);
            Assert.That(inner.Q<Label>().text, Is.EqualTo("Already shown above."));

            VisualElement parent = new VisualElement();
            for (var i = 0; i < ObjectFieldDrawer.MaxInlineDepth; i++)
            {
                var level = new Foldout { userData = new object() };
                level.AddToClassList(ObjectFieldDrawer.InlineClassName);
                parent.Add(level);
                parent = level;
            }

            var deep = new Foldout();
            parent.Add(deep);
            ObjectFieldDrawer.UpdateInline(deep, settings);
            Assert.That(deep.Q<Label>().text, Does.StartWith("Not shown"));
        }

        [Test]
        public void MinMaxSlider_Ui_UsesTheRange()
        {
            var element = new NexylInspectorElement(new SerializedObject(NewTarget()));

            var slider = (MinMaxSlider)element.ViewOf("range")!.Content!;
            Assert.That(slider.lowLimit, Is.EqualTo(0f));
            Assert.That(slider.highLimit, Is.EqualTo(10f));
            Assert.That(slider.value, Is.EqualTo(new Vector2(2f, 8f)));
            Assert.That(((MinMaxSlider)element.ViewOf("intRange")!.Content!).value, Is.EqualTo(new Vector2(10f, 90f)));
        }

        [Test]
        public void WrongMembers_AreReportedOnce()
        {
            var type = InspectedTypeCache.Get(typeof(BrokenWave2Target));
            using var tree = InspectorTree.Build(new SerializedObject(NewBroken()));
            var codes = type.Issues.Select(i => i.Code).ToList();

            Assert.That(codes.Count(c => c == InspectorDiagnosticCodes.ValuesNotFound), Is.EqualTo(1));
            Assert.That(codes.Count(c => c == InspectorDiagnosticCodes.WrongFieldType), Is.EqualTo(3));
            Assert.That(tree.FindProperty("notAVector"), Is.Not.Null, "the field is still drawn");
        }

        private BrokenWave2Target NewBroken()
        {
            var go = new GameObject("broken-wave2");
            _created.Add(go);
            return go.AddComponent<BrokenWave2Target>();
        }
    }
}
