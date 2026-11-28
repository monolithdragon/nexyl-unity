using System;
using System.Collections.Generic;
using System.Linq;
using Nexyl.Core.Editor.Text;
using Nexyl.Workflow.Editor;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Workflow
{
    internal sealed class ConstantsGeneratorTests
    {
        private static ConstantsSnapshot Sample() => new ConstantsSnapshot(
            new[] { "Untagged", "Player", "Enemy Boss", "enemy-boss" },
            new[] { new KeyValuePair<int, string>(0, "Default"), new KeyValuePair<int, string>(8, "Ground") },
            new[] { "Default", "Foreground" },
            new[] { new KeyValuePair<int, string>(0, "Assets/Scenes/Boot.unity"), new KeyValuePair<int, string>(1, "Assets/Scenes/1 Level.unity") });

        [Test]
        public void Generate_SameInput_IsByteIdentical()
        {
            Assert.That(ConstantsGenerator.Generate(Sample(), "MyGame", "GameConstants"),
                Is.EqualTo(ConstantsGenerator.Generate(Sample(), "MyGame", "GameConstants")));
        }

        [Test]
        public void Generate_Sample_ContainsExpectedMembers()
        {
            var text = ConstantsGenerator.Generate(Sample(), "MyGame.Generated", "GameConstants");

            Assert.That(text, Does.Contain("namespace MyGame.Generated\n{"));
            Assert.That(text, Does.Contain("public const string Player = \"Player\";"));
            Assert.That(text, Does.Contain("public const string EnemyBoss = \"Enemy Boss\";"));
            Assert.That(text, Does.Contain("public const string EnemyBoss_2 = \"enemy-boss\";"), "Colliding identifiers get a suffix.");
            Assert.That(text, Does.Contain("public const int Ground = 8;"));
            Assert.That(text, Does.Contain("public const int Ground = 1 << 8;"));
            Assert.That(text, Does.Contain("public const string _1Level = \"Assets/Scenes/1 Level.unity\";"));
            Assert.That(text, Does.Contain("public const int Boot = 0;"));
            Assert.That(text, Does.Not.Contain("\r"));
        }

        [Test]
        public void Generate_EmptyProject_StillCompilesShape()
        {
            var empty = new ConstantsSnapshot(Array.Empty<string>(), Array.Empty<KeyValuePair<int, string>>(),
                Array.Empty<string>(), Array.Empty<KeyValuePair<int, string>>());

            var text = ConstantsGenerator.Generate(empty, "G", "C");

            Assert.That(text, Does.Contain("public static class Tags\n        {\n        }"));
        }

        [TestCase("My Game", "C")]
        [TestCase("MyGame", "My.Class")]
        [TestCase("", "C")]
        public void Generate_InvalidNames_Throw(string ns, string className) =>
            Assert.Throws<ArgumentException>(() => ConstantsGenerator.Generate(Sample(), ns, className));
    }

    internal sealed class SceneListTests
    {
        [Test]
        public void Build_BuildScenesFirstThenOthersByPath_NoDuplicates()
        {
            var list = SceneList.Build(
                new[] { "Assets/Z.unity", "Assets/Boot.unity", "Assets/A.unity" },
                new[] { new KeyValuePair<int, string>(1, "Assets/Z.unity"), new KeyValuePair<int, string>(0, "Assets/Boot.unity") });

            Assert.That(list.Select(e => e.Path), Is.EqualTo(new[] { "Assets/Boot.unity", "Assets/Z.unity", "Assets/A.unity" }));
            Assert.That(list.Select(e => e.BuildIndex), Is.EqualTo(new[] { 0, 1, -1 }));
            Assert.That(list[0].Name, Is.EqualTo("Boot"));
        }

        [TestCase("boot", 1)]
        [TestCase("ASSETS", 2)]
        [TestCase("", 2)]
        [TestCase(null, 2)]
        [TestCase("missing", 0)]
        public void Filter_Query_MatchesPathCaseInsensitive(string? query, int expected)
        {
            var list = SceneList.Build(new[] { "Assets/Boot.unity", "Assets/Level.unity" }, Array.Empty<KeyValuePair<int, string>>());

            Assert.That(SceneList.Filter(list, query).Count, Is.EqualTo(expected));
        }
    }

    internal sealed class IdentifiersTests
    {
        [TestCase("my-game 2", "MyGame2")]
        [TestCase("3d shooter", "_3dShooter")]
        [TestCase("---", "X")]
        public void ToPascal_Text_GivesIdentifier(string text, string expected) => Assert.That(Identifiers.ToPascal(text, "X"), Is.EqualTo(expected));

        [TestCase("MyGame", true)]
        [TestCase("My_Game.Generated2", true)]
        [TestCase("My Game", false)]
        [TestCase("2Game", false)]
        [TestCase("My..Game", false)]
        [TestCase("My.", false)]
        [TestCase(null, false)]
        public void IsQualifiedName_Text_ReturnsExpected(string? text, bool expected) => Assert.That(Identifiers.IsQualifiedName(text), Is.EqualTo(expected));
    }
}
