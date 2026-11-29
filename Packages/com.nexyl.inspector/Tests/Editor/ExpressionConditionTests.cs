using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Expressions;
using Nexyl.Inspector.Editor.Layout;
using Nexyl.Inspector.Editor.Processors;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>L3: "@..." conditions in Unity (P07-T02, FR-INS-07, D-062): generated and reflected readers, multi-edit, errors.</summary>
    internal sealed class ExpressionConditionTests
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

        private T New<T>() where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            _created.Add(go);
            return go.AddComponent<T>();
        }

        private static InspectorTree Evaluated(params Object[] targets)
        {
            var tree = InspectorTree.Build(new SerializedObject(targets));
            new TreeEvaluator(tree).Refresh();
            return tree;
        }

        private static NodeState State(InspectorTree tree, string name) => tree.Find(name)!.State;

        [Test]
        public void ShowIf_Expression_FollowsTheMembers()
        {
            var target = New<ExpressionTestTarget>();
            using (var hidden = Evaluated(target))
            {
                Assert.That(State(hidden, "bossOnly").Visible, Is.False, "isBoss is false");
            }

            target.isBoss = true;
            using (var shown = Evaluated(target))
            {
                Assert.That(State(shown, "bossOnly").Visible, Is.True);
            }

            target.hp = 0;
            using var dead = Evaluated(target);
            Assert.That(State(dead, "bossOnly").Visible, Is.False, "hp > 0 is false");
        }

        [Test]
        public void EnableIf_EnumLiterals_SimpleAndQualified()
        {
            var target = New<ExpressionTestTarget>();
            using (var slow = Evaluated(target))
            {
                Assert.That(State(slow, "fastOnly").Enabled, Is.False);
                Assert.That(State(slow, "fastQualified").Enabled, Is.False);
            }

            target.mode = ExpressionTestTarget.Mode.Fast;
            using var fast = Evaluated(target);
            Assert.That(State(fast, "fastOnly").Enabled, Is.True);
            Assert.That(State(fast, "fastQualified").Enabled, Is.True);
        }

        [Test]
        public void InfoBox_VisibleIf_UsesUnityNullForObjects()
        {
            var target = New<ExpressionTestTarget>();
            using (var empty = Evaluated(target))
            {
                Assert.That(State(empty, "info").Messages.Count, Is.EqualTo(1));
            }

            var prefab = new GameObject("prefab");
            _created.Add(prefab);
            target.prefab = prefab;
            using (var assigned = Evaluated(target))
            {
                Assert.That(State(assigned, "info").Messages, Is.Empty);
            }

            Object.DestroyImmediate(prefab);
            using var destroyed = Evaluated(target);
            Assert.That(State(destroyed, "info").Messages.Count, Is.EqualTo(1), "a destroyed object is null for Unity");
        }

        [Test]
        public void HideIf_NestedFieldPath_AndPrivateProperty()
        {
            var target = New<ExpressionTestTarget>();
            using (var tree = Evaluated(target))
            {
                Assert.That(State(tree, "armorLow").Visible, Is.True);
                Assert.That(State(tree, "named").Visible, Is.False, "title is 'Orc' and Level is 2");
            }

            target.stats.armor = 5;
            target.hp = 15;
            using var changed = Evaluated(target);
            Assert.That(State(changed, "armorLow").Visible, Is.False);
            Assert.That(State(changed, "named").Visible, Is.True, "Level is 3");
        }

        [Test]
        public void NestedPath_NullObjectInTheMiddle_KeepsTheDefault()
        {
            var target = New<ExpressionTestTarget>();
            target.stats = null!; // a missing value: the condition is unknown, so nothing is hidden (D-060 1.)
            using var tree = Evaluated(target);
            Assert.That(State(tree, "armorLow").Visible, Is.True);
        }

        [Test]
        public void MultiEdit_Expression_RequiresTrueOnEveryObject()
        {
            var a = New<ExpressionTestTarget>();
            var b = New<ExpressionTestTarget>();
            a.isBoss = true;
            using (var mixed = Evaluated(a, b))
            {
                Assert.That(State(mixed, "bossOnly").Visible, Is.False);
            }

            b.isBoss = true;
            using var both = Evaluated(a, b);
            Assert.That(State(both, "bossOnly").Visible, Is.True);
        }

        [Test]
        public void NonPartialType_PrivateMembers_AreReadWithCompiledDelegates()
        {
            var target = New<NonPartialExpressionTarget>();
            using (var tree = Evaluated(target))
            {
                Assert.That(State(tree, "gated").Visible, Is.True);
            }

            target.Hp = 2;
            using var low = Evaluated(target);
            Assert.That(State(low, "gated").Visible, Is.False);
        }

        [Test]
        public void GeneratedAndReflectedReaders_GiveTheSameResults()
        {
            Assert.That(InspectedTypeCache.GeneratedLayoutClasses().TryGetValue(typeof(ExpressionTestTarget), out var layoutClass), Is.True);
            var generated = GeneratedLayout.TryBind(layoutClass!);
            Assert.That(generated!.HasNumbers && generated.HasEnums && generated.HasStrings && generated.HasObjects, Is.True, "format 2 readers");

            var target = New<ExpressionTestTarget>();
            target.isBoss = true;
            target.mode = ExpressionTestTarget.Mode.Fast;
            var withGenerated = new MemberAccessor(typeof(ExpressionTestTarget), generated);
            var reflectionOnly = new MemberAccessor(typeof(ExpressionTestTarget), null);
            var texts = new[]
            {
                "@hp > 0 && isBoss", "@mode == Mode.Fast", "@prefab == null", "@stats.armor >= 5", "@title != 'Orc' || Level > 2",
                "@title == 'Orc' && hp == 10",
            };

            foreach (var text in texts)
            {
                var g = ExprBinder.Compile(text, withGenerated, out var e1);
                var r = ExprBinder.Compile(text, reflectionOnly, out var e2);
                Assert.That(e1 == null && e2 == null, Is.True, text + ": " + (e1 ?? e2));
                Assert.That(g!.TryEvaluate(target, withGenerated, out var gv), Is.True, text);
                Assert.That(r!.TryEvaluate(target, reflectionOnly, out var rv), Is.True, text);
                Assert.That(gv, Is.EqualTo(rv), text);
            }
        }

        [Test]
        public void InvalidExpressions_AreReportedOnce_AndHideNothing()
        {
            var type = InspectedTypeCache.Get(typeof(BrokenExpressionTarget));
            var codes = type.Issues.Select(i => i.Code).ToList();

            Assert.That(codes, Does.Contain(InspectorDiagnosticCodes.ExpressionSyntax));
            Assert.That(codes.Count(c => c == InspectorDiagnosticCodes.ExpressionBinding), Is.EqualTo(3));
            Assert.That(codes, Does.Not.Contain(InspectorDiagnosticCodes.ExpressionNotSupported));
            Assert.That(type.Issues.Single(i => i.Message.Contains("'@prefab.name == 'x''")).Message, Does.Contain("Unity object"));
            Assert.That(type.Issues.Single(i => i.Code == InspectorDiagnosticCodes.ExpressionSyntax).Message, Does.Contain("column"));

            using var tree = Evaluated(New<BrokenExpressionTarget>());
            Assert.That(State(tree, "syntax").Visible, Is.True);
            Assert.That(State(tree, "unknown").Visible, Is.True);
            Assert.That(State(tree, "mismatch").Enabled, Is.True);
            Assert.That(State(tree, "throughUnityObject").Visible, Is.True);
        }
    }
}
