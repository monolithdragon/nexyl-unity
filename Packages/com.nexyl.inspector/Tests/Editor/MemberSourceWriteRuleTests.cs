using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Values;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3, ROADMAP P07 ("editing non-serialized members is Undo-capable", R-18): every new member kind (FR-INS-06)
    /// under the write rule in three branches: Undo/Redo, prefab instance, multi-object editing. Members without
    /// serialized state do not exist in a prefab, so their prefab branch proves that the instance is written and the
    /// asset is not; serialized effects (a property's backing field, a button's field) must become overrides.
    /// </summary>
    internal sealed class MemberSourceWriteRuleTests
    {
        private const string Folder = "Assets/NexylMemberTests_Temp";

        // A method, not a static field: no static state (D-052).
        private static string[] Kinds() => new[] { "Backed", "Pure", "transientCount", "PureMode", "PureTarget", "AddScore" };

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

        [TestCaseSource(nameof(Kinds))]
        public void UndoRedo_Member_RevertsAndReappliesTheEdit(string kind)
        {
            var target = NewTarget();
            var before = Read(target, kind);
            Undo.IncrementCurrentGroup();

            using var tree = InspectorTree.Build(new SerializedObject(target));
            Act(tree, kind, 0);
            Undo.IncrementCurrentGroup();
            var after = Read(target, kind);
            Assert.That(after, Is.Not.EqualTo(before), "the edit changed the member");

            Undo.PerformUndo();
            Assert.That(Read(target, kind), Is.EqualTo(before), "Undo reverts the edit");

            Undo.PerformRedo();
            Assert.That(Read(target, kind), Is.EqualTo(after), "Redo reapplies it");
        }

        [Test]
        public void UndoRedo_TwoEdits_StepBackOneAtATime()
        {
            var target = NewTarget();
            Undo.IncrementCurrentGroup();
            using var tree = InspectorTree.Build(new SerializedObject(target));
            var source = tree.FindProperty("Pure")!.Source;

            source.SetValue(1f, "first");
            Undo.IncrementCurrentGroup();
            source.SetValue(2f, "second");
            Undo.IncrementCurrentGroup();

            Undo.PerformUndo();
            Assert.That(target.Pure, Is.EqualTo(1f));
            Undo.PerformUndo();
            Assert.That(target.Pure, Is.EqualTo(0.5f));
            Undo.PerformRedo();
            Undo.PerformRedo();
            Assert.That(target.Pure, Is.EqualTo(2f));
        }

        [Test]
        public void UnrelatedUndo_DoesNotOverwriteAMemberChangedByCode()
        {
            var target = NewTarget();
            Undo.IncrementCurrentGroup();
            using var tree = InspectorTree.Build(new SerializedObject(target));
            tree.FindProperty("Pure")!.Source.SetValue(1f, "edit");
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(target, "unrelated");
            target.score = 9;
            Undo.IncrementCurrentGroup();
            target.Pure = 3f; // changed by game code, outside the inspector

            Undo.PerformUndo(); // reverts only the unrelated step

            Assert.That(target.score, Is.EqualTo(0));
            Assert.That(target.Pure, Is.EqualTo(3f), "the proxy entry did not change, so the member is not written back");
        }

        [TestCaseSource(nameof(Kinds))]
        public void PrefabInstance_Member_WritesTheInstanceAndRecordsSerializedEffects(string kind)
        {
            var instance = NewPrefabInstance(out var asset);

            using var tree = InspectorTree.Build(new SerializedObject(instance));
            Act(tree, kind, 0);

            Assert.That(Read(instance, kind), Is.EqualTo(Expected(kind, 0)));
            var modified = PrefabUtility.GetPropertyModifications(instance.gameObject)
                .Where(m => m.target is MemberTestTarget)
                .Select(m => m.propertyPath)
                .ToList();
            foreach (var path in SerializedEffects(kind))
            {
                Assert.That(modified, Does.Contain(path), kind + ": override of " + path);
            }

            Assert.That(Read(asset, kind), Is.EqualTo(Read(NewTarget(), kind)), "the prefab asset itself is unchanged");
        }

        [TestCaseSource(nameof(Kinds))]
        public void MultiEdit_Member_WritesEverySelectedObject(string kind)
        {
            var a = NewTarget();
            var b = NewTarget();
            b.lastReason = "keep";

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            Act(tree, kind, 1);

            Assert.That(Read(a, kind), Is.EqualTo(Expected(kind, 1)));
            Assert.That(Read(b, kind), Is.EqualTo(Expected(kind, 1)));
            if (kind != "AddScore")
            {
                Assert.That(b.lastReason, Is.EqualTo("keep"), "members that were not edited keep their own value");
            }
        }

        private void Act(InspectorTree tree, string kind, int variant)
        {
            if (kind == "AddScore")
            {
                var button = (ButtonNode)tree.Find("AddScore")!;
                Assert.That(button.HasParameters, Is.True);
                button.Arguments[0] = 5 + variant;
                button.Arguments[1] = "bonus" + variant;
                InspectorActions.InvokeButton(tree, button);
                return;
            }

            var node = tree.FindProperty(kind)!;
            Assert.That(node.Source, Is.InstanceOf<MemberSource>(), kind);
            node.Source.SetValue(Value(kind, variant), "Set " + kind);
        }

        private object? Value(string kind, int variant)
        {
            switch (kind)
            {
                case "Backed": return 40 + variant;
                case "Pure": return 2.5f + variant;
                case "transientCount": return 7 + variant;
                case "PureMode": return (long)MemberTestTarget.Mode.Second;
                default:
                    var go = new GameObject("member-target-" + variant);
                    _created.Add(go);
                    _lastObject = go;
                    return go;
            }
        }

        private GameObject? _lastObject;

        private object? Expected(string kind, int variant)
        {
            switch (kind)
            {
                case "Backed": return 40 + variant;
                case "Pure": return 2.5f + variant;
                case "transientCount": return 7 + variant;
                case "PureMode": return MemberTestTarget.Mode.Second;
                case "PureTarget": return _lastObject;
                default: return (5 + variant) + "|bonus" + variant;
            }
        }

        private static object? Read(MemberTestTarget t, string kind)
        {
            switch (kind)
            {
                case "Backed": return t.Backed;
                case "Pure": return t.Pure;
                case "transientCount": return t.transientCount;
                case "PureMode": return t.PureMode;
                case "PureTarget": return t.PureTarget;
                default: return t.score + "|" + t.lastReason;
            }
        }

        private static IEnumerable<string> SerializedEffects(string kind)
        {
            switch (kind)
            {
                case "Backed": return new[] { "backing" };
                case "AddScore": return new[] { "score", "lastReason" };
                default: return new string[0];
            }
        }

        private MemberTestTarget NewTarget()
        {
            var go = new GameObject("member");
            _created.Add(go);
            return go.AddComponent<MemberTestTarget>();
        }

        private MemberTestTarget NewPrefabInstance(out MemberTestTarget asset)
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "NexylMemberTests_Temp");
            }

            var source = new GameObject("member-prefab");
            source.AddComponent<MemberTestTarget>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(source, Folder + "/Member.prefab");
            Object.DestroyImmediate(source);
            asset = prefab.GetComponent<MemberTestTarget>();
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            _created.Add(instance);
            return instance.GetComponent<MemberTestTarget>();
        }
    }
}
