using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3, ROADMAP P06 1st condition: every wave 1 attribute (FR-INS-04) under the write rule (FR-INS-05), in three
    /// branches each: Undo/Redo, prefab override (whole field, D-031) and multi-object editing. For display
    /// attributes (conditions, ReadOnly, Required, InfoBox, groups) the edited member is the attributed field itself,
    /// so the test proves that the attribute does not break writing it; Button and OnValueChanged also check the
    /// effect of the method call.
    /// </summary>
    internal sealed class AttributeWriteRuleTests
    {
        private const string Folder = "Assets/NexylInspectorTests_Temp";

        // A method, not a static field: no static state (D-052).
        private static string[] Attributes() => new[]
        {
            "ShowIf", "HideIf", "EnableIf", "DisableIf", "ReadOnly", "Button", "FoldoutGroup", "BoxGroup", "HorizontalGroup",
            "Required", "InfoBox", "OnValueChanged",
        };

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

        [TestCaseSource(nameof(Attributes))]
        public void UndoRedo_Attribute_RevertsAndReappliesTheEdit(string attribute)
        {
            var target = NewTarget();
            var before = Snapshot(target);
            Undo.IncrementCurrentGroup();

            using var tree = InspectorTree.Build(new SerializedObject(target));
            Act(tree, attribute, 0);
            var after = Snapshot(target);
            Assert.That(after, Is.Not.EqualTo(before), "the action changed the object");
            AssertEffect(target, attribute, 0);

            Undo.PerformUndo();
            Assert.That(Snapshot(target), Is.EqualTo(before), "Undo reverts the edit and its effects in one step");

            Undo.PerformRedo();
            Assert.That(Snapshot(target), Is.EqualTo(after), "Redo reapplies it");
        }

        [TestCaseSource(nameof(Attributes))]
        public void PrefabOverride_Attribute_RecordsTheFieldOnTheInstanceOnly(string attribute)
        {
            var instance = NewPrefabInstance(out var asset);

            using var tree = InspectorTree.Build(new SerializedObject(instance));
            Act(tree, attribute, 0);

            var modified = PrefabUtility.GetPropertyModifications(instance.gameObject)
                .Where(m => m.target is AttributeMatrixTarget)
                .Select(m => m.propertyPath)
                .ToList();
            foreach (var path in ExpectedPaths(attribute))
            {
                Assert.That(modified, Does.Contain(path), attribute + ": override of " + path);
            }

            Assert.That(Snapshot(asset), Is.EqualTo(Snapshot(NewTarget())), "the prefab asset itself is unchanged");
        }

        [TestCaseSource(nameof(Attributes))]
        public void MultiEdit_Attribute_WritesEverySelectedObject(string attribute)
        {
            var a = NewTarget();
            var b = NewTarget();
            b.left = 100;
            b.toggle = true;

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            Act(tree, attribute, 1);

            AssertEffect(a, attribute, 1);
            AssertEffect(b, attribute, 1);
            Assert.That(b.toggle, Is.True, "members that were not edited keep their own value");
            Assert.That(a.toggle, Is.False);
        }

        // The edit per attribute: Button presses; every other attribute edits its own member through the source,
        // OnValueChanged also runs its callback (the UI path calls the same InspectorActions method).
        private void Act(InspectorTree tree, string attribute, int variant)
        {
            if (attribute == "Button")
            {
                InspectorActions.InvokeButton(tree, (ButtonNode)tree.Find("Press")!);
                return;
            }

            var member = Member(attribute);
            var node = tree.FindProperty(member)!;
            if (attribute == "Required")
            {
                var go = new GameObject("required-" + variant);
                _created.Add(go);
                node.Source.SetValue(go, "Set " + member);
                return;
            }

            node.Source.SetValue(NewValue(variant), "Set " + member);
            if (attribute == "OnValueChanged")
            {
                InspectorActions.NotifyValueChanged(tree, node);
            }
        }

        private static void AssertEffect(AttributeMatrixTarget target, string attribute, int variant)
        {
            switch (attribute)
            {
                case "Button":
                    Assert.That(target.pressed, Is.EqualTo(1));
                    break;
                case "Required":
                    Assert.That(target.required, Is.Not.Null);
                    break;
                case "OnValueChanged":
                    Assert.That(target.watched, Is.EqualTo(NewValue(variant)));
                    Assert.That(target.watchedTwice, Is.EqualTo(NewValue(variant) * 2), "the callback ran");
                    break;
                default:
                    var field = typeof(AttributeMatrixTarget).GetField(Member(attribute))!;
                    Assert.That(field.GetValue(target), Is.EqualTo(NewValue(variant)), attribute);
                    break;
            }
        }

        private static IEnumerable<string> ExpectedPaths(string attribute)
        {
            switch (attribute)
            {
                case "Button": return new[] { "pressed" };
                case "OnValueChanged": return new[] { "watched", "watchedTwice" };
                default: return new[] { Member(attribute) };
            }
        }

        private static string Member(string attribute)
        {
            switch (attribute)
            {
                case "ShowIf": return "shown";
                case "HideIf": return "hidden";
                case "EnableIf": return "enabledWhen";
                case "DisableIf": return "disabledWhen";
                case "ReadOnly": return "readOnly";
                case "Required": return "required";
                case "InfoBox": return "info";
                case "OnValueChanged": return "watched";
                case "FoldoutGroup": return "folded";
                case "BoxGroup": return "boxed";
                case "HorizontalGroup": return "right";
                default: return attribute;
            }
        }

        private static int NewValue(int variant) => 40 + variant;

        private static string Snapshot(AttributeMatrixTarget t) => JsonUtility.ToJson(t);

        private AttributeMatrixTarget NewTarget()
        {
            var go = new GameObject("matrix");
            _created.Add(go);
            return go.AddComponent<AttributeMatrixTarget>();
        }

        private AttributeMatrixTarget NewPrefabInstance(out AttributeMatrixTarget asset)
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "NexylInspectorTests_Temp");
            }

            var source = new GameObject("matrix-prefab");
            source.AddComponent<AttributeMatrixTarget>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(source, Folder + "/Matrix.prefab");
            Object.DestroyImmediate(source);
            asset = prefab.GetComponent<AttributeMatrixTarget>();
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            _created.Add(instance);
            return instance.GetComponent<AttributeMatrixTarget>();
        }
    }
}
