using System.Linq;
using System.Text.RegularExpressions;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Ui;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3: a broken drawer does not take the inspector down (ROADMAP P06, 2nd condition; FR-INS-03). The failing member
    /// falls back to Unity's PropertyField with an error box, the failure is logged once (NXL2001), every other member
    /// is drawn normally and stays editable.
    /// </summary>
    internal sealed class DrawerIsolationTests
    {
        private GameObject? _go;

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
            {
                Object.DestroyImmediate(_go);
            }
        }

        private IsolationTestTarget NewTarget()
        {
            _go = new GameObject("isolation");
            return _go.AddComponent<IsolationTestTarget>();
        }

        private static DrawerChain ChainWith(IInspectorDrawer broken) => new DrawerChain(DrawerChain.Default.Drawers.Concat(new[] { broken }));

        [TestCase(false, TestName = "Isolation_DrawerThrowsInCreate_OnlyThatMemberFallsBack")]
        [TestCase(true, TestName = "Isolation_DrawerThrowsInCanDraw_OnlyThatMemberFallsBack")]
        public void Isolation_BrokenDrawer_OnlyThatMemberFallsBack(bool throwInCanDraw)
        {
            var target = NewTarget();
            LogAssert.Expect(LogType.Error, new Regex("NXL2001 Drawer .*ThrowingDrawer failed on '.*IsolationTestTarget.boom'"));

            var element = new NexylInspectorElement(new SerializedObject(target), ChainWith(new ThrowingDrawer("boom", throwInCanDraw)));

            var boom = element.ViewOf("boom")!;
            Assert.That(boom.Content!.name, Is.EqualTo(DrawerChain.FallbackElementName));
            Assert.That(boom.Content.Q<HelpBox>(DrawerChain.ErrorElementName), Is.Not.Null);
            Assert.That(boom.Content.Q<PropertyField>(), Is.Not.Null);
            Assert.That(boom.Content.enabledSelf, Is.False, "the [ReadOnly] state still applies to the fallback");

            var neighbour = element.ViewOf("neighbour")!;
            Assert.That(neighbour.Content, Is.InstanceOf<IntegerField>());
            Assert.That(neighbour.Content!.Q<HelpBox>(DrawerChain.ErrorElementName), Is.Null);
            Assert.That(element.ViewOf("Group")!.Content!.Q(NodeView.MessagesName), Is.Not.Null, "the group and its member are drawn");
            Assert.That(element.ViewOf("grouped"), Is.Not.Null);
        }

        [Test]
        public void Isolation_AfterFailure_NeighbourStaysEditable()
        {
            var target = NewTarget();
            LogAssert.Expect(LogType.Error, new Regex("NXL2001"));
            var element = new NexylInspectorElement(new SerializedObject(target), ChainWith(new ThrowingDrawer("boom", false)));

            element.Tree.FindProperty("neighbour")!.Source.SetValue(42, "Set neighbour");
            element.Tree.FindProperty("boom")!.Source.SetValue(7, "Set boom");

            Assert.That(target.neighbour, Is.EqualTo(42));
            Assert.That(target.boom, Is.EqualTo(7), "the fallback member keeps its data path");
        }

        [Test]
        public void Isolation_SameFailureTwice_IsLoggedOnce()
        {
            var target = NewTarget();
            var chain = ChainWith(new ThrowingDrawer("boom", false));
            LogAssert.Expect(LogType.Error, new Regex("NXL2001"));

            new NexylInspectorElement(new SerializedObject(target), chain);
            new NexylInspectorElement(new SerializedObject(target), chain);

            LogAssert.NoUnexpectedReceived();
        }
    }
}
