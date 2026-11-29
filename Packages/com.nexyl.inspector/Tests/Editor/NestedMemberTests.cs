using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3: Nexyl attributes on members of nested serializable classes (P07-T04, D-060 4.): conditions relative to the
    /// nested instance, two nesting levels, and the write rule (Undo/Redo, prefab override, multi-edit) on nested fields.
    /// </summary>
    internal sealed class NestedMemberTests
    {
        private const string Folder = "Assets/NexylNestedTests_Temp";

        private readonly List<Object> _created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            Undo.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _created)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            _created.Clear();
            if (AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.DeleteAsset(Folder);
            }

            Undo.ClearAll();
        }

        private NestedTestTarget NewTarget()
        {
            var go = new GameObject("nested");
            _created.Add(go);
            return go.AddComponent<NestedTestTarget>();
        }

        private static InspectorTree Evaluated(params Object[] targets)
        {
            var tree = InspectorTree.Build(new SerializedObject(targets));
            new TreeEvaluator(tree).Refresh();
            return tree;
        }

        private static NodeState State(InspectorTree tree, string name) => tree.Find(name)!.State;

        [Test]
        public void Tree_NestedClass_IsAGroupOfItsMembers()
        {
            using var tree = InspectorTree.Build(new SerializedObject(NewTarget()));

            var group = (GroupNode)tree.Find("settings")!;
            Assert.That(group.IsNestedObject, Is.True);
            Assert.That(group.Children.Select(c => c.Name), Is.EqualTo(new[]
            {
                "settings.enabled", "settings.power", "settings.range", "settings.info", "settings.prefab", "settings.Advanced", "settings.inner",
            }));
            Assert.That(tree.FindProperty("settings.inner.hiddenWhenOn"), Is.Not.Null, "second level");
            Assert.That(tree.FindProperty("after"), Is.Not.Null);
            Assert.That(tree.NestedContexts.Count, Is.EqualTo(2));
        }

        [Test]
        public void Conditions_ResolveOnTheNestedInstance()
        {
            var target = NewTarget();
            target.showSettings = true;
            target.settings.enabled = false;
            using (var off = Evaluated(target))
            {
                Assert.That(State(off, "settings").Visible, Is.True, "[ShowIf] on the field reads the root's 'showSettings'");
                Assert.That(State(off, "settings.power").Visible, Is.False, "[ShowIf] inside reads the nested 'enabled'");
                Assert.That(State(off, "settings.info").Messages.Count, Is.EqualTo(1), "expression '@!enabled' on the nested instance");
                Assert.That(State(off, "settings.prefab").Messages.Single().Type, Is.EqualTo(InfoMessageType.Error), "Required");
            }

            target.settings.enabled = true;
            target.settings.power = 3;
            using var on = Evaluated(target);
            Assert.That(State(on, "settings.power").Visible, Is.True);
            Assert.That(State(on, "settings.range").Enabled, Is.True, "'@power > 2 && enabled'");
            Assert.That(State(on, "settings.info").Messages, Is.Empty);
        }

        [Test]
        public void Conditions_SecondLevel_ResolveOnTheInnerInstance()
        {
            var target = NewTarget();
            using (var tree = Evaluated(target))
            {
                Assert.That(State(tree, "settings.inner.hiddenWhenOn").Visible, Is.True);
            }

            target.settings.inner.on = true;
            using var hidden = Evaluated(target);
            Assert.That(State(hidden, "settings.inner.hiddenWhenOn").Visible, Is.False);
        }

        [Test]
        public void Field_HiddenAtTheRoot_HidesTheNestedMembers()
        {
            var target = NewTarget();
            target.showSettings = false;
            using var tree = Evaluated(target);

            Assert.That(State(tree, "settings").Visible, Is.False);
            Assert.That(tree.FindProperty("settings.power")!.IsEffectivelyVisible, Is.False);
        }

        [Test]
        public void MultiEdit_NestedCondition_RequiresTrueOnEveryObject()
        {
            var a = NewTarget();
            var b = NewTarget();
            a.settings.enabled = true;
            using (var mixed = Evaluated(a, b))
            {
                Assert.That(State(mixed, "settings.power").Visible, Is.False);
            }

            b.settings.enabled = true;
            using var both = Evaluated(a, b);
            Assert.That(State(both, "settings.power").Visible, Is.True);
        }

        [Test]
        public void ReplacedNestedInstance_IsPickedUpOnRefresh()
        {
            var target = NewTarget();
            using var tree = InspectorTree.Build(new SerializedObject(target));
            var evaluator = new TreeEvaluator(tree);
            evaluator.Refresh();
            Assert.That(State(tree, "settings.power").Visible, Is.False);

            target.settings = new NestedSettings { enabled = true };
            evaluator.Refresh();

            Assert.That(State(tree, "settings.power").Visible, Is.True);
        }

        [Test]
        public void UndoRedo_NestedField_RevertsAndReappliesTheEdit()
        {
            var target = NewTarget();
            Undo.IncrementCurrentGroup();
            using var tree = InspectorTree.Build(new SerializedObject(target));

            tree.FindProperty("settings.power")!.Source.SetValue(42, "Set power");
            Undo.IncrementCurrentGroup();
            Assert.That(target.settings.power, Is.EqualTo(42));

            Undo.PerformUndo();
            Assert.That(target.settings.power, Is.EqualTo(1));
            Undo.PerformRedo();
            Assert.That(target.settings.power, Is.EqualTo(42));
        }

        [Test]
        public void PrefabOverride_NestedField_RecordsTheNestedPathOnly()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "NexylNestedTests_Temp");
            }

            var source = new GameObject("nested-prefab");
            source.AddComponent<NestedTestTarget>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(source, Folder + "/Nested.prefab");
            Object.DestroyImmediate(source);
            var instanceGo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            _created.Add(instanceGo);
            var instance = instanceGo.GetComponent<NestedTestTarget>();

            using var tree = InspectorTree.Build(new SerializedObject(instance));
            tree.FindProperty("settings.inner.hiddenWhenOn")!.Source.SetValue(9, "Set inner");

            var modified = PrefabUtility.GetPropertyModifications(instanceGo).Where(m => m.target is NestedTestTarget).Select(m => m.propertyPath).ToList();
            Assert.That(modified, Does.Contain("settings.inner.hiddenWhenOn"));
            Assert.That(prefab.GetComponent<NestedTestTarget>().settings.inner.hiddenWhenOn, Is.EqualTo(3), "the asset is unchanged");
        }

        [Test]
        public void MultiEdit_NestedField_WritesEverySelectedObject()
        {
            var a = NewTarget();
            var b = NewTarget();
            b.settings.advanced = 5;

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            tree.FindProperty("settings.power")!.Source.SetValue(7, "Set power");

            Assert.That(a.settings.power, Is.EqualTo(7));
            Assert.That(b.settings.power, Is.EqualTo(7));
            Assert.That(b.settings.advanced, Is.EqualTo(5), "members that were not edited keep their own value");
        }

        [Test]
        public void Ui_NestedClass_IsAFoldoutWithItsGroups()
        {
            var element = new NexylInspectorElement(new SerializedObject(NewTarget()));

            Assert.That(element.ViewOf("settings")!.Content, Is.InstanceOf<Foldout>());
            Assert.That(element.ViewOf("settings.Advanced")!.Content, Is.InstanceOf<Box>());
            Assert.That(element.ViewOf("settings.power")!.style.display.value, Is.EqualTo(DisplayStyle.None));
        }
    }
}
