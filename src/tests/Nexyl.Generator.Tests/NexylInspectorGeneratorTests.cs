using System;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace Nexyl.Generator.Tests
{
    /// <summary>L2 tests of Nexyl.Inspector.Generator (P06-T03, D-058, D-059): scope, output, accessors, compilation.</summary>
    internal sealed class NexylInspectorGeneratorTests
    {
        private const string GameSource = @"
using Nexyl.Inspector;
using UnityEngine;

namespace Game
{
    public partial class Player : MonoBehaviour
    {
        [SerializeField] private bool isMoving;
        [SerializeField, ShowIf(""isMoving""), BoxGroup(""Movement"")] private float speed;
        [InfoBox(""Check the target"", InfoMessageType.Warning, VisibleIf = nameof(HasNoTarget))] public Object target;
        [OnValueChanged(nameof(Recalculate)), HorizontalGroup(""Movement/Row"", 0.5f)] public int lives;
        [FoldoutGroup(""Advanced"", true), Required] public Object prefab;
        public int recalculateCount;
        public Mode mode;
        private string title;
        [ShowIf(""@lives > 0 && mode == Mode.Fast && target != null && title != 'x' && isMoving && stats.armor > 1 && Level >= 2"")] public int combo;
        public Stats stats;
        [ShowInInspector, ReadOnly] public int Score { get => lives * 10; set => lives = value / 10; }
        [ShowInInspector] private float cache;

        private bool HasNoTarget() => target == null;
        private int Level() => lives + (title == null ? 0 : 1);
        private void Recalculate() { recalculateCount++; }
        [Button(""Reset all"")] private void ResetAll() { lives = 3; }
        [Button] public static void Ping() { }
    }

    public enum Mode { Slow, Fast }

    [System.Serializable]
    public class Stats { public int armor; }

    public class Enemy : MonoBehaviour
    {
        private bool hidden;
        public bool visible;
        [ShowIf(""hidden"")] public int a;
        [ShowIf(""visible""), ReadOnly] public int b;
        [Button] private void Secret() { }
        [Button] public void Taunt() { }
    }

    public class Boss : Enemy
    {
        [EnableIf(""visible"")] public int rage;
    }

    public abstract class AbstractBase : MonoBehaviour { [ReadOnly] public int x; }
    public class Generic<T> : MonoBehaviour { [ReadOnly] public int y; }
    public class Plain : MonoBehaviour { public int z; }
    public class Settings : ScriptableObject { [ReadOnly] public int version; }
    public class NotUnity { [ReadOnly] public int w; }

    internal class Outer
    {
        public class Nested : MonoBehaviour { [ReadOnly] public int n; }
        private class Hidden : MonoBehaviour { [ReadOnly] public int h; }
    }
}";

        [Test]
        public void Generate_GameSource_EmitsOneFilePerInspectableAttributedType()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);

            Assert.That(result.GeneratedSources.Select(s => s.HintName).OrderBy(n => n, StringComparer.Ordinal), Is.EqualTo(new[]
            {
                "Game_Boss.NexylInspector.g.cs",
                "Game_Enemy.NexylInspector.g.cs",
                "Game_Outer_Nested.NexylInspector.g.cs",
                "Game_Player.NexylInspector.g.cs",
                "Game_Settings.NexylInspector.g.cs",
            }));
        }

        [Test]
        public void Generate_PartialType_MatchesSnapshotAndCompilesWithoutDiagnostics()
        {
            var compilation = InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource);
            var result = InspectorGeneratorHarness.Run(compilation, out var output);

            Snapshot.Match(InspectorGeneratorHarness.Source(result, "Game_Player.NexylInspector.g.cs"), "NexylInspector.Game_Player.verified.txt");
            var userTree = compilation.SyntaxTrees.Single();
            Assert.That(output.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error), Is.Empty);
            Assert.That(output.GetDiagnostics().Where(d => d.Severity >= DiagnosticSeverity.Warning && d.Location.SourceTree != userTree), Is.Empty,
                "warnings in generated code");
        }

        [Test]
        public void Generate_NonPartialType_EmitsAccessorsOnlyForAccessibleMembers()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);
            var enemy = InspectorGeneratorHarness.Source(result, "Game_Enemy.NexylInspector.g.cs");

            Assert.That(enemy, Does.Contain("internal static class Game_Enemy_NexylLayout"));
            Assert.That(enemy, Does.Contain("case \"visible\": value = ((global::Game.Enemy)target).visible; return true;"));
            Assert.That(enemy, Does.Not.Contain("case \"hidden\""), "private member of a non-partial type");
            Assert.That(enemy, Does.Contain("case \"Taunt\": ((global::Game.Enemy)target).Taunt(); return true;"));
            Assert.That(enemy, Does.Not.Contain("case \"Secret\""));
        }

        [Test]
        public void Generate_ExpressionMembers_GetTypedReaders()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);
            var player = InspectorGeneratorHarness.Source(result, "Game_Player.NexylInspector.g.cs");

            Assert.That(player, Does.Contain("[global::Nexyl.Inspector.NexylGeneratedLayout(typeof(global::Game.Player), 2)]"));
            Assert.That(player, Does.Contain("case \"lives\": value = (double)(((global::Game.Player)target).lives); return true;"));
            Assert.That(player, Does.Contain("case \"Level\": value = (double)(((global::Game.Player)target).Level()); return true;"));
            Assert.That(player, Does.Contain("case \"mode\": value = (long)(((global::Game.Player)target).mode); return true;"));
            Assert.That(player, Does.Contain("case \"title\": value = (((global::Game.Player)target).title); return true;"));
            Assert.That(player, Does.Contain("case \"target\": value = (((global::Game.Player)target).target) != null; return true;"));
            Assert.That(player, Does.Contain("case \"stats\": value = (((global::Game.Player)target).stats) != null; return true;"));
            Assert.That(player, Does.Not.Contain("case \"Mode\""), "an enum type name is not a member");
            Assert.That(player, Does.Not.Contain("case \"armor\""), "only first-level members get readers");
        }

        [Test]
        public void Generate_ShownMembers_EmitPropertyAndFieldRowsInOrder()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);
            var player = InspectorGeneratorHarness.Source(result, "Game_Player.NexylInspector.g.cs");

            Assert.That(player, Does.Contain("new string[] { \"property\", \"Score\" },"));
            Assert.That(player, Does.Contain("new string[] { \"attr\", \"Score\", \"ShowInInspector\", null, null, null },"));
            Assert.That(player, Does.Contain("new string[] { \"field\", \"cache\" },"));
            Assert.That(player.IndexOf("\"field\", \"cache\"", StringComparison.Ordinal), Is.LessThan(player.IndexOf("\"property\", \"Score\"", StringComparison.Ordinal)),
                "fields before properties");
            Assert.That(player.IndexOf("\"property\", \"Score\"", StringComparison.Ordinal), Is.LessThan(player.IndexOf("\"method\", \"ResetAll\"", StringComparison.Ordinal)),
                "properties before methods");
        }

        [Test]
        public void GeneratedReaders_ReadExpressionMembers()
        {
            InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out var output);
            var assembly = InspectorGeneratorHarness.Load(output, out var context);
            try
            {
                var playerType = assembly.GetType("Game.Player", true)!;
                var layout = playerType.GetNestedType("__NexylInspectorLayout", BindingFlags.NonPublic)!;
                var player = Activator.CreateInstance(playerType)!;
                playerType.GetField("lives")!.SetValue(player, 4);
                playerType.GetField("mode")!.SetValue(player, Enum.ToObject(assembly.GetType("Game.Mode", true)!, 1));
                playerType.GetField("title", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, "Hero");

                var number = new object?[] { player, "Level", 0d };
                Assert.That(layout.GetMethod("TryGetNumber")!.Invoke(null, number), Is.True);
                Assert.That(number[2], Is.EqualTo(5d));
                var enumValue = new object?[] { player, "mode", 0L };
                Assert.That(layout.GetMethod("TryGetEnum")!.Invoke(null, enumValue), Is.True);
                Assert.That(enumValue[2], Is.EqualTo(1L));
                var text = new object?[] { player, "title", null };
                Assert.That(layout.GetMethod("TryGetString")!.Invoke(null, text), Is.True);
                Assert.That(text[2], Is.EqualTo("Hero"));
                var obj = new object?[] { player, "stats", true };
                Assert.That(layout.GetMethod("TryGetObject")!.Invoke(null, obj), Is.True);
                Assert.That(obj[2], Is.False);
                Assert.That(layout.GetMethod("TryGetNumber")!.Invoke(null, new object?[] { player, "missing", 0d }), Is.False);
            }
            finally
            {
                context.Unload();
            }
        }

        [Test]
        public void Generate_DerivedType_IncludesInheritedRowsBaseFirst()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);
            var boss = InspectorGeneratorHarness.Source(result, "Game_Boss.NexylInspector.g.cs");

            Assert.That(boss.IndexOf("\"field\", \"a\"", StringComparison.Ordinal), Is.LessThan(boss.IndexOf("\"field\", \"rage\"", StringComparison.Ordinal)));
            Assert.That(boss, Does.Contain("[global::UnityEditor.CustomEditor(typeof(global::Game.Boss))]"));
            Assert.That(boss, Does.Contain("case \"visible\": value = ((global::Game.Boss)target).visible; return true;"));
        }

        [Test]
        public void Generate_Output_HasNoStaticFieldsAndIsEditorOnly()
        {
            var result = InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _);

            foreach (var source in result.GeneratedSources)
            {
                var text = source.SourceText.ToString();
                Assert.That(text, Does.StartWith("// <auto-generated/>"));
                Assert.That(text, Does.Contain("#if UNITY_EDITOR\n").And.EndWith("#endif\n"));
                Assert.That(text, Does.Not.Contain("static readonly").And.Not.Contain("\r"), source.HintName);
            }
        }

        [Test]
        public void Generate_PlayerCompilation_CompilesToNothingWithoutErrors()
        {
            var compilation = InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource, editor: false);

            InspectorGeneratorHarness.Run(compilation, out var output);

            Assert.That(output.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error), Is.Empty);
            Assert.That(output.GetTypeByMetadataName("Nexyl.Generated.Game_Player_NexylEditor"), Is.Null);
        }

        [Test]
        public void Generate_WithoutInspectorReference_EmitsNothing()
        {
            var compilation = InspectorGeneratorHarness.CompileUser("Game.Other", "namespace Game { public class A { } }", referenceInspector: false);

            Assert.That(InspectorGeneratorHarness.Run(compilation, out _).GeneratedSources, Is.Empty);
        }

        [Test]
        public void Generate_InspectorAssemblyItself_EmitsNothing()
        {
            var compilation = InspectorGeneratorHarness.CompileUser("Nexyl.Inspector", GameSource.Replace("using Nexyl.Inspector;", ""), referenceInspector: true);

            Assert.That(InspectorGeneratorHarness.Run(compilation, out _).GeneratedSources, Is.Empty);
        }

        [Test]
        public void Generate_SameInput_IsDeterministic()
        {
            string Text() => string.Join("\n", InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out _)
                .GeneratedSources.OrderBy(s => s.HintName, StringComparer.Ordinal).Select(s => s.SourceText.ToString()));

            Assert.That(Text(), Is.EqualTo(Text()));
        }

        [Test]
        public void GeneratedAccessors_ReadPrivateMembersAndCallMethods()
        {
            InspectorGeneratorHarness.Run(InspectorGeneratorHarness.CompileUser("Game.Runtime", GameSource), out var output);
            var assembly = InspectorGeneratorHarness.Load(output, out var context);
            try
            {
                var playerType = assembly.GetType("Game.Player", true)!;
                var layout = playerType.GetNestedType("__NexylInspectorLayout", BindingFlags.NonPublic)!;
                var tryGetBool = layout.GetMethod("TryGetBool")!;
                var tryInvoke = layout.GetMethod("TryInvoke")!;
                var player = Activator.CreateInstance(playerType)!;
                playerType.GetField("isMoving", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);

                var args = new object?[] { player, "isMoving", false };
                Assert.That(tryGetBool.Invoke(null, args), Is.True);
                Assert.That(args[2], Is.True);
                args = new object?[] { player, "HasNoTarget", false };
                Assert.That(tryGetBool.Invoke(null, args), Is.True);
                Assert.That(args[2], Is.True);
                Assert.That(tryInvoke.Invoke(null, new object?[] { player, "Recalculate" }), Is.True);
                Assert.That(playerType.GetField("recalculateCount")!.GetValue(player), Is.EqualTo(1));
                Assert.That(tryInvoke.Invoke(null, new object?[] { player, "ResetAll" }), Is.True);
                Assert.That(playerType.GetField("lives")!.GetValue(player), Is.EqualTo(3));
                Assert.That(tryInvoke.Invoke(null, new object?[] { player, "Ping" }), Is.True);
                Assert.That(tryInvoke.Invoke(null, new object?[] { player, "Missing" }), Is.False);
            }
            finally
            {
                context.Unload();
            }
        }
    }
}
