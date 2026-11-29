using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>L3 tests of the property tree and the Unity-serialized value source (P06-T03, FR-INS-01, FR-INS-02).</summary>
    internal sealed class InspectorTreeTests
    {
        private readonly List<Object> _created = new List<Object>();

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
            Undo.ClearAll();
        }

        private T NewComponent<T>() where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            _created.Add(go);
            return go.AddComponent<T>();
        }

        private static string Dump(InspectorNode node)
        {
            return string.Join(",", node.Children.Select(c => c switch
            {
                GroupNode g => g.Kind + ":" + g.Label + "[" + Dump(g) + "]",
                ButtonNode b => "()" + b.Method,
                _ => c.Name,
            }));
        }

        [Test]
        public void Build_SingleTarget_FollowsSerializedOrderGroupsAndButtons()
        {
            var target = NewComponent<TreeTestTarget>();

            using var tree = InspectorTree.Build(new SerializedObject(target));

            Assert.That(Dump(tree.Root), Is.EqualTo("m_Script,health,title,Box:Stats[speed,armor],secret,showAdvanced,healCount,()Heal"));
            Assert.That(tree.FindProperty("m_Script")!.IsScriptField, Is.True);
            Assert.That(tree.Find("Heal")!.Label, Is.EqualTo("Heal"));
            Assert.That(tree.FindProperty("health")!.Label, Is.EqualTo("Health"));
        }

        [Test]
        public void Build_TypeWithGeneratedLayout_UsesGeneratedSource()
        {
            var target = NewComponent<TreeTestTarget>();

            using var tree = InspectorTree.Build(new SerializedObject(target));

            Assert.That(tree.Type.Layout.Source, Is.EqualTo(LayoutSource.Generated));
            Assert.That(tree.Type.HasNexylAttributes, Is.True);
            Assert.That(tree.Type.Issues, Is.Empty);
        }

        [Test]
        public void Build_ScriptableObject_BuildsHorizontalGroup()
        {
            var asset = ScriptableObject.CreateInstance<AssetTestTarget>();
            _created.Add(asset);

            using var tree = InspectorTree.Build(new SerializedObject(asset));

            Assert.That(Dump(tree.Root), Is.EqualTo("m_Script,Horizontal:Row[left,right],reference"));
        }

        [Test]
        public void MultiEdit_DifferentValues_ReportsMixedAndReadsEachTarget()
        {
            var a = NewComponent<TreeTestTarget>();
            var b = NewComponent<TreeTestTarget>();
            b.health = 99;

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            var health = tree.FindProperty("health")!.Source;

            Assert.That(health.TargetCount, Is.EqualTo(2));
            Assert.That(health.HasMixedValue, Is.True);
            Assert.That(health.GetValue(0), Is.EqualTo(10));
            Assert.That(health.GetValue(1), Is.EqualTo(99));
        }

        [Test]
        public void MultiEdit_SetValue_WritesEveryTargetAsOneUndoStep()
        {
            var a = NewComponent<TreeTestTarget>();
            var b = NewComponent<TreeTestTarget>();
            b.health = 99;
            Undo.IncrementCurrentGroup();

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            var health = tree.FindProperty("health")!.Source;
            health.SetValue(5, "Set health");

            Assert.That(a.health, Is.EqualTo(5));
            Assert.That(b.health, Is.EqualTo(5));
            Assert.That(health.HasMixedValue, Is.False);

            Undo.PerformUndo();

            Assert.That(a.health, Is.EqualTo(10));
            Assert.That(b.health, Is.EqualTo(99));

            Undo.PerformRedo();

            Assert.That(a.health, Is.EqualTo(5));
            Assert.That(b.health, Is.EqualTo(5));
        }

        [Test]
        public void Accessor_PartialAndNonPartialTypes_ReadPrivateConditions()
        {
            var partialTarget = NewComponent<TreeTestTarget>();
            partialTarget.showAdvanced = true;
            var plainTarget = NewComponent<NonPartialTestTarget>();
            plainTarget.Locked = true;

            var partialType = InspectedTypeCache.Get(typeof(TreeTestTarget));
            var plainType = InspectedTypeCache.Get(typeof(NonPartialTestTarget));

            Assert.That(partialType.Access.TryGetBool(partialTarget, "showAdvanced", out var shown) && shown, Is.True);
            Assert.That(plainType.Access.TryGetBool(plainTarget, "locked", out var locked) && locked, Is.True, "private field via reflection");
            Assert.That(plainType.Access.TryGetBool(plainTarget, "IsLocked", out var viaMethod) && viaMethod, Is.True, "private method via reflection");
            Assert.That(plainType.Access.TryGetBool(plainTarget, "Locked", out var viaProperty) && viaProperty, Is.True);
            Assert.That(plainType.Access.TryGetBool(plainTarget, "missing", out _), Is.False);
            Assert.That(partialType.Access.TryInvoke(partialTarget, "Heal"), Is.True);
            Assert.That(partialTarget.healCount, Is.EqualTo(1));
        }
    }
}
