using System;
using System.Collections.Generic;
using System.Text;
using Nexyl.Inspector.Editor.Expressions;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Inspector
{
    /// <summary>L1 tests of the inspector expression language (P07-T02, FR-INS-07, D-062).</summary>
    internal sealed class ExpressionTests
    {
        private static FakeExpressionMembers Members()
        {
            return new FakeExpressionMembers()
                .Member("isBoss", ExprType.Bool)
                .Member("alive", ExprType.Bool)
                .Member("hp", ExprType.Number)
                .Member("max", ExprType.Number)
                .Member("name", ExprType.String)
                .Member("prefab", ExprType.Object)
                .Member("mode", ExprType.Enum, "Game.Mode")
                .Member("other", ExprType.Enum, "Game.Other")
                .Member("stats.armor", ExprType.Number)
                .Enum("Game.Mode", "Mode", ("Slow", 0), ("Fast", 1));
        }

        private static FakeTarget Target()
        {
            return new FakeTarget()
                .Set("isBoss", ExprValue.FromBool(true))
                .Set("alive", ExprValue.FromBool(false))
                .Set("hp", ExprValue.FromNumber(30))
                .Set("max", ExprValue.FromNumber(100))
                .Set("name", ExprValue.FromString("Orc"))
                .Set("prefab", ExprValue.FromObject(false))
                .Set("mode", ExprValue.FromEnum(1))
                .Set("other", ExprValue.FromEnum(1))
                .Set("stats.armor", ExprValue.FromNumber(5));
        }

        private static CompiledExpression Compile(string text, FakeExpressionMembers? members = null)
        {
            var compiled = ExprBinder.Compile(text, members ?? Members(), out var error);
            Assert.That(error, Is.Null, error?.Message);
            return compiled!;
        }

        private static ExprError Error(string text)
        {
            var compiled = ExprBinder.Compile(text, Members(), out var error);
            Assert.That(compiled, Is.Null);
            Assert.That(error, Is.Not.Null);
            return error!;
        }

        private static bool Eval(string text, FakeTarget? target = null)
        {
            var members = Members();
            var compiled = Compile(text, members);
            Assert.That(compiled.TryEvaluate(target ?? Target(), members, out var value), Is.True, "result is unknown");
            return value;
        }

        // ---- evaluation ----

        [TestCase("@isBoss", true)]
        [TestCase("@!isBoss", false)]
        [TestCase("@!!isBoss", true)]
        [TestCase("@isBoss && alive", false)]
        [TestCase("@isBoss || alive", true)]
        [TestCase("@!alive && isBoss", true)]
        [TestCase("@alive || !isBoss", false)]
        [TestCase("@true", true)]
        [TestCase("@false || true", true)]
        [TestCase("@(isBoss || alive) && !alive", true)]
        [TestCase("@isBoss == true", true)]
        [TestCase("@alive != false", false)]
        public void Evaluate_BoolLogic(string text, bool expected)
        {
            Assert.That(Eval(text), Is.EqualTo(expected));
        }

        [TestCase("@hp < max", true)]
        [TestCase("@hp <= 30", true)]
        [TestCase("@hp > 30", false)]
        [TestCase("@hp >= 30.0", true)]
        [TestCase("@hp == 30", true)]
        [TestCase("@hp != 30", false)]
        [TestCase("@hp > -1", true)]
        [TestCase("@hp < 1e3", true)]
        [TestCase("@hp > 2.5E+1", true)]
        [TestCase("@stats.armor == 5", true)]
        [TestCase("@0 < 1", true)]
        public void Evaluate_NumberComparisons(string text, bool expected)
        {
            Assert.That(Eval(text), Is.EqualTo(expected));
        }

        [TestCase("@name == 'Orc'", true)]
        [TestCase("@name == \"Orc\"", true)]
        [TestCase("@name != 'orc'", true)]
        [TestCase("@name == null", false)]
        [TestCase("@null != name", true)]
        [TestCase("@'a\\'b' == 'a\\'b'", true)]
        [TestCase("@'x\\\\y\\n\\t\\\"' != ''", true)]
        public void Evaluate_StringComparisons(string text, bool expected)
        {
            Assert.That(Eval(text), Is.EqualTo(expected));
        }

        [Test]
        public void Evaluate_NullString_EqualsNull()
        {
            var target = Target().Set("name", ExprValue.FromString(null));
            Assert.That(Eval("@name == null", target), Is.True);
            Assert.That(Eval("@name != 'Orc'", target), Is.True);
        }

        [TestCase("@prefab == null", true)]
        [TestCase("@prefab != null", false)]
        [TestCase("@null == prefab", true)]
        [TestCase("@null == null", true)]
        [TestCase("@null != null", false)]
        public void Evaluate_ObjectNullChecks(string text, bool expected)
        {
            Assert.That(Eval(text), Is.EqualTo(expected));
        }

        [Test]
        public void Evaluate_AssignedObject_IsNotNull()
        {
            var target = Target().Set("prefab", ExprValue.FromObject(true));
            Assert.That(Eval("@prefab != null", target), Is.True);
        }

        [TestCase("@mode == Mode.Fast", true)]
        [TestCase("@Mode.Slow == mode", false)]
        [TestCase("@mode != Mode.Slow", true)]
        public void Evaluate_EnumLiterals(string text, bool expected)
        {
            Assert.That(Eval(text), Is.EqualTo(expected));
        }

        [Test]
        public void Evaluate_MissingValue_IsUnknownUnlessShortCircuited()
        {
            var members = Members();
            var target = new FakeTarget().Set("isBoss", ExprValue.FromBool(false)).Set("alive", ExprValue.FromBool(true));

            Assert.That(Compile("@hp > 1", members).TryEvaluate(target, members, out _), Is.False);
            Assert.That(Compile("@!(hp > 1)", members).TryEvaluate(target, members, out _), Is.False);
            Assert.That(Compile("@(hp > 1) || isBoss", members).TryEvaluate(target, members, out _), Is.False);
            Assert.That(Compile("@(hp > 1) && alive", members).TryEvaluate(target, members, out _), Is.False);

            Assert.That(Compile("@isBoss && hp > 1", members).TryEvaluate(target, members, out var and), Is.True);
            Assert.That(and, Is.False);
            Assert.That(Compile("@hp > 1 && isBoss", members).TryEvaluate(target, members, out var and2), Is.True);
            Assert.That(and2, Is.False);
            Assert.That(Compile("@alive || hp > 1", members).TryEvaluate(target, members, out var or), Is.True);
            Assert.That(or, Is.True);
            Assert.That(Compile("@hp > 1 || alive", members).TryEvaluate(target, members, out var or2), Is.True);
            Assert.That(or2, Is.True);
        }

        [Test]
        public void Evaluate_WrongRuntimeKind_IsUnknown()
        {
            var members = Members();
            var target = Target().Set("hp", ExprValue.FromBool(true)).Set("isBoss", ExprValue.FromNumber(1)).Set("mode", ExprValue.FromNumber(1));
            Assert.That(Compile("@hp > 1", members).TryEvaluate(target, members, out _), Is.False);
            Assert.That(Compile("@isBoss == true", members).TryEvaluate(target, members, out _), Is.False);
            Assert.That(Compile("@mode == Mode.Fast", members).TryEvaluate(target, members, out _), Is.False);
            var boolMembers = new FakeExpressionMembers().Member("hp", ExprType.Bool);
            Assert.That(Compile("@!hp", boolMembers).TryEvaluate(Target(), boolMembers, out _), Is.False, "hp holds a number at run time");
        }

        [Test]
        public void Evaluate_DoesNotAllocate()
        {
            var members = Members();
            var compiled = Compile("@(isBoss || alive) && hp < max && name != null && mode == Mode.Fast && prefab == null && !(stats.armor > 10)", members);
            var target = Target();
            Allocations.AssertNonePerCall(() => compiled.TryEvaluate(target, members, out _));
        }

        [Test]
        public void Compile_ResolvesEachPathOnce_AndKeepsText()
        {
            var members = Members();
            var compiled = Compile("@isBoss && alive", members);
            Assert.That(members.ResolveCalls, Is.EqualTo(2));
            Assert.That(compiled.Text, Is.EqualTo("@isBoss && alive"));
            Assert.That(compiled.NodeCount, Is.EqualTo(3));
        }

        // ---- syntax errors (NXL2008) ----

        [TestCase("isBoss", 1, "must start with '@'")]
        [TestCase("", 1, "must start with '@'")]
        [TestCase("@", 2, "Expected a member, a literal or '('")]
        [TestCase("@   ", 5, "found the end")]
        [TestCase("@(isBoss && alive", 18, "Expected ')' at column 18")]
        [TestCase("@isBoss alive", 9, "Unexpected 'alive' at column 9")]
        [TestCase("@isBoss )", 9, "Unexpected ')'")]
        [TestCase("@isBoss = alive", 9, "Use '=='")]
        [TestCase("@isBoss & alive", 9, "Use '&&'")]
        [TestCase("@isBoss | alive", 9, "Use '||'")]
        [TestCase("@hp + 1 > 2", 5, "Arithmetic is not supported")]
        [TestCase("@hp * 2", 5, "Arithmetic")]
        [TestCase("@hp #", 5, "Unexpected character '#'")]
        [TestCase("@hp < 1 < 2", 9, "cannot be chained")]
        [TestCase("@Check()", 7, "Method calls")]
        [TestCase("@stats.", 8, "Expected a member name after '.'")]
        [TestCase("@stats.1", 8, "Expected a member name after '.'")]
        [TestCase("@1abc", 2, "Invalid number")]
        [TestCase("@hp > 1e999", 7, "Number out of range")]
        [TestCase("@name == 'abc", 10, "Unterminated string")]
        [TestCase("@name == 'abc\\", 10, "Unterminated string")]
        [TestCase("@name == 'a\\qb'", 12, "Unknown escape '\\q'")]
        [TestCase("@!", 3, "found the end")]
        [TestCase("@isBoss &&", 11, "found the end")]
        [TestCase("@hp <", 6, "found the end")]
        [TestCase("@(", 3, "found the end")]
        [TestCase("@&&", 2, "found '&&'")]
        public void Parse_InvalidText_ReportsSyntaxErrorWithColumn(string text, int column, string fragment)
        {
            var error = Error(text);
            Assert.That(error.IsSyntax, Is.True);
            Assert.That(error.Column, Is.EqualTo(column), error.Message);
            Assert.That(error.Message, Does.Contain(fragment));
            Assert.That(error.ToString(), Is.EqualTo(error.Message));
        }

        [Test]
        public void Parse_ExponentWithoutDigits_IsNotAnExponent()
        {
            var error = Error("@hp > 1e");
            Assert.That(error.Message, Does.Contain("Invalid number"));
            Assert.That(Error("@hp > 1e+").Message, Does.Contain("Invalid number"));
        }

        [Test]
        public void Parse_DecimalPointWithoutDigits_IsADot()
        {
            Assert.That(Error("@hp > 1.").Message, Does.Contain("Unexpected '.'"));
        }

        // ---- limits ----

        [Test]
        public void Limits_TooLong_IsSyntaxError()
        {
            var text = "@" + new string('a', ExprLimits.MaxLength + 1);
            var error = Error(text);
            Assert.That(error.IsSyntax && error.Message.Contains("longer than 256"), Is.True, error.Message);

            var atLimit = "@" + new string('a', ExprLimits.MaxLength);
            Assert.That(Error(atLimit).IsSyntax, Is.False, "exactly at the limit parses; only binding fails");
        }

        [Test]
        public void Limits_TooDeep_IsSyntaxError()
        {
            var deep = "@" + new string('(', ExprLimits.MaxDepth + 1) + "isBoss" + new string(')', ExprLimits.MaxDepth + 1);
            Assert.That(Error(deep).Message, Does.Contain("nested deeper than 16"));
            var nots = "@" + new string('!', ExprLimits.MaxDepth + 1) + "isBoss";
            Assert.That(Error(nots).Message, Does.Contain("nested deeper than 16"));

            var ok = "@" + new string('(', ExprLimits.MaxDepth) + "isBoss" + new string(')', ExprLimits.MaxDepth);
            Assert.That(Eval(ok), Is.True);
        }

        [Test]
        public void Limits_TooManyNodes_IsSyntaxError()
        {
            var sb = new StringBuilder("@a");
            for (var i = 0; i < ExprLimits.MaxNodes / 2; i++)
            {
                sb.Append("||a");
            }

            Assert.That(Error(sb.ToString()).Message, Does.Contain("more than 64 parts"));
        }

        [Test]
        public void Limits_TooManyPathSegments_IsSyntaxError()
        {
            Assert.That(Error("@a.b.c.d.e.f.g.h.i").Message, Does.Contain("more than 8 parts"));
        }

        // ---- binding errors (NXL2009) ----

        [TestCase("@missing", "'missing' at column 2", "is not a field, property or parameterless method")]
        [TestCase("@secret", "'secret'", "Unity object member")]
        [TestCase("@hp", "is a number, not a bool", "compare it")]
        [TestCase("@name", "is a string, not a bool", "")]
        [TestCase("@!hp", "'!' needs a bool", "found a number")]
        [TestCase("@hp && isBoss", "'&&' needs bool operands", "column 2")]
        [TestCase("@isBoss || name", "'||' needs bool operands", "column 12")]
        [TestCase("@name < 'b'", "Only numbers can be ordered with '<'", "string")]
        [TestCase("@isBoss > false", "ordered with '>'", "")]
        [TestCase("@mode <= Mode.Fast", "ordered with '<='", "")]
        [TestCase("@mode >= mode", "ordered with '>='", "")]
        [TestCase("@hp == 'x'", "Cannot compare a number with a string", "")]
        [TestCase("@prefab == true", "Cannot compare a object reference with a bool", "only be compared with null")]
        [TestCase("@prefab == prefab", "Cannot compare", "only be compared with null")]
        [TestCase("@mode == other", "different enum types", "")]
        [TestCase("@mode == Mode.Medium", "'Mode.Medium'", "is not a field")]
        [TestCase("@mode == Fast", "'Fast'", "")]
        [TestCase("@Mode.Fast == hp", "'Mode.Fast'", "")]
        [TestCase("@missing == mode", "'missing'", "")]
        [TestCase("@hp == missing", "'missing'", "")]
        [TestCase("@(missing) == 1", "'missing'", "")]
        [TestCase("@1 == (hp && isBoss)", "'&&' needs bool operands", "")]
        [TestCase("@null", "is a null, not a bool", "")]
        public void Bind_InvalidMembersOrTypes_ReportsBindingError(string text, string fragment, string fragment2)
        {
            var error = Error(text);
            Assert.That(error.IsSyntax, Is.False, error.Message);
            Assert.That(error.Message, Does.Contain(fragment));
            Assert.That(error.Message, Does.Contain(fragment2));
            Assert.That(error.Column, Is.GreaterThan(0));
        }

        // ---- robustness: no exception on any input (D-062 4.) ----

        [Test]
        public void Compile_RandomInput_NeverThrows()
        {
            const string alphabet = "@ab_.()!&|=<>'\"\\-+1e9 \ttruefalsenull";
            var random = new Random(12345);
            var members = Members();
            for (var n = 0; n < 20000; n++)
            {
                var length = random.Next(0, 40);
                var sb = new StringBuilder("@");
                for (var i = 0; i < length; i++)
                {
                    sb.Append(alphabet[random.Next(alphabet.Length)]);
                }

                var text = sb.ToString();
                Assert.DoesNotThrow(() =>
                {
                    var compiled = ExprBinder.Compile(text, members, out var error);
                    Assert.That(compiled == null ^ error == null, Is.True, text);
                    compiled?.TryEvaluate(Target(), members, out _);
                }, text);
            }
        }

        [TestCase(ExprTokenKind.True, "true")]
        [TestCase(ExprTokenKind.False, "false")]
        [TestCase(ExprTokenKind.Null, "null")]
        [TestCase(ExprTokenKind.Dot, ".")]
        [TestCase(ExprTokenKind.OpenParen, "(")]
        [TestCase(ExprTokenKind.Identifier, "Identifier")]
        public void TokenSymbol_IsReadable(ExprTokenKind kind, string expected)
        {
            Assert.That(ExprToken.Symbol(kind), Is.EqualTo(expected));
        }

        [TestCase("@isBoss true", "Unexpected 'true'")]
        [TestCase("@isBoss 1", "Unexpected a number")]
        [TestCase("@isBoss 'x'", "Unexpected a string")]
        [TestCase("@true (", "Unexpected '('")]
        [TestCase("@isBoss (", "Method calls with '(' are not supported")]
        public void Parse_TrailingToken_IsNamed(string text, string fragment)
        {
            Assert.That(Error(text).Message, Does.Contain(fragment));
        }

        [Test]
        public void BinderTypeNames_AreReadable()
        {
            var names = new List<string>();
            foreach (ExprType type in System.Enum.GetValues(typeof(ExprType)))
            {
                names.Add(ExprBinder.Name(type));
            }

            Assert.That(names, Is.EqualTo(new[] { "bool", "number", "enum", "string", "object reference", "null" }));
        }
    }
}
