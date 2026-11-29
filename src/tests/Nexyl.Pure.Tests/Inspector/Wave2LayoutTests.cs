using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Layout;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>L1: wave 2 layout rules (P07-T05, FR-INS-08): tab groups, attribute kinds and arguments.</summary>
    internal sealed class Wave2LayoutTests
    {
        [Test]
        public void TabGroup_MembersGoToPagesOfOneTabGroup()
        {
            var layout = TypeLayout.FromRows("T", LayoutSource.Generated, new List<string?[]>
            {
                new string?[] { "field", "a" },
                new string?[] { "attr", "a", "TabGroup", "Main/Tabs", "General", null },
                new string?[] { "field", "b" },
                new string?[] { "attr", "b", "TabGroup", "Main/Tabs", "Advanced", null },
                new string?[] { "field", "c" },
                new string?[] { "attr", "c", "TabGroup", "Main/Tabs", "General", null },
            });

            var root = LayoutTreeBuilder.Build("T", new[] { "a", "b", "c" }, layout, new List<LayoutIssue>());

            var main = (GroupLayoutNode)root.Children.Single();
            var tabs = (GroupLayoutNode)main.Children.Single();
            Assert.That(main.Kind, Is.EqualTo(GroupKind.Plain));
            Assert.That(tabs.Kind, Is.EqualTo(GroupKind.Tab));
            Assert.That(tabs.Path, Is.EqualTo("Main/Tabs"));
            var pages = tabs.Children.Cast<GroupLayoutNode>().ToList();
            Assert.That(pages.Select(p => p.Path), Is.EqualTo(new[] { "Main/Tabs/General", "Main/Tabs/Advanced" }));
            Assert.That(pages.All(p => p.Kind == GroupKind.TabPage), Is.True);
            Assert.That(pages[0].Children.Cast<MemberLayoutNode>().Select(m => m.Name), Is.EqualTo(new[] { "a", "c" }));
        }

        [Test]
        public void TabGroup_IsAGroup_AndCountsTheTabAsADepth()
        {
            var spec = new MemberSpec("x", false);
            spec.Add(new AttributeSpec("BoxGroup", "Main/Tabs", null, null));
            spec.Add(new AttributeSpec("TabGroup", "Main", "Tabs", null));

            Assert.That(spec.Attributes[1].IsGroup, Is.True);
            Assert.That(spec.InnermostGroup()!.Kind, Is.EqualTo(AttributeKind.BoxGroup), "equal depth: the first wins");
        }

        [TestCase("ValueDropdown", AttributeKind.ValueDropdown)]
        [TestCase("TypePicker", AttributeKind.TypePicker)]
        [TestCase("ValidateInput", AttributeKind.ValidateInput)]
        [TestCase("TabGroup", AttributeKind.TabGroup)]
        [TestCase("InlineEditor", AttributeKind.InlineEditor)]
        [TestCase("AssetsOnly", AttributeKind.AssetsOnly)]
        [TestCase("SceneObjectsOnly", AttributeKind.SceneObjectsOnly)]
        [TestCase("MinMaxSlider", AttributeKind.MinMaxSlider)]
        [TestCase("PreviewField", AttributeKind.PreviewField)]
        public void Kinds_AreParsed(string name, AttributeKind kind)
        {
            Assert.That(new AttributeSpec(name, null, null, null).Kind, Is.EqualTo(kind));
        }

        [Test]
        public void ValidateInput_ReferencesItsCondition()
        {
            Assert.That(new AttributeSpec("ValidateInput", "@x > 0", "Bad", null).ReferencedMember, Is.EqualTo("@x > 0"));
        }

        [TestCase("12.5", 12.5f)]
        [TestCase(null, 64f)]
        [TestCase("nope", 64f)]
        public void Arg0AsFloat_ParsesOrDefaults(string? text, float expected)
        {
            Assert.That(new AttributeSpec("PreviewField", text, null, null).Arg0AsFloat(64f), Is.EqualTo(expected));
        }

        [TestCase("true", false, true)]
        [TestCase("false", true, false)]
        [TestCase(null, true, true)]
        public void Arg0AsBool_ParsesOrDefaults(string? text, bool defaultValue, bool expected)
        {
            Assert.That(new AttributeSpec("InlineEditor", text, null, null).Arg0AsBool(defaultValue), Is.EqualTo(expected));
        }
    }
}
