using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Diagnostics;
using Nexyl.Inspector.Editor.Layout;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>L1: [ShowInInspector] members in the layout (P07-T03, FR-INS-06, D-063): property rows and placement.</summary>
    internal sealed class ShownMemberLayoutTests
    {
        private static TypeLayout Layout() => TypeLayout.FromRows("Game.Player", LayoutSource.Generated, new List<string?[]>
        {
            new string?[] { "field", "speed" },
            new string?[] { "attr", "speed", "ReadOnly", null, null, null },
            new string?[] { "field", "cache" },
            new string?[] { "attr", "cache", "ShowInInspector", null, null, null },
            new string?[] { "property", "Score" },
            new string?[] { "attr", "Score", "ShowInInspector", null, null, null },
            new string?[] { "attr", "Score", "BoxGroup", "Stats", "true", null },
            new string?[] { "property", "Hidden" },
            new string?[] { "attr", "Hidden", "ReadOnly", null, null, null },
            new string?[] { "method", "Jump" },
            new string?[] { "attr", "Jump", "Button", null, null, null },
        });

        [Test]
        public void FromRows_PropertyRows_AreMembersWithTheShownFlag()
        {
            var layout = Layout();

            Assert.That(layout.Members.Select(m => m.Name), Is.EqualTo(new[] { "speed", "cache", "Score", "Hidden", "Jump" }));
            Assert.That(layout.Members[2].IsProperty && layout.Members[2].IsShownMember, Is.True);
            Assert.That(layout.Members[1].IsProperty, Is.False);
            Assert.That(layout.Members[1].IsShownMember, Is.True);
            Assert.That(layout.Members[3].IsShownMember, Is.False);
            Assert.That(layout.Members[2].Attributes[0].Kind, Is.EqualTo(AttributeKind.ShowInInspector));
        }

        [Test]
        public void Build_ShownMembers_ComeAfterSerializedFieldsAndBeforeButtons()
        {
            var issues = new List<LayoutIssue>();
            var root = LayoutTreeBuilder.Build("Game.Player", new[] { "m_Script", "speed" }, Layout(), issues);

            var names = root.Children.Select(c => c is MemberLayoutNode m ? m.Name : ((GroupLayoutNode)c).Path).ToList();
            Assert.That(names, Is.EqualTo(new[] { "m_Script", "speed", "cache", "Stats", "Jump" }));
            var cache = (MemberLayoutNode)root.Children[2];
            Assert.That(cache.IsShownMember && !cache.IsMethod, Is.True);
            var score = (MemberLayoutNode)((GroupLayoutNode)root.Children[3]).Children.Single();
            Assert.That(score.Name == "Score" && score.IsShownMember, Is.True);
            Assert.That(((MemberLayoutNode)root.Children[1]).IsShownMember, Is.False);
        }

        [Test]
        public void Build_AttributedPropertyWithoutShowInInspector_IsReportedOnce()
        {
            var issues = new List<LayoutIssue>();
            LayoutTreeBuilder.Build("Game.Player", new[] { "speed" }, Layout(), issues);

            var issue = issues.Single();
            Assert.That(issue.Code, Is.EqualTo(InspectorDiagnosticCodes.MemberNotSerialized));
            Assert.That(issue.Message, Does.Contain("Property 'Game.Player.Hidden'").And.Contain("Add [ShowInInspector]"));
        }

        [Test]
        public void Build_AttributedNonSerializedField_SuggestsShowInInspector()
        {
            var layout = TypeLayout.FromRows("T", LayoutSource.Reflection, new List<string?[]>
            {
                new string?[] { "field", "cache" },
                new string?[] { "attr", "cache", "ReadOnly", null, null, null },
            });
            var issues = new List<LayoutIssue>();
            LayoutTreeBuilder.Build("T", new string[0], layout, issues);

            Assert.That(issues.Single().Message, Does.Contain("Field 'T.cache'").And.Contain("or add [ShowInInspector]"));
        }
    }
}
