using System.Collections.Generic;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Editor.Values;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>L3: what [ShowInInspector] members and parameterized buttons look like and how they refresh (P07-T03, D-063).</summary>
    internal sealed class MemberSemanticsTests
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
        }

        private MemberTestTarget NewTarget()
        {
            var go = new GameObject("member");
            _created.Add(go);
            return go.AddComponent<MemberTestTarget>();
        }

        [TestCase("Backed", true)]
        [TestCase("Pure", true)]
        [TestCase("transientCount", true)]
        [TestCase("PureMode", true)]
        [TestCase("PureTarget", true)]
        [TestCase("Label", false)]
        [TestCase("Doubled", false)]
        [TestCase("StaticCount", false)]
        [TestCase("Unsupported", false)]
        public void Members_AreShown_AndOnlyWritableOnesAreEnabled(string name, bool enabled)
        {
            using var tree = InspectorTree.Build(new SerializedObject(NewTarget()));
            new TreeEvaluator(tree).Refresh();

            var node = tree.FindProperty(name);
            Assert.That(node, Is.Not.Null, name + " is shown");
            Assert.That(node!.Source, Is.InstanceOf<MemberSource>());
            Assert.That(node.State.Enabled, Is.EqualTo(enabled), name);
        }

        [Test]
        public void Members_ComeAfterTheSerializedFields()
        {
            using var tree = InspectorTree.Build(new SerializedObject(NewTarget()));
            var order = new List<string>();
            for (var i = 0; i < tree.Root.Children.Count; i++)
            {
                order.Add(tree.Root.Children[i].Name);
            }

            Assert.That(order.IndexOf("lastReason"), Is.LessThan(order.IndexOf("transientCount")));
            Assert.That(order.IndexOf("Unsupported"), Is.LessThan(order.IndexOf("AddScore")), "buttons last");
        }

        [Test]
        public void Ui_UsesConcreteControls_AndShowsTheValues()
        {
            var target = NewTarget();
            target.PureMode = MemberTestTarget.Mode.Second;
            var element = new NexylInspectorElement(new SerializedObject(target));

            Assert.That(element.ViewOf("Backed")!.Content, Is.InstanceOf<IntegerField>());
            Assert.That(((FloatField)element.ViewOf("Pure")!.Content!).value, Is.EqualTo(0.5f));
            Assert.That(((EnumField)element.ViewOf("PureMode")!.Content!).value, Is.EqualTo(MemberTestTarget.Mode.Second));
            Assert.That(element.ViewOf("PureTarget")!.Content, Is.InstanceOf<ObjectField>());
            Assert.That(((IntegerField)element.ViewOf("StaticCount")!.Content!).value, Is.EqualTo(7));
            Assert.That(((TextField)element.ViewOf("Unsupported")!.Content!).value, Is.EqualTo(new Vector3(1f, 2f, 3f).ToString()));
            Assert.That(element.ViewOf("Doubled")!.Content!.enabledSelf, Is.False, "getter-only is read-only in the UI");
        }

        [Test]
        public void Ui_Refresh_PicksUpValuesChangedByCode()
        {
            var target = NewTarget();
            var element = new NexylInspectorElement(new SerializedObject(target));

            target.Pure = 9f;
            target.transientCount = 3;
            element.Refresh();

            Assert.That(((FloatField)element.ViewOf("Pure")!.Content!).value, Is.EqualTo(9f));
            Assert.That(((IntegerField)element.ViewOf("transientCount")!.Content!).value, Is.EqualTo(3));
        }

        [Test]
        public void Ui_MultiEdit_ShowsMixedValues()
        {
            var a = NewTarget();
            var b = NewTarget();
            b.Pure = 4f;
            var element = new NexylInspectorElement(new SerializedObject(new Object[] { a, b }));

            Assert.That(((FloatField)element.ViewOf("Pure")!.Content!).showMixedValue, Is.True);
            Assert.That(((IntegerField)element.ViewOf("Backed")!.Content!).showMixedValue, Is.False);
        }

        [Test]
        public void Ui_ParameterizedButton_HasAFieldPerParameter()
        {
            var element = new NexylInspectorElement(new SerializedObject(NewTarget()));
            var content = element.ViewOf("AddScore")!.Content!;

            Assert.That(content.Q<IntegerField>(), Is.Not.Null);
            Assert.That(content.Q<TextField>(), Is.Not.Null);
            Assert.That(content.Q<Button>().text, Is.EqualTo("Add score"));
        }

        [Test]
        public void ParameterizedButton_DefaultArguments_AreTheTypeDefaults()
        {
            using var tree = InspectorTree.Build(new SerializedObject(NewTarget()));
            var button = (ButtonNode)tree.Find("AddScore")!;

            Assert.That(button.Arguments, Is.EqualTo(new object[] { 0, string.Empty }));
        }
    }
}
