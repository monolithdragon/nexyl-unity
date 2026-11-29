using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>L1 tests of the Unity-independent inspector layout (P06-T03, FR-INS-01).</summary>
    internal sealed class TypeLayoutTests
    {
        [Test]
        public void FromRows_FieldsMethodsAndAttributes_AreParsedInOrder()
        {
            var layout = TypeLayout.FromRows("Game.Player", LayoutSource.Generated, new List<string?[]>
            {
                new string?[] { "field", "speed" },
                new string?[] { "attr", "speed", "ShowIf", "isMoving", null, null },
                new string?[] { "attr", "speed", "BoxGroup", "Movement", "true", null },
                new string?[] { "method", "Jump" },
                new string?[] { "attr", "Jump", "Button", "Jump now", null, null },
            });

            Assert.That(layout.Members.Select(m => m.Name), Is.EqualTo(new[] { "speed", "Jump" }));
            Assert.That(layout.Members[0].Attributes.Select(a => a.Kind), Is.EqualTo(new[] { AttributeKind.ShowIf, AttributeKind.BoxGroup }));
            Assert.That(layout.Members[0].Attributes[0].ReferencedMember, Is.EqualTo("isMoving"));
            Assert.That(layout.Members[1].IsMethod && layout.Members[1].IsButton, Is.True);
            Assert.That(layout.Members[1].Find(AttributeKind.Button)!.Arg0, Is.EqualTo("Jump now"));
        }

        [Test]
        public void FromRows_UnknownRowsAndOrphanAttributes_AreIgnored()
        {
            var layout = TypeLayout.FromRows("T", LayoutSource.Generated, new List<string?[]>
            {
                new string?[] { "future-row", "x" },
                new string?[] { "attr", "missing", "ShowIf", "flag", null, null },
                new string?[] { "field", "a" },
                new string?[] { "attr", "a", "SomethingNew", "1", null, null },
                new string?[] { "attr" },
            });

            Assert.That(layout.Members.Select(m => m.Name), Is.EqualTo(new[] { "a" }));
            Assert.That(layout.Members[0].Attributes.Single().Kind, Is.EqualTo(AttributeKind.Unknown));
            Assert.That(layout.Members[0].Attributes.Single().KindName, Is.EqualTo("SomethingNew"));
        }

        [TestCase("true", false, true)]
        [TestCase("false", true, false)]
        [TestCase(null, true, true)]
        [TestCase("garbage", false, false)]
        public void Arg1AsBool_ParsesOrDefaults(string? text, bool defaultValue, bool expected)
        {
            Assert.That(new AttributeSpec("FoldoutGroup", "G", text, null).Arg1AsBool(defaultValue), Is.EqualTo(expected));
        }

        [Test]
        public void Arg1AsFloat_IsCultureInvariant()
        {
            Assert.That(new AttributeSpec("HorizontalGroup", "Row", "0.25", null).Arg1AsFloat(0f), Is.EqualTo(0.25f));
        }
    }

    internal sealed class LayoutTreeBuilderTests
    {
        private static TypeLayout Layout(params string?[][] rows) => TypeLayout.FromRows("Game.T", LayoutSource.Reflection, rows.ToList());

        private static string Dump(LayoutNode node)
        {
            var parts = new List<string>();
            foreach (var child in node.Children)
            {
                parts.Add(child switch
                {
                    GroupLayoutNode g => g.Kind + ":" + g.Label + "[" + Dump(g) + "]",
                    MemberLayoutNode m => (m.IsMethod ? "()" : "") + m.Name,
                    _ => "?",
                });
            }

            return string.Join(",", parts);
        }

        [Test]
        public void Build_GroupAppearsAtFirstMember_OrderIsKept()
        {
            var layout = Layout(
                new string?[] { "field", "b" }, new string?[] { "attr", "b", "BoxGroup", "Box", null, null },
                new string?[] { "field", "d" }, new string?[] { "attr", "d", "BoxGroup", "Box", null, null });
            var issues = new List<LayoutIssue>();

            var root = LayoutTreeBuilder.Build("Game.T", new[] { "a", "b", "c", "d" }, layout, issues);

            Assert.That(Dump(root), Is.EqualTo("a,Box:Box[b,d],c"));
            Assert.That(issues, Is.Empty);
        }

        [Test]
        public void Build_NestedPath_CreatesPlainIntermediateAndDeclaredKinds()
        {
            var layout = Layout(
                new string?[] { "field", "x" }, new string?[] { "attr", "x", "HorizontalGroup", "Outer/Row", "0.5", null },
                new string?[] { "field", "y" }, new string?[] { "attr", "y", "HorizontalGroup", " Outer / Row ", "0", null },
                new string?[] { "field", "z" }, new string?[] { "attr", "z", "FoldoutGroup", "Outer", "true", null });
            var issues = new List<LayoutIssue>();

            var root = LayoutTreeBuilder.Build("Game.T", new[] { "x", "y", "z" }, layout, issues);

            Assert.That(Dump(root), Is.EqualTo("Foldout:Outer[Horizontal:Row[x,y],z]"));
            Assert.That(issues, Is.Empty);
        }

        [Test]
        public void Build_UndeclaredParent_IsPlainGroup()
        {
            var layout = Layout(new string?[] { "field", "x" }, new string?[] { "attr", "x", "BoxGroup", "A/B", null, null });

            var root = LayoutTreeBuilder.Build("Game.T", new[] { "x" }, layout, new List<LayoutIssue>());

            Assert.That(Dump(root), Is.EqualTo("Plain:A[Box:B[x]]"));
        }

        [Test]
        public void Build_ConflictingKinds_FirstWinsAndIsReported()
        {
            var layout = Layout(
                new string?[] { "field", "a" }, new string?[] { "attr", "a", "BoxGroup", "G", null, null },
                new string?[] { "field", "b" }, new string?[] { "attr", "b", "FoldoutGroup", "G", null, null });
            var issues = new List<LayoutIssue>();

            var root = LayoutTreeBuilder.Build("Game.T", new[] { "a", "b" }, layout, issues);

            Assert.That(Dump(root), Is.EqualTo("Box:G[a,b]"));
            Assert.That(issues.Single().Code, Is.EqualTo(InspectorDiagnosticCodes.GroupKindConflict));
        }

        [Test]
        public void Build_ButtonsComeAfterFields_AndJoinTheirGroup()
        {
            var layout = Layout(
                new string?[] { "field", "a" }, new string?[] { "attr", "a", "BoxGroup", "G", null, null },
                new string?[] { "method", "Fire" }, new string?[] { "attr", "Fire", "Button", null, null, null },
                new string?[] { "method", "Reload" }, new string?[] { "attr", "Reload", "Button", null, null, null },
                new string?[] { "attr", "Reload", "BoxGroup", "G", null, null },
                new string?[] { "method", "NotAButton" }, new string?[] { "attr", "NotAButton", "BoxGroup", "G", null, null });

            var root = LayoutTreeBuilder.Build("Game.T", new[] { "a", "b" }, layout, new List<LayoutIssue>());

            Assert.That(Dump(root), Is.EqualTo("Box:G[a,()Reload],b,()Fire"));
        }

        [Test]
        public void Build_AttributedFieldThatIsNotSerialized_IsReported()
        {
            var layout = Layout(new string?[] { "field", "cache" }, new string?[] { "attr", "cache", "ReadOnly", null, null, null });
            var issues = new List<LayoutIssue>();

            LayoutTreeBuilder.Build("Game.T", new[] { "a" }, layout, issues);

            Assert.That(issues.Single().Code, Is.EqualTo(InspectorDiagnosticCodes.MemberNotSerialized));
            Assert.That(issues.Single().Message, Does.Contain("Game.T.cache").And.Contain("[SerializeField]"));
        }

        [Test]
        public void InnermostGroup_PicksTheDeepestPath()
        {
            var member = new MemberSpec("x", false);
            member.Add(new AttributeSpec("BoxGroup", "A", null, null));
            member.Add(new AttributeSpec("HorizontalGroup", "A/Row", null, null));

            Assert.That(member.InnermostGroup()!.Kind, Is.EqualTo(AttributeKind.HorizontalGroup));
        }
    }

    internal sealed class ConditionTextTests
    {
        [TestCase(null, ConditionText.Kind.Empty)]
        [TestCase("  ", ConditionText.Kind.Empty)]
        [TestCase("isAlive", ConditionText.Kind.Member)]
        [TestCase("_flag2", ConditionText.Kind.Member)]
        [TestCase("@health > 0", ConditionText.Kind.Expression)]
        [TestCase("is alive", ConditionText.Kind.Invalid)]
        [TestCase("2fast", ConditionText.Kind.Invalid)]
        public void Classify_ReturnsKind(string? text, ConditionText.Kind expected)
        {
            Assert.That(ConditionText.Classify(text), Is.EqualTo(expected));
        }
    }
}

namespace Nexyl.Pure.Tests.Inspector
{
    internal sealed class PriorityOrderTests
    {
        [Test]
        public void Sort_HigherPriorityFirst_TiesByKey()
        {
            var items = new[] { ("b", 0), ("a", 0), ("top", 10), ("fallback", -1000) };

            var sorted = Nexyl.Inspector.Editor.Drawing.PriorityOrder.Sort(items, i => i.Item2, i => i.Item1);

            Assert.That(sorted.Select(i => i.Item1), Is.EqualTo(new[] { "top", "a", "b", "fallback" }));
        }
    }
}
