using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Layout;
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
    /// <summary>L3: what each wave 1 attribute does to the node state and the UI (P06-T05, FR-INS-04).</summary>
    internal sealed class AttributeSemanticsTests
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

        private AttributeMatrixTarget NewTarget(bool toggle = false)
        {
            var go = new GameObject("matrix");
            _created.Add(go);
            var t = go.AddComponent<AttributeMatrixTarget>();
            t.toggle = toggle;
            return t;
        }

        private static InspectorTree Evaluated(params Object[] targets)
        {
            var tree = InspectorTree.Build(new SerializedObject(targets));
            new TreeEvaluator(tree).Refresh();
            return tree;
        }

        private static NodeState State(InspectorTree tree, string name) => tree.Find(name)!.State;

        [TestCase(false, false, true, false, true)]
        [TestCase(true, true, false, true, false)]
        public void Conditions_FollowTheToggle(bool toggle, bool shown, bool hidden, bool enabledWhen, bool disabledWhen)
        {
            using var tree = Evaluated(NewTarget(toggle));

            Assert.That(State(tree, "shown").Visible, Is.EqualTo(shown), "ShowIf");
            Assert.That(State(tree, "hidden").Visible, Is.EqualTo(hidden), "HideIf");
            Assert.That(State(tree, "enabledWhen").Enabled, Is.EqualTo(enabledWhen), "EnableIf");
            Assert.That(State(tree, "disabledWhen").Enabled, Is.EqualTo(disabledWhen), "DisableIf");
        }

        [Test]
        public void Conditions_MultiEditMixed_RequireTrueOnEveryObject()
        {
            using var tree = Evaluated(NewTarget(true), NewTarget(false));

            Assert.That(State(tree, "shown").Visible, Is.False, "ShowIf: not true on every object");
            Assert.That(State(tree, "hidden").Visible, Is.True, "HideIf: not true on every object");
            Assert.That(State(tree, "enabledWhen").Enabled, Is.False);
            Assert.That(State(tree, "disabledWhen").Enabled, Is.True);
        }

        [Test]
        public void ReadOnly_AndScriptField_AreDisabled()
        {
            using var tree = Evaluated(NewTarget());

            Assert.That(State(tree, "readOnly").Enabled, Is.False);
            Assert.That(State(tree, "readOnly").Visible, Is.True);
            Assert.That(State(tree, "m_Script").Enabled, Is.False);
            Assert.That(State(tree, "toggle").Enabled, Is.True);
        }

        [Test]
        public void Required_EmptyOnAnyObject_ShowsAnError()
        {
            var a = NewTarget();
            var b = NewTarget();
            a.required = a.gameObject;

            using (var single = Evaluated(a))
            {
                Assert.That(State(single, "required").Messages, Is.Empty);
            }

            using var mixed = Evaluated(a, b);
            var message = State(mixed, "required").Messages.Single();
            Assert.That(message.Type, Is.EqualTo(InfoMessageType.Error));
            Assert.That(message.Text, Is.EqualTo("Required is required."));
        }

        [TestCase(false, 1)]
        [TestCase(true, 2)]
        public void InfoBox_VisibleIf_AddsTheConditionalMessage(bool toggle, int expected)
        {
            using var tree = Evaluated(NewTarget(toggle));
            var messages = State(tree, "info").Messages;

            Assert.That(messages.Count, Is.EqualTo(expected));
            Assert.That(messages[0].Text, Is.EqualTo("Always shown"));
            if (expected == 2)
            {
                Assert.That(messages[1].Type, Is.EqualTo(InfoMessageType.Warning));
            }
        }

        [Test]
        public void Refresh_Twice_DoesNotChangeMessageVersion()
        {
            using var tree = Evaluated(NewTarget(true));
            var evaluator = new TreeEvaluator(tree);
            evaluator.Refresh();
            var version = State(tree, "info").MessagesVersion;

            evaluator.Refresh();

            Assert.That(State(tree, "info").MessagesVersion, Is.EqualTo(version), "an unchanged state does not touch the UI");
        }

        [Test]
        public void Groups_AndButton_AreDrawnWithTheirKindAndLabel()
        {
            var target = NewTarget();
            EditorPrefs.DeleteKey(GroupDrawer.FoldoutPrefsPrefix + typeof(AttributeMatrixTarget).FullName + ".Fold");

            var element = new NexylInspectorElement(new SerializedObject(target));

            Assert.That(((GroupNode)element.Tree.Find("Fold")!).Kind, Is.EqualTo(GroupKind.Foldout));
            Assert.That(element.ViewOf("Fold")!.Content, Is.InstanceOf<Foldout>());
            Assert.That(((Foldout)element.ViewOf("Fold")!.Content!).value, Is.True, "FoldoutGroup(expanded: true) default");
            Assert.That(element.ViewOf("Box")!.Content, Is.InstanceOf<Box>());
            Assert.That(element.ViewOf("Row")!.Content!.resolvedStyle.flexDirection == FlexDirection.Row
                        || element.ViewOf("Row")!.Content!.style.flexDirection.value == FlexDirection.Row, Is.True);
            Assert.That(element.ViewOf("right")!.style.width.value.unit, Is.EqualTo(LengthUnit.Percent), "HorizontalGroup width 0.3");
            Assert.That(element.ViewOf("Press")!.Content, Is.InstanceOf<Button>());
            Assert.That(((Button)element.ViewOf("Press")!.Content!).text, Is.EqualTo("Press me"));
            Assert.That(element.ViewOf("shown")!.style.display.value, Is.EqualTo(DisplayStyle.None), "ShowIf applied to the UI");
            Assert.That(element.ViewOf("readOnly")!.Content!.enabledSelf, Is.False, "ReadOnly applied to the UI");
        }

        [Test]
        public void FieldLevelDrawer_OutsideTheNexylInspector_EvaluatesTheField()
        {
            var target = NewTarget(false);
            var so = new SerializedObject(target);

            var hidden = NexylAttributePropertyDrawer.FieldState.Create(so.FindProperty("shown"), typeof(AttributeMatrixTarget).GetField("shown"));
            hidden.Refresh();
            var readOnly = NexylAttributePropertyDrawer.FieldState.Create(so.FindProperty("readOnly"), typeof(AttributeMatrixTarget).GetField("readOnly"));
            readOnly.Refresh();

            Assert.That(hidden.Node.State.Visible, Is.False);
            Assert.That(readOnly.Node.State.Enabled, Is.False);
        }

        [Test]
        public void FieldLevelDrawer_ImguiHeight_CollapsesHiddenFields()
        {
            var target = NewTarget(false);
            var so = new SerializedObject(target);

            var hiddenHeight = EditorGUI.GetPropertyHeight(so.FindProperty("shown"), true);
            target.toggle = true;
            so.Update();
            var shownHeight = EditorGUI.GetPropertyHeight(so.FindProperty("shown"), true);

            Assert.That(hiddenHeight, Is.LessThanOrEqualTo(0f), "Unity resolved the Nexyl attribute drawer and it hides the field");
            Assert.That(shownHeight, Is.GreaterThanOrEqualTo(EditorGUIUtility.singleLineHeight));
        }
    }
}
